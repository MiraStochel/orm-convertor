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
import java.time.Duration;
import java.time.LocalTime;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.UUID;
import java.util.function.Function;
import java.util.function.Supplier;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * Which Java type EclipseLink 5.0.0 with mssql-jdbc 13.4.0 reads a column of SQL Server into
 * (decision 254). A {@code byte} over a tinyint is signed: 200 comes back as -56 without a word,
 * where a {@code short} holds every value the column holds and binds one as a parameter. A
 * {@code Duration} over a time EclipseLink does not read, where a {@code LocalTime} reads the time
 * of day. A {@code UUID} over a uniqueidentifier is a byte array to EclipseLink: reading it fails
 * with EclipseLink-3002 and a bound UUID finds no row, silently; a {@code String} reads the text
 * the driver hands over, and bound - or written as a literal of JPQL - SQL Server converts it into
 * the uniqueidentifier it compares with.
 */
@Tag("integration")
class ColumnTypeClaimsTest {

    @Entity(name = "ElByteColumn")
    @Table(name = "ElColumnTypes")
    public static class ElByteColumn {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "points")
        private byte points;
    }

    @Entity(name = "ElShortColumn")
    @Table(name = "ElColumnTypes")
    public static class ElShortColumn {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "points")
        private short points;
    }

    @Entity(name = "ElDurationColumn")
    @Table(name = "ElColumnTypes")
    public static class ElDurationColumn {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "doors")
        private Duration doors;
    }

    @Entity(name = "ElClockColumn")
    @Table(name = "ElColumnTypes")
    public static class ElClockColumn {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "doors")
        private LocalTime doors;
    }

    @Entity(name = "ElUuidColumn")
    @Table(name = "ElColumnTypes")
    public static class ElUuidColumn {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "ref")
        private UUID ref;
    }

    @Entity(name = "ElTextRefColumn")
    @Table(name = "ElColumnTypes")
    public static class ElTextRefColumn {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "ref")
        private String ref;
    }

    private static final String VALUE = "6F9619FF-8B86-D011-B42D-00C04FC964FF";

    /** One factory per entity, so that a type EclipseLink cannot deploy takes no other measurement with it. */
    private static final Map<Class<?>, EntityManagerFactory> FACTORIES = new HashMap<>();

    /** Row 1 a tinyint above 127, doors at 18:30 and a GUID; row 2 below it, at 19:00, another GUID. */
    @BeforeAll
    static void createTheTable() throws Exception {
        TestSchema.create();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + TestDatabase.schemaName() + ".ElColumnTypes (id int PRIMARY KEY, points tinyint, doors time(0), ref uniqueidentifier)");
            statement.execute("INSERT INTO " + TestDatabase.schemaName() + ".ElColumnTypes VALUES "
                    + "(1, 200, '18:30:00', '" + VALUE + "'), (2, 100, '19:00:00', NEWID())");
        }
    }

    @AfterAll
    static void dropTheTable() throws Exception {
        for (EntityManagerFactory factory : FACTORIES.values()) {
            factory.close();
        }
        TestSchema.drop();
    }

    @Test
    void aByteOverATinyintIsSignedAndAShortHoldsTheValue() {
        assertEquals("""
                byte read: -56
                short read: 200
                short bound: [1]""", String.join("\n",
                "byte read: " + outcome(() -> work(ElByteColumn.class, em -> em.find(ElByteColumn.class, 1).points)),
                "short read: " + outcome(() -> work(ElShortColumn.class, em -> em.find(ElShortColumn.class, 1).points)),
                "short bound: " + outcome(() -> work(ElShortColumn.class, em -> em.createQuery("select x.id from ElShortColumn x where x.points = :p")
                        .setParameter("p", (short) 200).getResultList()))));
    }

    @Test
    void aDurationOverATimeFailsAndALocalTimeReadsIt() {
        assertEquals("""
                duration read: failed
                clock read: 18:30""", String.join("\n",
                "duration read: " + failedOr(() -> work(ElDurationColumn.class, em -> em.find(ElDurationColumn.class, 1).doors)),
                "clock read: " + outcome(() -> work(ElClockColumn.class, em -> em.find(ElClockColumn.class, 1).doors))));
    }

    @Test
    void aUuidOverAUniqueidentifierIsAByteArrayAndAStringIsItsText() {
        assertEquals("""
                uuid read: failed
                uuid bound: []
                text read: 6F9619FF-8B86-D011-B42D-00C04FC964FF
                text bound: [1]
                text bound in lower case: [1]
                text literal: [1]""", String.join("\n",
                "uuid read: " + failedOr(() -> work(ElUuidColumn.class, em -> em.find(ElUuidColumn.class, 1).ref)),
                "uuid bound: " + failedOr(() -> work(ElUuidColumn.class, em -> em.createQuery("select x.id from ElUuidColumn x where x.ref = :p")
                        .setParameter("p", UUID.fromString(VALUE)).getResultList())),
                "text read: " + outcome(() -> work(ElTextRefColumn.class, em -> em.find(ElTextRefColumn.class, 1).ref)),
                "text bound: " + outcome(() -> work(ElTextRefColumn.class, em -> em.createQuery("select x.id from ElTextRefColumn x where x.ref = :p")
                        .setParameter("p", VALUE).getResultList())),
                "text bound in lower case: " + outcome(() -> work(ElTextRefColumn.class, em -> em.createQuery("select x.id from ElTextRefColumn x where x.ref = :p")
                        .setParameter("p", VALUE.toLowerCase()).getResultList())),
                "text literal: " + outcome(() -> work(ElTextRefColumn.class, em -> em.createQuery(
                        "select x.id from ElTextRefColumn x where x.ref = '" + VALUE.toLowerCase() + "'").getResultList()))));
    }

    private static <T> T work(Class<?> entity, Function<EntityManager, T> work) {
        EntityManagerFactory factory = FACTORIES.computeIfAbsent(entity, type -> EclipseLinkBootstrap.build(
                "none",
                ColumnTypeClaimsTest.class.getClassLoader(),
                null,
                List.of(type),
                Map.of("eclipselink.session.customizer", JoinedHavingClaimsTest.SuiteSchema.class.getName(),
                        // EclipseLink keeps a deployed session by its name, which would hand the
                        // first entity's session to every later factory.
                        "eclipselink.session-name", "ColumnTypeClaimsTest." + type.getSimpleName())));
        EntityManager em = factory.createEntityManager();
        try {
            return work.apply(em);
        } finally {
            em.close();
        }
    }

    /** The value as text, or the innermost message of what was thrown. */
    private static String outcome(Supplier<Object> value) {
        try {
            return String.valueOf(value.get());
        } catch (RuntimeException thrown) {
            Throwable root = thrown;
            while (root.getCause() != null) {
                root = root.getCause();
            }
            return "error: " + root.getClass().getSimpleName() + ": " + root.getMessage();
        }
    }

    /** "failed" where the call throws, the value otherwise; the message goes to the output, its wording being the framework's. */
    private static String failedOr(Supplier<Object> value) {
        String outcome = outcome(value);
        if (outcome.startsWith("error: ")) {
            System.out.println("ColumnTypeClaimsTest: " + outcome);
            return "failed";
        }
        return outcome;
    }
}
