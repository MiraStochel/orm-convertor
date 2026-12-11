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
import org.hibernate.Session;
import org.hibernate.SessionFactory;
import org.hibernate.annotations.Filter;
import org.hibernate.annotations.FilterDef;
import org.hibernate.annotations.ParamDef;
import org.hibernate.annotations.SQLRestriction;
import org.hibernate.annotations.SoftDelete;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What a restriction the mapping puts on the rows of an entity or of a collection does to a
 * query in Hibernate 7.4.5 over SQL Server, the facts the refusal of a query over such an
 * entity or through such a collection rests on (decision 225): {@code @SQLRestriction} on a
 * class and {@code @SoftDelete} leave rows out of every query over the entity,
 * {@code @SQLRestriction} on a collection out of every join through it, and a
 * {@code @Filter} of either does once the session enables it - which no query says.
 */
@Tag("integration")
class RowRestrictionClaimsTest {

    @Entity(name = "HbPlainItem")
    @Table(name = "HbRestrictedItems")
    public static class HbPlainItem {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "ownerId")
        private Integer ownerId;
    }

    @Entity(name = "HbLiveItem")
    @Table(name = "HbRestrictedItems")
    @SQLRestriction("deleted = 0")
    public static class HbLiveItem {
        @Id
        @Column(name = "id")
        private Integer id;
    }

    @Entity(name = "HbSoftItem")
    @Table(name = "HbRestrictedItems")
    @SoftDelete(columnName = "deleted")
    public static class HbSoftItem {
        @Id
        @Column(name = "id")
        private Integer id;
    }

    @Entity(name = "HbTenantItem")
    @Table(name = "HbRestrictedItems")
    @FilterDef(name = "hbTenant", parameters = @ParamDef(name = "company", type = Integer.class))
    @Filter(name = "hbTenant", condition = "companyId = :company")
    public static class HbTenantItem {
        @Id
        @Column(name = "id")
        private Integer id;
    }

    @Entity(name = "HbRestrictedOwner")
    @Table(name = "HbRestrictedOwners")
    public static class HbRestrictedOwner {
        @Id
        @Column(name = "id")
        private Integer id;

        @OneToMany
        @JoinColumn(name = "ownerId", insertable = false, updatable = false)
        private List<HbPlainItem> items = new ArrayList<>();

        @OneToMany
        @JoinColumn(name = "ownerId", insertable = false, updatable = false)
        @SQLRestriction("deleted = 0")
        private List<HbPlainItem> liveItems = new ArrayList<>();

        @OneToMany
        @JoinColumn(name = "ownerId", insertable = false, updatable = false)
        @Filter(name = "hbTenant", condition = "companyId = :company")
        private List<HbPlainItem> tenantItems = new ArrayList<>();
    }

    private static SessionFactory factory;

    /** Owner 1 has items 10 (company 1), 11 (company 2, deleted) and 12 (company 2). */
    @BeforeAll
    static void createTheTables() throws Exception {
        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".HbRestrictedOwners (id int PRIMARY KEY)");
            statement.execute("CREATE TABLE " + schema
                    + ".HbRestrictedItems (id int PRIMARY KEY, ownerId int NOT NULL, companyId int NOT NULL, deleted bit NOT NULL)");
            statement.execute("INSERT INTO " + schema + ".HbRestrictedOwners VALUES (1)");
            statement.execute("INSERT INTO " + schema + ".HbRestrictedItems VALUES (10, 1, 1, 0), (11, 1, 2, 1), (12, 1, 2, 0)");
        }

        factory = HibernateBootstrap.build(
                "none", HbPlainItem.class, HbLiveItem.class, HbSoftItem.class, HbTenantItem.class, HbRestrictedOwner.class);
    }

    @AfterAll
    static void dropTheTables() throws Exception {
        if (factory != null) {
            factory.close();
        }
        TestSchema.drop();
    }

    @Test
    void anEntityWithoutARestrictionReadsEveryRow() {
        assertEquals(List.of(10, 11, 12), ids("select i.id from HbPlainItem i order by i.id", false));
    }

    @Test
    void aRestrictionOfTheClassLeavesRowsOutOfEveryQuery() {
        assertEquals(List.of(10, 12), ids("select i.id from HbLiveItem i order by i.id", false));
        assertEquals(List.of(10, 12), ids("select i.id from HbPlainItem p join HbLiveItem i on i.id = p.id order by i.id", false));
    }

    @Test
    void aSoftDeleteLeavesRowsOutOfEveryQuery() {
        assertEquals(List.of(10, 12), ids("select i.id from HbSoftItem i order by i.id", false));
    }

    @Test
    void aRestrictionOfTheCollectionLeavesRowsOutOfAJoinThroughIt() {
        assertEquals(List.of(10, 11, 12), ids("select i.id from HbRestrictedOwner o join o.items i order by i.id", false));
        assertEquals(List.of(10, 12), ids("select i.id from HbRestrictedOwner o join o.liveItems i order by i.id", false));
    }

    @Test
    void aFilterRestrictsOnceTheSessionEnablesIt() {
        assertEquals(List.of(10, 11, 12), ids("select i.id from HbTenantItem i order by i.id", false));
        assertEquals(List.of(10), ids("select i.id from HbTenantItem i order by i.id", true));
        assertEquals(List.of(10, 11, 12), ids("select i.id from HbRestrictedOwner o join o.tenantItems i order by i.id", false));
        assertEquals(List.of(10), ids("select i.id from HbRestrictedOwner o join o.tenantItems i order by i.id", true));
    }

    private static List<Integer> ids(String hql, boolean filtered) {
        try (Session session = factory.openSession()) {
            if (filtered) {
                session.enableFilter("hbTenant").setParameter("company", 1);
            }

            return session.createSelectionQuery(hql, Integer.class).getResultList();
        }
    }
}
