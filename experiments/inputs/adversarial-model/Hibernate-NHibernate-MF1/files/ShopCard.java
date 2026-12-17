package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopCards", schema = "{{schema}}")
public class ShopCard {
    @Id
    @Column(name = "CardId")
    private Integer CardId;

    @Column(name = "CardNumber", nullable = false, length = 20)
    private String CardNumber;

    @OneToOne(optional = false)
    @JoinColumn(name = "CustomerId", nullable = false, unique = true)
    private ShopCustomer Customer;
}
