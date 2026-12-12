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
import java.sql.Time;
import java.sql.Timestamp;
import java.time.LocalTime;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.function.Function;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What EclipseLink 5.0.0 does with a time of day whose fraction is finer than a millisecond,
 * over a time(7) column of SQL Server and the driver mssql-jdbc 13.4.0 (decision 236). A
 * LocalTime attribute it reads, writes and binds whole, under the driver's default
 * ({@code sendTimeAsDatetime}) and with it off alike: in the entity, the projection, under max,
 * min and case, in native SQL with the entity class, as a parameter of JPQL and of native SQL.
 * A coalesce over the attribute and a time of day projected by native SQL it returns as
 * java.sql.Time, at milliseconds - the type the driver reports for the column. A parameter of
 * a query that writes its literals inline (decision 113) it writes as a JDBC escape, which SQL
 * Server reads as a datetime and refuses to compare with a time.
 */
@Tag("integration")
class TimeOfDayFractionClaimsTest {

    @Entity(name = "ElClock")
    @Table(name = "ElClocks")
    public static class ElClock {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "clock")
        private LocalTime clock;

        @Column(name = "missing")
        private LocalTime missing;
    }

    private static final LocalTime WHOLE = LocalTime.of(8, 30, 0, 123_456_700);

    private static final LocalTime MILLISECONDS = LocalTime.of(8, 30, 0, 123_000_000);

    /** The driver's default. */
    private static EntityManagerFactory asDatetime;

    /** sendTimeAsDatetime=false in the URL. */
    private static EntityManagerFactory asTime;

    /** Row 1 holds the value whole, row 2 the same value at milliseconds, row 3 at the three hundredths a datetime has. */
    @BeforeAll
    static void createTheTable() throws Exception {
        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".ElClocks (id int PRIMARY KEY, clock time(7), missing time(7))");
            statement.execute("INSERT INTO " + schema + ".ElClocks VALUES "
                    + "(1, '08:30:00.1234567', NULL), (2, '08:30:00.123', NULL), (3, '08:30:00.1233333', NULL)");
        }

        asDatetime = factory(false);
        asTime = factory(true);
    }

    private static EntityManagerFactory factory(boolean sendTimeAsTime) {
        Map<String, Object> extra = new HashMap<>();
        extra.put("eclipselink.session.customizer", JoinedHavingClaimsTest.SuiteSchema.class.getName());
        if (sendTimeAsTime) {
            extra.put("jakarta.persistence.jdbc.url", TestDatabase.jdbcUrl() + ";sendTimeAsDatetime=false");
            if (TestDatabase.jdbcUser() != null) {
                extra.put("jakarta.persistence.jdbc.user", TestDatabase.jdbcUser());
                extra.put("jakarta.persistence.jdbc.password", TestDatabase.jdbcPassword());
            }
        }

        return EclipseLinkBootstrap.build(
                "none", TimeOfDayFractionClaimsTest.class.getClassLoader(), null, List.of(ElClock.class), extra);
    }

    @AfterAll
    static void dropTheTable() throws Exception {
        for (EntityManagerFactory factory : new EntityManagerFactory[] {asDatetime, asTime}) {
            if (factory != null) {
                factory.close();
            }
        }
        TestSchema.drop();
    }

    @Test
    void theAttributeIsReadWhole() {
        for (EntityManagerFactory factory : new EntityManagerFactory[] {asDatetime, asTime}) {
            assertEquals(WHOLE, value(factory, "select x.clock from ElClock x where x.id = 1"));
            assertEquals(WHOLE, value(factory, "select max(x.clock) from ElClock x where x.id = 1"));
            assertEquals(WHOLE, value(factory, "select min(x.clock) from ElClock x where x.id = 1"));
            assertEquals(WHOLE, value(factory, "select case when x.id = 1 then x.clock else x.missing end from ElClock x where x.id = 1"));
            assertEquals(WHOLE, work(factory, em -> em.find(ElClock.class, 1).clock));
            assertEquals(WHOLE, work(factory, em -> ((ElClock) em.createNativeQuery(
                    "select * from " + TestDatabase.schemaName() + ".ElClocks where id = 1", ElClock.class).getSingleResult()).clock));
        }
    }

    @Test
    void aCoalesceAndNativeSqlComeAtMilliseconds() {
        for (EntityManagerFactory factory : new EntityManagerFactory[] {asDatetime, asTime}) {
            assertEquals(MILLISECONDS, local(value(factory, "select coalesce(x.missing, x.clock) from ElClock x where x.id = 1")));
            assertEquals(MILLISECONDS, local(work(factory, em -> em.createNativeQuery(
                    "select clock from " + TestDatabase.schemaName() + ".ElClocks where id = 1").getSingleResult())));
        }
    }

    @Test
    void theAttributeIsWrittenWhole() throws Exception {
        assertEquals("08:30:00.1234567", written(asDatetime));
        assertEquals("08:30:00.1234567", written(asTime));
    }

    @Test
    void aBoundTimeOfDayComparesWhole() {
        for (EntityManagerFactory factory : new EntityManagerFactory[] {asDatetime, asTime}) {
            assertEquals(List.of(1), work(factory, em -> em.createQuery("select x.id from ElClock x where x.clock = :t order by x.id")
                    .setParameter("t", WHOLE).getResultList()));
            assertEquals(List.of(1), work(factory, em -> em.createNativeQuery(
                    "select id from " + TestDatabase.schemaName() + ".ElClocks where clock = ?1 order by id")
                    .setParameter(1, WHOLE).getResultList()));
        }
    }

    @Test
    void anInlineParameterIsADatetime() {
        assertThrows(RuntimeException.class, () -> work(asDatetime, em -> em.createQuery("select x.id from ElClock x where x.clock = :t order by x.id")
                .setParameter("t", WHOLE).setHint("eclipselink.jdbc.bind-parameters", "false").getResultList()));
    }

    /** A java.sql.Time with its milliseconds, which its own toLocalTime drops. */
    private static Object local(Object value) {
        return value instanceof Time time ? new Timestamp(time.getTime()).toLocalDateTime().toLocalTime() : value;
    }

    private static Object value(EntityManagerFactory factory, String jpql) {
        return work(factory, em -> em.createQuery(jpql).getSingleResult());
    }

    private static <T> T work(EntityManagerFactory factory, Function<EntityManager, T> work) {
        EntityManager em = factory.createEntityManager();
        try {
            return work.apply(em);
        } finally {
            em.close();
        }
    }

    /** The value stored by persisting an entity with the whole value, as SQL Server holds it. */
    private static String written(EntityManagerFactory factory) throws Exception {
        ElClock entity = new ElClock();
        entity.id = 100;
        entity.clock = WHOLE;
        work(factory, em -> {
            em.getTransaction().begin();
            em.persist(entity);
            em.getTransaction().commit();
            return null;
        });

        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            try (ResultSet rows = statement.executeQuery(
                    "SELECT CONVERT(varchar(16), clock) FROM " + TestDatabase.schemaName() + ".ElClocks WHERE id = 100")) {
                rows.next();
                return rows.getString(1);
            } finally {
                statement.execute("DELETE FROM " + TestDatabase.schemaName() + ".ElClocks WHERE id = 100");
            }
        }
    }
}
