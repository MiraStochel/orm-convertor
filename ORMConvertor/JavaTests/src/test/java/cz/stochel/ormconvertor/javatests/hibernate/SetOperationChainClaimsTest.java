package cz.stochel.ormconvertor.javatests.hibernate;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertThrows;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestSchema;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.sql.Connection;
import java.sql.Statement;
import java.util.List;
import java.util.TreeSet;
import org.hibernate.Session;
import org.hibernate.SessionFactory;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What Hibernate 7.4.5 does with a chain of two set operations - the spelling the JPQL
 * builder gives one (measured 2026-11-01): a bare chain is read left to right whatever its
 * operators - the SQL it writes wraps {@code a union b} in a derived table before the
 * intersect, against SQL Server's own precedence -, and a parenthesized operand is read on
 * either side, the right one grouping the right side. The builder therefore writes a chain
 * bare from the left and parenthesizes a nested right operand, which Hibernate takes. The
 * other half of the measurement is the EclipseLink test of the same name, whose parser takes
 * no parenthesized operand.
 *
 * <p>The same parentheses are what the JPQL parser reads in a Hibernate source (measured
 * 2026-12-14): around one query and around a set operation, on either side, in a subquery
 * and in a derived table. An ordering and a slice belong to the query they follow - the last
 * operand of a bare chain, the query inside parentheses, and after a closing parenthesis what
 * the parentheses enclose -, so HQL slices an operand in place, which T-SQL writes only as a
 * derived table (decision 240; {@code SetOperandSliceTest} of the .NET suite runs the SQL the
 * tool writes for the queries here).
 *
 * <p>The sets: a = {1, 2, 3}, b = {2}, c = {2, 3} over the rows 1 to 4, so that the two
 * groupings of every mixed chain differ: (a union b) intersect c is {2, 3} where
 * a union (b intersect c) is {1, 2, 3}, and (a except b) except c is {1} where
 * a except (b except c) is {1, 2, 3}.
 */
@Tag("integration")
class SetOperationChainClaimsTest {

    @Entity(name = "ScValue")
    @Table(name = "ScValues")
    public static class ScValue {
        @Id
        @Column(name = "id")
        private Integer id;
    }

    static final String A = "select v.id from ScValue v where v.id <= 3";
    static final String B = "select v.id from ScValue v where v.id = 2";
    static final String C = "select v.id from ScValue v where v.id >= 2 and v.id <= 3";
    static final String D = "select v.id from ScValue v where v.id = 4";

    private static SessionFactory factory;
    private static Session session;

    @BeforeAll
    static void createTheTable() throws Exception {
        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".ScValues (id int PRIMARY KEY)");
            statement.execute("INSERT INTO " + schema + ".ScValues VALUES (1), (2), (3), (4)");
        }

        factory = HibernateBootstrap.build("none", ScValue.class);
        session = factory.openSession();
    }

    @AfterAll
    static void dropTheTable() throws Exception {
        if (session != null) {
            session.close();
        }
        if (factory != null) {
            factory.close();
        }
        TestSchema.drop();
    }

    /** A bare chain is read, and left to right: the union's result is what the intersect and the except apply to. */
    @Test
    void aBareChainIsReadLeftToRight() {
        assertEquals(List.of(1, 2, 3), rows(A + " union " + B + " union " + C));
        assertEquals(List.of(1, 2, 3), rows(A + " union all " + B + " union all " + C));
        assertEquals(List.of(2, 3), rows(A + " union " + B + " intersect " + C));
        assertEquals(List.of(2, 3), rows(A + " intersect " + B + " union " + C));
        assertEquals(List.of(1), rows(A + " except " + B + " except " + C));
    }

    /** The left operand in parentheses means the same as the bare chain. */
    @Test
    void aParenthesizedLeftOperandIsRead() {
        assertEquals(List.of(1, 2, 3), rows("(" + A + " union " + B + ") union " + C));
        assertEquals(List.of(2, 3), rows("(" + A + " union " + B + ") intersect " + C));
    }

    /** The right operand in parentheses groups the right side - the spelling the builder keeps for a nested right operand. */
    @Test
    void aParenthesizedRightOperandGroupsTheRightSide() {
        assertEquals(List.of(1, 2, 3), rows(A + " union (" + B + " union " + C + ")"));
        assertEquals(List.of(1, 2, 3), rows(A + " union (" + B + " intersect " + C + ")"));
        assertEquals(List.of(1, 2, 3), rows(A + " except (" + B + " except " + C + ")"));
    }

    /** One query in parentheses is that query: alone, on both sides of an operator, doubled and in the middle of a chain. */
    @Test
    void aParenthesizedQueryIsRead() {
        assertEquals(List.of(1, 2, 3), rows("(" + A + ")"));
        assertEquals(List.of(1, 2, 3), rows("(" + A + ") union (" + B + ")"));
        assertEquals(List.of(1, 2, 3), rows("((" + A + " union " + B + "))"));
        assertEquals(List.of(1, 2, 3), rows(A + " union ((" + B + " intersect " + C + "))"));
        assertEquals(List.of(1, 2, 3), rows(A + " union (" + B + ") union " + C));
        assertEquals(List.of(1), rows(A + " except (" + B + " union " + C + ")"));
        assertEquals(List.of(1, 2, 3), rows(A + " except " + B + " union " + C));
    }

    /** A parenthesized operand is read in a subquery, as its first operand too, and in a derived table. */
    @Test
    void aParenthesizedOperandIsReadInASubqueryAndInADerivedTable() {
        assertEquals(List.of(1), rows("select w.id from ScValue w where w.id in (" + A + " except (" + B + " union " + C + "))"));
        assertEquals(List.of(1, 3), rows("select w.id from ScValue w where w.id in ((" + A + ") except (" + B + "))"));
        assertEquals(List.of(1, 2, 3), rows("select d.id from (select v.id as id from ScValue v where v.id <= 3"
                + " union (select v.id as id from ScValue v where v.id = 2 intersect select v.id as id from ScValue v where v.id >= 2)) d"));
    }

    /** An ordering and a slice after the last operand of a bare chain are that operand's, not the chain's. */
    @Test
    void anOrderingAndASliceAfterABareChainBelongToTheLastOperand() {
        assertEquals(List.of(3, 4), rows(D + " union " + A + " order by v.id desc limit 1"));
        assertEquals(List.of(3, 4), rows(D + " union " + A + " order by 1 desc limit 1"));
        assertEquals(List.of(1, 2, 3), rows(A + " union " + B + " limit 1"));
        assertEquals(List.of(1, 2, 3), rows(A + " union " + B + " order by v.id desc"));
    }

    /**
     * A whole number as an ordering key is the item of the select list at that position, as in
     * SQL - in a plain query, at the second position and after the last operand of a chain: the
     * fact the JPQL reading of a Hibernate source resolves a position by. A constant would order
     * nothing, and the slice would keep the row the server reads first, 1.
     */
    @Test
    void aWholeNumberAsAnOrderingKeyIsThePositionOfASelectItem() {
        assertEquals(List.of(4), ordered("select v.id from ScValue v order by 1 desc limit 1"));
        assertEquals(List.of(4, 3), ordered("select v.id from ScValue v order by 1 desc limit 2"));
        assertEquals(List.of(4),
                session.createSelectionQuery("select 0 - v.id, v.id from ScValue v order by 2 desc limit 1", Object[].class)
                        .getResultList().stream().map(row -> (Integer) row[1]).toList());
        assertEquals(List.of(3, 4), rows(D + " union all " + A + " order by 1 desc limit 1"));
    }

    /** An operand is sliced in place: before an operator bare, and inside parentheses on either side. */
    @Test
    void anOperandIsSlicedInPlace() {
        assertEquals(List.of(3), rows(A + " order by v.id desc limit 2 except " + B));
        assertEquals(List.of(2, 3), rows("(" + A + " order by v.id desc limit 1) union " + B));
        assertEquals(List.of(3, 4), rows(D + " union (" + A + " order by v.id desc limit 1)"));
        assertEquals(List.of(2, 3, 4), rows(D + " union (" + A + " order by v.id desc limit 1) union " + B));
    }

    /** After a closing parenthesis a slice is the enclosed query's own, and an ordering orders the rows of the enclosed set operation. */
    @Test
    void whatFollowsAClosingParenthesisBelongsToWhatItEncloses() {
        assertEquals(List.of(3), ordered("(" + A + " order by v.id desc) limit 1"));
        assertEquals(List.of(3, 2, 1), ordered("(" + A + " union " + B + ") order by 1 desc"));
        assertEquals(List.of(4, 3), ordered("(" + A + " union " + D + ") order by 1 desc limit 2 union " + B));
    }

    /** An ordering or a slice after a parenthesized right operand is refused before the query runs. */
    @Test
    void aClauseAfterAParenthesizedRightOperandIsRefused() {
        assertThrows(RuntimeException.class, () -> rows(D + " union (" + A + ") limit 1"));
        assertThrows(RuntimeException.class, () -> rows(D + " union (" + A + ") order by 1 desc"));
    }

    private static List<Integer> rows(String hql) {
        return List.copyOf(new TreeSet<>(ordered(hql)));
    }

    private static List<Integer> ordered(String hql) {
        return session.createSelectionQuery(hql, Integer.class).getResultList();
    }
}
