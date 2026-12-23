package cz.stochel.ormconvertor.javatests.hibernate;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertTrue;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestSchema;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.sql.Connection;
import java.sql.ResultSet;
import java.sql.Statement;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import org.hibernate.Session;
import org.hibernate.SessionFactory;
import org.hibernate.resource.jdbc.spi.StatementInspector;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What Hibernate 7.4.5 hands over for arithmetic with a decimal literal over SQL Server
 * (decision 260), the facts the JPQL writer's conversion of a decimal literal rests on.
 * Hibernate writes the literal into the SQL as it stands, so the server computes the decimal
 * the source computes, but it types the value by the literal, which HQL reads as a Double, and
 * hands the decimal over as a Double - the product, the quotient, round, a sum of a CASE over
 * it. Converted into the decimal of its own precision and scale, the type T-SQL gives the
 * literal, the literal changes nothing the server computes and Hibernate hands over the
 * server's decimal, its scale included. Its count is count_big, so a quotient by a count has
 * the scale T-SQL gives a bigint divisor. Each value is rendered with its class, so that the
 * type is the claim as much as the value; the shapes are those of the SEDE queries s98005,
 * s104035, s179026, s239739 and s596263.
 */
@Tag("integration")
class DecimalLiteralClaimsTest {

    @Entity(name = "HbDecimalLiteral")
    @Table(name = "HbDecimalLiterals")
    public static class HbDecimalLiteral {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "owner")
        private Integer owner;

        @Column(name = "score")
        private Integer score;

        @Column(name = "up")
        private Integer up;

        @Column(name = "down")
        private Integer down;

        @Column(name = "comments")
        private Integer comments;
    }

    public static final class Seen implements StatementInspector {
        static final List<String> SQL = new ArrayList<>();

        @Override
        public String inspect(String sql) {
            SQL.add(sql);
            return sql;
        }
    }

    private static SessionFactory factory;

    private static String table() {
        return TestDatabase.schemaName() + ".HbDecimalLiterals";
    }

    @BeforeAll
    static void createTheTable() throws Exception {
        TestSchema.create();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + table() + " (id int PRIMARY KEY, owner int NOT NULL, score int NULL, up int NOT NULL, down int NOT NULL, comments int NULL)");
            statement.execute("INSERT INTO " + table() + " VALUES (1, 1, 0, 1, 2, 3), (2, 1, 1, 0, 3, 1), (3, 1, 1, 2, 0, 1), (4, 2, NULL, 1, 1, NULL), (5, 2, 2, 5, 2, 2)");
        }

        factory = HibernateBootstrap.build("none", Map.of("hibernate.session_factory.statement_inspector", Seen.class.getName()), HbDecimalLiteral.class);
    }

    @AfterAll
    static void dropTheTable() throws Exception {
        if (factory != null) {
            factory.close();
        }
        TestSchema.drop();
    }

    /** The source: SQL Server computes each value as a decimal, of the precision and scale its operands give it. */
    @Test
    void sqlComputesADecimal() throws Exception {
        assertEquals(List.of("2.0:BigDecimal"), sql("SELECT up * 1.0 FROM " + table() + " WHERE id = 3"));
        assertEquals(List.of("1.666666666666:BigDecimal", "1.000000000000:BigDecimal"),
                sql("SELECT SUM(comments) * 1.0 / COUNT(id) FROM " + table() + " GROUP BY owner ORDER BY owner"));
        assertEquals(List.of("24:Integer,12:Integer"),
                sql("SELECT SQL_VARIANT_PROPERTY(SUM(comments) * 1.0 / COUNT(id), 'Precision'), SQL_VARIANT_PROPERTY(SUM(comments) * 1.0 / COUNT(id), 'Scale') FROM " + table() + " WHERE owner = 1"));
        assertEquals(List.of("33.3000000000000:BigDecimal", "0.0000000000000:BigDecimal", "100.0000000000000:BigDecimal", "50.0000000000000:BigDecimal", "71.4000000000000:BigDecimal"),
                sql("SELECT ROUND(up * 1.0 / (down + up) * 100.0, 1) FROM " + table() + " ORDER BY id"));
        assertEquals(List.of("0.666666:BigDecimal"), sql("SELECT AVG(score + 0.0) FROM " + table() + " WHERE owner = 1"));
        assertEquals(List.of("3.0:BigDecimal"), sql("SELECT SUM(CASE WHEN owner = 1 THEN 1.0 END) FROM " + table()));
    }

    /** The literal goes into the SQL as written and the server computes the decimal; Hibernate hands it over as a Double. */
    @Test
    void aDecimalLiteralMakesTheValueADouble() {
        assertEquals(List.of("2.0:Double"), hql("select d.up * 1.0 from HbDecimalLiteral d where d.id = 3"));
        assertTrue(Seen.SQL.get(0).contains("up*1.0)"), Seen.SQL.get(0));
        assertEquals(List.of("numeric:String,13:Integer,1:Integer"),
                hql("select function('SQL_VARIANT_PROPERTY', d.up * 1.0, 'BaseType'), function('SQL_VARIANT_PROPERTY', d.up * 1.0, 'Precision'), function('SQL_VARIANT_PROPERTY', d.up * 1.0, 'Scale') from HbDecimalLiteral d where d.id = 3"));
        assertEquals(List.of("1.6666666666666667:Double", "1.0:Double"),
                hql("select sum(d.comments) * 1.0 / count(d.id) from HbDecimalLiteral d group by d.owner order by d.owner"));
        assertEquals(List.of("33.3:Double", "0.0:Double", "100.0:Double", "50.0:Double", "71.4:Double"),
                hql("select round(d.up * 1.0 / (d.down + d.up) * 100.0, 1) from HbDecimalLiteral d order by d.id"));
        assertEquals(List.of("3.0:Double"), hql("select sum(case when d.owner = 1 then 1.0 else null end) from HbDecimalLiteral d"));
        assertEquals(List.of("0.666666:Double"), hql("select avg(d.score + 0.0) from HbDecimalLiteral d where d.owner = 1"));
    }

    /**
     * The literal converted into the decimal T-SQL types it as - 1.0 a numeric(2,1), 100.0 a
     * numeric(4,1), 0.0 a numeric(1,1): the SQL computes what the source computes, of the same
     * precision and scale, and Hibernate hands the server's decimal over.
     */
    @Test
    void theLiteralConvertedIntoItsOwnDecimalHandsTheDecimalOver() {
        assertEquals(List.of("2.0:BigDecimal"), hql("select d.up * cast(1.0 as BigDecimal(2,1)) from HbDecimalLiteral d where d.id = 3"));
        assertTrue(Seen.SQL.get(0).contains("up*cast(1.0 as numeric(2,1)))"), Seen.SQL.get(0));
        assertEquals(List.of("33.3000000000000:BigDecimal", "0.0000000000000:BigDecimal", "100.0000000000000:BigDecimal", "50.0000000000000:BigDecimal", "71.4000000000000:BigDecimal"),
                hql("select round(d.up * cast(1.0 as BigDecimal(2,1)) / (d.down + d.up) * cast(100.0 as BigDecimal(4,1)), 1) from HbDecimalLiteral d order by d.id"));
        assertEquals(List.of("numeric:String,29:Integer,13:Integer"),
                hql("select function('SQL_VARIANT_PROPERTY', round(d.up * cast(1.0 as BigDecimal(2,1)) / (d.down + d.up) * cast(100.0 as BigDecimal(4,1)), 1), 'BaseType'),"
                        + " function('SQL_VARIANT_PROPERTY', round(d.up * cast(1.0 as BigDecimal(2,1)) / (d.down + d.up) * cast(100.0 as BigDecimal(4,1)), 1), 'Precision'),"
                        + " function('SQL_VARIANT_PROPERTY', round(d.up * cast(1.0 as BigDecimal(2,1)) / (d.down + d.up) * cast(100.0 as BigDecimal(4,1)), 1), 'Scale')"
                        + " from HbDecimalLiteral d where d.id = 1"));
        assertEquals(List.of("3.0:BigDecimal"), hql("select sum(case when d.owner = 1 then cast(1.0 as BigDecimal(2,1)) else null end) from HbDecimalLiteral d"));
        assertEquals(List.of("0.666666:BigDecimal"),
                hql("select cast(avg(d.score + cast(0.0 as BigDecimal(1,1))) as BigDecimal(38,6)) from HbDecimalLiteral d where d.owner = 1"));
    }

    /**
     * Hibernate counts with count_big, so a quotient by a count is a numeric(33,21) where the
     * source's is a numeric(24,12): the same value cut off nine places later.
     */
    @Test
    void aQuotientByACountHasTheScaleOfABigintDivisor() {
        assertEquals(List.of("1.666666666666666666666:BigDecimal", "1.000000000000000000000:BigDecimal"),
                hql("select sum(d.comments) * cast(1.0 as BigDecimal(2,1)) / count(d.id) from HbDecimalLiteral d group by d.owner order by d.owner"));
        assertTrue(Seen.SQL.get(0).contains("/count_big(hdl1_0.id)"), Seen.SQL.get(0));
        assertEquals(List.of("numeric:String,33:Integer,21:Integer"),
                hql("select function('SQL_VARIANT_PROPERTY', sum(d.comments) * cast(1.0 as BigDecimal(2,1)) / count(d.id), 'BaseType'),"
                        + " function('SQL_VARIANT_PROPERTY', sum(d.comments) * cast(1.0 as BigDecimal(2,1)) / count(d.id), 'Precision'),"
                        + " function('SQL_VARIANT_PROPERTY', sum(d.comments) * cast(1.0 as BigDecimal(2,1)) / count(d.id), 'Scale')"
                        + " from HbDecimalLiteral d where d.owner = 1"));
    }

    /** A whole number and a floating-point literal need nothing: the server computes them in the source's type, and Hibernate hands that type over. */
    @Test
    void wholeAndFloatingPointLiteralsKeepTheSourcesType() {
        assertEquals(List.of("2:Integer"), hql("select d.up * 1 from HbDecimalLiteral d where d.id = 3"));
        assertEquals(List.of("3000000.0:Double,float:String"),
                hql("select d.up * 1.5E6, function('SQL_VARIANT_PROPERTY', d.up * 1.5E6, 'BaseType') from HbDecimalLiteral d where d.id = 3"));
    }

    /**
     * What makes a number a float on the server (decision 265): only an exponent or a conversion.
     * With the suffix of a double or a float, and without any, Hibernate writes the number into
     * the SQL as it stands - a numeric there - and averages over it are cut off at the sixth place.
     */
    @Test
    void onlyAnExponentMakesANumberAFloatOnTheServer() {
        for (String number : List.of("1.5", "1.5d", "1.5f")) {
            assertEquals(List.of("numeric:String"), hql("select function('SQL_VARIANT_PROPERTY', d.up * " + number + ", 'BaseType') from HbDecimalLiteral d where d.id = 3"), number);
            assertEquals(List.of("2.166666:Double"), hql("select avg(d.score + " + number + ") from HbDecimalLiteral d where d.owner = 1"), number);
        }
        for (String number : List.of("1.5E0", "15E-1", "cast(1.5 as Double)")) {
            assertEquals(List.of("float:String"), hql("select function('SQL_VARIANT_PROPERTY', d.up * " + number + ", 'BaseType') from HbDecimalLiteral d where d.id = 3"), number);
            assertEquals(List.of("2.1666666666666665:Double"), hql("select avg(d.score + " + number + ") from HbDecimalLiteral d where d.owner = 1"), number);
        }
        assertEquals(List.of("0:Integer"), hql("select d.up / 2 from HbDecimalLiteral d where d.id = 1"));
        assertEquals(List.of("0.5:Double"), hql("select d.up / 2E0 from HbDecimalLiteral d where d.id = 1"));
    }

    /** The rejected alternative: the whole value converted into a decimal of a chosen scale rounds where the source cuts off. */
    @Test
    void theWholeValueConvertedRoundsWhereTheSourceCutsOff() {
        assertEquals(List.of("1.666666666667:BigDecimal", "1.000000000000:BigDecimal"),
                hql("select cast(sum(d.comments) * 1.0 / count(d.id) as BigDecimal(24,12)) from HbDecimalLiteral d group by d.owner order by d.owner"));
    }

    /** The rejected alternative of the implementation's own means: HQL reads a literal with the suffix bd as a BigDecimal, and the server's decimal comes back as one. */
    @Test
    void theSuffixBdHandsTheDecimalOver() {
        assertEquals(List.of("2.0:BigDecimal"), hql("select d.up * 1.0bd from HbDecimalLiteral d where d.id = 3"));
    }

    /** The converted literal stands wherever a literal stands: compared with a parameter it binds the parameter as a decimal, in a list, in a grouping key. */
    @Test
    void theConvertedLiteralStandsWhereALiteralStands() {
        try (Session session = factory.openSession()) {
            List<String> rows = new ArrayList<>();
            for (Object id : session.createSelectionQuery("select d.id from HbDecimalLiteral d where d.up * cast(1.0 as BigDecimal(2,1)) / (d.down + d.up) > :share order by d.id", Object.class)
                    .setParameter("share", new BigDecimal("0.5")).getResultList()) {
                rows.add(render(id));
            }
            assertEquals(List.of("3:Integer", "5:Integer"), rows);
        }
        assertEquals(List.of("1:Integer", "3:Integer", "4:Integer"),
                hql("select d.id from HbDecimalLiteral d where d.up * cast(1.0 as BigDecimal(2,1)) in (cast(1.0 as BigDecimal(2,1)), cast(2.0 as BigDecimal(2,1))) order by d.id"));
        assertEquals(List.of("0.0:BigDecimal,1:Long", "1.0:BigDecimal,2:Long", "2.0:BigDecimal,1:Long", "5.0:BigDecimal,1:Long"),
                hql("select d.up * cast(1.0 as BigDecimal(2,1)), count(d) from HbDecimalLiteral d group by d.up * cast(1.0 as BigDecimal(2,1)) order by d.up * cast(1.0 as BigDecimal(2,1))"));
    }

    private static List<String> hql(String hql) {
        Seen.SQL.clear();
        try (Session session = factory.openSession()) {
            List<String> rows = new ArrayList<>();
            for (Object row : session.createSelectionQuery(hql, Object.class).getResultList()) {
                if (row instanceof Object[] values) {
                    List<String> parts = new ArrayList<>();
                    for (Object value : values) {
                        parts.add(render(value));
                    }
                    rows.add(String.join(",", parts));
                } else {
                    rows.add(render(row));
                }
            }
            return rows;
        }
    }

    private static List<String> sql(String sql) throws Exception {
        try (Connection connection = TestDatabase.open();
             Statement statement = connection.createStatement();
             ResultSet result = statement.executeQuery(sql)) {
            List<String> rows = new ArrayList<>();
            int columns = result.getMetaData().getColumnCount();
            while (result.next()) {
                List<String> parts = new ArrayList<>();
                for (int i = 1; i <= columns; i++) {
                    parts.add(render(result.getObject(i)));
                }
                rows.add(String.join(",", parts));
            }
            return rows;
        }
    }

    private static String render(Object value) {
        return (value instanceof BigDecimal exact ? exact.toPlainString() : String.valueOf(value)) + ":" + value.getClass().getSimpleName();
    }
}
