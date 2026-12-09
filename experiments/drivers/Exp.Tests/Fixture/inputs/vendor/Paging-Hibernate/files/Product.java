package shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Product", schema = "{{schema}}")
public class Product {
    @Id
    private int productId;

    public int getProductId() { return productId; }
    public void setProductId(int productId) { this.productId = productId; }
}
