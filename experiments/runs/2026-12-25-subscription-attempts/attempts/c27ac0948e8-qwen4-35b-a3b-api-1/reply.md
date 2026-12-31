FILE: ShopCustomer.java | JavaEntity

```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "ShopCustomer")
@Table(name = "ShopCustomers", schema = "{{schema}}")
public class ShopCustomer {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private Integer customerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @Column(name = "Notes", length = 400)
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

import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "ShopOrder")
@Table(name = "ShopOrders", schema = "{{schema}}")
public class ShopOrder {

    @Id
    @Column(name = "CompanyId", nullable = false)
    private Integer companyId;

    @Column(name = "OrderId", nullable = false)
    private Integer orderId;

    @Column(name = "CustomerId", nullable = false)
    private Integer customerId;

    @Column(name = "PlacedAt", nullable = false)
    private LocalDateTime placedAt;

    @Column(name = "IsCancelled", nullable = false)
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

import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "ShopOrderLine")
@Table(name = "ShopOrderLines", schema = "{{schema}}")
public class ShopOrderLine {

    @Id
    @Column(name = "CompanyId", nullable = false)
    private Integer companyId;

    @Column(name = "OrderId", nullable = false)
    private Integer orderId;

    @Column(name = "LineNumber", nullable = false)
    private Integer lineNumber;

    @Column(name = "ProductId", nullable = false)
    private Integer productId;

    @Column(name = "Description", nullable = false, length = 200)
    private String description;

    @Column(name = "Quantity", nullable = false)
    private Integer quantity;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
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

@Entity(name = "ShopOrderLineAllocation")
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
public class ShopOrderLineAllocation {

    @Id
    @Column(name = "CompanyId", nullable = false)
    private Integer companyId;

    @Column(name = "OrderId", nullable = false)
    private Integer orderId;

    @Column(name = "LineNumber", nullable = false)
    private Integer lineNumber;

    @Column(name = "AllocationId", nullable = false)
    private Integer allocationId;

    @Column(name = "AllocatedQuantity", nullable = false)
    private Integer allocatedQuantity;

    @Column(name = "Notes", length = 400)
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

import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "ShopProduct")
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {

    @Id
    @Column(name = "ProductId", nullable = false)
    private Integer productId;

    @Column(name = "ProductName", nullable = false, length = 100)
    private String productName;

    @Column(name = "Sku", nullable = false, length = 32)
    private String sku;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal unitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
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

@Entity(name = "ShopCarrier")
@Table(name = "ShopCarriers", schema = "{{schema}}")
public class ShopCarrier {

    @Id
    @Column(name = "CarrierId", nullable = false)
    private Integer carrierId;

    @Column(name = "Code", nullable = false, length = 5)
    private String code;

    @Column(name = "Name", nullable = false, length = 50)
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

    public static Query FindProductsWithCheapLines(EntityManager em) {
        String jpql = "SELECT p.productId, COUNT(ol.productId)"
                + " FROM ShopProduct p, ShopOrderLine ol"
                + " WHERE ol.productId = p.productId"
                + " GROUP BY p.productId"
                + " HAVING MIN(ol.unitPrice) < 100";
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductsWithCheapLines.jpql | JpqlQuery

```
SELECT p.productId, COUNT(ol.productId) FROM ShopProduct p, ShopOrderLine ol WHERE ol.productId = p.productId GROUP BY p.productId HAVING MIN(ol.unitPrice) < 100
```

FILE: FindPremiumOrders.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPremiumOrders {

    public static Query FindPremiumOrders(EntityManager em) {
        String jpql = "SELECT ol.companyId, ol.orderId, COUNT(ol.orderId)"
                + " FROM ShopOrderLine ol, ShopProduct p"
                + " WHERE p.productId = ol.productId"
                + " GROUP BY ol.companyId, ol.orderId"
                + " HAVING MIN(p.unitPrice) >= 100";
        return em.createQuery(jpql);
    }
}
```

FILE: FindPremiumOrders.jpql | JpqlQuery

```
SELECT ol.companyId, ol.orderId, COUNT(ol.orderId) FROM ShopOrderLine ol, ShopProduct p WHERE p.productId = ol.productId GROUP BY ol.companyId, ol.orderId HAVING MIN(p.unitPrice) >= 100
```

FILE: FindProductsWithVaryingPrices.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithVaryingPrices {

    public static Query FindProductsWithVaryingPrices(EntityManager em) {
        String jpql = "SELECT p.productId, p.productName"
                + " FROM ShopProduct p, ShopOrderLine ol"
                + " WHERE ol.productId = p.productId"
                + " GROUP BY p.productId, p.productName"
                + " HAVING COUNT(DISTINCT ol.unitPrice) > 1";
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductsWithVaryingPrices.jpql | JpqlQuery

```
SELECT p.productId, p.productName FROM ShopProduct p, ShopOrderLine ol WHERE ol.productId = p.productId GROUP BY p.productId, p.productName HAVING COUNT(DISTINCT ol.unitPrice) > 1
```

FILE: FindLineVolumes.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineVolumes {

    public static Query FindLineVolumes(EntityManager em) {
        String jpql = "SELECT ol.lineNumber,"
                + " CASE WHEN ol.quantity > 10 THEN 'bulk'"
                + "      WHEN ol.quantity > 5 THEN 'several'"
                + "      ELSE 'single' END"
                + " FROM ShopOrderLine ol";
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

    public static Query FindCustomerLabels(EntityManager em) {
        String sql = "SELECT c.CustomerId AS CustomerId,"
                + " CASE WHEN c.Notes IS NULL THEN c.Name"
                + " ELSE c.Name + ' (' + CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END + ')'"
                + " END AS Label"
                + " FROM {{schema}}.ShopCustomers AS c";
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindCustomerLabels.sql | SqlQuery

```
SELECT c.CustomerId AS CustomerId, CASE WHEN c.Notes IS NULL THEN c.Name ELSE c.Name + ' (' + CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END + ')' END AS Label FROM {{schema}}.ShopCustomers AS c
```

FILE: FindCarriers.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCarriers {

    public static TypedQuery<ShopCarrier> FindCarriers(EntityManager em) {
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

    public static Query FindCustomerLines(EntityManager em) {
        String jpql = "SELECT c.name, ol.description"
                + " FROM ShopOrder o, ShopOrderLine ol, ShopCustomer c"
                + " WHERE ol.companyId = o.companyId AND ol.orderId = o.orderId"
                + " AND c.customerId = o.customerId"
                + " AND ol.quantity > 8";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerLines.jpql | JpqlQuery

```
SELECT c.name, ol.description FROM ShopOrder o, ShopOrderLine ol, ShopCustomer c WHERE ol.companyId = o.companyId AND ol.orderId = o.orderId AND c.customerId = o.customerId AND ol.quantity > 8
```

FILE: FindTopOrders.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTopOrders {

    public static Query FindTopOrders(EntityManager em) {
        String jpql = "SELECT ol.companyId, ol.orderId, SUM(ol.quantity * ol.unitPrice)"
                + " FROM ShopOrderLine ol"
                + " GROUP BY ol.companyId, ol.orderId"
                + " ORDER BY SUM(ol.quantity * ol.unitPrice) DESC";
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

    public static Query FindLineAllocations(EntityManager em) {
        String sql = "SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId"
                + " FROM {{schema}}.ShopOrderLines AS ol"
                + " INNER JOIN {{schema}}.ShopProducts AS p ON p.ProductId = ol.ProductId"
                + " LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a"
                + " ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber"
                + " AND p.IsDiscontinued = 0";
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindLineAllocations.sql | SqlQuery

```
SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId FROM {{schema}}.ShopOrderLines AS ol INNER JOIN {{schema}}.ShopProducts AS p ON p.ProductId = ol.ProductId LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = 0
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model identifier/version is not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java property names were written in Java bean camelCase (customerId, productName, unitPrice, isCancelled, lineNumber, allocatedQuantity, sku, code, notes, description, quantity); the database spelling of every column is kept exactly and bound with @Column(name = \"...\") together with @Table(schema = \"{{schema}}\"), so the mapped columns are the input columns. JPQL refers to the camelCase property names.",
    "The entity name in JPQL is the simple class name; it is pinned explicitly with @Entity(name = \"ShopCustomer\") etc. so the JPQL entity names resolve regardless of EclipseLink's default naming.",
    "JPA requires an @Id. No associations are mapped (all mappings are basic), and no entity query is written over the tables with composite keys except ShopCarrier (single-column key, fully mapped). For ShopOrder, ShopOrderLine and ShopOrderLineAllocation the first primary-key column is declared @Id and the remaining key columns are ordinary @Column mappings; no @IdClass was added because it would need extra public classes and no relationship or identity behaviour is required by the queries.",
    "Type mapping: INT -> Integer, BIT -> Boolean, DECIMAL(18,4) -> java.math.BigDecimal, NVARCHAR/VARCHAR/CHAR -> String, DATETIME2(3) -> java.time.LocalDateTime. Lengths, precision, scale and nullability are only declared, never used for DDL.",
    "JPQL has no portable COUNT(*); the source COUNT(*) over an inner join was written as COUNT(<a NOT NULL join/key column of that table>) (COUNT(ol.productId), COUNT(ol.orderId)). Those columns are NOT NULL in the given DDL, so the counts are identical to COUNT(*).",
    "FindProductsWithVaryingPrices keeps COUNT(DISTINCT ol.UnitPrice); '1 < COUNT(...)' was rewritten as 'COUNT(...) > 1'.",
    "FindLineVolumes uses a JPQL CASE conditional expression (JPA conditional expression) in place of the nested SQL CASE; the string results and thresholds are unchanged.",
    "FindTopOrders repeats SUM(ol.quantity * ol.unitPrice) in the ORDER BY instead of ordering by the select alias 'Value', because ordering by a select-list alias is not portable JPQL; the ordering is the same.",
    "FindCustomerLabels is written as native SQL (em.createNativeQuery) because the source needs T-SQL string '+' concatenation with CONCAT_NULL_YIELDS_NULL semantics and LEN() (which ignores trailing blanks); JPQL's || / CONCAT and LENGTH() could differ. The statement is byte-equivalent in meaning to the source, including the {{schema}} placeholder.",
    "FindLineAllocations is written as native SQL because its LEFT JOIN carries a predicate on a different table (p.IsDiscontinued = 0) inside the join condition; moving that predicate to a WHERE clause in JPQL would drop rows (the source keeps discontinued-product lines with NULL allocation columns), and JPQL cannot express an ad-hoc LEFT JOIN ... ON between unrelated entities.",
    "The other JPQL queries use the implicit cross-join form 'FROM A a, B b WHERE ...' for what the source writes as INNER JOIN, since the entities have no mapped associations; the row sets are the same, only the row order of these unordered queries is not fixed (only FindTopOrders is compared in order).",
    "Query methods are named exactly as the input query/file names (FindProductsWithCheapLines, ..., FindLineAllocations), one public static method each, taking only the EntityManager, with no parameters; projection queries return jakarta.persistence.Query (rows as Object[] in select-list order) and FindCarriers returns TypedQuery<ShopCarrier>. None of the queries is executed by the translated code.",
    "The {{schema}} placeholder was written verbatim in every table name, in @Table schema attributes and in both native SQL texts (in the .java strings and in the .sql files), on the assumption that the caller substitutes it before compilation.",
    "FindCarriers has no ORDER BY in either the source or the JPQL, so both return the table's natural (clustered index) order; the CHAR(5) Code value is returned padded by the server in both cases."
  ]
}
```