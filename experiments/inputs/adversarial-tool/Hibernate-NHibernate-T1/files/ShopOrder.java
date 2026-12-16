package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "ShopOrders", schema = "{{schema}}")
public class ShopOrder {
    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CustomerId")
    private ShopCustomer Customer;

    @Column(name = "Amount", nullable = false, precision = 18, scale = 2)
    private BigDecimal Amount;

    @Column(name = "IsCancelled", nullable = false)
    private boolean IsCancelled;
}
