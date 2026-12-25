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

    @Convert(converter = ShopCarrierCodeConverter.class)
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

FILE: ShopCarrierCodeConverter.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

/**
 * EclipseLink trims the trailing blanks of CHAR columns when it reads them.
 * This converter restores the blanks of the CHAR(5) column ShopCarriers.Code.
 */
@Converter(autoApply = false)
public class ShopCarrierCodeConverter implements AttributeConverter<String, String> {

    private static final int LENGTH = 5;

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
                + "case when ol.Quantity > 10 then 'bulk' "
                + "when ol.Quantity > 5 then 'several' "
                + "else 'single' end as Volume "
                + "from ShopOrderLine ol");
    }
}
```

FILE: FindLineVolumes.jpql | JpqlQuery
```jpql
select ol.LineNumber as LineNumber,
case when ol.Quantity > 10 then 'bulk'
when ol.Quantity > 5 then 'several'
else 'single' end as Volume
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
                + "when length(c.Notes) > 10 then concat(c.Name, ' (see notes)') "
                + "else concat(c.Name, ' (', c.Notes, ')') end as Label "
                + "from ShopCustomer c");
    }
}
```

FILE: FindCustomerLabels.jpql | JpqlQuery
```jpql
select c.CustomerId as CustomerId,
case when c.Notes is null then c.Name
when length(c.Notes) > 10 then concat(c.Name, ' (see notes)')
else concat(c.Name, ' (', c.Notes, ')') end as Label
from ShopCustomer c
```

FILE: FindCarriersQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class FindCarriersQuery {

    public static TypedQuery<ShopCarrier> findCarriers(EntityManager em) {
        return em.createQuery(
                "select c from ShopCarrier c",
                ShopCarrier.class);
    }
}
```

FILE: FindCarriers.jpql | JpqlQuery
```jpql
select c from ShopCarrier c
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
                "select ol.CompanyId as CompanyId, ol.OrderId as OrderId, sum(ol.Quantity * ol.UnitPrice) as OrderValue "
                + "from ShopOrderLine ol "
                + "group by ol.CompanyId, ol.OrderId "
                + "order by OrderValue desc");
    }
}
```

FILE: FindTopOrders.jpql | JpqlQuery
```jpql
select ol.CompanyId as CompanyId, ol.OrderId as OrderId, sum(ol.Quantity * ol.UnitPrice) as OrderValue
from ShopOrderLine ol
group by ol.CompanyId, ol.OrderId
order by OrderValue desc
```

FILE: FindLineAllocationsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindLineAllocationsQuery {

    public static Query findLineAllocations(EntityManager em) {
        return em.createNativeQuery(
                "SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId "
                + "FROM {{schema}}.ShopOrderLines AS ol "
                + "INNER JOIN {{schema}}.ShopProducts AS p ON p.ProductId = ol.ProductId "
                + "LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a "
                + "ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = 0");
    }
}
```

FILE: FindLineAllocations.sql | SqlQuery
```sql
SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId
FROM {{schema}}.ShopOrderLines AS ol
INNER JOIN {{schema}}.ShopProducts AS p ON p.ProductId = ol.ProductId
LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a
ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = 0
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address in a system reminder; it was ignored.",
    "The interface supplied a system prompt with agent and environment information (working directory, platform, shell, model name, current date, guidance on time estimates and file handling); none of it was used for the translation, only the model name for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the statements about EclipseLink's behaviour come from prior knowledge.",
    "The query classes are named after the input files with the suffix Query, as in the worked example (FindCarriers.sql becomes FindCarriersQuery with the method findCarriers).",
    "EclipseLink trims the trailing blanks of CHAR columns on reading, while Dapper returns them. ShopCarriers.Code is CHAR(5), so the added class ShopCarrierCodeConverter (@Converter) pads the value back to 5 characters. It is given the role JavaEntity because no other role fits, and the caller is expected to register it with the persistence unit.",
    "FindLineAllocations is native SQL: the ON condition of its LEFT JOIN refers to the inner-joined product, and EclipseLink may print inner entity joins as comma-separated tables after the outer join, which would put the product alias out of scope in T-SQL.",
    "COUNT(*) is written as count(ol.LineNumber); LineNumber is NOT NULL and the joins are inner, so the counts are equal. EclipseLink returns the count as Long.",
    "The nested CASE expressions of FindLineVolumes and FindCustomerLabels are flattened into equivalent WHEN branches of one CASE.",
    "length() is assumed to be printed as LEN on SQL Server, so trailing blanks are not counted, as in the source query.",
    "HAVING 1 < COUNT(DISTINCT ...) is written with its operands swapped, as count(distinct ...) > 1.",
    "The alias Value of FindTopOrders is renamed OrderValue because VALUE is a reserved identifier in JPQL; the position of the column in the row is unchanged.",
    "FindTopOrders orders by the value only, as the source does; the order of rows with equal values is undefined in both versions, and no tie-breaker was added.",
    "Foreign keys are mapped as plain columns without relationships, as in the input classes."
  ]
}
```