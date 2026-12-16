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

    @OneToMany(mappedBy = "customer")
    private List<Invoice> invoices = new ArrayList<>();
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

FILE: Invoice.java | JavaEntity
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
@Table(name = "Invoices", schema = "{{schema}}")
public class Invoice {
    @Id
    @Column(name = "InvoiceId")
    private Integer invoiceId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CustomerId", nullable = false)
    private Customer customer;

    @Column(name = "IssuedAt", nullable = false)
    private LocalDateTime issuedAt;

    @Column(name = "PaidAt")
    private LocalDateTime paidAt;

    @Column(name = "Total", nullable = false, precision = 18, scale = 2)
    private BigDecimal total;

    @OneToMany(mappedBy = "invoice")
    private List<InvoiceLine> lines = new ArrayList<>();
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "InvoiceLines", schema = "{{schema}}")
public class InvoiceLine {
    @Id
    @Column(name = "LineId")
    private Integer lineId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "InvoiceId", nullable = false)
    private Invoice invoice;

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

public class ShopQueries {
    public static Query findCustomersWithLargeInvoices(EntityManager em) {
        return em.createQuery("select c from Customer c join c.invoices i where i.total >= 1000");
    }

    public static Query findProductsInBulkLines(EntityManager em) {
        return em.createQuery("select p from InvoiceLine l join l.product p where l.quantity >= 5");
    }

    public static Query findCustomersWithSmallInvoices(EntityManager em) {
        return em.createQuery("select c from Customer c join Invoice i on i.customer = c where i.total < 500");
    }

    public static Query findCustomersBuyingChisels(EntityManager em) {
        return em.createQuery("select c from Customer c, InvoiceLine l where l.invoice.customer = c and l.product.name = 'Chisel'");
    }

    public static Query findLargestInvoices(EntityManager em) {
        return em.createQuery("select i.invoiceId as invoiceId, i.total as total from Invoice i order by i.total desc fetch first 2 rows with ties");
    }

    public static Query findWeeksToPayment(EntityManager em) {
        return em.createQuery("select i.invoiceId as invoiceId, timestampdiff(week, i.issuedAt, i.paidAt) as weeksToPay from Invoice i where i.paidAt is not null");
    }

    public static Query findInvoiceCountsPerCustomer(EntityManager em) {
        return em.createQuery("select c.customerId as customerId, count(i) as invoiceCount from Customer c left join c.invoices i group by c.customerId");
    }

}
```
