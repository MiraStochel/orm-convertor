FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * Maps {{schema}}.ShopCustomers.
 */
@Entity
@Table(name = "{{schema}}.ShopCustomers")
public class ShopCustomer {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "CustomerId", nullable = false)
    private int customerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @Column(name = "Notes", length = 400)
    private String notes;

    public int getCustomerId() {
        return customerId;
    }

    public void setCustomerId(int customerId) {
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

import java.util.Date;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import jakarta.persistence.Temporal;
import jakarta.persistence.TemporalType;

/**
 * Maps {{schema}}.ShopOrders (primary key CompanyId, OrderId).
 */
@Entity
@Table(name = "{{schema}}.ShopOrders")
@IdClass(ShopOrderId.class)
public class ShopOrder {

    @Id
    @Column(name = "CompanyId", nullable = false)
    private int companyId;

    @Id
    @Column(name = "OrderId", nullable = false)
    private int orderId;

    @Column(name = "CustomerId", nullable = false)
    private int customerId;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "PlacedAt", nullable = false)
    private Date placedAt;

    @Column(name = "IsCancelled", nullable = false)
    private boolean isCancelled;

    public int getCompanyId() {
        return companyId;
    }

    public void setCompanyId(int companyId) {
        this.companyId = companyId;
    }

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    public int getCustomerId() {
        return customerId;
    }

    public void setCustomerId(int customerId) {
        this.customerId = customerId;
    }

    public Date getPlacedAt() {
        return placedAt;
    }

    public void setPlacedAt(Date placedAt) {
        this.placedAt = placedAt;
    }

    public boolean getIsCancelled() {
        return isCancelled;
    }

    public void setIsCancelled(boolean isCancelled) {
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
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

/**
 * Maps {{schema}}.ShopOrderLines (primary key CompanyId, OrderId, LineNumber).
 */
@Entity
@Table(name = "{{schema}}.ShopOrderLines")
@IdClass(ShopOrderLineId.class)
public class ShopOrderLine {

    @Id
    @Column(name = "CompanyId", nullable = false)
    private int companyId;

    @Id
    @Column(name = "OrderId", nullable = false)
    private int orderId;

    @Id
    @Column(name = "LineNumber", nullable = false)
    private int lineNumber;

    @Column(name = "ProductId", nullable = false)
    private int productId;

    @Column(name = "Description", nullable = false, length = 200)
    private String description;

    @Column(name = "Quantity", nullable = false)
    private int quantity;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal unitPrice;

    public int getCompanyId() {
        return companyId;
    }

    public void setCompanyId(int companyId) {
        this.companyId = companyId;
    }

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    public int getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(int lineNumber) {
        this.lineNumber = lineNumber;
    }

    public int getProductId() {
        return productId;
    }

    public void setProductId(int productId) {
        this.productId = productId;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int quantity) {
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
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

/**
 * Maps {{schema}}.ShopOrderLineAllocations
 * (primary key CompanyId, OrderId, LineNumber, AllocationId).
 */
@Entity
@Table(name = "{{schema}}.ShopOrderLineAllocations")
@IdClass(ShopOrderLineAllocationId.class)
public class ShopOrderLineAllocation {

    @Id
    @Column(name = "CompanyId", nullable = false)
    private int companyId;

    @Id
    @Column(name = "OrderId", nullable = false)
    private int orderId;

    @Id
    @Column(name = "LineNumber", nullable = false)
    private int lineNumber;

    @Id
    @Column(name = "AllocationId", nullable = false)
    private int allocationId;

    @Column(name = "AllocatedQuantity", nullable = false)
    private int allocatedQuantity;

    @Column(name = "Notes", length = 400)
    private String notes;

    public int getCompanyId() {
        return companyId;
    }

    public void setCompanyId(int companyId) {
        this.companyId = companyId;
    }

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    public int getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(int lineNumber) {
        this.lineNumber = lineNumber;
    }

    public int getAllocationId() {
        return allocationId;
    }

    public void setAllocationId(int allocationId) {
        this.allocationId = allocationId;
    }

    public int getAllocatedQuantity() {
        return allocatedQuantity;
    }

    public void setAllocatedQuantity(int allocatedQuantity) {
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

/**
 * Maps {{schema}}.ShopProducts.
 */
@Entity
@Table(name = "{{schema}}.ShopProducts")
public class ShopProduct {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int productId;

    @Column(name = "ProductName", nullable = false, length = 100)
    private String productName;

    @Column(name = "Sku", nullable = false, length = 32)
    private String sku;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal unitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
    private boolean isDiscontinued;

    public int getProductId() {
        return productId;
    }

    public void setProductId(int productId) {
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

    public boolean getIsDiscontinued() {
        return isDiscontinued;
    }

    public void setIsDiscontinued(boolean isDiscontinued) {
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

/**
 * Maps {{schema}}.ShopCarriers.
 */
@Entity
@Table(name = "{{schema}}.ShopCarriers")
public class ShopCarrier {

    @Id
    @Column(name = "CarrierId", nullable = false)
    private int carrierId;

    @Column(name = "Code", nullable = false, length = 5)
    private String code;

    @Column(name = "Name", nullable = false, length = 50)
    private String name;

    public int getCarrierId() {
        return carrierId;
    }

    public void setCarrierId(int carrierId) {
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

FILE: ShopOrderId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

/**
 * Primary key of ShopOrder: CompanyId, OrderId.
 */
public class ShopOrderId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int companyId;
    private int orderId;

    public ShopOrderId() {
    }

    public ShopOrderId(int companyId, int orderId) {
        this.companyId = companyId;
        this.orderId = orderId;
    }

    public int getCompanyId() {
        return companyId;
    }

    public void setCompanyId(int companyId) {
        this.companyId = companyId;
    }

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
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
        ShopOrderId otherId = (ShopOrderId) other;
        return companyId == otherId.companyId && orderId == otherId.orderId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(companyId, orderId);
    }
}
```

FILE: ShopOrderLineId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

/**
 * Primary key of ShopOrderLine: CompanyId, OrderId, LineNumber.
 */
public class ShopOrderLineId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int companyId;
    private int orderId;
    private int lineNumber;

    public ShopOrderLineId() {
    }

    public ShopOrderLineId(int companyId, int orderId, int lineNumber) {
        this.companyId = companyId;
        this.orderId = orderId;
        this.lineNumber = lineNumber;
    }

    public int getCompanyId() {
        return companyId;
    }

    public void setCompanyId(int companyId) {
        this.companyId = companyId;
    }

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    public int getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(int lineNumber) {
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
        ShopOrderLineId otherId = (ShopOrderLineId) other;
        return companyId == otherId.companyId
                && orderId == otherId.orderId
                && lineNumber == otherId.lineNumber;
    }

    @Override
    public int hashCode() {
        return Objects.hash(companyId, orderId, lineNumber);
    }
}
```

FILE: ShopOrderLineAllocationId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

/**
 * Primary key of ShopOrderLineAllocation:
 * CompanyId, OrderId, LineNumber, AllocationId.
 */
public class ShopOrderLineAllocationId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int companyId;
    private int orderId;
    private int lineNumber;
    private int allocationId;

    public ShopOrderLineAllocationId() {
    }

    public ShopOrderLineAllocationId(int companyId, int orderId, int lineNumber, int allocationId) {
        this.companyId = companyId;
        this.orderId = orderId;
        this.lineNumber = lineNumber;
        this.allocationId = allocationId;
    }

    public int getCompanyId() {
        return companyId;
    }

    public void setCompanyId(int companyId) {
        this.companyId = companyId;
    }

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    public int getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(int lineNumber) {
        this.lineNumber = lineNumber;
    }

    public int getAllocationId() {
        return allocationId;
    }

    public void setAllocationId(int allocationId) {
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
        ShopOrderLineAllocationId otherId = (ShopOrderLineAllocationId) other;
        return companyId == otherId.companyId
                && orderId == otherId.orderId
                && lineNumber == otherId.lineNumber
                && allocationId == otherId.allocationId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(companyId, orderId, lineNumber, allocationId);
    }
}
```

FILE: FindProductsWithCheapLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/**
 * FindProductsWithCheapLines: the T-SQL of the source is sent unchanged, so that
 * the returned rows (ProductId, Lines) keep the very types the source query returns.
 */
public class FindProductsWithCheapLines {

    private static final String SQL = """
            SELECT p.ProductId AS ProductId, COUNT(*) AS Lines
            FROM {{schema}}.ShopProducts AS p
            INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId
            GROUP BY p.ProductId
            HAVING MIN(ol.UnitPrice) < 100
            """;

    public static Query findProductsWithCheapLines(EntityManager em) {
        return em.createNativeQuery(SQL);
    }

    public static Query FindProductsWithCheapLines(EntityManager em) {
        return findProductsWithCheapLines(em);
    }
}
```

FILE: FindProductsWithCheapLines.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, COUNT(*) AS Lines
FROM {{schema}}.ShopProducts AS p
INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId
GROUP BY p.ProductId
HAVING MIN(ol.UnitPrice) < 100
```

FILE: FindPremiumOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/**
 * FindPremiumOrders: the T-SQL of the source is sent unchanged.
 * Each row is (CompanyId, OrderId, Lines).
 */
public class FindPremiumOrders {

    private static final String SQL = """
            SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
            FROM {{schema}}.ShopOrderLines AS ol, {{schema}}.ShopProducts AS p
            WHERE p.ProductId = ol.ProductId
            GROUP BY ol.CompanyId, ol.OrderId
            HAVING MIN(p.UnitPrice) >= 100
            """;

    public static Query findPremiumOrders(EntityManager em) {
        return em.createNativeQuery(SQL);
    }

    public static Query FindPremiumOrders(EntityManager em) {
        return findPremiumOrders(em);
    }
}
```

FILE: FindPremiumOrders.sql | SqlQuery
```sql
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
FROM {{schema}}.ShopOrderLines AS ol, {{schema}}.ShopProducts AS p
WHERE p.ProductId = ol.ProductId
GROUP BY ol.CompanyId, ol.OrderId
HAVING MIN(p.UnitPrice) >= 100
```

FILE: FindProductsWithVaryingPrices.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/**
 * FindProductsWithVaryingPrices.
 * Each row is (ProductId, ProductName).
 */
public class FindProductsWithVaryingPrices {

    private static final String JPQL =
            "SELECT p.productId, p.productName "
            + "FROM ShopProduct p, ShopOrderLine ol "
            + "WHERE ol.productId = p.productId "
            + "GROUP BY p.productId, p.productName "
            + "HAVING COUNT(DISTINCT ol.unitPrice) > 1";

    public static Query findProductsWithVaryingPrices(EntityManager em) {
        return em.createQuery(JPQL);
    }

    public static Query FindProductsWithVaryingPrices(EntityManager em) {
        return findProductsWithVaryingPrices(em);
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

/**
 * FindLineVolumes.
 * Each row is (LineNumber, Volume). The nested CASE of the source is written as one
 * searched CASE, which is the same test in the same order.
 */
public class FindLineVolumes {

    private static final String JPQL =
            "SELECT ol.lineNumber, "
            + "CASE WHEN ol.quantity > 10 THEN 'bulk' "
            + "WHEN ol.quantity > 5 THEN 'several' "
            + "ELSE 'single' END "
            + "FROM ShopOrderLine ol";

    public static Query findLineVolumes(EntityManager em) {
        return em.createQuery(JPQL);
    }

    public static Query FindLineVolumes(EntityManager em) {
        return findLineVolumes(em);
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

/**
 * FindCustomerLabels: the T-SQL of the source is sent unchanged, because the label
 * depends on T-SQL specifics (LEN, string +, the CASE on Notes).
 * Each row is (CustomerId, Label).
 */
public class FindCustomerLabels {

    private static final String SQL = """
            SELECT c.CustomerId AS CustomerId,
                   CASE WHEN c.Notes IS NULL THEN c.Name
                        ELSE c.Name + ' (' + CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END + ')'
                   END AS Label
            FROM {{schema}}.ShopCustomers AS c
            """;

    public static Query findCustomerLabels(EntityManager em) {
        return em.createNativeQuery(SQL);
    }

    public static Query FindCustomerLabels(EntityManager em) {
        return findCustomerLabels(em);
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

/**
 * FindCarriers: returns the ShopCarrier entities; the caller reads their properties.
 */
public class FindCarriers {

    private static final String JPQL = "SELECT c FROM ShopCarrier c";

    public static TypedQuery<ShopCarrier> findCarriers(EntityManager em) {
        return em.createQuery(JPQL, ShopCarrier.class);
    }

    public static TypedQuery<ShopCarrier> FindCarriers(EntityManager em) {
        return findCarriers(em);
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

/**
 * FindCustomerLines.
 * Each row is (CustomerName, Description).
 */
public class FindCustomerLines {

    private static final String JPQL =
            "SELECT c.name, ol.description "
            + "FROM ShopOrder o, ShopOrderLine ol, ShopCustomer c "
            + "WHERE ol.companyId = o.companyId "
            + "AND ol.orderId = o.orderId "
            + "AND c.customerId = o.customerId "
            + "AND ol.quantity > 8";

    public static Query findCustomerLines(EntityManager em) {
        return em.createQuery(JPQL);
    }

    public static Query FindCustomerLines(EntityManager em) {
        return findCustomerLines(em);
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

/**
 * FindTopOrders: the T-SQL of the source is sent unchanged, ordering is part of the
 * comparison. Each row is (CompanyId, OrderId, Value).
 */
public class FindTopOrders {

    private static final String SQL = """
            SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Value
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.CompanyId, ol.OrderId
            ORDER BY Value DESC
            """;

    public static Query findTopOrders(EntityManager em) {
        return em.createNativeQuery(SQL);
    }

    public static Query FindTopOrders(EntityManager em) {
        return findTopOrders(em);
    }
}
```

FILE: FindTopOrders.sql | SqlQuery
```sql
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Value
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.CompanyId, ol.OrderId
ORDER BY Value DESC
```

FILE: FindLineAllocations.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/**
 * FindLineAllocations: the T-SQL of the source is sent unchanged, in particular the
 * outer join whose ON clause also tests the product flag.
 * Each row is (LineNumber, ProductName, AllocationId).
 */
public class FindLineAllocations {

    private static final String SQL = """
            SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId
            FROM {{schema}}.ShopOrderLines AS ol
            INNER JOIN {{schema}}.ShopProducts AS p ON p.ProductId = ol.ProductId
            LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a
                ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = 0
            """;

    public static Query findLineAllocations(EntityManager em) {
        return em.createNativeQuery(SQL);
    }

    public static Query FindLineAllocations(EntityManager em) {
        return findLineAllocations(em);
    }
}
```

FILE: FindLineAllocations.sql | SqlQuery
```sql
SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId
FROM {{schema}}.ShopOrderLines AS ol
INNER JOIN {{schema}}.ShopProducts AS p ON p.ProductId = ol.ProductId
LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a
    ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = 0
```

REPORT:

```json
{
  "model": "Qwen - a large language model of Alibaba's Qwen family (no exact version identifier was given to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Property names: the C# PascalCase properties became camelCase Java fields, while the getter/setter pairs keep the input spelling when read back through JavaBeans (getCustomerId(), getCarrierId(), getCode(), getName(), getIsCancelled(), getIsDiscontinued(), ...). Because every @Id sits on a field, Jakarta Persistence uses FIELD access, so EclipseLink does not depend on the getter names.",
    "Composite keys are mapped with @IdClass. Since the answer allows only one public class per file, the three key classes were given files of their own: ShopOrderId, ShopOrderLineId, ShopOrderLineAllocationId (role JavaEntity, plain classes, no annotations). Their fields carry exactly the names of the entity's @Id fields.",
    "Column types: INT -> int, BIT -> boolean, DECIMAL(18,4) -> BigDecimal, NVARCHAR/VARCHAR/CHAR -> String, DATETIME2(3) -> java.util.Date with @Temporal(TIMESTAMP). PlacedAt is not returned by any query, so that choice cannot change any row; java.util.Date was preferred over java.time to avoid any converter risk at persistence-unit build time.",
    "ShopCustomer.CustomerId is the only IDENTITY column, so only it carries @GeneratedValue(IDENTITY); no table is created or altered.",
    "No associations (@OneToMany etc.) are mapped: the source has no navigation properties and every join is expressed inside a query.",
    "{{schema}} is written literally in every @Table name and in every SQL text, without extra quoting or a separate schema attribute; identifier quoting was left to the platform.",
    "Code CHAR(5) is mapped as String and is not trimmed, so the padded value the T-SQL returns is what the entity carries.",
    "Query method names: the caller's expected spelling was not stated, so each query class exposes the query twice - once in camelCase (findCarriers) and once with the input's exact spelling (FindCarriers) - the second one delegating to the first. Both take only the EntityManager.",
    "FindCarriers is a JPQL entity query (TypedQuery<ShopCarrier>); entity names are the simple class names, as no @Entity(name=...) is set.",
    "JPQL was used where the translation is exact and the result types are unchanged: FindProductsWithVaryingPrices, FindLineVolumes, FindCustomerLines, FindCarriers. Joins there are written in the classic FROM-list plus WHERE form, which is the plainest JPQL and produces the same inner joins.",
    "Native SQL (em.createNativeQuery) was used where a JPQL translation would not be verbatim: FindProductsWithCheapLines and FindPremiumOrders (COUNT(*) would come back as Long instead of the int of the source), FindCustomerLabels (LEN, the T-SQL + concatenation and its NULL handling), FindTopOrders (ORDER BY on an aggregate alias, order is compared), FindLineAllocations (outer join whose ON clause also tests p.IsDiscontinued, and a boolean literal on a BIT column). Their SQL texts are the source statements unchanged.",
    "It is assumed that EclipseLink returns one Object[] per row for a multi-column native SQL query executed without a result class, which is what the caller expects for the projections.",
    "No ORDER BY was added anywhere: only FindTopOrders has one in the source, and the other result sets are compared without regard to order.",
    "The JPQL searched CASE in FindLineVolumes is the flattened form of the nested CASE of the source; the tests are applied in the same order, so the Volume value is the same for every Quantity.",
    "No search, no tool and no external context was used: the whole translation was written from the task message alone."
  ]
}
```