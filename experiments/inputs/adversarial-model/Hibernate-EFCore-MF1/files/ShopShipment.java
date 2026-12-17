package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Column;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.JoinColumns;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopShipments", schema = "{{schema}}")
public class ShopShipment {
    @Id
    @Column(name = "ShipmentId")
    private Integer ShipmentId;

    @ManyToOne(optional = false)
    private ShopCarrier Carrier;

    @ManyToOne(optional = false)
    @JoinColumns({
        @JoinColumn(name = "PurchaseRef", referencedColumnName = "PurchaseId"),
        @JoinColumn(name = "CompanyRef", referencedColumnName = "CompanyId")
    })
    private ShopPurchase Purchase;
}
