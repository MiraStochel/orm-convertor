package cz.stochel.ormconvertor.javatests.eclipselink;

import static org.junit.jupiter.api.Assertions.assertEquals;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestSchema;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.EntityManager;
import jakarta.persistence.EntityManagerFactory;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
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
 * What EclipseLink 5.0.0 returns for a path that ends in a single-valued association in the
 * select list ({@code select c.parent from Child c}): one row per child, row by row - where
 * Hibernate hands each entity over once (decision 227) - and through an outer join, so a
 * child without a parent contributes a null where Hibernate and the specification
 * (Jakarta Persistence 3.2, section 4.4.4) leave the row out. No row of the associated entity
 * stands for that null, so the JPQL parser refuses the path for this implementation.
 */
@Tag("integration")
class ProjectedAssociationClaimsTest {

    @Entity(name = "ElPathParent")
    @Table(name = "ElPathParents")
    public static class ElPathParent {
        @Id
        @Column(name = "id")
        private Integer id;
    }

    @Entity(name = "ElPathChild")
    @Table(name = "ElPathChildren")
    public static class ElPathChild {
        @Id
        @Column(name = "id")
        private Integer id;

        @ManyToOne
        @JoinColumn(name = "parentId")
        private ElPathParent parent;
    }

    private static EntityManagerFactory factory;

    /** Parent 1 has two children, parent 2 one, parent 3 none; child 30 has no parent. */
    @BeforeAll
    static void createTheTables() throws Exception {
        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".ElPathParents (id int PRIMARY KEY)");
            statement.execute("CREATE TABLE " + schema + ".ElPathChildren (id int PRIMARY KEY, parentId int NULL)");
            statement.execute("INSERT INTO " + schema + ".ElPathParents VALUES (1), (2), (3)");
            statement.execute("INSERT INTO " + schema + ".ElPathChildren VALUES (10, 1), (11, 1), (20, 2), (30, NULL)");
        }

        factory = EclipseLinkBootstrap.build(
                "none",
                ProjectedAssociationClaimsTest.class.getClassLoader(),
                null,
                List.of(ElPathParent.class, ElPathChild.class),
                Map.of("eclipselink.session.customizer", JoinedHavingClaimsTest.SuiteSchema.class.getName()));
    }

    @AfterAll
    static void dropTheTables() throws Exception {
        if (factory != null) {
            factory.close();
        }
        TestSchema.drop();
    }

    @Test
    void aProjectedAssociationIsOneRowPerChildAndANullWhereTheChildHasNone() {
        EntityManager manager = factory.createEntityManager();
        try {
            List<Integer> ids = new ArrayList<>();
            for (ElPathParent parent : manager.createQuery("select c.parent from ElPathChild c", ElPathParent.class).getResultList()) {
                ids.add(parent == null ? null : parent.id);
            }

            ids.sort(java.util.Comparator.nullsFirst(java.util.Comparator.naturalOrder()));
            assertEquals(java.util.Arrays.asList(null, 1, 1, 2), ids);
        } finally {
            manager.close();
        }
    }
}
