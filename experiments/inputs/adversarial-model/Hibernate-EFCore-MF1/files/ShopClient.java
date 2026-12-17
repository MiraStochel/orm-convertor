package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "Client")
@Table(schema = "{{schema}}")
public class ShopClient {
    @Id
    @Column(name = "ClientId")
    private Integer ClientId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;
}
