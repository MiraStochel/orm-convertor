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

    public ShopCustomer() {
    }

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
@IdClass(ShopOrderId.class)
@Table(name = "ShopOrders", schema = "{{schema}}")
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

    public ShopOrder() {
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
@IdClass(ShopOrderLineId.class)
@Table(name = "ShopOrderLines", schema = "{{schema}}")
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

    public ShopOrderLine() {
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

    public ShopOrderLineAllocation() {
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

    public ShopProduct() {
    }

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

FILE: CarrierCodeConverter.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

/**
 * EclipseLink trims the trailing blanks of CHAR columns when it reads them.
 * This converter restores the full width of the CHAR(5) column.
 */
@Converter
public class CarrierCodeConverter implements AttributeConverter<String, String> {

    private static final int WIDTH = 5;

    @Override
    public String convertToDatabaseColumn(String attribute) {
        return attribute;
    }

    @Override
    public String convertToEntityAttribute(String dbData) {
        if (dbData == null || dbData.length() >= WIDTH) {
            return dbData;
        }
        return dbData + " ".repeat(WIDTH - dbData.length());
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

@Entity
@Table(name = "ShopCarriers", schema = "{{schema}}")
@PrimaryKey(validation = IdValidation.NULL)
public class ShopCarrier {

    @Id
    @Column(name = "CarrierId", nullable = false)
    private Integer carrierId;

    @Column(name = "Code", nullable = false, length = 5)
    @Convert(converter = CarrierCodeConverter.class)
    private String code;

    @Column(name = "Name", nullable = false, length = 50)
    private String name;

    public ShopCarrier() {
    }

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

public class FindProductsWithVaryingPrices {

    private static final String SQL = """
            SELECT p.ProductId AS ProductId, p.ProductName AS ProductName
            FROM {{schema}}.ShopProducts AS p
            INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId
            GROUP BY p.ProductId, p.ProductName
            HAVING 1 < COUNT(DISTINCT ol.UnitPrice)
            """;

    public static Query findProductsWithVaryingPrices(EntityManager em) {
        return em.createNativeQuery(SQL);
    }
}
```

FILE: FindProductsWithVaryingPrices.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName
FROM {{schema}}.ShopProducts AS p
INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId
GROUP BY p.ProductId, p.ProductName
HAVING 1 < COUNT(DISTINCT ol.UnitPrice)
```

FILE: FindLineVolumes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineVolumes {

    private static final String JPQL = """
            SELECT ol.lineNumber,
                   CASE WHEN ol.quantity > 10 THEN 'bulk'
                        WHEN ol.quantity > 5 THEN 'several'
                        ELSE 'single'
                   END
            FROM ShopOrderLine ol
            """;

    public static Query findLineVolumes(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindLineVolumes.jpql | JpqlQuery
```jpql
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

    private static final String JPQL = """
            SELECT c.customerId,
                   CASE WHEN c.notes IS NULL THEN c.name
                        WHEN LENGTH(c.notes) > 10 THEN CONCAT(c.name, ' (see notes)')
                        ELSE CONCAT(c.name, ' (', c.notes, ')')
                   END
            FROM ShopCustomer c
            """;

    public static Query findCustomerLabels(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindCustomerLabels.jpql | JpqlQuery
```jpql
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

    private static final String JPQL = """
            SELECT c
            FROM ShopCarrier c
            """;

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
              AND ol.quantity > 8
            """;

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

    private static final String JPQL = """
            SELECT ol.companyId, ol.orderId, SUM(ol.quantity * ol.unitPrice) AS orderValue
            FROM ShopOrderLine ol
            GROUP BY ol.companyId, ol.orderId
            ORDER BY orderValue DESC
            """;

    public static Query findTopOrders(EntityManager em) {
        return em.createQuery(JPQL);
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
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system prompt supplied by the interface, with a note on my writing speed and on when to state time estimates; it had no influence on the translation",
    "The previous answer and the result of its check, both contained in the message"
  ],
  "assumptions": [
    "I compiled and ran nothing myself; the statements about EclipseLink's behaviour come from prior knowledge and from the check result in the message.",
    "FindProductsWithCheapLines, FindPremiumOrders and FindProductsWithVaryingPrices are now native SQL with the text of the source queries. Their JPQL versions returned other rows. All three have a HAVING aggregate over the UnitPrice of the second entity of the FROM clause, while the first entity also has a UnitPrice; the likely cause, which I did not verify, is that EclipseLink resolves that path against the first entity.",
    "The native queries return the COUNT(*) column as Integer, as the source returns int.",
    "FindLineAllocations is native SQL: its LEFT JOIN condition refers to the inner-joined product, and EclipseLink may render the inner join as a comma join, which would put an alias out of scope of the ON clause in T-SQL.",
    "EclipseLink trims trailing blanks of CHAR columns on reading, whereas Dapper returns CHAR(5) padded. CarrierCodeConverter (marked @Converter, filed under role JavaEntity) pads ShopCarrier.code back to 5 characters.",
    "EclipseLink by default treats a single-column primary key of 0 as invalid. ShopCarrier and ShopProduct carry @PrimaryKey(validation = IdValidation.NULL) so that a row with key 0 would still be read.",
    "The inner joins of FindCustomerLines are written as comma joins with the join conditions in WHERE, which returns the same rows.",
    "The nested CASE expressions are flattened into one CASE with several WHEN branches, which is equivalent to the source.",
    "LENGTH is rendered as LEN on SQL Server, so trailing blanks are ignored as in the source.",
    "The alias Value of FindTopOrders is named orderValue because VALUE is a reserved word of JPQL; the position in the row is unchanged. The order of rows with equal values is undefined in the source and stays undefined.",
    "Property names follow the Java convention (CustomerId becomes customerId, IsCancelled becomes isCancelled with getIsCancelled/setIsCancelled). Query classes keep the PascalCase file names and methods use camelCase.",
    "Numeric and boolean fields use wrapper types; DATETIME2(3) is mapped to LocalDateTime and DECIMAL(18,4) to BigDecimal.",
    "The composite keys are mapped with the added id classes ShopOrderId, ShopOrderLineId and ShopOrderLineAllocationId. No relationships are mapped because the input has none.",
    "ShopCustomer.customerId is marked as IDENTITY-generated because the table definition says so."
  ]
}
```