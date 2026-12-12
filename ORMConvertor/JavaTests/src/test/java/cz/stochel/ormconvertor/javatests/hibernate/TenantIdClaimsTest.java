package cz.stochel.ormconvertor.javatests.hibernate;

import static org.junit.jupiter.api.Assertions.assertEquals;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestSchema;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.sql.Connection;
import java.sql.Statement;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import org.hibernate.Session;
import org.hibernate.SessionFactory;
import org.hibernate.annotations.TenantId;
import org.hibernate.context.spi.CurrentTenantIdentifierResolver;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What {@code @TenantId} on an attribute does to a query in Hibernate 7.4.5 over SQL Server,
 * the fact the refusal of a query over such an entity rests on (decision 225): a query over
 * the entity - at the root and in an entity join - reads the rows of one tenant only, and
 * which tenant is said by the resolver of the consumer's configuration, not by the mapping
 * or the query; a join through a collection of the entity reads the rows of every tenant.
 * Without a tenant no session opens at all.
 */
@Tag("integration")
class TenantIdClaimsTest {

    @Entity(name = "HbTenantPlain")
    @Table(name = "HbTenantRows")
    public static class HbTenantPlain {
        @Id
        @Column(name = "id")
        private Integer id;
    }

    @Entity(name = "HbTenantRow")
    @Table(name = "HbTenantRows")
    public static class HbTenantRow {
        @Id
        @Column(name = "id")
        private Integer id;

        @TenantId
        @Column(name = "companyId")
        private Integer companyId;
    }

    @Entity(name = "HbTenantOwner")
    @Table(name = "HbTenantOwners")
    public static class HbTenantOwner {
        @Id
        @Column(name = "id")
        private Integer id;

        @OneToMany
        @JoinColumn(name = "ownerId", insertable = false, updatable = false)
        private List<HbTenantRow> rows = new ArrayList<>();
    }

    /** The tenant of the sessions opened next; the configuration names the class. */
    public static class Company implements CurrentTenantIdentifierResolver<Integer> {
        static volatile Integer current = 1;

        @Override
        public Integer resolveCurrentTenantIdentifier() {
            return current;
        }

        @Override
        public boolean validateExistingCurrentSessions() {
            return false;
        }
    }

    private static SessionFactory resolved;

    private static SessionFactory unresolved;

    /** Owner 1 has the rows 10 (company 1), 11 and 12 (company 2). */
    @BeforeAll
    static void createTheTables() throws Exception {
        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".HbTenantOwners (id int PRIMARY KEY)");
            statement.execute(
                    "CREATE TABLE " + schema + ".HbTenantRows (id int PRIMARY KEY, ownerId int NOT NULL, companyId int NOT NULL)");
            statement.execute("INSERT INTO " + schema + ".HbTenantOwners VALUES (1)");
            statement.execute("INSERT INTO " + schema + ".HbTenantRows VALUES (10, 1, 1), (11, 1, 2), (12, 1, 2)");
        }

        resolved = HibernateBootstrap.build(
                "none",
                Map.of("hibernate.tenant_identifier_resolver", Company.class.getName()),
                HbTenantPlain.class, HbTenantRow.class, HbTenantOwner.class);
        unresolved = HibernateBootstrap.build("none", HbTenantPlain.class, HbTenantRow.class, HbTenantOwner.class);
    }

    @AfterAll
    static void dropTheTables() throws Exception {
        if (resolved != null) {
            resolved.close();
        }
        if (unresolved != null) {
            unresolved.close();
        }
        TestSchema.drop();
    }

    @Test
    void anEntityWithoutATenantReadsEveryRow() {
        assertEquals("[10, 11, 12]", ids(resolved, 1, "select i.id from HbTenantPlain i order by i.id"));
    }

    @Test
    void aQueryOverTheEntityReadsTheRowsOfTheResolvedTenant() {
        assertEquals("[10]", ids(resolved, 1, "select i.id from HbTenantRow i order by i.id"));
        assertEquals("[11, 12]", ids(resolved, 2, "select i.id from HbTenantRow i order by i.id"));
    }

    @Test
    void anEntityJoinReadsThemToo() {
        assertEquals("[10]", ids(resolved, 1, "select i.id from HbTenantPlain p join HbTenantRow i on i.id = p.id order by i.id"));
    }

    /** The one place the tenant is not asked for: the rows of every tenant come through a collection. */
    @Test
    void aJoinThroughACollectionReadsTheRowsOfEveryTenant() {
        assertEquals("[10, 11, 12]", ids(resolved, 2, "select i.id from HbTenantOwner o join o.rows i order by i.id"));
    }

    @Test
    void withoutATenantNoSessionOpens() {
        assertEquals("refused", ids(unresolved, 1, "select i.id from HbTenantRow i order by i.id"));
        assertEquals("refused", ids(unresolved, 1, "select i.id from HbTenantPlain i order by i.id"));
    }

    private static String ids(SessionFactory factory, int company, String hql) {
        Company.current = company;
        try (Session session = factory.openSession()) {
            return session.createSelectionQuery(hql, Integer.class).getResultList().toString();
        } catch (RuntimeException refusal) {
            return "refused";
        }
    }
}
