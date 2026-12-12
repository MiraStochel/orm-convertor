package cz.stochel.ormconvertor.javatests.hibernate;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertThrows;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestSchema;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.sql.Connection;
import java.sql.Statement;
import java.time.Duration;
import java.time.OffsetDateTime;
import java.util.List;
import java.util.UUID;
import org.hibernate.Session;
import org.hibernate.SessionFactory;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What Hibernate 7.4.5 makes of a constant of a date and time with an offset, a GUID and a
 * duration (decision 233). A string beside any of the three it refuses. A moment with an
 * offset it compares as an instant in the timestamp escape with the offset joined to the
 * time - in a JVM in UTC, as this suite runs; in another zone it writes the local time without
 * the offset (TemporalConstantClaimsTest), so the JPQL visitor writes the conversion into
 * OffsetDateTime instead (decision 235). A UUID has no literal in HQL - a string is
 * refused, a cast into UUID unknown -, and the literal of a duration is a count of
 * nanoseconds, which matches only the number Duration is stored as and not the time of
 * decision 233; so the descriptor leaves both out, and native SQL, in which SQL Server
 * converts the quoted constant, returns the rows.
 */
@Tag("integration")
class TypedConstantClaimsTest {

    @Entity(name = "HbTypedConstant")
    @Table(name = "HbTypedConstants")
    public static class HbTypedConstant {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "stamp")
        private OffsetDateTime stamp;

        @Column(name = "token")
        private UUID token;

        @Column(name = "waited")
        private Duration waited;

        @Column(name = "elapsed")
        private Duration elapsed;
    }

    private static final String GUID = "6f9619ff-8b86-d011-b42d-00c04fc964ff";

    private static SessionFactory factory;

    /**
     * Row 2 is after 10:00 +01:00 by its instant and by its wall clock, row 3 by its instant
     * only (09:30 -02:00 is 11:30 UTC), row 1 by neither; row 2 carries the GUID; row 1 alone
     * waited under an hour and a half, as a time and as nanoseconds.
     */
    @BeforeAll
    static void createTheTable() throws Exception {
        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".HbTypedConstants (id int PRIMARY KEY, stamp datetimeoffset(7), "
                    + "token uniqueidentifier, waited time(7), elapsed numeric(21,0))");
            statement.execute("INSERT INTO " + schema + ".HbTypedConstants VALUES "
                    + "(1, '2025-03-31 08:00:00 +01:00', '00000000-0000-0000-0000-000000000001', '01:00:00', 3600000000000), "
                    + "(2, '2025-03-31 10:20:30 +01:00', '" + GUID + "', '01:30:00', 5400000000000), "
                    + "(3, '2025-03-31 09:30:00 -02:00', 'ffffffff-ffff-ffff-ffff-ffffffffffff', '02:00:00', 7200000000000)");
        }

        factory = HibernateBootstrap.build("none", HbTypedConstant.class);
    }

    @AfterAll
    static void dropTheTable() throws Exception {
        if (factory != null) {
            factory.close();
        }
        TestSchema.drop();
    }

    @Test
    void aStringBesideAnyOfTheThreeIsRefused() {
        assertThrows(RuntimeException.class, () -> ids("x.stamp > '2025-03-31 10:00:00 +01:00'"));
        assertThrows(RuntimeException.class, () -> ids("x.stamp > '2025-03-31T10:00:00+01:00'"));
        assertThrows(RuntimeException.class, () -> ids("x.token = '" + GUID + "'"));
        assertThrows(RuntimeException.class, () -> ids("x.waited < '01:30:00'"));
    }

    @Test
    void theTimestampEscapeWithAnOffsetComparesTheInstant() {
        assertEquals(List.of(2, 3), ids("x.stamp > {ts '2025-03-31 10:00:00+01:00'}"));
        assertEquals(List.of(2, 3), ids("x.stamp > {ts '2025-03-31 10:00:00.5+01:00'}"));
        assertEquals(List.of(2, 3), ids("coalesce(x.stamp, {ts '2025-03-31 10:00:00+01:00'}) > {ts '2025-03-31 10:00:00+01:00'}"));
    }

    @Test
    void aUuidHasNoLiteral() {
        assertThrows(RuntimeException.class, () -> ids("x.token = cast('" + GUID + "' as UUID)"));
    }

    @Test
    void theLiteralOfADurationIsACountOfNanoseconds() {
        assertEquals(List.of(1), ids("x.elapsed < 90 minute"));
        assertThrows(RuntimeException.class, () -> ids("x.waited < 90 minute"));
    }

    @Test
    void nativeSqlConvertsTheQuotedConstant() {
        assertEquals(List.of(2, 3), nativeIds("stamp > '2025-03-31 10:00:00 +01:00'"));
        assertEquals(List.of(2), nativeIds("token = '" + GUID + "'"));
        assertEquals(List.of(1), nativeIds("waited < '01:30:00'"));
    }

    private static List<Integer> ids(String where) {
        try (Session session = factory.openSession()) {
            return session.createSelectionQuery("select x.id from HbTypedConstant x where " + where + " order by x.id", Integer.class)
                    .getResultList();
        }
    }

    private static List<Integer> nativeIds(String where) {
        try (Session session = factory.openSession()) {
            return session.createNativeQuery(
                            "SELECT id FROM " + TestDatabase.schemaName() + ".HbTypedConstants WHERE " + where + " ORDER BY id", Integer.class)
                    .getResultList();
        }
    }
}
