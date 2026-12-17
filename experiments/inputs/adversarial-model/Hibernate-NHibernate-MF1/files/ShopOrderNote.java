package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.JoinColumns;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "ShopOrderNotes", schema = "{{schema}}")
@IdClass(ShopOrderNote.Key.class)
public class ShopOrderNote {
    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @Id
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Column(name = "Text", nullable = false, length = 200)
    private String Text;

    @OneToOne(optional = false)
    @JoinColumns({
        @JoinColumn(name = "OrderId", referencedColumnName = "OrderId", insertable = false, updatable = false),
        @JoinColumn(name = "CompanyId", referencedColumnName = "CompanyId", insertable = false, updatable = false)
    })
    private ShopOrder Order;

    public static class Key implements Serializable {
        private Integer OrderId;
        private Integer CompanyId;

        public Key() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof Key other
                && Objects.equals(OrderId, other.OrderId)
                && Objects.equals(CompanyId, other.CompanyId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(OrderId, CompanyId);
        }
    }
}
