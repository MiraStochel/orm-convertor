FILE: Customer.java | JavaEntity
```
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
    private int customerId;

    @Column(name = "Name", nullable = false, length = 100)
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
```
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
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
    private int customerId;

    @MapsId
    @OneToOne(optional = false)
    @JoinColumn(name = "CustomerId", nullable = false)
    private Customer customer;

    @Column(name = "Nickname", nullable = false, length = 50)
    private String nickname;

    public int getCustomerId() {
        return customerId;
    }

    public void setCustomerId(int customerId) {
        this.customerId = customerId;
    }

    public Customer getCustomer() {
        return customer;
    }

    public void setCustomer(Customer customer) {
        this.customer = customer;
    }

    public String getNickname() {
        return nickname;
    }

    public void setNickname(String nickname) {
        this.nickname = nickname;
    }
}
```

FILE: Order.java | JavaEntity
```
package Shop;

import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity(name = "ShopOrder")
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

FILE: OrderState.java | JavaEntity
```
package Shop;

public enum OrderState {
    Open,
    Shipped,
    Closed
}
```

FILE: OrderStateConverter.java | JavaEntity
```
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

@Converter
public class OrderStateConverter implements AttributeConverter<OrderState, Integer> {

    @Override
    public Integer convertToDatabaseColumn(OrderState attribute) {
        if (attribute == null) {
            return null;
        }
        return switch (attribute) {
            case Open -> 1;
            case Shipped -> 2;
            case Closed -> 3;
        };
    }

    @Override
    public OrderState convertToEntityAttribute(Integer dbData) {
        if (dbData == null) {
            return null;
        }
        return switch (dbData) {
            case 1 -> OrderState.Open;
            case 2 -> OrderState.Shipped;
            case 3 -> OrderState.Closed;
            default -> throw new IllegalArgumentException("Unknown OrderState: " + dbData);
        };
    }
}
```

FILE: ShopContext.java | JavaEntity
```
package Shop;

import jakarta.persistence.EntityManager;

public class ShopContext {

    public static final String SCHEMA = "{{schema}}";

    private final EntityManager em;

    public ShopContext(EntityManager em) {
        this.em = em;
    }

    public EntityManager getEntityManager() {
        return em;
    }
}
```

FILE: FindShippedOrders.java | JavaQuery
```
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindShippedOrders {

    public static Query findShippedOrders(EntityManager em) {
        String jpql = "select o.orderId, o.total from ShopOrder o where o.state = Shop.OrderState.Shipped";
        return em.createQuery(jpql);
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```
select o.orderId, o.total from ShopOrder o where o.state = Shop.OrderState.Shipped
```

FILE: FindBuyerNames.java | JavaQuery
```
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindBuyerNames {

    public static Query findBuyerNames(EntityManager em) {
        String jpql = "select o.orderId, b.name from ShopOrder o left join o.buyer b";
        return em.createQuery(jpql);
    }
}
```

FILE: FindBuyerNames.jpql | JpqlQuery
```
select o.orderId, b.name from ShopOrder o left join o.buyer b
```

FILE: FindNicknames.java | JavaQuery
```
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        String jpql = "select c.customerId, p.nickname from Customer c left join c.profile p";
        return em.createQuery(jpql);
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
  "model": "Claude, a large language model by Anthropic (exact version not stated in the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity class Order is mapped with entity name ShopOrder, because Order is a reserved word in JPQL/HQL; the class name Order is kept. All JPQL uses ShopOrder.",
    "Customer, CustomerProfile and Order map to Customers, Profiles and Orders in schema {{schema}} via @Table; field access is used because @Id sits on fields.",
    "CustomerProfile shares its primary key with Customer: CustomerId is the @Id and also the @MapsId join column to Customer (the one-to-one dependent side); Customer.profile is the inverse side (mappedBy customer).",
    "Order.buyer is a nullable many-to-one through BuyerCustomerId.",
    "OrderState keeps the EF Core stored values 1, 2, 3 through the converter OrderStateConverter, because the default Hibernate ordinal mapping would store 0, 1, 2.",
    "Total is BigDecimal with precision 10 and scale 2 to match DECIMAL(10,2).",
    "Customer.customerId is assigned by the application (no generation strategy), because the tables have no identity column.",
    "The projections become JPQL with left joins on the optional navigations (Order.buyer and Customer.profile), because EF Core returns null for a missing buyer or profile instead of dropping the row.",
    "The shipped-state filter uses the fully qualified enum literal Shop.OrderState.Shipped, since the query methods take no parameters; the converter is assumed to apply to that literal.",
    "Projection queries return jakarta.persistence.Query (not TypedQuery), and the rows are Object[] in projection order.",
    "No ORDER BY is added, because the source queries have no ordering; row order is therefore unspecified, as in the source.",
    "ShopContext has no Hibernate equivalent that the spec allows (no persistence.xml or configuration), so it is translated as a small holder class around EntityManager that carries the schema as a constant; it is not an entity.",
    "Entity classes and the enum keep the input names; the enum file OrderState.java is listed with role JavaEntity.",
    "The schema placeholder {{schema}} is written unchanged in every @Table annotation, in the ShopContext schema constant, and nowhere else.",
    "Nothing was executed or verified against the database; the translation is written from knowledge of Hibernate ORM 7 and Jakarta Persistence."
  ]
}
```