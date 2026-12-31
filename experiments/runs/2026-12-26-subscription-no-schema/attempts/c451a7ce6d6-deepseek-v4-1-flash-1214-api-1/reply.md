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
@Table(name = "customers", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "customerid", nullable = false)
    private int CustomerId;

    @Column(name = "name", length = 100, nullable = false)
    private String Name;

    @OneToOne(mappedBy = "Customer", fetch = FetchType.LAZY, optional = true)
    private CustomerProfile Profile;

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int CustomerId) {
        this.CustomerId = CustomerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public CustomerProfile getProfile() {
        return Profile;
    }

    public void setProfile(CustomerProfile Profile) {
        this.Profile = Profile;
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
@Table(name = "profiles", schema = "{{schema}}")
public class CustomerProfile {

    @Id
    @Column(name = "customerid", nullable = false)
    private int CustomerId;

    @Column(name = "nickname", length = 50, nullable = false)
    private String Nickname;

    @OneToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(
        name = "customerid",
        referencedColumnName = "customerid",
        nullable = false,
        insertable = false,
        updatable = false
    )
    private Customer Customer;

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int CustomerId) {
        this.CustomerId = CustomerId;
    }

    public String getNickname() {
        return Nickname;
    }

    public void setNickname(String Nickname) {
        this.Nickname = Nickname;
    }

    public Customer getCustomer() {
        return Customer;
    }

    public void setCustomer(Customer Customer) {
        this.Customer = Customer;
    }
}
```

FILE: Order.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity(name = "PurchaseOrder")
@Table(name = "orders", schema = "{{schema}}")
public class Order {

    @Id
    @Column(name = "orderid", nullable = false)
    private int OrderId;

    @ManyToOne(fetch = FetchType.LAZY, optional = true)
    @JoinColumn(
        name = "buyercustomerid",
        referencedColumnName = "customerid",
        nullable = true
    )
    private Customer Buyer;

    @Convert(converter = OrderStateConverter.class)
    @Column(name = "state", nullable = false)
    private OrderState State;

    @Column(name = "total", precision = 10, scale = 2, nullable = false)
    private BigDecimal Total;

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int OrderId) {
        this.OrderId = OrderId;
    }

    public Customer getBuyer() {
        return Buyer;
    }

    public void setBuyer(Customer Buyer) {
        this.Buyer = Buyer;
    }

    public OrderState getState() {
        return State;
    }

    public void setState(OrderState State) {
        this.State = State;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal Total) {
        this.Total = Total;
    }
}
```

FILE: OrderState.java | JavaEntity
```java
package Shop;

public enum OrderState {
    Open(1),
    Shipped(2),
    Closed(3);

    private final int value;

    OrderState(int value) {
        this.value = value;
    }

    public int getValue() {
        return value;
    }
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
        return attribute == null ? null : attribute.getValue();
    }

    @Override
    public OrderState convertToEntityAttribute(Integer dbData) {
        if (dbData == null) {
            return null;
        }
        for (OrderState state : OrderState.values()) {
            if (state.getValue() == dbData) {
                return state;
            }
        }
        throw new IllegalArgumentException("Unknown OrderState value: " + dbData);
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
        return em.createQuery(
            "select o.OrderId, o.Total from PurchaseOrder o where o.State = Shop.OrderState.Shipped"
        );
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```jpql
select o.OrderId, o.Total from PurchaseOrder o where o.State = Shop.OrderState.Shipped
```

FILE: FindBuyerNames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindBuyerNames {

    public static Query findBuyerNames(EntityManager em) {
        return em.createQuery(
            "select o.OrderId, b.Name from PurchaseOrder o left join o.Buyer b"
        );
    }
}
```

FILE: FindBuyerNames.jpql | JpqlQuery
```jpql
select o.OrderId, b.Name from PurchaseOrder o left join o.Buyer b
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        return em.createQuery(
            "select c.CustomerId, p.Nickname from Customer c left join c.Profile p"
        );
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
  "model": "GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "EF Core creates the shadow foreign-key column for Order.Buyer as BuyerCustomerId; the physical column name is written in lower case because the supplied SQL Server collation is case-insensitive and Hibernate's default physical naming strategy can otherwise alter camel-case names.",
    "Optional navigations in the source projections translate to left joins so that orders without a buyer and customers without a profile still produce rows with a null second value.",
    "The C# OrderState numeric values 1, 2 and 3 are preserved through an AttributeConverter rather than JPA ordinal mapping, which would start at zero.",
    "The entity name PurchaseOrder is used for the Java Order entity so that JPQL does not have to use the reserved word Order as an entity name.",
    "The JPQL files are named with the Pascal-case query name matching the Java query class, while the public query methods have a lower-case first letter as specified.",
    "CustomerProfile.Customer is mapped read-only over the shared primary/foreign-key column to preserve the CustomerProfile.CustomerId property while allowing the inverse Customer.Profile association to be joined."
  ]
}
```