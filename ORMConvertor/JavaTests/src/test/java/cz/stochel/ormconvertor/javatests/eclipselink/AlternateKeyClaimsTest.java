package cz.stochel.ormconvertor.javatests.eclipselink;

import static org.junit.jupiter.api.Assertions.assertEquals;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestSchema;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.EntityManager;
import jakarta.persistence.EntityManagerFactory;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.sql.Connection;
import java.sql.Statement;
import java.util.List;
import java.util.Map;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/**
 * What a foreign key that references another unique column than the key does to a join in
 * EclipseLink 5.0.0 over SQL Server, the fact the refusal of a query through such a relation
 * rests on (decision 226): the join along the association compares the foreign key with the
 * column {@code referencedColumnName} names, so the row it reaches is another one than a join
 * onto the primary key would.
 */
@Tag("integration")
class AlternateKeyClaimsTest {

    @Entity(name = "ElAltCustomer")
    @Table(name = "ElAltCustomers")
    public static class ElAltCustomer {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "code")
        private Integer code;
    }

    @Entity(name = "ElAltOrder")
    @Table(name = "ElAltOrders")
    public static class ElAltOrder {
        @Id
        @Column(name = "id")
        private Integer id;

        @ManyToOne
        @JoinColumn(name = "customerCode", referencedColumnName = "code")
        private ElAltCustomer customer;
    }

    private static EntityManagerFactory factory;

    /** Customer 1 has the code 2 and customer 2 the code 1; the order references the code 1. */
    @BeforeAll
    static void createTheTables() throws Exception {
        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".ElAltCustomers (id int PRIMARY KEY, code int NOT NULL UNIQUE)");
            statement.execute("CREATE TABLE " + schema + ".ElAltOrders (id int PRIMARY KEY, customerCode int NOT NULL)");
            statement.execute("INSERT INTO " + schema + ".ElAltCustomers VALUES (1, 2), (2, 1)");
            statement.execute("INSERT INTO " + schema + ".ElAltOrders VALUES (10, 1)");
        }

        factory = EclipseLinkBootstrap.build(
                "none",
                AlternateKeyClaimsTest.class.getClassLoader(),
                null,
                List.of(ElAltCustomer.class, ElAltOrder.class),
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
    void theJoinComparesTheReferencedColumn() {
        EntityManager manager = factory.createEntityManager();
        try {
            assertEquals(
                    List.of(2),
                    manager.createQuery("select c.id from ElAltOrder o join o.customer c", Integer.class).getResultList());
            assertEquals(
                    List.of(2),
                    manager.createQuery("select o.customer.id from ElAltOrder o", Integer.class).getResultList());
        } finally {
            manager.close();
        }
    }
}
