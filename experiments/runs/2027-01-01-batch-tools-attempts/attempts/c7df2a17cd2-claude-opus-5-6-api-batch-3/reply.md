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

FILE: ShopOrderId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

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
        return other instanceof ShopOrderId that
            && companyId == that.companyId
            && orderId == that.orderId;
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
@IdClass(ShopOrderId.class)
@Table(name = "ShopOrders", schema = "{{schema}}")
public class ShopOrder {
    @Id
    @Column(name = "CompanyId", nullable = false)
    private int companyId;

    @Id
    @Column(name = "OrderId", nullable = false)
    private int orderId;

    @Column(name = "CustomerId", nullable = false)
    private int customerId;

    @Column(name = "PlacedAt", nullable = false)
    private LocalDateTime placedAt;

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

FILE: ShopOrderLineId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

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
        return other instanceof ShopOrderLineId that
            && companyId == that.companyId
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
@IdClass(ShopOrderLineId.class)
@Table(name = "ShopOrderLines", schema = "{{schema}}")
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

    public ShopOrderLineAllocationId(Integer companyId, Integer orderId, Integer lineNumber, Integer allocationId) {
        this.companyId = companyId;
        this.orderId = orderId;
        this.lineNumber = lineNumber;
        this.allocationId = allocationId;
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
        return other instanceof ShopOrderLineAllocationId that
            && Objects.equals(companyId, that.companyId)
            && Objects.equals(orderId, that.orderId)
            && Objects.equals(lineNumber, that.lineNumber)
            && Objects.equals(allocationId, that.allocationId);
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

/**
 * The numeric fields are wrappers, not primitives: EclipseLink turns the NULL of an outer join
 * into 0 when the selected field is a primitive.
 */
@Entity
@IdClass(ShopOrderLineAllocationId.class)
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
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

FILE: CarrierCodeConverter.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

/**
 * EclipseLink trims the trailing blanks of CHAR columns when it reads them.
 * ShopCarriers.Code is CHAR(5), so its value always has five characters; this restores them.
 */
@Converter
public class CarrierCodeConverter implements AttributeConverter<String, String> {
    private static final int LENGTH = 5;

    @Override
    public String convertToDatabaseColumn(String attribute) {
        return attribute;
    }

    @Override
    public String convertToEntityAttribute(String dbData) {
        if (dbData == null || dbData.length() >= LENGTH) {
            return dbData;
        }
        return dbData + " ".repeat(LENGTH - dbData.length());
    }
}
```

FILE: ShopCarrier.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopCarriers", schema = "{{schema}}")
public class ShopCarrier {
    @Id
    @Column(name = "CarrierId", nullable = false)
    private int carrierId;

    @Convert(converter = CarrierCodeConverter.class)
    @Column(name = "Code", nullable = false, length = 5, columnDefinition = "CHAR(5)")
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

FILE: FindProductsWithCheapLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithCheapLines {
    // ShopOrderLine stands first: EclipseLink resolves the aggregate of HAVING against the first entity of FROM.
    public static Query findProductsWithCheapLines(EntityManager em) {
        String jpql = """
            SELECT p.productId, COUNT(ol.lineNumber)
            FROM ShopOrderLine ol
            JOIN ShopProduct p ON p.productId = ol.productId
            GROUP BY p.productId
            HAVING MIN(ol.unitPrice) < 100
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductsWithCheapLines.jpql | JpqlQuery
```sql
SELECT p.productId, COUNT(ol.lineNumber)
FROM ShopOrderLine ol
JOIN ShopProduct p ON p.productId = ol.productId
GROUP BY p.productId
HAVING MIN(ol.unitPrice) < 100
```

FILE: FindPremiumOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPremiumOrders {
    // ShopProduct stands first: EclipseLink resolves the aggregate of HAVING against the first entity of FROM.
    public static Query findPremiumOrders(EntityManager em) {
        String jpql = """
            SELECT ol.companyId, ol.orderId, COUNT(ol.lineNumber)
            FROM ShopProduct p, ShopOrderLine ol
            WHERE p.productId = ol.productId
            GROUP BY ol.companyId, ol.orderId
            HAVING MIN(p.unitPrice) >= 100
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindPremiumOrders.jpql | JpqlQuery
```sql
SELECT ol.companyId, ol.orderId, COUNT(ol.lineNumber)
FROM ShopProduct p, ShopOrderLine ol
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
    // ShopOrderLine stands first: EclipseLink resolves the aggregate of HAVING against the first entity of FROM.
    public static Query findProductsWithVaryingPrices(EntityManager em) {
        String jpql = """
            SELECT p.productId, p.productName
            FROM ShopOrderLine ol
            JOIN ShopProduct p ON p.productId = ol.productId
            GROUP BY p.productId, p.productName
            HAVING 1 < COUNT(DISTINCT ol.unitPrice)
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductsWithVaryingPrices.jpql | JpqlQuery
```sql
SELECT p.productId, p.productName
FROM ShopOrderLine ol
JOIN ShopProduct p ON p.productId = ol.productId
GROUP BY p.productId, p.productName
HAVING 1 < COUNT(DISTINCT ol.unitPrice)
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
                        WHEN ol.quantity > 5 THEN 'several'
                        ELSE 'single'
                   END
            FROM ShopOrderLine ol
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindLineVolumes.jpql | JpqlQuery
```sql
SELECT ol.lineNumber,
       CASE WHEN ol.quantity > 10 THEN 'bulk'
            WHEN ol.quantity > 5 THEN 'several'
            ELSE 'single'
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
                        WHEN LENGTH(c.notes) > 10 THEN CONCAT(c.name, ' (see notes)')
                        ELSE CONCAT(c.name, ' (', c.notes, ')')
                   END
            FROM ShopCustomer c
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerLabels.jpql | JpqlQuery
```sql
SELECT c.customerId,
       CASE WHEN c.notes IS NULL THEN c.name
            WHEN LENGTH(c.notes) > 10 THEN CONCAT(c.name, ' (see notes)')
            ELSE CONCAT(c.name, ' (', c.notes, ')')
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
```sql
SELECT c
FROM ShopCarrier c
```

FILE: FindCustomerLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLines {
    // The parentheses are needed: the parser rejects an ON condition with AND that is followed by another JOIN.
    public static Query findCustomerLines(EntityManager em) {
        String jpql = """
            SELECT c.name, ol.description
            FROM ShopOrder o
            JOIN ShopOrderLine ol ON (ol.companyId = o.companyId AND ol.orderId = o.orderId)
            JOIN ShopCustomer c ON c.customerId = o.customerId
            WHERE ol.quantity > 8
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerLines.jpql | JpqlQuery
```sql
SELECT c.name, ol.description
FROM ShopOrder o
JOIN ShopOrderLine ol ON (ol.companyId = o.companyId AND ol.orderId = o.orderId)
JOIN ShopCustomer c ON c.customerId = o.customerId
WHERE ol.quantity > 8
```

FILE: FindTopOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTopOrders {
    public static Query findTopOrders(EntityManager em) {
        String jpql = """
            SELECT ol.companyId, ol.orderId, SUM(ol.quantity * ol.unitPrice) AS orderValue
            FROM ShopOrderLine ol
            GROUP BY ol.companyId, ol.orderId
            ORDER BY orderValue DESC
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindTopOrders.jpql | JpqlQuery
```sql
SELECT ol.companyId, ol.orderId, SUM(ol.quantity * ol.unitPrice) AS orderValue
FROM ShopOrderLine ol
GROUP BY ol.companyId, ol.orderId
ORDER BY orderValue DESC
```

FILE: FindLineAllocations.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineAllocations {
    // EclipseLink writes an inner entity join as a comma join behind the outer joins, where the second ON
    // cannot see ShopProducts. LEFT JOIN with IS NOT NULL is the same inner join and keeps the order.
    public static Query findLineAllocations(EntityManager em) {
        String jpql = """
            SELECT ol.lineNumber, p.productName, a.allocationId
            FROM ShopOrderLine ol
            LEFT JOIN ShopProduct p ON p.productId = ol.productId
            LEFT JOIN ShopOrderLineAllocation a
                ON (a.companyId = ol.companyId AND a.orderId = ol.orderId AND a.lineNumber = ol.lineNumber AND p.isDiscontinued = FALSE)
            WHERE p.productId IS NOT NULL
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindLineAllocations.jpql | JpqlQuery
```sql
SELECT ol.lineNumber, p.productName, a.allocationId
FROM ShopOrderLine ol
LEFT JOIN ShopProduct p ON p.productId = ol.productId
LEFT JOIN ShopOrderLineAllocation a
    ON (a.companyId = ol.companyId AND a.orderId = ol.orderId AND a.lineNumber = ol.lineNumber AND p.isDiscontinued = FALSE)
WHERE p.productId IS NOT NULL
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Property and query method names are written in Java's camelCase (CustomerId becomes customerId with getCustomerId/setCustomerId); the query classes and .jpql files keep the PascalCase names of the input.",
    "ShopCustomers.CustomerId is an IDENTITY column, so it is mapped with GenerationType.IDENTITY; all other keys are assigned by the application.",
    "The composite keys need id classes that the input does not have: ShopOrderId, ShopOrderLineId and ShopOrderLineAllocationId.",
    "No associations are mapped, because the input classes hold only scalar foreign key values.",
    "EclipseLink trims trailing blanks of CHAR columns while Dapper returns them, so CarrierCodeConverter pads ShopCarrier.code back to the five characters of CHAR(5).",
    "The numeric fields of ShopOrderLineAllocation are Integer instead of int: with a primitive field findLineAllocations returned other rows than the source, and with Integer it agrees, which fits EclipseLink replacing the NULL of the outer join by 0.",
    "COUNT(*) is written as COUNT(ol.lineNumber); LineNumber is NOT NULL, so the count is the same. It is returned as a Long.",
    "In the three queries with HAVING the entity used by the HAVING aggregate stands first in FROM, because EclipseLink 5.0.0 otherwise generated the aggregate over the UnitPrice column of the wrong table.",
    "In findLineAllocations the inner join to ShopProduct is written as LEFT JOIN plus WHERE p.productId IS NOT NULL, which is equivalent, because EclipseLink otherwise generated SQL whose ON clause could not see ShopProducts.",
    "The nested CASE expressions are flattened into one CASE with the same branches in the same order.",
    "The alias Value of findTopOrders became orderValue, because VALUE is a reserved word of JPQL; rows are read by position.",
    "The order of rows with equal value in findTopOrders is as undefined as in the source query; no tie-breaker was added.",
    "Some calls of the check tool were diagnostic: they held only part of the files or called an unknown SQL function to make the generated SQL visible. The last check held all files of this answer, and all nine queries agreed."
  ]
}
```