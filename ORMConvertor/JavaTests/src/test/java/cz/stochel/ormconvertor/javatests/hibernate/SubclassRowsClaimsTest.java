package cz.stochel.ormconvertor.javatests.hibernate;

import static org.junit.jupiter.api.Assertions.assertEquals;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestSchema;
import jakarta.persistence.Column;
import jakarta.persistence.DiscriminatorColumn;
import jakarta.persistence.DiscriminatorValue;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Inheritance;
import jakarta.persistence.InheritanceType;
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
 * Which rows Hibernate 7.4.5 reads for the classes of a single-table hierarchy: a query over a
 * subclass reads the rows of the base class's table whose discriminator names the subclass,
 * a query over the base class every row. The subclass has no table and no key of its own, so
 * read as a flat class it is another table, or none (decision 230).
 */
@Tag("integration")
class SubclassRowsClaimsTest {

    @Entity(name = "HbParty")
    @Table(name = "HbParties")
    @Inheritance(strategy = InheritanceType.SINGLE_TABLE)
    @DiscriminatorColumn(name = "partyType")
    public abstract static class HbParty {
        @Id
        @Column(name = "id")
        protected Integer id;
    }

    @Entity(name = "HbBuyer")
    @DiscriminatorValue("B")
    public static class HbBuyer extends HbParty {
        @Column(name = "creditLimit")
        private Integer creditLimit;
    }

    @Entity(name = "HbVendor")
    @DiscriminatorValue("V")
    public static class HbVendor extends HbParty {
    }

    private static SessionFactory factory;

    /** Parties 1 and 3 are buyers, party 2 is a vendor. */
    @BeforeAll
    static void createTheTable() throws Exception {
        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".HbParties (id int PRIMARY KEY, partyType varchar(1) NOT NULL, creditLimit int NULL)");
            statement.execute("INSERT INTO " + schema + ".HbParties VALUES (1, 'B', 100), (2, 'V', NULL), (3, 'B', 300)");
        }

        factory = HibernateBootstrap.build("none", HbParty.class, HbBuyer.class, HbVendor.class);
    }

    @AfterAll
    static void dropTheTable() throws Exception {
        if (factory != null) {
            factory.close();
        }
        TestSchema.drop();
    }

    @Test
    void aQueryOverASubclassReadsTheRowsOfItsDiscriminator() {
        assertEquals(List.of(1, 3), ids("select b.id from HbBuyer b order by b.id"));
        assertEquals(List.of(2), ids("select v.id from HbVendor v order by v.id"));
    }

    @Test
    void aQueryOverTheBaseClassReadsEveryRow() {
        assertEquals(List.of(1, 2, 3), ids("select p.id from HbParty p order by p.id"));
    }

    private static List<Integer> ids(String hql) {
        try (Session session = factory.openSession()) {
            return session.createSelectionQuery(hql, Integer.class).getResultList();
        }
    }
}
