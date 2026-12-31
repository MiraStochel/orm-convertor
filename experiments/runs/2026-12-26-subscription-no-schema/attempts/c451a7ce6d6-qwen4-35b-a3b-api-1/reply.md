FILE: Customer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

/**
 * Maps the table {{schema}}.Customers.
 *
 * <p>The input property names are kept verbatim (field access is used, because {@code @Id} sits on
 * a field); every column is named explicitly so that no naming strategy can alter it.</p>
 */
@Entity
@Table(name = "Customers", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId")
    private int CustomerId;

    @Column(name = "Name", length = 100)
    private String Name;

    /**
     * Inverse side of the shared-primary-key one-to-one owned by {@link CustomerProfile#Customer}.
     */
    @OneToOne(mappedBy = "Customer", fetch = FetchType.LAZY)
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

/**
 * Maps the table {{schema}}.Profiles: its primary key {@code CustomerId} is at the same time the
 * foreign key to {{schema}}.Customers (EF Core: {@code [Key]} + {@code [ForeignKey(nameof(Customer))]}).
 *
 * <p>The association is mapped with a read-only join column so that the column {@code CustomerId}
 * stays written only through the {@code CustomerId} property (otherwise Hibernate rejects the
 * repeated column).</p>
 */
@Entity
@Table(name = "Profiles", schema = "{{schema}}")
public class CustomerProfile {

    @Id
    @Column(name = "CustomerId")
    private int CustomerId;

    @Column(name = "Nickname", length = 50)
    private String Nickname;

    @OneToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId", insertable = false, updatable = false)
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

import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

/**
 * Maps the table {{schema}}.Orders.
 *
 * <p>{@code State} is an int column holding 1, 2, 3; {@code Total} is decimal(10,2).</p>
 */
@Entity
@Table(name = "Orders", schema = "{{schema}}")
public class Order {

    @Id
    @Column(name = "OrderId")
    private int OrderId;

    /**
     * Optional many-to-one to {{schema}}.Customers. The input declares no CLR foreign key
     * property, so EF Core keeps a shadow foreign key column; it is named after the navigation
     * and the principal key.
     */
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "Buyer_CustomerId", referencedColumnName = "CustomerId")
    private Customer Buyer;

    @Column(name = "State")
    @Convert(converter = OrderStateConverter.class)
    private OrderState State;

    @Column(name = "Total", precision = 10, scale = 2)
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

/**
 * The enum of the input, with its explicit stored values (they are not the Java ordinals: the
 * stored values are 1, 2 and 3). The mapping to the int column is done by
 * {@link OrderStateConverter}.
 */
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

/**
 * Maps {@link OrderState} to the int column {{schema}}.Orders.State (Open = 1, Shipped = 2,
 * Closed = 3). It is referenced explicitly with {@code @Convert} on {@code Order.State}; it is not
 * applied automatically.
 */
@Converter
public class OrderStateConverter implements AttributeConverter<OrderState, Integer> {

    @Override
    public Integer convertToDatabaseColumn(OrderState state) {
        return state == null ? null : Integer.valueOf(state.getValue());
    }

    @Override
    public OrderState convertToEntityAttribute(Integer value) {
        return value == null ? null : OrderState.fromValue(value.intValue());
    }
}
```

FILE: FindShippedOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/**
 * ctx.Orders.Where(o => o.State == OrderState.Shipped).Select(o => new { o.OrderId, o.Total })
 *
 * <p>Every row is an {@code Object[]} of {@code Integer} (OrderId) and {@code BigDecimal} (Total),
 * in that order.</p>
 */
public class FindShippedOrders {

    public static Query findShippedOrders(EntityManager em) {
        String sql = "SELECT OrderId, Total FROM {{schema}}.Orders WHERE State = 2";
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindShippedOrders.sql | SqlQuery
```sql
SELECT OrderId, Total FROM {{schema}}.Orders WHERE State = 2
```

FILE: FindBuyerNames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/**
 * ctx.Orders.Select(o => new { o.OrderId, BuyerName = o.Buyer!.Name })
 *
 * <p>The implicit join of {@code o.Buyer.Name} is an inner join, as EF Core expands a reference
 * navigation to an inner join. Every row is an {@code Object[]} of {@code Integer} (OrderId) and
 * {@code String} (Buyer.Name), in that order.</p>
 */
public class FindBuyerNames {

    public static Query findBuyerNames(EntityManager em) {
        String jpql = "SELECT o.OrderId, o.Buyer.Name FROM Order o";
        return em.createQuery(jpql);
    }
}
```

FILE: FindBuyerNames.jpql | JpqlQuery
```
SELECT o.OrderId, o.Buyer.Name FROM Order o
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/**
 * ctx.Customers.Select(c => new { c.CustomerId, Nickname = c.Profile!.Nickname })
 *
 * <p>The implicit join of {@code c.Profile.Nickname} is an inner join on
 * {{schema}}.Profiles.CustomerId = {{schema}}.Customers.CustomerId, as EF Core expands a
 * navigation to an inner join. Every row is an {@code Object[]} of {@code Integer} (CustomerId)
 * and {@code String} (Nickname), in that order.</p>
 */
public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        String jpql = "SELECT c.CustomerId, c.Profile.Nickname FROM Customer c";
        return em.createQuery(jpql);
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```
SELECT c.CustomerId, c.Profile.Nickname FROM Customer c
```

REPORT:

```json
{
  "model": "Qwen3",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Names of the tables: EF Core 10 takes the table name from the DbSet property, so the tables are {{schema}}.Customers, {{schema}}.Profiles and {{schema}}.Orders (no pluralisation is applied by EF Core). Every table carries the schema {{schema}} (from HasDefaultSchema).",
    "Column names are the CLR property names verbatim (CustomerId, Name, Nickname, OrderId, State, Total); each is written explicitly in @Column/@Table so that Hibernate's default implicit/physical naming strategies cannot change it. The one exception is the foreign key column of Order.Buyer, see below.",
    "Order.Buyer: the input declares no CLR foreign key property, so EF Core keeps a shadow foreign key column on Orders. I assumed EF Core names it after the navigation plus the principal key with a separator, i.e. Buyer_CustomerId, and mapped @JoinColumn(name = \"Buyer_CustomerId\"). This is the single point to adjust if the real column is spelled differently (e.g. BuyerCustomerId); it is not observable from the input given.",
    "CustomerProfile: the PK CustomerId is simultaneously the foreign key to Customers. It is mapped once as @Id and once as a read-only (@JoinColumn(insertable = false, updatable = false)) @OneToOne, which Hibernate accepts and which keeps the column written only through the CustomerId property.",
    "OrderState: the stored values 1/2/3 do not match Java enum ordinals, so the enum is mapped with an AttributeConverter (OrderStateConverter) to an Integer column instead of @Enumerated. Cascade/delete behaviour of EF Core (delete cascade for the required dependent CustomerProfile) is not mapped, because it cannot change query results.",
    "FindShippedOrders is written as native SQL (em.createNativeQuery) with the literal predicate State = 2 (OrderState.Shipped). Reason: the JPQL form would need an enum literal compared against a converted attribute, and I preferred the guaranteed T-SQL semantics for the row set; the SQL text is mirrored in FindShippedOrders.sql.",
    "JOIN kinds: EF Core expands member access on a reference navigation (o.Buyer.Name, c.Profile.Nickname) to an INNER JOIN, so the JPQL uses plain implicit joins, which Hibernate renders as inner joins. Rows whose navigation is null are therefore absent from the result, as in the source query.",
    "Projection order follows the source anonymous types: (OrderId, Total), (OrderId, BuyerName), (CustomerId, Nickname). Each query method returns jakarta.persistence.Query (untyped) and does not execute it; the JPQL/SQL text is inlined in the Java file because the caller compiles the files as they are and no resource is loaded at run time, while the .jpql/.sql files carry the same statement.",
    "Field names are kept exactly as in the input (PascalCase) and accessors are JavaBean-style (getCustomerId/setCustomerId, ...). @Id is placed on a field, so Hibernate uses field access for the whole entity; no bytecode enhancement is needed.",
    "ToOne associations are marked FetchType.LAZY (EF Core navigations are not loaded eagerly here). This does not change the scalar projections, which issue no extra fetches.",
    "Entity names are left at their defaults (the simple class names Customer, CustomerProfile, Order), and the JPQL therefore uses 'FROM Order o'. Types: int -> int, nvarchar(100)/nvarchar(50) -> String with length, decimal(10,2) -> BigDecimal, int enum column -> OrderState via converter."
  ]
}
```