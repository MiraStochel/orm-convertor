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

    public void setCustomerId(Integer CustomerId) {
        this.CustomerId = CustomerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String Notes) {
        this.Notes = Notes;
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

    public void setCompanyId(Integer CompanyId) {
        this.CompanyId = CompanyId;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer OrderId) {
        this.OrderId = OrderId;
    }

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer CustomerId) {
        this.CustomerId = CustomerId;
    }

    public LocalDateTime getPlacedAt() {
        return PlacedAt;
    }

    public void setPlacedAt(LocalDateTime PlacedAt) {
        this.PlacedAt = PlacedAt;
    }

    public boolean getIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean IsCancelled) {
        this.IsCancelled = IsCancelled;
    }

    public static class CustomerOrderId implements Serializable {
        public Integer CompanyId;
        public Integer OrderId;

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

    public void setCompanyId(Integer CompanyId) {
        this.CompanyId = CompanyId;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer OrderId) {
        this.OrderId = OrderId;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer LineNumber) {
        this.LineNumber = LineNumber;
    }

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer ProductId) {
        this.ProductId = ProductId;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String Description) {
        this.Description = Description;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int Quantity) {
        this.Quantity = Quantity;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal UnitPrice) {
        this.UnitPrice = UnitPrice;
    }

    public static class OrderLineId implements Serializable {
        public Integer CompanyId;
        public Integer OrderId;
        public Integer LineNumber;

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

    public void setCompanyId(Integer CompanyId) {
        this.CompanyId = CompanyId;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer OrderId) {
        this.OrderId = OrderId;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer LineNumber) {
        this.LineNumber = LineNumber;
    }

    public Integer getAllocationId() {
        return AllocationId;
    }

    public void setAllocationId(Integer AllocationId) {
        this.AllocationId = AllocationId;
    }

    public int getAllocatedQuantity() {
        return AllocatedQuantity;
    }

    public void setAllocatedQuantity(int AllocatedQuantity) {
        this.AllocatedQuantity = AllocatedQuantity;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String Notes) {
        this.Notes = Notes;
    }

    public static class OrderLineAllocationId implements Serializable {
        public Integer CompanyId;
        public Integer OrderId;
        public Integer LineNumber;
        public Integer AllocationId;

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

    public void setProductId(Integer ProductId) {
        this.ProductId = ProductId;
    }

    public String getProductName() {
        return ProductName;
    }

    public void setProductName(String ProductName) {
        this.ProductName = ProductName;
    }

    public String getSku() {
        return Sku;
    }

    public void setSku(String Sku) {
        this.Sku = Sku;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal UnitPrice) {
        this.UnitPrice = UnitPrice;
    }

    public boolean getIsDiscontinued() {
        return IsDiscontinued;
    }

    public void setIsDiscontinued(boolean IsDiscontinued) {
        this.IsDiscontinued = IsDiscontinued;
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

    @Column(name = "Code", length = 5, nullable = false, columnDefinition = "char(5)")
    private String Code;

    @Column(name = "Name", nullable = false)
    private String Name;

    public Integer getCarrierId() {
        return CarrierId;
    }

    public void setCarrierId(Integer CarrierId) {
        this.CarrierId = CarrierId;
    }

    public String getCode() {
        return Code;
    }

    public void setCode(String Code) {
        this.Code = Code;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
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
                select p.ProductId as ProductId, count(ol.LineNumber) as Lines
                from ShopProduct p, ShopOrderLine ol
                where ol.ProductId = p.ProductId
                group by p.ProductId
                having min(ol.UnitPrice) < 100
                """);
    }
}
```

FILE: findProductsWithCheapLines.jpql | JpqlQuery
```text
select p.ProductId as ProductId, count(ol.LineNumber) as Lines
from ShopProduct p, ShopOrderLine ol
where ol.ProductId = p.ProductId
group by p.ProductId
having min(ol.UnitPrice) < 100
```

FILE: FindPremiumOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPremiumOrders {
    public static Query findPremiumOrders(EntityManager em) {
        return em.createQuery("""
                select ol.CompanyId as CompanyId, ol.OrderId as OrderId, count(ol.LineNumber) as Lines
                from ShopOrderLine ol, ShopProduct p
                where p.ProductId = ol.ProductId
                group by ol.CompanyId, ol.OrderId
                having min(p.UnitPrice) >= 100
                """);
    }
}
```

FILE: findPremiumOrders.jpql | JpqlQuery
```text
select ol.CompanyId as CompanyId, ol.OrderId as OrderId, count(ol.LineNumber) as Lines
from ShopOrderLine ol, ShopProduct p
where p.ProductId = ol.ProductId
group by ol.CompanyId, ol.OrderId
having min(p.UnitPrice) >= 100
```

FILE: FindProductsWithVaryingPrices.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithVaryingPrices {
    public static Query findProductsWithVaryingPrices(EntityManager em) {
        return em.createQuery("""
                select p.ProductId as ProductId, p.ProductName as ProductName
                from ShopProduct p, ShopOrderLine ol
                where ol.ProductId = p.ProductId
                group by p.ProductId, p.ProductName
                having 1 < count(distinct ol.UnitPrice)
                """);
    }
}
```

FILE: findProductsWithVaryingPrices.jpql | JpqlQuery
```text
select p.ProductId as ProductId, p.ProductName as ProductName
from ShopProduct p, ShopOrderLine ol
where ol.ProductId = p.ProductId
group by p.ProductId, p.ProductName
having 1 < count(distinct ol.UnitPrice)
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
        return em.createNativeQuery("""
                SELECT c.CustomerId AS CustomerId,
                       CASE WHEN c.Notes IS NULL THEN c.Name
                            ELSE CONCAT(c.Name, N' (',
                                        CASE WHEN LEN(c.Notes) > 10 THEN N'see notes' ELSE c.Notes END,
                                        N')')
                       END AS Label
                FROM [{{schema}}].[ShopCustomers] c
                """);
    }
}
```

FILE: findCustomerLabels.jpql | JpqlQuery
```text
select c.CustomerId as CustomerId,
       case when c.Notes is null then c.Name
            else concat(concat(concat(c.Name, ' ('), case when length(c.Notes) > 10 then 'see notes' else c.Notes end), ')')
       end as Label
from ShopCustomer c
```

FILE: findCustomerLabels.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId,
       CASE WHEN c.Notes IS NULL THEN c.Name
            ELSE CONCAT(c.Name, N' (',
                        CASE WHEN LEN(c.Notes) > 10 THEN N'see notes' ELSE c.Notes END,
                        N')')
       END AS Label
FROM [{{schema}}].[ShopCustomers] c
```

FILE: FindCarrierCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCarrierCodes {
    public static Query findCarrierCodes(EntityManager em) {
        return em.createQuery("""
                select c.CarrierId as CarrierId, c.Code as Code
                from ShopCarrier c
                """);
    }
}
```

FILE: findCarrierCodes.jpql | JpqlQuery
```text
select c.CarrierId as CarrierId, c.Code as Code
from ShopCarrier c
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
                where ol.CompanyId = o.CompanyId
                  and ol.OrderId = o.OrderId
                  and c.CustomerId = o.CustomerId
                  and ol.Quantity > 8
                """);
    }
}
```

FILE: findCustomerLines.jpql | JpqlQuery
```text
select c.Name as CustomerName, ol.Description as Description
from ShopOrder o, ShopOrderLine ol, ShopCustomer c
where ol.CompanyId = o.CompanyId
  and ol.OrderId = o.OrderId
  and c.CustomerId = o.CustomerId
  and ol.Quantity > 8
```

FILE: FindProductLabels.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductLabels {
    public static Query findProductLabels(EntityManager em) {
        return em.createNativeQuery("""
                SELECT p.ProductId AS ProductId,
                       CONCAT(p.ProductName, N' #', CAST(p.ProductId AS VARCHAR(30))) AS Label
                FROM [{{schema}}].[ShopProducts] p
                """);
    }
}
```

FILE: findProductLabels.jpql | JpqlQuery
```text
select p.ProductId as ProductId,
       concat(concat(p.ProductName, ' #'), cast(p.ProductId as String)) as Label
from ShopProduct p
```

FILE: findProductLabels.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId,
       CONCAT(p.ProductName, N' #', CAST(p.ProductId AS VARCHAR(30))) AS Label
FROM [{{schema}}].[ShopProducts] p
```

FILE: FindLineAllocations.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineAllocations {
    public static Query findLineAllocations(EntityManager em) {
        return em.createNativeQuery("""
                SELECT ol.LineNumber AS LineNumber,
                       p.ProductName AS ProductName,
                       a.AllocationId AS AllocationId
                FROM [{{schema}}].[ShopOrderLines] ol
                INNER JOIN [{{schema}}].[ShopProducts] p
                    ON p.ProductId = ol.ProductId
                LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] a
                    ON a.CompanyId = ol.CompanyId
                   AND a.OrderId = ol.OrderId
                   AND a.LineNumber = ol.LineNumber
                   AND p.IsDiscontinued = 0
                """);
    }
}
```

FILE: findLineAllocations.jpql | JpqlQuery
```text
select ol.LineNumber as LineNumber, p.ProductName as ProductName, a.AllocationId as AllocationId
from ShopOrderLine ol
join ShopProduct p on p.ProductId = ol.ProductId
left join ShopOrderLineAllocation a on a.CompanyId = ol.CompanyId and a.OrderId = ol.OrderId
    and a.LineNumber = ol.LineNumber and p.IsDiscontinued = false
```

FILE: findLineAllocations.sql | SqlQuery
```sql
SELECT ol.LineNumber AS LineNumber,
       p.ProductName AS ProductName,
       a.AllocationId AS AllocationId
FROM [{{schema}}].[ShopOrderLines] ol
INNER JOIN [{{schema}}].[ShopProducts] p
    ON p.ProductId = ol.ProductId
LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] a
    ON a.CompanyId = ol.CompanyId
   AND a.OrderId = ol.OrderId
   AND a.LineNumber = ol.LineNumber
   AND p.IsDiscontinued = 0
```

REPORT:

```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The primary-key class fields were made public because the entities use field access and the primary-key classes must be usable by EclipseLink under field-access rules.",
    "Query source filenames use the exact lower-camel-case query method names, so findProductsWithCheapLines.jpql, findLineAllocations.sql, and so on.",
    "Inner entity joins supported by Hibernate were rewritten as equivalent JPQL cross joins with equality predicates in the WHERE clause.",
    "The nested CASE expression in FindLineVolumes was flattened to an equivalent searched CASE expression.",
    "Native SQL was used where the source relied on entity joins or SQL-Server-specific string/length/cast behavior, while retaining the corresponding JPQL text as a JpqlQuery file; the SQL statement is supplied as a SqlQuery file.",
    "The native SQL for FindLineAllocations uses bit literal 0 for the Boolean false condition on SQL Server.",
    "No table creation, alteration, deletion, schema generation, or validation is performed."
  ]
}
```