FILE: Customer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Customers", schema = "{{schema}}")
public class Customer {
    @Id
    @Column(name = "CustomerId")
    private Integer customerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @Column(name = "City", length = 60)
    private String city;

    @OneToMany(mappedBy = "customer")
    private List<Order> orders = new ArrayList<>();
}
```

FILE: Product.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "Products", schema = "{{schema}}")
public class Product {
    @Id
    @Column(name = "ProductId")
    private Integer productId;

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 2)
    private BigDecimal unitPrice;
}
```

FILE: Order.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Orders", schema = "{{schema}}")
public class Order {
    @Id
    @Column(name = "OrderId")
    private Integer orderId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CustomerId", nullable = false)
    private Customer customer;

    @Column(name = "PlacedAt", nullable = false, columnDefinition = "datetime2(7)")
    private LocalDateTime placedAt;

    @Column(name = "Total", nullable = false, precision = 18, scale = 2)
    private BigDecimal total;

    @OneToMany(mappedBy = "order")
    private List<OrderLine> lines = new ArrayList<>();
}
```

FILE: OrderLine.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "OrderLines", schema = "{{schema}}")
public class OrderLine {
    @Id
    @Column(name = "LineId")
    private Integer lineId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "OrderId", nullable = false)
    private Order order;

    @ManyToOne(optional = false)
    @JoinColumn(name = "ProductId", nullable = false)
    private Product product;

    @Column(name = "Quantity", nullable = false)
    private int quantity;
}
```

FILE: ShopQueries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public class ShopQueries {
    public static Query findCustomersWithLargeOrders(EntityManager em) {
        return em.createQuery("select c from Customer c join c.orders o where o.total >= 1000");
    }

    public static Query findProductsInBulkLines(EntityManager em) {
        return em.createQuery("select p from OrderLine l join l.product p where l.quantity >= 5");
    }

    public static Query findCustomersWithSmallOrders(EntityManager em) {
        return em.createQuery("select c from Customer c join Order o on o.customer = c where o.total < 500");
    }

    public static Query findCustomersBuyingChisels(EntityManager em) {
        return em.createQuery("select c from Customer c, OrderLine l where l.order.customer = c and l.product.name = 'Chisel'");
    }

    public static Query findOrdersPlacedSince(EntityManager em, LocalDateTime since) {
        return em.createQuery("select o.orderId as orderId, o.total as total from Order o where o.placedAt >= :since").setParameter("since", since);
    }

    public static Query findOrdersPlacedAt(EntityManager em, LocalDateTime placedAt) {
        return em.createQuery("select o.orderId as orderId, o.customer.name as customerName from Order o where o.placedAt = :placedAt").setParameter("placedAt", placedAt);
    }

    public static Query findOrderCountsPerCustomer(EntityManager em) {
        return em.createQuery("select c.customerId as customerId, count(o) as orderCount from Customer c left join c.orders o group by c.customerId");
    }
}
```
