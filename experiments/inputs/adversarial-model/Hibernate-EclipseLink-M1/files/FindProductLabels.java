package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductLabels {
    public static Query findProductLabels(EntityManager em) {
        return em.createQuery("""
                select p.ProductId as ProductId, concat(p.ProductName, ' #', cast(p.ProductId as String)) as Label
                from ShopProduct p
                """);
    }
}
