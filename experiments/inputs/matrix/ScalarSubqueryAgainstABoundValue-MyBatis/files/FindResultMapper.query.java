package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FindResultMapper {
    List<ShopOrder> findResult(@Param("minLines") long minLines);
}
