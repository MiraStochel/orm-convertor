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
            select c.CustomerId as CustomerId, p.Nickname as Nickname
            from Customer c
                left join c.Profile p
            """);
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```jpql
select c.CustomerId as CustomerId, p.Nickname as Nickname
from Customer c
    left join c.Profile p
```

REPORT:

```json
{
  "model": "Claude Opus 4 (thinking: high)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindShippedOrders: the source query has no parameters; OrderState.Shipped is a constant (value 2). The program introduced a spurious method parameter; corrected to use the literal value 2 in the JPQL and removed the parameter from the method signature.",
    "FindNicknames: the program dropped the Nickname projection because it could not derive the join. Corrected by fixing the Customer.Profile mapping to @OneToOne(mappedBy = \"Customer\") so that Hibernate can resolve the path c.Profile, and by adding an explicit left join to the JPQL to project p.Nickname alongside c.CustomerId.",
    "Customer.Profile mapping: the program used @ManyToOne with @JoinColumn(name = \"Profile_CustomerId\") which references a column that does not exist in the Customers table. The actual relationship is one-to-one with the FK in the Profiles table (Profiles.CustomerId → Customers.CustomerId). Changed to @OneToOne(mappedBy = \"Customer\") so Hibernate uses the owning side (CustomerProfile.Customer) to derive the join.",
    "JPQL file names: the task specifies MethodName.jpql; the program used JpqlQuery.jpql, JpqlQuery2.jpql, JpqlQuery3.jpql. Renamed to FindShippedOrders.jpql, FindBuyerNames.jpql, FindNicknames.jpql to follow the convention.",
    "Order.State is stored as int (the enum values 1, 2, 3); OrderState.Shipped = 2 is used as a literal in the JPQL query.",
    "The input does not hold a Java enum type for OrderState; the program's choice to map State as int is retained.",
    "The @Nationalized annotation is retained on NVARCHAR columns (Name, Nickname) as a Hibernate-specific marker for Unicode columns in SQL Server."
  ]
}
```