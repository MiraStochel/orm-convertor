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
import org.hibernate.Session;
import org.hibernate.SessionFactory;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What Hibernate 7.4.5 makes of a Boolean attribute compared with a whole number, the form
 * T-SQL gives the test of a BIT column ({@code WHERE f.active = 1}): it refuses the query,
 * a {@code Boolean} beside an {@code Integer}, at the top of a query and inside a member of
 * a set operation alike, and reads the same comparison with {@code true} or {@code false}.
 * The JPQL visitor therefore writes the number as the truth value it stands for.
 */
@Tag("integration")
class BooleanComparedWithANumberClaimsTest {

    @Entity(name = "HbBitFlag")
    @Table(name = "HbBitFlags")
    public static class HbBitFlag {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "active")
        private Boolean active;
    }

    private static SessionFactory factory;

    /** Rows 1 and 3 are active, row 2 is not. */
    @BeforeAll
    static void createTheTable() throws Exception {
        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".HbBitFlags (id int PRIMARY KEY, active bit NOT NULL)");
            statement.execute("INSERT INTO " + schema + ".HbBitFlags VALUES (1, 1), (2, 0), (3, 1)");
        }

        factory = HibernateBootstrap.build("none", HbBitFlag.class);
    }

    @AfterAll
    static void dropTheTable() throws Exception {
        if (factory != null) {
            factory.close();
        }
        TestSchema.drop();
    }

    @Test
    void aBooleanComparedWithANumberIsRefused() {
        assertThrows(RuntimeException.class, () -> ids("select f.id from HbBitFlag f where f.active = 1 order by f.id"));
        assertThrows(RuntimeException.class, () -> ids("select f.id from HbBitFlag f where f.active = 0 order by f.id"));
    }

    @Test
    void insideAMemberOfASetOperationItIsRefusedToo() {
        assertThrows(
                RuntimeException.class,
                () -> ids("select f.id from HbBitFlag f where f.id = 2 union select f.id from HbBitFlag f where f.active = 1"));
    }

    @Test
    void comparedWithATruthValueItIsRead() {
        assertEquals(List.of(1, 3), ids("select f.id from HbBitFlag f where f.active = true order by f.id"));
        assertEquals(List.of(2), ids("select f.id from HbBitFlag f where f.active = false order by f.id"));
        assertEquals(List.of(2), ids("select f.id from HbBitFlag f where f.active <> true order by f.id"));
        assertEquals(
                List.of(1, 2, 3),
                ids("select f.id from HbBitFlag f where f.id = 2 union select f.id from HbBitFlag f where f.active = true order by 1"));
    }

    private static List<Integer> ids(String hql) {
        try (Session session = factory.openSession()) {
            return session.createSelectionQuery(hql, Integer.class).getResultList();
        }
    }
}
