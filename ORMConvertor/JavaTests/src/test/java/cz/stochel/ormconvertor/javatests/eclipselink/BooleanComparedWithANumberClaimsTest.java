package cz.stochel.ormconvertor.javatests.eclipselink;

import static org.junit.jupiter.api.Assertions.assertEquals;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestSchema;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.EntityManager;
import jakarta.persistence.EntityManagerFactory;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.sql.Connection;
import java.sql.Statement;
import java.util.List;
import java.util.Map;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What EclipseLink 5.0.0 makes of a Boolean attribute compared with a whole number, the form
 * T-SQL gives the test of a BIT column, and with a truth value, the form the JPQL visitor
 * writes in its place because Hibernate refuses the number: both are read and return the
 * same rows, so the one spelling serves both implementations.
 */
@Tag("integration")
class BooleanComparedWithANumberClaimsTest {

    @Entity(name = "ElBitFlag")
    @Table(name = "ElBitFlags")
    public static class ElBitFlag {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "active")
        private Boolean active;
    }

    private static EntityManagerFactory factory;

    /** Rows 1 and 3 are active, row 2 is not. */
    @BeforeAll
    static void createTheTable() throws Exception {
        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".ElBitFlags (id int PRIMARY KEY, active bit NOT NULL)");
            statement.execute("INSERT INTO " + schema + ".ElBitFlags VALUES (1, 1), (2, 0), (3, 1)");
        }

        factory = EclipseLinkBootstrap.build(
                "none",
                BooleanComparedWithANumberClaimsTest.class.getClassLoader(),
                null,
                List.of(ElBitFlag.class),
                Map.of("eclipselink.session.customizer", JoinedHavingClaimsTest.SuiteSchema.class.getName()));
    }

    @AfterAll
    static void dropTheTable() throws Exception {
        if (factory != null) {
            factory.close();
        }
        TestSchema.drop();
    }

    @Test
    void aBooleanComparedWithANumberIsRead() {
        assertEquals(List.of(1, 3), ids("select f.id from ElBitFlag f where f.active = 1 order by f.id"));
        assertEquals(List.of(2), ids("select f.id from ElBitFlag f where f.active = 0 order by f.id"));
    }

    @Test
    void comparedWithATruthValueItReturnsTheSameRows() {
        assertEquals(List.of(1, 3), ids("select f.id from ElBitFlag f where f.active = true order by f.id"));
        assertEquals(List.of(2), ids("select f.id from ElBitFlag f where f.active = false order by f.id"));
        assertEquals(List.of(2), ids("select f.id from ElBitFlag f where f.active <> true order by f.id"));
        List<Integer> united = new java.util.ArrayList<>(
                ids("select f.id from ElBitFlag f where f.id = 2 union select f.id from ElBitFlag f where f.active = true"));
        united.sort(null);
        assertEquals(List.of(1, 2, 3), united);
    }

    private static List<Integer> ids(String jpql) {
        EntityManager manager = factory.createEntityManager();
        try {
            return manager.createQuery(jpql, Integer.class).getResultList();
        } finally {
            manager.close();
        }
    }
}
