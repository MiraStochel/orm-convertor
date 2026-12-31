FILE: Customer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Customers", schema = "{{schema}}")
public class Customer {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "Name", length = 100, nullable = false)
    @Nationalized
    private String Name;

    @ManyToOne
    @JoinColumn(name = "Profile_CustomerId", referencedColumnName = "CustomerId", nullable = true)
    private CustomerProfile Profile;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer value) {
        this.CustomerId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public CustomerProfile getProfile() {
        return Profile;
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
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Profiles", schema = "{{schema}}")
public class CustomerProfile {

    @Id
    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "Nickname", length = 50, nullable = false)
    @Nationalized
    private String Nickname;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId", nullable = false, insertable = false, updatable = false)
    private Customer Customer;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer value) {
        this.CustomerId = value;
    }

    public String getNickname() {
        return Nickname;
    }

    public void setNickname(String value) {
        this.Nickname = value;
    }

    public Customer getCustomer() {
        return Customer;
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
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "Orders", schema = "{{schema}}")
public class Order {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "OrderId")
    private Integer OrderId;

    @Column(name = "State", nullable = false)
    private int State;

    @Column(name = "Total", precision = 10, scale = 2, nullable = false)
    private BigDecimal Total;

    @ManyToOne
    @JoinColumn(name = "BuyerCustomerId", referencedColumnName = "CustomerId", nullable = true)
    private Customer Buyer;

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer value) {
        this.OrderId = value;
    }

    public int getState() {
        return State;
    }

    public void setState(int value) {
        this.State = value;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal value) {
        this.Total = value;
    }

    public Customer getBuyer() {
        return Buyer;
    }

    public void setBuyer(Customer value) {
        this.Buyer = value;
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
        return em.createQuery("""
            select o.OrderId as OrderId, o.Total as Total
            from Order o
            where o.State = 2
            """);
    }
}
```

FILE: JpqlQuery.jpql | JpqlQuery
```jpql
select o.OrderId as OrderId, o.Total as Total
from Order o
where o.State = 2
```

FILE: FindBuyerNamesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindBuyerNamesQuery {
    public static Query findBuyerNames(EntityManager em) {
        return em.createQuery("""
            select o.OrderId as OrderId, o_Buyer.Name as BuyerName
            from Order o
                left join Customer o_Buyer on o.Buyer = o_Buyer
            """);
    }
}
```

FILE: JpqlQuery2.jpql | JpqlQuery
```jpql
select o.OrderId as OrderId, o_Buyer.Name as BuyerName
from Order o
    left join Customer o_Buyer on o.Buyer = o_Buyer
```

FILE: FindNicknamesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindNicknamesQuery {
    public static Query findNicknames(EntityManager em) {
        return em.createQuery("""
            select c.CustomerId as CustomerId, p.Nickname as Nickname
            from Customer c
                left join CustomerProfile p on p.CustomerId = c.CustomerId
            """);
    }
}
```

FILE: JpqlQuery3.jpql | JpqlQuery
```jpql
select c.CustomerId as CustomerId, p.Nickname as Nickname
from Customer c
    left join CustomerProfile p on p.CustomerId = c.CustomerId
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (exact model version not exposed)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The caller supplies no query arguments, so FindShippedOrders takes only the EntityManager and compares Order.State with 2, the declared value of OrderState.Shipped.",
    "The null-forgiving operator in the source projections does not alter SQL null semantics; an optional navigation remains an outer join in projection.",
    "FindNicknames uses an explicit left entity join between CustomerProfile and Customer on their shared CustomerId because Profiles.CustomerId is both the primary key of Profiles and its foreign key to Customers. This preserves every Customer and returns a null Nickname where no Profile exists.",
    "FindBuyerNames already uses a left join that preserves every Order and returns a null BuyerName where Buyer is null, so it was left unchanged.",
    "Customer.Profile was left unchanged because FindNicknames no longer needs that mapping to express its join.",
    "The JPQL companion files retain the file names used by the supplied translation.",
    "No fact needed by any query was missing from the input."
  ]
}
```