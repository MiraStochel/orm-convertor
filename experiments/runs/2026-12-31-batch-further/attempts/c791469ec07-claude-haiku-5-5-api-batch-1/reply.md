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

    public void setCustomerId(Integer value) {
        CustomerId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String value) {
        Notes = value;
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
@IdClass(ShopOrder.ShopOrderKey.class)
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

    public void setCompanyId(Integer value) {
        CompanyId = value;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer value) {
        OrderId = value;
    }

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer value) {
        CustomerId = value;
    }

    public LocalDateTime getPlacedAt() {
        return PlacedAt;
    }

    public void setPlacedAt(LocalDateTime value) {
        PlacedAt = value;
    }

    public boolean isIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean value) {
        IsCancelled = value;
    }

    public static class ShopOrderKey implements Serializable {
        private Integer CompanyId;
        private Integer OrderId;

        public ShopOrderKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof ShopOrderKey other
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
@IdClass(ShopOrderLine.ShopOrderLineKey.class)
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
    private Integer Quantity;

    @Column(name = "UnitPrice", nullable = false)
    private BigDecimal UnitPrice;

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer value) {
        CompanyId = value;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer value) {
        OrderId = value;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer value) {
        LineNumber = value;
    }

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer value) {
        ProductId = value;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String value) {
        Description = value;
    }

    public Integer getQuantity() {
        return Quantity;
    }

    public void setQuantity(Integer value) {
        Quantity = value;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        UnitPrice = value;
    }

    public static class ShopOrderLineKey implements Serializable {
        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;

        public ShopOrderLineKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof ShopOrderLineKey other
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
@IdClass(ShopOrderLineAllocation.ShopOrderLineAllocationKey.class)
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
    private Integer AllocatedQuantity;

    @Column(name = "Notes")
    private String Notes;

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer value) {
        CompanyId = value;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer value) {
        OrderId = value;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer value) {
        LineNumber = value;
    }

    public Integer getAllocationId() {
        return AllocationId;
    }

    public void setAllocationId(Integer value) {
        AllocationId = value;
    }

    public Integer getAllocatedQuantity() {
        return AllocatedQuantity;
    }

    public void setAllocatedQuantity(Integer value) {
        AllocatedQuantity = value;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String value) {
        Notes = value;
    }

    public static class ShopOrderLineAllocationKey implements Serializable {
        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;
        private Integer AllocationId;

        public ShopOrderLineAllocationKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof ShopOrderLineAllocationKey other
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

    public void setProductId(Integer value) {
        ProductId = value;
    }

    public String getProductName() {
        return ProductName;
    }

    public void setProductName(String value) {
        ProductName = value;
    }

    public String getSku() {
        return Sku;
    }

    public void setSku(String value) {
        Sku = value;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        UnitPrice = value;
    }

    public boolean isIsDiscontinued() {
        return IsDiscontinued;
    }

    public void setIsDiscontinued(boolean value) {
        IsDiscontinued = value;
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
    private Integer CarrierId;

    @Column(name = "Code", nullable = false)
    private String Code;

    @Column(name = "Name", nullable = false)
    private String Name;

    public Integer getCarrierId() {
        return CarrierId;
    }

    public void setCarrierId(Integer value) {
        CarrierId = value;
    }

    public String getCode() {
        return Code;
    }

    public void setCode(String value) {
        Code = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }
}
```

FILE: FindProductsWithCheapLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindProductsWithCheapLines {

    public static Query findProductsWithCheapLines(EntityManager em) {
        return em.createNativeQuery("""
                SELECT p.ProductId AS ProductId, COUNT(*) AS Lines
                FROM [{{schema}}].[ShopProducts] AS p
                INNER JOIN [{{schema}}].[ShopOrderLines] AS ol ON ol.ProductId = p.ProductId
                GROUP BY p.ProductId
                HAVING MIN(ol.UnitPrice) < 100
                """);
    }
}
```

FILE: FindProductsWithCheapLines.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, COUNT(*) AS Lines
FROM [{{schema}}].[ShopProducts] AS p
INNER JOIN [{{schema}}].[ShopOrderLines] AS ol ON ol.ProductId = p.ProductId
GROUP BY p.ProductId
HAVING MIN(ol.UnitPrice) < 100
```

FILE: FindPremiumOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindPremiumOrders {

    public static Query findPremiumOrders(EntityManager em) {
        return em.createNativeQuery("""
                SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
                FROM [{{schema}}].[ShopOrderLines] AS ol, [{{schema}}].[ShopProducts] AS p
                WHERE p.ProductId = ol.ProductId
                GROUP BY ol.CompanyId, ol.OrderId
                HAVING MIN(p.UnitPrice) >= 100
                """);
    }
}
```

FILE: FindPremiumOrders.sql | SqlQuery
```sql
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
FROM [{{schema}}].[ShopOrderLines] AS ol, [{{schema}}].[ShopProducts] AS p
WHERE p.ProductId = ol.ProductId
GROUP BY ol.CompanyId, ol.OrderId
HAVING MIN(p.UnitPrice) >= 100
```

FILE: FindProductsWithVaryingPrices.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindProductsWithVaryingPrices {

    public static Query findProductsWithVaryingPrices(EntityManager em) {
        return em.createQuery("""
                select p.ProductId as ProductId, p.ProductName as ProductName
                from ShopProduct p
                inner join ShopOrderLine ol on ol.ProductId = p.ProductId
                group by p.ProductId, p.ProductName
                having count(distinct ol.UnitPrice) > 1
                """);
    }
}
```

FILE: FindProductsWithVaryingPrices.jpql | JpqlQuery
```jpql
select p.ProductId as ProductId, p.ProductName as ProductName
from ShopProduct p
inner join ShopOrderLine ol on ol.ProductId = p.ProductId
group by p.ProductId, p.ProductName
having count(distinct ol.UnitPrice) > 1
```

FILE: FindLineVolumes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindLineVolumes {

    public static Query findLineVolumes(EntityManager em) {
        return em.createQuery("""
                select ol.LineNumber as LineNumber,
                       case when ol.Quantity > 10 then 'bulk' when ol.Quantity > 5 then 'several' else 'single' end as Volume
                from ShopOrderLine ol
                """);
    }
}
```

FILE: FindLineVolumes.jpql | JpqlQuery
```jpql
select ol.LineNumber as LineNumber,
       case when ol.Quantity > 10 then 'bulk' when ol.Quantity > 5 then 'several' else 'single' end as Volume
from ShopOrderLine ol
```

FILE: FindCustomerLabels.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindCustomerLabels {

    public static Query findCustomerLabels(EntityManager em) {
        return em.createNativeQuery("""
                SELECT c.CustomerId AS CustomerId,
                       CASE WHEN c.Notes IS NULL THEN c.Name
                            ELSE c.Name + ' (' + CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END + ')'
                       END AS Label
                FROM [{{schema}}].[ShopCustomers] AS c
                """);
    }
}
```

FILE: FindCustomerLabels.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId,
       CASE WHEN c.Notes IS NULL THEN c.Name
            ELSE c.Name + ' (' + CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END + ')'
       END AS Label
FROM [{{schema}}].[ShopCustomers] AS c
```

FILE: FindCarriers.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class FindCarriers {

    public static TypedQuery<ShopCarrier> findCarriers(EntityManager em) {
        return em.createQuery("""
                select c from ShopCarrier c
                """, ShopCarrier.class);
    }
}
```

FILE: FindCarriers.jpql | JpqlQuery
```jpql
select c from ShopCarrier c
```

FILE: FindCustomerLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindCustomerLines {

    public static Query findCustomerLines(EntityManager em) {
        return em.createQuery("""
                select c.Name as CustomerName, ol.Description as Description
                from ShopOrder o
                inner join ShopOrderLine ol on ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId
                inner join ShopCustomer c on c.CustomerId = o.CustomerId
                where ol.Quantity > 8
                """);
    }
}
```

FILE: FindCustomerLines.jpql | JpqlQuery
```jpql
select c.Name as CustomerName, ol.Description as Description
from ShopOrder o
inner join ShopOrderLine ol on ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId
inner join ShopCustomer c on c.CustomerId = o.CustomerId
where ol.Quantity > 8
```

FILE: FindTopOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindTopOrders {

    public static Query findTopOrders(EntityManager em) {
        return em.createNativeQuery("""
                SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Value
                FROM [{{schema}}].[ShopOrderLines] AS ol
                GROUP BY ol.CompanyId, ol.OrderId
                ORDER BY Value DESC
                """);
    }
}
```

FILE: FindTopOrders.sql | SqlQuery
```sql
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Value
FROM [{{schema}}].[ShopOrderLines] AS ol
GROUP BY ol.CompanyId, ol.OrderId
ORDER BY Value DESC
```

FILE: FindLineAllocations.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindLineAllocations {

    public static Query findLineAllocations(EntityManager em) {
        return em.createQuery("""
                select ol.LineNumber as LineNumber, p.ProductName as ProductName, a.AllocationId as AllocationId
                from ShopOrderLine ol
                inner join ShopProduct p on p.ProductId = ol.ProductId
                left join ShopOrderLineAllocation a
                    on a.CompanyId = ol.CompanyId and a.OrderId = ol.OrderId and a.LineNumber = ol.LineNumber and p.IsDiscontinued = false
                """);
    }
}
```

FILE: FindLineAllocations.jpql | JpqlQuery
```jpql
select ol.LineNumber as LineNumber, p.ProductName as ProductName, a.AllocationId as AllocationId
from ShopOrderLine ol
inner join ShopProduct p on p.ProductId = ol.ProductId
left join ShopOrderLineAllocation a
    on a.CompanyId = ol.CompanyId and a.OrderId = ol.OrderId and a.LineNumber = ol.LineNumber and p.IsDiscontinued = false
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Query names follow the input file names: FindX.sql gives class FindX in FindX.java, method findX, and JPQL file FindX.jpql. The input carries no 'Query' suffix, so none is added.",
    "FindProductsWithCheapLines, FindPremiumOrders, FindCustomerLabels and FindTopOrders are native SQL (createNativeQuery) with their T-SQL kept, only the table names bracketed and schema-qualified. Reason: JPQL COUNT and SUM return Long and BigDecimal-typed values, while SQL Server returns int for COUNT and SUM of int, so the native form keeps the SQL Server result types; LEN (trailing-space semantics) and ORDER BY on a select alias cannot be reproduced reliably in JPQL.",
    "The Java string of each native query is the same text as its .sql file, written as a Java text block.",
    "FindCarriers returns ShopCarrier entities through a TypedQuery; CHAR(5) Code is read as the padded string the server returns.",
    "FindProductsWithVaryingPrices, FindLineVolumes, FindCustomerLines and FindLineAllocations are JPQL: their projected values are Integer, String or BigDecimal from the mapped columns, with no aggregate result.",
    "HAVING 1 < COUNT(DISTINCT x) is written as COUNT(DISTINCT x) > 1, which is the same condition.",
    "The nested CASE in FindLineVolumes is written as a flat WHEN chain; Quantity is NOT NULL, so both forms give the same value.",
    "The bit comparison p.IsDiscontinued = 0 is written as p.IsDiscontinued = false. In FindLineAllocations the condition stays inside the LEFT JOIN ON clause, as in the source, so it decides only whether an allocation matches and does not drop outer rows.",
    "Entities map only the columns: no relationship fields are mapped, the foreign keys are plain columns, and no fetch joins are used. The joins are JPQL joins on unrelated entities written with ON.",
    "Composite keys use @IdClass with a nested public static key class holding Serializable, equals and hashCode, as in the example. Only ShopCustomers has an identity generation annotation; it is not used by the queries.",
    "Integer is used for int columns, boolean for bit NOT NULL columns, BigDecimal for decimal columns, LocalDateTime for DATETIME2(3). Boolean accessors follow the example naming (isIsCancelled, isIsDiscontinued).",
    "Queries without ORDER BY (all but FindTopOrders) are compared as multisets; FindTopOrders keeps ORDER BY Value DESC, and ties in the sums are left to the server as in the source.",
    "Every table is referenced as schema {{schema}}, via the annotation schema attribute and via bracketed names in the native SQL; no default-schema reliance.",
    "EclipseLink's support for JPQL joins with ON clauses between unrelated entities, and for CASE in the select clause, is assumed, not verified; the translation was not executed.",
    "No tools, sources or outside context were used. The code was not compiled or run."
  ]
}
```