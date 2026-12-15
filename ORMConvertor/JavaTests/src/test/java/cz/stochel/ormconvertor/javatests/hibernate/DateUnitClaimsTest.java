package cz.stochel.ormconvertor.javatests.hibernate;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertThrows;
import static org.junit.jupiter.api.Assertions.assertTrue;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestSchema;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.sql.Connection;
import java.sql.ResultSet;
import java.sql.Statement;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import org.hibernate.Session;
import org.hibernate.SessionFactory;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What Hibernate 7.4.5 makes of timestampdiff and timestampadd over a week, a quarter and a
 * millisecond against SQL Server (decision 247), beside the six units decision 113 measured:
 * over a week and a quarter the difference is the count of boundaries DATEDIFF counts and the
 * addition is DATEADD; a millisecond is no unit of HQL.
 * The rows hold pairs of moments whose count of boundaries and length differ: a Saturday
 * night and the Sunday morning after it are one week apart by DATEDIFF and a few hours long,
 * the last day of a quarter and the first of the next one quarter apart and a day long, and
 * two moments within one second 250 milliseconds apart.
 */
@Tag("integration")
class DateUnitClaimsTest {

    @Entity(name = "HbDateUnit")
    @Table(name = "HbDateUnits")
    public static class HbDateUnit {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "started")
        private LocalDateTime started;

        @Column(name = "ended")
        private LocalDateTime ended;
    }

    private static SessionFactory factory;

    @BeforeAll
    static void createTheTable() throws Exception {
        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".HbDateUnits (id int PRIMARY KEY, started datetime2(7), ended datetime2(7))");
            statement.execute("INSERT INTO " + schema + ".HbDateUnits VALUES "
                    + "(1, '2025-03-29T23:00:00', '2025-03-30T01:00:00'), "
                    + "(2, '2025-03-31T12:00:00', '2025-04-01T12:00:00'), "
                    + "(3, '2025-03-24T00:00:00', '2025-03-29T23:59:59'), "
                    + "(4, '2025-05-05T10:00:00.1000000', '2025-05-05T10:00:00.3500000'), "
                    + "(5, '2024-01-15T08:00:00', '2025-06-20T09:30:00')");
        }

        factory = HibernateBootstrap.build("none", HbDateUnit.class);
    }

    @AfterAll
    static void dropTheTable() throws Exception {
        if (factory != null) {
            factory.close();
        }
        TestSchema.drop();
    }

    /** timestampdiff over a week and a quarter counts the boundaries DATEDIFF counts. */
    @Test
    void aDifferenceInWeeksAndQuartersCountsBoundaries() throws Exception {
        assertEquals(sql("DATEDIFF(week, started, ended)"), hql("timestampdiff(week, x.started, x.ended)"));
        assertEquals(List.of("1", "0", "0", "0", "74"), sql("DATEDIFF(week, started, ended)"));

        assertEquals(sql("DATEDIFF(quarter, started, ended)"), hql("timestampdiff(quarter, x.started, x.ended)"));
        assertEquals(List.of("0", "1", "0", "0", "5"), sql("DATEDIFF(quarter, started, ended)"));
    }

    /** timestampadd over a week and a quarter is DATEADD over them. */
    @Test
    void anAdditionOfWeeksAndQuartersIsDateAdd() throws Exception {
        assertEquals(sql("DATEADD(week, 2, started)"), hql("timestampadd(week, 2, x.started)"));
        assertEquals(sql("DATEADD(quarter, 3, started)"), hql("timestampadd(quarter, 3, x.started)"));
    }

    /** HQL has no millisecond among its units: the name is read as a path, which names nothing, in timestampdiff and timestampadd alike. */
    @Test
    void aMillisecondIsNoUnitOfHql() throws Exception {
        assertEquals(List.of("250"), sql("DATEDIFF(millisecond, started, ended)", "id = 4"));

        assertRefused("timestampdiff(millisecond, x.started, x.ended)");
        assertRefused("timestampadd(millisecond, 250, x.started)");
    }

    /**
     * An integer where a moment stands (decision 249): T-SQL reads it as the day that many days
     * after 1900-01-01, and HQL refuses it as an argument that is no temporal value.
     */
    @Test
    void anIntegerInThePlaceOfAMomentIsRefused() throws Exception {
        assertEquals(5, sql("DATEDIFF(day, 0, started)").size());

        Throwable refusal = assertThrows(RuntimeException.class, () -> hql("timestampdiff(day, 0, x.started)"));
        assertTrue(String.valueOf(refusal.getMessage()).contains("has type 'TEMPORAL', but argument is of type 'java.lang.Integer'"), refusal.toString());
    }

    private static void assertRefused(String value) {
        Throwable refusal = assertThrows(RuntimeException.class, () -> hql(value, "x.id = 4"));
        assertTrue(String.valueOf(refusal.getMessage()).contains("Could not interpret path expression 'millisecond'"), refusal.toString());
    }

    private static List<String> hql(String value) {
        return hql(value, "1 = 1");
    }

    private static List<String> hql(String value, String where) {
        try (Session session = factory.openSession()) {
            List<String> values = new ArrayList<>();
            for (Object found : session.createSelectionQuery("select " + value + " from HbDateUnit x where " + where + " order by x.id", Object.class).getResultList()) {
                values.add(spell(found));
            }
            return values;
        }
    }

    private static List<String> sql(String value) throws Exception {
        return sql(value, "1 = 1");
    }

    private static List<String> sql(String value, String where) throws Exception {
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open();
                Statement statement = connection.createStatement();
                ResultSet rows = statement.executeQuery("SELECT " + value + " FROM " + schema + ".HbDateUnits WHERE " + where + " ORDER BY id")) {
            List<String> values = new ArrayList<>();
            while (rows.next()) {
                Object found = rows.getObject(1);
                values.add(spell(found instanceof java.sql.Timestamp stamp ? stamp.toLocalDateTime() : found));
            }
            return values;
        }
    }

    private static String spell(Object value) {
        return value instanceof Number number ? Long.toString(number.longValue()) : String.valueOf(value);
    }
}
