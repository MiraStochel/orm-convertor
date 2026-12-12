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
import java.sql.Timestamp;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.time.OffsetDateTime;
import java.time.ZoneOffset;
import java.util.List;
import java.util.Map;
import java.util.TimeZone;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What EclipseLink 5.0.0 hands SQL Server for a temporal constant (decision 235), in a JVM
 * whose zone has a daylight saving time: Europe/Prague, where 2025-03-30 02:30 does not exist.
 * The JDBC escapes of JPQL reach the server unchanged and it reads each as a datetime: a
 * fraction rounded to three hundredths, more than three digits and a year before 1753 an
 * error, a time of day incompatible with time. A string it converts by the attribute and binds,
 * but once the query writes its literals inline (decision 113) it writes the escape again. The
 * conversion of the text into a type of SQL Server, whose name it hands through, carries the
 * value whole - bound or inline, under any language of the connection -, except in a value list
 * of a query that writes its literals inline, whose members it converts into the escape inside
 * the conversion as well. So the JPQL builder writes the conversion and sends that one case to
 * native SQL.
 */
@Tag("integration")
class TemporalConstantClaimsTest {

    @Entity(name = "ElTemporalConstant")
    @Table(name = "ElTemporalConstants")
    public static class ElTemporalConstant {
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

    private static final String BIND_PARAMETERS = "eclipselink.jdbc.bind-parameters";

    private static TimeZone zone;

    private static EntityManagerFactory factory;

    /**
     * Rows 1 to 3 lie a ten-thousandth of a second apart around 10:20:30.125, row 4 in the hour
     * Prague skips; the times of day of rows 1 and 2 differ by half a second, row 4 alone has a
     * moment with an offset; no row has the last moment.
     */
    @BeforeAll
    static void createTheTable() throws Exception {
        zone = TimeZone.getDefault();
        TimeZone.setDefault(TimeZone.getTimeZone("Europe/Prague"));

        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".ElTemporalConstants (id int PRIMARY KEY, moment datetime2(7), "
                    + "since date, clock time(7), stamp datetimeoffset(7), missing datetime2(7))");
            statement.execute("INSERT INTO " + schema + ".ElTemporalConstants VALUES "
                    + "(1, '2025-03-31T10:20:30.1250000', '2025-03-31', '08:30:00.5', NULL, NULL), "
                    + "(2, '2025-03-31T10:20:30.1260000', '2025-04-01', '08:30:00', NULL, NULL), "
                    + "(3, '2025-03-31T10:20:30.1240000', '2025-03-30', '08:29:59', NULL, NULL), "
                    + "(4, '2025-03-30T02:30:00', '2025-03-30', '02:30:00', '2025-03-30 02:30:00.1234567 +01:00', NULL)");
        }

        factory = EclipseLinkBootstrap.build(
                "none",
                TemporalConstantClaimsTest.class.getClassLoader(),
                null,
                List.of(ElTemporalConstant.class),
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
    void theEscapesAreDatetimesOfSqlServer() {
        assertEquals(List.of(), ids("x.moment = {ts '2025-03-31 10:20:30.125'}", true));
        assertThrows(RuntimeException.class, () -> ids("x.moment > {ts '2025-03-31 10:20:30.1255'}", true));
        assertThrows(RuntimeException.class, () -> ids("x.since > {d '1500-01-01'}", true));
        assertThrows(RuntimeException.class, () -> ids("x.clock = {t '08:30:00'}", true));
    }

    @Test
    void aStringIsWrittenAsTheEscapeOnceTheLiteralsAreInline() {
        assertEquals(List.of(1), ids("x.moment = '2025-03-31T10:20:30.125'", true));
        assertEquals(List.of(), ids("x.moment = '2025-03-31T10:20:30.125'", false));
        assertEquals(List.of(), ids("x.moment = '2025-03-30T02:30:00'", false));
    }

    @Test
    void theJavaTypeNamesReachSqlServer() {
        assertThrows(RuntimeException.class, () -> ids("x.moment = cast('2025-03-31T10:20:30.125' as LocalDateTime)", true));
    }

    @Test
    void aConversionIntoATypeOfSqlServerCarriesTheValueWhole() {
        for (boolean bound : new boolean[] {true, false}) {
            assertEquals(List.of(1), ids("x.moment = cast('2025-03-31T10:20:30.125' as datetime2)", bound));
            assertEquals(List.of(2), ids("x.moment >= cast('2025-03-31T10:20:30.1250001' as datetime2)", bound));
            assertEquals(List.of(1), ids("x.moment between cast('2025-03-31T10:20:30.1245' as datetime2) and cast('2025-03-31T10:20:30.1255' as datetime2)", bound));
            assertEquals(List.of(4), ids("x.moment = cast('2025-03-30T02:30:00' as datetime2)", bound));
            assertEquals(List.of(1, 2, 3, 4), ids("coalesce(x.missing, cast('2025-03-31T10:20:30.1250001' as datetime2)) = cast('2025-03-31T10:20:30.1250001' as datetime2)", bound));
            assertEquals(List.of(1, 2, 3, 4), ids("x.since > cast('1500-01-01' as date)", bound));
            assertEquals(List.of(2, 3, 4), ids("x.clock < cast('08:30:00.5' as time)", bound));
            assertEquals(List.of(1), ids("x.clock > cast('08:30:00.0000001' as time)", bound));
            assertEquals(List.of(4), ids("x.stamp = cast('2025-03-30 02:30:00.1234567 +01:00' as datetimeoffset)", bound));
        }

        assertEquals(List.of(), britishIds("x.moment > cast('2025-04-03T10:20:30' as datetime2)"));
        assertEquals(
                LocalDateTime.of(2025, 3, 31, 10, 20, 30, 125_000_100),
                ((Timestamp) value("select coalesce(x.missing, cast('2025-03-31T10:20:30.1250001' as datetime2)) from ElTemporalConstant x where x.id = 1")).toLocalDateTime());
        assertEquals(
                OffsetDateTime.of(2025, 3, 31, 10, 20, 30, 123_456_700, ZoneOffset.ofHours(1)),
                value("select cast('2025-03-31 10:20:30.1234567 +01:00' as datetimeoffset) from ElTemporalConstant x where x.id = 1"));
    }

    @Test
    void aValueListIsConvertedIntoTheEscapeOnceTheLiteralsAreInline() {
        String in = "x.moment in (cast('2025-03-31T10:20:30.125' as datetime2), cast('2025-03-31T10:20:30.126' as datetime2))";
        assertEquals(List.of(1, 2), ids(in, true));
        assertEquals(List.of(), ids(in, false));
    }

    private static List<?> ids(String where, boolean bound) {
        EntityManager manager = factory.createEntityManager();
        try {
            var query = manager.createQuery("select x.id from ElTemporalConstant x where " + where + " order by x.id");
            if (!bound) {
                query.setHint(BIND_PARAMETERS, "false");
            }
            return query.getResultList();
        } finally {
            manager.close();
        }
    }

    /** Under a language whose DATEFORMAT reads year, day, month, in one transaction so that one connection holds it. */
    private static List<?> britishIds(String where) {
        EntityManager manager = factory.createEntityManager();
        try {
            manager.getTransaction().begin();
            manager.createNativeQuery("SET LANGUAGE British").executeUpdate();
            return manager.createQuery("select x.id from ElTemporalConstant x where " + where + " order by x.id").getResultList();
        } finally {
            if (manager.getTransaction().isActive()) {
                manager.getTransaction().rollback();
            }
            manager.close();
        }
    }

    private static Object value(String jpql) {
        EntityManager manager = factory.createEntityManager();
        try {
            return manager.createQuery(jpql).getSingleResult();
        } finally {
            manager.close();
        }
    }
}
