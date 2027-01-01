FILE: Customer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Customers", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int customerId;

    @Column(name = "Name", nullable = false, length = 100)
    @Nationalized
    private String name;

    @OneToOne(mappedBy = "customer")
    private CustomerProfile profile;

    public int getCustomerId() {
        return customerId;
    }

    public void setCustomerId(int customerId) {
        this.customerId = customerId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public CustomerProfile getProfile() {
        return profile;
    }

    public void setProfile(CustomerProfile profile) {
        this.profile = profile;
    }
}
```

FILE: CustomerProfile.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.ForeignKey;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.MapsId;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Profiles", schema = "{{schema}}")
public class CustomerProfile {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int customerId;

    @Column(name = "Nickname", nullable = false, length = 50)
    @Nationalized
    private String nickname;

    @OneToOne(optional = false)
    @MapsId
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId", nullable = false,
            foreignKey = @ForeignKey(name = "FK_Profiles_Customers_CustomerId"))
    private Customer customer;

    public int getCustomerId() {
        return customerId;
    }

    public void setCustomerId(int customerId) {
        this.customerId = customerId;
    }

    public String getNickname() {
        return nickname;
    }

    public void setNickname(String nickname) {
        this.nickname = nickname;
    }

    public Customer getCustomer() {
        return customer;
    }

    public void setCustomer(Customer customer) {
        this.customer = customer;
    }
}
```

FILE: Order.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.ForeignKey;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "Orders", schema = "{{schema}}")
public class Order {

    @Id
    @Column(name = "OrderId", nullable = false)
    private int orderId;

    @ManyToOne
    @JoinColumn(name = "BuyerCustomerId", referencedColumnName = "CustomerId", nullable = true,
            foreignKey = @ForeignKey(name = "FK_Orders_Customers_BuyerCustomerId"))
    private Customer buyer;

    @Column(name = "State", nullable = false)
    private OrderState state;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
    private BigDecimal total;

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    public Customer getBuyer() {
        return buyer;
    }

    public void setBuyer(Customer buyer) {
        this.buyer = buyer;
    }

    public OrderState getState() {
        return state;
    }

    public void setState(OrderState state) {
        this.state = state;
    }

    public BigDecimal getTotal() {
        return total;
    }

    public void setTotal(BigDecimal total) {
        this.total = total;
    }
}
```

FILE: OrderState.java | JavaEntity
```java
package Shop;

import org.hibernate.annotations.EnumeratedValue;

public enum OrderState {

    Open(1),
    Shipped(2),
    Closed(3);

    @EnumeratedValue
    private final int code;

    OrderState(int code) {
        this.code = code;
    }

    public int getCode() {
        return code;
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
        String jpql = "select o.orderId, o.total from Order o where o.state = :state";
        return em.createQuery(jpql)
                .setParameter("state", OrderState.Shipped);
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```
select o.orderId, o.total from Order o where o.state = :state
```

FILE: FindBuyerNames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindBuyerNames {

    public static Query findBuyerNames(EntityManager em) {
        String jpql = "select o.orderId, b.name from Order o left join o.buyer b";
        return em.createQuery(jpql);
    }
}
```

FILE: FindBuyerNames.jpql | JpqlQuery
```
select o.orderId, b.name from Order o left join o.buyer b
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        String jpql = "select c.customerId, p.nickname from Customer c left join c.profile p";
        return em.createQuery(jpql);
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```
select c.customerId, p.nickname from Customer c left join c.profile p
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs produces no file. Its only content is HasDefaultSchema(\"{{schema}}\"), which is carried by the schema attribute of every @Table. Hibernate has no DbContext counterpart; the caller builds the persistence unit from the entity classes.",
    "Customer.Profile is the inverse side of a one-to-one association (mappedBy = \"customer\"). CustomerProfile.Customer is the owning side with @MapsId, so CustomerId is both the primary key and the foreign key of Profiles, as in the source. Both ids are Java int, matching the SQL INT columns.",
    "Order.Buyer is a @ManyToOne with a nullable BuyerCustomerId column. The foreign key name is given only for DDL; it has no effect on queries.",
    "OrderState keeps the values 1, 2 and 3 through @EnumeratedValue (org.hibernate.annotations.EnumeratedValue, assumed to exist in Hibernate ORM 7.4.5). No @Enumerated is used. Plain ordinal mapping would store 0, 1 and 2 and would not match the source data. The constant names keep the input spelling (Open, Shipped, Closed).",
    "The entity name Order is kept, as the class name requires. The assumption is that the HQL parser of Hibernate 7 accepts Order as an identifier in 'from Order o'. If it does not, the entity name would need a different spelling.",
    "FindShippedOrders binds the enum as the named parameter :state inside the method, because the query takes no parameter from the caller. The Java method is a Query-returning method with the JPQL text inlined as a string, and the .jpql file repeats the same text.",
    "FindBuyerNames and FindNicknames use explicit LEFT JOIN, because EF Core's optional navigation access (o.Buyer!.Name, c.Profile!.Nickname) becomes a LEFT JOIN and yields null for missing rows. The projections use the same column order as the anonymous types.",
    "Name and Nickname are NVARCHAR columns, so they are marked @Nationalized. This affects only DDL; query results are unchanged.",
    "decimal Total with Precision(10, 2) maps to BigDecimal with precision 10 and scale 2.",
    "The queries have no ORDER BY, as in the source, so the row order is not guaranteed and the caller must compare rows in a way that does not depend on order.",
    "The Java file for each query is named after its class (FindShippedOrders.java) and the JPQL file uses the same base name. The method name is the lower-camel-case form of the query name, as the task requires.",
    "All entity and query files use package Shop, the namespace of the input, and the schema {{schema}} is written in every @Table annotation."
  ]
}
```