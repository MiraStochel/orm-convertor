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
import org.eclipse.persistence.annotations.AdditionalCriteria;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What {@code @AdditionalCriteria} does to a query in EclipseLink 5.0.0 over SQL Server, the
 * fact the refusal of a query over such an entity rests on (decision 225): the criteria leave
 * rows out of every query over the entity, though no query states them.
 */
@Tag("integration")
class AdditionalCriteriaClaimsTest {

    @Entity(name = "ElPlainItem")
    @Table(name = "ElRestrictedItems")
    public static class ElPlainItem {
        @Id
        @Column(name = "id")
        private Integer id;
    }

    @Entity(name = "ElLiveItem")
    @Table(name = "ElRestrictedItems")
    @AdditionalCriteria("this.deleted = 0")
    public static class ElLiveItem {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "deleted")
        private Integer deleted;
    }

    private static EntityManagerFactory factory;

    /** Item 11 is deleted, items 10 and 12 are not. */
    @BeforeAll
    static void createTheTable() throws Exception {
        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".ElRestrictedItems (id int PRIMARY KEY, deleted int NOT NULL)");
            statement.execute("INSERT INTO " + schema + ".ElRestrictedItems VALUES (10, 0), (11, 1), (12, 0)");
        }

        factory = EclipseLinkBootstrap.build(
                "none",
                AdditionalCriteriaClaimsTest.class.getClassLoader(),
                null,
                List.of(ElPlainItem.class, ElLiveItem.class),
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
    void theCriteriaLeaveRowsOutOfEveryQuery() {
        assertEquals(List.of(10, 11, 12), ids("select i.id from ElPlainItem i order by i.id"));
        assertEquals(List.of(10, 12), ids("select i.id from ElLiveItem i order by i.id"));
        assertEquals(List.of(10, 12), ids("select i.id from ElPlainItem p join ElLiveItem i on i.id = p.id order by i.id"));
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
