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
    private int Quantity;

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

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int value) {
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
    private int AllocatedQuantity;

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

    public int getAllocatedQuantity() {
        return AllocatedQuantity;
    }

    public void setAllocatedQuantity(int value) {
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

    @Column(name = "Code", nullable = false, length = 5)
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

FILE: FindProductsWithCheapLinesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindProductsWithCheapLinesQuery {

    public static Query findProductsWithCheapLines(EntityManager em) {
        return em.createQuery(
                "select p.ProductId as ProductId, count(ol.LineNumber) as Lines "
                + "from ShopProduct p "
                + "inner join ShopOrderLine ol on ol.ProductId = p.ProductId "
                + "group by p.ProductId "
                + "having min(ol.UnitPrice) < 100");
    }
}
```

FILE: FindProductsWithCheapLines.jpql | JpqlQuery
```jpql
select p.ProductId as ProductId, count(ol.LineNumber) as Lines
from ShopProduct p
inner join ShopOrderLine ol on ol.ProductId = p.ProductId
group by p.ProductId
having min(ol.UnitPrice) < 100
```

FILE: FindPremiumOrdersQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindPremiumOrdersQuery {

    public static Query findPremiumOrders(EntityManager em) {
        return em.createQuery(
                "select ol.CompanyId as CompanyId, ol.OrderId as OrderId, count(ol.LineNumber) as Lines "
                + "from ShopOrderLine ol, ShopProduct p "
                + "where p.ProductId = ol.ProductId "
                + "group by ol.CompanyId, ol.OrderId "
                + "having min(p.UnitPrice) >= 100");
    }
}
```

FILE: FindPremiumOrders.jpql | JpqlQuery
```jpql
select ol.CompanyId as CompanyId, ol.OrderId as OrderId, count(ol.LineNumber) as Lines
from ShopOrderLine ol, ShopProduct p
where p.ProductId = ol.ProductId
group by ol.CompanyId, ol.OrderId
having min(p.UnitPrice) >= 100
```

FILE: FindProductsWithVaryingPricesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindProductsWithVaryingPricesQuery {

    public static Query findProductsWithVaryingPrices(EntityManager em) {
        return em.createQuery(
                "select p.ProductId as ProductId, p.ProductName as ProductName "
                + "from ShopProduct p "
                + "inner join ShopOrderLine ol on ol.ProductId = p.ProductId "
                + "group by p.ProductId, p.ProductName "
                + "having count(distinct ol.UnitPrice) > 1");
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

FILE: FindLineVolumesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindLineVolumesQuery {

    public static Query findLineVolumes(EntityManager em) {
        return em.createQuery(
                "select ol.LineNumber as LineNumber, "
                + "case when ol.Quantity > 10 then 'bulk' when ol.Quantity > 5 then 'several' else 'single' end as Volume "
                + "from ShopOrderLine ol");
    }
}
```

FILE: FindLineVolumes.jpql | JpqlQuery
```jpql
select ol.LineNumber as LineNumber,
       case when ol.Quantity > 10 then 'bulk' when ol.Quantity > 5 then 'several' else 'single' end as Volume
from ShopOrderLine ol
```

FILE: FindCustomerLabelsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindCustomerLabelsQuery {

    public static Query findCustomerLabels(EntityManager em) {
        return em.createQuery(
                "select c.CustomerId as CustomerId, "
                + "case when c.Notes is null then c.Name "
                + "when function('LEN', c.Notes) > 10 then concat(c.Name, ' (see notes)') "
                + "else concat(c.Name, ' (', c.Notes, ')') end as Label "
                + "from ShopCustomer c");
    }
}
```

FILE: FindCustomerLabels.jpql | JpqlQuery
```jpql
select c.CustomerId as CustomerId,
       case when c.Notes is null then c.Name
            when function('LEN', c.Notes) > 10 then concat(c.Name, ' (see notes)')
            else concat(c.Name, ' (', c.Notes, ')') end as Label
from ShopCustomer c
```

FILE: FindCarriersQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class FindCarriersQuery {

    @SuppressWarnings("unchecked")
    public static TypedQuery<ShopCarrier> findCarriers(EntityManager em) {
        return (TypedQuery<ShopCarrier>) em.createNativeQuery(
                "SELECT c.CarrierId AS CarrierId, CAST(c.Code AS VARCHAR(5)) AS Code, c.Name AS Name "
                + "FROM {{schema}}.ShopCarriers AS c",
                ShopCarrier.class);
    }
}
```

FILE: FindCarriers.sql | SqlQuery
```sql
SELECT c.CarrierId AS CarrierId, CAST(c.Code AS VARCHAR(5)) AS Code, c.Name AS Name
FROM {{schema}}.ShopCarriers AS c
```

FILE: FindCustomerLinesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindCustomerLinesQuery {

    public static Query findCustomerLines(EntityManager em) {
        return em.createQuery(
                "select c.Name as CustomerName, ol.Description as Description "
                + "from ShopOrder o "
                + "inner join ShopOrderLine ol on ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId "
                + "inner join ShopCustomer c on c.CustomerId = o.CustomerId "
                + "where ol.Quantity > 8");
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

FILE: FindTopOrdersQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindTopOrdersQuery {

    public static Query findTopOrders(EntityManager em) {
        return em.createQuery(
                "select ol.CompanyId as CompanyId, ol.OrderId as OrderId, sum(ol.Quantity * ol.UnitPrice) as TotalValue "
                + "from ShopOrderLine ol "
                + "group by ol.CompanyId, ol.OrderId "
                + "order by TotalValue desc");
    }
}
```

FILE: FindTopOrders.jpql | JpqlQuery
```jpql
select ol.CompanyId as CompanyId, ol.OrderId as OrderId, sum(ol.Quantity * ol.UnitPrice) as TotalValue
from ShopOrderLine ol
group by ol.CompanyId, ol.OrderId
order by TotalValue desc
```

FILE: FindLineAllocationsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindLineAllocationsQuery {

    public static Query findLineAllocations(EntityManager em) {
        return em.createQuery(
                "select ol.LineNumber as LineNumber, p.ProductName as ProductName, a.AllocationId as AllocationId "
                + "from ShopOrderLine ol "
                + "inner join ShopProduct p on p.ProductId = ol.ProductId "
                + "left join ShopOrderLineAllocation a "
                + "on a.CompanyId = ol.CompanyId and a.OrderId = ol.OrderId and a.LineNumber = ol.LineNumber and p.IsDiscontinued = false");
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
  "model": "Fable 5.2 (model ID claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder supplied by the interface that holds the user's e-mail address - ignored, not used and not reproduced.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name) - ignored, except for the model name reported above."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of EclipseLink, Jakarta Persistence and T-SQL only.",
    "findCarriers is a native query (FindCarriers.sql, no .jpql file). EclipseLink by default right-trims values of CHAR columns (DatabasePlatform.shouldTrimStrings), so a JPQL 'select c from ShopCarrier c' would return Code without the padding that Dapper returns for CHAR(5). CAST(c.Code AS VARCHAR(5)) keeps the trailing blanks and is not trimmed. The query still returns managed ShopCarrier entities.",
    "findCarriers declares TypedQuery<ShopCarrier> by casting the object returned by em.createNativeQuery(sql, ShopCarrier.class); EclipseLink's query implementation implements TypedQuery, so the cast holds at run time.",
    "A ShopCarrier loaded by another path (JPQL, em.find) would have Code right-trimmed by EclipseLink; only the supplied findCarriers query preserves the padding.",
    "COUNT(*) is written as count(ol.LineNumber): LineNumber is NOT NULL and the joins are inner joins, so the count is the same. JPQL returns it as Long where the source returns int; the value is equal.",
    "The select alias Value of FindTopOrders is renamed TotalValue because VALUE is a reserved identifier in JPQL; the ORDER BY uses that alias. No tie-breaker was added: the order of rows with equal values is undefined in the source as well.",
    "HAVING 1 < COUNT(DISTINCT ol.UnitPrice) is written as count(distinct ol.UnitPrice) > 1, which is the same predicate.",
    "The nested CASE of FindLineVolumes is flattened into one searched CASE with two WHEN branches; the branches are evaluated in the same order and give the same value for every row.",
    "The nested CASE of FindCustomerLabels is flattened into three branches (Notes is null / LEN(Notes) > 10 / otherwise), with ' (' + 'see notes' + ')' folded into the literal ' (see notes)'; the result is the same for every row.",
    "LEN is called as function('LEN', c.Notes) so that the generated SQL uses T-SQL LEN, which ignores trailing blanks as in the source.",
    "The + string concatenation is written as CONCAT; in the branches where it is used no operand can be NULL, so NULL handling does not differ whether EclipseLink emits + or CONCAT.",
    "p.IsDiscontinued = 0 is written as p.IsDiscontinued = false (the attribute is mapped as boolean over BIT) and stays inside the ON clause of the left join. It is assumed that EclipseLink renders both 'join Entity on' clauses as ANSI joins in the declared order.",
    "EclipseLink binds the literals of the JPQL as parameters (the default); string literals reach the server as nvarchar parameters, which does not change the returned values.",
    "Entities use field access with field names equal to the property names of the input (PascalCase), as in the worked example; key columns use Integer, boolean columns use boolean with getters named isIs..., DATETIME2(3) is mapped to LocalDateTime and DECIMAL(18,4) to BigDecimal.",
    "ShopCustomer.CustomerId is mapped with GenerationType.IDENTITY because the column is an IDENTITY column; the translation writes no data.",
    "Projection values come back as Java types (Integer, Long for counts, BigDecimal for the sum, String); it is assumed the caller compares them by value with the .NET values of the source."
  ]
}
```