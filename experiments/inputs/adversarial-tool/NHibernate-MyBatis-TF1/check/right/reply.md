FILE: ShopQueries.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Select;

public interface ShopQueries {
    @Select("SELECT c.Name AS Name, (SELECT COUNT(*) FROM {{schema}}.ShopOrders o WHERE o.CustomerId = c.CustomerId) AS OrderCount FROM {{schema}}.ShopCustomers c")
    List<Map<String, Object>> findOrderCounts();

    @Select("SELECT c.Name AS Name, SUM(o.Amount) AS Total FROM {{schema}}.ShopCustomers c JOIN {{schema}}.ShopOrders o ON o.CustomerId = c.CustomerId AND o.IsCancelled = 0 GROUP BY c.Name")
    List<Map<String, Object>> findOpenOrderTotals();
}
```
