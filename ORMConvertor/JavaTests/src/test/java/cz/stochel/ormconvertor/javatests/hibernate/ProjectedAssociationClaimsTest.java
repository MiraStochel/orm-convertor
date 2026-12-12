package cz.stochel.ormconvertor.javatests.hibernate;

import static org.junit.jupiter.api.Assertions.assertEquals;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestSchema;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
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
 * What Hibernate 7.4.5 returns for a path that ends in a single-valued association in the
 * select list ({@code select c.parent from Child c}): the associated entity through an inner
 * join, so a child without a parent contributes nothing, and - a result of one entity
 * (decision 227) - each parent once. Beside another value the path is one row per child.
 */
@Tag("integration")
class ProjectedAssociationClaimsTest {

    @Entity(name = "HbPathParent")
    @Table(name = "HbPathParents")
    public static class HbPathParent {
        @Id
        @Column(name = "id")
        private Integer id;
    }

    @Entity(name = "HbPathChild")
    @Table(name = "HbPathChildren")
    public static class HbPathChild {
        @Id
        @Column(name = "id")
        private Integer id;

        @ManyToOne
        @JoinColumn(name = "parentId")
        private HbPathParent parent;
    }

    private static SessionFactory factory;

    /** Parent 1 has two children, parent 2 one, parent 3 none; child 30 has no parent. */
    @BeforeAll
    static void createTheTables() throws Exception {
        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".HbPathParents (id int PRIMARY KEY)");
            statement.execute("CREATE TABLE " + schema + ".HbPathChildren (id int PRIMARY KEY, parentId int NULL)");
            statement.execute("INSERT INTO " + schema + ".HbPathParents VALUES (1), (2), (3)");
            statement.execute("INSERT INTO " + schema + ".HbPathChildren VALUES (10, 1), (11, 1), (20, 2), (30, NULL)");
        }

        factory = HibernateBootstrap.build("none", HbPathParent.class, HbPathChild.class);
    }

    @AfterAll
    static void dropTheTables() throws Exception {
        if (factory != null) {
            factory.close();
        }
        TestSchema.drop();
    }

    @Test
    void aProjectedAssociationIsTheAssociatedEntityThroughAnInnerJoinEachOnce() {
        try (Session session = factory.openSession()) {
            List<Integer> ids = new ArrayList<>();
            for (HbPathParent parent : session.createSelectionQuery("select c.parent from HbPathChild c", HbPathParent.class).getResultList()) {
                ids.add(parent.id);
            }

            ids.sort(null);
            assertEquals(List.of(1, 2), ids);
        }
    }

    @Test
    void besideAnotherValueItIsOneRowPerChildWithAParent() {
        try (Session session = factory.openSession()) {
            List<String> rows = new ArrayList<>();
            for (Object[] row : session.createSelectionQuery("select c.id, c.parent from HbPathChild c order by c.id", Object[].class).getResultList()) {
                rows.add(row[0] + ":" + ((HbPathParent) row[1]).id);
            }

            assertEquals(List.of("10:1", "11:1", "20:2"), rows);
        }
    }
}
