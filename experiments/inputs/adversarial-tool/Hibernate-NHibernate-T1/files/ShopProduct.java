package Shop;

import jakarta.persistence.CollectionTable;
import jakarta.persistence.Column;
import jakarta.persistence.ElementCollection;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.util.HashSet;
import java.util.Set;
import org.hibernate.annotations.SQLRestriction;

@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
@SQLRestriction("IsDiscontinued = 0")
public class ShopProduct {
    @Id
    @Column(name = "ProductId")
    private Integer ProductId;

    @Column(name = "ProductName", nullable = false, length = 100)
    private String ProductName;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 2)
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
    private boolean IsDiscontinued;

    @ElementCollection
    @CollectionTable(name = "ShopProductTags", schema = "{{schema}}", joinColumns = @JoinColumn(name = "ProductId"))
    @Column(name = "Tag", length = 32)
    private Set<String> Tags = new HashSet<>();
}
