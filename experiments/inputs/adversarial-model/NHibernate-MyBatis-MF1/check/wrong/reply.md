FILE: ShopQueries.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Select;

public interface ShopQueries {
    @Select("SELECT c.Name AS Name, k.CardNumber AS CardNumber FROM {{schema}}.ShopCustomers c JOIN {{schema}}.ShopCards k ON k.CardId = c.CustomerId")
    List<Map<String, Object>> findCardNumbers();

    @Select("SELECT c.Name AS Name, p.Nickname AS Nickname FROM {{schema}}.ShopCustomers c JOIN {{schema}}.ShopProfiles p ON p.CustomerId = c.CustomerId")
    List<Map<String, Object>> findNicknames();
}
```
