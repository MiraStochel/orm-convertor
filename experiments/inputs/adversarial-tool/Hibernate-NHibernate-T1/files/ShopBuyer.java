package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.DiscriminatorValue;
import jakarta.persistence.Entity;
import java.math.BigDecimal;

@Entity
@DiscriminatorValue("B")
public class ShopBuyer extends ShopParty {
    @Column(name = "CreditLimit", precision = 18, scale = 2)
    private BigDecimal CreditLimit;
}
