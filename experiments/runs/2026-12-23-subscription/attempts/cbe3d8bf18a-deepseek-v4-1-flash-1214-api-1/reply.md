FILE: OrderState.java | JavaEntity
```java
package Shop;

public enum OrderState {
    Open,
    Shipped,
    Closed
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
            default -> throw new IllegalArgumentException("Unknown OrderState value: " + dbData);
        };
    }
}
```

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
@Table(name = "`Customers`", schema = "`{{schema}}`")
public class Customer {
    @Id
    @Column(name = "`CustomerId`", nullable = false)
    private int CustomerId;

    @Column(name = "`Name`", nullable = false, length = 100)
    private String Name;

    @OneToOne(mappedBy = "Customer", fetch = FetchType.LAZY, optional = true)
    private CustomerProfile Profile;

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int customerId) {
        this.CustomerId = customerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public CustomerProfile getProfile() {
        return Profile;
    }

    public void setProfile(CustomerProfile profile) {
        this.Profile = profile;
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
import jakarta.persistence.MapsId;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "`Profiles`", schema = "`{{schema}}`")
public class CustomerProfile {
    @Id
    @Column(name = "`CustomerId`", nullable = false)
    private int CustomerId;

    @Column(name = "`Nickname`", nullable = false, length = 50)
    private String Nickname;

    @OneToOne(fetch = FetchType.LAZY, optional = false)
    @MapsId
    @JoinColumn(name = "`CustomerId`", referencedColumnName = "`CustomerId`", nullable = false)
    private Customer Customer;

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int customerId) {
        this.CustomerId = customerId;
    }

    public String getNickname() {
        return Nickname;
    }

    public void setNickname(String nickname) {
        this.Nickname = nickname;
    }

    public Customer getCustomer() {
        return Customer;
    }

    public void setCustomer(Customer customer) {
        this.Customer = customer;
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

@Entity
@Table(name = "`Orders`", schema = "`{{schema}}`")
public class Order {
    @Id
    @Column(name = "`OrderId`", nullable = false)
    private int OrderId;

    @ManyToOne(fetch = FetchType.LAZY, optional = true)
    @JoinColumn(name = "`BuyerCustomerId`", referencedColumnName = "`CustomerId`", nullable = true)
    private Customer Buyer;

    @Convert(converter = OrderStateConverter.class)
    @Column(name = "`State`", nullable = false)
    private OrderState State;

    @Column(name = "`Total`", nullable = false, precision = 10, scale = 2)
    private BigDecimal Total;

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int orderId) {
        this.OrderId = orderId;
    }

    public Customer getBuyer() {
        return Buyer;
    }

    public void setBuyer(Customer buyer) {
        this.Buyer = buyer;
    }

    public OrderState getState() {
        return State;
    }

    public void setState(OrderState state) {
        this.State = state;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal total) {
        this.Total = total;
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
        return em.createNativeQuery(
            "select [OrderId], [Total] from [{{schema}}].[Orders] where [State] = 2"
        );
    }
}
```

FILE: FindShippedOrders.sql | SqlQuery
```sql
select [OrderId], [Total] from [{{schema}}].[Orders] where [State] = 2
```

FILE: FindBuyerNames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindBuyerNames {
    public static Query findBuyerNames(EntityManager em) {
        return em.createNativeQuery(
            "select o.[OrderId], c.[Name] from [{{schema}}].[Orders] o left join [{{schema}}].[Customers] c on c.[CustomerId] = o.[BuyerCustomerId]"
        );
    }
}
```

FILE: FindBuyerNames.sql | SqlQuery
```sql
select o.[OrderId], c.[Name] from [{{schema}}].[Orders] o left join [{{schema}}].[Customers] c on c.[CustomerId] = o.[BuyerCustomerId]
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {
    public static Query findNicknames(EntityManager em) {
        return em.createNativeQuery(
            "select c.[CustomerId], p.[Nickname] from [{{schema}}].[Customers] c left join [{{schema}}].[Profiles] p on p.[CustomerId] = c.[CustomerId]"
        );
    }
}
```

FILE: FindNicknames.sql | SqlQuery
```sql
select c.[CustomerId], p.[Nickname] from [{{schema}}].[Customers] c left join [{{schema}}].[Profiles] p on p.[CustomerId] = c.[CustomerId]
```

REPORT:
```json
{
  "model": "AI assistant accessed via API (exact model identifier not provided)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The placeholder {{schema}} is treated as an identifier and is bracket-quoted in native SQL and backtick-quoted in JPA table metadata.",
    "PascalCase property names from the input are retained as Java field names; field access is used for JPA mapping, with conventional getters and setters.",
    "OrderState is persisted as the integers 1, 2 and 3 through OrderStateConverter.",
    "Nullable EF Core navigation projections are translated using LEFT JOINs so that parent rows are retained with a null projected value.",
    "The shared primary key/foreign key relationship between Customers and Profiles is mapped with @MapsId on CustomerProfile.Customer.",
    "Native T-SQL queries are used for the three projections to preserve exact SQL Server null-join and enum-value semantics; each Java query method returns jakarta.persistence.Query without executing it."
  ]
}
```