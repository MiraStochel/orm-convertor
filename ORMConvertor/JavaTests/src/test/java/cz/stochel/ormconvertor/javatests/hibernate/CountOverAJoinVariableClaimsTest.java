package cz.stochel.ormconvertor.javatests.hibernate;

import static org.junit.jupiter.api.Assertions.assertEquals;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestSchema;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.sql.Connection;
import java.sql.Statement;
import java.util.ArrayList;
import java.util.List;
import org.hibernate.Session;
import org.hibernate.SessionFactory;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What count over an identification variable counts in Hibernate 7.4.5 over SQL Server, the
 * fact the JPQL reader's count rests on: count(c) of the variable of a left
 * join counts the rows that have c - a parent without children counts 0, not 1 -,
 * as count over c's key does, and unlike count(*).
 */
@Tag("integration")
class CountOverAJoinVariableClaimsTest {

    @Entity(name = "HbCountParent")
    @Table(name = "HbCountParents")
    public static class HbCountParent {
        @Id
        @Column(name = "id")
        private Integer id;
    }

    @Entity(name = "HbCountChild")
    @Table(name = "HbCountChildren")
    public static class HbCountChild {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "parentId")
        private Integer parentId;
    }

    private static SessionFactory factory;

    /** Parent 1 has two children, parent 2 one, parent 3 none. */
    @BeforeAll
    static void createTheTables() throws Exception {
        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".HbCountParents (id int PRIMARY KEY)");
            statement.execute("CREATE TABLE " + schema + ".HbCountChildren (id int PRIMARY KEY, parentId int NOT NULL)");
            statement.execute("INSERT INTO " + schema + ".HbCountParents VALUES (1), (2), (3)");
            statement.execute("INSERT INTO " + schema + ".HbCountChildren VALUES (10, 1), (11, 1), (20, 2)");
        }

        factory = HibernateBootstrap.build("none", HbCountParent.class, HbCountChild.class);
    }

    @AfterAll
    static void dropTheTables() throws Exception {
        if (factory != null) {
            factory.close();
        }
        TestSchema.drop();
    }

    private static final String JOINED = " from HbCountParent p left join HbCountChild c on c.parentId = p.id group by p.id order by p.id";

    @Test
    void countOfTheVariableCountsTheRowsThatHaveIt() {
        assertEquals(List.of("1:2", "2:1", "3:0"), hql("select p.id, count(c)" + JOINED));
        assertEquals(List.of("1:2", "2:1", "3:0"), hql("select p.id, count(c.id)" + JOINED));
    }

    /** A distinct count of a variable counts its distinct keys (decision 243): of the joined variable per group, and of the root a join repeats. */
    @Test
    void distinctCountOfTheVariableCountsItsDistinctKeys() {
        assertEquals(List.of("1:2", "2:1", "3:0"), hql("select p.id, count(distinct c)" + JOINED));
        assertEquals(List.of("1:2", "2:1", "3:0"), hql("select p.id, count(distinct c.id)" + JOINED));
        assertEquals(List.of("2:3"), hql("select count(distinct p), count(p) from HbCountParent p join HbCountChild c on c.parentId = p.id"));
    }

    @Test
    void countOfAllRowsCountsTheParentWithoutChildrenOnce() {
        assertEquals(List.of("1:2", "2:1", "3:1"), hql("select p.id, count(*)" + JOINED));
    }

    private static List<String> hql(String hql) {
        try (Session session = factory.openSession()) {
            List<String> rows = new ArrayList<>();
            for (Object[] row : session.createSelectionQuery(hql, Object[].class).getResultList()) {
                rows.add(row[0] + ":" + row[1]);
            }
            return rows;
        }
    }
}
