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
import java.sql.Statement;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.time.OffsetDateTime;
import java.time.ZoneOffset;
import java.util.List;
import java.util.Map;
import java.util.TimeZone;
import java.util.function.Function;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What EclipseLink 5.0.0 with mssql-jdbc 13.4.0 does with a parameter of a query that writes
 * its literals inline - {@code BIND_PARAMETERS false}, which the JPQL builder sets on a query
 * whose grouping key carries a literal (decision 113) -, in a JVM whose zone skips 2025-03-30
 * 02:30 (Europe/Prague). It writes the value of the parameter into the text as well: a temporal
 * one as the JDBC escape of the value converted through java.sql in a zone, which SQL Server
 * reads as a datetime. A time of day is then incompatible with time; more than three digits of
 * the fraction and a year before 1753 are an error; a moment is rounded to three hundredths, or
 * moved out of the skipped hour, also inside {@code cast(:p as datetime)}; a collection fails.
 * The escape of a date and of a moment with an offset is written without the offset in the
 * zone of the conversion, which is not always the default zone of the JVM: in this class run
 * alone a date of 2025 is found and an offset moment of whole seconds is not, after the other
 * temporal claims tests in the same JVM the other way round - so those two are not asserted.
 * Native SQL with the same grouping literal binds each value exactly, so the JPQL builder sends
 * a query that needs the hint and has a temporal parameter there. A string and a character it
 * writes as a literal without the N of a national one, as it writes a string constant, so a
 * character outside the code page of the column's collation is lost; the platform's
 * {@code UseNationalCharacterVaryingTypeForString} does not change the literal. Native SQL
 * binds both exactly, so such a query goes there too; a string constant written in native SQL
 * without N loses the character the same way, with N it keeps it.
 */
@Tag("integration")
class InlineParameterClaimsTest {

    @Entity(name = "ElInlineParameter")
    @Table(name = "ElInlineParameters")
    public static class ElInlineParameter {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "moment")
        private LocalDateTime moment;

        @Column(name = "legacy")
        private LocalDateTime legacy;

        @Column(name = "since")
        private LocalDate since;

        @Column(name = "clock")
        private LocalTime clock;

        @Column(name = "stamp")
        private OffsetDateTime stamp;

        @Column(name = "label")
        private String label;

        @Column(name = "initial")
        private Character initial;
    }

    private static final LocalDateTime SEVEN = LocalDateTime.of(2025, 3, 31, 10, 20, 30, 123_456_700);
    private static final LocalDateTime MILLIS = LocalDateTime.of(2025, 3, 31, 10, 20, 30, 125_000_000);
    private static final LocalDateTime GAP = LocalDateTime.of(2025, 3, 30, 2, 30);
    private static final LocalDateTime LEGACY_MICRO = LocalDateTime.of(2025, 3, 31, 10, 20, 30, 126_700_000);
    private static final LocalDate OLD_DATE = LocalDate.of(1500, 1, 1);
    private static final LocalTime CLOCK = LocalTime.of(8, 30);
    private static final LocalTime CLOCK_SEVEN = LocalTime.of(8, 30, 0, 123_456_700);
    private static final OffsetDateTime STAMP = OffsetDateTime.of(2025, 3, 31, 10, 20, 30, 0, ZoneOffset.ofHours(2));
    private static final OffsetDateTime STAMP_SEVEN = OffsetDateTime.of(2025, 3, 31, 10, 20, 30, 123_456_700, ZoneOffset.ofHours(2));

    private static TimeZone zone;

    private static EntityManagerFactory factory;

    /** Row 1 holds the values with seven digits of the fraction, row 2 the skipped hour and 1500, row 3 whole milliseconds and whole seconds. */
    @BeforeAll
    static void createTheTable() throws Exception {
        zone = TimeZone.getDefault();
        TimeZone.setDefault(TimeZone.getTimeZone("Europe/Prague"));

        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".ElInlineParameters (id int PRIMARY KEY, moment datetime2(7), legacy datetime, "
                    + "since date, clock time(7), stamp datetimeoffset(7), label nvarchar(20), initial nchar(1))");
            statement.execute("INSERT INTO " + schema + ".ElInlineParameters VALUES "
                    + "(1, '2025-03-31T10:20:30.1234567', '2025-03-31T10:20:30.127', '2025-03-31', '08:30:00.1234567', '2025-03-31 10:20:30.1234567 +02:00', N'Žluťoučký', N'ť'), "
                    + "(2, '2025-03-30T02:30:00', '2025-03-30T02:30:00', '1500-01-01', '08:30:00', '1500-01-01 00:00:00 +00:00', N'plain', N'p'), "
                    + "(3, '2025-03-31T10:20:30.125', '2025-03-31T10:20:30.123', '2025-04-01', '08:30:00.125', '2025-03-31 10:20:30 +02:00', NULL, NULL)");
        }

        factory = EclipseLinkBootstrap.build(
                "none",
                InlineParameterClaimsTest.class.getClassLoader(),
                null,
                List.of(ElInlineParameter.class),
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
    void aTimeOfDayIsADatetime() {
        assertThrows(RuntimeException.class, () -> inline("x.clock = :p", CLOCK));
        assertThrows(RuntimeException.class, () -> inline("x.clock = :p", CLOCK_SEVEN));
    }

    @Test
    void aMomentIsRoundedMovedOrRefused() {
        assertThrows(RuntimeException.class, () -> inline("x.moment = :p", SEVEN));
        assertEquals(List.of(), inline("x.moment = :p", MILLIS));
        assertEquals(List.of(), inline("x.moment = :p", GAP));
        assertThrows(RuntimeException.class, () -> inline("x.legacy = cast(:p as datetime)", LEGACY_MICRO));
        assertEquals(List.of(), inline("x.legacy = cast(:p as datetime)", GAP));
        assertThrows(RuntimeException.class, () -> inline("x.moment in :p", List.of(SEVEN, MILLIS)));
    }

    @Test
    void aDateBefore1753IsRefused() {
        assertThrows(RuntimeException.class, () -> inline("x.since = :p", OLD_DATE));
    }

    @Test
    void aMomentWithAnOffsetAndAFineFractionIsRefused() {
        assertThrows(RuntimeException.class, () -> inline("x.stamp = :p", STAMP_SEVEN));
    }

    @Test
    void nativeSqlBindsEachExactly() {
        assertEquals(List.of(2), nativeIds("clock = ?1", CLOCK));
        assertEquals(List.of(1), nativeIds("clock = ?1", CLOCK_SEVEN));
        assertEquals(List.of(1), nativeIds("moment = ?1", SEVEN));
        assertEquals(List.of(3), nativeIds("moment = ?1", MILLIS));
        assertEquals(List.of(2), nativeIds("moment = ?1", GAP));
        assertEquals(List.of(1), nativeIds("legacy = cast(?1 as datetime)", LEGACY_MICRO));
        assertEquals(List.of(2), nativeIds("legacy = cast(?1 as datetime)", GAP));
        assertEquals(List.of(2), nativeIds("since = ?1", OLD_DATE));
        assertEquals(List.of(3), nativeIds("stamp = ?1", STAMP));
        assertEquals(List.of(1), nativeIds("stamp = ?1", STAMP_SEVEN));
        assertEquals(List.of(1), nativeIds("label = ?1", "Žluťoučký"));
        assertEquals(List.of(1), nativeIds("initial = ?1", 'ť'));
        assertEquals(List.of(1, 3), work(em -> em.createNativeQuery(nativeSql("moment in (?1, ?2)"))
                .setParameter(1, SEVEN).setParameter(2, MILLIS).getResultList()));
    }

    @Test
    void aNationalStringLosesItsCharacters() {
        assertEquals(List.of(1), bound("x.label = :p", "Žluťoučký"));
        assertEquals(List.of(), inline("x.label = :p", "Žluťoučký"));
        assertEquals(List.of(1), bound("x.initial = :p", 'ť'));
        assertEquals(List.of(), inline("x.initial = :p", 'ť'));
        assertEquals(List.of(), work(em -> em.createQuery("select x.id from ElInlineParameter x where x.label = 'Žluťoučký' order by x.id")
                .setHint("eclipselink.jdbc.bind-parameters", "false").getResultList()));
        assertEquals(List.of(1), work(em -> em.createQuery("select x.id from ElInlineParameter x where x.label = 'Žluťoučký' order by x.id")
                .getResultList()));
        assertEquals(List.of(), work(em -> em.createNativeQuery(nativeSql("label = 'Žluťoučký'")).getResultList()));
        assertEquals(List.of(1), work(em -> em.createNativeQuery(nativeSql("label = N'Žluťoučký'")).getResultList()));
    }

    /** The platform's switch to national types changes the DDL, not the literal it writes. */
    @Test
    void theNationalTypeOfThePlatformKeepsTheLiteralWithoutN() {
        EntityManagerFactory national = EclipseLinkBootstrap.build(
                "none",
                InlineParameterClaimsTest.class.getClassLoader(),
                null,
                List.of(ElInlineParameter.class),
                Map.of("eclipselink.session.customizer", JoinedHavingClaimsTest.SuiteSchema.class.getName(),
                        "eclipselink.target-database-properties", "UseNationalCharacterVaryingTypeForString=true"));
        try {
            EntityManager manager = national.createEntityManager();
            try {
                assertEquals(List.of(), manager.createQuery("select x.id from ElInlineParameter x where x.label = :p order by x.id")
                        .setParameter("p", "Žluťoučký").setHint("eclipselink.jdbc.bind-parameters", "false").getResultList());
            } finally {
                manager.close();
            }
        } finally {
            national.close();
        }
    }

    private static Object inline(String where, Object value) {
        return work(em -> em.createQuery("select x.id from ElInlineParameter x where " + where + " order by x.id")
                .setParameter("p", value).setHint("eclipselink.jdbc.bind-parameters", "false").getResultList());
    }

    private static Object bound(String where, Object value) {
        return work(em -> em.createQuery("select x.id from ElInlineParameter x where " + where + " order by x.id")
                .setParameter("p", value).getResultList());
    }

    /** The native query with a grouping key that carries a literal, as the escape path writes such a query. */
    private static String nativeSql(String where) {
        return "select id from " + TestDatabase.schemaName() + ".ElInlineParameters where " + where
                + " group by id, case when id = 1 then 'a' else 'b' end order by id";
    }

    private static Object nativeIds(String where, Object value) {
        return work(em -> em.createNativeQuery(nativeSql(where)).setParameter(1, value).getResultList());
    }

    private static <T> T work(Function<EntityManager, T> work) {
        EntityManager em = factory.createEntityManager();
        try {
            return work.apply(em);
        } finally {
            em.close();
        }
    }
}
