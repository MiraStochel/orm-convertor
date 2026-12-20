package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FindResultMapper {
    List<ShopOrderLine> findResult(@Param("minQuantity") int minQuantity);
}
