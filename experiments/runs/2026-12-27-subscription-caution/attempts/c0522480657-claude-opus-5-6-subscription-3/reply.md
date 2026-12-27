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

FILE: ShopOrderId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

/** Primary key class of ShopOrder. */
public class ShopOrderId implements Serializable {

    private static final long serialVersionUID = 1L;

    private Integer companyId;
    private Integer orderId;

    public ShopOrderId() {
    }

    public ShopOrderId(Integer companyId, Integer orderId) {
        this.companyId = companyId;
        this.orderId = orderId;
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
        return Objects.equals(companyId, that.companyId)
            && Objects.equals(orderId, that.orderId);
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

FILE: ShopOrderLineId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

/** Primary key class of ShopOrderLine. */
public class ShopOrderLineId implements Serializable {

    private static final long serialVersionUID = 1L;

    private Integer companyId;
    private Integer orderId;
    private Integer lineNumber;

    public ShopOrderLineId() {
    }

    public ShopOrderLineId(Integer companyId, Integer orderId, Integer lineNumber) {
        this.companyId = companyId;
        this.orderId = orderId;
        this.lineNumber = lineNumber;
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
        return Objects.equals(companyId, that.companyId)
            && Objects.equals(orderId, that.orderId)
            && Objects.equals(lineNumber, that.lineNumber);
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

FILE: ShopOrderLineAllocationId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

/** Primary key class of ShopOrderLineAllocation. */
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
        if (this == other) {
            return true;
        }
        if (!(other instanceof ShopOrderLineAllocationId)) {
            return false;
        }
        ShopOrderLineAllocationId that = (ShopOrderLineAllocationId) other;
        return Objects.equals(companyId, that.companyId)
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

FILE: ShopCarrierCodeConverter.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

/**
 * Restores the blank padding of the CHAR(5) column ShopCarriers.Code.
 * EclipseLink strips trailing blanks from CHAR values when it reads them, while
 * the source returns the value as stored, always 5 characters long. A value that
 * arrives with its padding intact passes through unchanged.
 */
@Converter
public class ShopCarrierCodeConverter implements AttributeConverter<String, String> {

    private static final int COLUMN_LENGTH = 5;

    @Override
    public String convertToDatabaseColumn(String attribute) {
        return attribute;
    }

    @Override
    public String convertToEntityAttribute(String dbData) {
        if (dbData == null || dbData.length() >= COLUMN_LENGTH) {
            return dbData;
        }
        StringBuilder padded = new StringBuilder(COLUMN_LENGTH);
        padded.append(dbData);
        while (padded.length() < COLUMN_LENGTH) {
            padded.append(' ');
        }
        return padded.toString();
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
    private Integer carrierId;

    // CHAR(5): the converter keeps the trailing blanks the source query returns.
    @Column(name = "Code", nullable = false, length = 5)
    @Convert(converter = ShopCarrierCodeConverter.class)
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

    // COUNT(ol.lineNumber) equals COUNT(*): the column is NOT NULL and the join is an inner join.
    private static final String JPQL = """
        SELECT p.productId, COUNT(ol.lineNumber)
        FROM ShopProduct p, ShopOrderLine ol
        WHERE ol.productId = p.productId
        GROUP BY p.productId
        HAVING MIN(ol.unitPrice) < 100""";

    public static Query findProductsWithCheapLines(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindProductsWithCheapLines.jpql | JpqlQuery
```jpql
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

    // COUNT(ol.lineNumber) equals COUNT(*): the column is NOT NULL and the join is an inner join.
    private static final String JPQL = """
        SELECT ol.companyId, ol.orderId, COUNT(ol.lineNumber)
        FROM ShopOrderLine ol, ShopProduct p
        WHERE p.productId = ol.productId
        GROUP BY ol.companyId, ol.orderId
        HAVING MIN(p.unitPrice) >= 100""";

    public static Query findPremiumOrders(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindPremiumOrders.jpql | JpqlQuery
```jpql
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

    private static final String JPQL = """
        SELECT p.productId, p.productName
        FROM ShopProduct p, ShopOrderLine ol
        WHERE ol.productId = p.productId
        GROUP BY p.productId, p.productName
        HAVING COUNT(DISTINCT ol.unitPrice) > 1""";

    public static Query findProductsWithVaryingPrices(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindProductsWithVaryingPrices.jpql | JpqlQuery
```jpql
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

    // The nested CASE of the source is flattened into one CASE. Its conditions exclude
    // each other, so the result does not depend on the order in which they are written out.
    private static final String JPQL = """
        SELECT ol.lineNumber,
               CASE WHEN ol.quantity > 10 THEN 'bulk'
                    WHEN ol.quantity > 5 AND ol.quantity <= 10 THEN 'several'
                    ELSE 'single'
               END
        FROM ShopOrderLine ol""";

    public static Query findLineVolumes(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindLineVolumes.jpql | JpqlQuery
```jpql
SELECT ol.lineNumber,
       CASE WHEN ol.quantity > 10 THEN 'bulk'
            WHEN ol.quantity > 5 AND ol.quantity <= 10 THEN 'several'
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

    // The nested CASE of the source is flattened into one CASE whose conditions exclude each
    // other (LEN of NULL is NULL, so the second one is never true where the first one is).
    // LEN is called by name, because its result leaves trailing blanks out of the count.
    private static final String JPQL = """
        SELECT c.customerId,
               CASE WHEN c.notes IS NULL THEN c.name
                    WHEN FUNCTION('LEN', c.notes) > 10 THEN CONCAT(c.name, ' (see notes)')
                    ELSE CONCAT(c.name, ' (', c.notes, ')')
               END
        FROM ShopCustomer c""";

    public static Query findCustomerLabels(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindCustomerLabels.jpql | JpqlQuery
```jpql
SELECT c.customerId,
       CASE WHEN c.notes IS NULL THEN c.name
            WHEN FUNCTION('LEN', c.notes) > 10 THEN CONCAT(c.name, ' (see notes)')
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

    private static final String JPQL = """
        SELECT c
        FROM ShopCarrier c""";

    public static TypedQuery<ShopCarrier> findCarriers(EntityManager em) {
        return em.createQuery(JPQL, ShopCarrier.class);
    }
}
```

FILE: FindCarriers.jpql | JpqlQuery
```jpql
SELECT c
FROM ShopCarrier c
```

FILE: FindCustomerLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLines {

    private static final String JPQL = """
        SELECT c.name, ol.description
        FROM ShopOrder o, ShopOrderLine ol, ShopCustomer c
        WHERE ol.companyId = o.companyId
          AND ol.orderId = o.orderId
          AND c.customerId = o.customerId
          AND ol.quantity > 8""";

    public static Query findCustomerLines(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindCustomerLines.jpql | JpqlQuery
```jpql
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

    // VALUE is a reserved word of JPQL, hence the alias orderValue. The decimal factor stands
    // first; the product, its precision and its scale are the same in either order.
    private static final String JPQL = """
        SELECT ol.companyId, ol.orderId, SUM(ol.unitPrice * ol.quantity) AS orderValue
        FROM ShopOrderLine ol
        GROUP BY ol.companyId, ol.orderId
        ORDER BY orderValue DESC""";

    public static Query findTopOrders(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindTopOrders.jpql | JpqlQuery
```jpql
SELECT ol.companyId, ol.orderId, SUM(ol.unitPrice * ol.quantity) AS orderValue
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

    // Native SQL: the ON condition of the outer join refers to a third table (p.IsDiscontinued).
    // The statement keeps that condition in the ON clause, whatever SQL EclipseLink would
    // generate for such a join in JPQL.
    private static final String SQL = """
        SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId
        FROM {{schema}}.ShopOrderLines AS ol
        INNER JOIN {{schema}}.ShopProducts AS p ON p.ProductId = ol.ProductId
        LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a
            ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = 0""";

    public static Query findLineAllocations(EntityManager em) {
        return em.createNativeQuery(SQL);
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A context block added by the interface with the user's account e-mail address; ignored and not used in the translation.",
    "A system prompt of the interface: agent identity (Claude Agent SDK), a description of the local environment (working directory, platform, shell, date), handling rules for downloaded files, and a note on writing speed and time estimates; none of it was used in the translation."
  ],
  "assumptions": [
    "findTopOrders: the source orders by Value alone, so the order of orders with an equal Value is undefined in the source as well. The translation keeps that ordering and adds no tie-breaker. If the data holds two orders with the same Value, those rows may come back in a different relative order than in the source run; the set of rows and their values stay the same.",
    "Form of the answer: the three @IdClass key classes and the @Converter class ShopCarrierCodeConverter have no role of their own in the list of roles, so they are delivered as JavaEntity files. findCarriers needs the converter to be registered with the persistence unit, as the message states for classes marked @Converter; without it, Code could come back without the trailing blanks of its CHAR(5) value."
  ]
}
```