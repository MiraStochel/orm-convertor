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
FILE: Customer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Customers", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int customerId;

    @Column(name = "Name", nullable = false, length = 100)
    @JdbcTypeCode(SqlTypes.NVARCHAR)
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
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Profiles", schema = "{{schema}}")
public class CustomerProfile {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int customerId;

    @Column(name = "Nickname", nullable = false, length = 50)
    @JdbcTypeCode(SqlTypes.NVARCHAR)
    private String nickname;

    @OneToOne(optional = false)
    @MapsId
    @JoinColumn(name = "CustomerId", nullable = false)
    private Customer customer;

    public int getCustomerId() {
        return customerId;
    }

    public void setCustomerId(int customerId) {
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
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "Orders", schema = "{{schema}}")
public class Order {

    @Id
    @Column(name = "OrderId", nullable = false)
    private int orderId;

    @ManyToOne
    @JoinColumn(name = "BuyerCustomerId", nullable = true)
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
FILE: FindShippedOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindShippedOrders {

    public static Query findShippedOrders(EntityManager em) {
        return em.createQuery("select o.orderId, o.total from Order o where o.state = Shop.OrderState.Shipped");
    }
}
```
FILE: FindShippedOrders.jpql | JpqlQuery
```
select o.orderId, o.total from Order o where o.state = Shop.OrderState.Shipped
```
FILE: FindBuyerNames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindBuyerNames {

    public static Query findBuyerNames(EntityManager em) {
        return em.createQuery("select o.orderId, b.name from Order o left join o.buyer b");
    }
}
```
FILE: FindBuyerNames.jpql | JpqlQuery
```
select o.orderId, b.name from Order o left join o.buyer b
```
FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        return em.createQuery("select c.customerId, p.nickname from Customer c left join c.profile p");
    }
}
```
FILE: FindNicknames.jpql | JpqlQuery
```
select c.customerId, p.nickname from Customer c left join c.profile p
```
REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no Hibernate counterpart in the answer: the persistence unit is built by the caller from the marked classes, so the context's role is taken over by the EntityManager parameter. Its HasDefaultSchema is replaced by an explicit schema = \"{{schema}}\" on every @Table.",
    "The EF projections through the optional navigations (o.Buyer!.Name, c.Profile!.Nickname) are translated as LEFT JOIN, so orders without a buyer and customers without a profile yield null, as EF Core returns them.",
    "Order.State is an enum whose values are 1, 2 and 3, which @Enumerated(ORDINAL) cannot produce; it is mapped through OrderStateConverter (AttributeConverter to Integer) with the column INT. The JPQL comparison uses the fully qualified enum constant Shop.OrderState.Shipped; I assume Hibernate applies the converter to that literal.",
    "CustomerProfile uses the usual @Id plus @MapsId association pattern: the basic id and the customer association share the column CustomerId.",
    "String properties map to NVARCHAR through @JdbcTypeCode(SqlTypes.NVARCHAR), because use_nationalized_character_data is off and the columns are NVARCHAR.",
    "The entity name is the unqualified class name, so the JPQL uses the unquoted entity name Order; I assume Hibernate 7 parses it as an entity name despite ORDER being a keyword.",
    "Decimal Total is mapped as BigDecimal with precision 10 and scale 2, matching DECIMAL(10,2); the rows return it as a BigDecimal with scale 2.",
    "Query methods return javax-free jakarta Query objects because each projection returns an Object[] per row; no ORDER BY is added, since the source queries have none.",
    "Each JPQL text is written both inside the Java query method and as its own .jpql file, named after the query file stem (FindShippedOrders.jpql etc.), since the Java method cannot read the file at run time.",
    "The enum OrderState and its converter are separate files with role JavaEntity, as they are part of the mapped model and must be compiled with the entity classes.",
    "No native SQL is used, so no SqlQuery file is written."
  ]
}
```