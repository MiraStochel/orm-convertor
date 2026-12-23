package cz.stochel.ormconvertor.javatests.eclipselink;

import static org.junit.jupiter.api.Assertions.assertEquals;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestSchema;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.EntityManager;
import jakarta.persistence.EntityManagerFactory;
import jakarta.persistence.Id;
import jakarta.persistence.Query;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.sql.Connection;
import java.sql.ResultSet;
import java.sql.Statement;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import org.eclipse.persistence.config.HintValues;
import org.eclipse.persistence.config.QueryHints;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What EclipseLink 5.0.0 hands over for arithmetic with a decimal literal over SQL Server
 * (decision 260), the facts the JPQL writer's conversion of a decimal literal rests on.
 * EclipseLink binds the literal as a parameter, a Double the driver sends as a float, so the
 * server computes the product, the quotient, round, a sum and an average in floating point and
 * EclipseLink hands a Double over - and the conversion of an average into SQL's decimal then
 * rounds a floating-point average where the source cuts a decimal one off at the sixth place.
 * Written inline, under the hint, the literal makes the server compute the decimal, but
 * EclipseLink still hands a Double over. Converted into the decimal of its own precision and
 * scale, the type T-SQL gives the literal, the bound literal reaches the server as that decimal:
 * the server computes what the source computes, of the same precision and scale, and EclipseLink
 * hands the decimal over. Each value is rendered with its class; the shapes are those of the
 * SEDE queries s98005, s104035, s179026, s239739 and s596263.
 */
@Tag("integration")
class DecimalLiteralClaimsTest {

    @Entity(name = "ElDecimalLiteral")
    @Table(name = "ElDecimalLiterals")
    public static class ElDecimalLiteral {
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

    private static EntityManagerFactory factory;

    private static String table() {
        return TestDatabase.schemaName() + ".ElDecimalLiterals";
    }

    @BeforeAll
    static void createTheTable() throws Exception {
        TestSchema.create();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + table() + " (id int PRIMARY KEY, owner int NOT NULL, score int NULL, up int NOT NULL, down int NOT NULL, comments int NULL)");
            statement.execute("INSERT INTO " + table() + " VALUES (1, 1, 0, 1, 2, 3), (2, 1, 1, 0, 3, 1), (3, 1, 1, 2, 0, 1), (4, 2, NULL, 1, 1, NULL), (5, 2, 2, 5, 2, 2)");
        }

        factory = EclipseLinkBootstrap.build(
                "none",
                DecimalLiteralClaimsTest.class.getClassLoader(),
                null,
                List.of(ElDecimalLiteral.class),
                Map.of("eclipselink.session.customizer", JoinedHavingClaimsTest.SuiteSchema.class.getName()));
    }

    @AfterAll
    static void dropTheTable() throws Exception {
        if (factory != null) {
            factory.close();
        }
        TestSchema.drop();
    }

    /** The source: SQL Server computes each value as a decimal. */
    @Test
    void sqlComputesADecimal() throws Exception {
        assertEquals(List.of("1.666666666666:BigDecimal", "1.000000000000:BigDecimal"),
                sql("SELECT SUM(comments) * 1.0 / COUNT(id) FROM " + table() + " GROUP BY owner ORDER BY owner"));
        assertEquals(List.of("33.3000000000000:BigDecimal", "0.0000000000000:BigDecimal", "100.0000000000000:BigDecimal", "50.0000000000000:BigDecimal", "71.4000000000000:BigDecimal"),
                sql("SELECT ROUND(up * 1.0 / (down + up) * 100.0, 1) FROM " + table() + " ORDER BY id"));
        assertEquals(List.of("0.666666:BigDecimal"), sql("SELECT AVG(score + 0.0) FROM " + table() + " WHERE owner = 1"));
        assertEquals(List.of("3.0:BigDecimal"), sql("SELECT SUM(CASE WHEN owner = 1 THEN 1.0 END) FROM " + table()));
    }

    /** The literal is bound as a float: the server computes in floating point and EclipseLink hands a Double over. */
    @Test
    void aDecimalLiteralIsBoundAsAFloat() {
        assertEquals(List.of("float:String,53:Integer,0:Integer"),
                jpql("select function('SQL_VARIANT_PROPERTY', d.up * 1.0, 'BaseType'), function('SQL_VARIANT_PROPERTY', d.up * 1.0, 'Precision'), function('SQL_VARIANT_PROPERTY', d.up * 1.0, 'Scale') from ElDecimalLiteral d where d.id = 3", false));
        assertEquals(List.of("1.6666666666666667:Double", "1.0:Double"),
                jpql("select sum(d.comments) * 1.0 / count(d.id) from ElDecimalLiteral d group by d.owner order by d.owner", false));
        assertEquals(List.of("33.3:Double", "0.0:Double", "100.0:Double", "50.0:Double", "71.4:Double"),
                jpql("select round(d.up * 1.0 / (d.down + d.up) * 100.0, 1) from ElDecimalLiteral d order by d.id", false));
        assertEquals(List.of("3.0:Double"), jpql("select sum(case when d.owner = 1 then 1.0 else null end) from ElDecimalLiteral d", false));
        assertEquals(List.of("0.6666666666666666:Double"), jpql("select avg(d.score + 0.0) from ElDecimalLiteral d where d.owner = 1", false));
    }

    /** The conversion of decision 161 over a floating-point average rounds it, where SQL's average over the decimal is cut off. */
    @Test
    void theAverageOverABoundLiteralIsRoundedAtTheSixthPlace() {
        assertEquals(List.of("0.666667:BigDecimal"), jpql("select cast(avg(d.score + 0.0) as DECIMAL(38,6)) from ElDecimalLiteral d where d.owner = 1", false));
    }

    /** Inline, under the hint, the server computes the decimal, and EclipseLink still hands a Double over. */
    @Test
    void aLiteralWrittenInlineIsComputedAsADecimalAndHandedOverAsADouble() {
        assertEquals(List.of("numeric:String,24:Integer,12:Integer"),
                jpql("select function('SQL_VARIANT_PROPERTY', sum(d.comments) * 1.0 / count(d.id), 'BaseType'),"
                        + " function('SQL_VARIANT_PROPERTY', sum(d.comments) * 1.0 / count(d.id), 'Precision'),"
                        + " function('SQL_VARIANT_PROPERTY', sum(d.comments) * 1.0 / count(d.id), 'Scale') from ElDecimalLiteral d where d.owner = 1", true));
        assertEquals(List.of("1.666666666666:Double", "1.0:Double"),
                jpql("select sum(d.comments) * 1.0 / count(d.id) from ElDecimalLiteral d group by d.owner order by d.owner", true));
    }

    /**
     * The literal converted into the decimal T-SQL types it as - 1.0 a DECIMAL(2,1), 100.0 a
     * DECIMAL(4,1), 0.0 a DECIMAL(1,1): the server computes what the source computes, of the same
     * precision and scale, and EclipseLink hands the decimal over.
     */
    @Test
    void theLiteralConvertedIntoItsOwnDecimalHandsTheSourcesDecimalOver() {
        assertEquals(List.of("1.666666666666:BigDecimal", "1.000000000000:BigDecimal"),
                jpql("select sum(d.comments) * cast(1.0 as DECIMAL(2,1)) / count(d.id) from ElDecimalLiteral d group by d.owner order by d.owner", false));
        assertEquals(List.of("decimal:String,24:Integer,12:Integer"),
                jpql("select function('SQL_VARIANT_PROPERTY', sum(d.comments) * cast(1.0 as DECIMAL(2,1)) / count(d.id), 'BaseType'),"
                        + " function('SQL_VARIANT_PROPERTY', sum(d.comments) * cast(1.0 as DECIMAL(2,1)) / count(d.id), 'Precision'),"
                        + " function('SQL_VARIANT_PROPERTY', sum(d.comments) * cast(1.0 as DECIMAL(2,1)) / count(d.id), 'Scale') from ElDecimalLiteral d where d.owner = 1", false));
        assertEquals(List.of("33.3000000000000:BigDecimal", "0.0000000000000:BigDecimal", "100.0000000000000:BigDecimal", "50.0000000000000:BigDecimal", "71.4000000000000:BigDecimal"),
                jpql("select round(d.up * cast(1.0 as DECIMAL(2,1)) / (d.down + d.up) * cast(100.0 as DECIMAL(4,1)), 1) from ElDecimalLiteral d order by d.id", false));
        assertEquals(List.of("3.0:BigDecimal"), jpql("select sum(case when d.owner = 1 then cast(1.0 as DECIMAL(2,1)) else null end) from ElDecimalLiteral d", false));
        assertEquals(List.of("0.666666:BigDecimal"),
                jpql("select cast(avg(d.score + cast(0.0 as DECIMAL(1,1))) as DECIMAL(38,6)) from ElDecimalLiteral d where d.owner = 1", false));
    }

    /** A whole number and a floating-point literal need nothing: the server computes them in the source's type, and EclipseLink hands that type over. */
    @Test
    void wholeAndFloatingPointLiteralsKeepTheSourcesType() {
        assertEquals(List.of("2:Integer,int:String"),
                jpql("select d.up * 1, function('SQL_VARIANT_PROPERTY', d.up * 1, 'BaseType') from ElDecimalLiteral d where d.id = 3", false));
        assertEquals(List.of("3000000.0:Double,float:String"),
                jpql("select d.up * 1.5E6, function('SQL_VARIANT_PROPERTY', d.up * 1.5E6, 'BaseType') from ElDecimalLiteral d where d.id = 3", false));
    }

    /** Every spelling of a number with a fraction is a float on the server (decision 265), the one with an exponent among them; so is a whole number written with one. */
    @Test
    void aNumberWithAFractionOrAnExponentIsAFloatOnTheServer() {
        for (String number : List.of("1.5", "1.5d", "1.5f", "1.5E0")) {
            assertEquals(List.of("float:String"), jpql("select function('SQL_VARIANT_PROPERTY', d.up * " + number + ", 'BaseType') from ElDecimalLiteral d where d.id = 3", false), number);
            assertEquals(List.of("2.1666666666666665:Double"), jpql("select avg(d.score + " + number + ") from ElDecimalLiteral d where d.owner = 1", false), number);
        }
        assertEquals(List.of("0:Integer"), jpql("select d.up / 2 from ElDecimalLiteral d where d.id = 1", false));
        assertEquals(List.of("0.5:Double"), jpql("select d.up / 2E0 from ElDecimalLiteral d where d.id = 1", false));
    }

    /** The rejected alternative: the whole value converted into a decimal rounds the floating-point value where the source cuts the decimal off. */
    @Test
    void theWholeValueConvertedRoundsWhereTheSourceCutsOff() {
        assertEquals(List.of("1.666666666667:BigDecimal", "1.000000000000:BigDecimal"),
                jpql("select cast(sum(d.comments) * 1.0 / count(d.id) as DECIMAL(38,12)) from ElDecimalLiteral d group by d.owner order by d.owner", false));
    }

    /** The converted literal stands wherever a literal stands: compared with a parameter, in a list, in a grouping key under the hint that writes it inline. */
    @Test
    void theConvertedLiteralStandsWhereALiteralStands() {
        EntityManager manager = factory.createEntityManager();
        try {
            List<String> rows = new ArrayList<>();
            for (Object id : manager.createQuery("select d.id from ElDecimalLiteral d where d.up * cast(1.0 as DECIMAL(2,1)) / (d.down + d.up) > :share order by d.id")
                    .setParameter("share", new BigDecimal("0.5")).getResultList()) {
                rows.add(render(id));
            }
            assertEquals(List.of("3:Integer", "5:Integer"), rows);
        } finally {
            manager.close();
        }
        assertEquals(List.of("1:Integer", "3:Integer", "4:Integer"),
                jpql("select d.id from ElDecimalLiteral d where d.up * cast(1.0 as DECIMAL(2,1)) in (cast(1.0 as DECIMAL(2,1)), cast(2.0 as DECIMAL(2,1))) order by d.id", false));
        assertEquals(List.of("0.0:BigDecimal,1:Long", "1.0:BigDecimal,2:Long", "2.0:BigDecimal,1:Long", "5.0:BigDecimal,1:Long"),
                jpql("select d.up * cast(1.0 as DECIMAL(2,1)), count(d) from ElDecimalLiteral d group by d.up * cast(1.0 as DECIMAL(2,1)) order by d.up * cast(1.0 as DECIMAL(2,1))", true));
    }

    private static List<String> jpql(String jpql, boolean inline) {
        EntityManager manager = factory.createEntityManager();
        try {
            Query query = manager.createQuery(jpql);
            if (inline) {
                query.setHint(QueryHints.BIND_PARAMETERS, HintValues.FALSE);
            }
            List<String> rows = new ArrayList<>();
            for (Object row : query.getResultList()) {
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
        } finally {
            manager.close();
        }
    }

    private static List<String> sql(String sql) throws Exception {
        try (Connection connection = TestDatabase.open();
             Statement statement = connection.createStatement();
             ResultSet result = statement.executeQuery(sql)) {
            List<String> rows = new ArrayList<>();
            while (result.next()) {
                rows.add(render(result.getObject(1)));
            }
            return rows;
        }
    }

    private static String render(Object value) {
        return (value instanceof BigDecimal exact ? exact.toPlainString() : String.valueOf(value)) + ":" + value.getClass().getSimpleName();
    }
}
