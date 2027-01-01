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
    private Integer customerId;

    @Column(name = "Name", length = 100, nullable = false)
    private String name;

    @OneToOne(mappedBy = "customer")
    private CustomerProfile profile;

    public Integer getCustomerId() {
        return customerId;
    }

    public void setCustomerId(Integer customerId) {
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

@Entity
@Table(name = "Profiles", schema = "{{schema}}")
public class CustomerProfile {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private Integer customerId;

    @Column(name = "Nickname", length = 50, nullable = false)
    private String nickname;

    @OneToOne(optional = false)
    @MapsId
    @JoinColumn(name = "CustomerId", nullable = false,
            foreignKey = @ForeignKey(name = "FK_Profiles_Customers_CustomerId"))
    private Customer customer;

    public Integer getCustomerId() {
        return customerId;
    }

    public void setCustomerId(Integer customerId) {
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
    private Integer orderId;

    @ManyToOne
    @JoinColumn(name = "BuyerCustomerId", nullable = true,
            foreignKey = @ForeignKey(name = "FK_Orders_Customers_BuyerCustomerId"))
    private Customer buyer;

    @Column(name = "State", nullable = false)
    private OrderState state;

    @Column(name = "Total", precision = 10, scale = 2, nullable = false)
    private BigDecimal total;

    public Integer getOrderId() {
        return orderId;
    }

    public void setOrderId(Integer orderId) {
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

import jakarta.persistence.EnumeratedValue;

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

FILE: ShopContext.java | JavaEntity
```java
package Shop;

import java.util.List;

public final class ShopContext {

    public static final String DEFAULT_SCHEMA = "{{schema}}";

    private ShopContext() {
    }

    public static List<Class<?>> managedClasses() {
        return List.of(Customer.class, CustomerProfile.class, Order.class);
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
        Query query = em.createQuery(
                "select o.orderId, o.total from Order o where o.state = :state");
        query.setParameter("state", OrderState.Shipped);
        return query;
    }
}
```

FILE: findShippedOrders.jpql | JpqlQuery
```jpql
select o.orderId, o.total from Order o where o.state = :state
```

FILE: FindBuyerNames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindBuyerNames {

    public static Query findBuyerNames(EntityManager em) {
        return em.createQuery(
                "select o.orderId, b.name from Order o left join o.buyer b");
    }
}
```

FILE: findBuyerNames.jpql | JpqlQuery
```jpql
select o.orderId, b.name from Order o left join o.buyer b
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        return em.createQuery(
                "select c.customerId, p.nickname from Customer c left join c.profile p");
    }
}
```

FILE: findNicknames.jpql | JpqlQuery
```jpql
select c.customerId, p.nickname from Customer c left join c.profile p
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext has no direct counterpart in Hibernate. It is translated as a plain public class that holds the default schema constant and the list of managed classes for the caller's persistence unit. It is not an entity.",
    "The file names drop the '.query' part of the input names, because a Java class name cannot contain a dot. The method names and the .jpql file names use the lower-case first letter, as the task requires.",
    "Customer.profile is the inverse side of a one-to-one association mapped by CustomerProfile.customer. CustomerProfile uses @Id together with @MapsId on the association, so its primary key is also the foreign key CustomerId to Customers.",
    "Order.buyer is a many-to-one association with a nullable join column BuyerCustomerId. The FK name is set with @ForeignKey.",
    "Order.state is stored through @EnumeratedValue with the codes of the C# enum: Open=1, Shipped=2, Closed=3. Without it Hibernate would store the ordinal values 0, 1, 2.",
    "Order.total is BigDecimal with precision 10 and scale 2, as DECIMAL(10,2).",
    "Identifiers and the nullable BuyerCustomerId are Integer, so that nulls and the int columns are both handled.",
    "The entity name of Order is the default 'Order', and the JPQL uses 'from Order o'. I assumed Hibernate 7 parses this entity name in the from clause.",
    "FindBuyerNames and FindNicknames use LEFT JOIN, because the EF Core translation of the optional navigations (o.Buyer!.Name, c.Profile!.Nickname) is a LEFT JOIN. An implicit join would drop the rows without a buyer or a profile.",
    "FindShippedOrders passes the enum constant OrderState.Shipped as a bound parameter, so that the value is written through the attribute mapping as code 2.",
    "No ORDER BY is added, because the input has none and the order of the rows is not specified there.",
    "The query methods return the Query built by em.createQuery(String), without running it. The JPQL text is written both inline in the Java file and in the .jpql file.",
    "No query is written as native SQL, so no SqlQuery file is produced.",
    "The schema {{schema}} is written on every @Table annotation. Column names are not quoted, because none of them is a reserved word in SQL Server and no quoting is enabled."
  ]
}
```