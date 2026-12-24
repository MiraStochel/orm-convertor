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

    @Column(name = "Name", nullable = false)
    private String Name;

    @Column(name = "Notes")
    private String Notes;

    public ShopCustomer() {
    }

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer value) {
        this.CustomerId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String value) {
        this.Notes = value;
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

    public void setCompanyId(Integer value) {
        this.CompanyId = value;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer value) {
        this.OrderId = value;
    }

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer value) {
        this.CustomerId = value;
    }

    public LocalDateTime getPlacedAt() {
        return PlacedAt;
    }

    public void setPlacedAt(LocalDateTime value) {
        this.PlacedAt = value;
    }

    public boolean getIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean value) {
        this.IsCancelled = value;
    }

    public static class CustomerOrderId implements Serializable {
        private Integer CompanyId;
        private Integer OrderId;

        public CustomerOrderId() {
        }

        public Integer getCompanyId() {
            return CompanyId;
        }

        public void setCompanyId(Integer value) {
            this.CompanyId = value;
        }

        public Integer getOrderId() {
            return OrderId;
        }

        public void setOrderId(Integer value) {
            this.OrderId = value;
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

    public void setCompanyId(Integer value) {
        this.CompanyId = value;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer value) {
        this.OrderId = value;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer value) {
        this.LineNumber = value;
    }

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer value) {
        this.ProductId = value;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String value) {
        this.Description = value;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int value) {
        this.Quantity = value;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
    }

    public static class OrderLineId implements Serializable {
        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;

        public OrderLineId() {
        }

        public Integer getCompanyId() {
            return CompanyId;
        }

        public void setCompanyId(Integer value) {
            this.CompanyId = value;
        }

        public Integer getOrderId() {
            return OrderId;
        }

        public void setOrderId(Integer value) {
            this.OrderId = value;
        }

        public Integer getLineNumber() {
            return LineNumber;
        }

        public void setLineNumber(Integer value) {
            this.LineNumber = value;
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

    @Column(name = "Notes")
    private String Notes;

    public ShopOrderLineAllocation() {
    }

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer value) {
        this.CompanyId = value;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer value) {
        this.OrderId = value;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer value) {
        this.LineNumber = value;
    }

    public Integer getAllocationId() {
        return AllocationId;
    }

    public void setAllocationId(Integer value) {
        this.AllocationId = value;
    }

    public int getAllocatedQuantity() {
        return AllocatedQuantity;
    }

    public void setAllocatedQuantity(int value) {
        this.AllocatedQuantity = value;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String value) {
        this.Notes = value;
    }

    public static class OrderLineAllocationId implements Serializable {
        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;
        private Integer AllocationId;

        public OrderLineAllocationId() {
        }

        public Integer getCompanyId() {
            return CompanyId;
        }

        public void setCompanyId(Integer value) {
            this.CompanyId = value;
        }

        public Integer getOrderId() {
            return OrderId;
        }

        public void setOrderId(Integer value) {
            this.OrderId = value;
        }

        public Integer getLineNumber() {
            return LineNumber;
        }

        public void setLineNumber(Integer value) {
            this.LineNumber = value;
        }

        public Integer getAllocationId() {
            return AllocationId;
        }

        public void setAllocationId(Integer value) {
            this.AllocationId = value;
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

    public void setProductId(Integer value) {
        this.ProductId = value;
    }

    public String getProductName() {
        return ProductName;
    }

    public void setProductName(String value) {
        this.ProductName = value;
    }

    public String getSku() {
        return Sku;
    }

    public void setSku(String value) {
        this.Sku = value;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
    }

    public boolean getIsDiscontinued() {
        return IsDiscontinued;
    }

    public void setIsDiscontinued(boolean value) {
        this.IsDiscontinued = value;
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
    @Column(name = "CarrierId")
    private Integer CarrierId;

    @Column(name = "Code", length = 5, nullable = false, columnDefinition = "char(5)")
    @Convert(converter = ShopCarrierCodeConverter.class)
    private String Code;

    @Column(name = "Name", nullable = false)
    private String Name;

    public ShopCarrier() {
    }

    public Integer getCarrierId() {
        return CarrierId;
    }

    public void setCarrierId(Integer value) {
        this.CarrierId = value;
    }

    public String getCode() {
        return Code;
    }

    public void setCode(String value) {
        this.Code = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }
}
```

FILE: ShopCarrierCodeConverter.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

/**
 * EclipseLink right-trims the values of CHAR columns when it reads them
 * (DatabasePlatform.shouldTrimStrings is true by default), while Hibernate
 * returns the blank-padded value of the CHAR(5) column as the driver delivers it.
 * This converter restores the padding to the fixed width of the column, so that
 * the attribute and the projected value equal the ones Hibernate returns.
 */
@Converter
public class ShopCarrierCodeConverter implements AttributeConverter<String, String> {
    private static final int LENGTH = 5;

    public ShopCarrierCodeConverter() {
    }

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

FILE: FindProductsWithCheapLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithCheapLines {
    public static Query findProductsWithCheapLines(EntityManager em) {
        return em.createNativeQuery("""
                SELECT p.[ProductId], COUNT_BIG(ol.[LineNumber])
                FROM [{{schema}}].[ShopProducts] p
                INNER JOIN [{{schema}}].[ShopOrderLines] ol
                    ON ol.[ProductId] = p.[ProductId]
                GROUP BY p.[ProductId]
                HAVING MIN(ol.[UnitPrice]) < 100
                """);
    }
}
```

FILE: FindProductsWithCheapLines.sql | SqlQuery
```sql
SELECT p.[ProductId], COUNT_BIG(ol.[LineNumber])
FROM [{{schema}}].[ShopProducts] p
INNER JOIN [{{schema}}].[ShopOrderLines] ol
    ON ol.[ProductId] = p.[ProductId]
GROUP BY p.[ProductId]
HAVING MIN(ol.[UnitPrice]) < 100
```

FILE: FindPremiumOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPremiumOrders {
    public static Query findPremiumOrders(EntityManager em) {
        return em.createNativeQuery("""
                SELECT ol.[CompanyId], ol.[OrderId], COUNT_BIG(ol.[LineNumber])
                FROM [{{schema}}].[ShopOrderLines] ol
                INNER JOIN [{{schema}}].[ShopProducts] p
                    ON p.[ProductId] = ol.[ProductId]
                GROUP BY ol.[CompanyId], ol.[OrderId]
                HAVING MIN(p.[UnitPrice]) >= 100
                """);
    }
}
```

FILE: FindPremiumOrders.sql | SqlQuery
```sql
SELECT ol.[CompanyId], ol.[OrderId], COUNT_BIG(ol.[LineNumber])
FROM [{{schema}}].[ShopOrderLines] ol
INNER JOIN [{{schema}}].[ShopProducts] p
    ON p.[ProductId] = ol.[ProductId]
GROUP BY ol.[CompanyId], ol.[OrderId]
HAVING MIN(p.[UnitPrice]) >= 100
```

FILE: FindProductsWithVaryingPrices.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithVaryingPrices {
    public static Query findProductsWithVaryingPrices(EntityManager em) {
        return em.createNativeQuery("""
                SELECT p.[ProductId], p.[ProductName]
                FROM [{{schema}}].[ShopProducts] p
                INNER JOIN [{{schema}}].[ShopOrderLines] ol
                    ON ol.[ProductId] = p.[ProductId]
                GROUP BY p.[ProductId], p.[ProductName]
                HAVING 1 < COUNT(DISTINCT ol.[UnitPrice])
                """);
    }
}
```

FILE: FindProductsWithVaryingPrices.sql | SqlQuery
```sql
SELECT p.[ProductId], p.[ProductName]
FROM [{{schema}}].[ShopProducts] p
INNER JOIN [{{schema}}].[ShopOrderLines] ol
    ON ol.[ProductId] = p.[ProductId]
GROUP BY p.[ProductId], p.[ProductName]
HAVING 1 < COUNT(DISTINCT ol.[UnitPrice])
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
                FROM ShopOrderLine ol
                """);
    }
}
```

FILE: FindLineVolumes.jpql | JpqlQuery
```jpql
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
                FROM ShopCustomer c
                """);
    }
}
```

FILE: FindCustomerLabels.jpql | JpqlQuery
```jpql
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
        return em.createQuery("""
                SELECT c.CarrierId, c.Code
                FROM ShopCarrier c
                """);
    }
}
```

FILE: FindCarrierCodes.jpql | JpqlQuery
```jpql
SELECT c.CarrierId, c.Code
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
                SELECT c FROM ShopCarrier c
                """, ShopCarrier.class);
    }
}
```

FILE: FindCarriers.jpql | JpqlQuery
```jpql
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
                WHERE o.CompanyId = ol.CompanyId
                  AND o.OrderId = ol.OrderId
                  AND o.CustomerId = c.CustomerId
                  AND ol.Quantity > 8
                """);
    }
}
```

FILE: FindCustomerLines.jpql | JpqlQuery
```jpql
SELECT c.Name, ol.Description
FROM ShopOrder o, ShopOrderLine ol, ShopCustomer c
WHERE o.CompanyId = ol.CompanyId
  AND o.OrderId = ol.OrderId
  AND o.CustomerId = c.CustomerId
  AND ol.Quantity > 8
```

FILE: FindProductLabels.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductLabels {
    public static Query findProductLabels(EntityManager em) {
        return em.createQuery("""
                SELECT p.ProductId, CONCAT(p.ProductName, ' #', CAST(p.ProductId AS VARCHAR(11)))
                FROM ShopProduct p
                """);
    }
}
```

FILE: FindProductLabels.jpql | JpqlQuery
```jpql
SELECT p.ProductId, CONCAT(p.ProductName, ' #', CAST(p.ProductId AS VARCHAR(11)))
FROM ShopProduct p
```

FILE: FindLineAllocations.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineAllocations {
    public static Query findLineAllocations(EntityManager em) {
        return em.createNativeQuery("""
                SELECT ol.[LineNumber], p.[ProductName], a.[AllocationId]
                FROM [{{schema}}].[ShopOrderLines] ol
                INNER JOIN [{{schema}}].[ShopProducts] p
                    ON p.[ProductId] = ol.[ProductId]
                LEFT OUTER JOIN [{{schema}}].[ShopOrderLineAllocations] a
                    ON a.[CompanyId] = ol.[CompanyId]
                   AND a.[OrderId] = ol.[OrderId]
                   AND a.[LineNumber] = ol.[LineNumber]
                   AND p.[IsDiscontinued] = 0
                """);
    }
}
```

FILE: FindLineAllocations.sql | SqlQuery
```sql
SELECT ol.[LineNumber], p.[ProductName], a.[AllocationId]
FROM [{{schema}}].[ShopOrderLines] ol
INNER JOIN [{{schema}}].[ShopProducts] p
    ON p.[ProductId] = ol.[ProductId]
LEFT OUTER JOIN [{{schema}}].[ShopOrderLineAllocations] a
    ON a.[CompanyId] = ol.[CompanyId]
   AND a.[OrderId] = ol.[OrderId]
   AND a.[LineNumber] = ol.[LineNumber]
   AND p.[IsDiscontinued] = 0
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder containing the user's e-mail address (userEmail). It was ignored and is not used anywhere in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name). It was ignored, except that the model name is used to fill the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run for this answer; the corrections rest on the findings of the check quoted in the message and on knowledge of Hibernate 7 and EclipseLink 5 behaviour on SQL Server.",
    "findProductsWithCheapLines, findPremiumOrders and findProductsWithVaryingPrices are now native T-SQL (.sql files, no .jpql files), because their JPQL form returned other rows under EclipseLink. The suspected, unverified cause: EclipseLink rebuilds the HAVING expression on the first range variable of the query, so an aggregate over UnitPrice of the second range variable resolves to the same-named attribute of the first (ShopProduct and ShopOrderLine both have UnitPrice). The native statements reproduce the SQL Hibernate generates for the source queries.",
    "In the native queries COUNT_BIG is used instead of COUNT, so the count arrives as BIGINT and is read as java.lang.Long, the type Hibernate returns for count(). INT columns are read as Integer and NVARCHAR columns as String.",
    "findLineVolumes and findCustomerLabels: EclipseLink's JPQL builder merges the WHEN clauses of a nested CASE into the inner CASE and leaves the outer one without WHEN, which gave the reported syntax error. Both queries now use one flat CASE with the same logic: 'WHEN Quantity > 10 ... WHEN Quantity > 5 ... ELSE' for the volumes, and 'WHEN Notes IS NULL THEN Name WHEN LENGTH(Notes) > 10 THEN CONCAT(Name, ' (see notes)') ELSE CONCAT(Name, ' (', Notes, ')')' for the labels. The conditions are evaluated in the same order, so every row gets the same value as in the nested form.",
    "LENGTH is rendered as LEN by both Hibernate's SQL Server dialect and EclipseLink's SQLServerPlatform, so trailing blanks are ignored identically. CONCAT is rendered by EclipseLink as '+', which gives the same result here because every concatenated operand is non-null in the branch where it is evaluated.",
    "CHAR(5) column ShopCarriers.Code: Hibernate returns the blank-padded 5-character value, while EclipseLink right-trims CHAR values on read by default. The attribute therefore carries the JPA converter ShopCarrierCodeConverter, which pads the value back to 5 characters, for the entity (findCarriers) and for the projected attribute (findCarrierCodes). It is assumed that the trimmed trailing characters were blanks.",
    "ShopCarrierCodeConverter.java is an additional file with role JavaEntity, as no other role fits. It is annotated @Converter and referenced explicitly with @Convert, and it relies on the caller adding @Converter classes to the persistence unit, as the task states.",
    "findCustomerLines keeps its JPQL form: the inner entity joins are written as comma-separated range variables with the join condition in WHERE, which is semantically identical for inner joins.",
    "findLineAllocations stays native T-SQL (FindLineAllocations.sql, no .jpql file), because its LEFT JOIN condition references a third range variable (p.IsDiscontinued); false is rendered as 0 for the BIT column.",
    "Hibernate's 'cast(p.ProductId as String)' is written with EclipseLink's database-type cast 'CAST(p.ProductId AS VARCHAR(11))'; 11 characters hold every INT value including the sign.",
    "Select-list aliases were dropped; the caller reads rows positionally as Object[], and the element order of every select list is unchanged.",
    "No ORDER BY was added because the source queries have none; row order is unspecified in both source and translation, and it is assumed the caller compares rows independently of order.",
    "EclipseLink binds JPQL literals as JDBC parameters by default (strings as NVARCHAR); this does not change any returned value in these queries.",
    "Entities use field access (annotations on fields) with the capitalised field names of the input kept, so JPQL paths such as p.ProductId resolve unchanged. Getters and setters are named getX/setX after the field (getIsCancelled / getIsDiscontinued for the boolean fields), and the nested id classes received getters and setters as well.",
    "The {{schema}} placeholder is written in every @Table annotation and, bracket-quoted, in every native SQL text, and is assumed to be replaced before compilation."
  ]
}
```