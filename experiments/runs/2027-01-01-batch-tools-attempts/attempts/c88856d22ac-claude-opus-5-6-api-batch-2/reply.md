FILE: PaddedCodeConverter.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

/**
 * EclipseLink trims the trailing blanks of a CHAR column when it reads it; this converter
 * restores the full width of the CHAR(5) column.
 */
@Converter(autoApply = false)
public class PaddedCodeConverter implements AttributeConverter<String, String> {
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
    @Convert(converter = PaddedCodeConverter.class)
    private String Code;

    @Column(name = "Name", nullable = false)
    private String Name;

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

FILE: FindProductsWithCheapLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithCheapLines {
    // ShopOrderLine stands first in FROM: EclipseLink resolves the aggregate in HAVING
    // against the first root of the query.
    public static Query findProductsWithCheapLines(EntityManager em) {
        return em.createQuery("""
                select p.ProductId as ProductId, count(ol.LineNumber) as Lines
                from ShopOrderLine ol
                join ShopProduct p on ol.ProductId = p.ProductId
                group by p.ProductId
                having min(ol.UnitPrice) < 100
                """);
    }
}
```

FILE: FindProductsWithCheapLines.jpql | JpqlQuery
```jpql
select p.ProductId as ProductId, count(ol.LineNumber) as Lines
from ShopOrderLine ol
join ShopProduct p on ol.ProductId = p.ProductId
group by p.ProductId
having min(ol.UnitPrice) < 100
```

FILE: FindPremiumOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPremiumOrders {
    // ShopProduct stands first in FROM: EclipseLink resolves the aggregate in HAVING
    // against the first root of the query.
    public static Query findPremiumOrders(EntityManager em) {
        return em.createQuery("""
                select ol.CompanyId as CompanyId, ol.OrderId as OrderId, count(ol.LineNumber) as Lines
                from ShopProduct p, ShopOrderLine ol
                where p.ProductId = ol.ProductId
                group by ol.CompanyId, ol.OrderId
                having min(p.UnitPrice) >= 100
                """);
    }
}
```

FILE: FindPremiumOrders.jpql | JpqlQuery
```jpql
select ol.CompanyId as CompanyId, ol.OrderId as OrderId, count(ol.LineNumber) as Lines
from ShopProduct p, ShopOrderLine ol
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
    // ShopOrderLine stands first in FROM: EclipseLink resolves the aggregate in HAVING
    // against the first root of the query.
    public static Query findProductsWithVaryingPrices(EntityManager em) {
        return em.createQuery("""
                select p.ProductId as ProductId, p.ProductName as ProductName
                from ShopOrderLine ol
                join ShopProduct p on ol.ProductId = p.ProductId
                group by p.ProductId, p.ProductName
                having count(distinct ol.UnitPrice) > 1
                """);
    }
}
```

FILE: FindProductsWithVaryingPrices.jpql | JpqlQuery
```jpql
select p.ProductId as ProductId, p.ProductName as ProductName
from ShopOrderLine ol
join ShopProduct p on ol.ProductId = p.ProductId
group by p.ProductId, p.ProductName
having count(distinct ol.UnitPrice) > 1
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

FILE: FindLineVolumes.jpql | JpqlQuery
```jpql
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
                            when length(c.Notes) > 10 then concat(c.Name, ' (', 'see notes', ')')
                            else concat(c.Name, ' (', c.Notes, ')')
                       end as Label
                from ShopCustomer c
                """);
    }
}
```

FILE: FindCustomerLabels.jpql | JpqlQuery
```jpql
select c.CustomerId as CustomerId,
       case when c.Notes is null then c.Name
            when length(c.Notes) > 10 then concat(c.Name, ' (', 'see notes', ')')
            else concat(c.Name, ' (', c.Notes, ')')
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
        return em.createQuery("""
                select c.CarrierId as CarrierId, c.Code as Code
                from ShopCarrier c
                """);
    }
}
```

FILE: FindCarrierCodes.jpql | JpqlQuery
```jpql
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

FILE: FindCarriers.jpql | JpqlQuery
```jpql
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
                from ShopOrder o
                join ShopCustomer c on c.CustomerId = o.CustomerId
                join ShopOrderLine ol on ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId
                where ol.Quantity > 8
                """);
    }
}
```

FILE: FindCustomerLines.jpql | JpqlQuery
```jpql
select c.Name as CustomerName, ol.Description as Description
from ShopOrder o
join ShopCustomer c on c.CustomerId = o.CustomerId
join ShopOrderLine ol on ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId
where ol.Quantity > 8
```

FILE: FindProductLabels.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductLabels {
    public static Query findProductLabels(EntityManager em) {
        return em.createQuery("""
                select p.ProductId as ProductId, concat(p.ProductName, ' #', cast(p.ProductId as varchar(12))) as Label
                from ShopProduct p
                """);
    }
}
```

FILE: FindProductLabels.jpql | JpqlQuery
```jpql
select p.ProductId as ProductId, concat(p.ProductName, ' #', cast(p.ProductId as varchar(12))) as Label
from ShopProduct p
```

FILE: FindLineAllocations.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineAllocations {
    // The condition on the product is a subquery: EclipseLink writes the inner join after the
    // outer join, so the ON clause of the outer join cannot refer to the alias p.
    public static Query findLineAllocations(EntityManager em) {
        return em.createQuery("""
                select ol.LineNumber as LineNumber, p.ProductName as ProductName, a.AllocationId as AllocationId
                from ShopOrderLine ol
                join ShopProduct p on p.ProductId = ol.ProductId
                left join ShopOrderLineAllocation a on a.CompanyId = ol.CompanyId and a.OrderId = ol.OrderId
                    and a.LineNumber = ol.LineNumber
                    and ol.ProductId in (select d.ProductId from ShopProduct d where d.IsDiscontinued = false)
                """);
    }
}
```

FILE: FindLineAllocations.jpql | JpqlQuery
```jpql
select ol.LineNumber as LineNumber, p.ProductName as ProductName, a.AllocationId as AllocationId
from ShopOrderLine ol
join ShopProduct p on p.ProductId = ol.ProductId
left join ShopOrderLineAllocation a on a.CompanyId = ol.CompanyId and a.OrderId = ol.OrderId
    and a.LineNumber = ol.LineNumber
    and ol.ProductId in (select d.ProductId from ShopProduct d where d.IsDiscontinued = false)
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every query agreed with the source in the check tool, but across three separate calls, the last two with shortened entity classes; this exact final document was not checked as a whole.",
    "EclipseLink trims trailing blanks of CHAR columns on reading, while the source returns the padded value. The added class PaddedCodeConverter pads ShopCarrier.Code back to 5 characters, for the entity and for the projection.",
    "EclipseLink resolved the aggregate in HAVING against the first root of the query and silently read UnitPrice from the wrong table. In findProductsWithCheapLines, findPremiumOrders and findProductsWithVaryingPrices the entity aggregated in HAVING therefore stands first in FROM; the inner joins are otherwise equivalent.",
    "In findProductsWithVaryingPrices '1 < count(distinct ...)' is written as the equivalent 'count(distinct ...) > 1'.",
    "EclipseLink generated invalid SQL for a CASE nested in a CASE, so findLineVolumes and findCustomerLabels use one flat CASE with the same branches in the same order of evaluation.",
    "The EclipseLink parser rejected a further JOIN after an ON clause with AND in findCustomerLines, so the join to ShopCustomer stands before the join to ShopOrderLine.",
    "EclipseLink passes the type name of CAST to the database unchanged, so 'cast(... as String)' became 'cast(... as varchar(12))', which is wide enough for every INT.",
    "In findLineAllocations the condition p.IsDiscontinued = false in the ON clause became a subquery on ShopProduct, because EclipseLink writes the inner-joined table after the outer join, where its alias cannot be referenced. ProductId is the primary key, so the condition is equivalent.",
    "No query has an ORDER BY in the source, so the order of the rows is taken as not significant.",
    "Getters and setters were added for every mapped field; the getters of the boolean fields are named getIsCancelled and getIsDiscontinued."
  ]
}
```