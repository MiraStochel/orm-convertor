package cz.stochel.ormconvertor.javatests.mybatis;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertFalse;
import static org.junit.jupiter.api.Assertions.assertNotNull;
import static org.junit.jupiter.api.Assertions.assertThrows;
import static org.junit.jupiter.api.Assertions.assertTrue;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestRows;
import cz.stochel.ormconvertor.javatests.TestSchema;
import cz.stochel.ormconvertor.javatests.tool.ContentType;
import cz.stochel.ormconvertor.javatests.tool.ConversionResponse;
import cz.stochel.ormconvertor.javatests.tool.ConversionUnit;
import cz.stochel.ormconvertor.javatests.tool.InputUnit;
import cz.stochel.ormconvertor.javatests.tool.JavaProject;
import cz.stochel.ormconvertor.javatests.tool.JavaSources;
import cz.stochel.ormconvertor.javatests.tool.Orm;
import cz.stochel.ormconvertor.javatests.tool.RecordKind;
import cz.stochel.ormconvertor.javatests.tool.ToolApi;
import cz.stochel.ormconvertor.javatests.tool.ToolResponse;
import java.lang.reflect.Method;
import java.math.BigDecimal;
import java.sql.Connection;
import java.sql.PreparedStatement;
import java.time.LocalDate;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.EnumMap;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.session.SqlSession;
import org.apache.ibatis.session.SqlSessionFactory;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.params.ParameterizedTest;
import org.junit.jupiter.params.provider.EnumSource;

/**
 * Verification levels 2 to 4 over the artifacts the tool generates for MyBatis
 * (decisions 016, 078 and 084) - the third target of this suite, reached through the same
 * product surface as the other two: the suite posts its input files to {@code /convert},
 * compiles the answer with {@code javac}, hands the mapper documents to MyBatis and runs
 * one of the statements against the database.
 *
 * <p>What makes this target different from the two before it is where the halves live. A
 * MyBatis entity becomes a class and a mapper document, and a MyBatis query becomes a
 * method declaration and a second mapper document - and the two halves of a query must
 * <em>not</em> both carry the statement, because MyBatis refuses to build a factory from a
 * project that states one twice. That refusal is the finding decision 068 rests on, and the
 * negative half below is where the framework itself says it.
 */
class GeneratedArtifactTest {

    /** What the level-4 scenario writes; the key is assigned, so the test picks it. */
    private static final int PRODUCT_ID = 990004;
    private static final String PRODUCT_NAME = "Generated mapper widget";
    private static final BigDecimal UNIT_PRICE = new BigDecimal("199.9900");

    /** The two-part key of the level-4 composite-identity scenario. */
    private static final int COMPANY_ID = 9;
    private static final int ORDER_ID = 990005;
    private static final String ORDER_QUERY_NAMESPACE = "Shop.OrderByKeyQueries";
    private static final String ORDER_QUERY = ORDER_QUERY_NAMESPACE + ".byKey";

    private static final Map<Scenario, ConversionResponse> ANSWERS = new EnumMap<>(Scenario.class);

    /** A source framework, and the input files of this suite written in its languages. */
    enum Scenario {
        HIBERNATE(Orm.HIBERNATE,
                "hibernate/Product.java", "hibernate/CustomerOrder.java", "hibernate/Product.jpql"),
        EF_CORE(Orm.EF_CORE,
                "efcore/Product.cs", "efcore/CustomerOrder.cs", "efcore/Product.query.cs"),
        NHIBERNATE(Orm.NHIBERNATE,
                "nhibernate/Product.cs", "nhibernate/CustomerOrder.cs",
                "nhibernate/Shop.hbm.xml", "nhibernate/Product.query.cs");

        private final int sourceOrm;
        private final List<String> resources;

        Scenario(int sourceOrm, String... resources) {
            this.sourceOrm = sourceOrm;
            this.resources = List.of(resources);
        }

        List<InputUnit> units() {
            return resources.stream().map(InputUnit::fromResource).toList();
        }
    }

    @BeforeAll
    static void createSchemaAndAwaitTheInstance() throws Exception {
        TestSchema.create();
        ToolApi.awaitReady();
    }

    @AfterAll
    static void dropSchema() throws Exception {
        TestSchema.drop();
        ANSWERS.clear();
    }

    // ---- what the answer says, before anything is compiled -------------------------------

    /** The answer names MyBatis and the release this JVM really loaded (decision 013). */
    @ParameterizedTest
    @EnumSource(Scenario.class)
    void theAnswerNamesMyBatisAndItsRelease(Scenario scenario) {
        ConversionResponse response = answerFor(scenario);

        assertEquals(scenario.sourceOrm, response.sourceFramework());
        assertEquals(Orm.MYBATIS, response.targetFramework());
        assertNotNull(response.targetFrameworkVersion());
        assertNotNull(response.runId());
    }

    /**
     * The domain class states nothing about the framework at all - no import, no base
     * class, no annotation - which is the point of MyBatis in the six and the clearest case
     * of the rule that the demands of a target are constraints of the framework rather than
     * facts of the domain.
     */
    @ParameterizedTest
    @EnumSource(Scenario.class)
    void theGeneratedDomainClassesCarryNothingOfTheFramework(Scenario scenario) {
        for (ConversionUnit entity : answerFor(scenario).artifactsOf(ContentType.JAVA_ENTITY)) {
            assertFalse(entity.content().contains("import org.apache.ibatis"),
                    "a MyBatis domain class imports nothing from the framework:"
                    + System.lineSeparator() + entity.content());
            assertFalse(entity.content().contains("import jakarta.persistence"),
                    "a MyBatis domain class carries no persistence annotation either:"
                    + System.lineSeparator() + entity.content());
        }
    }

    // ---- level 2 and 3: javac, then the factory ------------------------------------------

    /**
     * Every entity artifact compiles, and MyBatis builds a factory over the mapper
     * documents beside them: the result maps name the compiled classes and the framework
     * resolves them.
     */
    @ParameterizedTest
    @EnumSource(Scenario.class)
    void theGeneratedEntitiesCompileAndMyBatisBuildsAFactoryOverTheirMappers(Scenario scenario) {
        ConversionResponse response = answerFor(scenario);

        try (JavaProject project = JavaProject.create("mb-entities")) {
            for (ConversionUnit entity : response.artifactsOf(ContentType.JAVA_ENTITY)) {
                project.add(entity.content());
            }

            ClassLoader loader = project.compileAndLoad();
            SqlSessionFactory factory = MyBatisBootstrap.build(loader, entityMappers(response));

            for (Class<?> entity : project.loadAll()) {
                assertNotNull(
                        factory.getConfiguration().getResultMap(entity.getSimpleName()),
                        "MyBatis did not register a result map for " + entity.getSimpleName());
            }
        }
    }

    /**
     * The query branch of the same two levels: the generated method declaration compiles
     * inside the interface its mapper's namespace already names, and MyBatis binds the two
     * together - the statement it builds is the one the document carries.
     */
    @ParameterizedTest
    @EnumSource(Scenario.class)
    void theGeneratedQueryCompilesAndItsMapperBindsToIt(Scenario scenario) {
        ConversionResponse response = answerFor(scenario);

        try (JavaProject project = JavaProject.create("mb-query")) {
            compileProjectOf(response, project);

            String namespace = MyBatisBootstrap.namespaceOf(queryMapper(response));
            SqlSessionFactory factory = MyBatisBootstrap.build(project.loader(), allMappers(response));

            assertTrue(factory.getConfiguration().hasStatement(namespace + "." + methodNameOf(response)),
                    "MyBatis did not register the statement of " + namespace);
            assertTrue(factory.getConfiguration().hasMapper(project.load(namespace)),
                    "MyBatis did not bind the mapper interface " + namespace);
        }
    }

    // ---- level 4: the generated mapper against the database ------------------------------

    /**
     * The generated pair is used: a row is written through the connection of the session,
     * read back by the generated statement into the generated class, and rolled back. The
     * types exist only at run time, so the test reaches them by reflection.
     */
    @Tag("integration")
    @ParameterizedTest
    @EnumSource(Scenario.class)
    void aProductIsReadBackThroughTheGeneratedMapper(Scenario scenario) throws Exception {
        ConversionResponse response = answerFor(scenario);

        try (JavaProject project = JavaProject.create("mb-persistence")) {
            compileProjectOf(response, project);

            SqlSessionFactory factory = MyBatisBootstrap.build(project.loader(), allMappers(response));
            Class<?> mapper = project.load(MyBatisBootstrap.namespaceOf(queryMapper(response)));

            try (SqlSession session = factory.openSession()) {
                try {
                    insertProduct(session.getConnection());

                    Object rows = mapperMethod(mapper).invoke(session.getMapper(mapper));
                    List<?> products = (List<?>) rows;

                    assertFalse(products.isEmpty(), "the generated statement returned no row");

                    Object written = products.stream()
                            .filter(row -> PRODUCT_NAME.equals(read(row, "getProductName")))
                            .findFirst()
                            .orElseThrow(() -> new AssertionError("the written product did not come back"));

                    assertEquals(PRODUCT_ID, ((Number) read(written, "getProductId")).intValue());
                    assertEquals(0, UNIT_PRICE.compareTo((BigDecimal) read(written, "getUnitPrice")));
                } finally {
                    session.rollback(true);
                }
            }
        }
    }

    /**
     * The composite identity of the generated result map, against the database (decisions
     * 084 and 087). MyBatis has no key class and no identifier of an entity - what the
     * builder writes for a two-part key is two {@code <id>} elements, the columns that
     * identify a row of the result - so the statement reading the order back is the
     * consumer project's and names both parts as its parameters. What the generated
     * artifact answers for is the mapping: both key columns reach the object, and so do
     * the rest. The customer the order points at is written on the session's own
     * connection, because the schema states the foreign key and the rollback has to take
     * both rows away.
     */
    @Tag("integration")
    @ParameterizedTest
    @EnumSource(Scenario.class)
    void anOrderIsReadBackThroughBothIdColumnsOfItsGeneratedResultMap(Scenario scenario) throws Exception {
        ConversionResponse response = answerFor(scenario);

        try (JavaProject project = JavaProject.create("mb-composite")) {
            compileProjectOf(response, project);

            String orderMapper = entityMapperOf(response, "CustomerOrder");
            List<String> documents = new ArrayList<>(allMappers(response));
            documents.add(orderByKeyStatement(MyBatisBootstrap.namespaceOf(orderMapper)));

            SqlSessionFactory factory = MyBatisBootstrap.build(project.loader(), documents);

            try (SqlSession session = factory.openSession()) {
                try {
                    int customer = TestRows.insertCustomer(session.getConnection(), "Generated order customer");
                    insertOrder(session.getConnection(), customer);

                    List<?> orders = session.selectList(ORDER_QUERY,
                            Map.of("companyId", COMPANY_ID, "orderId", ORDER_ID));

                    assertEquals(1, orders.size(),
                            "the statement asked by both key parts did not return exactly one row");

                    Object order = orders.get(0);

                    assertEquals(COMPANY_ID, ((Number) read(order, "getCompanyId")).intValue());
                    assertEquals(ORDER_ID, ((Number) read(order, "getOrderId")).intValue());
                    assertEquals(customer, ((Number) read(order, "getCustomerId")).intValue());
                    assertEquals(LocalDate.of(2026, 9, 21), read(order, "getOrderDate"));
                } finally {
                    session.rollback(true);
                }
            }
        }
    }

    /**
     * The statement of the consumer project: it names the generated result map by its
     * qualified id, so what is under test is the mapping the tool wrote and not one
     * written here. Nothing stands behind this namespace, which is why the rows are asked
     * for by the statement's id rather than through a mapper interface.
     */
    private static String orderByKeyStatement(String resultMapNamespace) {
        return """
                <?xml version="1.0" encoding="utf-8" ?>
                <!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
                        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
                <mapper namespace="%s">
                    <select id="byKey" resultMap="%s.CustomerOrder">
                        SELECT CompanyId, OrderId, CustomerId, OrderDate, IsCancelled
                        FROM [%s].[Orders]
                        WHERE CompanyId = #{companyId} AND OrderId = #{orderId}
                    </select>
                </mapper>
                """.formatted(ORDER_QUERY_NAMESPACE, resultMapNamespace, TestDatabase.schemaName());
    }

    /** The order the statement is to find, on the session's own connection. */
    private static void insertOrder(Connection connection, int customerId) throws Exception {
        String sql = "INSERT INTO [" + TestDatabase.schemaName() + "].[Orders] "
                + "(CompanyId, OrderId, CustomerId, OrderDate, PlacedAt, IsCancelled) "
                + "VALUES (?, ?, ?, '2026-09-21', SYSUTCDATETIME(), 0)";

        try (PreparedStatement statement = connection.prepareStatement(sql)) {
            statement.setInt(1, COMPANY_ID);
            statement.setInt(2, ORDER_ID);
            statement.setInt(3, customerId);
            statement.executeUpdate();
        }
    }

    /** The mapper document of one entity: the one whose result map is named after it. */
    private static String entityMapperOf(ConversionResponse response, String className) {
        return entityMappers(response).stream()
                .filter(content -> content.contains("id=\"" + className + "\""))
                .findFirst()
                .orElseThrow(() -> new AssertionError("The answer carries no mapper for " + className));
    }

    /**
     * A row count the caller binds, against the database (decision 085). The tool wrote the
     * placeholder of the target into the TOP clause and the count into the signature of the
     * mapper method; what proves it is not the text but the slice - two rows are written and
     * the statement, asked for one, brings back one. Nothing but a real binding does that:
     * an inlined literal would be the wrong page and an unbound placeholder would not run.
     */
    @Tag("integration")
    @Test
    void aBoundRowCountSlicesTheResultOfTheGeneratedStatement() throws Exception {
        ToolResponse answer = ToolApi.convert(Orm.EF_CORE, Orm.MYBATIS, List.of(
                InputUnit.fromResource("efcore/Product.cs"),
                InputUnit.fromResource("efcore/ProductPage.query.cs")));

        assertEquals(200, answer.statusCode(), answer.body());

        ConversionResponse response = answer.required();
        assertTrue(response.recordsOf(RecordKind.FAILURE).isEmpty(),
                "The tool refused an artifact of the paginated scenario:"
                + System.lineSeparator() + response.describeRecords());

        assertTrue(queryMapper(response).contains("#{take}"),
                "The statement does not bind the row count:" + System.lineSeparator() + queryMapper(response));

        try (JavaProject project = JavaProject.create("mb-page")) {
            compileProjectOf(response, project);

            SqlSessionFactory factory = MyBatisBootstrap.build(project.loader(), allMappers(response));
            Class<?> mapper = project.load(MyBatisBootstrap.namespaceOf(queryMapper(response)));

            try (SqlSession session = factory.openSession()) {
                try {
                    insertProduct(session.getConnection(), PRODUCT_ID, "AAA " + PRODUCT_NAME, "GEN-0005");
                    insertProduct(session.getConnection(), PRODUCT_ID + 1, "BBB " + PRODUCT_NAME, "GEN-0006");

                    Object rows = mapperMethod(mapper).invoke(session.getMapper(mapper), 1);

                    assertEquals(1, ((List<?>) rows).size(),
                            "the statement asked for one row and did not return exactly one");
                } finally {
                    // The rollback has to be forced, and it has to run when an assertion
                    // fails too: DefaultSqlSession rolls back only what went through its own
                    // update, so the rows written on the connection would otherwise be
                    // committed when the session closes (decision 084) and stay for the
                    // next test.
                    session.rollback(true);
                }
            }
        }
    }

    /**
     * One statement id in two namespaces of the source (decision 263): MyBatis keeps them
     * apart by the namespace (StatementNamespaceClaimsTest), and the tool, whose queries share
     * one scope, names each after the segments of its namespace that tell the two apart. The
     * generated mappers then build one factory - two documents of one namespace and one id
     * would not - and each statement returns the row of its own source statement.
     */
    @Tag("integration")
    @Test
    void oneIdInTwoNamespacesBecomesTwoMappersOfOneFactory() throws Exception {
        String table = "[" + TestDatabase.schemaName() + "].[Products]";
        ToolResponse answer = ToolApi.convert(Orm.MYBATIS, Orm.MYBATIS, List.of(
                new InputUnit("CheapProductMapper.xml", ContentType.XML, namespaceMapper("shop.cheap.ProductMapper",
                        "SELECT p.ProductName FROM " + table + " AS p WHERE p.ProductId = " + PRODUCT_ID)),
                new InputUnit("DearProductMapper.xml", ContentType.XML, namespaceMapper("shop.dear.ProductMapper",
                        "SELECT p.ProductName FROM " + table + " AS p WHERE p.ProductId = " + (PRODUCT_ID + 1)))));

        assertEquals(200, answer.statusCode(), answer.body());
        ConversionResponse response = answer.required();
        assertTrue(response.recordsOf(RecordKind.FAILURE).isEmpty(), response.describeRecords());

        List<String> documents = allMappers(response);
        List<ConversionUnit> declarations = response.artifactsOf(ContentType.JAVA_QUERY);
        assertEquals(List.of("CheapProductMapperFindAllMapper", "DearProductMapperFindAllMapper"),
                documents.stream().map(MyBatisBootstrap::namespaceOf).toList());

        try (JavaProject project = JavaProject.create("mb-namespaces")) {
            for (int i = 0; i < documents.size(); i++) {
                project.add(JavaSources.wrapMapperInterface(null, MyBatisBootstrap.interfaceNameOf(documents.get(i)), declarations.get(i).content()));
            }
            project.compileAndLoad();

            SqlSessionFactory factory = MyBatisBootstrap.build(project.loader(), documents);

            try (SqlSession session = factory.openSession()) {
                try {
                    insertProduct(session.getConnection(), PRODUCT_ID, "Cheap " + PRODUCT_NAME, "GEN-0007");
                    insertProduct(session.getConnection(), PRODUCT_ID + 1, "Dear " + PRODUCT_NAME, "GEN-0008");

                    for (String document : documents) {
                        Class<?> mapper = project.load(MyBatisBootstrap.namespaceOf(document));
                        List<?> rows = (List<?>) mapperMethod(mapper).invoke(session.getMapper(mapper));
                        String expected = (document.contains("cheapProductMapperFindAll") ? "Cheap " : "Dear ") + PRODUCT_NAME;
                        assertEquals(1, rows.size(), document);
                        assertEquals(expected, ((Map<?, ?>) rows.get(0)).get("ProductName"), document);
                    }
                } finally {
                    session.rollback(true);
                }
            }
        }
    }

    private static String namespaceMapper(String namespace, String sql) {
        return """
                <?xml version="1.0" encoding="UTF-8"?>
                <!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
                        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
                <mapper namespace="%s">
                  <select id="findAll" resultType="map">%s</select>
                </mapper>
                """.formatted(namespace, sql);
    }

    // ---- the negative half ---------------------------------------------------------------

    /**
     * The finding the MyBatis tutorial produced as an exception rather than as
     * documentation, now over generated artifacts: one statement declared in the annotation
     * and in the XML is a project MyBatis refuses to build a factory from. It is why the
     * builder writes the SQL into the document alone and leaves the method declaration bare
     * (decisions 068 and 084) - and why the tool reports the concurrence as a Failure and
     * not as a Conflict: there is no precedence to apply, because the framework accepts
     * neither.
     */
    @Test
    void aStatementDeclaredTwiceIsRefusedByTheFramework() {
        ConversionResponse response = answerFor(Scenario.HIBERNATE);
        String document = queryMapper(response);
        String namespace = MyBatisBootstrap.namespaceOf(document);

        try (JavaProject project = JavaProject.create("mb-twice")) {
            for (ConversionUnit entity : response.artifactsOf(ContentType.JAVA_ENTITY)) {
                project.add(entity.content());
            }

            project.add(annotatedMapperInterface(response));
            ClassLoader loader = project.compileAndLoad();

            Throwable refusal = assertThrows(
                    RuntimeException.class,
                    () -> MyBatisBootstrap.build(loader, allMappers(response)),
                    "MyBatis accepted the same statement declared in both forms");

            assertTrue(chain(refusal).contains(namespace),
                    "the refusal does not name the statement: " + chain(refusal));
        }
    }

    // ---- the exchange, and the pieces a scenario is assembled from ------------------------

    private static ConversionResponse answerFor(Scenario scenario) {
        return ANSWERS.computeIfAbsent(scenario, s -> {
            ToolResponse answer = ToolApi.convert(s.sourceOrm, Orm.MYBATIS, s.units());

            assertEquals(200, answer.statusCode(), answer.body());

            ConversionResponse conversion = answer.required();
            assertTrue(conversion.recordsOf(RecordKind.FAILURE).isEmpty(),
                    "The tool refused an artifact of the " + Orm.nameOf(s.sourceOrm)
                    + " scenario:" + System.lineSeparator() + conversion.describeRecords());

            return conversion;
        });
    }

    /** The classes of a whole scenario: the entities, and the interface of the query mapper. */
    private static void compileProjectOf(ConversionResponse response, JavaProject project) {
        for (ConversionUnit entity : response.artifactsOf(ContentType.JAVA_ENTITY)) {
            project.add(entity.content());
        }

        String document = queryMapper(response);
        project.add(JavaSources.wrapMapperInterface(
                JavaSources.packageOf(response.artifactsOf(ContentType.JAVA_ENTITY).get(0).content()),
                MyBatisBootstrap.interfaceNameOf(document),
                response.artifactOf(ContentType.JAVA_QUERY).content()));

        project.compileAndLoad();
    }

    /** The mapper document carrying the statement - the only one of the answer that does. */
    private static String queryMapper(ConversionResponse response) {
        return response.artifactsOf(ContentType.XML).stream()
                .map(ConversionUnit::content)
                .filter(content -> content.contains("<select"))
                .findFirst()
                .orElseThrow(() -> new AssertionError("The answer carries no mapper with a statement"));
    }

    /** The mapper documents of the entities: every one that carries no statement. */
    private static List<String> entityMappers(ConversionResponse response) {
        return response.artifactsOf(ContentType.XML).stream()
                .map(ConversionUnit::content)
                .filter(content -> !content.contains("<select"))
                .toList();
    }

    private static List<String> allMappers(ConversionResponse response) {
        return response.artifactsOf(ContentType.XML).stream().map(ConversionUnit::content).toList();
    }

    /** The id of the statement, which is the name of the method the declaration carries. */
    private static String methodNameOf(ConversionResponse response) {
        String declaration = response.artifactOf(ContentType.JAVA_QUERY).content();
        int parenthesis = declaration.indexOf('(');
        int space = declaration.lastIndexOf(' ', parenthesis);
        return declaration.substring(space + 1, parenthesis);
    }

    /**
     * The interface of the negative half: the same declaration with the statement of the
     * document on it as well, which is the project the reading side of the tool refuses.
     */
    private static String annotatedMapperInterface(ConversionResponse response) {
        String declaration = "@org.apache.ibatis.annotations.Select(\"" + statementOf(queryMapper(response)) + "\")"
                + System.lineSeparator() + "    " + response.artifactOf(ContentType.JAVA_QUERY).content();

        return JavaSources.wrapMapperInterface(
                JavaSources.packageOf(response.artifactsOf(ContentType.JAVA_ENTITY).get(0).content()),
                MyBatisBootstrap.interfaceNameOf(queryMapper(response)),
                declaration);
    }

    /**
     * The SQL the document's one statement carries, on a single line and unescaped: the
     * tool writes the text as element content, where the markup characters are entities.
     */
    private static String statementOf(String document) {
        int open = document.indexOf('>', document.indexOf("<select")) + 1;
        int close = document.indexOf("</select>");

        return String.join(" ", document.substring(open, close).strip().split("\\R"))
                .replace("&lt;", "<")
                .replace("&gt;", ">")
                .replace("&amp;", "&")
                .replace("\"", "'");
    }

    /** The one declared method of a generated mapper interface. */
    private static Method mapperMethod(Class<?> mapper) {
        return Arrays.stream(mapper.getDeclaredMethods())
                .findFirst()
                .orElseThrow(() -> new AssertionError("The generated mapper declares no method"));
    }

    private static Object read(Object target, String getter) {
        try {
            return target.getClass().getMethod(getter).invoke(target);
        } catch (ReflectiveOperationException e) {
            throw new AssertionError("The generated class has no " + getter, e);
        }
    }

    /**
     * The row the statement is to find, written on the session's own connection so that the
     * rollback at the end of the session takes it away again.
     */
    private static void insertProduct(Connection connection) throws Exception {
        insertProduct(connection, PRODUCT_ID, PRODUCT_NAME, "GEN-0004");
    }

    private static void insertProduct(Connection connection, int id, String name, String sku) throws Exception {
        String sql = "INSERT INTO [" + TestDatabase.schemaName() + "].[Products] "
                + "(ProductId, ProductName, Sku, UnitPrice, IsDiscontinued) VALUES (?, ?, ?, ?, 0)";

        try (PreparedStatement statement = connection.prepareStatement(sql)) {
            statement.setInt(1, id);
            statement.setString(2, name);
            statement.setString(3, sku);
            statement.setBigDecimal(4, UNIT_PRICE);
            statement.executeUpdate();
        }
    }

    /** Every message of the cause chain - a refusal names the statement deep inside it. */
    private static String chain(Throwable throwable) {
        StringBuilder text = new StringBuilder();
        for (Throwable current = throwable; current != null; current = current.getCause()) {
            text.append(current).append(System.lineSeparator());
        }
        return text.toString();
    }
}
