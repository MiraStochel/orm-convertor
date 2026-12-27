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

    public static OrderState fromValue(int value) {
        for (OrderState state : values()) {
            if (state.value == value) {
                return state;
            }
        }
        throw new IllegalArgumentException("Unknown OrderState value: " + value);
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
        return attribute == null ? null : Integer.valueOf(attribute.getValue());
    }

    @Override
    public OrderState convertToEntityAttribute(Integer dbData) {
        return dbData == null ? null : OrderState.fromValue(dbData.intValue());
    }
}
```

FILE: Customer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity(name = "Customer")
@Table(name = "Customers", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class Customer {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @OneToOne(mappedBy = "Customer", fetch = FetchType.LAZY)
    private CustomerProfile Profile;

    public Customer() {
    }

    public int getCustomerId() {
        return this.CustomerId;
    }

    public void setCustomerId(int value) {
        this.CustomerId = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public CustomerProfile getProfile() {
        return this.Profile;
    }

    public void setProfile(CustomerProfile value) {
        this.Profile = value;
    }
}
```

FILE: CustomerProfile.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.MapsId;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity(name = "CustomerProfile")
@Table(name = "Profiles", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class CustomerProfile {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Nationalized
    @Column(name = "Nickname", nullable = false, length = 50)
    private String Nickname;

    @OneToOne(fetch = FetchType.LAZY, optional = false)
    @MapsId
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId", nullable = false)
    private Customer Customer;

    public CustomerProfile() {
    }

    public int getCustomerId() {
        return this.CustomerId;
    }

    public void setCustomerId(int value) {
        this.CustomerId = value;
    }

    public String getNickname() {
        return this.Nickname;
    }

    public void setNickname(String value) {
        this.Nickname = value;
    }

    public Customer getCustomer() {
        return this.Customer;
    }

    public void setCustomer(Customer value) {
        this.Customer = value;
    }
}
```

FILE: Order.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity(name = "Order")
@Table(name = "Orders", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class Order {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "OrderId", nullable = false)
    private int OrderId;

    @ManyToOne(fetch = FetchType.LAZY, optional = true)
    @JoinColumn(name = "BuyerCustomerId", referencedColumnName = "CustomerId", nullable = true)
    private Customer Buyer;

    @Convert(converter = OrderStateConverter.class)
    @Column(name = "State", nullable = false)
    private OrderState State;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
    private BigDecimal Total;

    public Order() {
    }

    public int getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(int value) {
        this.OrderId = value;
    }

    public Customer getBuyer() {
        return this.Buyer;
    }

    public void setBuyer(Customer value) {
        this.Buyer = value;
    }

    public OrderState getState() {
        return this.State;
    }

    public void setState(OrderState value) {
        this.State = value;
    }

    public BigDecimal getTotal() {
        return this.Total;
    }

    public void setTotal(BigDecimal value) {
        this.Total = value;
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
        String jpql = "select o.OrderId, o.Total from Order o where o.State = :state";
        Query query = em.createQuery(jpql);
        query.setParameter("state", OrderState.Shipped);
        return query;
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```
select o.OrderId, o.Total from Order o where o.State = :state
```

FILE: FindBuyerNames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindBuyerNames {

    public static Query findBuyerNames(EntityManager em) {
        String jpql = "select o.OrderId, b.Name from Order o left join o.Buyer b";
        Query query = em.createQuery(jpql);
        return query;
    }
}
```

FILE: FindBuyerNames.jpql | JpqlQuery
```
select o.OrderId, b.Name from Order o left join o.Buyer b
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        String jpql = "select c.CustomerId, p.Nickname from Customer c left join c.Profile p";
        Query query = em.createQuery(jpql);
        return query;
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```
select c.CustomerId, p.Nickname from Customer c left join c.Profile p
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder supplied by the interface containing the user's account email address; ignored and not used in the translation.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name); ignored except for the model name reported here.",
    "A system instruction stating that this assistant is a Claude agent built on the Claude Agent SDK; not used for the translation."
  ],
  "assumptions": [
    "The C# project has nullable reference types enabled, so Name and Nickname are NOT NULL columns and Order.Buyer is an optional relationship.",
    "Table names follow the EF Core convention of the DbSet property names: Customers, Profiles and Orders, all in schema {{schema}}.",
    "Column names equal the property names. The shadow foreign key of Order.Buyer is the nullable int column BuyerCustomerId (navigation name + principal key name).",
    "Customers.CustomerId and Orders.OrderId are IDENTITY columns. Profiles.CustomerId is both primary key and foreign key to Customers and is not generated, so it is mapped with @MapsId on a one-to-one association.",
    "OrderState is stored as an int with the values 1, 2 and 3 (EF Core's default for enums). Because these differ from Java ordinals, the mapping uses an explicit AttributeConverter (OrderStateConverter).",
    "FindShippedOrders binds OrderState.Shipped through an internal JPQL parameter named 'state', set inside the method, so that the converter reliably yields the value 2. The source query has no parameter and the method signature has none either.",
    "String columns are nvarchar (EF Core default for SQL Server) and are marked @Nationalized. Total is decimal(10,2) and is mapped to java.math.BigDecimal.",
    "To keep the property names of the input exactly (OrderId, Total, State, Buyer, Name, Profile, Nickname, Customer, CustomerId), the entities use field access with fields spelled as in the C# source. JPQL paths therefore use these capitalised names.",
    "The enum OrderState and the converter OrderStateConverter are delivered with role JavaEntity, since no other role fits supporting Java types.",
    "EF Core translates the optional navigations o.Buyer.Name and c.Profile.Nickname to LEFT JOINs, with NULL for a missing buyer or profile. The JPQL uses explicit left joins to return the same rows.",
    "The source queries have no ORDER BY, so none was added. Row order is unspecified in both versions and is assumed to be compared without regard to order.",
    "Projection values are returned as Integer (OrderId, CustomerId), BigDecimal (Total) and String (Name, Nickname), in the order of the source projection members.",
    "The schema placeholder {{schema}} is written unquoted as instructed. The real schema name is assumed to be a regular T-SQL identifier that needs no delimiting.",
    "The entity name 'Order' is kept. Hibernate's HQL parser accepts the keyword ORDER as an entity name in the from clause."
  ]
}
```