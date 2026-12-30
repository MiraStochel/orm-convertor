FILE: Customer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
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

    @OneToOne(mappedBy = "Customer", fetch = FetchType.LAZY)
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
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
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

    @OneToOne(optional = false, fetch = FetchType.LAZY)
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId", insertable = false, updatable = false)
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

import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity(name = "ShopOrder")
@Table(name = "Orders", schema = "{{schema}}")
public class Order {

    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "BuyerCustomerId")
    private Customer Buyer;

    @Column(name = "State", nullable = false)
    private int State;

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

    public int getState() {
        return State;
    }

    public void setState(int value) {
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

FILE: FindShippedOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindShippedOrders {

    public static Query findShippedOrders(EntityManager em) {
        return em.createQuery(
                "select o.OrderId as OrderId, o.Total as Total "
                + "from ShopOrder o "
                + "where o.State = 2");
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```jpql
select o.OrderId as OrderId, o.Total as Total from ShopOrder o where o.State = 2
```

FILE: FindBuyerNames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindBuyerNames {

    public static Query findBuyerNames(EntityManager em) {
        return em.createQuery(
                "select o.OrderId as OrderId, b.Name as BuyerName "
                + "from ShopOrder o "
                + "left join o.Buyer as b");
    }
}
```

FILE: FindBuyerNames.jpql | JpqlQuery
```jpql
select o.OrderId as OrderId, b.Name as BuyerName
from ShopOrder o
left join o.Buyer as b
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        return em.createQuery(
                "select c.CustomerId as CustomerId, p.Nickname as Nickname "
                + "from Customer c "
                + "left join c.Profile as p");
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```jpql
select c.CustomerId as CustomerId, p.Nickname as Nickname
from Customer c
left join c.Profile as p
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the interface did not expose an exact model name or version, so none is stated here",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The OrderState enum (Open = 1, Shipped = 2, Closed = 3) is not emitted as a Java type: the answer's file roles allow only entity and query files, and @Enumerated(EnumType.ORDINAL) would store 0-based ordinals while the column holds 1-based values. The property State is therefore mapped as a plain int, which reads and writes the same column values; the literal 2 (Shipped) is inlined in the JPQL because no query takes parameters.",
    "The Order class is registered under the JPQL entity name \"ShopOrder\" (@Entity(name = \"ShopOrder\")) while the Java class keeps the input name Order. ORDER is an HQL keyword, and an entity reference written as a keyword in a FROM clause is not reliably accepted by Hibernate's HQL parser; a distinct JPQL name avoids the risk. The queries reference ShopOrder accordingly.",
    "Query file and class naming: from the input base name (FindShippedOrders.query.cs) the answer uses FindShippedOrders.java with the public class FindShippedOrders and the method findShippedOrders, plus FindShippedOrders.jpql; likewise FindBuyerNames and FindNicknames.",
    "Table names come from the DbSet property names of ShopContext (Customers, Profiles, Orders) and the default schema {{schema}} from HasDefaultSchema; both are written explicitly in every @Table, including the schema, so no naming strategy default is relied upon.",
    "Every column is given explicitly with its PascalCase database name because the default physical naming strategy would otherwise snake_case them; identifier resolution on SQL Server is case-insensitive under the database collation, so the exact spelling in the annotations matches the existing tables.",
    "The one-to-one between Customer and CustomerProfile is mapped with CustomerProfile as the owning side (the FK CustomerId lives in Profiles and doubles as its primary key) and Customer.Profile as the inverse mappedBy side. Because the join column repeats the owning entity's @Id column, it is marked insertable = false, updatable = false; nothing is written by these queries.",
    "All associations are mapped fetch = FetchType.LAZY to mirror EF Core, which does not eagerly load navigations; the queries join explicitly, so the fetch type does not change the returned rows.",
    "The C# null-forgiving operators (o.Buyer!.Name, c.Profile!.Nickname) do not affect the SQL: both navigations are optional, so EF Core emits LEFT JOINs and rows without a buyer or a profile appear with a null second element. The JPQL uses left join to reproduce that.",
    "ShopContext itself has no counterpart: the persistence unit is assembled by the caller from the @Entity classes, and no persistence.xml, configuration or schema artefacts are provided.",
    "Each query method returns jakarta.persistence.Query (untyped), since all three return projections; each row is an Object[] whose elements follow the order of the anonymous-type members of the source projection."
  ]
}
```