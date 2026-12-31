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
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopOrders", schema = "{{schema}}")
@IdClass(ShopOrderId.class)
public class ShopOrder {

    @Id
    @Column(name = "CompanyId", nullable = false)
    private Integer companyId;

    @Id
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

FILE: ShopOrderId.java | JavaEntity

```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderId implements Serializable {

    private static final long serialVersionUID = 1L;

    private Integer companyId;
    private Integer orderId;

    public ShopOrderId() {
    }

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

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof ShopOrderId)) {
            return false;
        }
        ShopOrderId that = (ShopOrderId) other;
        return Objects.equals(this.companyId, that.companyId)
                && Objects.equals(this.orderId, that.orderId);
    }

    @Override
    public int hashCode() {
        return Objects.hash(companyId, orderId);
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
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopOrderLines", schema = "{{schema}}")
@IdClass(ShopOrderLineId.class)
public class ShopOrderLine {

    @Id
    @Column(name = "CompanyId", nullable = false)
    private Integer companyId;

    @Id
    @Column(name = "OrderId", nullable = false)
    private Integer orderId;

    @Id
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

FILE: ShopOrderLineId.java | JavaEntity

```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineId implements Serializable {

    private static final long serialVersionUID = 1L;

    private Integer companyId;
    private Integer orderId;
    private Integer lineNumber;

    public ShopOrderLineId() {
    }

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

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof ShopOrderLineId)) {
            return false;
        }
        ShopOrderLineId that = (ShopOrderLineId) other;
        return Objects.equals(this.companyId, that.companyId)
                && Objects.equals(this.orderId, that.orderId)
                && Objects.equals(this.lineNumber, that.lineNumber);
    }

    @Override
    public int hashCode() {
        return Objects.hash(companyId, orderId, lineNumber);
    }
}
```

FILE: ShopOrderLineAllocation.java | JavaEntity

```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
@IdClass(ShopOrderLineAllocationId.class)
public class ShopOrderLineAllocation {

    @Id
    @Column(name = "CompanyId", nullable = false)
    private Integer companyId;

    @Id
    @Column(name = "OrderId", nullable = false)
    private Integer orderId;

    @Id
    @Column(name = "LineNumber", nullable = false)
    private Integer lineNumber;

    @Id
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

FILE: ShopOrderLineAllocationId.java | JavaEntity

```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineAllocationId implements Serializable {

    private static final long serialVersionUID = 1L;

    private Integer companyId;
    private Integer orderId;
    private Integer lineNumber;
    private Integer allocationId;

    public ShopOrderLineAllocationId() {
    }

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

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof ShopOrderLineAllocationId)) {
            return false;
        }
        ShopOrderLineAllocationId that = (ShopOrderLineAllocationId) other;
        return Objects.equals(this.companyId, that.companyId)
                && Objects.equals(this.orderId, that.orderId)
                && Objects.equals(this.lineNumber, that.lineNumber)
                && Objects.equals(this.allocationId, that.allocationId);
    }

    @Override
    public int hashCode() {
        return Objects.hash(companyId, orderId, lineNumber, allocationId);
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

@Entity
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

@Entity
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

    public static Query findProductsWithCheapLines(EntityManager em) {
        String jpql = "SELECT p.productId, COUNT(ol) FROM ShopProduct p JOIN ShopOrderLine ol ON ol.productId = p.productId GROUP BY p.productId HAVING MIN(ol.unitPrice) < 100";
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
        String jpql = "SELECT ol.companyId, ol.orderId, COUNT(ol) FROM ShopOrderLine ol JOIN ShopProduct p ON p.productId = ol.productId GROUP BY ol.companyId, ol.orderId HAVING MIN(p.unitPrice) >= 100";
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
        String jpql = "SELECT p.productId, p.productName FROM ShopProduct p JOIN ShopOrderLine ol ON ol.productId = p.productId GROUP BY p.productId, p.productName HAVING COUNT(DISTINCT ol.unitPrice) > 1";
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
        String jpql = "SELECT ol.lineNumber, CASE WHEN ol.quantity > 10 THEN 'bulk' WHEN ol.quantity > 5 THEN 'several' ELSE 'single' END FROM ShopOrderLine ol";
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
        String sql = "SELECT c.CustomerId AS CustomerId, CASE WHEN c.Notes IS NULL THEN c.Name ELSE c.Name + ' (' + CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END + ')' END AS Label FROM {{schema}}.ShopCustomers AS c";
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindCustomerLabels.sql | SqlQuery

```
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
        String jpql = "SELECT c.name, ol.description FROM ShopOrder o JOIN ShopOrderLine ol ON ol.companyId = o.companyId AND ol.orderId = o.orderId JOIN ShopCustomer c ON c.customerId = o.customerId WHERE ol.quantity > 8";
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
        String jpql = "SELECT ol.companyId, ol.orderId, SUM(ol.quantity * ol.unitPrice) FROM ShopOrderLine ol GROUP BY ol.companyId, ol.orderId ORDER BY SUM(ol.quantity * ol.unitPrice) DESC";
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
        String jpql = "SELECT ol.lineNumber, p.productName, a.allocationId FROM ShopOrderLine ol JOIN ShopProduct p ON p.productId = ol.productId LEFT JOIN ShopOrderLineAllocation a ON a.companyId = ol.companyId AND a.orderId = ol.orderId AND a.lineNumber = ol.lineNumber AND p.isDiscontinued = false";
        return em.createQuery(jpql);
    }
}
```

FILE: FindLineAllocations.jpql | JpqlQuery

```
SELECT ol.lineNumber, p.productName, a.allocationId FROM ShopOrderLine ol JOIN ShopProduct p ON p.productId = ol.productId LEFT JOIN ShopOrderLineAllocation a ON a.companyId = ol.companyId AND a.orderId = ol.orderId AND a.lineNumber = ol.lineNumber AND p.isDiscontinued = false
```

REPORT:

```json
{
  "model": "Claude (Anthropic) - the model this assistant interface runs, exposed by the interface as Claude Sonnet 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The C# classes of Shop.cs became one Jakarta entity per class in package Shop; entity names are the class simple names (ShopCustomer, ShopOrder, ShopOrderLine, ShopOrderLineAllocation, ShopProduct, ShopCarrier), so JPQL refers to them by those names.",
    "Each table is mapped with @Table(name = <unqualified name>, schema = \"{{schema}}\"), so the placeholder is the schema of every table; no catalog is used.",
    "Composite primary keys are mapped with @IdClass; three new classes were needed and are named ShopOrderId, ShopOrderLineId, ShopOrderLineAllocationId (kept as close to the entity names as possible), each a Serializable class with a public no-arg constructor, matching property names, equals and hashCode.",
    "INT columns are Integer, NVARCHAR/VARCHAR are String with the source lengths, BIT is Boolean, DECIMAL(18,4) is BigDecimal with precision 18 and scale 4.",
    "DATETIME2(3) (ShopOrders.PlacedAt) is mapped as java.time.LocalDateTime; no query selects it, so only the mapping type was decided.",
    "ShopCustomers.CustomerId is IDENTITY in the database, so it carries @GeneratedValue(strategy = IDENTITY); no query writes anything, so this cannot change results.",
    "ShopCarrier.Code is CHAR(5); it is mapped as a String of length 5 with no trimming, because both the .NET stack and the JDBC driver return the space-padded fixed-length value, so the strings compare equal.",
    "COUNT(*) over an inner join was written as COUNT(<joined alias>), which counts the same rows because an inner join never yields a null on the joined alias.",
    "The nested CASE of FindLineVolumes was flattened into one searched CASE with the same branch order; JPQL CASE is expected to be translated by EclipseLink to the equivalent T-SQL CASE.",
    "FindProductsWithVaryingPrices keeps the same meaning but writes the comparison as COUNT(DISTINCT ol.unitPrice) > 1 instead of 1 < COUNT(DISTINCT ...), which is the same predicate in JPQL.",
    "FindTopOrders repeats the SUM expression in ORDER BY (JPQL has no select-list alias for ORDER BY); the DESC order on the aggregate is equivalent to ordering by the Value alias. Rows with equal totals have no defined order in either engine, so ties are assumed not to occur or to be arbitrary on both sides.",
    "FindCustomerLabels is written as native T-SQL, not JPQL, because it depends on T-SQL specifics: the + concatenation operator, LEN() (which ignores trailing blanks, unlike String.length) and the NULL-propagation guarded by the CASE on Notes. The SQL text is the source statement with {{schema}} as the schema; it is run with em.createNativeQuery and returns List<Object[]> of (CustomerId, Label).",
    "FindLineAllocations keeps the extra join predicate p.isDiscontinued = 0 as p.isDiscontinued = false against the Boolean-mapped BIT column, inside the LEFT JOIN ON clause so unmatched lines still appear with a null AllocationId.",
    "All queries are projection queries except findCarriers, which the task states returns ShopCarrier entities, so it is typed as TypedQuery<ShopCarrier> over SELECT c FROM ShopCarrier c (the source statement selected exactly the three mapped columns of ShopCarriers).",
    "No query has parameters, so no setParameter calls appear; no query is executed by the methods and no ORDER BY was added where the source had none, so row order is whatever the engine produces (except findTopOrders, which the source ordered).",
    "The JPQL text files hold exactly the same one-line JPQL string that the Java methods pass to createQuery."
  ]
}
```