package cz.stochel.ormconvertor.javatests.hibernate;

import static org.junit.jupiter.api.Assertions.assertEquals;

import cz.stochel.ormconvertor.javatests.TestDatabase;
import cz.stochel.ormconvertor.javatests.TestSchema;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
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
 * What a foreign key that references another unique column than the key does to a join in
 * Hibernate 7.4.5 over SQL Server, the fact the refusal of a query through such a relation
 * rests on (decision 226): the join along the association compares the foreign key with the
 * column {@code referencedColumnName} names, so the row it reaches is another one than a join
 * onto the primary key would.
 */
@Tag("integration")
class AlternateKeyClaimsTest {

    @Entity(name = "HbAltCustomer")
    @Table(name = "HbAltCustomers")
    public static class HbAltCustomer implements Serializable {
        @Id
        @Column(name = "id")
        private Integer id;

        @Column(name = "code")
        private Integer code;
    }

    @Entity(name = "HbAltOrder")
    @Table(name = "HbAltOrders")
    public static class HbAltOrder {
        @Id
        @Column(name = "id")
        private Integer id;

        @ManyToOne
        @JoinColumn(name = "customerCode", referencedColumnName = "code")
        private HbAltCustomer customer;
    }

    private static SessionFactory factory;

    /** Customer 1 has the code 2 and customer 2 the code 1; the order references the code 1. */
    @BeforeAll
    static void createTheTables() throws Exception {
        TestSchema.create();
        String schema = TestDatabase.schemaName();
        try (Connection connection = TestDatabase.open(); Statement statement = connection.createStatement()) {
            statement.execute("CREATE TABLE " + schema + ".HbAltCustomers (id int PRIMARY KEY, code int NOT NULL UNIQUE)");
            statement.execute("CREATE TABLE " + schema + ".HbAltOrders (id int PRIMARY KEY, customerCode int NOT NULL)");
            statement.execute("INSERT INTO " + schema + ".HbAltCustomers VALUES (1, 2), (2, 1)");
            statement.execute("INSERT INTO " + schema + ".HbAltOrders VALUES (10, 1)");
        }

        factory = HibernateBootstrap.build("none", HbAltCustomer.class, HbAltOrder.class);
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
        try (Session session = factory.openSession()) {
            assertEquals(
                    List.of(2),
                    session.createSelectionQuery("select c.id from HbAltOrder o join o.customer c", Integer.class).getResultList());
            assertEquals(
                    List.of(2),
                    session.createSelectionQuery("select o.customer.id from HbAltOrder o", Integer.class).getResultList());
        }
    }
}
