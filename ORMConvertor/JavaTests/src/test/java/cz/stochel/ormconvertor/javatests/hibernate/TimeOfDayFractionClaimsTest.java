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
import java.time.LocalTime;
import java.time.format.DateTimeFormatter;
import java.util.List;
import java.util.Map;
import java.util.function.Function;
import org.hibernate.SessionFactory;
import org.hibernate.annotations.JdbcType;
import org.hibernate.type.descriptor.jdbc.LocalTimeJdbcType;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What Hibernate 7.4.5 does with a time of day whose fraction is finer than a millisecond, over
 * a time(7) column of SQL Server and the driver mssql-jdbc 13.4.0 (decision 236). A LocalTime
 * attribute it reads through java.sql.Time, at milliseconds - in the entity, the projection,
 * under max and coalesce -, unless the attribute carries {@code @JdbcType(LocalTimeJdbcType.class)}
 * or the configuration sets {@code hibernate.type.java_time_use_direct_jdbc}; a time of day
 * projected by native SQL it reads at milliseconds either way. It writes the attribute through
 * the driver, which under its default ({@code sendTimeAsDatetime}) sends a time as a datetime,
 * so the stored value lies on three hundredths of a second whatever the mapping; with the
 * setting off in the connection URL the annotated attribute is stored whole. A LocalTime bound
 * as a parameter is a datetime under the driver's default - which SQL Server refuses to compare
 * with a time - and is cut to milliseconds with the setting off, whatever the mapping and the
 * configuration. The ISO text of the value bound as a string - by the formatter of java.time,
 * which writes the seconds - and converted in the query, what the JPQL and native builders
 * write for Hibernate (decisions 236 and 237), compares the value whole under both.
 */
@Tag("integration")
class TimeOfDayFractionClaimsTest {

    @Entity(name = "HbPlainClock")
    @Table(name = "HbClocks")
    public static class HbPlainClock {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "clock")
        private LocalTime clock;

        @Column(name = "missing")
        private LocalTime missing;
    }

    @Entity(name = "HbWholeClock")
    @Table(name = "HbClocks")
    public static class HbWholeClock {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "clock")
        @JdbcType(LocalTimeJdbcType.class)
        private LocalTime clock;

        @Column(name = "missing")
        @JdbcType(LocalTimeJdbcType.class)
        private LocalTime missing;
    }

    private static final LocalTime WHOLE = LocalTime.of(8, 30, 0, 123_456_700);

    private static final LocalTime MILLISECONDS = LocalTime.of(8, 30, 0, 123_000_000);

    private static final String DIRECT_JDBC = "hibernate.type.java_time_use_direct_jdbc";

    /** The driver's default. */
    private static SessionFactory asDatetime;

    /** sendTimeAsDatetime=false in the URL. */
    private static SessionFactory asTime;

    /** The driver's default and the setting of Hibernate that reads java.time directly. */
    private static SessionFactory direct;

    /**
     * Row 1 holds the value whole, row 2 the same value at milliseconds, row 3 at the three
     * hundredths a datetime has; the written rows come and go above them.
     */
    @BeforeAll
    static void createTheTable() throws Exception {
        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".HbClocks (id int PRIMARY KEY, clock time(7), missing time(7))");
            statement.execute("INSERT INTO " + schema + ".HbClocks VALUES "
                    + "(1, '08:30:00.1234567', NULL), (2, '08:30:00.123', NULL), (3, '08:30:00.1233333', NULL), (4, '08:30', NULL)");
        }

        asDatetime = HibernateBootstrap.build("none", Map.of(), HbPlainClock.class, HbWholeClock.class);
        asTime = HibernateBootstrap.build("none",
                Map.of("jakarta.persistence.jdbc.url", TestDatabase.jdbcUrl() + ";sendTimeAsDatetime=false"),
                HbPlainClock.class, HbWholeClock.class);
        direct = HibernateBootstrap.build("none", Map.of(DIRECT_JDBC, "true"), HbPlainClock.class, HbWholeClock.class);
    }

    @AfterAll
    static void dropTheTable() throws Exception {
        for (SessionFactory factory : new SessionFactory[] {asDatetime, asTime, direct}) {
            if (factory != null) {
                factory.close();
            }
        }
        TestSchema.drop();
    }

    @Test
    void aPlainAttributeIsReadAtMilliseconds() {
        assertEquals(MILLISECONDS, value(asDatetime, "select x.clock from HbPlainClock x where x.id = 1"));
        assertEquals(MILLISECONDS, value(asDatetime, "select max(x.clock) from HbPlainClock x where x.id = 1"));
        assertEquals(MILLISECONDS, value(asDatetime, "select coalesce(x.missing, x.clock) from HbPlainClock x where x.id = 1"));
        assertEquals(MILLISECONDS, work(asDatetime, em -> em.find(HbPlainClock.class, 1).clock));
        assertEquals(MILLISECONDS, work(asTime, em -> em.find(HbPlainClock.class, 1).clock));
    }

    @Test
    void theAnnotationReadsTheAttributeWhole() {
        for (SessionFactory factory : new SessionFactory[] {asDatetime, asTime}) {
            assertEquals(WHOLE, value(factory, "select x.clock from HbWholeClock x where x.id = 1"));
            assertEquals(WHOLE, value(factory, "select max(x.clock) from HbWholeClock x where x.id = 1"));
            assertEquals(WHOLE, value(factory, "select coalesce(x.missing, x.clock) from HbWholeClock x where x.id = 1"));
            assertEquals(WHOLE, value(factory, "select case when x.id = 1 then x.clock else x.missing end from HbWholeClock x where x.id = 1"));
            assertEquals(WHOLE, work(factory, em -> em.find(HbWholeClock.class, 1).clock));
            assertEquals(WHOLE, work(factory, em -> ((HbWholeClock) em.createNativeQuery(
                    "select * from " + TestDatabase.schemaName() + ".HbClocks where id = 1", HbWholeClock.class).getSingleResult()).clock));
        }
    }

    @Test
    void theSettingOfTheConfigurationReadsTheAttributeWholeToo() {
        assertEquals(WHOLE, value(direct, "select x.clock from HbPlainClock x where x.id = 1"));
        assertEquals(WHOLE, work(direct, em -> em.find(HbPlainClock.class, 1).clock));
    }

    @Test
    void nativeSqlProjectsATimeOfDayAtMilliseconds() {
        for (SessionFactory factory : new SessionFactory[] {asDatetime, asTime, direct}) {
            assertEquals(MILLISECONDS, work(factory, em -> em.createNativeQuery(
                    "select clock from " + TestDatabase.schemaName() + ".HbClocks where id = 1").getSingleResult()));
        }
    }

    @Test
    void theDriverWritesATimeAsADatetimeUnlessTheUrlSaysOtherwise() throws Exception {
        assertEquals("08:30:00.1233333", written(asDatetime, new HbWholeClock()));
        assertEquals("08:30:00.1233333", written(asDatetime, new HbPlainClock()));
        assertEquals("08:30:00.1233333", written(direct, new HbPlainClock()));
        assertEquals("08:30:00.1234567", written(asTime, new HbWholeClock()));
        assertEquals("08:30:00.1230000", written(asTime, new HbPlainClock()));
    }

    @Test
    void aBoundTimeOfDayIsADatetimeOrMilliseconds() {
        for (String entity : new String[] {"HbPlainClock", "HbWholeClock"}) {
            String jpql = "select x.id from " + entity + " x where x.clock = :t order by x.id";
            assertThrows(RuntimeException.class, () -> work(asDatetime, em -> em.createQuery(jpql).setParameter("t", WHOLE).getResultList()));
            assertThrows(RuntimeException.class, () -> work(direct, em -> em.createQuery(jpql).setParameter("t", WHOLE).getResultList()));
            assertEquals(List.of(2), work(asTime, em -> em.createQuery(jpql).setParameter("t", WHOLE).getResultList()));
            assertEquals(List.of(2), work(asTime, em -> em.createQuery("select x.id from " + entity + " x where x.clock in :t order by x.id")
                    .setParameter("t", List.of(WHOLE)).getResultList()));
        }

        String sql = "select id from " + TestDatabase.schemaName() + ".HbClocks where clock = ?1 order by id";
        assertThrows(RuntimeException.class, () -> work(asDatetime, em -> em.createNativeQuery(sql).setParameter(1, WHOLE).getResultList()));
        assertEquals(List.of(2), work(asTime, em -> em.createNativeQuery(sql).setParameter(1, WHOLE).getResultList()));
    }

    @Test
    void theConversionOfTheBoundTextComparesTheValueWhole() {
        for (SessionFactory factory : new SessionFactory[] {asDatetime, asTime, direct}) {
            for (String entity : new String[] {"HbPlainClock", "HbWholeClock"}) {
                String jpql = "select x.id from " + entity + " x where x.clock = cast(:t as LocalTime) order by x.id";
                assertEquals(List.of(1), work(factory, em -> em.createQuery(jpql).setParameter("t", DateTimeFormatter.ISO_LOCAL_TIME.format(WHOLE)).getResultList()));
                assertEquals(List.of(4), work(factory, em -> em.createQuery(jpql).setParameter("t", DateTimeFormatter.ISO_LOCAL_TIME.format(LocalTime.of(8, 30))).getResultList()));
                assertEquals(List.of(3), work(factory, em -> em.createQuery("select x.id from " + entity + " x where x.clock > cast(:t as LocalTime) "
                        + "and x.clock < cast(:u as LocalTime) order by x.id")
                        .setParameter("t", DateTimeFormatter.ISO_LOCAL_TIME.format(MILLISECONDS)).setParameter("u", DateTimeFormatter.ISO_LOCAL_TIME.format(WHOLE)).getResultList()));
            }

            String sql = "select id from " + TestDatabase.schemaName() + ".HbClocks where clock = cast(?1 as time) order by id";
            assertEquals(List.of(1), work(factory, em -> em.createNativeQuery(sql).setParameter(1, DateTimeFormatter.ISO_LOCAL_TIME.format(WHOLE)).getResultList()));
        }
    }

    private static Object value(SessionFactory factory, String hql) {
        return work(factory, em -> em.createQuery(hql).getSingleResult());
    }

    private static <T> T work(SessionFactory factory, Function<EntityManager, T> work) {
        EntityManager em = factory.createEntityManager();
        try {
            return work.apply(em);
        } finally {
            em.close();
        }
    }

    /** The value stored by persisting the entity with the whole value, as SQL Server holds it. */
    private static String written(SessionFactory factory, Object entity) throws Exception {
        if (entity instanceof HbPlainClock plain) {
            plain.id = 100;
            plain.clock = WHOLE;
        } else {
            HbWholeClock whole = (HbWholeClock) entity;
            whole.id = 100;
            whole.clock = WHOLE;
        }

        work(factory, em -> {
            em.getTransaction().begin();
            em.persist(entity);
            em.getTransaction().commit();
            return null;
        });

        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            try (ResultSet rows = statement.executeQuery(
                    "SELECT CONVERT(varchar(16), clock) FROM " + TestDatabase.schemaName() + ".HbClocks WHERE id = 100")) {
                rows.next();
                return rows.getString(1);
            } finally {
                statement.execute("DELETE FROM " + TestDatabase.schemaName() + ".HbClocks WHERE id = 100");
            }
        }
    }
}
