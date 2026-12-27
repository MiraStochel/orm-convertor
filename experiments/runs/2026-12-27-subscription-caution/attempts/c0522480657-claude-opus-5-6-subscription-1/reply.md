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
import org.eclipse.persistence.annotations.IdValidation;
import org.eclipse.persistence.annotations.PrimaryKey;

// The key is assigned by the application, so 0 is a legal value of it.
@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
@PrimaryKey(validation = IdValidation.NULL)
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
 * ShopCarriers.Code is CHAR(5): the server always returns five characters, and the
 * source program sees them all. EclipseLink trims the trailing blanks of CHAR columns
 * when it reads them; this converter puts them back.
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
import org.eclipse.persistence.annotations.IdValidation;
import org.eclipse.persistence.annotations.PrimaryKey;

// The key is assigned by the application, so 0 is a legal value of it.
@Entity
@Table(name = "ShopCarriers", schema = "{{schema}}")
@PrimaryKey(validation = IdValidation.NULL)
public class ShopCarrier {

    @Id
    @Column(name = "CarrierId", nullable = false)
    private Integer carrierId;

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

    public static Query findProductsWithCheapLines(EntityManager em) {
        String jpql = """
            SELECT p.productId, COUNT(ol.lineNumber)
            FROM ShopProduct p, ShopOrderLine ol
            WHERE ol.productId = p.productId
            GROUP BY p.productId
            HAVING MIN(ol.unitPrice) < 100""";
        return em.createQuery(jpql);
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

    public static Query findPremiumOrders(EntityManager em) {
        String jpql = """
            SELECT ol.companyId, ol.orderId, COUNT(ol.lineNumber)
            FROM ShopOrderLine ol, ShopProduct p
            WHERE p.productId = ol.productId
            GROUP BY ol.companyId, ol.orderId
            HAVING MIN(p.unitPrice) >= 100""";
        return em.createQuery(jpql);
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

    public static Query findProductsWithVaryingPrices(EntityManager em) {
        String jpql = """
            SELECT p.productId, p.productName
            FROM ShopProduct p, ShopOrderLine ol
            WHERE ol.productId = p.productId
            GROUP BY p.productId, p.productName
            HAVING COUNT(DISTINCT ol.unitPrice) > 1""";
        return em.createQuery(jpql);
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

    public static Query findLineVolumes(EntityManager em) {
        String jpql = """
            SELECT ol.lineNumber,
                   CASE WHEN ol.quantity > 10 THEN 'bulk'
                        WHEN ol.quantity > 5 AND ol.quantity <= 10 THEN 'several'
                        ELSE 'single'
                   END
            FROM ShopOrderLine ol""";
        return em.createQuery(jpql);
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

    public static Query findCustomerLabels(EntityManager em) {
        String jpql = """
            SELECT c.customerId,
                   CASE WHEN c.notes IS NULL THEN c.name
                        WHEN FUNCTION('LEN', c.notes) > 10 THEN CONCAT(c.name, ' (see notes)')
                        ELSE CONCAT(c.name, ' (', c.notes, ')')
                   END
            FROM ShopCustomer c""";
        return em.createQuery(jpql);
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

    public static TypedQuery<ShopCarrier> findCarriers(EntityManager em) {
        String jpql = """
            SELECT c
            FROM ShopCarrier c""";
        return em.createQuery(jpql, ShopCarrier.class);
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

    public static Query findCustomerLines(EntityManager em) {
        String jpql = """
            SELECT c.name, ol.description
            FROM ShopOrder o, ShopOrderLine ol, ShopCustomer c
            WHERE ol.companyId = o.companyId
              AND ol.orderId = o.orderId
              AND c.customerId = o.customerId
              AND ol.quantity > 8""";
        return em.createQuery(jpql);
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

    public static Query findTopOrders(EntityManager em) {
        String jpql = """
            SELECT ol.companyId, ol.orderId, SUM(ol.quantity * ol.unitPrice) AS orderValue
            FROM ShopOrderLine ol
            GROUP BY ol.companyId, ol.orderId
            ORDER BY orderValue DESC""";
        return em.createQuery(jpql);
    }
}
```

FILE: FindTopOrders.jpql | JpqlQuery
```jpql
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

    public static Query findLineAllocations(EntityManager em) {
        String sql = """
            SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId
            FROM {{schema}}.ShopOrderLines AS ol
            INNER JOIN {{schema}}.ShopProducts AS p ON p.ProductId = ol.ProductId
            LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a
                ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = 0""";
        return em.createNativeQuery(sql);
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
    "The interface supplied the user's e-mail address; it was ignored and is not used in the answer.",
    "The interface supplied a description of its environment (working directory, operating system, shell, current date, model name) and general agent instructions, including a note on writing speed; only the model name was used, for this report."
  ],
  "assumptions": [
    "FindTopOrders: the source orders by the sum alone, so the order of rows with equal sums is undefined in the source as well. No tie-breaker was added. If two orders have the same sum, their relative order may differ from the source run; the set of rows does not.",
    "FindProductsWithCheapLines, FindPremiumOrders: COUNT(*) is written as COUNT(ol.lineNumber), which is equal because the column is NOT NULL and the join is inner. JPQL returns the count as Long where the source returns a 32-bit int; I assumed the caller compares numbers by value. If it compares the types too, the count column would differ in type only.",
    "FindCarriers: I assumed that EclipseLink trims trailing blanks of CHAR columns on reading, while the source returns Code with all five characters. ShopCarrierCodeConverter pads the value to five characters, which is also right if no trimming takes place. One case remains: as I recall it, the trimming also removes trailing control characters (such as a tab); a Code ending in one, optionally followed by blanks, would come back with blanks in its place.",
    "FindLineAllocations: written as native SQL, identical to the source, because I was not certain that EclipseLink renders an inner entity join followed by a LEFT JOIN whose ON clause refers to both earlier tables in a form T-SQL accepts. The other queries are JPQL, with inner joins written as conditions in WHERE and nested CASE expressions flattened to equivalent WHEN branches.",
    "Naming: Java fields are the input's property names with a lower-case first letter (CarrierId becomes carrierId), and accessors are getCarrierId/setCarrierId, getIsCancelled/setIsCancelled and so on. I assumed the caller reads the entities through these getters. Query classes keep the input's names, and their methods start with a lower-case letter, as in findCarriers."
  ]
}
```