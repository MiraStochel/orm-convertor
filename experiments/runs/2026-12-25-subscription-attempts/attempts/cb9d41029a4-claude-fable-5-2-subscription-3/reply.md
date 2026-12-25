FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Access(AccessType.FIELD)
@Table(name = "ShopCustomers", schema = "{{schema}}")
public class ShopCustomer {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "Name", nullable = false)
    private String Name;

    @Column(name = "Notes")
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Access(AccessType.FIELD)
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;

@Entity
@Access(AccessType.FIELD)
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

    @Column(name = "Description", nullable = false)
    private String Description;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @Column(name = "UnitPrice", nullable = false)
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Access(AccessType.FIELD)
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

    @Column(name = "Notes")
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Access(AccessType.FIELD)
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {
    @Id
    @Column(name = "ProductId")
    private Integer ProductId;

    @Column(name = "ProductName", nullable = false)
    private String ProductName;

    @Column(name = "Sku", nullable = false)
    private String Sku;

    @Column(name = "UnitPrice", nullable = false)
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.PostLoad;
import jakarta.persistence.Table;

@Entity
@Access(AccessType.FIELD)
@Table(name = "ShopCarriers", schema = "{{schema}}")
public class ShopCarrier {
    private static final int CODE_LENGTH = 5;

    @Id
    @Column(name = "CarrierId")
    private Integer CarrierId;

    @Column(name = "Code", length = 5, nullable = false, columnDefinition = "char(5)")
    private String Code;

    @Column(name = "Name", nullable = false)
    private String Name;

    public ShopCarrier() {
    }

    /*
     * EclipseLink right-trims values of CHAR columns when it reads them
     * (DatabasePlatform.shouldTrimStrings, on by default); Hibernate returns
     * the blank-padded CHAR(5) value. The padding is restored here, so that
     * the attribute holds the value as the column stores it.
     */
    @PostLoad
    private void padCode() {
        if (Code != null && Code.length() < CODE_LENGTH) {
            StringBuilder padded = new StringBuilder(CODE_LENGTH).append(Code);
            while (padded.length() < CODE_LENGTH) {
                padded.append(' ');
            }
            Code = padded.toString();
        }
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
}
```

FILE: FindProductsWithCheapLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithCheapLines {
    public static Query findProductsWithCheapLines(EntityManager em) {
        return em.createQuery("""
                SELECT p.ProductId, COUNT(ol.LineNumber)
                FROM ShopProduct p, ShopOrderLine ol
                WHERE ol.ProductId = p.ProductId
                GROUP BY p.ProductId
                HAVING MIN(ol.UnitPrice) < 100""");
    }
}
```

FILE: FindProductsWithCheapLines.jpql | JpqlQuery
```
SELECT p.ProductId, COUNT(ol.LineNumber)
FROM ShopProduct p, ShopOrderLine ol
WHERE ol.ProductId = p.ProductId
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
        return em.createQuery("""
                SELECT ol.CompanyId, ol.OrderId, COUNT(ol.LineNumber)
                FROM ShopOrderLine ol, ShopProduct p
                WHERE p.ProductId = ol.ProductId
                GROUP BY ol.CompanyId, ol.OrderId
                HAVING MIN(p.UnitPrice) >= 100""");
    }
}
```

FILE: FindPremiumOrders.jpql | JpqlQuery
```
SELECT ol.CompanyId, ol.OrderId, COUNT(ol.LineNumber)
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
        return em.createQuery("""
                SELECT p.ProductId, p.ProductName
                FROM ShopProduct p, ShopOrderLine ol
                WHERE ol.ProductId = p.ProductId
                GROUP BY p.ProductId, p.ProductName
                HAVING COUNT(DISTINCT ol.UnitPrice) > 1""");
    }
}
```

FILE: FindProductsWithVaryingPrices.jpql | JpqlQuery
```
SELECT p.ProductId, p.ProductName
FROM ShopProduct p, ShopOrderLine ol
WHERE ol.ProductId = p.ProductId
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
        return em.createQuery("""
                SELECT ol.LineNumber,
                       CASE WHEN ol.Quantity > 10 THEN 'bulk'
                            WHEN ol.Quantity > 5 THEN 'several'
                            ELSE 'single'
                       END
                FROM ShopOrderLine ol""");
    }
}
```

FILE: FindLineVolumes.jpql | JpqlQuery
```
SELECT ol.LineNumber,
       CASE WHEN ol.Quantity > 10 THEN 'bulk'
            WHEN ol.Quantity > 5 THEN 'several'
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
        return em.createQuery("""
                SELECT c.CustomerId,
                       CASE WHEN c.Notes IS NULL THEN c.Name
                            WHEN LENGTH(c.Notes) > 10 THEN CONCAT(c.Name, ' (see notes)')
                            ELSE CONCAT(c.Name, ' (', c.Notes, ')')
                       END
                FROM ShopCustomer c""");
    }
}
```

FILE: FindCustomerLabels.jpql | JpqlQuery
```
SELECT c.CustomerId,
       CASE WHEN c.Notes IS NULL THEN c.Name
            WHEN LENGTH(c.Notes) > 10 THEN CONCAT(c.Name, ' (see notes)')
            ELSE CONCAT(c.Name, ' (', c.Notes, ')')
       END
FROM ShopCustomer c
```

FILE: FindCarrierCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCarrierCodes {
    public static Query findCarrierCodes(EntityManager em) {
        // CONCAT(c.Code, '') turns the CHAR(5) column into a variable-length
        // expression: EclipseLink right-trims only columns the driver reports
        // as CHAR, so the blank-padded value arrives as Hibernate returns it.
        return em.createQuery("""
                SELECT c.CarrierId, CONCAT(c.Code, '')
                FROM ShopCarrier c""");
    }
}
```

FILE: FindCarrierCodes.jpql | JpqlQuery
```
SELECT c.CarrierId, CONCAT(c.Code, '')
FROM ShopCarrier c
```

FILE: FindCarriers.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCarriers {
    public static TypedQuery<ShopCarrier> findCarriers(EntityManager em) {
        return em.createQuery("""
                SELECT c FROM ShopCarrier c""", ShopCarrier.class);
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
        return em.createQuery("""
                SELECT c.Name, ol.Description
                FROM ShopOrder o, ShopOrderLine ol, ShopCustomer c
                WHERE ol.CompanyId = o.CompanyId
                  AND ol.OrderId = o.OrderId
                  AND c.CustomerId = o.CustomerId
                  AND ol.Quantity > 8""");
    }
}
```

FILE: FindCustomerLines.jpql | JpqlQuery
```
SELECT c.Name, ol.Description
FROM ShopOrder o, ShopOrderLine ol, ShopCustomer c
WHERE ol.CompanyId = o.CompanyId
  AND ol.OrderId = o.OrderId
  AND c.CustomerId = o.CustomerId
  AND ol.Quantity > 8
```

FILE: FindProductLabels.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductLabels {
    public static Query findProductLabels(EntityManager em) {
        // T-SQL CONCAT converts the INT argument to its character form itself,
        // which gives the text of cast(p.ProductId as String) in the source.
        return em.createQuery("""
                SELECT p.ProductId, FUNCTION('CONCAT', p.ProductName, ' #', p.ProductId)
                FROM ShopProduct p""");
    }
}
```

FILE: FindProductLabels.jpql | JpqlQuery
```
SELECT p.ProductId, FUNCTION('CONCAT', p.ProductName, ' #', p.ProductId)
FROM ShopProduct p
```

FILE: FindLineAllocations.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineAllocations {
    public static Query findLineAllocations(EntityManager em) {
        // Native SQL: the ON clause of the outer join refers to the product,
        // which EclipseLink would put into the comma-separated FROM list,
        // where the ON clause of the outer join cannot reach it in T-SQL.
        return em.createNativeQuery("""
                SELECT ol.[LineNumber], p.[ProductName], a.[AllocationId]
                FROM [{{schema}}].[ShopOrderLines] AS ol
                INNER JOIN [{{schema}}].[ShopProducts] AS p
                    ON p.[ProductId] = ol.[ProductId]
                LEFT OUTER JOIN [{{schema}}].[ShopOrderLineAllocations] AS a
                    ON a.[CompanyId] = ol.[CompanyId]
                    AND a.[OrderId] = ol.[OrderId]
                    AND a.[LineNumber] = ol.[LineNumber]
                    AND p.[IsDiscontinued] = 0""");
    }
}
```

FILE: FindLineAllocations.sql | SqlQuery
```sql
SELECT ol.[LineNumber], p.[ProductName], a.[AllocationId]
FROM [{{schema}}].[ShopOrderLines] AS ol
INNER JOIN [{{schema}}].[ShopProducts] AS p
    ON p.[ProductId] = ol.[ProductId]
LEFT OUTER JOIN [{{schema}}].[ShopOrderLineAllocations] AS a
    ON a.[CompanyId] = ol.[CompanyId]
    AND a.[OrderId] = ol.[OrderId]
    AND a.[LineNumber] = ol.[LineNumber]
    AND p.[IsDiscontinued] = 0
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a 'userEmail' context note with the user's email address; it was ignored and is not used or repeated anywhere in the answer.",
    "The interface's system prompt supplied environment details (working directory, platform and OS, shell, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on what I know of EclipseLink 5.0, Hibernate 7.4 and SQL Server.",
    "Field access is kept (annotations on the fields, @Access(FIELD) written out), so the attribute names used in JPQL are the field names of the input, e.g. p.ProductId.",
    "Getters and setters follow the pattern getX/setX on the field name; the boolean fields IsCancelled and IsDiscontinued get getIsCancelled/setIsCancelled and getIsDiscontinued/setIsDiscontinued.",
    "The id classes stay static nested classes with the names of the input; EclipseLink reads their private fields by reflection under field access.",
    "Inner entity joins of the source (JOIN Entity x ON ...) are written as a comma-separated FROM list with the join condition in WHERE; for inner joins this returns the same rows.",
    "The select aliases of the source (as ProductId, as Lines, ...) are dropped; they do not affect the Object[] rows, whose element order is that of the source select list.",
    "'having 1 < count(distinct ol.UnitPrice)' is written as 'HAVING COUNT(DISTINCT ol.UnitPrice) > 1', which is the same condition.",
    "findLineVolumes: the nested CASE in the ELSE branch is flattened into one CASE with two WHEN branches, which is the same logic.",
    "findCustomerLabels: the CASE nested inside CONCAT is rewritten as one CASE with three branches (Notes null -> Name; LENGTH(Notes) > 10 -> Name + ' (see notes)'; otherwise Name + ' (' + Notes + ')'), which produces the same strings.",
    "LENGTH is assumed to become T-SQL LEN in both Hibernate's SQL Server dialect and EclipseLink's SQLServerPlatform, and CONCAT to become the + operator in both; Name is NOT NULL and the Notes-null case is handled before any concatenation.",
    "EclipseLink binds JPQL literals as JDBC parameters (strings as nvarchar) where Hibernate inlines them; I assume this does not change the returned values.",
    "CHAR(5) column ShopCarriers.Code: EclipseLink right-trims values the driver reports as CHAR by default, Hibernate returns them blank-padded, and the environment may not be reconfigured. findCarrierCodes therefore selects CONCAT(c.Code, ''), which is variable-length and keeps the stored trailing blanks.",
    "findCarriers: the ShopCarrier entity restores the padding to 5 characters in a @PostLoad callback. This assumes the stored code has no trailing control characters or tabs, which EclipseLink's trimming would also remove and blank padding would not restore.",
    "findProductLabels: 'cast(p.ProductId as String)' inside concat is written as FUNCTION('CONCAT', p.ProductName, ' #', p.ProductId), using T-SQL CONCAT, which converts the INT to the same digits. ProductName and ProductId are NOT NULL, so the NULL handling of CONCAT versus + does not matter.",
    "findLineAllocations is native SQL (FindLineAllocations.sql, no .jpql file). The ON clause of its left join refers to the inner-joined product (p.IsDiscontinued = false); I expect EclipseLink to put that table into the comma-separated FROM list, where T-SQL cannot bind it from the ON clause.",
    "The native query returns Object[] rows of Integer, String and Integer (or null), the Java types the source returns for LineNumber, ProductName and AllocationId.",
    "COUNT(...) is returned as Long by EclipseLink JPQL, as by Hibernate.",
    "No query has an ORDER BY, as in the source, so the row order is unspecified in both; I assume the caller compares the rows regardless of order.",
    "Text blocks are closed on the last content line so the JPQL/SQL strings carry no trailing newline; each .jpql/.sql file holds the same text as the Java string."
  ]
}
```