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

    public Integer getCustomerId() { return CustomerId; }
    public void setCustomerId(Integer customerId) { this.CustomerId = customerId; }

    public String getName() { return Name; }
    public void setName(String name) { this.Name = name; }

    public String getNotes() { return Notes; }
    public void setNotes(String notes) { this.Notes = notes; }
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

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer companyId) { this.CompanyId = companyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer orderId) { this.OrderId = orderId; }

    public Integer getCustomerId() { return CustomerId; }
    public void setCustomerId(Integer customerId) { this.CustomerId = customerId; }

    public LocalDateTime getPlacedAt() { return PlacedAt; }
    public void setPlacedAt(LocalDateTime placedAt) { this.PlacedAt = placedAt; }

    public boolean isIsCancelled() { return IsCancelled; }
    public void setIsCancelled(boolean isCancelled) { this.IsCancelled = isCancelled; }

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

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer companyId) { this.CompanyId = companyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer orderId) { this.OrderId = orderId; }

    public Integer getLineNumber() { return LineNumber; }
    public void setLineNumber(Integer lineNumber) { this.LineNumber = lineNumber; }

    public Integer getProductId() { return ProductId; }
    public void setProductId(Integer productId) { this.ProductId = productId; }

    public String getDescription() { return Description; }
    public void setDescription(String description) { this.Description = description; }

    public int getQuantity() { return Quantity; }
    public void setQuantity(int quantity) { this.Quantity = quantity; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.UnitPrice = unitPrice; }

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

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer companyId) { this.CompanyId = companyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer orderId) { this.OrderId = orderId; }

    public Integer getLineNumber() { return LineNumber; }
    public void setLineNumber(Integer lineNumber) { this.LineNumber = lineNumber; }

    public Integer getAllocationId() { return AllocationId; }
    public void setAllocationId(Integer allocationId) { this.AllocationId = allocationId; }

    public int getAllocatedQuantity() { return AllocatedQuantity; }
    public void setAllocatedQuantity(int allocatedQuantity) { this.AllocatedQuantity = allocatedQuantity; }

    public String getNotes() { return Notes; }
    public void setNotes(String notes) { this.Notes = notes; }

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

    public Integer getProductId() { return ProductId; }
    public void setProductId(Integer productId) { this.ProductId = productId; }

    public String getProductName() { return ProductName; }
    public void setProductName(String productName) { this.ProductName = productName; }

    public String getSku() { return Sku; }
    public void setSku(String sku) { this.Sku = sku; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.UnitPrice = unitPrice; }

    public boolean isIsDiscontinued() { return IsDiscontinued; }
    public void setIsDiscontinued(boolean isDiscontinued) { this.IsDiscontinued = isDiscontinued; }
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

    public Integer getCarrierId() { return CarrierId; }
    public void setCarrierId(Integer carrierId) { this.CarrierId = carrierId; }

    public String getCode() { return Code; }
    public void setCode(String code) { this.Code = code; }

    public String getName() { return Name; }
    public void setName(String name) { this.Name = name; }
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
                select p.ProductId as ProductId, count(ol.LineNumber) as Lines
                from ShopProduct p
                join ShopOrderLine ol on ol.ProductId = p.ProductId
                group by p.ProductId
                having min(ol.UnitPrice) < 100
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductsWithCheapLines.jpql | JpqlQuery
```
select p.ProductId as ProductId, count(ol.LineNumber) as Lines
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
        String jpql = """
                select ol.CompanyId as CompanyId, ol.OrderId as OrderId, count(ol.LineNumber) as Lines
                from ShopOrderLine ol, ShopProduct p
                where p.ProductId = ol.ProductId
                group by ol.CompanyId, ol.OrderId
                having min(p.UnitPrice) >= 100
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindPremiumOrders.jpql | JpqlQuery
```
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
        String jpql = """
                select p.ProductId as ProductId, p.ProductName as ProductName
                from ShopProduct p
                join ShopOrderLine ol on ol.ProductId = p.ProductId
                group by p.ProductId, p.ProductName
                having 1 < count(distinct ol.UnitPrice)
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductsWithVaryingPrices.jpql | JpqlQuery
```
select p.ProductId as ProductId, p.ProductName as ProductName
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
        String jpql = """
                select ol.LineNumber as LineNumber,
                       case when ol.Quantity > 10 then 'bulk'
                            else case when ol.Quantity > 5 then 'several' else 'single' end
                       end as Volume
                from ShopOrderLine ol
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindLineVolumes.jpql | JpqlQuery
```
select ol.LineNumber as LineNumber,
       case when ol.Quantity > 10 then 'bulk'
            else case when ol.Quantity > 5 then 'several' else 'single' end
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
        String jpql = """
                select c.CustomerId as CustomerId,
                       case when c.Notes is null then c.Name
                            else concat(concat(concat(c.Name, ' ('), case when length(c.Notes) > 10 then 'see notes' else c.Notes end), ')')
                       end as Label
                from ShopCustomer c
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerLabels.jpql | JpqlQuery
```
select c.CustomerId as CustomerId,
       case when c.Notes is null then c.Name
            else concat(concat(concat(c.Name, ' ('), case when length(c.Notes) > 10 then 'see notes' else c.Notes end), ')')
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
        String jpql = """
                select c.CarrierId as CarrierId, c.Code as Code
                from ShopCarrier c
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCarrierCodes.jpql | JpqlQuery
```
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
        String jpql = """
                select c from ShopCarrier c
                """;
        return em.createQuery(jpql, ShopCarrier.class);
    }
}
```

FILE: FindCarriers.jpql | JpqlQuery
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
        String jpql = """
                select c.Name as CustomerName, ol.Description as Description
                from ShopOrder o
                join ShopOrderLine ol on ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId
                join ShopCustomer c on c.CustomerId = o.CustomerId
                where ol.Quantity > 8
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerLines.jpql | JpqlQuery
```
select c.Name as CustomerName, ol.Description as Description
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
        String jpql = """
                select p.ProductId as ProductId, concat(concat(p.ProductName, ' #'), cast(p.ProductId as String)) as Label
                from ShopProduct p
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductLabels.jpql | JpqlQuery
```
select p.ProductId as ProductId, concat(concat(p.ProductName, ' #'), cast(p.ProductId as String)) as Label
from ShopProduct p
```

FILE: FindLineAllocations.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineAllocations {
    public static Query findLineAllocations(EntityManager em) {
        String jpql = """
                select ol.LineNumber as LineNumber, p.ProductName as ProductName, a.AllocationId as AllocationId
                from ShopOrderLine ol
                join ShopProduct p on p.ProductId = ol.ProductId
                left join ShopOrderLineAllocation a on a.CompanyId = ol.CompanyId and a.OrderId = ol.OrderId
                    and a.LineNumber = ol.LineNumber and p.IsDiscontinued = false
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindLineAllocations.jpql | JpqlQuery
```
select ol.LineNumber as LineNumber, p.ProductName as ProductName, a.AllocationId as AllocationId
from ShopOrderLine ol
join ShopProduct p on p.ProductId = ol.ProductId
left join ShopOrderLineAllocation a on a.CompanyId = ol.CompanyId and a.OrderId = ol.OrderId
    and a.LineNumber = ol.LineNumber and p.IsDiscontinued = false
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity names are the unqualified class names (ShopCustomer, ShopOrder, ...), which is the default entity name in both Hibernate and EclipseLink; the entity classes are mapped with field access because @Id sits on the fields.",
    "The {{schema}} placeholder is written unchanged as the schema of every @Table annotation.",
    "Composite keys keep the @IdClass pattern and the nested public static id classes of the input, with the same field names and types as the entity id attributes; the id classes have no accessors because they are not entity mapped fields.",
    "Getters and setters follow JavaBeans naming: boolean fields IsCancelled and IsDiscontinued use isIsCancelled/setIsCancelled and isIsDiscontinued/setIsDiscontinued; other fields use get/set with the field name.",
    "Column annotations (length, nullable, columnDefinition) are kept as in the input; no precision or scale was added to the DECIMAL(18,4) columns because the input did not state them.",
    "Each Java query file embeds the JPQL text in a text block and passes it to em.createQuery; the separate .jpql file holds the same text. No query is native SQL, so no SqlQuery file is written.",
    "The variadic concat calls of FindCustomerLabels and FindProductLabels are written as nested two-argument concat calls, which yields the same string values and avoids relying on variadic concat support in EclipseLink.",
    "The JPQL cast(p.ProductId as String) of FindProductLabels is kept; it is an unverified assumption that EclipseLink 5.0.0 accepts CAST in JPQL and renders it as a string conversion on SQL Server. If it does not, this query is the one that would fail to parse.",
    "count() results are Long in both Hibernate and EclipseLink, so the count columns of FindProductsWithCheapLines and FindPremiumOrders compare equal.",
    "Entity joins with an ON clause between unrelated entities (join ShopOrderLine ol on ..., left join ShopOrderLineAllocation a on ...) are assumed to be supported by EclipseLink 5.0.0 with Jakarta Persistence 3.2, and the boolean literal false is assumed to compare correctly against the SQL Server BIT column.",
    "CHAR(5) Code values are returned padded to five characters by SQL Server and are read as String in both providers; no trimming was added.",
    "The query methods and their return types (Query, or TypedQuery<ShopCarrier> for findCarriers) are kept as in the input; the id-class and entity field names are kept as in the input."
  ]
}
```