package cz.stochel.ormconvertor.javatests.hibernate;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertThrows;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestSchema;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.sql.Connection;
import java.sql.Statement;
import java.util.List;
import java.util.Map;
import org.hibernate.Session;
import org.hibernate.SessionFactory;
import org.hibernate.annotations.Nationalized;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What Hibernate 7.4.5 hands SQL Server for a string constant with a character outside the
 * code page of the database's collation (decision 239; the test database has
 * SQL_Latin1_General_CP1_CI_AS, code page 1252, without ť and č). It writes the literal as
 * '…' - against a {@code @Nationalized} attribute as well, in an equality, a like, a value list,
 * a concatenation, a cast and the select list -, which the server reads in that code page: the
 * character is replaced and the row is not found, the projected text comes back changed. HQL has
 * no national literal ({@code N'…'} is a syntax error), refuses {@code sql('N''…''')} in a
 * comparison, and {@code hibernate.use_nationalized_character_data} leaves the literal as it is.
 * A character of the code page (é) is found. So the JPQL builder sends a query with a text
 * outside ASCII to native SQL, which writes it as N'…'.
 */
@Tag("integration")
class NationalConstantClaimsTest {

    @Entity(name = "HbNationalConstant")
    @Table(name = "HbNationalConstants")
    public static class HbNationalConstant {
        @Id
        @Column(name = "id")
        private Integer id;

        @Nationalized
        @Column(name = "label")
        private String label;

        @Column(name = "plain")
        private String plain;

        @Column(name = "code")
        private String code;

        @Nationalized
        @Column(name = "missing")
        private String missing;
    }

    private static SessionFactory factory;

    /** Row 1 the national text, row 2 its letters without the marks, row 3 plain text. */
    @BeforeAll
    static void createTheTable() throws Exception {
        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".HbNationalConstants (id int PRIMARY KEY, label nvarchar(20), plain nvarchar(20), "
                    + "code varchar(20) COLLATE SQL_Latin1_General_CP1_CI_AS, missing nvarchar(20))");
            statement.execute("INSERT INTO " + schema + ".HbNationalConstants VALUES "
                    + "(1, N'Žluťoučký', N'Žluťoučký', 'café', NULL), "
                    + "(2, N'Zlutoucky', N'Zlutoucky', 'cafe', NULL), "
                    + "(3, N'plain', N'plain', 'plain', NULL)");
        }

        factory = HibernateBootstrap.build("none", HbNationalConstant.class);
    }

    @AfterAll
    static void dropTheTable() throws Exception {
        if (factory != null) {
            factory.close();
        }
        TestSchema.drop();
    }

    @Test
    void theLiteralLosesTheCharacter() {
        assertEquals(List.of(), ids(factory, "x.label = 'Žluťoučký'"));
        assertEquals(List.of(), ids(factory, "x.plain = 'Žluťoučký'"));
        assertEquals(List.of(), ids(factory, "x.label like 'Žluť%'"));
        assertEquals(List.of(), ids(factory, "x.label in ('Žluťoučký', 'x')"));
        assertEquals(List.of(), ids(factory, "'Žluťoučký' = x.label"));
        assertEquals(List.of(), ids(factory, "x.label = concat('Žluť', 'oučký')"));
        assertEquals(List.of(), ids(factory, "x.label = cast('Žluťoučký' as String)"));
        assertEquals("Žlutoucký", value("select 'Žluťoučký' from HbNationalConstant x where x.id = 1"));
        assertEquals("Žlutoucký", value("select coalesce(x.missing, 'Žluťoučký') from HbNationalConstant x where x.id = 1"));
    }

    @Test
    void aCharacterOfTheCodePageIsFound() {
        assertEquals(List.of(1), ids(factory, "x.code = 'café'"));
        assertEquals(List.of(3), ids(factory, "x.label = 'plain'"));
    }

    @Test
    void noSpellingOfHqlKeepsIt() {
        assertThrows(RuntimeException.class, () -> ids(factory, "x.label = N'Žluťoučký'"));
        assertThrows(RuntimeException.class, () -> ids(factory, "x.label = sql('N''Žluťoučký''')"));

        SessionFactory national = HibernateBootstrap.build("none", Map.of("hibernate.use_nationalized_character_data", "true"), HbNationalConstant.class);
        try {
            assertEquals(List.of(), ids(national, "x.plain = 'Žluťoučký'"));
        } finally {
            national.close();
        }
    }

    @Test
    void nativeSqlWithANationalLiteralFindsIt() {
        try (Session session = factory.openSession()) {
            assertEquals(List.of(1), session.createNativeQuery(
                    "select id from " + TestDatabase.schemaName() + ".HbNationalConstants where label = N'Žluťoučký' order by id", Integer.class)
                    .getResultList());
        }
    }

    private static List<Integer> ids(SessionFactory sessions, String where) {
        try (Session session = sessions.openSession()) {
            return session.createSelectionQuery("select x.id from HbNationalConstant x where " + where + " order by x.id", Integer.class)
                    .getResultList();
        }
    }

    private static Object value(String hql) {
        try (Session session = factory.openSession()) {
            return session.createQuery(hql, Object.class).getSingleResult();
        }
    }
}
