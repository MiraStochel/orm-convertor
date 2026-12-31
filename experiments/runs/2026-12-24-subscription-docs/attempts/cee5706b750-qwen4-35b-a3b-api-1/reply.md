FILE: Customer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Basic;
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

    @Basic(optional = false)
    @Column(name = "Name", length = 100, nullable = false)
    private String name;

    @OneToOne(mappedBy = "customer")
    private CustomerProfile profile;

    public Customer() {
    }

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
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "Profiles", schema = "{{schema}}")
public class CustomerProfile {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private Integer customerId;

    @OneToOne(optional = false)
    @JoinColumn(name = "CustomerId",
            referencedColumnName = "CustomerId",
            insertable = false,
            updatable = false,
            foreignKey = @ForeignKey(name = "FK_Profiles_Customers_CustomerId"))
    private Customer customer;

    @Column(name = "Nickname", length = 50, nullable = false)
    private String nickname;

    public CustomerProfile() {
    }

    public Integer getCustomerId() {
        return customerId;
    }

    public void setCustomerId(Integer customerId) {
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
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.ForeignKey;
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
    private Integer orderId;

    @ManyToOne(optional = true)
    @JoinColumn(name = "BuyerCustomerId",
            referencedColumnName = "CustomerId",
            foreignKey = @ForeignKey(name = "FK_Orders_Customers_BuyerCustomerId"))
    private Customer buyer;

    @Column(name = "State", nullable = false)
    private Integer state;

    @Column(name = "Total", precision = 10, scale = 2, nullable = false)
    private BigDecimal total;

    public Order() {
    }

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

    public Integer getState() {
        return state;
    }

    public void setState(Integer state) {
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
        String jpql = "select o.orderId, o.total from ShopOrder o where o.state = 2";
        return em.createQuery(jpql);
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```
select o.orderId, o.total from ShopOrder o where o.state = 2
```

FILE: FindBuyerNames.java | JavaQuery
```java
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
```java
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
  "model": "Claude Opus 5 (as delivered through this chat interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The EF default schema (`modelBuilder.HasDefaultSchema(\"{{schema}}\")` in ShopContext.cs) has no Hibernate counterpart in a code-built persistence unit, so the schema is written explicitly as `schema = \"{{schema}}\"` on every `@Table` (Customers, Profiles, Orders).",
    "ShopContext.cs produces no Java file: the DbSet names, the entity/table/column names and the schema are expressed by the `@Entity`/`@Table`/`@Column` annotations; no persistence.xml, no configuration and no DDL is written.",
    "The input enum `OrderState` (Open=1, Shipped=2, Closed=3) is represented by the basic attribute `Integer state` of `Order`. The allowed file roles contain no place for a standalone enum or an `AttributeConverter` class without breaking the 'one public class per file' rule, and Java enum ordinals (0,1,2) would not match the stored values 1,2,3. `OrderState.Shipped` therefore appears in the JPQL as the literal `2`.",
    "The class `Order` is registered under the explicit JPA entity name `ShopOrder` as a precaution, because `ORDER` is a reserved word of the HQL/JPQL grammar and an entity named `Order` may not be referenceable in a FROM clause. The class name, the property names, the mapped table `Orders` and all column names are unchanged; the JPQL refers to the entity as `ShopOrder`.",
    "`o.Buyer!.Name` and `c.Profile!.Nickname` navigate references that are optional in the EF model (`Orders.BuyerCustomerId` is nullable; `Customer.Profile` is a nullable navigation of a 0..1 relationship). EF Core renders those as LEFT JOINs, so the JPQL uses explicit `left join`, keeping rows without a buyer or without a profile and yielding NULL for the projected name/nickname, exactly as the source query does.",
    "`Profiles.CustomerId` is at once the primary key and the foreign key to `Customers.CustomerId` (EF's shared-primary-key one-to-one). It is mapped as the `@Id` attribute `customerId` plus the owning `@OneToOne` with `@JoinColumn(name=\"CustomerId\", referencedColumnName=\"CustomerId\", insertable=false, updatable=false)` so that the column is written only once; `Customer.profile` is the inverse side (`mappedBy = \"customer\"`), mirroring the EF model where the FK lives on the dependent side.",
    "Type mapping: C# `int` -> `java.lang.Integer`, C# `decimal` with `Precision(10,2)` -> `java.math.BigDecimal` with `precision = 10, scale = 2`, C# `string` with `MaxLength(n)` -> `String` with `length = n` and `nullable = false`.",
    "Column and table names are given explicitly in the annotations so that they are not altered by any naming strategy; the database is SQL Server, whose identifiers are case-insensitive under the given collation, so the exact casing of the existing columns is preserved but not required.",
    "All three queries are written in JPQL (no native SQL, hence no `.sql` file). Each returns a raw `jakarta.persistence.Query` whose rows are `Object[]` with the elements in the order of the source anonymous type's members; none has a parameter, so no parameter is set, and no query is executed by the translated method.",
    "The source queries contain no ORDER BY, so no ordering was added; row order is left to the database in both translations.",
    "Associations keep the default (EAGER) fetch, because the classes are not enhanced and no translated code relies on lazy loading; this has no effect on the scalar projections of the three queries."
  ]
}
```