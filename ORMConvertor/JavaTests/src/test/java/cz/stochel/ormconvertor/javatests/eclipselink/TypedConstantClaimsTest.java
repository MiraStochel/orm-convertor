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
import java.time.Duration;
import java.time.OffsetDateTime;
import java.util.List;
import java.util.Map;
import java.util.UUID;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What EclipseLink 5.0.0 makes of a constant of a date and time with an offset, a GUID and a
 * duration (decision 233). A moment with an offset written as a string it converts itself and
 * drops the offset, returning other rows without an error; the timestamp escape with an offset
 * fails. A GUID string it fails to convert, and a duration it stores serialized, so no literal
 * compares with one. The descriptor therefore leaves the GUID and the duration out, and native
 * SQL, in which SQL Server converts the quoted constant, returns the rows; a moment with an
 * offset it writes as the conversion into datetimeoffset, which EclipseLink hands through
 * (decision 235, TemporalConstantClaimsTest).
 */
@Tag("integration")
class TypedConstantClaimsTest {

    @Entity(name = "ElTypedConstant")
    @Table(name = "ElTypedConstants")
    public static class ElTypedConstant {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "stamp")
        private OffsetDateTime stamp;

        @Column(name = "token")
        private UUID token;

        @Column(name = "waited")
        private Duration waited;
    }

    private static final String GUID = "6f9619ff-8b86-d011-b42d-00c04fc964ff";

    private static EntityManagerFactory factory;

    /**
     * Row 2 is after 10:00 +01:00 by its instant and by its wall clock, row 3 by its instant
     * only (09:30 -02:00 is 11:30 UTC), row 1 by neither; row 2 carries the GUID; row 1 alone
     * waited under an hour and a half.
     */
    @BeforeAll
    static void createTheTable() throws Exception {
        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".ElTypedConstants (id int PRIMARY KEY, stamp datetimeoffset(7), "
                    + "token uniqueidentifier, waited time(7))");
            statement.execute("INSERT INTO " + schema + ".ElTypedConstants VALUES "
                    + "(1, '2025-03-31 08:00:00 +01:00', '00000000-0000-0000-0000-000000000001', '01:00:00'), "
                    + "(2, '2025-03-31 10:20:30 +01:00', '" + GUID + "', '01:30:00'), "
                    + "(3, '2025-03-31 09:30:00 -02:00', 'ffffffff-ffff-ffff-ffff-ffffffffffff', '02:00:00')");
        }

        factory = EclipseLinkBootstrap.build(
                "none",
                TypedConstantClaimsTest.class.getClassLoader(),
                null,
                List.of(ElTypedConstant.class),
                Map.of("eclipselink.session.customizer", JoinedHavingClaimsTest.SuiteSchema.class.getName()));
    }

    @AfterAll
    static void dropTheTable() throws Exception {
        if (factory != null) {
            factory.close();
        }
        TestSchema.drop();
    }

    @Test
    void aMomentWithAnOffsetWrittenAsAStringLosesItsOffset() {
        assertEquals(List.of(3), ids("x.stamp > '2025-03-31T10:00:00+01:00'"));
        assertThrows(RuntimeException.class, () -> ids("x.stamp > '2025-03-31 10:00:00 +01:00'"));
        assertThrows(RuntimeException.class, () -> ids("x.stamp > {ts '2025-03-31 10:00:00+01:00'}"));
    }

    @Test
    void aGuidAndADurationHaveNoLiteral() {
        assertThrows(RuntimeException.class, () -> ids("x.token = '" + GUID + "'"));
        assertThrows(RuntimeException.class, () -> ids("x.waited < '01:30:00'"));
    }

    @Test
    void nativeSqlConvertsTheQuotedConstant() {
        assertEquals(List.of(2, 3), nativeIds("stamp > '2025-03-31 10:00:00 +01:00'"));
        assertEquals(List.of(2), nativeIds("token = '" + GUID + "'"));
        assertEquals(List.of(1), nativeIds("waited < '01:30:00'"));
    }

    private static List<?> ids(String where) {
        EntityManager manager = factory.createEntityManager();
        try {
            return manager.createQuery("select x.id from ElTypedConstant x where " + where + " order by x.id").getResultList();
        } finally {
            manager.close();
        }
    }

    private static List<?> nativeIds(String where) {
        EntityManager manager = factory.createEntityManager();
        try {
            return manager.createNativeQuery(
                            "SELECT id FROM " + TestDatabase.schemaName() + ".ElTypedConstants WHERE " + where + " ORDER BY id")
                    .getResultList();
        } finally {
            manager.close();
        }
    }
}
