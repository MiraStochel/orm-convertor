package cz.stochel.ormconvertor.javatests.hibernate;

import static org.junit.jupiter.api.Assertions.assertEquals;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestSchema;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.sql.Connection;
import java.sql.Statement;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import org.hibernate.Session;
import org.hibernate.SessionFactory;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What Hibernate 7.4.5 does with an identifier mapped over a unique constraint of a table that
 * has no primary key, over SQL Server and in the shapes the JPA builder writes (an assigned
 * {@code @Id}, an {@code @IdClass} key of two parts): the fact decision 261 rests on. Over
 * columns that admit no NULL every row comes back as its own entity, by a query over the
 * entity, a lookup by the identifier and a projection alike. Over a column that admits NULL,
 * the row whose identifier is NULL - wholly or in one part of the composite one - is handed
 * over as no entity at all ({@code null} in its place), while a projection of the same rows
 * still reads it.
 */
@Tag("integration")
class UniqueKeyIdentifierClaimsTest {

    @Entity(name = "HbUqSole")
    @Table(name = "HbUqSoles")
    public static class HbUqSole {
        @Id
        @Column(name = "Code")
        private Integer code;

        @Column(name = "Name")
        private String name;
    }

    @Entity(name = "HbUqPair")
    @Table(name = "HbUqPairs")
    @IdClass(HbUqPair.Key.class)
    public static class HbUqPair {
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

    @Entity(name = "HbUqNullableSole")
    @Table(name = "HbUqNullableSoles")
    public static class HbUqNullableSole {
        @Id
        @Column(name = "Code")
        private Integer code;

        @Column(name = "Name")
        private String name;
    }

    @Entity(name = "HbUqNullablePair")
    @Table(name = "HbUqNullablePairs")
    @IdClass(HbUqNullablePair.Key.class)
    public static class HbUqNullablePair {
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

    private static SessionFactory factory;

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
            statement.execute("CREATE TABLE " + schema + ".HbUqSoles (Code int NOT NULL CONSTRAINT UQ_HbUqSoles UNIQUE, Name nvarchar(20) NOT NULL)");
            statement.execute("INSERT INTO " + schema + ".HbUqSoles VALUES (1, N'one'), (2, N'two'), (3, N'three')");
            statement.execute("CREATE TABLE " + schema + ".HbUqPairs (A int NOT NULL, B int NOT NULL, Name nvarchar(20) NOT NULL, CONSTRAINT UQ_HbUqPairs UNIQUE (A, B))");
            statement.execute("INSERT INTO " + schema + ".HbUqPairs VALUES (1, 1, N'one-one'), (1, 2, N'one-two'), (2, 1, N'two-one')");
            statement.execute("CREATE TABLE " + schema + ".HbUqNullableSoles (Code int NULL CONSTRAINT UQ_HbUqNullableSoles UNIQUE, Name nvarchar(20) NOT NULL)");
            statement.execute("INSERT INTO " + schema + ".HbUqNullableSoles VALUES (1, N'one'), (NULL, N'none')");
            statement.execute("CREATE TABLE " + schema + ".HbUqNullablePairs (A int NOT NULL, B int NULL, Name nvarchar(20) NOT NULL, CONSTRAINT UQ_HbUqNullablePairs UNIQUE (A, B))");
            statement.execute("INSERT INTO " + schema + ".HbUqNullablePairs VALUES (1, 1, N'one-one'), (1, NULL, N'one-none')");
        }

        factory = HibernateBootstrap.build("none", HbUqSole.class, HbUqPair.class, HbUqNullableSole.class, HbUqNullablePair.class);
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
                case HbUqSole s -> s.name;
                case HbUqPair p -> p.name;
                case HbUqNullableSole s -> s.name;
                case HbUqNullablePair p -> p.name;
                default -> throw new AssertionError("unexpected row " + row);
            };
            names.add(row != null && name == null ? "<empty>" : name);
        }
        return names;
    }

    @Test
    void aSingleColumnIdentifierOverAUniqueNotNullColumnHandsOverEveryRow() {
        try (Session session = factory.openSession()) {
            assertEquals(
                    List.of("one", "two", "three"),
                    names(session.createSelectionQuery("select s from HbUqSole s order by s.code", HbUqSole.class).getResultList()));
            assertEquals(
                    List.of("two", "three"),
                    names(session.createSelectionQuery("select s from HbUqSole s where s.code > 1 order by s.code", HbUqSole.class).getResultList()));
            assertEquals("two", session.find(HbUqSole.class, 2).name);
            assertEquals(3L, session.createSelectionQuery("select count(s.name) from HbUqSole s", Long.class).getSingleResult());
        }
    }

    @Test
    void aCompositeIdentifierOverAUniqueNotNullConstraintHandsOverEveryRow() {
        try (Session session = factory.openSession()) {
            assertEquals(
                    List.of("one-one", "one-two", "two-one"),
                    names(session.createSelectionQuery("select p from HbUqPair p order by p.a, p.b", HbUqPair.class).getResultList()));
            assertEquals(
                    List.of("one-one", "one-two"),
                    names(session.createSelectionQuery("select p from HbUqPair p where p.a = 1 order by p.b", HbUqPair.class).getResultList()));
            assertEquals("one-two", session.find(HbUqPair.class, new HbUqPair.Key(1, 2)).name);
        }
    }

    @Test
    void aRowWhoseSingleColumnIdentifierIsNullIsHandedOverAsNoEntity() {
        try (Session session = factory.openSession()) {
            assertEquals(
                    List.of("none", "one"),
                    session.createSelectionQuery("select s.name from HbUqNullableSole s order by s.name", String.class).getResultList());
            assertEquals(
                    java.util.Arrays.asList(null, "one"),
                    names(session.createSelectionQuery("select s from HbUqNullableSole s order by s.name", HbUqNullableSole.class).getResultList()));
        }
    }

    @Test
    void aRowWithNullInAPartOfACompositeIdentifierIsHandedOverAsNoEntity() {
        try (Session session = factory.openSession()) {
            assertEquals(
                    List.of("one-none", "one-one"),
                    session.createSelectionQuery("select p.name from HbUqNullablePair p order by p.name", String.class).getResultList());
            assertEquals(
                    java.util.Arrays.asList(null, "one-one"),
                    names(session.createSelectionQuery("select p from HbUqNullablePair p order by p.name", HbUqNullablePair.class).getResultList()));
        }
    }
}
