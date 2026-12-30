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
    @Column(name = "CustomerId", nullable = false)
    private Integer CustomerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @OneToOne(mappedBy = "Customer", optional = true)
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
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "Profiles", schema = "{{schema}}")
public class CustomerProfile {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private Integer CustomerId;

    @Column(name = "Nickname", nullable = false, length = 50)
    private String Nickname;

    @OneToOne(optional = false)
    @JoinColumn(
        name = "CustomerId",
        referencedColumnName = "CustomerId",
        nullable = false,
        insertable = false,
        updatable = false
    )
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
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity(name = "ShopOrder")
@Table(name = "Orders", schema = "{{schema}}")
public class Order {

    @Id
    @Column(name = "OrderId", nullable = false)
    private Integer OrderId;

    @ManyToOne(optional = true)
    @JoinColumn(name = "BuyerCustomerId", nullable = true)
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

FILE: FindShippedOrdersQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindShippedOrdersQuery {

    public static Query findShippedOrders(EntityManager em) {
        return em.createQuery(
                "select o.OrderId, o.Total from ShopOrder o where o.State = 2");
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```jpql
select o.OrderId, o.Total from ShopOrder o where o.State = 2
```

FILE: FindBuyerNamesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindBuyerNamesQuery {

    public static Query findBuyerNames(EntityManager em) {
        return em.createQuery(
                "select o.OrderId, b.Name from ShopOrder o left join o.Buyer b");
    }
}
```

FILE: FindBuyerNames.jpql | JpqlQuery
```jpql
select o.OrderId, b.Name from ShopOrder o left join o.Buyer b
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
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "EF Core optional navigation projections preserve rows with no related row, so the Buyer and Profile navigations are translated with LEFT JOIN and produce null values where no related row exists.",
    "The C# OrderState values are stored as SQL Server integers 1, 2, and 3; Order.State is mapped as an int and Shipped is represented by the literal 2, avoiding Hibernate's zero-based enum ordinal mapping.",
    "The Java entity class remains named Order, but its Hibernate entity name is ShopOrder because ORDER is reserved in JPQL.",
    "CustomerProfile shares its primary key with its foreign key to Customer, so CustomerId is mapped as the identifier and Customer is mapped read-only over the same column.",
    "The query wrapper classes use the Query suffix (for example FindShippedOrdersQuery), while the JPQL files and static methods use the query name (FindShippedOrders and findShippedOrders)."
  ]
}
```