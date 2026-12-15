package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FindFilterUnderATestOfAParameterMapper {
    List<ShopOrderLine> findFilterUnderATestOfAParameter(@Param("minQuantity") Integer minQuantity, @Param("productId") Integer productId);
}
