FILE: OrderState.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

public enum OrderState {
    Open(1),
    Shipped(2),
    Closed(3);

    private final int value;

    OrderState(int value) {
        this.value = value;
    }

    public int getValue() {
        return value;
    }

    public static OrderState fromValue(int value) {
        for (OrderState state : values()) {
            if (state.value == value) {
                return state;
            }
        }
        return null;
    }

    @Converter
    public static class IntConverter implements AttributeConverter<OrderState, Integer> {

        public IntConverter() {
        }

        @Override
        public Integer convertToDatabaseColumn(OrderState attribute) {
            return attribute == null ? null : Integer.valueOf(attribute.getValue());
        }

        @Override
        public OrderState convertToEntityAttribute(Integer dbData) {
            return dbData == null ? null : OrderState.fromValue(dbData.intValue());
        }
    }
}
```

FILE: Customer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity(name = "Customer")
@Table(name = "Customers", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @OneToOne(mappedBy = "Customer", fetch = FetchType.LAZY)
    private CustomerProfile Profile;

    public Customer() {
    }

    public int getCustomerId() {
        return this.CustomerId;
    }

    public void setCustomerId(int value) {
        this.CustomerId = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public CustomerProfile getProfile() {
        return this.Profile;
    }

    public void setProfile(CustomerProfile value) {
        this.Profile = value;
    }
}
```

FILE: CustomerProfile.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.MapsId;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity(name = "CustomerProfile")
@Table(name = "Profiles", schema = "{{schema}}")
public class CustomerProfile {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Nationalized
    @Column(name = "Nickname", nullable = false, length = 50)
    private String Nickname;

    @OneToOne(fetch = FetchType.LAZY, optional = false)
    @MapsId
    @JoinColumn(name = "CustomerId", nullable = false)
    private Customer Customer;

    public CustomerProfile() {
    }

    public int getCustomerId() {
        return this.CustomerId;
    }

    public void setCustomerId(int value) {
        this.CustomerId = value;
    }

    public String getNickname() {
        return this.Nickname;
    }

    public void setNickname(String value) {
        this.Nickname = value;
    }

    public Customer getCustomer() {
        return this.Customer;
    }

    public void setCustomer(Customer value) {
        this.Customer = value;
    }
}
```

FILE: Order.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity(name = "Order")
@Table(name = "Orders", schema = "{{schema}}")
public class Order {

    @Id
    @Column(name = "OrderId", nullable = false)
    private int OrderId;

    @ManyToOne(fetch = FetchType.LAZY, optional = true)
    @JoinColumn(name = "BuyerCustomerId", nullable = true)
    private Customer Buyer;

    @Convert(converter = OrderState.IntConverter.class)
    @Column(name = "State", nullable = false)
    private OrderState State;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
    private BigDecimal Total;

    public Order() {
    }

    public int getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(int value) {
        this.OrderId = value;
    }

    public Customer getBuyer() {
        return this.Buyer;
    }

    public void setBuyer(Customer value) {
        this.Buyer = value;
    }

    public OrderState getState() {
        return this.State;
    }

    public void setState(OrderState value) {
        this.State = value;
    }

    public BigDecimal getTotal() {
        return this.Total;
    }

    public void setTotal(BigDecimal value) {
        this.Total = value;
    }
}
```

FILE: FindShippedOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindShippedOrders {

    public static Query findShippedOrders(EntityManager em) {
        String jpql = "select o.OrderId, o.Total from Order o where o.State = Shop.OrderState.Shipped";
        return em.createQuery(jpql);
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```
select o.OrderId, o.Total from Order o where o.State = Shop.OrderState.Shipped
```

FILE: FindBuyerNames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindBuyerNames {

    public static Query findBuyerNames(EntityManager em) {
        String jpql = "select o.OrderId, b.Name from Order o left join o.Buyer b";
        return em.createQuery(jpql);
    }
}
```

FILE: FindBuyerNames.jpql | JpqlQuery
```
select o.OrderId, b.Name from Order o left join o.Buyer b
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        String jpql = "select c.CustomerId, p.Nickname from Customer c left join c.Profile p";
        return em.createQuery(jpql);
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```
select c.CustomerId, p.Nickname from Customer c left join c.Profile p
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a 'userEmail' context entry with the user's e-mail address; it was ignored and its value is not repeated here.",
    "The interface's system prompt supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of EF Core and Hibernate ORM only.",
    "EF Core conventions determine the table and column names: tables are named after the DbSet properties (Customers, Profiles, Orders), and the shadow foreign key of Order.Buyer is the column BuyerCustomerId, as in the given DDL.",
    "ShopContext.cs has no counterpart file in Hibernate ORM: its DbSets became the three @Entity classes and its default schema became schema = \"{{schema}}\" on every @Table. No configuration or persistence.xml is written, as required.",
    "The schema placeholder is written unquoted, exactly as {{schema}}; the real schema name is assumed to be a regular T-SQL identifier that needs no quoting.",
    "C# property names are kept as Java field names in PascalCase (OrderId, Total, Buyer, ...), with field access; the JPQL therefore uses the same attribute names as the source.",
    "OrderState is translated as a Java enum in its own file with role JavaEntity, because no other role fits; it is not an entity. Its numeric values 1, 2, 3 are stored through the nested AttributeConverter OrderState.IntConverter, applied explicitly with @Convert on Order.State, so no converter registration is needed.",
    "The converter returns null for a database value that is not 1, 2 or 3; no query of the input reads the State column into a result, so this does not affect the rows.",
    "FindShippedOrders uses the fully qualified enum literal Shop.OrderState.Shipped, which Hibernate renders through the converter as the integer 2.",
    "EF Core translates the navigations o.Buyer!.Name and c.Profile!.Nickname to LEFT JOINs (the '!' only suppresses a compiler warning), so both queries use an explicit 'left join' and return a row with null for an order without buyer or a customer without profile.",
    "CustomerProfile.CustomerId is both primary key and foreign key; it is mapped with @Id plus @OneToOne @MapsId @JoinColumn(name = \"CustomerId\"), and Customer.Profile is the inverse side (mappedBy = \"Customer\").",
    "No @GeneratedValue is used: the given tables declare no IDENTITY columns, and the queries only read.",
    "String columns are NVARCHAR and are marked with Hibernate's @Nationalized; decimal(10,2) is mapped to java.math.BigDecimal and int to int, so the projected values are Integer, BigDecimal and String.",
    "No ORDER BY is added, because the source queries have none; row order is left to the database in both cases.",
    "Projection queries return jakarta.persistence.Query created with em.createQuery(jpql); each row is an Object[] in the order of the members of the source projection."
  ]
}
```