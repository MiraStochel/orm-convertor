package cz.stochel.ormconvertor.javatests.mybatis;

import static org.junit.jupiter.api.Assertions.assertEquals;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestSchema;
import java.sql.Connection;
import java.sql.Statement;
import java.time.Duration;
import java.time.LocalTime;
import java.util.List;
import java.util.Map;
import java.util.function.Function;
import java.util.function.Supplier;
import org.apache.ibatis.session.SqlSession;
import org.apache.ibatis.session.SqlSessionFactory;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * Which Java type MyBatis 3.5.19 with mssql-jdbc 13.4.0 reads a column of SQL Server into
 * (decision 254), and what it hands over for a row whose every column is NULL (decision 255). A
 * {@code byte} over a tinyint is signed: 200 comes back as -56 without a word, where a
 * {@code short} holds every value the column holds and binds one as a parameter. MyBatis has no
 * type handler for {@code Duration}: a {@code <result>} over one refuses the mapper, where a
 * {@code LocalTime} reads the time of day. A row whose every column is NULL MyBatis hands over as
 * null in its place in the list - under {@code resultType="map"}, under a result map of a map
 * and under a row class alike -, unless the configuration sets {@code returnInstanceForEmptyRow};
 * a row with a value keeps only the columns that hold one.
 */
@Tag("integration")
class ColumnTypeClaimsTest {

    public static class ByteRow {
        private byte points;

        public byte getPoints() {
            return points;
        }

        public void setPoints(byte value) {
            this.points = value;
        }
    }

    public static class ShortRow {
        private short points;

        public short getPoints() {
            return points;
        }

        public void setPoints(short value) {
            this.points = value;
        }
    }

    public static class DurationRow {
        private Duration doors;

        public Duration getDoors() {
            return doors;
        }

        public void setDoors(Duration value) {
            this.doors = value;
        }
    }

    public static class ClockRow {
        private LocalTime doors;

        public LocalTime getDoors() {
            return doors;
        }

        public void setDoors(LocalTime value) {
            this.doors = value;
        }
    }

    /** A row class of the two columns of the origin, as a typed projection would be written. */
    public static class OriginRow {
        private String City;

        private String Country;

        public String getCity() {
            return City;
        }

        public void setCity(String value) {
            this.City = value;
        }

        public String getCountry() {
            return Country;
        }

        public void setCountry(String value) {
            this.Country = value;
        }

        @Override
        public String toString() {
            return "OriginRow{" + City + ", " + Country + "}";
        }
    }

    private static final String NAME = ColumnTypeClaimsTest.class.getName();

    private static String table;

    /** Row 1 a tinyint above 127, doors at 18:30, no origin; row 2 below it, at 19:00, Brno without a country. */
    @BeforeAll
    static void createTheTable() throws Exception {
        TestSchema.create();
        table = TestDatabase.schemaName() + ".MbColumnTypes";
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + table + " (id int PRIMARY KEY, points tinyint, doors time(0), city nvarchar(60), country char(2))");
            statement.execute("INSERT INTO " + table + " VALUES (1, 200, '18:30:00', NULL, NULL), (2, 100, '19:00:00', N'Brno', NULL)");
        }
    }

    @AfterAll
    static void dropTheTable() throws Exception {
        TestSchema.drop();
    }

    private static String mapper(String namespace, String body) {
        return """
                <?xml version="1.0" encoding="UTF-8"?>
                <!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
                        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
                <mapper namespace="%s">
                %s
                </mapper>
                """.formatted(namespace, body);
    }

    private static String closedMap(String type, String column, String property, String jdbcType) {
        return "<resultMap id=\"Row\" type=\"" + type + "\" autoMapping=\"false\"><result column=\"" + column + "\" property=\"" + property
                + "\" jdbcType=\"" + jdbcType + "\"/></resultMap>";
    }

    private static <T> T work(List<String> documents, boolean emptyRowAsInstance, Function<SqlSession, T> work) {
        SqlSessionFactory factory = MyBatisBootstrap.build(ColumnTypeClaimsTest.class.getClassLoader(), documents);
        factory.getConfiguration().setReturnInstanceForEmptyRow(emptyRowAsInstance);
        try (SqlSession session = factory.openSession(true)) {
            return work.apply(session);
        }
    }

    @Test
    void aByteOverATinyintIsSignedAndAShortHoldsTheValue() {
        String bytes = mapper("claims.ByteColumn", closedMap(NAME + "$ByteRow", "points", "points", "TINYINT")
                + "<select id=\"s\" resultMap=\"Row\">SELECT points FROM " + table + " WHERE id = 1</select>");
        String shorts = mapper("claims.ShortColumn", closedMap(NAME + "$ShortRow", "points", "points", "TINYINT")
                + "<select id=\"s\" resultMap=\"Row\">SELECT points FROM " + table + " WHERE id = 1</select>"
                + "<select id=\"bound\" resultType=\"int\">SELECT id FROM " + table + " WHERE points = #{p} ORDER BY id</select>");

        assertEquals("""
                byte read: -56
                short read: 200
                short bound: [1]""", String.join("\n",
                "byte read: " + outcome(() -> ((ByteRow) work(List.of(bytes), false, s -> s.selectOne("claims.ByteColumn.s"))).getPoints()),
                "short read: " + outcome(() -> ((ShortRow) work(List.of(shorts), false, s -> s.selectOne("claims.ShortColumn.s"))).getPoints()),
                "short bound: " + outcome(() -> work(List.of(shorts), false, s -> s.selectList("claims.ShortColumn.bound", Map.of("p", (short) 200))))));
    }

    @Test
    void aDurationHasNoTypeHandlerAndALocalTimeReadsATime() {
        String durations = mapper("claims.DurationColumn", closedMap(NAME + "$DurationRow", "doors", "doors", "TIME")
                + "<select id=\"s\" resultMap=\"Row\">SELECT doors FROM " + table + " WHERE id = 1</select>");
        String clocks = mapper("claims.ClockColumn", closedMap(NAME + "$ClockRow", "doors", "doors", "TIME")
                + "<select id=\"s\" resultMap=\"Row\">SELECT doors FROM " + table + " WHERE id = 1</select>");

        assertEquals("""
                duration read: failed
                clock read: 18:30""", String.join("\n",
                "duration read: " + failedOr(() -> ((DurationRow) work(List.of(durations), false, s -> s.selectOne("claims.DurationColumn.s"))).getDoors()),
                "clock read: " + outcome(() -> ((ClockRow) work(List.of(clocks), false, s -> s.selectOne("claims.ClockColumn.s"))).getDoors())));
    }

    @Test
    void aRowOfNullsIsHandedOverAsNull() {
        String select = "SELECT city AS City, country AS Country FROM " + table + " ORDER BY id";
        String byMap = mapper("claims.NullRowMap", "<select id=\"s\" resultType=\"map\">" + select + "</select>"
                + "<select id=\"one\" resultType=\"map\">SELECT city AS City FROM " + table + " ORDER BY id</select>");
        String byResultMap = mapper("claims.NullRowResultMap",
                "<resultMap id=\"Row\" type=\"map\" autoMapping=\"false\"><result column=\"City\" property=\"City\" jdbcType=\"NVARCHAR\"/>"
                        + "<result column=\"Country\" property=\"Country\" jdbcType=\"CHAR\"/></resultMap>"
                        + "<select id=\"s\" resultMap=\"Row\">" + select + "</select>");
        String byClass = mapper("claims.NullRowClass", "<select id=\"s\" resultType=\"" + NAME + "$OriginRow\">" + select + "</select>");

        assertEquals("""
                map: [null, {City=Brno}]
                map of one column: [null, {City=Brno}]
                result map of a map: [null, {City=Brno}]
                row class: [null, OriginRow{Brno, null}]
                map with returnInstanceForEmptyRow: [{}, {City=Brno}]""", String.join("\n",
                "map: " + outcome(() -> work(List.of(byMap), false, s -> s.selectList("claims.NullRowMap.s"))),
                "map of one column: " + outcome(() -> work(List.of(byMap), false, s -> s.selectList("claims.NullRowMap.one"))),
                "result map of a map: " + outcome(() -> work(List.of(byResultMap), false, s -> s.selectList("claims.NullRowResultMap.s"))),
                "row class: " + outcome(() -> work(List.of(byClass), false, s -> s.selectList("claims.NullRowClass.s"))),
                "map with returnInstanceForEmptyRow: " + outcome(() -> work(List.of(byMap), true, s -> s.selectList("claims.NullRowMap.s")))));
    }

    /** The value as text, or the innermost message of what was thrown. */
    private static String outcome(Supplier<Object> value) {
        try {
            return String.valueOf(value.get());
        } catch (RuntimeException thrown) {
            Throwable root = thrown;
            while (root.getCause() != null) {
                root = root.getCause();
            }
            return "error: " + root.getClass().getSimpleName() + ": " + root.getMessage();
        }
    }

    /** "failed" where the call throws, the value otherwise; the message goes to the output, its wording being the framework's. */
    private static String failedOr(Supplier<Object> value) {
        String outcome = outcome(value);
        if (outcome.startsWith("error: ")) {
            System.out.println("ColumnTypeClaimsTest: " + outcome);
            return "failed";
        }
        return outcome;
    }
}
