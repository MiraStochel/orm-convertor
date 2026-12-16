package cz.stochel.ormconvertor.javatests.hibernate;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertThrows;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestSchema;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.sql.Connection;
import java.sql.ResultSet;
import java.sql.Statement;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.OffsetDateTime;
import java.time.ZoneOffset;
import java.time.format.DateTimeFormatter;
import java.util.List;
import java.util.Map;
import java.util.TimeZone;
import java.util.function.Function;
import org.hibernate.SessionFactory;
import org.hibernate.annotations.JdbcType;
import org.hibernate.type.descriptor.jdbc.LocalDateTimeJdbcType;
import org.hibernate.type.descriptor.jdbc.OffsetDateTimeJdbcType;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What Hibernate 7.4.5 with mssql-jdbc 13.4.0 does with a moment, a date and a moment with an
 * offset (decision 237), in a JVM whose zone has a daylight saving time: Europe/Prague, which
 * skips 2025-03-30 02:30. A LocalDateTime it binds, reads and writes through java.sql.Timestamp
 * in that zone, so a moment in the skipped hour is moved by it - bound, read in the entity and
 * by native SQL, written; {@code hibernate.type.java_time_use_direct_jdbc} and
 * {@code @JdbcType(LocalDateTimeJdbcType.class)} mend the entity and JPQL but not native SQL, and
 * the ISO text converted in the query mends the parameter in both. The text has to carry the
 * seconds: SQL Server reads {@code 2025-03-30T02:30} as no datetime2. A seven-digit fraction and
 * a LocalDate, of the year 1500 as well, it carries whole. The driver binds a moment as a
 * datetime2, which SQL Server compares with a datetime column only after converting the column,
 * so the value the column holds - three hundredths of a second - is not found; HQL has no name
 * for datetime and refuses {@code sql('cast(? as datetime)', :p)} in a comparison, native SQL
 * converts the text through a datetime2 into a datetime and finds it. An OffsetDateTime before
 * 1582-10-15 goes through the Julian calendar: bound it is not found and written it is stored
 * nine days early, with the JDBC type of java.time as well; the converted text finds it.
 */
@Tag("integration")
class MomentClaimsTest {

    @Entity(name = "HbMoment")
    @Table(name = "HbMoments")
    public static class HbMoment {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "moment")
        private LocalDateTime moment;

        @Column(name = "legacy")
        private LocalDateTime legacy;

        @Column(name = "since")
        private LocalDate since;

        @Column(name = "stamp")
        private OffsetDateTime stamp;
    }

    @Entity(name = "HbTypedMoment")
    @Table(name = "HbMoments")
    public static class HbTypedMoment {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "moment")
        @JdbcType(LocalDateTimeJdbcType.class)
        private LocalDateTime moment;

        @Column(name = "legacy")
        @JdbcType(LocalDateTimeJdbcType.class)
        private LocalDateTime legacy;

        @Column(name = "since")
        private LocalDate since;

        @Column(name = "stamp")
        @JdbcType(OffsetDateTimeJdbcType.class)
        private OffsetDateTime stamp;
    }

    private static final LocalDateTime FINE = LocalDateTime.of(2025, 3, 31, 10, 20, 30, 123_456_700);
    private static final LocalDateTime GAP = LocalDateTime.of(2025, 3, 30, 2, 30);
    private static final LocalDateTime MOVED = LocalDateTime.of(2025, 3, 30, 3, 30);
    private static final LocalDateTime LEGACY = LocalDateTime.of(2025, 3, 31, 10, 20, 30, 127_000_000);
    private static final LocalDateTime LEGACY_MICRO = LocalDateTime.of(2025, 3, 31, 10, 20, 30, 126_700_000);
    private static final OffsetDateTime OLD = OffsetDateTime.of(1500, 1, 1, 0, 0, 0, 0, ZoneOffset.UTC);
    private static final OffsetDateTime OLD_PLUS = OffsetDateTime.of(1500, 1, 1, 10, 0, 0, 0, ZoneOffset.ofHours(2));

    private static TimeZone zone;

    private static SessionFactory plain;

    private static SessionFactory direct;

    /** Row 1 a fine fraction, row 2 the skipped hour and the year 1500, row 3 the year 1500 at +02:00 and the first day. */
    @BeforeAll
    static void createTheTable() throws Exception {
        zone = TimeZone.getDefault();
        TimeZone.setDefault(TimeZone.getTimeZone("Europe/Prague"));

        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".HbMoments (id int PRIMARY KEY, moment datetime2(7), legacy datetime, since date, stamp datetimeoffset(7))");
            statement.execute("INSERT INTO " + schema + ".HbMoments VALUES "
                    + "(1, '2025-03-31T10:20:30.1234567', '2025-03-31T10:20:30.127', '2025-03-31', '2025-03-31 10:20:30.1234567 +02:00'), "
                    + "(2, '2025-03-30T02:30:00', '2025-03-30T02:30:00', '1500-01-01', '1500-01-01 00:00:00 +00:00'), "
                    + "(3, '2025-01-01T00:00:00', '2025-01-01T00:00:00', '0001-01-01', '1500-01-01 10:00:00 +02:00')");
        }

        plain = HibernateBootstrap.build("none", Map.of(), HbMoment.class, HbTypedMoment.class);
        direct = HibernateBootstrap.build("none", Map.of("hibernate.type.java_time_use_direct_jdbc", "true"), HbMoment.class);
    }

    @AfterAll
    static void dropTheTable() throws Exception {
        try {
            for (SessionFactory factory : new SessionFactory[] {plain, direct}) {
                if (factory != null) {
                    factory.close();
                }
            }
            TestSchema.drop();
        } finally {
            TimeZone.setDefault(zone);
        }
    }

    @Test
    void aFineFractionAndADateAreCarriedWhole() {
        assertEquals(List.of(1), ids(plain, "x.moment = :p", FINE));
        assertEquals(FINE, work(plain, em -> em.find(HbMoment.class, 1).moment));
        assertEquals(List.of(2), ids(plain, "x.since = :p", LocalDate.of(1500, 1, 1)));
        assertEquals(List.of(3), ids(plain, "x.since = :p", LocalDate.of(1, 1, 1)));
    }

    @Test
    void aMomentInTheSkippedHourIsMoved() throws Exception {
        assertEquals(List.of(), ids(plain, "x.moment = :p", GAP));
        assertEquals(List.of(), nativeIds(plain, "moment = ?1", GAP));
        assertEquals(MOVED, work(plain, em -> em.find(HbMoment.class, 2).moment));
        assertEquals(MOVED, work(plain, em -> em.createNativeQuery("select moment from " + TestDatabase.schemaName() + ".HbMoments where id = 2").getSingleResult()));
        assertEquals("2025-03-30T03:30:00", written(plain, false));
    }

    @Test
    void theJdbcTypeOfJavaTimeMendsTheEntityAndJpqlButNotNativeSql() throws Exception {
        assertEquals(GAP, work(plain, em -> em.find(HbTypedMoment.class, 2).moment));
        assertEquals(List.of(2), work(plain, em -> em.createQuery("select x.id from HbTypedMoment x where x.moment = :p").setParameter("p", GAP).getResultList()));
        assertEquals("2025-03-30T02:30:00", written(plain, true));
        assertEquals(List.of(2), ids(direct, "x.moment = :p", GAP));
        assertEquals(GAP, work(direct, em -> em.find(HbMoment.class, 2).moment));
        assertEquals(List.of(), nativeIds(direct, "moment = ?1", GAP));
        assertEquals(MOVED, work(direct, em -> em.createNativeQuery("select moment from " + TestDatabase.schemaName() + ".HbMoments where id = 2").getSingleResult()));
    }

    @Test
    void theConvertedTextFindsTheMomentAndNeedsTheSeconds() {
        assertEquals(List.of(2), ids(plain, "x.moment = cast(:p as LocalDateTime)", DateTimeFormatter.ISO_LOCAL_DATE_TIME.format(GAP)));
        assertEquals(List.of(1), ids(plain, "x.moment = cast(:p as LocalDateTime)", DateTimeFormatter.ISO_LOCAL_DATE_TIME.format(FINE)));
        assertEquals(List.of(2), nativeIds(plain, "moment = cast(?1 as datetime2)", DateTimeFormatter.ISO_LOCAL_DATE_TIME.format(GAP)));
        assertThrows(RuntimeException.class, () -> ids(plain, "x.moment = cast(:p as LocalDateTime)", GAP.toString()));
    }

    @Test
    void aBoundMomentDoesNotFindTheValueADatetimeHolds() {
        assertEquals(List.of(), ids(plain, "x.legacy = :p", LEGACY));
        assertEquals(List.of(), ids(plain, "x.legacy = cast(:p as LocalDateTime)", DateTimeFormatter.ISO_LOCAL_DATE_TIME.format(LEGACY)));
        assertThrows(RuntimeException.class, () -> ids(plain, "x.legacy = sql('cast(? as datetime)', :p)", LEGACY));
    }

    @Test
    void nativeSqlConvertsTheTextThroughADatetime2IntoADatetime() {
        String condition = "legacy = cast(cast(?1 as datetime2) as datetime)";
        assertEquals(List.of(1), nativeIds(plain, condition, DateTimeFormatter.ISO_LOCAL_DATE_TIME.format(LEGACY)));
        assertEquals(List.of(1), nativeIds(plain, condition, DateTimeFormatter.ISO_LOCAL_DATE_TIME.format(LEGACY_MICRO)));
        assertEquals(List.of(2), nativeIds(plain, condition, DateTimeFormatter.ISO_LOCAL_DATE_TIME.format(GAP)));
    }

    /**
     * A moment the query tests for NULL (decision 241), bound as its text or, left out, as a null
     * text: the conversion that stands in the comparison stands in the test too, in JPQL and in
     * the native SQL against a datetime column (decisions 237 and 241).
     */
    @Test
    void aMomentTestedForNullIsConvertedInTheTestToo() {
        String jpql = "cast(:p as LocalDateTime) is null or x.moment >= cast(:p as LocalDateTime)";
        String legacy = "cast(cast(?1 as datetime2) as datetime) is null or legacy >= cast(cast(?1 as datetime2) as datetime)";
        assertEquals("""
                jpql, null: [1, 2, 3]
                jpql, text: [1]
                native against datetime, null: [1, 2, 3]
                native against datetime, text: [1]""", String.join("\n",
                "jpql, null: " + ColumnTypeClaimsTest.outcome(() -> ids(plain, jpql, (String) null)),
                "jpql, text: " + ColumnTypeClaimsTest.outcome(() -> ids(plain, jpql, DateTimeFormatter.ISO_LOCAL_DATE_TIME.format(FINE))),
                "native against datetime, null: " + ColumnTypeClaimsTest.outcome(() -> nativeIds(plain, legacy, (String) null)),
                "native against datetime, text: " + ColumnTypeClaimsTest.outcome(() -> nativeIds(plain, legacy, DateTimeFormatter.ISO_LOCAL_DATE_TIME.format(LEGACY)))));
    }

    @Test
    void anOffsetBefore1582GoesThroughTheJulianCalendar() throws Exception {
        assertEquals(List.of(), ids(plain, "x.stamp = :p", OLD));
        assertEquals(List.of(), work(plain, em -> em.createQuery("select x.id from HbTypedMoment x where x.stamp = :p").setParameter("p", OLD).getResultList()));
        assertEquals(OLD, work(plain, em -> em.find(HbMoment.class, 2).stamp));
        assertEquals("1499-12-23T00:00:00Z", writtenStamp(plain, false));
        assertEquals("1499-12-23T00:00:00Z", writtenStamp(plain, true));
    }

    @Test
    void theConvertedTextFindsAnOffsetBefore1582() {
        assertEquals(List.of(2), ids(plain, "x.stamp = cast(:p as OffsetDateTime)", DateTimeFormatter.ISO_OFFSET_DATE_TIME.format(OLD)));
        assertEquals(List.of(3), ids(plain, "x.stamp = cast(:p as OffsetDateTime)", DateTimeFormatter.ISO_OFFSET_DATE_TIME.format(OLD_PLUS)));
        assertEquals(List.of(2), nativeIds(plain, "stamp = cast(?1 as datetimeoffset)", DateTimeFormatter.ISO_OFFSET_DATE_TIME.format(OLD)));
    }

    private static Object ids(SessionFactory factory, String where, Object value) {
        return work(factory, em -> em.createQuery("select x.id from HbMoment x where " + where + " order by x.id").setParameter("p", value).getResultList());
    }

    private static Object nativeIds(SessionFactory factory, String where, Object value) {
        return work(factory, em -> em.createNativeQuery("select id from " + TestDatabase.schemaName() + ".HbMoments where " + where + " order by id")
                .setParameter(1, value).getResultList());
    }

    private static <T> T work(SessionFactory factory, Function<EntityManager, T> work) {
        EntityManager em = factory.createEntityManager();
        try {
            return work.apply(em);
        } finally {
            em.close();
        }
    }

    /** The moment of the skipped hour persisted and read back as SQL Server holds it. */
    private static String written(SessionFactory factory, boolean typed) throws Exception {
        return persisted(factory, typed, "moment", 126);
    }

    /** The offset moment of 1500 persisted and read back as SQL Server holds it. */
    private static String writtenStamp(SessionFactory factory, boolean typed) throws Exception {
        return persisted(factory, typed, "stamp", 127);
    }

    private static String persisted(SessionFactory factory, boolean typed, String column, int style) throws Exception {
        work(factory, em -> {
            em.getTransaction().begin();
            if (typed) {
                HbTypedMoment row = new HbTypedMoment();
                row.id = 100;
                row.moment = GAP;
                row.stamp = OLD;
                em.persist(row);
            } else {
                HbMoment row = new HbMoment();
                row.id = 100;
                row.moment = GAP;
                row.stamp = OLD;
                em.persist(row);
            }
            em.getTransaction().commit();
            return null;
        });

        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            try (ResultSet rows = statement.executeQuery(
                    "SELECT CONVERT(varchar(40), " + column + ", " + style + ") FROM " + TestDatabase.schemaName() + ".HbMoments WHERE id = 100")) {
                rows.next();
                return rows.getString(1);
            } finally {
                statement.execute("DELETE FROM " + TestDatabase.schemaName() + ".HbMoments WHERE id = 100");
            }
        }
    }
}
