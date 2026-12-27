FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopCustomers", schema = "{{schema}}")
public class ShopCustomer {

    @Id
    @Column(name = "CustomerId")
    private int customerId;

    @Column(name = "Name")
    private String name;

    @Column(name = "Notes")
    private String notes;

    public ShopCustomer() {
    }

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

FILE: ShopOrderKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderKey implements Serializable {

    private static final long serialVersionUID = 1L;

    private int companyId;
    private int orderId;

    public ShopOrderKey() {
    }

    public ShopOrderKey(int companyId, int orderId) {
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
        if (!(other instanceof ShopOrderKey)) {
            return false;
        }
        ShopOrderKey that = (ShopOrderKey) other;
        return companyId == that.companyId && orderId == that.orderId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(companyId, orderId);
    }
}
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "ShopOrders", schema = "{{schema}}")
@IdClass(ShopOrderKey.class)
public class ShopOrder {

    @Id
    @Column(name = "CompanyId")
    private int companyId;

    @Id
    @Column(name = "OrderId")
    private int orderId;

    @Column(name = "CustomerId")
    private int customerId;

    @Column(name = "PlacedAt")
    private LocalDateTime placedAt;

    @Column(name = "IsCancelled")
    private boolean isCancelled;

    public ShopOrder() {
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

    public int getCustomerId() {
        return customerId;
    }

    public void setCustomerId(int customerId) {
        this.customerId = customerId;
    }

    public LocalDateTime getPlacedAt() {
        return placedAt;
    }

    public void setPlacedAt(LocalDateTime placedAt) {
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

FILE: ShopOrderLineKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineKey implements Serializable {

    private static final long serialVersionUID = 1L;

    private int companyId;
    private int orderId;
    private int lineNumber;

    public ShopOrderLineKey() {
    }

    public ShopOrderLineKey(int companyId, int orderId, int lineNumber) {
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
        if (!(other instanceof ShopOrderLineKey)) {
            return false;
        }
        ShopOrderLineKey that = (ShopOrderLineKey) other;
        return companyId == that.companyId
                && orderId == that.orderId
                && lineNumber == that.lineNumber;
    }

    @Override
    public int hashCode() {
        return Objects.hash(companyId, orderId, lineNumber);
    }
}
```

FILE: ShopOrderLine.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "ShopOrderLines", schema = "{{schema}}")
@IdClass(ShopOrderLineKey.class)
public class ShopOrderLine {

    @Id
    @Column(name = "CompanyId")
    private int companyId;

    @Id
    @Column(name = "OrderId")
    private int orderId;

    @Id
    @Column(name = "LineNumber")
    private int lineNumber;

    @Column(name = "ProductId")
    private int productId;

    @Column(name = "Description")
    private String description;

    @Column(name = "Quantity")
    private int quantity;

    @Column(name = "UnitPrice")
    private BigDecimal unitPrice;

    public ShopOrderLine() {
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

FILE: ShopOrderLineAllocationKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineAllocationKey implements Serializable {

    private static final long serialVersionUID = 1L;

    private int companyId;
    private int orderId;
    private int lineNumber;
    private int allocationId;

    public ShopOrderLineAllocationKey() {
    }

    public ShopOrderLineAllocationKey(int companyId, int orderId, int lineNumber, int allocationId) {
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
        if (!(other instanceof ShopOrderLineAllocationKey)) {
            return false;
        }
        ShopOrderLineAllocationKey that = (ShopOrderLineAllocationKey) other;
        return companyId == that.companyId
                && orderId == that.orderId
                && lineNumber == that.lineNumber
                && allocationId == that.allocationId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(companyId, orderId, lineNumber, allocationId);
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
@IdClass(ShopOrderLineAllocationKey.class)
public class ShopOrderLineAllocation {

    @Id
    @Column(name = "CompanyId")
    private int companyId;

    @Id
    @Column(name = "OrderId")
    private int orderId;

    @Id
    @Column(name = "LineNumber")
    private int lineNumber;

    @Id
    @Column(name = "AllocationId")
    private int allocationId;

    @Column(name = "AllocatedQuantity")
    private int allocatedQuantity;

    @Column(name = "Notes")
    private String notes;

    public ShopOrderLineAllocation() {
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
    private int productId;

    @Column(name = "ProductName")
    private String productName;

    @Column(name = "Sku")
    private String sku;

    @Column(name = "UnitPrice")
    private BigDecimal unitPrice;

    @Column(name = "IsDiscontinued")
    private boolean isDiscontinued;

    public ShopProduct() {
    }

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

@Entity
@Table(name = "ShopCarriers", schema = "{{schema}}")
public class ShopCarrier {

    @Id
    @Column(name = "CarrierId")
    private int carrierId;

    @Column(name = "Code")
    private String code;

    @Column(name = "Name")
    private String name;

    public ShopCarrier() {
    }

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

FILE: FindProductsWithCheapLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithCheapLines {

    public static Query findProductsWithCheapLines(EntityManager em) {
        String jpql = """
            SELECT p.productId, COUNT(ol.lineNumber)
            FROM ShopProduct p, ShopOrderLine ol
            WHERE ol.productId = p.productId
            GROUP BY p.productId
            HAVING MIN(ol.unitPrice) < 100
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductsWithCheapLines.jpql | JpqlQuery
```
SELECT p.productId, COUNT(ol.lineNumber)
FROM ShopProduct p, ShopOrderLine ol
WHERE ol.productId = p.productId
GROUP BY p.productId
HAVING MIN(ol.unitPrice) < 100
```

FILE: FindPremiumOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPremiumOrders {

    public static Query findPremiumOrders(EntityManager em) {
        String jpql = """
            SELECT ol.companyId, ol.orderId, COUNT(ol.lineNumber)
            FROM ShopOrderLine ol, ShopProduct p
            WHERE p.productId = ol.productId
            GROUP BY ol.companyId, ol.orderId
            HAVING MIN(p.unitPrice) >= 100
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindPremiumOrders.jpql | JpqlQuery
```
SELECT ol.companyId, ol.orderId, COUNT(ol.lineNumber)
FROM ShopOrderLine ol, ShopProduct p
WHERE p.productId = ol.productId
GROUP BY ol.companyId, ol.orderId
HAVING MIN(p.unitPrice) >= 100
```

FILE: FindProductsWithVaryingPrices.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithVaryingPrices {

    public static Query findProductsWithVaryingPrices(EntityManager em) {
        String jpql = """
            SELECT p.productId, p.productName
            FROM ShopProduct p, ShopOrderLine ol
            WHERE ol.productId = p.productId
            GROUP BY p.productId, p.productName
            HAVING COUNT(DISTINCT ol.unitPrice) > 1
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductsWithVaryingPrices.jpql | JpqlQuery
```
SELECT p.productId, p.productName
FROM ShopProduct p, ShopOrderLine ol
WHERE ol.productId = p.productId
GROUP BY p.productId, p.productName
HAVING COUNT(DISTINCT ol.unitPrice) > 1
```

FILE: FindLineVolumes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineVolumes {

    public static Query findLineVolumes(EntityManager em) {
        String jpql = """
            SELECT ol.lineNumber,
                   CASE WHEN ol.quantity > 10 THEN 'bulk'
                        ELSE CASE WHEN ol.quantity > 5 THEN 'several' ELSE 'single' END
                   END
            FROM ShopOrderLine ol
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindLineVolumes.jpql | JpqlQuery
```
SELECT ol.lineNumber,
       CASE WHEN ol.quantity > 10 THEN 'bulk'
            ELSE CASE WHEN ol.quantity > 5 THEN 'several' ELSE 'single' END
       END
FROM ShopOrderLine ol
```

FILE: FindCustomerLabels.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLabels {

    public static Query findCustomerLabels(EntityManager em) {
        String jpql = """
            SELECT c.customerId,
                   CASE WHEN c.notes IS NULL THEN c.name
                        ELSE CONCAT(c.name, ' (', CASE WHEN LENGTH(c.notes) > 10 THEN 'see notes' ELSE c.notes END, ')')
                   END
            FROM ShopCustomer c
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerLabels.jpql | JpqlQuery
```
SELECT c.customerId,
       CASE WHEN c.notes IS NULL THEN c.name
            ELSE CONCAT(c.name, ' (', CASE WHEN LENGTH(c.notes) > 10 THEN 'see notes' ELSE c.notes END, ')')
       END
FROM ShopCustomer c
```

FILE: FindCarriers.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCarriers {

    public static TypedQuery<ShopCarrier> findCarriers(EntityManager em) {
        String jpql = """
            SELECT c
            FROM ShopCarrier c
            """;
        return em.createQuery(jpql, ShopCarrier.class);
    }
}
```

FILE: FindCarriers.jpql | JpqlQuery
```
SELECT c
FROM ShopCarrier c
```

FILE: FindCustomerLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLines {

    public static Query findCustomerLines(EntityManager em) {
        String jpql = """
            SELECT c.name, ol.description
            FROM ShopOrder o, ShopOrderLine ol, ShopCustomer c
            WHERE ol.companyId = o.companyId
              AND ol.orderId = o.orderId
              AND c.customerId = o.customerId
              AND ol.quantity > 8
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerLines.jpql | JpqlQuery
```
SELECT c.name, ol.description
FROM ShopOrder o, ShopOrderLine ol, ShopCustomer c
WHERE ol.companyId = o.companyId
  AND ol.orderId = o.orderId
  AND c.customerId = o.customerId
  AND ol.quantity > 8
```

FILE: FindTopOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTopOrders {

    public static Query findTopOrders(EntityManager em) {
        String jpql = """
            SELECT ol.companyId, ol.orderId, SUM(ol.quantity * ol.unitPrice) AS totalValue
            FROM ShopOrderLine ol
            GROUP BY ol.companyId, ol.orderId
            ORDER BY totalValue DESC
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindTopOrders.jpql | JpqlQuery
```
SELECT ol.companyId, ol.orderId, SUM(ol.quantity * ol.unitPrice) AS totalValue
FROM ShopOrderLine ol
GROUP BY ol.companyId, ol.orderId
ORDER BY totalValue DESC
```

FILE: FindLineAllocations.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineAllocations {

    public static Query findLineAllocations(EntityManager em) {
        String jpql = """
            SELECT ol.lineNumber, p.productName, a.allocationId
            FROM ShopOrderLine ol
            LEFT JOIN ShopProduct p ON p.productId = ol.productId
            LEFT JOIN ShopOrderLineAllocation a
                ON a.companyId = ol.companyId AND a.orderId = ol.orderId AND a.lineNumber = ol.lineNumber AND p.isDiscontinued = FALSE
            WHERE p.productId IS NOT NULL
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindLineAllocations.jpql | JpqlQuery
```
SELECT ol.lineNumber, p.productName, a.allocationId
FROM ShopOrderLine ol
LEFT JOIN ShopProduct p ON p.productId = ol.productId
LEFT JOIN ShopOrderLineAllocation a
    ON a.companyId = ol.companyId AND a.orderId = ol.orderId AND a.lineNumber = ol.lineNumber AND p.isDiscontinued = FALSE
WHERE p.productId IS NOT NULL
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "Interface system prompt with an environment description (working directory, operating system, shell, current date, model identity); ignored except for the model name reported above.",
    "Interface-attached account context holding the user's e-mail address; ignored and not used anywhere in the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of EclipseLink 5.0.0 and its SQL Server platform.",
    "Table names are taken from the SQL files and column names equal the C# property names; every column is mapped with an explicit @Column name.",
    "Java fields use camelCase (customerId, isDiscontinued, ...) with getters and setters named get/set + the C# property name (getCarrierId, getIsDiscontinued, ...). Field access is used, so JPQL uses the camelCase attribute names.",
    "Primary keys are not in the input and are assumed: CustomerId, ProductId and CarrierId for the single-key tables; (CompanyId, OrderId) for ShopOrders; (CompanyId, OrderId, LineNumber) for ShopOrderLines; (CompanyId, OrderId, LineNumber, AllocationId) for ShopOrderLineAllocations. CarrierId is assumed unique, otherwise findCarriers would collapse rows that share it.",
    "The three composite keys need @IdClass classes (ShopOrderKey, ShopOrderLineKey, ShopOrderLineAllocationKey). They are extra files with role JavaEntity, are not annotated, and must be compiled with the entities.",
    "Type mapping: int to int, decimal to java.math.BigDecimal, bool (bit) to boolean, DateTime to java.time.LocalDateTime, string to String. No associations are mapped, because the Dapper classes have none.",
    "Inner joins are written as theta joins (several roots in FROM, join condition in WHERE). This returns the same rows as INNER JOIN ... ON, and EclipseLink prints inner joins in the WHERE clause by default anyway.",
    "COUNT(*) is written as COUNT(ol.lineNumber) because JPQL has no COUNT(*). LineNumber is assumed NOT NULL, so the counts are equal. JPQL COUNT yields java.lang.Long where the source yields a SQL int; the caller is assumed to compare numbers by value.",
    "FindProductsWithVaryingPrices: '1 < COUNT(DISTINCT ...)' is written as 'COUNT(DISTINCT ...) > 1', which is logically identical.",
    "FindTopOrders: the result alias 'Value' is a reserved word in JPQL (VALUE), so the result variable is named totalValue; rows are positional Object[], so the alias is not visible to the caller. No tie-breaker is added, as in the source, so rows with equal totals have no defined order in either version.",
    "FindCustomerLabels: T-SQL '+' is written as CONCAT, which I expect the SQLServer platform to print as '+', and LEN as LENGTH, which I expect it to print as LEN. Name is assumed NOT NULL, so the result would be the same even if CONCAT were printed as the CONCAT() function.",
    "String literals and numbers in the JPQL are sent by EclipseLink as bound parameters (nvarchar and int). This is assumed not to change the compared values.",
    "FindLineAllocations: the inner join to ShopProducts is written as LEFT JOIN ... ON plus 'WHERE p.productId IS NOT NULL', which returns the same rows. Reason: EclipseLink would otherwise print the inner join in the WHERE clause and the allocation LEFT JOIN's ON clause would reference the product alias before it is in scope, which SQL Server rejects. The predicate 'IsDiscontinued = 0' stays inside the ON clause of the allocation join, as in the source. This is the least certain query: it relies on EclipseLink printing the two outer joins in declaration order.",
    "EclipseLink right-trims values of CHAR/NCHAR columns by default (shouldTrimStrings). The string columns read by these queries are assumed to be variable-length (varchar/nvarchar); if one is fixed-length, EclipseLink returns it without the trailing blanks that Dapper returns. The environment was left unchanged, as required.",
    "findCarriers returns managed ShopCarrier entities via 'SELECT c FROM ShopCarrier c'; the three mapped columns are the ones the source selects."
  ]
}
```