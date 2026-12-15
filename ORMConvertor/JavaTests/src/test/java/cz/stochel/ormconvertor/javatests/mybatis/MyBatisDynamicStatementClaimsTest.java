package cz.stochel.ormconvertor.javatests.mybatis;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertThrows;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestSchema;
import java.sql.Connection;
import java.sql.Statement;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.exceptions.PersistenceException;
import org.apache.ibatis.session.SqlSession;
import org.apache.ibatis.session.SqlSessionFactory;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What MyBatis 3.5.19 makes of the tests of its dynamic tags, and that the one statement the
 * tool reads a dynamic statement as returns the rows of every member of the family (decision
 * 241). Each dynamic statement stands beside the static text the tool writes for it - the
 * branch under "its test does not hold, or the condition does", the test as a condition over
 * the bound value - and the two are run over the same values, a null among them.
 *
 * The facts of OGNL the reading rests on: a null is not equal to the empty text and a text of
 * spaces is not empty; a null flag is not set; a null number equals no number - and the
 * number 0 is equal to the empty text, which is why a test against {@code ''} is read only
 * over a parameter the source states as a text. A {@code <bind>} computes its value in OGNL,
 * which refuses to add a null to a text. And a fact of the binding: a null without a jdbcType
 * reaches SQL Server as a varbinary, so the static text states the type of every placeholder a
 * null may be bound to.
 */
@Tag("integration")
class MyBatisDynamicStatementClaimsTest {

    private static SqlSessionFactory factory;

    /** Ann with 1, the empty name with 5, no name with 0, "nullable" without an amount, a name of spaces with 3. */
    @BeforeAll
    static void createTheTable() throws Exception {
        TestSchema.create();
        String table = TestDatabase.schemaName() + ".MbDynamic";
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + table + " (id int PRIMARY KEY, name nvarchar(20) NULL, amount int NULL)");
            statement.execute("INSERT INTO " + table + " VALUES (1, N'Ann', 1), (2, N'', 5), (3, NULL, 0), (4, N'nullable', NULL), (5, N'  ', 3)");
        }

        String document = """
                <?xml version="1.0" encoding="UTF-8"?>
                <!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
                <mapper namespace="claims.Dynamic">
                <select id="ifs" resultType="int">SELECT id FROM %1$s
                  <where>
                    <if test="name != null and name != ''">name = #{name}</if>
                    <if test="amount != null">AND amount = #{amount}</if>
                  </where>
                  ORDER BY id</select>
                <select id="ifsAsOne" resultType="int">SELECT id FROM %1$s
                  WHERE (#{name,jdbcType=NVARCHAR} IS NULL OR (#{name,jdbcType=NVARCHAR} IS NOT NULL AND #{name,jdbcType=NVARCHAR} + 'x' = 'x') OR name = #{name,jdbcType=NVARCHAR})
                    AND (#{amount,jdbcType=INTEGER} IS NULL OR amount = #{amount,jdbcType=INTEGER})
                  ORDER BY id</select>

                <select id="flag" resultType="int">SELECT id FROM %1$s WHERE 1 = 1 <if test="flag">AND amount &gt; 3</if> ORDER BY id</select>
                <select id="flagAsOne" resultType="int">SELECT id FROM %1$s WHERE 1 = 1 AND ((#{flag,jdbcType=BOOLEAN} IS NULL OR #{flag,jdbcType=BOOLEAN} &lt;&gt; 1) OR amount &gt; 3) ORDER BY id</select>

                <select id="number" resultType="int">SELECT id FROM %1$s WHERE 1 = 1 <if test="amount == 1">AND name = N'Ann'</if> <if test="amount != 1">AND id &gt; 3</if> ORDER BY id</select>
                <select id="numberAsOne" resultType="int">SELECT id FROM %1$s WHERE 1 = 1
                    AND ((#{amount,jdbcType=INTEGER} IS NULL OR #{amount,jdbcType=INTEGER} &lt;&gt; 1) OR name = N'Ann')
                    AND ((#{amount,jdbcType=INTEGER} IS NOT NULL AND #{amount,jdbcType=INTEGER} = 1) OR id &gt; 3)
                  ORDER BY id</select>

                <select id="choose" resultType="int">SELECT id FROM %1$s
                  <where>
                    <choose>
                      <when test="name != null">name = #{name}</when>
                      <when test="amount != null">amount = #{amount}</when>
                      <otherwise>amount IS NULL</otherwise>
                    </choose>
                  </where>
                  ORDER BY id</select>
                <select id="chooseAsOne" resultType="int">SELECT id FROM %1$s
                  WHERE (#{name,jdbcType=NVARCHAR} IS NOT NULL AND name = #{name,jdbcType=NVARCHAR})
                     OR (#{name,jdbcType=NVARCHAR} IS NULL AND #{amount,jdbcType=INTEGER} IS NOT NULL AND amount = #{amount,jdbcType=INTEGER})
                     OR (#{name,jdbcType=NVARCHAR} IS NULL AND #{amount,jdbcType=INTEGER} IS NULL AND amount IS NULL)
                  ORDER BY id</select>

                <select id="numberAgainstText" resultType="int">SELECT id FROM %1$s WHERE 1 = 1 <if test="amount != ''">AND amount = #{amount}</if> ORDER BY id</select>

                <select id="untyped" resultType="int">SELECT id FROM %1$s WHERE #{name} IS NULL OR #{name} + 'x' = 'x' ORDER BY id</select>

                <select id="bound" resultType="int"><bind name="pattern" value="'%%' + text + '%%'"/>SELECT id FROM %1$s WHERE name LIKE #{pattern} ORDER BY id</select>
                </mapper>
                """.formatted(table);

        factory = MyBatisBootstrap.build(MyBatisDynamicStatementClaimsTest.class.getClassLoader(), List.of(document));
    }

    @AfterAll
    static void dropTheTable() throws Exception {
        TestSchema.drop();
    }

    /** A test for null and against the empty text: a null and an empty name leave the filter out, a name of spaces does not. */
    @Test
    void anIfOverATextAndANumberIsTheConditionUnderItsTest() {
        assertEquals(List.of(1, 2, 3, 4, 5), rows("ifs", values("name", null, "amount", null)));
        assertEquals(List.of(1, 2, 3, 4, 5), rows("ifs", values("name", "", "amount", null)));
        assertEquals(List.of(1), rows("ifs", values("name", "Ann", "amount", null)));
        assertEquals(List.of(2), rows("ifs", values("name", "", "amount", 5)));
        assertEquals(List.of(3), rows("ifs", values("name", null, "amount", 0)));

        // SQL Server pads the shorter text, so a name of spaces finds the empty name too - in both statements.
        assertEquals(List.of(2, 5), rows("ifs", values("name", "  ", "amount", null)));

        for (String name : new String[] { null, "", "  ", "Ann", "nullable" }) {
            for (Integer amount : new Integer[] { null, 0, 1, 5 }) {
                assertEquals(rows("ifs", values("name", name, "amount", amount)), rows("ifsAsOne", values("name", name, "amount", amount)), name + "/" + amount);
            }
        }
    }

    /** A flag is set where it is true; a null flag is not. */
    @Test
    void aFlagIsSetWhereItIsTrueAndANullOneIsNot() {
        assertEquals(List.of(2), rows("flag", values("flag", true)));
        assertEquals(List.of(1, 2, 3, 4, 5), rows("flag", values("flag", false)));
        assertEquals(List.of(1, 2, 3, 4, 5), rows("flag", values("flag", null)));

        for (Boolean flag : new Boolean[] { null, true, false }) {
            assertEquals(rows("flag", values("flag", flag)), rows("flagAsOne", values("flag", flag)), String.valueOf(flag));
        }
    }

    /** A number equals the number it is; a null number equals none and differs from every one. */
    @Test
    void aNumberAgainstANumberIsFalseOverANull() {
        assertEquals(List.of(1), rows("number", values("amount", 1)));
        assertEquals(List.of(4, 5), rows("number", values("amount", 2)));
        assertEquals(List.of(4, 5), rows("number", values("amount", null)));

        for (Integer amount : new Integer[] { null, 0, 1, 2 }) {
            assertEquals(rows("number", values("amount", amount)), rows("numberAsOne", values("amount", amount)), String.valueOf(amount));
        }
    }

    /** The first branch whose test holds, else the otherwise. */
    @Test
    void aChooseTakesTheFirstBranchWhoseTestHolds() {
        assertEquals(List.of(1), rows("choose", values("name", "Ann", "amount", 5)));
        assertEquals(List.of(2), rows("choose", values("name", null, "amount", 5)));
        assertEquals(List.of(4), rows("choose", values("name", null, "amount", null)));

        for (String name : new String[] { null, "", "Ann" }) {
            for (Integer amount : new Integer[] { null, 0, 5 }) {
                assertEquals(rows("choose", values("name", name, "amount", amount)), rows("chooseAsOne", values("name", name, "amount", amount)), name + "/" + amount);
            }
        }
    }

    /** OGNL takes the number 0 for equal to the empty text: the filter is left out for 0 and applies for 5. */
    @Test
    void theNumberZeroIsEqualToTheEmptyText() {
        assertEquals(List.of(1, 2, 3, 4, 5), rows("numberAgainstText", values("amount", 0)));
        assertEquals(List.of(2), rows("numberAgainstText", values("amount", 5)));
    }

    /** A bind computes its value in OGNL before the statement, and OGNL refuses to add a null to a text. */
    @Test
    void aBindComputesItsValueBeforeTheStatement() {
        assertEquals(List.of(1), rows("bound", values("text", "nn")));
        assertThrows(PersistenceException.class, () -> rows("bound", values("text", null)));
    }

    /**
     * MyBatis hands a null over without a type unless the placeholder states one, and SQL Server takes it for a
     * varbinary: beside a text it is an error even where a test for NULL guards it. With jdbcType the null is typed,
     * which is how the tool writes the placeholder of a parameter the query tests for NULL.
     */
    @Test
    void aNullWithoutAJdbcTypeIsAVarbinaryToTheServer() {
        assertThrows(PersistenceException.class, () -> rows("untyped", values("name", null)));
        assertEquals(List.of(1, 2, 3, 4, 5), rows("untyped", values("name", "")));
    }

    private static Map<String, Object> values(Object... pairs) {
        Map<String, Object> values = new HashMap<>();
        for (int index = 0; index < pairs.length; index += 2) {
            values.put((String) pairs[index], pairs[index + 1]);
        }

        return values;
    }

    private static List<Integer> rows(String statement, Map<String, Object> values) {
        try (SqlSession session = factory.openSession(true)) {
            return session.selectList("claims.Dynamic." + statement, values);
        }
    }
}
