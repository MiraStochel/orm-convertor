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
    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @OneToOne
    private CustomerProfile Profile;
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

@Entity
@Table(name = "Profiles", schema = "{{schema}}")
public class CustomerProfile {
    @Id
    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "Nickname", nullable = false, length = 50)
    private String Nickname;

}
```

FILE: OrderState.java | JavaEntity
```java
package Shop;

public enum OrderState {
    Open,
    Shipped,
    Closed
}
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.EnumType;
import jakarta.persistence.Enumerated;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "Orders", schema = "{{schema}}")
public class ShopOrder {
    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @ManyToOne
    private Customer Buyer;

    @Enumerated(EnumType.ORDINAL)
    @Column(name = "State", nullable = false)
    private OrderState State;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
    private BigDecimal Total;
}
```

FILE: ShopQueries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ShopQueries {
    public static Query findShippedOrders(EntityManager em) {
        return em.createQuery("select o.OrderId, o.Total from ShopOrder o where o.State = Shop.OrderState.Shipped");
    }

    public static Query findBuyerNames(EntityManager em) {
        return em.createQuery("select o.OrderId, b.Name from ShopOrder o left join o.Buyer b");
    }

    public static Query findNicknames(EntityManager em) {
        return em.createQuery("select c.CustomerId, p.Nickname from Customer c left join c.Profile p");
    }
}
```
