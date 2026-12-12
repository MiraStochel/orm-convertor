package cz.stochel.ormconvertor.javatests.hibernate;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertNotEquals;
import static org.junit.jupiter.api.Assertions.assertThrows;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestSchema;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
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
import java.util.TimeZone;
import org.hibernate.Session;
import org.hibernate.SessionFactory;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What Hibernate 7.4.5 hands SQL Server for a temporal constant (decision 235), in a JVM whose
 * zone has a daylight saving time: Europe/Prague, where 2025-03-30 02:30 does not exist. The
 * JDBC escapes it reads through the types of java.sql in that zone: a moment in the skipped
 * hour is written an hour later, a moment with an offset as the local time without its offset;
 * the timestamp escape is typed datetimeoffset, so a projection over it comes back moved by
 * the zone's offset, and is cut to six digits of the fraction; the time escape loses its
 * fraction. A string beside a temporal attribute it refuses. The conversion of the text into
 * the Java type reaches SQL Server as the conversion into datetime2(7), date, time and
 * datetimeoffset(7) with the text unchanged and carries the value whole, under any language of
 * the connection - which is what the JPQL builder writes.
 */
@Tag("integration")
class TemporalConstantClaimsTest {

    @Entity(name = "HbTemporalConstant")
    @Table(name = "HbTemporalConstants")
    public static class HbTemporalConstant {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "moment")
        private LocalDateTime moment;

        @Column(name = "since")
        private LocalDate since;

        @Column(name = "clock")
        private LocalTime clock;

        @Column(name = "stamp")
        private OffsetDateTime stamp;

        @Column(name = "missing")
        private LocalDateTime missing;
    }

    private static TimeZone zone;

    private static SessionFactory factory;

    /** The rows of eclipselink/TemporalConstantClaimsTest. */
    @BeforeAll
    static void createTheTable() throws Exception {
        zone = TimeZone.getDefault();
        TimeZone.setDefault(TimeZone.getTimeZone("Europe/Prague"));

        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".HbTemporalConstants (id int PRIMARY KEY, moment datetime2(7), "
                    + "since date, clock time(7), stamp datetimeoffset(7), missing datetime2(7))");
            statement.execute("INSERT INTO " + schema + ".HbTemporalConstants VALUES "
                    + "(1, '2025-03-31T10:20:30.1250000', '2025-03-31', '08:30:00.5', NULL, NULL), "
                    + "(2, '2025-03-31T10:20:30.1260000', '2025-04-01', '08:30:00', NULL, NULL), "
                    + "(3, '2025-03-31T10:20:30.1240000', '2025-03-30', '08:29:59', NULL, NULL), "
                    + "(4, '2025-03-30T02:30:00', '2025-03-30', '02:30:00', '2025-03-30 02:30:00.1234567 +01:00', NULL)");
        }

        factory = HibernateBootstrap.build("none", HbTemporalConstant.class);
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
    void theEscapesAreReadInTheZoneOfTheJvm() {
        assertEquals(List.of(), ids("x.moment = {ts '2025-03-30 02:30:00'}"));
        assertEquals(List.of(), ids("x.stamp = {ts '2025-03-30 02:30:00.1234567+01:00'}"));
        assertNotEquals(
                LocalDateTime.of(2025, 3, 31, 10, 20, 30, 125_000_000),
                value("select coalesce(x.missing, {ts '2025-03-31 10:20:30.125'}) from HbTemporalConstant x where x.id = 1"));
    }

    @Test
    void theEscapesLoseDigitsOfTheFraction() {
        assertEquals(List.of(1, 2), ids("x.moment >= {ts '2025-03-31 10:20:30.1250001'}"));
        assertEquals(List.of(3, 4), ids("x.clock < {t '08:30:00.5'}"));
    }

    @Test
    void aStringIsRefused() {
        assertThrows(RuntimeException.class, () -> ids("x.moment = '2025-03-31T10:20:30.125'"));
    }

    @Test
    void aConversionIntoTheJavaTypeCarriesTheValueWhole() {
        assertEquals(List.of(1), ids("x.moment = cast('2025-03-31T10:20:30.125' as LocalDateTime)"));
        assertEquals(List.of(2), ids("x.moment >= cast('2025-03-31T10:20:30.1250001' as LocalDateTime)"));
        assertEquals(List.of(1, 2), ids("x.moment in (cast('2025-03-31T10:20:30.125' as LocalDateTime), cast('2025-03-31T10:20:30.126' as LocalDateTime))"));
        assertEquals(List.of(4), ids("x.moment = cast('2025-03-30T02:30:00' as LocalDateTime)"));
        assertEquals(List.of(1, 2, 3, 4), ids("x.since > cast('1500-01-01' as LocalDate)"));
        assertEquals(List.of(2, 3, 4), ids("x.clock < cast('08:30:00.5' as LocalTime)"));
        assertEquals(List.of(4), ids("x.stamp = cast('2025-03-30 02:30:00.1234567 +01:00' as OffsetDateTime)"));
        assertEquals(List.of(1, 2, 3), ids("timestampdiff(hour, cast('2025-03-31T08:20:30' as LocalDateTime), x.moment) = 2"));
        assertEquals(List.of(), britishIds("x.moment > cast('2025-04-03T10:20:30' as LocalDateTime)"));

        assertEquals(
                LocalDateTime.of(2025, 3, 31, 10, 20, 30, 125_000_100),
                value("select coalesce(x.missing, cast('2025-03-31T10:20:30.1250001' as LocalDateTime)) from HbTemporalConstant x where x.id = 1"));
        assertEquals(
                LocalTime.of(8, 30, 0, 500_000_000),
                value("select cast('08:30:00.5' as LocalTime) from HbTemporalConstant x where x.id = 1"));
        assertEquals(
                OffsetDateTime.of(2025, 3, 31, 10, 20, 30, 123_456_700, ZoneOffset.ofHours(1)),
                value("select cast('2025-03-31 10:20:30.1234567 +01:00' as OffsetDateTime) from HbTemporalConstant x where x.id = 1"));
    }

    private static List<Integer> ids(String where) {
        try (Session session = factory.openSession()) {
            return session.createSelectionQuery("select x.id from HbTemporalConstant x where " + where + " order by x.id", Integer.class)
                    .getResultList();
        }
    }

    /** Under a language whose DATEFORMAT reads year, day, month, in one transaction so that one connection holds it. */
    private static List<Integer> britishIds(String where) {
        try (Session session = factory.openSession()) {
            session.beginTransaction();
            try {
                session.doWork(connection -> {
                    try (Statement statement = connection.createStatement()) {
                        statement.execute("SET LANGUAGE British");
                    }
                });
                return session.createSelectionQuery("select x.id from HbTemporalConstant x where " + where + " order by x.id", Integer.class)
                        .getResultList();
            } finally {
                session.getTransaction().rollback();
            }
        }
    }

    private static Object value(String hql) {
        try (Session session = factory.openSession()) {
            return session.createQuery(hql, Object.class).getSingleResult();
        }
    }
}
