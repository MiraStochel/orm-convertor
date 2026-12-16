package cz.stochel.ormconvertor.javatests.mybatis;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertThrows;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestSchema;
import java.sql.Connection;
import java.sql.ResultSet;
import java.sql.Statement;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.time.OffsetDateTime;
import java.time.ZoneOffset;
import java.util.List;
import java.util.Map;
import java.util.TimeZone;
import java.util.function.Function;
import org.apache.ibatis.session.SqlSession;
import org.apache.ibatis.session.SqlSessionFactory;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What MyBatis 3.5.19 with mssql-jdbc 13.4.0 does with a moment, a moment with an offset and a
 * time of day (decisions 236 and 237), in a JVM whose zone skips 2025-03-30 02:30
 * (Europe/Prague). Its handlers of java.time hand the value to the driver as it is: a moment of
 * the skipped hour is bound, read and written whole. The driver binds a moment as a datetime2,
 * which SQL Server compares with a datetime column only after converting the column, so the
 * value the column holds is not found; {@code CAST(#{p} AS datetime)} finds it, inside a
 * {@code <foreach>} as well. An OffsetDateTime before 1582-10-15 the driver binds and writes
 * through the Julian calendar - not found, stored nine days early - and reads whole. A LocalTime
 * it sends as a datetime under its default ({@code sendTimeAsDatetime}): bound, SQL Server
 * refuses to compare it with a time, written, it lies on three hundredths of a second; with the
 * setting off in the connection URL both are whole. A time of day it reads whole either way.
 */
@Tag("integration")
class MomentClaimsTest {

    private static final LocalDateTime GAP = LocalDateTime.of(2025, 3, 30, 2, 30);
    private static final LocalDateTime LEGACY = LocalDateTime.of(2025, 3, 31, 10, 20, 30, 127_000_000);
    private static final OffsetDateTime OLD = OffsetDateTime.of(1500, 1, 1, 0, 0, 0, 0, ZoneOffset.UTC);
    private static final LocalTime CLOCK = LocalTime.of(8, 30, 0, 123_456_700);

    private static TimeZone zone;

    /** The driver's default. */
    private static SqlSessionFactory asDatetime;

    /** sendTimeAsDatetime=false in the URL. */
    private static SqlSessionFactory asTime;

    /** Row 1 a datetime off the millisecond grid and a fine time of day, row 2 the skipped hour and an offset moment of 1500. */
    @BeforeAll
    static void createTheTable() throws Exception {
        zone = TimeZone.getDefault();
        TimeZone.setDefault(TimeZone.getTimeZone("Europe/Prague"));

        TestSchema.create();
        String table = TestDatabase.schemaName() + ".MbMoments";
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + table + " (id int PRIMARY KEY, moment datetime2(7), legacy datetime, stamp datetimeoffset(7), clock time(7))");
            statement.execute("INSERT INTO " + table + " VALUES "
                    + "(1, '2025-03-31T10:20:30.1234567', '2025-03-31T10:20:30.127', '2025-03-31 10:20:30.1234567 +02:00', '08:30:00.1234567'), "
                    + "(2, '2025-03-30T02:30:00', '2025-03-30T02:30:00', '1500-01-01 00:00:00 +00:00', '08:30:00')");
        }

        String document = """
                <?xml version="1.0" encoding="UTF-8"?>
                <!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
                <mapper namespace="claims.Moment">
                <select id="moment" resultType="int">SELECT id FROM %1$s WHERE moment = #{p} ORDER BY id</select>
                <select id="legacy" resultType="int">SELECT id FROM %1$s WHERE legacy = #{p} ORDER BY id</select>
                <select id="legacyCast" resultType="int">SELECT id FROM %1$s WHERE legacy = CAST(#{p} AS datetime) ORDER BY id</select>
                <select id="legacyOptional" resultType="int">SELECT id FROM %1$s WHERE (CAST(#{p,jdbcType=TIMESTAMP} AS datetime) IS NULL OR legacy = CAST(#{p,jdbcType=TIMESTAMP} AS datetime)) ORDER BY id</select>
                <select id="legacyIn" resultType="int">SELECT id FROM %1$s WHERE legacy IN <foreach item="item" collection="list" open="(" separator="," close=")">CAST(#{item} AS datetime)</foreach> ORDER BY id</select>
                <select id="stamp" resultType="int">SELECT id FROM %1$s WHERE stamp = #{p} ORDER BY id</select>
                <select id="clock" resultType="int">SELECT id FROM %1$s WHERE clock = #{p} ORDER BY id</select>
                <select id="readMoment" resultType="java.time.LocalDateTime">SELECT moment FROM %1$s WHERE id = #{p}</select>
                <select id="readStamp" resultType="java.time.OffsetDateTime">SELECT stamp FROM %1$s WHERE id = #{p}</select>
                <select id="readClock" resultType="java.time.LocalTime">SELECT clock FROM %1$s WHERE id = #{p}</select>
                <insert id="write">INSERT INTO %1$s (id, moment, stamp, clock) VALUES (100, #{moment}, #{stamp}, #{clock})</insert>
                </mapper>
                """.formatted(table);

        asDatetime = MyBatisBootstrap.build(MomentClaimsTest.class.getClassLoader(), List.of(document));
        asTime = MyBatisBootstrap.build(MomentClaimsTest.class.getClassLoader(), List.of(document), TestDatabase.jdbcUrl() + ";sendTimeAsDatetime=false");
    }

    @AfterAll
    static void dropTheTable() throws Exception {
        try {
            TestSchema.drop();
        } finally {
            TimeZone.setDefault(zone);
        }
    }

    @Test
    void aMomentInTheSkippedHourIsCarriedWhole() throws Exception {
        assertEquals(List.of(2), work(asDatetime, s -> s.selectList("claims.Moment.moment", GAP)));
        assertEquals(GAP, work(asDatetime, s -> s.selectOne("claims.Moment.readMoment", 2)));
        assertEquals("2025-03-30T02:30:00", written(asDatetime, "moment", 126));
    }

    @Test
    void aBoundMomentDoesNotFindTheValueADatetimeHoldsUnlessConverted() {
        assertEquals(List.of(), work(asDatetime, s -> s.selectList("claims.Moment.legacy", LEGACY)));
        assertEquals(List.of(1), work(asDatetime, s -> s.selectList("claims.Moment.legacyCast", LEGACY)));
        assertEquals(List.of(2), work(asDatetime, s -> s.selectList("claims.Moment.legacyCast", GAP)));
        assertEquals(List.of(1, 2), work(asDatetime, s -> s.selectList("claims.Moment.legacyIn", List.of(LEGACY, GAP))));
    }

    /**
     * A moment the query tests for NULL (decision 241) against a datetime column: the conversion
     * into a datetime, with the JDBC type that types the null, stands in the test too (decisions 237 and 241).
     */
    @Test
    void aMomentTestedForNullIsConvertedInTheTestToo() {
        java.util.Map<String, Object> none = new java.util.HashMap<>();
        none.put("p", null);
        assertEquals(List.of(1, 2), work(asDatetime, s -> s.selectList("claims.Moment.legacyOptional", none)));
        assertEquals(List.of(1), work(asDatetime, s -> s.selectList("claims.Moment.legacyOptional", Map.of("p", LEGACY))));
    }

    @Test
    void anOffsetBefore1582IsBoundAndWrittenThroughTheJulianCalendar() throws Exception {
        assertEquals(List.of(), work(asDatetime, s -> s.selectList("claims.Moment.stamp", OLD)));
        assertEquals(OLD, work(asDatetime, s -> s.selectOne("claims.Moment.readStamp", 2)));
        assertEquals("1499-12-23T00:00:00Z", written(asDatetime, "stamp", 127));
    }

    @Test
    void aTimeOfDayIsADatetimeUnlessTheUrlSaysOtherwise() throws Exception {
        assertThrows(RuntimeException.class, () -> work(asDatetime, s -> s.selectList("claims.Moment.clock", CLOCK)));
        assertEquals("08:30:00.1233333", clock(asDatetime));
        assertEquals(List.of(1), work(asTime, s -> s.selectList("claims.Moment.clock", CLOCK)));
        assertEquals("08:30:00.1234567", clock(asTime));
        assertEquals(CLOCK, work(asDatetime, s -> s.selectOne("claims.Moment.readClock", 1)));
    }

    private static <T> T work(SqlSessionFactory factory, Function<SqlSession, T> work) {
        try (SqlSession session = factory.openSession(true)) {
            return work.apply(session);
        }
    }

    /** The time of day the factory writes, as SQL Server holds it. */
    private static String clock(SqlSessionFactory factory) throws Exception {
        return written(factory, "clock", 0, "CONVERT(varchar(16), clock)");
    }

    private static String written(SqlSessionFactory factory, String column, int style) throws Exception {
        return written(factory, column, style, "CONVERT(varchar(40), " + column + ", " + style + ")");
    }

    /** The row of the skipped hour, the offset moment of 1500 and the fine time of day inserted, one column read back. */
    private static String written(SqlSessionFactory factory, String column, int style, String read) throws Exception {
        work(factory, s -> s.insert("claims.Moment.write", Map.of("moment", GAP, "stamp", OLD, "clock", CLOCK)));

        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            try (ResultSet rows = statement.executeQuery("SELECT " + read + " FROM " + TestDatabase.schemaName() + ".MbMoments WHERE id = 100")) {
                rows.next();
                return rows.getString(1);
            } finally {
                statement.execute("DELETE FROM " + TestDatabase.schemaName() + ".MbMoments WHERE id = 100");
            }
        }
    }
}
