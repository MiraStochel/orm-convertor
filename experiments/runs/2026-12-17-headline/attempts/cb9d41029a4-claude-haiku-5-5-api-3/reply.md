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

    public boolean isIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean IsCancelled) {
        this.IsCancelled = IsCancelled;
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

    public boolean isIsDiscontinued() {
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
                select p.ProductId, count(ol.LineNumber)
                from ShopProduct p
                join ShopOrderLine ol on ol.ProductId = p.ProductId
                group by p.ProductId
                having min(ol.UnitPrice) < 100
                """);
    }
}
```

FILE: findProductsWithCheapLines.jpql | JpqlQuery
```
select p.ProductId, count(ol.LineNumber)
from ShopProduct p
join ShopOrderLine ol on ol.ProductId = p.ProductId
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
                select ol.CompanyId, ol.OrderId, count(ol.LineNumber)
                from ShopOrderLine ol, ShopProduct p
                where p.ProductId = ol.ProductId
                group by ol.CompanyId, ol.OrderId
                having min(p.UnitPrice) >= 100
                """);
    }
}
```

FILE: findPremiumOrders.jpql | JpqlQuery
```
select ol.CompanyId, ol.OrderId, count(ol.LineNumber)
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
                select p.ProductId, p.ProductName
                from ShopProduct p
                join ShopOrderLine ol on ol.ProductId = p.ProductId
                group by p.ProductId, p.ProductName
                having 1 < count(distinct ol.UnitPrice)
                """);
    }
}
```

FILE: findProductsWithVaryingPrices.jpql | JpqlQuery
```
select p.ProductId, p.ProductName
from ShopProduct p
join ShopOrderLine ol on ol.ProductId = p.ProductId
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
                select ol.LineNumber,
                       case when ol.Quantity > 10 then 'bulk'
                            when ol.Quantity > 5 then 'several'
                            else 'single'
                       end
                from ShopOrderLine ol
                """);
    }
}
```

FILE: findLineVolumes.jpql | JpqlQuery
```
select ol.LineNumber,
       case when ol.Quantity > 10 then 'bulk'
            when ol.Quantity > 5 then 'several'
            else 'single'
       end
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
                select c.CustomerId,
                       case when c.Notes is null then c.Name
                            when length(c.Notes) > 10 then concat(c.Name, ' (see notes)')
                            else concat(concat(concat(c.Name, ' ('), c.Notes), ')')
                       end
                from ShopCustomer c
                """);
    }
}
```

FILE: findCustomerLabels.jpql | JpqlQuery
```
select c.CustomerId,
       case when c.Notes is null then c.Name
            when length(c.Notes) > 10 then concat(c.Name, ' (see notes)')
            else concat(concat(concat(c.Name, ' ('), c.Notes), ')')
       end
from ShopCustomer c
```

FILE: FindCarrierCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCarrierCodes {
    public static Query findCarrierCodes(EntityManager em) {
        return em.createQuery("""
                select c.CarrierId, c.Code
                from ShopCarrier c
                """);
    }
}
```

FILE: findCarrierCodes.jpql | JpqlQuery
```
select c.CarrierId, c.Code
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
```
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
                select c.Name, ol.Description
                from ShopOrder o
                join ShopOrderLine ol on ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId
                join ShopCustomer c on c.CustomerId = o.CustomerId
                where ol.Quantity > 8
                """);
    }
}
```

FILE: findCustomerLines.jpql | JpqlQuery
```
select c.Name, ol.Description
from ShopOrder o
join ShopOrderLine ol on ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId
join ShopCustomer c on c.CustomerId = o.CustomerId
where ol.Quantity > 8
```

FILE: FindProductLabels.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductLabels {
    public static Query findProductLabels(EntityManager em) {
        return em.createNativeQuery("""
                SELECT p.[ProductId] AS ProductId,
                       CONCAT(p.[ProductName], N' #', CAST(p.[ProductId] AS NVARCHAR(255))) AS Label
                FROM [{{schema}}].[ShopProducts] AS p
                """);
    }
}
```

FILE: findProductLabels.sql | SqlQuery
```sql
SELECT p.[ProductId] AS ProductId,
       CONCAT(p.[ProductName], N' #', CAST(p.[ProductId] AS NVARCHAR(255))) AS Label
FROM [{{schema}}].[ShopProducts] AS p
```

FILE: FindLineAllocations.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineAllocations {
    public static Query findLineAllocations(EntityManager em) {
        return em.createQuery("""
                select ol.LineNumber, p.ProductName, a.AllocationId
                from ShopOrderLine ol
                join ShopProduct p on p.ProductId = ol.ProductId
                left join ShopOrderLineAllocation a on a.CompanyId = ol.CompanyId and a.OrderId = ol.OrderId
                    and a.LineNumber = ol.LineNumber and p.IsDiscontinued = false
                """);
    }
}
```

FILE: findLineAllocations.jpql | JpqlQuery
```
select ol.LineNumber, p.ProductName, a.AllocationId
from ShopOrderLine ol
join ShopProduct p on p.ProductId = ol.ProductId
left join ShopOrderLineAllocation a on a.CompanyId = ol.CompanyId and a.OrderId = ol.OrderId
    and a.LineNumber = ol.LineNumber and p.IsDiscontinued = false
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not confirmed by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written literally in every @Table annotation and in the native SQL text.",
    "Result-variable aliases (AS name) were removed from the JPQL projections, because the caller reads rows by position and EclipseLink's acceptance of AS in the select list was not assumed. Column order is unchanged.",
    "FindLineVolumes: the nested CASE in the ELSE branch was flattened into one CASE with three WHEN/ELSE branches; the result is the same.",
    "FindCustomerLabels: the nested CASE inside concat and the four-argument concat were rewritten as a flat CASE with two-argument concat calls; for every row the result equals the source (NULL Notes gives Name, Notes longer than 10 characters gives 'Name (see notes)', otherwise 'Name (Notes)').",
    "FindCustomerLabels and the length() function: EclipseLink is assumed to render LENGTH on SQL Server as LEN, as Hibernate's SQL Server dialect does.",
    "FindProductLabels was written as native SQL (SqlQuery file findProductLabels.sql) because the JPQL cast(... as String) is not assumed to be supported by EclipseLink 5.0.0. The native query uses CONCAT, N' #' and CAST(... AS NVARCHAR(255)), which give the same text as the source.",
    "FindLineAllocations: the boolean literal false in the left-join ON clause is assumed to be rendered by EclipseLink as 0 on SQL Server (BIT). If it is not, this comparison would need a different form.",
    "Entity joins with ON clauses (JOIN ... ON and LEFT JOIN ... ON without relationships) are assumed to be supported by EclipseLink 5.0.0 as in JPA 3.x.",
    "Each JPQL text is inlined in its Java method as a text block and also written as the separate .jpql file; the Java code does not read the .jpql file at run time.",
    "The method names and file names follow the source: method findX in class FindX; the JPQL file is named after the method (findX.jpql); the SQL file is named findProductLabels.sql.",
    "For boolean properties IsCancelled and IsDiscontinued the getters are named isIsCancelled and isIsDiscontinued and the setters setIsCancelled and setIsDiscontinued.",
    "The nested IdClass classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) were kept unchanged, without getters or setters, because they are not mapped entities.",
    "ShopOrder.CustomerId stays a plain column mapping with no @ManyToOne relationship, as in the source; no relationships were added.",
    "The IDENTITY generation of ShopCustomer.CustomerId is assumed to work in EclipseLink on SQL Server with the default identity retrieval.",
    "The CHAR(5) column ShopCarrier.Code is returned padded to five characters, as the source returns it.",
    "No ORDER BY was added; the row order of each query is unspecified, as in the source.",
    "The entity classes were given getters and setters for every mapped field; no constructors beyond the default ones were added."
  ]
}
```