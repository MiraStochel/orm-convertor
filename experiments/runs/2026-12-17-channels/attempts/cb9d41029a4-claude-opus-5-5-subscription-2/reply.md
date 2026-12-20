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
    private Integer CustomerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Notes", length = 400)
    private String Notes;

    public ShopCustomer() {
    }

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer customerId) {
        this.CustomerId = customerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String notes) {
        this.Notes = notes;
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
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "ShopOrders", schema = "{{schema}}")
@IdClass(ShopOrder.CustomerOrderId.class)
public class ShopOrder {
    @Id
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @Column(name = "CustomerId", nullable = false)
    private Integer CustomerId;

    @Column(name = "PlacedAt", nullable = false)
    private LocalDateTime PlacedAt;

    @Column(name = "IsCancelled", nullable = false)
    private boolean IsCancelled;

    public ShopOrder() {
    }

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer companyId) {
        this.CompanyId = companyId;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer orderId) {
        this.OrderId = orderId;
    }

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer customerId) {
        this.CustomerId = customerId;
    }

    public LocalDateTime getPlacedAt() {
        return PlacedAt;
    }

    public void setPlacedAt(LocalDateTime placedAt) {
        this.PlacedAt = placedAt;
    }

    public boolean getIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean isCancelled) {
        this.IsCancelled = isCancelled;
    }

    public static class CustomerOrderId implements Serializable {
        private static final long serialVersionUID = 1L;

        private Integer CompanyId;
        private Integer OrderId;

        public CustomerOrderId() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof CustomerOrderId other
                && Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(OrderId, other.OrderId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(CompanyId, OrderId);
        }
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
import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;

@Entity
@Table(name = "ShopOrderLines", schema = "{{schema}}")
@IdClass(ShopOrderLine.OrderLineId.class)
public class ShopOrderLine {
    @Id
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @Id
    @Column(name = "LineNumber")
    private Integer LineNumber;

    @Column(name = "ProductId", nullable = false)
    private Integer ProductId;

    @Column(name = "Description", nullable = false, length = 200)
    private String Description;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal UnitPrice;

    public ShopOrderLine() {
    }

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer companyId) {
        this.CompanyId = companyId;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer orderId) {
        this.OrderId = orderId;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer lineNumber) {
        this.LineNumber = lineNumber;
    }

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer productId) {
        this.ProductId = productId;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String description) {
        this.Description = description;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int quantity) {
        this.Quantity = quantity;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.UnitPrice = unitPrice;
    }

    public static class OrderLineId implements Serializable {
        private static final long serialVersionUID = 1L;

        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;

        public OrderLineId() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof OrderLineId other
                && Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(OrderId, other.OrderId)
                && Objects.equals(LineNumber, other.LineNumber);
        }

        @Override
        public int hashCode() {
            return Objects.hash(CompanyId, OrderId, LineNumber);
        }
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
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
@IdClass(ShopOrderLineAllocation.OrderLineAllocationId.class)
public class ShopOrderLineAllocation {
    @Id
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @Id
    @Column(name = "LineNumber")
    private Integer LineNumber;

    @Id
    @Column(name = "AllocationId")
    private Integer AllocationId;

    @Column(name = "AllocatedQuantity", nullable = false)
    private int AllocatedQuantity;

    @Column(name = "Notes", length = 400)
    private String Notes;

    public ShopOrderLineAllocation() {
    }

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer companyId) {
        this.CompanyId = companyId;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer orderId) {
        this.OrderId = orderId;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer lineNumber) {
        this.LineNumber = lineNumber;
    }

    public Integer getAllocationId() {
        return AllocationId;
    }

    public void setAllocationId(Integer allocationId) {
        this.AllocationId = allocationId;
    }

    public int getAllocatedQuantity() {
        return AllocatedQuantity;
    }

    public void setAllocatedQuantity(int allocatedQuantity) {
        this.AllocatedQuantity = allocatedQuantity;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String notes) {
        this.Notes = notes;
    }

    public static class OrderLineAllocationId implements Serializable {
        private static final long serialVersionUID = 1L;

        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;
        private Integer AllocationId;

        public OrderLineAllocationId() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof OrderLineAllocationId other
                && Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(OrderId, other.OrderId)
                && Objects.equals(LineNumber, other.LineNumber)
                && Objects.equals(AllocationId, other.AllocationId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(CompanyId, OrderId, LineNumber, AllocationId);
        }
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
    private Integer ProductId;

    @Column(name = "ProductName", nullable = false, length = 100)
    private String ProductName;

    @Column(name = "Sku", nullable = false, length = 32)
    private String Sku;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
    private boolean IsDiscontinued;

    public ShopProduct() {
    }

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer productId) {
        this.ProductId = productId;
    }

    public String getProductName() {
        return ProductName;
    }

    public void setProductName(String productName) {
        this.ProductName = productName;
    }

    public String getSku() {
        return Sku;
    }

    public void setSku(String sku) {
        this.Sku = sku;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.UnitPrice = unitPrice;
    }

    public boolean getIsDiscontinued() {
        return IsDiscontinued;
    }

    public void setIsDiscontinued(boolean isDiscontinued) {
        this.IsDiscontinued = isDiscontinued;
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
import org.eclipse.persistence.annotations.Customizer;
import org.eclipse.persistence.config.DescriptorCustomizer;
import org.eclipse.persistence.descriptors.ClassDescriptor;
import org.eclipse.persistence.internal.helper.DatabaseField;
import org.eclipse.persistence.mappings.DatabaseMapping;

@Entity
@Table(name = "ShopCarriers", schema = "{{schema}}")
@Customizer(ShopCarrier.CodeColumnCustomizer.class)
public class ShopCarrier {
    @Id
    @Column(name = "CarrierId")
    private Integer CarrierId;

    @Column(name = "Code", length = 5, nullable = false, columnDefinition = "char(5)")
    private String Code;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    public ShopCarrier() {
    }

    public Integer getCarrierId() {
        return CarrierId;
    }

    public void setCarrierId(Integer carrierId) {
        this.CarrierId = carrierId;
    }

    public String getCode() {
        return Code;
    }

    public void setCode(String code) {
        this.Code = code;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    /**
     * EclipseLink right-trims values read from CHAR/NCHAR columns by default
     * (DatabasePlatform.shouldTrimStrings), Hibernate does not. Declaring the
     * JDBC type of the Code field as VARCHAR keeps the padded CHAR(5) value
     * exactly as the driver returns it, as Hibernate does.
     */
    public static class CodeColumnCustomizer implements DescriptorCustomizer {
        public CodeColumnCustomizer() {
        }

        @Override
        public void customize(ClassDescriptor descriptor) throws Exception {
            DatabaseMapping mapping = descriptor.getMappingForAttributeName("Code");
            if (mapping != null) {
                DatabaseField field = mapping.getField();
                if (field != null) {
                    field.setSqlType(java.sql.Types.VARCHAR);
                }
            }
        }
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
                SELECT p.ProductId AS ProductId, COUNT(ol.LineNumber) AS Lines
                FROM ShopProduct p
                JOIN ShopOrderLine ol ON ol.ProductId = p.ProductId
                GROUP BY p.ProductId
                HAVING MIN(ol.UnitPrice) < 100
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductsWithCheapLines.jpql | JpqlQuery
```
SELECT p.ProductId AS ProductId, COUNT(ol.LineNumber) AS Lines
FROM ShopProduct p
JOIN ShopOrderLine ol ON ol.ProductId = p.ProductId
GROUP BY p.ProductId
HAVING MIN(ol.UnitPrice) < 100
```

FILE: FindPremiumOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPremiumOrders {
    public static Query findPremiumOrders(EntityManager em) {
        String jpql = """
                SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(ol.LineNumber) AS Lines
                FROM ShopOrderLine ol, ShopProduct p
                WHERE p.ProductId = ol.ProductId
                GROUP BY ol.CompanyId, ol.OrderId
                HAVING MIN(p.UnitPrice) >= 100
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindPremiumOrders.jpql | JpqlQuery
```
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(ol.LineNumber) AS Lines
FROM ShopOrderLine ol, ShopProduct p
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
    public static Query findProductsWithVaryingPrices(EntityManager em) {
        String jpql = """
                SELECT p.ProductId AS ProductId, p.ProductName AS ProductName
                FROM ShopProduct p
                JOIN ShopOrderLine ol ON ol.ProductId = p.ProductId
                GROUP BY p.ProductId, p.ProductName
                HAVING COUNT(DISTINCT ol.UnitPrice) > 1
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductsWithVaryingPrices.jpql | JpqlQuery
```
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName
FROM ShopProduct p
JOIN ShopOrderLine ol ON ol.ProductId = p.ProductId
GROUP BY p.ProductId, p.ProductName
HAVING COUNT(DISTINCT ol.UnitPrice) > 1
```

FILE: FindLineVolumes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineVolumes {
    public static Query findLineVolumes(EntityManager em) {
        String jpql = """
                SELECT ol.LineNumber AS LineNumber,
                       CASE WHEN ol.Quantity > 10 THEN 'bulk'
                            WHEN ol.Quantity > 5 THEN 'several'
                            ELSE 'single'
                       END AS Volume
                FROM ShopOrderLine ol
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindLineVolumes.jpql | JpqlQuery
```
SELECT ol.LineNumber AS LineNumber,
       CASE WHEN ol.Quantity > 10 THEN 'bulk'
            WHEN ol.Quantity > 5 THEN 'several'
            ELSE 'single'
       END AS Volume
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
                SELECT c.CustomerId AS CustomerId,
                       CASE WHEN c.Notes IS NULL THEN c.Name
                            WHEN LENGTH(c.Notes) > 10 THEN CONCAT(c.Name, ' (see notes)')
                            ELSE CONCAT(c.Name, ' (', c.Notes, ')')
                       END AS Label
                FROM ShopCustomer c
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerLabels.jpql | JpqlQuery
```
SELECT c.CustomerId AS CustomerId,
       CASE WHEN c.Notes IS NULL THEN c.Name
            WHEN LENGTH(c.Notes) > 10 THEN CONCAT(c.Name, ' (see notes)')
            ELSE CONCAT(c.Name, ' (', c.Notes, ')')
       END AS Label
FROM ShopCustomer c
```

FILE: FindCarrierCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCarrierCodes {
    public static Query findCarrierCodes(EntityManager em) {
        String jpql = """
                SELECT c.CarrierId AS CarrierId, CAST(c.Code AS VARCHAR(5)) AS Code
                FROM ShopCarrier c
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCarrierCodes.jpql | JpqlQuery
```
SELECT c.CarrierId AS CarrierId, CAST(c.Code AS VARCHAR(5)) AS Code
FROM ShopCarrier c
```

FILE: FindCarriers.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCarriers {
    public static TypedQuery<ShopCarrier> findCarriers(EntityManager em) {
        String jpql = """
                SELECT c FROM ShopCarrier c
                """;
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
        String jpql = """
                SELECT c.Name AS CustomerName, ol.Description AS Description
                FROM ShopOrder o
                JOIN ShopOrderLine ol ON ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId
                JOIN ShopCustomer c ON c.CustomerId = o.CustomerId
                WHERE ol.Quantity > 8
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerLines.jpql | JpqlQuery
```
SELECT c.Name AS CustomerName, ol.Description AS Description
FROM ShopOrder o
JOIN ShopOrderLine ol ON ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId
JOIN ShopCustomer c ON c.CustomerId = o.CustomerId
WHERE ol.Quantity > 8
```

FILE: FindProductLabels.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductLabels {
    public static Query findProductLabels(EntityManager em) {
        String jpql = """
                SELECT p.ProductId AS ProductId, CONCAT(p.ProductName, ' #', CAST(p.ProductId AS NVARCHAR(20))) AS Label
                FROM ShopProduct p
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductLabels.jpql | JpqlQuery
```
SELECT p.ProductId AS ProductId, CONCAT(p.ProductName, ' #', CAST(p.ProductId AS NVARCHAR(20))) AS Label
FROM ShopProduct p
```

FILE: FindLineAllocations.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineAllocations {
    public static Query findLineAllocations(EntityManager em) {
        String jpql = """
                SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId
                FROM ShopOrderLine ol
                JOIN ShopProduct p ON p.ProductId = ol.ProductId
                LEFT JOIN ShopOrderLineAllocation a ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId
                    AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = FALSE
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindLineAllocations.jpql | JpqlQuery
```
SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId
FROM ShopOrderLine ol
JOIN ShopProduct p ON p.ProductId = ol.ProductId
LEFT JOIN ShopOrderLineAllocation a ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId
    AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = FALSE
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system context block with the user's account email address (userEmail). It was not used in the translation, and its value is not repeated here because it is private.",
    "The interface supplied environment information (working directory, platform, shell, OS version, date, model name). It was not used, apart from the model name given in this report."
  ],
  "assumptions": [
    "All mapped classes use field access because @Id is on fields. JPQL attribute names are therefore the capitalized field names (ProductId, Name, ...), as in the input. The added getters and setters do not affect the mapping.",
    "The IdClass nested classes keep only their fields, with names and types matching the @Id attributes. No getters were added to them, so EclipseLink cannot derive decapitalized property names that would fail to match the id attributes.",
    "EclipseLink right-trims values read from CHAR/NCHAR columns by default (DatabasePlatform.shouldTrimStrings = true); Hibernate returns them padded. For the CHAR(5) column ShopCarriers.Code, a DescriptorCustomizer (nested in ShopCarrier, registered with @Customizer) declares the JDBC type of the field as VARCHAR. EclipseLink then returns the padded value for entity reads (findCarriers). In findCarrierCodes the column is also wrapped in CAST(... AS VARCHAR(5)), so the result column is reported as VARCHAR and the trailing spaces are kept.",
    "No other column is CHAR/NCHAR, so no other string value is affected by trimming.",
    "'having 1 < count(distinct ol.UnitPrice)' was rewritten as the equivalent 'HAVING COUNT(DISTINCT ol.UnitPrice) > 1'.",
    "The nested CASE in findLineVolumes was flattened into a single searched CASE with the same results.",
    "In findCustomerLabels, the CASE nested inside CONCAT was moved out into an equivalent searched CASE. In the CONCAT branches Name and Notes are both non-null, so EclipseLink's '+' concatenation on SQL Server gives the same result as Hibernate's rendering.",
    "LENGTH is assumed to map to LEN() in both Hibernate's SQL Server dialect and EclipseLink's SQLServerPlatform. Both therefore ignore trailing spaces in Notes the same way.",
    "Hibernate's 'cast(p.ProductId as String)' was translated to EclipseLink's 'CAST(p.ProductId AS NVARCHAR(20))'. Any INT fits in 20 characters, and the decimal text is identical.",
    "The boolean literal FALSE compared with the BIT column IsDiscontinued is rendered by EclipseLink as 0 or bound as false, which matches Hibernate.",
    "Result types are assumed to match Hibernate: COUNT returns Long, Integer columns return Integer, DECIMAL returns BigDecimal, and string expressions return String.",
    "Result variable aliases (AS ...) were kept as in the input. The caller reads projection rows by position, in the order of the select list.",
    "@Column length/precision/scale attributes were added to reflect the existing table definitions. They do not affect reads, and nothing is generated or altered in the database."
  ]
}
```