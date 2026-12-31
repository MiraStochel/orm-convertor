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
    private int CustomerId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @OneToOne(mappedBy = "Customer", optional = true)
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
    private int CustomerId;

    @Nationalized
    @Column(name = "Nickname", nullable = false, length = 50)
    private String Nickname;

    @MapsId
    @OneToOne(optional = false)
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId", nullable = false)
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

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Converter;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity(name = "ShopOrder")
@Table(name = "Orders", schema = "{{schema}}")
public class Order {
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

    @Converter
    public static class OrderStateConverter implements AttributeConverter<OrderState, Integer> {
        @Override
        public Integer convertToDatabaseColumn(OrderState state) {
            return state == null ? null : state.getValue();
        }

        @Override
        public OrderState convertToEntityAttribute(Integer value) {
            if (value == null) {
                return null;
            }
            return switch (value) {
                case 1 -> OrderState.Open;
                case 2 -> OrderState.Shipped;
                case 3 -> OrderState.Closed;
                default -> throw new IllegalArgumentException("Unknown OrderState value " + value);
            };
        }
    }

    @Id
    @Column(name = "OrderId", nullable = false)
    private int OrderId;

    @ManyToOne(optional = true)
    @JoinColumn(name = "BuyerCustomerId", referencedColumnName = "CustomerId", nullable = true)
    private Customer Buyer;

    @Convert(converter = OrderStateConverter.class)
    @Column(name = "State", nullable = false)
    private OrderState State;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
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

FILE: FindShippedOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindShippedOrders {
    public static Query findShippedOrders(EntityManager em) {
        String jpql = """
                select o.OrderId, o.Total
                from ShopOrder o
                where o.State = :shipped
                """;
        return em.createQuery(jpql)
                .setParameter("shipped", Order.OrderState.Shipped);
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```jpql
select o.OrderId, o.Total
from ShopOrder o
where o.State = :shipped
```

FILE: FindBuyerNames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindBuyerNames {
    public static Query findBuyerNames(EntityManager em) {
        String jpql = """
                select o.OrderId, b.Name as BuyerName
                from ShopOrder o
                left join o.Buyer b
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindBuyerNames.jpql | JpqlQuery
```jpql
select o.OrderId, b.Name as BuyerName
from ShopOrder o
left join o.Buyer b
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {
    public static Query findNicknames(EntityManager em) {
        String jpql = """
                select c.CustomerId, p.Nickname as Nickname
                from Customer c
                left join c.Profile p
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```jpql
select c.CustomerId, p.Nickname as Nickname
from Customer c
left join c.Profile p
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT, exact model version unavailable",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied additional developer instructions, a local workspace and shell description, filesystem permissions, approved command prefixes, and catalogs of tools and skills. I ignored that context for the translation."
  ],
  "assumptions": [
    "The caller's EntityManager replaces ShopContext. The entity annotations carry the DbSet table names and default schema from ShopContext.cs.",
    "The Java class retains the name Order. Its JPQL entity name is ShopOrder because ORDER is a JPQL reserved word.",
    "OrderState and its converter are public nested types in Order.java to fit the requested file roles. The converter assumes that entity loads encounter only the three declared state values. The supplied projections do not materialize State.",
    "FindShippedOrders binds the source constant OrderState.Shipped as an internal JPQL parameter named shipped. The Java method takes only EntityManager.",
    "The null-forgiving operators affect C# compiler diagnostics. The left joins preserve orders without buyers and customers without profiles, yielding null in the second projection element.",
    "The source queries specify no ordering, so row order is unspecified.",
    "No tools were used. Compilation and database execution were not performed, as requested."
  ]
}
```