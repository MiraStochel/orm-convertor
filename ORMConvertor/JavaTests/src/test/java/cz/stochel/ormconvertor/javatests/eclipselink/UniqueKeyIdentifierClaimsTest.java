package cz.stochel.ormconvertor.javatests.eclipselink;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertThrows;
import static org.junit.jupiter.api.Assertions.assertTrue;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestSchema;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.EntityManager;
import jakarta.persistence.EntityManagerFactory;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.PersistenceException;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.sql.Connection;
import java.sql.Statement;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.Objects;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What EclipseLink 5.0.0 does with an identifier mapped over a unique constraint of a table that
 * has no primary key, over SQL Server and in the shapes the JPA builder writes (an assigned
 * {@code @Id}, an {@code @IdClass} key of two parts): the fact decision 261 rests on. Over
 * columns that admit no NULL every row comes back as its own entity, by a query over the
 * entity, a lookup by the identifier and a projection alike. Over a column that admits NULL, a
 * query over the entity that meets the row whose identifier is NULL - wholly or in one part of
 * the composite one - fails as a whole (EclipseLink-6044, "Primary keys must not contain null"),
 * while a projection of the same rows still reads it.
 */
@Tag("integration")
class UniqueKeyIdentifierClaimsTest {

    @Entity(name = "ElUqSole")
    @Table(name = "ElUqSoles")
    public static class ElUqSole {
        @Id
        @Column(name = "Code")
        private Integer code;

        @Column(name = "Name")
        private String name;
    }

    @Entity(name = "ElUqPair")
    @Table(name = "ElUqPairs")
    @IdClass(ElUqPair.Key.class)
    public static class ElUqPair {
        @Id
        @Column(name = "A")
        private Integer a;

        @Id
        @Column(name = "B")
        private Integer b;

        @Column(name = "Name")
        private String name;

        public static class Key implements Serializable {
            private Integer a;
            private Integer b;

            public Key() {
            }

            public Key(Integer a, Integer b) {
                this.a = a;
                this.b = b;
            }

            @Override
            public boolean equals(Object other) {
                return other instanceof Key key && Objects.equals(a, key.a) && Objects.equals(b, key.b);
            }

            @Override
            public int hashCode() {
                return Objects.hash(a, b);
            }
        }
    }

    @Entity(name = "ElUqNullableSole")
    @Table(name = "ElUqNullableSoles")
    public static class ElUqNullableSole {
        @Id
        @Column(name = "Code")
        private Integer code;

        @Column(name = "Name")
        private String name;
    }

    @Entity(name = "ElUqNullablePair")
    @Table(name = "ElUqNullablePairs")
    @IdClass(ElUqNullablePair.Key.class)
    public static class ElUqNullablePair {
        @Id
        @Column(name = "A")
        private Integer a;

        @Id
        @Column(name = "B")
        private Integer b;

        @Column(name = "Name")
        private String name;

        public static class Key implements Serializable {
            private Integer a;
            private Integer b;

            public Key() {
            }

            @Override
            public boolean equals(Object other) {
                return other instanceof Key key && Objects.equals(a, key.a) && Objects.equals(b, key.b);
            }

            @Override
            public int hashCode() {
                return Objects.hash(a, b);
            }
        }
    }

    private static EntityManagerFactory factory;

    /**
     * No table has a primary key; each has a unique constraint. Over NOT NULL columns in the
     * first two, over a column that admits NULL in the other two, each of which holds one row
     * whose constraint column is NULL (SQL Server lets a unique constraint hold one).
     */
    @BeforeAll
    static void createTheTables() throws Exception {
        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".ElUqSoles (Code int NOT NULL CONSTRAINT UQ_ElUqSoles UNIQUE, Name nvarchar(20) NOT NULL)");
            statement.execute("INSERT INTO " + schema + ".ElUqSoles VALUES (1, N'one'), (2, N'two'), (3, N'three')");
            statement.execute("CREATE TABLE " + schema + ".ElUqPairs (A int NOT NULL, B int NOT NULL, Name nvarchar(20) NOT NULL, CONSTRAINT UQ_ElUqPairs UNIQUE (A, B))");
            statement.execute("INSERT INTO " + schema + ".ElUqPairs VALUES (1, 1, N'one-one'), (1, 2, N'one-two'), (2, 1, N'two-one')");
            statement.execute("CREATE TABLE " + schema + ".ElUqNullableSoles (Code int NULL CONSTRAINT UQ_ElUqNullableSoles UNIQUE, Name nvarchar(20) NOT NULL)");
            statement.execute("INSERT INTO " + schema + ".ElUqNullableSoles VALUES (1, N'one'), (NULL, N'none')");
            statement.execute("CREATE TABLE " + schema + ".ElUqNullablePairs (A int NOT NULL, B int NULL, Name nvarchar(20) NOT NULL, CONSTRAINT UQ_ElUqNullablePairs UNIQUE (A, B))");
            statement.execute("INSERT INTO " + schema + ".ElUqNullablePairs VALUES (1, 1, N'one-one'), (1, NULL, N'one-none')");
        }

        factory = EclipseLinkBootstrap.build(
                "none",
                UniqueKeyIdentifierClaimsTest.class.getClassLoader(),
                null,
                List.of(ElUqSole.class, ElUqPair.class, ElUqNullableSole.class, ElUqNullablePair.class),
                Map.of("eclipselink.session.customizer", JoinedHavingClaimsTest.SuiteSchema.class.getName()));
    }

    @AfterAll
    static void dropTheTables() throws Exception {
        if (factory != null) {
            factory.close();
        }
        TestSchema.drop();
    }

    /** The name of each entity the list holds, {@code null} for no entity and {@code <empty>} for an entity without a name. */
    private static List<String> names(List<?> rows) {
        List<String> names = new ArrayList<>();
        for (Object row : rows) {
            String name = switch (row) {
                case null -> null;
                case ElUqSole s -> s.name;
                case ElUqPair p -> p.name;
                case ElUqNullableSole s -> s.name;
                case ElUqNullablePair p -> p.name;
                default -> throw new AssertionError("unexpected row " + row);
            };
            names.add(row != null && name == null ? "<empty>" : name);
        }
        return names;
    }

    @Test
    void aSingleColumnIdentifierOverAUniqueNotNullColumnHandsOverEveryRow() {
        try (EntityManager session = factory.createEntityManager()) {
            assertEquals(
                    List.of("one", "two", "three"),
                    names(session.createQuery("select s from ElUqSole s order by s.code", ElUqSole.class).getResultList()));
            assertEquals(
                    List.of("two", "three"),
                    names(session.createQuery("select s from ElUqSole s where s.code > 1 order by s.code", ElUqSole.class).getResultList()));
            assertEquals("two", session.find(ElUqSole.class, 2).name);
            assertEquals(3L, session.createQuery("select count(s.name) from ElUqSole s", Long.class).getSingleResult());
        }
    }

    @Test
    void aCompositeIdentifierOverAUniqueNotNullConstraintHandsOverEveryRow() {
        try (EntityManager session = factory.createEntityManager()) {
            assertEquals(
                    List.of("one-one", "one-two", "two-one"),
                    names(session.createQuery("select p from ElUqPair p order by p.a, p.b", ElUqPair.class).getResultList()));
            assertEquals(
                    List.of("one-one", "one-two"),
                    names(session.createQuery("select p from ElUqPair p where p.a = 1 order by p.b", ElUqPair.class).getResultList()));
            assertEquals("one-two", session.find(ElUqPair.class, new ElUqPair.Key(1, 2)).name);
        }
    }

    @Test
    void aQueryOverARowWhoseSingleColumnIdentifierIsNullFails() {
        try (EntityManager session = factory.createEntityManager()) {
            assertEquals(
                    List.of("none", "one"),
                    session.createQuery("select s.name from ElUqNullableSole s order by s.name", String.class).getResultList());
            PersistenceException refusal = assertThrows(
                    PersistenceException.class,
                    () -> session.createQuery("select s from ElUqNullableSole s order by s.name", ElUqNullableSole.class).getResultList());
            assertTrue(refusal.getMessage().contains("EclipseLink-6044"), refusal.getMessage());
        }
    }

    @Test
    void aQueryOverARowWithNullInAPartOfACompositeIdentifierFails() {
        try (EntityManager session = factory.createEntityManager()) {
            assertEquals(
                    List.of("one-none", "one-one"),
                    session.createQuery("select p.name from ElUqNullablePair p order by p.name", String.class).getResultList());
            PersistenceException refusal = assertThrows(
                    PersistenceException.class,
                    () -> session.createQuery("select p from ElUqNullablePair p order by p.name", ElUqNullablePair.class).getResultList());
            assertTrue(refusal.getMessage().contains("EclipseLink-6044"), refusal.getMessage());
        }
    }
}
