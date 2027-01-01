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

    @Column(name = "Name", length = 100, nullable = false, columnDefinition = "nvarchar(100)")
    private String Name;

    @Column(name = "Notes", length = 400, nullable = true, columnDefinition = "nvarchar(400)")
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
@IdClass(ShopOrder.ShopOrderId.class)
public class ShopOrder {

    @Id
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "PlacedAt", secondPrecision = 3, nullable = false)
    private LocalDateTime PlacedAt;

    @Column(name = "IsCancelled", nullable = false)
    private boolean IsCancelled;

    public static class ShopOrderId implements Serializable {
        private Integer CompanyId;
        private Integer OrderId;

        public ShopOrderId() {
        }

        public ShopOrderId(Integer CompanyId, Integer OrderId) {
            this.CompanyId = CompanyId;
            this.OrderId = OrderId;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof ShopOrderId other
                && Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(OrderId, other.OrderId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(CompanyId, OrderId);
        }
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

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int value) {
        this.CustomerId = value;
    }

    public LocalDateTime getPlacedAt() {
        return PlacedAt;
    }

    public void setPlacedAt(LocalDateTime value) {
        this.PlacedAt = value;
    }

    public boolean isIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean value) {
        this.IsCancelled = value;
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
@IdClass(ShopOrderLine.ShopOrderLineId.class)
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
    private int ProductId;

    @Column(name = "Description", length = 200, nullable = false, columnDefinition = "nvarchar(200)")
    private String Description;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @Column(name = "UnitPrice", precision = 18, scale = 4, nullable = false)
    private BigDecimal UnitPrice;

    public static class ShopOrderLineId implements Serializable {
        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;

        public ShopOrderLineId() {
        }

        public ShopOrderLineId(Integer CompanyId, Integer OrderId, Integer LineNumber) {
            this.CompanyId = CompanyId;
            this.OrderId = OrderId;
            this.LineNumber = LineNumber;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof ShopOrderLineId other
                && Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(OrderId, other.OrderId)
                && Objects.equals(LineNumber, other.LineNumber);
        }

        @Override
        public int hashCode() {
            return Objects.hash(CompanyId, OrderId, LineNumber);
        }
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

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int value) {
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
@IdClass(ShopOrderLineAllocation.ShopOrderLineAllocationId.class)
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

    @Column(name = "Notes", length = 400, nullable = true, columnDefinition = "nvarchar(400)")
    private String Notes;

    public static class ShopOrderLineAllocationId implements Serializable {
        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;
        private Integer AllocationId;

        public ShopOrderLineAllocationId() {
        }

        public ShopOrderLineAllocationId(Integer CompanyId, Integer OrderId, Integer LineNumber, Integer AllocationId) {
            this.CompanyId = CompanyId;
            this.OrderId = OrderId;
            this.LineNumber = LineNumber;
            this.AllocationId = AllocationId;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof ShopOrderLineAllocationId other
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

    @Column(name = "ProductName", length = 100, nullable = false, columnDefinition = "nvarchar(100)")
    private String ProductName;

    @Column(name = "Sku", length = 32, nullable = false)
    private String Sku;

    @Column(name = "UnitPrice", precision = 18, scale = 4, nullable = false)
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

    public boolean isIsDiscontinued() {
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

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Converter;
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
    @Convert(converter = ShopCarrier.FixedWidth5.class)
    private String Code;

    @Column(name = "Name", length = 50, nullable = false, columnDefinition = "nvarchar(50)")
    private String Name;

    @Converter
    public static class FixedWidth5 implements AttributeConverter<String, String> {
        @Override
        public String convertToDatabaseColumn(String value) {
            return value;
        }

        @Override
        public String convertToEntityAttribute(String value) {
            return value == null ? null : String.format("%-5s", value);
        }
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

FILE: FindProductsWithCheapLinesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindProductsWithCheapLinesQuery {
public static Query findProductsWithCheapLines(EntityManager em) {
    return em.createNativeQuery("""
        SELECT p.ProductId AS ProductId, COUNT(*) AS Lines
        FROM {{schema}}.ShopProducts AS p
        INNER JOIN {{schema}}.ShopOrderLines ol ON ol.ProductId = p.ProductId
        GROUP BY p.ProductId
        HAVING MIN(ol.UnitPrice) < 100
        """);
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, COUNT(*) AS Lines
FROM {{schema}}.ShopProducts AS p
INNER JOIN {{schema}}.ShopOrderLines ol ON ol.ProductId = p.ProductId
GROUP BY p.ProductId
HAVING MIN(ol.UnitPrice) < 100
```

FILE: FindPremiumOrdersQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindPremiumOrdersQuery {
public static Query findPremiumOrders(EntityManager em) {
    return em.createNativeQuery("""
        SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
        FROM {{schema}}.ShopOrderLines AS ol
        CROSS JOIN {{schema}}.ShopProducts p
        WHERE p.ProductId = ol.ProductId
        GROUP BY ol.CompanyId, ol.OrderId
        HAVING MIN(p.UnitPrice) >= 100
        """);
}
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
FROM {{schema}}.ShopOrderLines AS ol
CROSS JOIN {{schema}}.ShopProducts p
WHERE p.ProductId = ol.ProductId
GROUP BY ol.CompanyId, ol.OrderId
HAVING MIN(p.UnitPrice) >= 100
```

FILE: FindProductsWithVaryingPricesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindProductsWithVaryingPricesQuery {
public static Query findProductsWithVaryingPrices(EntityManager em) {
    return em.createNativeQuery("""
        SELECT p.ProductId AS ProductId, p.ProductName AS ProductName
        FROM {{schema}}.ShopProducts AS p
        INNER JOIN {{schema}}.ShopOrderLines ol ON ol.ProductId = p.ProductId
        GROUP BY p.ProductId, p.ProductName
        HAVING 1 < COUNT(DISTINCT ol.UnitPrice)
        """);
}
}
```

FILE: SqlQuery3.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName
FROM {{schema}}.ShopProducts AS p
INNER JOIN {{schema}}.ShopOrderLines ol ON ol.ProductId = p.ProductId
GROUP BY p.ProductId, p.ProductName
HAVING 1 < COUNT(DISTINCT ol.UnitPrice)
```

FILE: FindLineVolumesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindLineVolumesQuery {
public static Query findLineVolumes(EntityManager em) {
    return em.createQuery("""
        select ol.LineNumber as LineNumber, case when ol.Quantity > 10 then 'bulk' when ol.Quantity > 5 then 'several' else 'single' end as Volume
        from ShopOrderLine ol
        """);
}
}
```

FILE: JpqlQuery.jpql | JpqlQuery
```jpql
select ol.LineNumber as LineNumber, case when ol.Quantity > 10 then 'bulk' when ol.Quantity > 5 then 'several' else 'single' end as Volume
from ShopOrderLine ol
```

FILE: FindCustomerLabelsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindCustomerLabelsQuery {
public static Query findCustomerLabels(EntityManager em) {
    return em.createNativeQuery("""
        SELECT c.CustomerId AS CustomerId, CASE WHEN c.Notes IS NULL THEN c.Name ELSE c.Name + ' (' + CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END + ')' END AS Label
        FROM {{schema}}.ShopCustomers AS c
        """);
}
}
```

FILE: SqlQuery4.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, CASE WHEN c.Notes IS NULL THEN c.Name ELSE c.Name + ' (' + CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END + ')' END AS Label
FROM {{schema}}.ShopCustomers AS c
```

FILE: FindCarriersQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindCarriersQuery {
public static Query findCarriers(EntityManager em) {
    return em.createQuery("""
        select c.CarrierId as CarrierId, concat(c.Code, '') as Code, c.Name as Name
        from ShopCarrier c
        """);
}
}
```

FILE: JpqlQuery2.jpql | JpqlQuery
```jpql
select c.CarrierId as CarrierId, concat(c.Code, '') as Code, c.Name as Name
from ShopCarrier c
```

FILE: FindCustomerLinesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindCustomerLinesQuery {
public static Query findCustomerLines(EntityManager em) {
    return em.createQuery("""
        select c.Name as CustomerName, ol.Description as Description
        from ShopOrder o
            join ShopOrderLine ol on (ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId)
            join ShopCustomer c on c.CustomerId = o.CustomerId
        where ol.Quantity > 8
        """);
}
}
```

FILE: JpqlQuery3.jpql | JpqlQuery
```jpql
select c.Name as CustomerName, ol.Description as Description
from ShopOrder o
    join ShopOrderLine ol on (ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId)
    join ShopCustomer c on c.CustomerId = o.CustomerId
where ol.Quantity > 8
```

FILE: FindTopOrdersQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindTopOrdersQuery {
public static Query findTopOrders(EntityManager em) {
    return em.createQuery("""
        select ol.CompanyId as CompanyId, ol.OrderId as OrderId, sum(ol.Quantity * ol.UnitPrice) as Value_
        from ShopOrderLine ol
        group by ol.CompanyId, ol.OrderId
        order by Value_ desc
        """);
}
}
```

FILE: JpqlQuery4.jpql | JpqlQuery
```jpql
select ol.CompanyId as CompanyId, ol.OrderId as OrderId, sum(ol.Quantity * ol.UnitPrice) as Value_
from ShopOrderLine ol
group by ol.CompanyId, ol.OrderId
order by Value_ desc
```

FILE: FindLineAllocationsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindLineAllocationsQuery {
public static Query findLineAllocations(EntityManager em) {
    return em.createNativeQuery("""
        SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId
        FROM {{schema}}.ShopOrderLines AS ol
        INNER JOIN {{schema}}.ShopProducts p ON p.ProductId = ol.ProductId
        LEFT JOIN {{schema}}.ShopOrderLineAllocations a ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = 0
        """);
}
}
```

FILE: SqlQuery5.sql | SqlQuery
```sql
SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId
FROM {{schema}}.ShopOrderLines AS ol
INNER JOIN {{schema}}.ShopProducts p ON p.ProductId = ol.ProductId
LEFT JOIN {{schema}}.ShopOrderLineAllocations a ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = 0
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Supplied (ShopCustomer): Table name 'ShopCustomers' supplied by the database catalog.",
    "Supplied (ShopCustomer): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopCustomer.CustomerId): Database type Integer supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.CustomerId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Name): Database type VarChar supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Name): Length 100 supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Notes): Database type VarChar supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Notes): Length 400 supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Notes): Nullability (NULL) supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer): Primary key (CustomerId) supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopOrder): Table name 'ShopOrders' supplied by the database catalog.",
    "Supplied (ShopOrder): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopOrder.CompanyId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.CompanyId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.OrderId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.OrderId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.CustomerId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.CustomerId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.PlacedAt): Database type Timestamp supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.PlacedAt): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.PlacedAt): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.IsCancelled): Database type Boolean supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.IsCancelled): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder): Primary key (CompanyId, OrderId) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrderLine): Table name 'ShopOrderLines' supplied by the database catalog.",
    "Supplied (ShopOrderLine): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopOrderLine.CompanyId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.CompanyId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.OrderId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.OrderId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.LineNumber): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.LineNumber): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.ProductId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.ProductId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.Description): Database type VarChar supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.Description): Length 200 supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.Description): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.Quantity): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.Quantity): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.UnitPrice): Database type Decimal supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.UnitPrice): Precision and scale (18, 4) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.UnitPrice): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine): Primary key (CompanyId, OrderId, LineNumber) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLineAllocation): Table name 'ShopOrderLineAllocations' supplied by the database catalog.",
    "Supplied (ShopOrderLineAllocation): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopOrderLineAllocation.CompanyId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.CompanyId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.OrderId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.OrderId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.LineNumber): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.LineNumber): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.AllocationId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.AllocationId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.AllocatedQuantity): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.AllocatedQuantity): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.Notes): Database type VarChar supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.Notes): Length 400 supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.Notes): Nullability (NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation): Primary key (CompanyId, OrderId, LineNumber, AllocationId) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopProduct): Table name 'ShopProducts' supplied by the database catalog.",
    "Supplied (ShopProduct): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopProduct.ProductId): Database type Integer supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductName): Database type VarChar supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductName): Length 100 supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.Sku): Database type VarChar supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.Sku): Length 32 supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.Sku): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.UnitPrice): Database type Decimal supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.UnitPrice): Precision and scale (18, 4) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.UnitPrice): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.IsDiscontinued): Database type Boolean supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.IsDiscontinued): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct): Primary key (ProductId) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopCarrier): Table name 'ShopCarriers' supplied by the database catalog.",
    "Supplied (ShopCarrier): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopCarrier.CarrierId): Database type Integer supplied by the database catalog from '{{schema}}.ShopCarriers'.",
    "Supplied (ShopCarrier.CarrierId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopCarriers'.",
    "Supplied (ShopCarrier.Code): Database type Char supplied by the database catalog from '{{schema}}.ShopCarriers'.",
    "Supplied (ShopCarrier.Code): Length 5 supplied by the database catalog from '{{schema}}.ShopCarriers'.",
    "Supplied (ShopCarrier.Code): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopCarriers'.",
    "Supplied (ShopCarrier.Name): Database type VarChar supplied by the database catalog from '{{schema}}.ShopCarriers'.",
    "Supplied (ShopCarrier.Name): Length 50 supplied by the database catalog from '{{schema}}.ShopCarriers'.",
    "Supplied (ShopCarrier.Name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopCarriers'.",
    "Supplied (ShopCarrier): Primary key (CarrierId) supplied by the database catalog from '{{schema}}.ShopCarriers'.",
    "Incompleteness (ShopOrder): The catalog states the foreign key FK_ShopOrders_ShopCustomers towards 'ShopCustomer', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ShopOrderLine): The catalog states the foreign key FK_ShopOrderLines_ShopOrders towards 'ShopOrder', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ShopOrderLine): The catalog states the foreign key FK_ShopOrderLines_ShopProducts towards 'ShopProduct', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ShopOrderLineAllocation): The catalog states the foreign key FK_ShopOrderLineAllocations_ShopOrderLines towards 'ShopOrderLine', but the entity has no navigation property of that type; the relation is not generated.",
    "Convention (ShopOrder, artifact JavaEntity): The source recorded no key class, so the key class of the composite key is named 'ShopOrderId' by convention (decision 077).",
    "Convention (ShopOrderLine, artifact JavaEntity): The source recorded no key class, so the key class of the composite key is named 'ShopOrderLineId' by convention (decision 077).",
    "Convention (ShopOrderLineAllocation, artifact JavaEntity): The source recorded no key class, so the key class of the composite key is named 'ShopOrderLineAllocationId' by convention (decision 077).",
    "Convention (ShopCarrier.Code, artifact JavaEntity): EclipseLink hands the value of the fixed-width column 'Code' over without the trailing spaces SQL pads it with; the artifact restores them with the nested converter ShopCarrier.FixedWidth5, which the persistence unit lists beside the entity. A value whose last character before the padding is a control character comes back with a space in its place, and under a collation with a multi-byte code page the width counts bytes, not characters; a session with shouldTrimStrings switched off (eclipselink.target-database-properties) leaves the converter nothing to do and the value exact (decision 169).",
    "Fallback (query FindProductsWithCheapLines, unit FindProductsWithCheapLines.sql, artifact JavaQuery): EclipseLink rebuilds the having clause on the root of the block when its first path is over another variable, so the paths over 'ol' would name the root's columns, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindPremiumOrders, unit FindPremiumOrders.sql, artifact JavaQuery): EclipseLink rebuilds the having clause on the root of the block when its first path is over another variable, so the paths over 'p' would name the root's columns, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindProductsWithVaryingPrices, unit FindProductsWithVaryingPrices.sql, artifact JavaQuery): EclipseLink rebuilds the having clause on the root of the block when its first path is over another variable, so the paths over 'ol' would name the root's columns, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindCustomerLabels, unit FindCustomerLabels.sql, artifact JavaQuery): EclipseLink moves the branches of a CASE into the CASE under its else, so the else '(((c.Name Concat  () Concat case when ComparisonCondition { Left = Length(c.Notes), Operator = GreaterThan, Right = 10, Escape = , Quantifier =  } then see notes else c.Notes end) Concat ))' would leave the outer CASE without a branch, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Convention (query FindCarriers, unit FindCarriers.sql, artifact JavaQuery): EclipseLink hands a fixed-width value over without the trailing spaces SQL pads it with; the projection of 'c.Code' is written as a concatenation with empty text, which reaches it as variable-width text and keeps the padding (decision 169).",
    "Fallback (query FindLineAllocations, unit FindLineAllocations.sql, artifact JavaQuery): EclipseLink writes the inner joins after the outer ones, so the condition of the outer join onto '{{schema}}.ShopOrderLineAllocations' would name 'p' before SQL Server has met it, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect."
  ]
}
```
