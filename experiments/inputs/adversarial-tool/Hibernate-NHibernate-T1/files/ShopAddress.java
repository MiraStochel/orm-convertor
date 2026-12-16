package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Embeddable;

@Embeddable
public class ShopAddress {
    @Column(name = "ShipStreet", length = 100)
    private String Street;

    @Column(name = "ShipCity", length = 50)
    private String City;
}
