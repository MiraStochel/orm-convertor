package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.DiscriminatorColumn;
import jakarta.persistence.DiscriminatorType;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Inheritance;
import jakarta.persistence.InheritanceType;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopParties", schema = "{{schema}}")
@Inheritance(strategy = InheritanceType.SINGLE_TABLE)
@DiscriminatorColumn(name = "PartyType", discriminatorType = DiscriminatorType.STRING, length = 1)
public abstract class ShopParty {
    @Id
    @Column(name = "PartyId")
    private Integer PartyId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;
}
