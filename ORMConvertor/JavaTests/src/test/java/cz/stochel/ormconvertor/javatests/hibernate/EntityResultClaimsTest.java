package cz.stochel.ormconvertor.javatests.hibernate;

import static org.junit.jupiter.api.Assertions.assertEquals;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestSchema;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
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
 * How often Hibernate 7.4.5 over SQL Server hands an entity over where a join repeats its row,
 * the fact the reading of a query that selects one entity rests on (decision 227): a result
 * of one entity holds each entity once, whatever repeated it - a join over a collection with
 * {@code fetch} and without it, an entity join, a second root - and whichever entity is
 * selected, the root or a joined one; values, pairs and the members of a set operation are
 * handed over row by row. The entities are made one after the rows are limited, so a limited
 * result is shorter than its limit.
 */
@Tag("integration")
class EntityResultClaimsTest {

    @Entity(name = "HbFetchParent")
    @Table(name = "HbFetchParents")
    public static class HbFetchParent {
        @Id
        @Column(name = "id")
        private Integer id;

        @OneToMany(mappedBy = "parent")
        private List<HbFetchChild> children = new ArrayList<>();
    }

    @Entity(name = "HbFetchChild")
    @Table(name = "HbFetchChildren")
    public static class HbFetchChild {
        @Id
        @Column(name = "id")
        private Integer id;

        @ManyToOne
        @JoinColumn(name = "parentId")
        private HbFetchParent parent;
    }

    private static SessionFactory factory;

    /** Parent 1 has two children, parent 2 one, parent 3 none. */
    @BeforeAll
    static void createTheTables() throws Exception {
        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".HbFetchParents (id int PRIMARY KEY)");
            statement.execute("CREATE TABLE " + schema + ".HbFetchChildren (id int PRIMARY KEY, parentId int NOT NULL)");
            statement.execute("INSERT INTO " + schema + ".HbFetchParents VALUES (1), (2), (3)");
            statement.execute("INSERT INTO " + schema + ".HbFetchChildren VALUES (10, 1), (11, 1), (20, 2)");
        }

        factory = HibernateBootstrap.build("none", HbFetchParent.class, HbFetchChild.class);
    }

    @AfterAll
    static void dropTheTables() throws Exception {
        if (factory != null) {
            factory.close();
        }
        TestSchema.drop();
    }

    @Test
    void aJoinOverACollectionHandsEachRootOverOnceWithFetchAndWithoutIt() {
        assertEquals(List.of(1, 2), parents("select p from HbFetchParent p join p.children c order by p.id", 0));
        assertEquals(List.of(1, 2), parents("select p from HbFetchParent p join fetch p.children order by p.id", 0));
        assertEquals(List.of(1, 2, 3), parents("select p from HbFetchParent p left join p.children c order by p.id", 0));
        assertEquals(List.of(1, 2, 3), parents("select p from HbFetchParent p left join fetch p.children order by p.id", 0));
    }

    @Test
    void anEntityJoinAndASecondRootHandEachRootOverOnceToo() {
        assertEquals(List.of(1, 2), parents("select p from HbFetchParent p join HbFetchChild c on c.parent.id = p.id order by p.id", 0));
        assertEquals(List.of(1, 2), parents("select p from HbFetchParent p, HbFetchChild c where c.parent.id = p.id order by p.id", 0));
    }

    @Test
    void aJoinedEntitySelectedAloneIsHandedOverOnce() {
        assertEquals(List.of(1, 2), parents("select p from HbFetchChild c join c.parent p order by p.id", 0));
        assertEquals(List.of(1, 2), parents("select c.parent from HbFetchChild c order by c.id", 0));
    }

    @Test
    void theOrderMayNameTheJoinedRow() {
        assertEquals(List.of(2, 1), parents("select p from HbFetchParent p join p.children c order by c.id desc", 0));
    }

    @Test
    void valuesPairsAndMembersOfASetOperationAreHandedOverRowByRow() {
        try (Session session = factory.openSession()) {
            assertEquals(
                    List.of(1, 1, 2),
                    session.createSelectionQuery("select p.id from HbFetchParent p join p.children c order by p.id", Integer.class)
                            .getResultList());
            assertEquals(
                    3,
                    session.createSelectionQuery("select p, c from HbFetchParent p join p.children c", Object[].class)
                            .getResultList()
                            .size());
            assertEquals(
                    6,
                    session.createSelectionQuery(
                                    "select p from HbFetchParent p join p.children c union all select p from HbFetchParent p join p.children c",
                                    HbFetchParent.class)
                            .getResultList()
                            .size());
        }
    }

    @Test
    void theEntitiesAreMadeOneAfterTheRowsAreLimited() {
        assertEquals(List.of(1), parents("select p from HbFetchParent p join p.children c order by p.id", 2));
        assertEquals(List.of(1), parents("select p from HbFetchParent p join p.children c order by p.id limit 2", 0));
    }

    /**
     * The way out for a query written into Hibernate that has to keep the repeated rows
     * (decision 229): a native query handed the entity class holds the entity once for each
     * row the SQL returns.
     */
    @Test
    void aNativeQueryWithTheEntityClassHandsTheEntityOverRowByRow() {
        String schema = TestDatabase.schemaName();
        try (Session session = factory.openSession()) {
            List<Integer> ids = new ArrayList<>();
            for (Object parent : session.createNativeQuery(
                            "SELECT p.* FROM " + schema + ".HbFetchParents p INNER JOIN " + schema
                                    + ".HbFetchChildren c ON c.parentId = p.id ORDER BY p.id",
                            HbFetchParent.class)
                    .getResultList()) {
                ids.add(((HbFetchParent) parent).id);
            }

            assertEquals(List.of(1, 1, 2), ids);
        }
    }

    private static List<Integer> parents(String hql, int limit) {
        try (Session session = factory.openSession()) {
            var query = session.createSelectionQuery(hql, HbFetchParent.class);
            if (limit > 0) {
                query.setMaxResults(limit);
            }

            List<Integer> ids = new ArrayList<>();
            for (HbFetchParent parent : query.getResultList()) {
                ids.add(parent.id);
            }
            return ids;
        }
    }
}
