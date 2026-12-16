package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.DiscriminatorValue;
import jakarta.persistence.Entity;

@Entity
@DiscriminatorValue("V")
public class ShopVendor extends ShopParty {
    @Column(name = "SupplierSku", length = 32)
    private String SupplierSku;
}
