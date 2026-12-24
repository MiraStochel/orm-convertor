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
public static Query findShippedOrders(EntityManager em, int OrderState_Shipped) {
    return em.createQuery("""
        select o.OrderId as OrderId, o.Total as Total
        from Order o
        where o.State = :OrderState_Shipped
        """)
        .setParameter("OrderState_Shipped", OrderState_Shipped);
}
}
```

FILE: JpqlQuery.jpql | JpqlQuery
```jpql
select o.OrderId as OrderId, o.Total as Total
from Order o
where o.State = :OrderState_Shipped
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
        select c.CustomerId as CustomerId
        from Customer c
        """);
}
}
```

FILE: JpqlQuery3.jpql | JpqlQuery
```jpql
select c.CustomerId as CustomerId
from Customer c
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Loss (unit ShopContext.cs, artifact CSharp): The class 'ShopContext' is the EF Core context, not an entity; its DbSet properties and OnModelCreating are read as configuration (decision 132), and the class itself is not carried into the output.",
    "Supplied (Customer.CustomerId): Database type Integer supplied by the database catalog from '{{schema}}.Customers'.",
    "Supplied (Customer.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Customers'.",
    "Conflict (Customer.CustomerId): The source states the strategy Auto, the catalog column 'CustomerId' is not an IDENTITY column of '{{schema}}.Customers'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (CustomerProfile.CustomerId): Database type Integer supplied by the database catalog from '{{schema}}.Profiles'.",
    "Supplied (CustomerProfile.Nickname): Database type VarChar supplied by the database catalog from '{{schema}}.Profiles'.",
    "Supplied (Order.OrderId): Database type Integer supplied by the database catalog from '{{schema}}.Orders'.",
    "Supplied (Order.State): Database type Integer supplied by the database catalog from '{{schema}}.Orders'.",
    "Supplied (Order.Total): Database type Decimal supplied by the database catalog from '{{schema}}.Orders'.",
    "Conflict (Order.OrderId): The source states the strategy Auto, the catalog column 'OrderId' is not an IDENTITY column of '{{schema}}.Orders'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (Order.Buyer): Foreign key columns (BuyerCustomerId) towards 'Customer' supplied by the database catalog (FK_Orders_Customers_BuyerCustomerId).",
    "Loss (Order.State): The property is typed by the enumeration 'OrderState', and the intermediate representation carries neither the declaration of an enumeration nor how the source stores its values, so the output types the property by the stored value - Int, the number of the value, the column being Integer - and a query compares it with that value (decision 231). The type and its conversion are the consumer's to declare in the target's own terms.",
    "Convention (Customer.CustomerId, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Loss (Customer.Name, artifact JavaEntity): The initializer 'null!' is not a literal both languages spell alike; it was dropped.",
    "Convention (Customer.Profile, artifact JavaEntity): No foreign key columns are known for the relation to 'CustomerProfile'; the artifact writes the JPA default name, attribute_referencedColumn, made explicit (decision 077).",
    "Loss (CustomerProfile.Nickname, artifact JavaEntity): The initializer 'null!' is not a literal both languages spell alike; it was dropped.",
    "Loss (CustomerProfile.Customer, artifact JavaEntity): The initializer 'null!' is not a literal both languages spell alike; it was dropped.",
    "Convention (Order.OrderId, artifact JavaEntity): The source leaves the mechanism to the dialect (Auto), which is an identity column on SQL Server; the artifact writes IDENTITY, because AUTO would mean the implementation's own default - a sequence or a counter table the database does not have (decision 187).",
    "Loss (query FindNicknames, unit FindNicknames.query.cs, artifact CSharpQuery): The projected expression 'c.Profile.Nickname' uses 'c.Profile' in the path 'c.Profile.Nickname', whose relation to 'CustomerProfile' states no foreign key columns and the database catalog supplied none, so the implicit join could not be derived, and was dropped."
  ]
}
```
