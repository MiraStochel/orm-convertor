FILE: Customer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "Customers", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @OneToOne(mappedBy = "Customer")
    private CustomerProfile Profile;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer value) {
        CustomerId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public CustomerProfile getProfile() {
        return Profile;
    }

    public void setProfile(CustomerProfile value) {
        Profile = value;
    }
}
```

FILE: CustomerProfile.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.MapsId;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "Profiles", schema = "{{schema}}")
public class CustomerProfile {

    @Id
    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "Nickname", nullable = false, length = 50)
    private String Nickname;

    @OneToOne(optional = false)
    @MapsId
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId")
    private Customer Customer;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer value) {
        CustomerId = value;
    }

    public String getNickname() {
        return Nickname;
    }

    public void setNickname(String value) {
        Nickname = value;
    }

    public Customer getCustomer() {
        return Customer;
    }

    public void setCustomer(Customer value) {
        Customer = value;
    }
}
```

FILE: Order.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "Orders", schema = "{{schema}}")
public class Order {

    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @ManyToOne
    @JoinColumn(name = "BuyerCustomerId")
    private Customer Buyer;

    @Convert(converter = OrderStateConverter.class)
    @Column(name = "State", nullable = false)
    private OrderState State;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
    private BigDecimal Total;

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer value) {
        OrderId = value;
    }

    public Customer getBuyer() {
        return Buyer;
    }

    public void setBuyer(Customer value) {
        Buyer = value;
    }

    public OrderState getState() {
        return State;
    }

    public void setState(OrderState value) {
        State = value;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal value) {
        Total = value;
    }
}
```

FILE: OrderState.java | JavaEntity
```java
package Shop;

public enum OrderState {
    Open,
    Shipped,
    Closed
}
```

FILE: OrderStateConverter.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

@Converter
public class OrderStateConverter implements AttributeConverter<OrderState, Integer> {

    @Override
    public Integer convertToDatabaseColumn(OrderState attribute) {
        if (attribute == null) {
            return null;
        }
        return switch (attribute) {
            case Open -> 1;
            case Shipped -> 2;
            case Closed -> 3;
        };
    }

    @Override
    public OrderState convertToEntityAttribute(Integer dbData) {
        if (dbData == null) {
            return null;
        }
        return switch (dbData) {
            case 1 -> OrderState.Open;
            case 2 -> OrderState.Shipped;
            case 3 -> OrderState.Closed;
            default -> throw new IllegalArgumentException("Unknown order state: " + dbData);
        };
    }
}
```

FILE: FindShippedOrdersQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindShippedOrdersQuery {

    public static Query findShippedOrders(EntityManager em) {
        return em.createQuery(
                "select o.OrderId, o.Total from Order o where o.State = Shop.OrderState.Shipped");
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```jpql
select o.OrderId, o.Total from Order o where o.State = Shop.OrderState.Shipped
```

FILE: FindBuyerNamesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindBuyerNamesQuery {

    public static Query findBuyerNames(EntityManager em) {
        return em.createQuery(
                "select o.OrderId, b.Name from Order o left join o.Buyer b");
    }
}
```

FILE: FindBuyerNames.jpql | JpqlQuery
```jpql
select o.OrderId, b.Name from Order o left join o.Buyer b
```

FILE: FindNicknamesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindNicknamesQuery {

    public static Query findNicknames(EntityManager em) {
        return em.createQuery(
                "select c.CustomerId, p.Nickname from Customer c left join c.Profile p");
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```jpql
select c.CustomerId, p.Nickname from Customer c left join c.Profile p
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no Java file: the persistence unit is built by the caller from the annotated classes, the default schema is carried by the schema of every @Table, and the DbSets correspond to the entity classes.",
    "The Java class of each query file is named FindShippedOrdersQuery, FindBuyerNamesQuery and FindNicknamesQuery, because the input name FindShippedOrders.query.cs cannot be a Java class name; the JPQL files take the method name as stem: FindShippedOrders.jpql, FindBuyerNames.jpql, FindNicknames.jpql.",
    "OrderState is stored as INT with the values Open=1, Shipped=2, Closed=3, as EF Core does by default for enums. Hibernate's ORDINAL mapping would give 0, 1, 2, so an AttributeConverter (OrderStateConverter) maps the values.",
    "The JPQL comparison o.State = Shop.OrderState.Shipped relies on Hibernate applying the converter to the enum literal; no parameter is available because the query methods take only the entity manager.",
    "Customers, Orders and Profiles have no identity column, so no @GeneratedValue is used; the ids are assigned by the database inserts, as in the input.",
    "Customer.Profile is the inverse side of a one-to-one (mappedBy = Customer). CustomerProfile takes its id from Customer through @MapsId on the join column CustomerId, which matches the primary key and foreign key of Profiles.",
    "Order.Buyer is a nullable many-to-one through BuyerCustomerId; Customer.Profile is optional. The queries use explicit left joins, so that a missing buyer or profile gives a row with a null value, as the EF Core LINQ projections with optional navigations do.",
    "Each projection returns a raw Query (rows are Object[]) without ORDER BY, because the input has no ordering; the rows are compared as a set.",
    "Entity names equal the class names (Order, Customer, CustomerProfile); the JPQL keyword-like name Order is used as is.",
    "Field and property names follow the input in PascalCase, as in the worked example; the Java getters and setters use the same names.",
    "The Name and Nickname columns are NOT NULL and the Total column is DECIMAL(10,2); the length and precision attributes do not change the queries."
  ]
}
```