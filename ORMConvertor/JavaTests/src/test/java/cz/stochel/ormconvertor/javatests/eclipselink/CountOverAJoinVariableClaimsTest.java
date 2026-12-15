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
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What count over an identification variable counts in EclipseLink 5.0.0 over SQL Server, the
 * fact the JPQL reader's count rests on: count(c) of the variable of a left
 * join counts the rows that have c - a parent without children counts 0, not 1 -,
 * as count over c's key does, and unlike count(*).
 */
@Tag("integration")
class CountOverAJoinVariableClaimsTest {

    @Entity(name = "ElCountParent")
    @Table(name = "ElCountParents")
    public static class ElCountParent {
        @Id
        @Column(name = "id")
        private Integer id;
    }

    @Entity(name = "ElCountChild")
    @Table(name = "ElCountChildren")
    public static class ElCountChild {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "parentId")
        private Integer parentId;
    }

    private static EntityManagerFactory factory;

    /** Parent 1 has two children, parent 2 one, parent 3 none. */
    @BeforeAll
    static void createTheTables() throws Exception {
        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".ElCountParents (id int PRIMARY KEY)");
            statement.execute("CREATE TABLE " + schema + ".ElCountChildren (id int PRIMARY KEY, parentId int NOT NULL)");
            statement.execute("INSERT INTO " + schema + ".ElCountParents VALUES (1), (2), (3)");
            statement.execute("INSERT INTO " + schema + ".ElCountChildren VALUES (10, 1), (11, 1), (20, 2)");
        }

        factory = EclipseLinkBootstrap.build(
                "none",
                CountOverAJoinVariableClaimsTest.class.getClassLoader(),
                null,
                List.of(ElCountParent.class, ElCountChild.class),
                Map.of("eclipselink.session.customizer", JoinedHavingClaimsTest.SuiteSchema.class.getName()));
    }

    @AfterAll
    static void dropTheTables() throws Exception {
        if (factory != null) {
            factory.close();
        }
        TestSchema.drop();
    }

    private static final String JOINED = " from ElCountParent p left join ElCountChild c on c.parentId = p.id group by p.id order by p.id";

    @Test
    void countOfTheVariableCountsTheRowsThatHaveIt() {
        assertEquals(List.of("1:2", "2:1", "3:0"), jpql("select p.id, count(c)" + JOINED));
        assertEquals(List.of("1:2", "2:1", "3:0"), jpql("select p.id, count(c.id)" + JOINED));
    }

    /** A distinct count of a variable counts its distinct keys (decision 243): of the joined variable per group, and of the root a join repeats. */
    @Test
    void distinctCountOfTheVariableCountsItsDistinctKeys() {
        assertEquals(List.of("1:2", "2:1", "3:0"), jpql("select p.id, count(distinct c)" + JOINED));
        assertEquals(List.of("1:2", "2:1", "3:0"), jpql("select p.id, count(distinct c.id)" + JOINED));
        assertEquals(List.of("2:3"), jpql("select count(distinct p), count(p) from ElCountParent p join ElCountChild c on c.parentId = p.id"));
    }

    private static List<String> jpql(String jpql) {
        EntityManager manager = factory.createEntityManager();
        try {
            List<String> rows = new ArrayList<>();
            for (Object row : manager.createQuery(jpql).getResultList()) {
                Object[] values = (Object[]) row;
                rows.add(values[0] + ":" + values[1]);
            }
            return rows;
        } finally {
            manager.close();
        }
    }
}
