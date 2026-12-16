package cz.stochel.ormconvertor.javatests.hibernate;

import static org.junit.jupiter.api.Assertions.assertEquals;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestSchema;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.sql.Connection;
import java.sql.Statement;
import java.time.Duration;
import java.time.LocalTime;
import java.time.format.DateTimeFormatter;
import java.util.Map;
import java.util.UUID;
import java.util.function.Function;
import java.util.function.Supplier;
import org.hibernate.SessionFactory;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * Which Java type Hibernate 7.4.5 with mssql-jdbc 13.4.0 reads a column of SQL Server into
 * (decision 254). A {@code byte} over a tinyint is signed: 200 comes back as -56 without a word,
 * where a {@code short} holds every value the column holds and binds one as a parameter. A
 * {@code Duration} over a time is a number to Hibernate: reading the entity fails and a bound
 * Duration is refused, where a {@code LocalTime} reads the time of day and its ISO text converted in the query finds it (decisions 236 and 237).
 * A {@code UUID} over a uniqueidentifier Hibernate reads and binds itself.
 */
@Tag("integration")
class ColumnTypeClaimsTest {

    @Entity(name = "HbByteColumn")
    @Table(name = "HbColumnTypes")
    public static class HbByteColumn {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "points")
        private byte points;
    }

    @Entity(name = "HbShortColumn")
    @Table(name = "HbColumnTypes")
    public static class HbShortColumn {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "points")
        private short points;
    }

    @Entity(name = "HbDurationColumn")
    @Table(name = "HbColumnTypes")
    public static class HbDurationColumn {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "doors")
        private Duration doors;
    }

    @Entity(name = "HbClockColumn")
    @Table(name = "HbColumnTypes")
    public static class HbClockColumn {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "doors")
        private LocalTime doors;
    }

    @Entity(name = "HbUuidColumn")
    @Table(name = "HbColumnTypes")
    public static class HbUuidColumn {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "ref")
        private UUID ref;
    }

    private static final String VALUE = "6F9619FF-8B86-D011-B42D-00C04FC964FF";

    private static SessionFactory factory;

    /** Row 1 a tinyint above 127, doors at 18:30 and a GUID; row 2 below it, at 19:00, another GUID. */
    @BeforeAll
    static void createTheTable() throws Exception {
        TestSchema.create();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + TestDatabase.schemaName() + ".HbColumnTypes (id int PRIMARY KEY, points tinyint, doors time(0), ref uniqueidentifier)");
            statement.execute("INSERT INTO " + TestDatabase.schemaName() + ".HbColumnTypes VALUES "
                    + "(1, 200, '18:30:00', '" + VALUE + "'), (2, 100, '19:00:00', NEWID())");
        }

        factory = HibernateBootstrap.build("none", Map.of(),
                HbByteColumn.class, HbShortColumn.class, HbDurationColumn.class, HbClockColumn.class, HbUuidColumn.class);
    }

    @AfterAll
    static void dropTheTable() throws Exception {
        if (factory != null) {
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
                "byte read: " + outcome(() -> work(em -> em.find(HbByteColumn.class, 1).points)),
                "short read: " + outcome(() -> work(em -> em.find(HbShortColumn.class, 1).points)),
                "short bound: " + outcome(() -> work(em -> em.createQuery("select x.id from HbShortColumn x where x.points = :p")
                        .setParameter("p", (short) 200).getResultList()))));
    }

    @Test
    void aDurationOverATimeFailsAndALocalTimeReadsIt() {
        assertEquals("""
                duration read: failed
                duration bound: failed
                clock read: 18:30
                clock bound as text: [1]""", String.join("\n",
                "duration read: " + failedOr(() -> work(em -> em.find(HbDurationColumn.class, 1).doors)),
                "duration bound: " + failedOr(() -> work(em -> em.createQuery("select x.id from HbDurationColumn x where x.doors = :p")
                        .setParameter("p", Duration.ofHours(18).plusMinutes(30)).getResultList())),
                "clock read: " + outcome(() -> work(em -> em.find(HbClockColumn.class, 1).doors)),
                "clock bound as text: " + outcome(() -> work(em -> em.createQuery("select x.id from HbClockColumn x where x.doors = cast(:p as LocalTime)")
                        .setParameter("p", DateTimeFormatter.ISO_LOCAL_TIME.format(LocalTime.of(18, 30))).getResultList()))));
    }

    @Test
    void aUuidOverAUniqueidentifierIsReadAndBound() {
        assertEquals("""
                uuid read: 6f9619ff-8b86-d011-b42d-00c04fc964ff
                uuid bound: [1]""", String.join("\n",
                "uuid read: " + outcome(() -> work(em -> em.find(HbUuidColumn.class, 1).ref)),
                "uuid bound: " + outcome(() -> work(em -> em.createQuery("select x.id from HbUuidColumn x where x.ref = :p")
                        .setParameter("p", UUID.fromString(VALUE)).getResultList()))));
    }

    private static <T> T work(Function<EntityManager, T> work) {
        EntityManager em = factory.createEntityManager();
        try {
            return work.apply(em);
        } finally {
            em.close();
        }
    }

    /** The value as text, or the innermost message of what was thrown. */
    static String outcome(Supplier<Object> value) {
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

    /** "failed" where the call throws, the value otherwise - the message of a failure is the framework's and may change wording. */
    static String failedOr(Supplier<Object> value) {
        String outcome = outcome(value);
        if (outcome.startsWith("error: ")) {
            System.out.println("ColumnTypeClaimsTest: " + outcome);
            return "failed";
        }
        return outcome;
    }
}
