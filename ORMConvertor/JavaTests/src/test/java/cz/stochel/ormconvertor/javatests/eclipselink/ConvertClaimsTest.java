package cz.stochel.ormconvertor.javatests.eclipselink;

import static org.junit.jupiter.api.Assertions.assertEquals;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestSchema;
import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Converter;
import jakarta.persistence.Entity;
import jakarta.persistence.EntityManager;
import jakarta.persistence.EntityManagerFactory;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.sql.Connection;
import java.sql.Statement;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What an attribute converter does to a query in EclipseLink 5.0.0 over SQL Server, the fact the
 * refusal of a query reading a converted property rests on (decision 223): the query compares
 * the column with the converted value - true is the stored 'Y' - and hands the converted value
 * over, so what the source works with is neither the column's value nor what a translation
 * without the converter would read.
 */
@Tag("integration")
class ConvertClaimsTest {

    @Converter
    public static class YesNo implements AttributeConverter<Boolean, String> {
        @Override
        public String convertToDatabaseColumn(Boolean value) {
            return value == null ? null : value ? "Y" : "N";
        }

        @Override
        public Boolean convertToEntityAttribute(String stored) {
            return stored == null ? null : "Y".equals(stored);
        }
    }

    @Entity(name = "ElFlagged")
    @Table(name = "ElFlags")
    public static class ElFlagged {
        @Id
        @Column(name = "id")
        private Integer id;

        @Convert(converter = YesNo.class)
        @Column(name = "active")
        private Boolean active;
    }

    private static EntityManagerFactory factory;

    /** Row 1 is active ('Y'), row 2 is not ('N'). */
    @BeforeAll
    static void createTheTable() throws Exception {
        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".ElFlags (id int PRIMARY KEY, active char(1) NOT NULL)");
            statement.execute("INSERT INTO " + schema + ".ElFlags VALUES (1, 'Y'), (2, 'N')");
        }

        factory = EclipseLinkBootstrap.build(
                "none",
                ConvertClaimsTest.class.getClassLoader(),
                null,
                List.of(ElFlagged.class, YesNo.class),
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
    void theQueryComparesTheConvertedValue() {
        assertEquals(List.of("1"), query("select f.id from ElFlagged f where f.active = true"));
    }

    @Test
    void theQueryHandsTheConvertedValueOver() {
        assertEquals(List.of("true:Boolean", "false:Boolean"), query("select f.active from ElFlagged f order by f.id"));
    }

    private static List<String> query(String jpql) {
        EntityManager manager = factory.createEntityManager();
        try {
            List<String> rows = new ArrayList<>();
            for (Object value : manager.createQuery(jpql).getResultList()) {
                rows.add(value instanceof Boolean flag ? flag + ":Boolean" : String.valueOf(value));
            }
            return rows;
        } finally {
            manager.close();
        }
    }
}
