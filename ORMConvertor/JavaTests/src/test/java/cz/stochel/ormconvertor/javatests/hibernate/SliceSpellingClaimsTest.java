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
import org.hibernate.Session;
import org.hibernate.SessionFactory;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * How Hibernate 7.4.5 spells a slice in the text of HQL (measured 2026-12-14) - what the
 * dialect hook of the JPQL parser reads in a Hibernate source, and what the JPQL builder
 * writes into the body of an intermediate result. Beside {@code limit n} the language takes
 * the standard {@code fetch first|next n row|rows only}, after an optional
 * {@code offset n [row|rows]}; the count is a whole number or a parameter. The clauses stand
 * in one order - limit, offset, fetch -, limit and fetch do not stand together, and nothing
 * follows a fetch. The fetch clause has two forms that take other rows than a count:
 * {@code with ties}, which the tool reads as the slice with ties (decision 244), and a
 * percentage, which it reads and refuses by name ({@code HqlFetchClauseTest} of the .NET suite).
 *
 * <p>The rows: ids 1 to 5 in the groups 1, 2, 2, 3, 3, so that the second row by group is
 * tied with the third.
 */
@Tag("integration")
class SliceSpellingClaimsTest {

    @Entity(name = "SsValue")
    @Table(name = "SsValues")
    public static class SsValue {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "grp")
        private Integer grp;
    }

    static final String BARE = "select v.id from SsValue v";
    static final String BY_ID = BARE + " order by v.id";
    static final String BY_GROUP = BARE + " order by v.grp";

    private static SessionFactory factory;
    private static Session session;

    @BeforeAll
    static void createTheTable() throws Exception {
        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".SsValues (id int PRIMARY KEY, grp int NOT NULL)");
            statement.execute("INSERT INTO " + schema + ".SsValues VALUES (1, 1), (2, 2), (3, 2), (4, 3), (5, 3)");
        }

        factory = HibernateBootstrap.build("none", SsValue.class);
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

    /** The fetch clause is the count of a limit: first or next, row or rows, in any case of the letters, with or without an ordering. */
    @Test
    void theFetchClauseIsTheCountOfALimit() {
        assertEquals(List.of(1, 2), rows(BY_ID + " limit 2"));
        assertEquals(List.of(1, 2), rows(BY_ID + " fetch first 2 rows only"));
        assertEquals(List.of(1, 2), rows(BY_ID + " fetch next 2 rows only"));
        assertEquals(List.of(1, 2), rows(BY_ID + " fetch first 2 row only"));
        assertEquals(List.of(1), rows(BY_ID + " fetch next 1 row only"));
        assertEquals(List.of(1, 2), rows(BY_ID + " FETCH FIRST 2 ROWS ONLY"));
        assertEquals(List.of(), rows(BY_ID + " fetch first 0 rows only"));
        assertEquals(2, rows(BARE + " fetch first 2 rows only").size());
    }

    /** An offset stands before the fetch clause and alone, with rows, row or neither. */
    @Test
    void anOffsetStandsBeforeTheFetchClause() {
        assertEquals(List.of(2, 3), rows(BY_ID + " offset 1 rows fetch first 2 rows only"));
        assertEquals(List.of(2, 3), rows(BY_ID + " offset 1 row fetch next 2 rows only"));
        assertEquals(List.of(2, 3), rows(BY_ID + " offset 1 fetch first 2 rows only"));
        assertEquals(List.of(2, 3), rows(BY_ID + " limit 2 offset 1"));
        assertEquals(List.of(2, 3, 4, 5), rows(BY_ID + " offset 1 rows"));
        assertEquals(List.of(2, 3, 4, 5), rows(BY_ID + " offset 1 row"));
        assertEquals(List.of(2, 3, 4, 5), rows(BY_ID + " offset 1"));
    }

    /** The count is a parameter as well, named or positional. */
    @Test
    void theCountIsAParameter() {
        assertEquals(List.of(1, 2), session.createSelectionQuery(BY_ID + " fetch first :n rows only", Integer.class)
                .setParameter("n", 2).getResultList());
        assertEquals(List.of(1, 2), session.createSelectionQuery(BY_ID + " fetch first ?1 rows only", Integer.class)
                .setParameter(1, 2).getResultList());
        assertEquals(List.of(3, 4), session.createSelectionQuery(BY_ID + " offset :n rows fetch first :n rows only", Integer.class)
                .setParameter("n", 2).getResultList());
    }

    /** The slice of an intermediate result, a derived table, a subquery and a set operand takes the same spelling. */
    @Test
    void theFetchClauseSlicesANestedQuery() {
        assertEquals(List.of(1, 2), rows("with s as (select v.id as id from SsValue v order by v.id fetch first 2 rows only) select s.id from s s"));
        assertEquals(List.of(2, 3), rows("with s as (select v.id as id from SsValue v order by v.id offset 1 rows fetch first 2 rows only) select s.id from s s"));
        assertEquals(List.of(5, 4), rows("select d.id from (select v.id as id from SsValue v order by v.id desc fetch first 2 rows only) d"));
        assertEquals(List.of(4, 5), rows("select w.id from SsValue w where w.id in (select v.id from SsValue v order by v.id desc fetch first 2 rows only) order by w.id"));
        assertEquals(List.of(1, 5), rows("select v.id from SsValue v where v.id = 5 union (select v.id from SsValue v order by v.id fetch first 1 rows only)").stream().sorted().toList());
        assertEquals(List.of(5, 2), rows("(select v.id from SsValue v where v.id = 5 union select v.id from SsValue v where v.id < 3) order by 1 desc fetch first 2 rows only"));
    }

    /** With ties takes the rows tied with the last one too, and a percentage takes a share of the rows - neither is a count. */
    @Test
    void withTiesAndAPercentageTakeOtherRowsThanACount() {
        assertEquals(2, rows(BY_GROUP + " fetch first 2 rows only").size());
        assertEquals(List.of(1, 2, 3), rows(BY_GROUP + ", v.id fetch first 3 rows only"));
        assertEquals(3, rows(BY_GROUP + " fetch first 2 rows with ties").size());
        assertEquals(3, rows(BY_GROUP + " fetch next 2 row with ties").size());
        assertEquals(List.of(1, 2, 3), rows(BY_ID + " fetch first 50 percent rows only"));
        assertEquals(List.of(1, 2), rows(BY_ID + " fetch first 40 percent rows only"));
        assertEquals(List.of(1, 2, 3), rows(BY_ID + " fetch first 50.0 percent rows only"));
        assertEquals(List.of(1, 2, 3), rows(BY_ID + " fetch first 50 percent rows with ties"));
        assertEquals(List.of(1), session.createSelectionQuery(BY_ID + " fetch first :n percent rows only", Integer.class)
                .setParameter("n", 2).getResultList());
    }

    /** The clauses stand in one order and limit and fetch never together; a clause cut short and a count that is no whole number are refused. */
    @Test
    void whatIsNoFetchClauseIsRefused() {
        refused(BY_ID + " limit 2 fetch first 1 rows only");
        refused(BY_ID + " limit 2 offset 1 fetch first 1 rows only");
        refused(BY_ID + " fetch first 1 rows only limit 2");
        refused(BY_ID + " fetch first 2 rows only fetch first 1 rows only");
        refused(BY_ID + " fetch first 2 rows only offset 1 rows");
        refused(BY_ID + " offset 1 limit 2");
        refused(BY_ID + " fetch first 2 rows");
        refused(BY_ID + " fetch first 2");
        refused(BY_ID + " fetch 2 rows only");
        refused(BY_ID + " fetch first rows only");
        refused(BY_ID + " fetch first 2.0 rows only");
        refused(BY_ID + " fetch first (2) rows only");
        refused(BY_ID + " fetch first 1 + 1 rows only");
    }

    private static void refused(String hql) {
        assertThrows(RuntimeException.class, () -> rows(hql), hql);
    }

    private static List<Integer> rows(String hql) {
        return session.createSelectionQuery(hql, Integer.class).getResultList();
    }
}
