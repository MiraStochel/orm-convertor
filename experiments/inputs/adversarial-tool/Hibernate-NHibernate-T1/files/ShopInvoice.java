package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "ShopInvoices", schema = "{{schema}}")
public class ShopInvoice {
    @Id
    @Column(name = "InvoiceId")
    private Integer InvoiceId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CustomerNumber", referencedColumnName = "CustomerNumber")
    private ShopCustomer Customer;

    @Column(name = "Amount", nullable = false, precision = 18, scale = 2)
    private BigDecimal Amount;
}
