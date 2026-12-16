package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Embedded;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.List;

@Entity
@Table(name = "ShopCustomers", schema = "{{schema}}")
public class ShopCustomer implements Serializable {
    @Id
    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "CustomerNumber", nullable = false, unique = true)
    private Integer CustomerNumber;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Embedded
    private ShopAddress ShipTo;

    @OneToMany(mappedBy = "Customer")
    private List<ShopOrder> Orders;
}
