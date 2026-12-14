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
import java.util.List;
import java.util.Map;
import java.util.TreeSet;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What EclipseLink 5.0.0 does with a chain of two set operations - the spelling the JPQL
 * builder gives one. Measured on 2026-11-01 after the Java half of the limits run of
 * 2026-10-30 (series {@code unions}), where the builder wrote the left operand of a chain in
 * parentheses and EclipseLink refused every point beyond the first: its parser takes no
 * parenthesized operand of a set operation, on either side, and reads a bare chain left to
 * right whatever its operators - the SQL it writes groups {@code a union b intersect c} as
 * {@code (a UNION b) INTERSECT c}, against SQL Server's own precedence. The builder therefore
 * writes a chain bare from the left, and a nested right operand, which has no other spelling
 * of its grouping, goes out in native SQL for EclipseLink (profile
 * {@code RefusesParenthesizedSetOperands}, decision 113). The other half of the measurement
 * is the Hibernate test of the same name.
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

    private static EntityManagerFactory factory;

    @BeforeAll
    static void createTheTable() throws Exception {
        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".ScValues (id int PRIMARY KEY)");
            statement.execute("INSERT INTO " + schema + ".ScValues VALUES (1), (2), (3), (4)");
        }

        factory = EclipseLinkBootstrap.build(
                "none",
                SetOperationChainClaimsTest.class.getClassLoader(),
                null,
                List.of(ScValue.class),
                Map.of("eclipselink.session.customizer", JoinedHavingClaimsTest.SuiteSchema.class.getName()));
    }

    @AfterAll
    static void dropTheTable() throws Exception {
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

    /** The left operand in parentheses - the spelling of the builder before 2026-11-01 - is refused before the query runs. */
    @Test
    void aParenthesizedLeftOperandIsRefused() {
        assertThrows(IllegalArgumentException.class, () -> rows("(" + A + " union " + B + ") union " + C));
        assertThrows(IllegalArgumentException.class, () -> rows("(" + A + " union " + B + ") intersect " + C));
    }

    /** The right operand in parentheses is refused as well, so a right-nested grouping has no JPQL spelling for EclipseLink. */
    @Test
    void aParenthesizedRightOperandIsRefused() {
        assertThrows(IllegalArgumentException.class, () -> rows(A + " union (" + B + " union " + C + ")"));
        assertThrows(IllegalArgumentException.class, () -> rows(A + " union (" + B + " intersect " + C + ")"));
        assertThrows(IllegalArgumentException.class, () -> rows(A + " except (" + B + " except " + C + ")"));
    }

    /** One query in parentheses is refused like a parenthesized operand, so the JPQL parser reads none in an EclipseLink source. */
    @Test
    void aParenthesizedQueryIsRefused() {
        assertThrows(IllegalArgumentException.class, () -> rows("(" + A + ")"));
    }

    /**
     * An ordering after the last operand is refused as a malformed ending (measured 2026-12-14), so the builder
     * writes no ordering into an operand; one without a slice decides no row and is dropped (decision 240).
     */
    @Test
    void anOrderingAfterTheLastOperandIsRefused() {
        assertThrows(IllegalArgumentException.class, () -> rows(A + " union " + B + " order by v.id desc"));
        assertThrows(IllegalArgumentException.class, () -> rows(A + " union " + B + " order by 1 desc"));
    }

    private static List<Integer> rows(String jpql) {
        EntityManager manager = factory.createEntityManager();
        try {
            return List.copyOf(new TreeSet<>(manager.createQuery(jpql, Integer.class).getResultList()));
        } finally {
            manager.close();
        }
    }
}
