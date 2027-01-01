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

    @Nationalized
    @Column(name = "Name", length = 100, nullable = false)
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
    private Integer customerId;

    @Nationalized
    @Column(name = "Nickname", length = 50, nullable = false)
    private String nickname;

    @OneToOne(optional = false)
    @MapsId
    @JoinColumn(name = "CustomerId", nullable = false)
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

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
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
    private int orderId;

    @ManyToOne
    @JoinColumn(name = "BuyerCustomerId")
    private Customer buyer;

    @Convert(converter = OrderStateConverter.class)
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

public enum OrderState {
    Open(1),
    Shipped(2),
    Closed(3);

    private final int code;

    OrderState(int code) {
        this.code = code;
    }

    public int getCode() {
        return code;
    }
}
```

FILE: OrderStateConverter.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

@Converter(autoApply = false)
public class OrderStateConverter implements AttributeConverter<OrderState, Integer> {

    @Override
    public Integer convertToDatabaseColumn(OrderState attribute) {
        return attribute == null ? null : attribute.getCode();
    }

    @Override
    public OrderState convertToEntityAttribute(Integer dbData) {
        if (dbData == null) {
            return null;
        }
        for (OrderState state : OrderState.values()) {
            if (state.getCode() == dbData) {
                return state;
            }
        }
        throw new IllegalArgumentException("Unknown OrderState code: " + dbData);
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
                "select o.orderId, o.total from ShopOrder o where o.state = :state")
                .setParameter("state", OrderState.Shipped);
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```jpql
select o.orderId, o.total from ShopOrder o where o.state = :state
```

FILE: FindBuyerNames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindBuyerNames {

    public static Query findBuyerNames(EntityManager em) {
        return em.createQuery(
                "select o.orderId, b.name from ShopOrder o left join o.buyer b");
    }
}
```

FILE: FindBuyerNames.jpql | JpqlQuery
```jpql
select o.orderId, b.name from ShopOrder o left join o.buyer b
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

FILE: FindNicknames.jpql | JpqlQuery
```jpql
select c.customerId, p.nickname from Customer c left join c.profile p
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity of class Order is named ShopOrder in JPQL (@Entity(name = \"ShopOrder\")) because ORDER is a JPQL keyword; the Java class keeps the name Order and its table is Orders.",
    "OrderState is stored as the integers 1, 2, 3 through the AttributeConverter OrderStateConverter, because Java ordinals would be 0, 1, 2 and would not match the EF values.",
    "Each query takes no parameter from the caller; the value OrderState.Shipped is bound inside findShippedOrders, as the source query has it as a constant.",
    "The EF navigations o.Buyer!.Name and c.Profile!.Nickname become explicit LEFT JOINs, so orders without a buyer and customers without a profile yield null, as EF Core does.",
    "CustomerProfile owns the foreign key: its id is mapped with @MapsId to the join column CustomerId; Customer.profile is the inverse side (mappedBy).",
    "Name, Nickname and the string columns are NVARCHAR through @Nationalized, matching the database columns.",
    "Total is a BigDecimal with precision 10 and scale 2, matching DECIMAL(10,2).",
    "The ShopContext file has no Hibernate counterpart file; the default schema is carried by the schema attribute of each @Table with the placeholder {{schema}}, and no persistence.xml or configuration is written.",
    "The source queries have no ORDER BY, so the translations have none either; row order is unspecified in both.",
    "The JPQL files are named after the Java query classes (FindShippedOrders.jpql and so on), since the class name must match its file name.",
    "The Java query class files drop the '.query' part of the input file names, because the class name must equal the file base name.",
    "The projection queries return the raw Query type, and each row is an Object[] in the order of the selected expressions.",
    "No native SQL is used, so no SqlQuery file is produced."
  ]
}
```