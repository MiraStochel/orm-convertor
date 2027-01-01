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

    public boolean isIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean isCancelled) {
        this.IsCancelled = isCancelled;
    }

    public static class CustomerOrderId implements Serializable {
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

    @Column(name = "Description", nullable = false)
    private String Description;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @Column(name = "UnitPrice", nullable = false)
    private BigDecimal UnitPrice;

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

    @Column(name = "Notes")
    private String Notes;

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

    @Column(name = "ProductName", nullable = false)
    private String ProductName;

    @Column(name = "Sku", nullable = false)
    private String Sku;

    @Column(name = "UnitPrice", nullable = false)
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
    private boolean IsDiscontinued;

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

    public boolean isIsDiscontinued() {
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

    @Convert(converter = CarrierCodeConverter.class)
    @Column(name = "Code", length = 5, nullable = false, columnDefinition = "char(5)")
    private String Code;

    @Column(name = "Name", nullable = false)
    private String Name;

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

FILE: CarrierCodeConverter.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

@Converter
public class CarrierCodeConverter implements AttributeConverter<String, String> {
    @Override
    public String convertToDatabaseColumn(String attribute) {
        return attribute;
    }

    @Override
    public String convertToEntityAttribute(String dbData) {
        if (dbData == null || dbData.length() >= 5) {
            return dbData;
        }
        return dbData + " ".repeat(5 - dbData.length());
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
                SELECT p.[ProductId] AS [ProductId],
                       CAST(COUNT(ol.[LineNumber]) AS BIGINT) AS [Lines]
                FROM [{{schema}}].[ShopProducts] AS p
                INNER JOIN [{{schema}}].[ShopOrderLines] AS ol ON ol.[ProductId] = p.[ProductId]
                GROUP BY p.[ProductId]
                HAVING MIN(ol.[UnitPrice]) < 100
                """);
    }
}
```

FILE: findProductsWithCheapLines.sql | SqlQuery
```sql
SELECT p.[ProductId] AS [ProductId],
       CAST(COUNT(ol.[LineNumber]) AS BIGINT) AS [Lines]
FROM [{{schema}}].[ShopProducts] AS p
INNER JOIN [{{schema}}].[ShopOrderLines] AS ol ON ol.[ProductId] = p.[ProductId]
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
                SELECT ol.[CompanyId] AS [CompanyId],
                       ol.[OrderId] AS [OrderId],
                       CAST(COUNT(ol.[LineNumber]) AS BIGINT) AS [Lines]
                FROM [{{schema}}].[ShopOrderLines] AS ol
                INNER JOIN [{{schema}}].[ShopProducts] AS p ON p.[ProductId] = ol.[ProductId]
                GROUP BY ol.[CompanyId], ol.[OrderId]
                HAVING MIN(p.[UnitPrice]) >= 100
                """);
    }
}
```

FILE: findPremiumOrders.sql | SqlQuery
```sql
SELECT ol.[CompanyId] AS [CompanyId],
       ol.[OrderId] AS [OrderId],
       CAST(COUNT(ol.[LineNumber]) AS BIGINT) AS [Lines]
FROM [{{schema}}].[ShopOrderLines] AS ol
INNER JOIN [{{schema}}].[ShopProducts] AS p ON p.[ProductId] = ol.[ProductId]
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
                SELECT p.[ProductId] AS [ProductId],
                       p.[ProductName] AS [ProductName]
                FROM [{{schema}}].[ShopProducts] AS p
                INNER JOIN [{{schema}}].[ShopOrderLines] AS ol ON ol.[ProductId] = p.[ProductId]
                GROUP BY p.[ProductId], p.[ProductName]
                HAVING 1 < COUNT(DISTINCT ol.[UnitPrice])
                """);
    }
}
```

FILE: findProductsWithVaryingPrices.sql | SqlQuery
```sql
SELECT p.[ProductId] AS [ProductId],
       p.[ProductName] AS [ProductName]
FROM [{{schema}}].[ShopProducts] AS p
INNER JOIN [{{schema}}].[ShopOrderLines] AS ol ON ol.[ProductId] = p.[ProductId]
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
                select ol.LineNumber as LineNumber,
                       case when ol.Quantity > 10 then 'bulk'
                            when ol.Quantity > 5 then 'several'
                            else 'single'
                       end as Volume
                from ShopOrderLine ol
                """);
    }
}
```

FILE: findLineVolumes.jpql | JpqlQuery
```text
select ol.LineNumber as LineNumber,
       case when ol.Quantity > 10 then 'bulk'
            when ol.Quantity > 5 then 'several'
            else 'single'
       end as Volume
from ShopOrderLine ol
```

FILE: FindCustomerLabels.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLabels {
    public static Query findCustomerLabels(EntityManager em) {
        return em.createQuery("""
                select c.CustomerId as CustomerId,
                       case when c.Notes is null then c.Name
                            when length(c.Notes) > 10 then concat(c.Name, ' (see notes)')
                            else concat(concat(concat(c.Name, ' ('), c.Notes), ')')
                       end as Label
                from ShopCustomer c
                """);
    }
}
```

FILE: findCustomerLabels.jpql | JpqlQuery
```text
select c.CustomerId as CustomerId,
       case when c.Notes is null then c.Name
            when length(c.Notes) > 10 then concat(c.Name, ' (see notes)')
            else concat(concat(concat(c.Name, ' ('), c.Notes), ')')
       end as Label
from ShopCustomer c
```

FILE: FindCarrierCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCarrierCodes {
    public static Query findCarrierCodes(EntityManager em) {
        return em.createNativeQuery("""
                SELECT c.[CarrierId] AS [CarrierId],
                       c.[Code] AS [Code]
                FROM [{{schema}}].[ShopCarriers] AS c
                """);
    }
}
```

FILE: findCarrierCodes.sql | SqlQuery
```sql
SELECT c.[CarrierId] AS [CarrierId],
       c.[Code] AS [Code]
FROM [{{schema}}].[ShopCarriers] AS c
```

FILE: FindCarriers.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCarriers {
    public static TypedQuery<ShopCarrier> findCarriers(EntityManager em) {
        return em.createQuery("""
                select c from ShopCarrier c
                """, ShopCarrier.class);
    }
}
```

FILE: findCarriers.jpql | JpqlQuery
```text
select c from ShopCarrier c
```

FILE: FindCustomerLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLines {
    public static Query findCustomerLines(EntityManager em) {
        return em.createQuery("""
                select c.Name as CustomerName, ol.Description as Description
                from ShopOrder o, ShopOrderLine ol, ShopCustomer c
                where ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId
                  and c.CustomerId = o.CustomerId and ol.Quantity > 8
                """);
    }
}
```

FILE: findCustomerLines.jpql | JpqlQuery
```text
select c.Name as CustomerName, ol.Description as Description
from ShopOrder o, ShopOrderLine ol, ShopCustomer c
where ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId
  and c.CustomerId = o.CustomerId and ol.Quantity > 8
```

FILE: FindProductLabels.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductLabels {
    public static Query findProductLabels(EntityManager em) {
        return em.createNativeQuery("""
                SELECT p.[ProductId] AS [ProductId],
                       CONCAT(p.[ProductName], N' #', CAST(p.[ProductId] AS NVARCHAR(20))) AS [Label]
                FROM [{{schema}}].[ShopProducts] AS p
                """);
    }
}
```

FILE: findProductLabels.sql | SqlQuery
```sql
SELECT p.[ProductId] AS [ProductId],
       CONCAT(p.[ProductName], N' #', CAST(p.[ProductId] AS NVARCHAR(20))) AS [Label]
FROM [{{schema}}].[ShopProducts] AS p
```

FILE: FindLineAllocations.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineAllocations {
    public static Query findLineAllocations(EntityManager em) {
        return em.createNativeQuery("""
                SELECT ol.[LineNumber] AS [LineNumber],
                       p.[ProductName] AS [ProductName],
                       a.[AllocationId] AS [AllocationId]
                FROM [{{schema}}].[ShopOrderLines] AS ol
                INNER JOIN [{{schema}}].[ShopProducts] AS p ON p.[ProductId] = ol.[ProductId]
                LEFT OUTER JOIN [{{schema}}].[ShopOrderLineAllocations] AS a
                    ON a.[CompanyId] = ol.[CompanyId] AND a.[OrderId] = ol.[OrderId]
                   AND a.[LineNumber] = ol.[LineNumber] AND p.[IsDiscontinued] = 0
                """);
    }
}
```

FILE: findLineAllocations.sql | SqlQuery
```sql
SELECT ol.[LineNumber] AS [LineNumber],
       p.[ProductName] AS [ProductName],
       a.[AllocationId] AS [AllocationId]
FROM [{{schema}}].[ShopOrderLines] AS ol
INNER JOIN [{{schema}}].[ShopProducts] AS p ON p.[ProductId] = ol.[ProductId]
LEFT OUTER JOIN [{{schema}}].[ShopOrderLineAllocations] AS a
    ON a.[CompanyId] = ol.[CompanyId] AND a.[OrderId] = ol.[OrderId]
   AND a.[LineNumber] = ol.[LineNumber] AND p.[IsDiscontinued] = 0
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entities keep field access (annotations on fields), so JPQL attribute names are the field names, as in the input. Getters for boolean fields are named isX, setters setX.",
    "ShopOrder, ShopOrderLine and ShopOrderLineAllocation keep their @IdClass and nested IdClass classes unchanged; EclipseLink maps them with the same composite keys.",
    "The {{schema}} placeholder is written as the schema of every table annotation and of every SQL text.",
    "columnDefinition = \"char(5)\" on ShopCarrier.Code is kept; it has no effect because no schema generation is run.",
    "Queries whose JPQL EclipseLink rendered differently from the source (ON joins with conditions on a non-adjacent join, aggregate queries) are written as native T-SQL with the same shape as the source's SQL. Counts are cast to BIGINT so that they arrive as Long, as Hibernate's count does, not as Integer.",
    "The cause of the differing rows of the aggregate queries could not be verified from the check output; the native form is chosen so that the SQL sent to SQL Server matches the source's SQL shape and the count type.",
    "findCustomerLabels and findLineVolumes: nested CASE expressions are flattened into one CASE with several WHEN branches, which EclipseLink renders without losing branches. The results are the same: the nested conditions are tested in the same order.",
    "findCustomerLabels: the three-argument concat is written as nested two-argument concat calls, the standard JPQL form; no argument is null in the branch where it is used.",
    "findCustomerLines: the ON joins are written as a comma-separated FROM with WHERE conditions; for inner joins this gives the same rows.",
    "findLineAllocations is native SQL. The condition on p.IsDiscontinued stays in the ON clause of the left outer join, so a line of a discontinued product still yields one row with a NULL AllocationId, as in the source. The boolean literal false is written as the bit value 0.",
    "findProductLabels is native T-SQL, as before; its result matched the source in the check.",
    "findCarrierCodes is native SQL, reading CarrierId and Code as the driver returns them. findCarriers stays a JPQL entity query.",
    "CarrierCodeConverter pads the Code value read from CHAR(5) to five characters. This is an assumption: the source (Hibernate) returns the CHAR(5) value as the driver gives it, padded, and the mapping of EclipseLink was taken to trim it. If EclipseLink does not trim, the converter changes nothing.",
    "length(c.Notes) is assumed to be rendered as the same SQL Server function (LEN) by both Hibernate and EclipseLink, so trailing-space handling is identical.",
    "No query has an ORDER BY, so row order is not defined by the source; rows are assumed to be compared as multisets, or the same SQL shape is assumed to give the same order.",
    "JpqlQuery file names use the method name (for example findLineVolumes.jpql). Native queries have a SqlQuery file instead of a JpqlQuery file.",
    "Java query files embed the same query text as their .jpql or .sql file, so each Java file is self-contained.",
    "Projection queries return jakarta.persistence.Query, as the input does; findCarriers returns TypedQuery<ShopCarrier>.",
    "No tool, web source, repository or saved context was used; nothing was run or read from any computer."
  ]
}
```