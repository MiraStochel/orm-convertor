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
  "model": "Fable 5.2 (claude-fable-5-2), completing the translation of the rule-based program 'tool 2.5.1'",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system note holding the user's account email address; it was ignored and is not used anywhere in the answer.",
    "The interface supplied an environment description (working directory, platform, shell, current date, model name); only the model name was used, for the 'model' field of this report.",
    "Inherited from the rule-based program whose translation this answer completes: 'database catalog: Reached'. I did not reach any database or catalog myself."
  ],
  "assumptions": [
    "Nothing in this answer was compiled or run by me; the corrected and added queries are untested.",
    "FindShippedOrders (corrected): the task says no query has a parameter, so the method parameter 'OrderState_Shipped' was removed. The value 2 of 'OrderState.Shipped', taken from the enum declaration in Shop.cs, is written as a literal in the JPQL ('where o.State = 2'), as EF Core inlines the enum constant. The select list is unchanged.",
    "FindNicknames (corrected): the program's query dropped the second projected member 'Nickname', so it did not return the rows of the source query. It now projects (CustomerId, Nickname) with a left join from Customer to its profile, so a customer without a profile gives a row with Nickname null, as the LEFT JOIN of EF Core does for the optional navigation 'c.Profile'.",
    "Mapping change needed by FindNicknames: Customer.Profile was mapped as @ManyToOne on a column 'Profile_CustomerId' that the table Customers does not have. The input ([Key] and [ForeignKey(nameof(Customer))] on CustomerProfile.CustomerId) and the constraint FK_Profiles_Customers_CustomerId place the foreign key in Profiles.CustomerId. Customer.Profile is therefore now the inverse side, @OneToOne(mappedBy = 'Customer').",
    "Mapping change needed by FindNicknames: CustomerProfile.Customer was changed from @ManyToOne to @OneToOne so that it can own the one-to-one relation; its join column 'CustomerId' is unchanged (read-only, the column being also the mapped @Id).",
    "FindBuyerNames (unchanged): judged equal to the source query; the explicit left join on Order.Buyer returns every order, with BuyerName null where BuyerCustomerId is null, as the LEFT JOIN of EF Core does.",
    "The JPQL files were renamed from 'JpqlQuery.jpql', 'JpqlQuery2.jpql' and 'JpqlQuery3.jpql' to 'FindShippedOrders.jpql', 'FindBuyerNames.jpql' and 'FindNicknames.jpql', as the task prescribes 'MethodName.jpql'. The Java query files keep the program's names ('<Query>Query.java', the class named after the file), which the caller compiled and called.",
    "No query needed something the input does not hold.",
    "The source queries state no ordering, so the order of the rows is unspecified in the translation too.",
    "Projection value types: OrderId and CustomerId are returned as Integer, Total as BigDecimal, Name and Nickname as String.",
    "Kept from the program - Loss (unit ShopContext.cs): the class 'ShopContext' is the EF Core context, not an entity; its DbSet properties and OnModelCreating are read as configuration (table names Customers, Profiles, Orders; default schema {{schema}}), and the class itself is not carried into the output.",
    "Kept from the program - Loss (Order.State): the enumeration 'OrderState' is not carried as a Java type; Order.State is typed by its stored value (int: Open = 1, Shipped = 2, Closed = 3), and queries compare it with that number. It was left so because no query needs the change.",
    "Kept from the program - Convention/Conflict (Customer.CustomerId, Order.OrderId): EF Core's convention makes an int key store-generated (identity on SQL Server), so the mapping writes GenerationType.IDENTITY although the columns in the given tables are not IDENTITY columns. This does not affect the queries, which only read, and was left as it stood because no query needs the change.",
    "Kept from the program - Supplied: column types (INT, NVARCHAR(100), NVARCHAR(50), DECIMAL(10,2)) and the foreign key column 'BuyerCustomerId' of Order.Buyer come from the table definitions in the task; string columns are mapped @Nationalized.",
    "Kept from the program - Loss: the C# initializers 'null!' of Customer.Name, CustomerProfile.Nickname and CustomerProfile.Customer have no counterpart in Java and were dropped."
  ]
}
```