package cz.stochel.ormconvertor.javatests.mybatis;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertThrows;
import static org.junit.jupiter.api.Assertions.assertTrue;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.tool.JavaProject;
import java.io.ByteArrayInputStream;
import java.io.InputStream;
import java.lang.reflect.Method;
import java.nio.charset.StandardCharsets;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.builder.xml.XMLMapperBuilder;
import org.apache.ibatis.datasource.unpooled.UnpooledDataSource;
import org.apache.ibatis.mapping.Environment;
import org.apache.ibatis.session.Configuration;
import org.apache.ibatis.session.SqlSession;
import org.apache.ibatis.session.SqlSessionFactory;
import org.apache.ibatis.session.SqlSessionFactoryBuilder;
import org.apache.ibatis.transaction.jdbc.JdbcTransactionFactory;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What MyBatis 3.5.19 takes for the identity of a statement - the facts decision 263 rests
 * on. A statement is its namespace and its id: the same id in two namespaces is two
 * statements, each reached by its full name or through the interface its namespace names,
 * and only the bare id is ambiguous. Two mapper interfaces of one simple name in two
 * packages are bound apart. The same namespace and id in two documents is refused while the
 * factory is built, and two documents of one namespace with different ids are both read.
 *
 * <p>The documents are added as resources of their own name, as two files on a classpath
 * would be - not by their namespace, as {@link MyBatisBootstrap} adds the documents of one
 * conversion, which would pass a second document of a namespace over unread. Nothing here
 * reads a table: the rows are literals.
 */
@Tag("integration")
class StatementNamespaceClaimsTest {

    private static String mapper(String namespace, String body) {
        return """
                <?xml version="1.0" encoding="UTF-8"?>
                <!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
                        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
                <mapper namespace="%s">
                %s
                </mapper>
                """.formatted(namespace, body);
    }

    private static String select(String id, int value) {
        return "<select id=\"" + id + "\" resultType=\"map\">SELECT " + value + " AS N</select>";
    }

    private static String mapperInterface(String packageName, String name, String... methods) {
        StringBuilder body = new StringBuilder();
        for (String method : methods) {
            body.append("    List<Map<String, Object>> ").append(method).append("();\n");
        }
        return """
                package %s;

                import java.util.List;
                import java.util.Map;

                public interface %s {
                %s}
                """.formatted(packageName, name, body);
    }

    /** A factory over documents each added under a resource name of its own, the way two files are. */
    private static SqlSessionFactory build(ClassLoader loader, List<String> documents) {
        ClassLoader previous = Thread.currentThread().getContextClassLoader();
        Thread.currentThread().setContextClassLoader(loader);

        try {
            String url = TestDatabase.jdbcUrl();
            Configuration configuration = new Configuration(new Environment(
                    "claims",
                    new JdbcTransactionFactory(),
                    new UnpooledDataSource(
                            "com.microsoft.sqlserver.jdbc.SQLServerDriver",
                            url,
                            TestDatabase.property(url, "user"),
                            TestDatabase.property(url, "password"))));

            for (int i = 0; i < documents.size(); i++) {
                try (InputStream stream = new ByteArrayInputStream(documents.get(i).getBytes(StandardCharsets.UTF_8))) {
                    new XMLMapperBuilder(stream, configuration, "mapper-" + i + ".xml", configuration.getSqlFragments()).parse();
                } catch (java.io.IOException e) {
                    throw new IllegalStateException(e);
                }
            }

            return new SqlSessionFactoryBuilder().build(configuration);
        } finally {
            Thread.currentThread().setContextClassLoader(previous);
        }
    }

    private static Object value(List<Object> rows) {
        assertEquals(1, rows.size());
        return ((Map<?, ?>) rows.get(0)).get("N");
    }

    @SuppressWarnings("unchecked")
    private static Object viaInterface(SqlSession session, Class<?> type, String method) throws Exception {
        Object mapper = session.getMapper(type);
        Method find = type.getMethod(method);
        return value((List<Object>) find.invoke(mapper));
    }

    /** The same id in two namespaces is two statements; the bare id alone is ambiguous. */
    @Test
    void theSameIdInTwoNamespacesIsTwoStatements() throws Exception {
        try (JavaProject project = JavaProject.create("mb-ns-id")) {
            project.add(mapperInterface("shop.orders", "OrderMapper", "findAll"));
            project.add(mapperInterface("shop.customers", "CustomerMapper", "findAll"));
            ClassLoader loader = project.compileAndLoad();

            SqlSessionFactory factory = build(loader, List.of(
                    mapper("shop.orders.OrderMapper", select("findAll", 1)),
                    mapper("shop.customers.CustomerMapper", select("findAll", 2))));

            try (SqlSession session = factory.openSession()) {
                assertEquals(1, value(session.selectList("shop.orders.OrderMapper.findAll")));
                assertEquals(2, value(session.selectList("shop.customers.CustomerMapper.findAll")));
                assertEquals(1, viaInterface(session, project.load("shop.orders.OrderMapper"), "findAll"));
                assertEquals(2, viaInterface(session, project.load("shop.customers.CustomerMapper"), "findAll"));

                RuntimeException ambiguous = assertThrows(RuntimeException.class, () -> session.selectList("findAll"));
                assertTrue(chain(ambiguous).contains("findAll is ambiguous"), chain(ambiguous));
            }
        }
    }

    /** Two interfaces of one simple name in two packages are two mappers, bound by their namespaces. */
    @Test
    void twoMapperInterfacesOfOneSimpleNameAreBoundApart() throws Exception {
        try (JavaProject project = JavaProject.create("mb-ns-simple")) {
            project.add(mapperInterface("shop.a", "FindAllMapper", "findAll"));
            project.add(mapperInterface("shop.b", "FindAllMapper", "findAll"));
            ClassLoader loader = project.compileAndLoad();

            SqlSessionFactory factory = build(loader, List.of(
                    mapper("shop.a.FindAllMapper", select("findAll", 1)),
                    mapper("shop.b.FindAllMapper", select("findAll", 2))));

            try (SqlSession session = factory.openSession()) {
                assertEquals(1, viaInterface(session, project.load("shop.a.FindAllMapper"), "findAll"));
                assertEquals(2, viaInterface(session, project.load("shop.b.FindAllMapper"), "findAll"));
            }
        }
    }

    /** One namespace and one id in two documents - what the builder wrote before decision 263 - is refused. */
    @Test
    void theSameIdInTwoDocumentsOfOneNamespaceIsRefused() {
        RuntimeException refused = assertThrows(RuntimeException.class, () -> build(
                StatementNamespaceClaimsTest.class.getClassLoader(),
                List.of(
                        mapper("shop.model.FindAllMapper", select("findAll", 1)),
                        mapper("shop.model.FindAllMapper", select("findAll", 2)))));

        assertTrue(chain(refused).contains("already contains")
                        && chain(refused).contains("shop.model.FindAllMapper.findAll"),
                chain(refused));
    }

    /** Two documents of one namespace with different ids are both read: a namespace may span documents. */
    @Test
    void twoDocumentsOfOneNamespaceWithDifferentIdsAreBothRead() {
        SqlSessionFactory factory = build(
                StatementNamespaceClaimsTest.class.getClassLoader(),
                List.of(
                        mapper("shop.model.ShopMapper", select("findA", 1)),
                        mapper("shop.model.ShopMapper", select("findB", 2))));

        try (SqlSession session = factory.openSession()) {
            assertEquals(1, value(session.selectList("shop.model.ShopMapper.findA")));
            assertEquals(2, value(session.selectList("shop.model.ShopMapper.findB")));
        }
    }

    /**
     * What a Java target needs to keep two queries of one name: a type cannot declare the same
     * method twice, so two fragments of one name and one parameter list do not compile in one
     * class or one mapper interface, and do under two names.
     */
    @Test
    void oneTypeCannotHoldTwoQueriesOfOneName() {
        try (JavaProject twice = JavaProject.create("mb-ns-twice")) {
            twice.add(mapperInterface("shop.model", "FindAllMapper", "findAll", "findAll"));
            AssertionError rejected = assertThrows(AssertionError.class, twice::compileAndLoad);
            assertTrue(rejected.getMessage().contains("already defined"), rejected.getMessage());
        }

        try (JavaProject apart = JavaProject.create("mb-ns-apart")) {
            apart.add(mapperInterface("shop.model", "FindAllMapper", "orderMapperFindAll", "customerMapperFindAll"));
            apart.compileAndLoad();
            assertEquals(2, apart.load("shop.model.FindAllMapper").getDeclaredMethods().length);
        }
    }

    private static String chain(Throwable throwable) {
        StringBuilder text = new StringBuilder();
        for (Throwable current = throwable; current != null; current = current.getCause()) {
            text.append(current).append(System.lineSeparator());
        }
        return text.toString();
    }
}
