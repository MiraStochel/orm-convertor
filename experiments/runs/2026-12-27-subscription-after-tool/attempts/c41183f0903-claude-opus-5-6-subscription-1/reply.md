FILE: Customer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToOne;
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

    @OneToOne(mappedBy = "Customer")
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
import jakarta.persistence.MapsId;
import jakarta.persistence.OneToOne;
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

    @OneToOne(optional = false)
    @MapsId
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId", nullable = false)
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

FILE: FindShippedOrders.jpql | JpqlQuery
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

FILE: FindBuyerNames.jpql | JpqlQuery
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
        select c.CustomerId as CustomerId, c_Profile.Nickname as Nickname
        from Customer c
            left join c.Profile c_Profile
        """);
}
}
```

FILE: FindNicknames.jpql | JpqlQuery
```jpql
select c.CustomerId as CustomerId, c_Profile.Nickname as Nickname
from Customer c
    left join c.Profile c_Profile
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address; it was ignored.",
    "The interface supplied a system prompt with environment details (working directory, platform, shell, operating system, current date, model name); only the model name was used, for this report.",
    "The message supplied the translation of the rule-based program (tool 2.5.1), its records and the results of its run; they are the basis of this answer."
  ],
  "assumptions": [
    "Nothing was compiled or run for this answer; the corrected queries and mappings are untested.",
    "FindShippedOrders: the source query has no parameter, so the method takes only the entity manager, and OrderState.Shipped is written as the literal 2, the value the enumeration declares and EF Core stores by default in the INT column State.",
    "FindNicknames: the program's version did not return the same rows as the source, because the projected member Nickname was missing. It is now read over a left join, so a customer without a profile is returned with a null Nickname, as EF Core does for the optional navigation Profile.",
    "Customer.Profile: the program mapped it to a column Profile_CustomerId, which the table Customers does not have. FindNicknames needs the relation, so it is now the inverse side of a one-to-one, mapped by CustomerProfile.Customer.",
    "CustomerProfile.Customer: changed from many-to-one to one-to-one with @MapsId, because Profiles.CustomerId is both the primary key and the foreign key to Customers, as [Key] and [ForeignKey] state in the source.",
    "FindBuyerNames: the query text and its Java file are unchanged; its left join keeps orders without a buyer, as the source does for the optional navigation Buyer.",
    "The JPQL files were renamed from JpqlQuery.jpql, JpqlQuery2.jpql and JpqlQuery3.jpql to the names of their queries, because the task asks for MethodName.jpql.",
    "Order.State stays an int as the program wrote it, and the enumeration OrderState is not carried into the output; no query needs it.",
    "Customer.CustomerId and Order.OrderId keep GenerationType.IDENTITY as the program wrote it, although the columns are not IDENTITY columns in the given tables. This does not affect the queries, but inserting through these entities would fail against these tables.",
    "ShopContext is configuration and has no counterpart in the output; its default schema is written into every @Table annotation.",
    "The input holds everything the three queries need."
  ]
}
```