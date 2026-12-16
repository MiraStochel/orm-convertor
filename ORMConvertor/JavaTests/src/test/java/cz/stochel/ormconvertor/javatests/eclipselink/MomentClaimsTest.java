package cz.stochel.ormconvertor.javatests.eclipselink;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertThrows;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestSchema;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.EntityManager;
import jakarta.persistence.EntityManagerFactory;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.sql.Connection;
import java.sql.ResultSet;
import java.sql.Statement;
import java.sql.Timestamp;
import java.time.LocalDateTime;
import java.time.OffsetDateTime;
import java.time.ZoneOffset;
import java.time.format.DateTimeFormatter;
import java.util.List;
import java.util.Map;
import java.util.TimeZone;
import java.util.function.Function;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What EclipseLink 5.0.0 with mssql-jdbc 13.4.0 does with a moment and a moment with an offset
 * (decision 237), in a JVM whose zone skips 2025-03-30 02:30 (Europe/Prague). A LocalDateTime
 * it binds and writes whole, but reads through java.sql.Timestamp in that zone: a moment in the
 * skipped hour comes back moved by it, in the entity and from native SQL alike. The driver binds
 * a moment as a datetime2, which SQL Server compares with a datetime column only after
 * converting the column, so the value the column holds is not found; {@code cast(:p as datetime)}
 * reaches the server as written and finds it, a fraction finer than a millisecond and the
 * skipped hour included. An OffsetDateTime before 1582-10-15 it binds and writes through the
 * Julian calendar - not found, stored nine days early - and reads whole; a text in its place
 * JPQL refuses, because the parameter takes the attribute's type.
 */
@Tag("integration")
class MomentClaimsTest {

    @Entity(name = "ElMoment")
    @Table(name = "ElMoments")
    public static class ElMoment {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "moment")
        private LocalDateTime moment;

        @Column(name = "legacy")
        private LocalDateTime legacy;

        @Column(name = "stamp")
        private OffsetDateTime stamp;
    }

    private static final LocalDateTime GAP = LocalDateTime.of(2025, 3, 30, 2, 30);
    private static final LocalDateTime MOVED = LocalDateTime.of(2025, 3, 30, 3, 30);
    private static final LocalDateTime LEGACY = LocalDateTime.of(2025, 3, 31, 10, 20, 30, 127_000_000);
    private static final LocalDateTime LEGACY_MICRO = LocalDateTime.of(2025, 3, 31, 10, 20, 30, 126_700_000);
    private static final OffsetDateTime OLD = OffsetDateTime.of(1500, 1, 1, 0, 0, 0, 0, ZoneOffset.UTC);

    private static TimeZone zone;

    private static EntityManagerFactory factory;

    /** Row 1 a datetime off the millisecond grid, row 2 the skipped hour and an offset moment of 1500. */
    @BeforeAll
    static void createTheTable() throws Exception {
        zone = TimeZone.getDefault();
        TimeZone.setDefault(TimeZone.getTimeZone("Europe/Prague"));

        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".ElMoments (id int PRIMARY KEY, moment datetime2(7), legacy datetime, stamp datetimeoffset(7))");
            statement.execute("INSERT INTO " + schema + ".ElMoments VALUES "
                    + "(1, '2025-03-31T10:20:30.1234567', '2025-03-31T10:20:30.127', '2025-03-31 10:20:30.1234567 +02:00'), "
                    + "(2, '2025-03-30T02:30:00', '2025-03-30T02:30:00', '1500-01-01 00:00:00 +00:00')");
        }

        factory = EclipseLinkBootstrap.build(
                "none",
                MomentClaimsTest.class.getClassLoader(),
                null,
                List.of(ElMoment.class),
                Map.of("eclipselink.session.customizer", JoinedHavingClaimsTest.SuiteSchema.class.getName()));
    }

    @AfterAll
    static void dropTheTable() throws Exception {
        try {
            if (factory != null) {
                factory.close();
            }
            TestSchema.drop();
        } finally {
            TimeZone.setDefault(zone);
        }
    }

    @Test
    void aMomentInTheSkippedHourIsBoundAndWrittenWholeButReadMoved() throws Exception {
        assertEquals(List.of(2), ids("x.moment = :p", GAP));
        assertEquals(List.of(2), nativeIds("moment = ?1", GAP));
        assertEquals(MOVED, work(em -> em.find(ElMoment.class, 2).moment));
        assertEquals(MOVED, ((Timestamp) work(em -> em.createNativeQuery(
                "select moment from " + TestDatabase.schemaName() + ".ElMoments where id = 2").getSingleResult())).toLocalDateTime());
        assertEquals("2025-03-30T02:30:00", persisted("moment", 126));
    }

    @Test
    void aBoundMomentDoesNotFindTheValueADatetimeHolds() {
        assertEquals(List.of(), ids("x.legacy = :p", LEGACY));
    }

    @Test
    void theConversionIntoDatetimeFindsIt() {
        assertEquals(List.of(1), ids("x.legacy = cast(:p as datetime)", LEGACY));
        assertEquals(List.of(1), ids("x.legacy = cast(:p as datetime)", LEGACY_MICRO));
        assertEquals(List.of(2), ids("x.legacy = cast(:p as datetime)", GAP));
        assertEquals(List.of(1), nativeIds("legacy = cast(?1 as datetime)", LEGACY));
    }

    /**
     * A moment the query tests for NULL (decision 241) against a datetime column: the conversion
     * into a datetime stands in the test too, bound to the value or to null (decisions 237 and 241).
     */
    @Test
    void aMomentTestedForNullIsConvertedInTheTestToo() {
        String jpql = "cast(:p as datetime) is null or x.legacy = cast(:p as datetime)";
        String sql = "cast(?1 as datetime) is null or legacy = cast(?1 as datetime)";
        assertEquals("""
                jpql, null: [1, 2]
                jpql, value: [1]
                native, null: [1, 2]
                native, value: [1]""", String.join("\n",
                "jpql, null: " + outcome(() -> ids(jpql, null)),
                "jpql, value: " + outcome(() -> ids(jpql, LEGACY)),
                "native, null: " + outcome(() -> nativeIds(sql, null)),
                "native, value: " + outcome(() -> nativeIds(sql, LEGACY))));
    }

    private static String outcome(java.util.function.Supplier<Object> value) {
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

    @Test
    void anOffsetBefore1582IsBoundAndWrittenThroughTheJulianCalendar() throws Exception {
        assertEquals(List.of(), ids("x.stamp = :p", OLD));
        assertEquals(OLD, work(em -> em.find(ElMoment.class, 2).stamp));
        assertEquals("1499-12-23T00:00:00Z", persisted("stamp", 127));
        assertThrows(RuntimeException.class, () -> ids("x.stamp = cast(:p as datetimeoffset)", DateTimeFormatter.ISO_OFFSET_DATE_TIME.format(OLD)));
    }

    private static Object ids(String where, Object value) {
        return work(em -> em.createQuery("select x.id from ElMoment x where " + where + " order by x.id").setParameter("p", value).getResultList());
    }

    private static Object nativeIds(String where, Object value) {
        return work(em -> em.createNativeQuery("select id from " + TestDatabase.schemaName() + ".ElMoments where " + where + " order by id")
                .setParameter(1, value).getResultList());
    }

    private static <T> T work(Function<EntityManager, T> work) {
        EntityManager em = factory.createEntityManager();
        try {
            return work.apply(em);
        } finally {
            em.close();
        }
    }

    /** The moment of the skipped hour and the offset moment of 1500 persisted, one column read back as SQL Server holds it. */
    private static String persisted(String column, int style) throws Exception {
        work(em -> {
            em.getTransaction().begin();
            ElMoment row = new ElMoment();
            row.id = 100;
            row.moment = GAP;
            row.stamp = OLD;
            em.persist(row);
            em.getTransaction().commit();
            return null;
        });

        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            try (ResultSet rows = statement.executeQuery(
                    "SELECT CONVERT(varchar(40), " + column + ", " + style + ") FROM " + TestDatabase.schemaName() + ".ElMoments WHERE id = 100")) {
                rows.next();
                return rows.getString(1);
            } finally {
                statement.execute("DELETE FROM " + TestDatabase.schemaName() + ".ElMoments WHERE id = 100");
            }
        }
    }
}
