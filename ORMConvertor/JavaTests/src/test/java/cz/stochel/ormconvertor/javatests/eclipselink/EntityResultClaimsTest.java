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
import jakarta.persistence.OneToMany;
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
 * How often EclipseLink 5.0.0 over SQL Server hands an entity over where a join repeats its
 * row, the fact the reading of a query that selects one entity rests on (decision 227): the
 * root is handed over once per element of the joined collection, with {@code fetch} as
 * without it - row by row, as SQL returns them, where Hibernate hands each entity over once.
 */
@Tag("integration")
class EntityResultClaimsTest {

    @Entity(name = "ElFetchParent")
    @Table(name = "ElFetchParents")
    public static class ElFetchParent {
        @Id
        @Column(name = "id")
        private Integer id;

        @OneToMany(mappedBy = "parent")
        private List<ElFetchChild> children = new ArrayList<>();
    }

    @Entity(name = "ElFetchChild")
    @Table(name = "ElFetchChildren")
    public static class ElFetchChild {
        @Id
        @Column(name = "id")
        private Integer id;

        @ManyToOne
        @JoinColumn(name = "parentId")
        private ElFetchParent parent;
    }

    private static EntityManagerFactory factory;

    /** Parent 1 has two children, parent 2 one, parent 3 none. */
    @BeforeAll
    static void createTheTables() throws Exception {
        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".ElFetchParents (id int PRIMARY KEY)");
            statement.execute("CREATE TABLE " + schema + ".ElFetchChildren (id int PRIMARY KEY, parentId int NOT NULL)");
            statement.execute("INSERT INTO " + schema + ".ElFetchParents VALUES (1), (2), (3)");
            statement.execute("INSERT INTO " + schema + ".ElFetchChildren VALUES (10, 1), (11, 1), (20, 2)");
        }

        factory = EclipseLinkBootstrap.build(
                "none",
                EntityResultClaimsTest.class.getClassLoader(),
                null,
                List.of(ElFetchParent.class, ElFetchChild.class),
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
    void aJoinOfACollectionRepeatsTheRootPerElement() {
        assertEquals(List.of(1, 1, 2), parents("select p from ElFetchParent p join p.children c order by p.id"));
    }

    @Test
    void aFetchJoinOfACollectionRepeatsTheRootPerElementToo() {
        assertEquals(List.of(1, 1, 2), parents("select p from ElFetchParent p join fetch p.children order by p.id"));
        assertEquals(List.of(1, 1, 2, 3), parents("select p from ElFetchParent p left join fetch p.children order by p.id"));
    }

    private static List<Integer> parents(String jpql) {
        EntityManager manager = factory.createEntityManager();
        try {
            List<Integer> ids = new ArrayList<>();
            for (ElFetchParent parent : manager.createQuery(jpql, ElFetchParent.class).getResultList()) {
                ids.add(parent.id);
            }
            return ids;
        } finally {
            manager.close();
        }
    }
}
