package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FindResultMapper {
    List<ShopProduct> findResult(@Param("prefix") String prefix);
}
