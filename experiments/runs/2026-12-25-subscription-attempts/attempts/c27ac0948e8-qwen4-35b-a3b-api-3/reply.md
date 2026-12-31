FILE: ShopCustomer.java | JavaEntity

```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopCustomers", schema = "{{schema}}")
public class ShopCustomer {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "CustomerId")
    private Integer customerId;

    @Column(name = "Name")
    private String name;

    @Column(name = "Notes")
    private String notes;

    public Integer getCustomerId() {
        return customerId;
    }

    public void setCustomerId(Integer customerId) {
        this.customerId = customerId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getNotes() {
        return notes;
    }

    public void setNotes(String notes) {
        this.notes = notes;
    }
}
```

FILE: ShopOrder.java | JavaEntity

```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "ShopOrders", schema = "{{schema}}")
public class ShopOrder {

    @Id
    @Column(name = "CompanyId")
    private Integer companyId;

    @Id
    @Column(name = "OrderId")
    private Integer orderId;

    @Column(name = "CustomerId")
    private Integer customerId;

    @Column(name = "PlacedAt")
    private LocalDateTime placedAt;

    @Column(name = "IsCancelled")
    private Boolean isCancelled;

    public Integer getCompanyId() {
        return companyId;
    }

    public void setCompanyId(Integer companyId) {
        this.companyId = companyId;
    }

    public Integer getOrderId() {
        return orderId;
    }

    public void setOrderId(Integer orderId) {
        this.orderId = orderId;
    }

    public Integer getCustomerId() {
        return customerId;
    }

    public void setCustomerId(Integer customerId) {
        this.customerId = customerId;
    }

    public LocalDateTime getPlacedAt() {
        return placedAt;
    }

    public void setPlacedAt(LocalDateTime placedAt) {
        this.placedAt = placedAt;
    }

    public Boolean getIsCancelled() {
        return isCancelled;
    }

    public void setIsCancelled(Boolean isCancelled) {
        this.isCancelled = isCancelled;
    }
}
```

FILE: ShopOrderLine.java | JavaEntity

```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "ShopOrderLines", schema = "{{schema}}")
public class ShopOrderLine {

    @Id
    @Column(name = "CompanyId")
    private Integer companyId;

    @Id
    @Column(name = "OrderId")
    private Integer orderId;

    @Id
    @Column(name = "LineNumber")
    private Integer lineNumber;

    @Column(name = "ProductId")
    private Integer productId;

    @Column(name = "Description")
    private String description;

    @Column(name = "Quantity")
    private Integer quantity;

    @Column(name = "UnitPrice", precision = 18, scale = 4)
    private BigDecimal unitPrice;

    public Integer getCompanyId() {
        return companyId;
    }

    public void setCompanyId(Integer companyId) {
        this.companyId = companyId;
    }

    public Integer getOrderId() {
        return orderId;
    }

    public void setOrderId(Integer orderId) {
        this.orderId = orderId;
    }

    public Integer getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(Integer lineNumber) {
        this.lineNumber = lineNumber;
    }

    public Integer getProductId() {
        return productId;
    }

    public void setProductId(Integer productId) {
        this.productId = productId;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public Integer getQuantity() {
        return quantity;
    }

    public void setQuantity(Integer quantity) {
        this.quantity = quantity;
    }

    public BigDecimal getUnitPrice() {
        return unitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.unitPrice = unitPrice;
    }
}
```

FILE: ShopOrderLineAllocation.java | JavaEntity

```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
public class ShopOrderLineAllocation {

    @Id
    @Column(name = "CompanyId")
    private Integer companyId;

    @Id
    @Column(name = "OrderId")
    private Integer orderId;

    @Id
    @Column(name = "LineNumber")
    private Integer lineNumber;

    @Id
    @Column(name = "AllocationId")
    private Integer allocationId;

    @Column(name = "AllocatedQuantity")
    private Integer allocatedQuantity;

    @Column(name = "Notes")
    private String notes;

    public Integer getCompanyId() {
        return companyId;
    }

    public void setCompanyId(Integer companyId) {
        this.companyId = companyId;
    }

    public Integer getOrderId() {
        return orderId;
    }

    public void setOrderId(Integer orderId) {
        this.orderId = orderId;
    }

    public Integer getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(Integer lineNumber) {
        this.lineNumber = lineNumber;
    }

    public Integer getAllocationId() {
        return allocationId;
    }

    public void setAllocationId(Integer allocationId) {
        this.allocationId = allocationId;
    }

    public Integer getAllocatedQuantity() {
        return allocatedQuantity;
    }

    public void setAllocatedQuantity(Integer allocatedQuantity) {
        this.allocatedQuantity = allocatedQuantity;
    }

    public String getNotes() {
        return notes;
    }

    public void setNotes(String notes) {
        this.notes = notes;
    }
}
```

FILE: ShopProduct.java | JavaEntity

```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {

    @Id
    @Column(name = "ProductId")
    private Integer productId;

    @Column(name = "ProductName")
    private String productName;

    @Column(name = "Sku")
    private String sku;

    @Column(name = "UnitPrice", precision = 18, scale = 4)
    private BigDecimal unitPrice;

    @Column(name = "IsDiscontinued")
    private Boolean isDiscontinued;

    public Integer getProductId() {
        return productId;
    }

    public void setProductId(Integer productId) {
        this.productId = productId;
    }

    public String getProductName() {
        return productName;
    }

    public void setProductName(String productName) {
        this.productName = productName;
    }

    public String getSku() {
        return sku;
    }

    public void setSku(String sku) {
        this.sku = sku;
    }

    public BigDecimal getUnitPrice() {
        return unitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.unitPrice = unitPrice;
    }

    public Boolean getIsDiscontinued() {
        return isDiscontinued;
    }

    public void setIsDiscontinued(Boolean isDiscontinued) {
        this.isDiscontinued = isDiscontinued;
    }
}
```

FILE: ShopCarrier.java | JavaEntity

```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopCarriers", schema = "{{schema}}")
public class ShopCarrier {

    @Id
    @Column(name = "CarrierId")
    private Integer carrierId;

    @Column(name = "Code")
    private String code;

    @Column(name = "Name")
    private String name;

    public Integer getCarrierId() {
        return carrierId;
    }

    public void setCarrierId(Integer carrierId) {
        this.carrierId = carrierId;
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}
```

FILE: FindProductsWithCheapLines.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithCheapLines {

    public static Query findProductsWithCheapLines(EntityManager em) {
        String jpql = "SELECT p.productId, COUNT(ol) "
                + "FROM ShopProduct p "
                + "JOIN ShopOrderLine ol ON ol.productId = p.productId "
                + "GROUP BY p.productId "
                + "HAVING MIN(ol.unitPrice) < 100";
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductsWithCheapLines.jpql | JpqlQuery

```
SELECT p.productId, COUNT(ol) FROM ShopProduct p JOIN ShopOrderLine ol ON ol.productId = p.productId GROUP BY p.productId HAVING MIN(ol.unitPrice) < 100
```

FILE: FindPremiumOrders.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPremiumOrders {

    public static Query findPremiumOrders(EntityManager em) {
        String jpql = "SELECT ol.companyId, ol.orderId, COUNT(ol) "
                + "FROM ShopOrderLine ol "
                + "JOIN ShopProduct p ON p.productId = ol.productId "
                + "GROUP BY ol.companyId, ol.orderId "
                + "HAVING MIN(p.unitPrice) >= 100";
        return em.createQuery(jpql);
    }
}
```

FILE: FindPremiumOrders.jpql | JpqlQuery

```
SELECT ol.companyId, ol.orderId, COUNT(ol) FROM ShopOrderLine ol JOIN ShopProduct p ON p.productId = ol.productId GROUP BY ol.companyId, ol.orderId HAVING MIN(p.unitPrice) >= 100
```

FILE: FindProductsWithVaryingPrices.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithVaryingPrices {

    public static Query findProductsWithVaryingPrices(EntityManager em) {
        String jpql = "SELECT p.productId, p.productName "
                + "FROM ShopProduct p "
                + "JOIN ShopOrderLine ol ON ol.productId = p.productId "
                + "GROUP BY p.productId, p.productName "
                + "HAVING COUNT(DISTINCT ol.unitPrice) > 1";
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductsWithVaryingPrices.jpql | JpqlQuery

```
SELECT p.productId, p.productName FROM ShopProduct p JOIN ShopOrderLine ol ON ol.productId = p.productId GROUP BY p.productId, p.productName HAVING COUNT(DISTINCT ol.unitPrice) > 1
```

FILE: FindLineVolumes.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineVolumes {

    public static Query findLineVolumes(EntityManager em) {
        String jpql = "SELECT ol.lineNumber, "
                + "CASE WHEN ol.quantity > 10 THEN 'bulk' "
                + "WHEN ol.quantity > 5 THEN 'several' "
                + "ELSE 'single' END "
                + "FROM ShopOrderLine ol";
        return em.createQuery(jpql);
    }
}
```

FILE: FindLineVolumes.jpql | JpqlQuery

```
SELECT ol.lineNumber, CASE WHEN ol.quantity > 10 THEN 'bulk' WHEN ol.quantity > 5 THEN 'several' ELSE 'single' END FROM ShopOrderLine ol
```

FILE: FindCustomerLabels.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLabels {

    public static Query findCustomerLabels(EntityManager em) {
        String sql = "SELECT c.CustomerId AS CustomerId, "
                + "CASE WHEN c.Notes IS NULL THEN c.Name "
                + "ELSE c.Name + ' (' + CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END + ')' "
                + "END AS Label "
                + "FROM {{schema}}.ShopCustomers AS c";
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindCustomerLabels.sql | SqlQuery

```sql
SELECT c.CustomerId AS CustomerId,
       CASE WHEN c.Notes IS NULL THEN c.Name
            ELSE c.Name + ' (' + CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END + ')'
       END AS Label
FROM {{schema}}.ShopCustomers AS c
```

FILE: FindCarriers.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCarriers {

    public static TypedQuery<ShopCarrier> findCarriers(EntityManager em) {
        String jpql = "SELECT c FROM ShopCarrier c";
        return em.createQuery(jpql, ShopCarrier.class);
    }
}
```

FILE: FindCarriers.jpql | JpqlQuery

```
SELECT c FROM ShopCarrier c
```

FILE: FindCustomerLines.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLines {

    public static Query findCustomerLines(EntityManager em) {
        String jpql = "SELECT c.name, ol.description "
                + "FROM ShopOrder o "
                + "JOIN ShopOrderLine ol ON ol.companyId = o.companyId AND ol.orderId = o.orderId "
                + "JOIN ShopCustomer c ON c.customerId = o.customerId "
                + "WHERE ol.quantity > 8";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerLines.jpql | JpqlQuery

```
SELECT c.name, ol.description FROM ShopOrder o JOIN ShopOrderLine ol ON ol.companyId = o.companyId AND ol.orderId = o.orderId JOIN ShopCustomer c ON c.customerId = o.customerId WHERE ol.quantity > 8
```

FILE: FindTopOrders.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTopOrders {

    public static Query findTopOrders(EntityManager em) {
        String jpql = "SELECT ol.companyId, ol.orderId, SUM(ol.quantity * ol.unitPrice) "
                + "FROM ShopOrderLine ol "
                + "GROUP BY ol.companyId, ol.orderId "
                + "ORDER BY SUM(ol.quantity * ol.unitPrice) DESC";
        return em.createQuery(jpql);
    }
}
```

FILE: FindTopOrders.jpql | JpqlQuery

```
SELECT ol.companyId, ol.orderId, SUM(ol.quantity * ol.unitPrice) FROM ShopOrderLine ol GROUP BY ol.companyId, ol.orderId ORDER BY SUM(ol.quantity * ol.unitPrice) DESC
```

FILE: FindLineAllocations.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineAllocations {

    public static Query findLineAllocations(EntityManager em) {
        String jpql = "SELECT ol.lineNumber, p.productName, a.allocationId "
                + "FROM ShopOrderLine ol "
                + "JOIN ShopProduct p ON p.productId = ol.productId "
                + "LEFT JOIN ShopOrderLineAllocation a ON a.companyId = ol.companyId "
                + "AND a.orderId = ol.orderId "
                + "AND a.lineNumber = ol.lineNumber "
                + "AND p.isDiscontinued = FALSE";
        return em.createQuery(jpql);
    }
}
```

FILE: FindLineAllocations.jpql | JpqlQuery

```
SELECT ol.lineNumber, p.productName, a.allocationId FROM ShopOrderLine ol JOIN ShopProduct p ON p.productId = ol.productId LEFT JOIN ShopOrderLineAllocation a ON a.companyId = ol.companyId AND a.orderId = ol.orderId AND a.lineNumber = ol.lineNumber AND p.isDiscontinued = FALSE
```

REPORT:

```json
{
  "model": "Qwen (the interface supplied no explicit model name or version, so I can only name the family)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java property (field) names were written in the usual Java camelCase spelling of the C# property names (CustomerId -> customerId, PlacedAt -> placedAt, IsDiscontinued -> isDiscontinued, ...); the database column names are kept exactly as in the input and are pinned with @Column(name = \"...\"), so the mapping targets the same columns. Query class names, query method names and the JPQL/SQL are otherwise kept as the input names them (method names in Java camelCase: FindCarriers -> findCarriers).",
    "Composite primary keys are declared with several @Id annotations (ShopOrders: CompanyId+OrderId, ShopOrderLines: CompanyId+OrderId+LineNumber, ShopOrderLineAllocations: CompanyId+OrderId+LineNumber+AllocationId) instead of introducing separate @IdClass key classes, so that no extra class names are added to the model.",
    "Column types were mapped as: INT -> Integer, NVARCHAR/VARCHAR/CHAR -> String, DECIMAL(18,4) -> BigDecimal (@Column precision 18, scale 4), BIT -> Boolean, DATETIME2(3) -> java.time.LocalDateTime. No query selects PlacedAt, so the temporal mapping does not influence any returned row.",
    "The table schema is written literally as \"{{schema}}\" in every @Table annotation and in the native SQL text, to be substituted before compilation.",
    "FindCustomerLabels is expressed as native T-SQL (em.createNativeQuery) because it needs string concatenation with T-SQL '+' and LEN(): JPQL '||' concatenation is not guaranteed to render as valid T-SQL on Microsoft SQL Server, and LEN() (trailing-space-insensitive length) has no JPQL equivalent. Its statement is supplied as FindCustomerLabels.sql and no .jpql file is given for that query. It is assumed that a multi-column native query in EclipseLink yields one Object[] per row, as with the JPQL projections.",
    "COUNT(*) was written as COUNT(<joined entity alias>) in JPQL (there is no COUNT(*) in JPQL); because both source queries use INNER JOIN and the joined rows are never null, the counted values are identical.",
    "FindPremiumOrders' comma join with a WHERE equality was rewritten as an explicit INNER JOIN ... ON with the same predicate (same row set).",
    "The HAVING predicate '1 < COUNT(DISTINCT ol.UnitPrice)' was written as 'COUNT(DISTINCT ol.unitPrice) > 1' (same truth condition), and 'p.IsDiscontinued = 0' as 'p.isDiscontinued = FALSE', which the SQL Server platform renders as 0.",
    "FindTopOrders repeats the aggregate expression in ORDER BY instead of using the select-list alias 'Value', because select-list aliases are not portable in JPQL; the ordering and the resulting order of rows are unchanged. The multiplication is done by SQL Server on the same columns, so SUM(Quantity * UnitPrice) has the same value as in the source query.",
    "No query takes parameters, so no parameters are bound; none of the query methods executes the query, they only build it.",
    "Row comparison is expected to be value-based for all queries except findTopOrders, which the caller compares in order; no ordering was added to the other queries since the source SQL has none (note that COUNT() is returned as Long by JPA, where Dapper returned int - the numeric value is the same)."
  ]
}
```