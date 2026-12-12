package cz.stochel.ormconvertor.javatests.eclipselink;

import static org.junit.jupiter.api.Assertions.assertEquals;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestSchema;
import jakarta.persistence.Column;
import jakarta.persistence.DiscriminatorType;
import jakarta.persistence.Entity;
import jakarta.persistence.EntityManager;
import jakarta.persistence.EntityManagerFactory;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.sql.Connection;
import java.sql.Statement;
import java.util.List;
import java.util.Map;
import org.eclipse.persistence.annotations.Multitenant;
import org.eclipse.persistence.annotations.MultitenantType;
import org.eclipse.persistence.annotations.TenantDiscriminatorColumn;
import org.eclipse.persistence.annotations.TenantTableDiscriminator;
import org.eclipse.persistence.annotations.TenantTableDiscriminatorType;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What {@code @Multitenant} does to a query in EclipseLink 5.0.0 over SQL Server, the fact
 * the refusal of a query over such an entity rests on (decision 225): under the default
 * type, a discriminator column in a shared table, every query over the entity reads the rows
 * of one tenant only, and under a table for each tenant it reads another table; which tenant
 * is said by a property of the persistence context, not by the mapping or the query, and
 * without it the query does not run.
 */
@Tag("integration")
class MultitenantClaimsTest {

    @Entity(name = "ElTenantPlain")
    @Table(name = "ElTenantRows")
    public static class ElTenantPlain {
        @Id
        @Column(name = "id")
        private Integer id;
    }

    @Entity(name = "ElTenantRow")
    @Table(name = "ElTenantRows")
    @Multitenant
    @TenantDiscriminatorColumn(name = "companyId", discriminatorType = DiscriminatorType.INTEGER)
    public static class ElTenantRow {
        @Id
        @Column(name = "id")
        private Integer id;
    }

    @Entity(name = "ElTenantTable")
    @Table(name = "ElTenantTables")
    @Multitenant(MultitenantType.TABLE_PER_TENANT)
    @TenantTableDiscriminator(type = TenantTableDiscriminatorType.SUFFIX)
    public static class ElTenantTable {
        @Id
        @Column(name = "id")
        private Integer id;
    }

    private static EntityManagerFactory factory;

    /** The shared table has the rows 10 (company 1), 11 and 12 (company 2); the table of tenant 1 has 30, that of tenant 2 has 40 and 41. */
    @BeforeAll
    static void createTheTables() throws Exception {
        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".ElTenantRows (id int PRIMARY KEY, companyId int NOT NULL)");
            statement.execute("CREATE TABLE " + schema + ".ElTenantTables_1 (id int PRIMARY KEY)");
            statement.execute("CREATE TABLE " + schema + ".ElTenantTables_2 (id int PRIMARY KEY)");
            statement.execute("INSERT INTO " + schema + ".ElTenantRows VALUES (10, 1), (11, 2), (12, 2)");
            statement.execute("INSERT INTO " + schema + ".ElTenantTables_1 VALUES (30)");
            statement.execute("INSERT INTO " + schema + ".ElTenantTables_2 VALUES (40), (41)");
        }

        factory = EclipseLinkBootstrap.build(
                "none",
                MultitenantClaimsTest.class.getClassLoader(),
                null,
                List.of(ElTenantPlain.class, ElTenantRow.class, ElTenantTable.class),
                Map.of("eclipselink.session.customizer", JoinedHavingClaimsTest.SuiteSchema.class.getName()));
    }

    @AfterAll
    static void dropTheTables() throws Exception {
        if (factory != null) {
            factory.close();
        }
        TestSchema.drop();
    }

    @Test
    void anEntityWithoutATenantReadsEveryRow() {
        assertEquals("[10, 11, 12]", ids(1, "select i.id from ElTenantPlain i order by i.id"));
        assertEquals("[10, 11, 12]", ids(null, "select i.id from ElTenantPlain i order by i.id"));
    }

    @Test
    void aQueryOverTheEntityReadsTheRowsOfTheTenantOfTheContext() {
        assertEquals("[10]", ids(1, "select i.id from ElTenantRow i order by i.id"));
        assertEquals("[11, 12]", ids(2, "select i.id from ElTenantRow i order by i.id"));
    }

    @Test
    void anEntityJoinReadsThemToo() {
        assertEquals("[11, 12]", ids(2, "select i.id from ElTenantPlain p join ElTenantRow i on i.id = p.id order by i.id"));
    }

    @Test
    void aTableForEachTenantReadsAnotherTable() {
        assertEquals("[30]", ids(1, "select t.id from ElTenantTable t order by t.id"));
        assertEquals("[40, 41]", ids(2, "select t.id from ElTenantTable t order by t.id"));
    }

    @Test
    void withoutATenantTheQueryDoesNotRun() {
        assertEquals("refused", ids(null, "select i.id from ElTenantRow i order by i.id"));
        assertEquals("refused", ids(null, "select t.id from ElTenantTable t order by t.id"));
    }

    private static String ids(Integer company, String jpql) {
        EntityManager manager = factory.createEntityManager();
        try {
            if (company != null) {
                manager.setProperty("eclipselink.tenant-id", String.valueOf(company));
            }

            return manager.createQuery(jpql, Integer.class).getResultList().toString();
        } catch (RuntimeException refusal) {
            return "refused";
        } finally {
            manager.close();
        }
    }
}
