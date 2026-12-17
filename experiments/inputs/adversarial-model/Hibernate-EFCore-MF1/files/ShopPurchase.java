package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.EnumType;
import jakarta.persistence.Enumerated;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;

@Entity
@Table(name = "ShopPurchases", schema = "{{schema}}")
@IdClass(ShopPurchase.Key.class)
public class ShopPurchase {
    @Id
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Id
    @Column(name = "PurchaseId")
    private Integer PurchaseId;

    @Enumerated(EnumType.STRING)
    @Column(name = "State", nullable = false, length = 16)
    private PurchaseState State;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
    private BigDecimal Total;

    public static class Key implements Serializable {
        private Integer CompanyId;
        private Integer PurchaseId;

        public Key() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof Key other
                && Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(PurchaseId, other.PurchaseId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(CompanyId, PurchaseId);
        }
    }
}
