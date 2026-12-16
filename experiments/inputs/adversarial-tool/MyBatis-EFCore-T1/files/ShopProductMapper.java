package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ShopProductMapper {
    List<ShopProduct> findProductsByIds(@Param("ids") List<Integer> ids);

    List<ShopProduct> findProductsMatching(@Param("text") String text);
}
