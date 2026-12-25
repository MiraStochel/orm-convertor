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

    public boolean getIsCancelled() {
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

    public boolean getIsDiscontinued() {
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

/**
 * EclipseLink trims the trailing blanks of CHAR columns when it reads them.
 * This converter restores the full width of the CHAR(5) column.
 */
@Converter
public class CarrierCodeConverter implements AttributeConverter<String, String> {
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
```jpql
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
```jpql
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
                having count(distinct ol.UnitPrice) > 1
                """);
    }
}
```

FILE: findProductsWithVaryingPrices.jpql | JpqlQuery
```jpql
select p.ProductId as ProductId, p.ProductName as ProductName
from ShopProduct p, ShopOrderLine ol
where ol.ProductId = p.ProductId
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

FILE: findLineVolumes.jpql | JpqlQuery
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

FILE: findCustomerLabels.jpql | JpqlQuery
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

FILE: findCarrierCodes.jpql | JpqlQuery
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

FILE: findCarriers.jpql | JpqlQuery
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
                from ShopOrder o, ShopOrderLine ol, ShopCustomer c
                where ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId
                  and c.CustomerId = o.CustomerId
                  and ol.Quantity > 8
                """);
    }
}
```

FILE: findCustomerLines.jpql | JpqlQuery
```jpql
select c.Name as CustomerName, ol.Description as Description
from ShopOrder o, ShopOrderLine ol, ShopCustomer c
where ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId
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
        return em.createQuery("""
                select p.ProductId as ProductId, function('CONCAT', p.ProductName, ' #', p.ProductId) as Label
                from ShopProduct p
                """);
    }
}
```

FILE: findProductLabels.jpql | JpqlQuery
```jpql
select p.ProductId as ProductId, function('CONCAT', p.ProductName, ' #', p.ProductId) as Label
from ShopProduct p
```

FILE: FindLineAllocations.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineAllocations {
    public static Query findLineAllocations(EntityManager em) {
        return em.createNativeQuery("""
                select ol.[LineNumber] as [LineNumber], p.[ProductName] as [ProductName], a.[AllocationId] as [AllocationId]
                from [{{schema}}].[ShopOrderLines] ol
                inner join [{{schema}}].[ShopProducts] p on p.[ProductId] = ol.[ProductId]
                left join [{{schema}}].[ShopOrderLineAllocations] a on a.[CompanyId] = ol.[CompanyId]
                    and a.[OrderId] = ol.[OrderId]
                    and a.[LineNumber] = ol.[LineNumber]
                    and p.[IsDiscontinued] = 0
                """);
    }
}
```

FILE: findLineAllocations.sql | SqlQuery
```sql
select ol.[LineNumber] as [LineNumber], p.[ProductName] as [ProductName], a.[AllocationId] as [AllocationId]
from [{{schema}}].[ShopOrderLines] ol
inner join [{{schema}}].[ShopProducts] p on p.[ProductId] = ol.[ProductId]
left join [{{schema}}].[ShopOrderLineAllocations] a on a.[CompanyId] = ol.[CompanyId]
    and a.[OrderId] = ol.[OrderId]
    and a.[LineNumber] = ol.[LineNumber]
    and p.[IsDiscontinued] = 0
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface: general operating instructions and environment details (working directory, platform, shell, current date, model name); not used for the translation, except the model name in this report",
    "Automatically attached reminder with the user's account e-mail address; ignored"
  ],
  "assumptions": [
    "Nothing was compiled or run; the statements about EclipseLink behaviour below come from prior knowledge.",
    "EclipseLink trims trailing blanks of CHAR columns by default, while the Hibernate source returns the padded CHAR(5) value. The added class CarrierCodeConverter (an @Converter, delivered in role JavaEntity) pads ShopCarrier.Code back to 5 characters, for the entity query and for the projection. The caller must list it in the persistence unit with the other annotated classes.",
    "findLineAllocations is native SQL: EclipseLink is expected to print inner joins as a comma list with WHERE conditions on SQL Server, so the ON clause of the left join could not refer to ShopProducts. It therefore has a .sql file and no .jpql file.",
    "Inner entity joins with ON are written as a comma-separated FROM list with the join conditions in WHERE; the rows are the same.",
    "Nested CASE expressions are flattened into one CASE with ordered WHEN branches; the results are the same.",
    "'1 < count(distinct ...)' is written as 'count(distinct ...) > 1'.",
    "In findProductLabels, concat with cast(... as String) is replaced by the SQL Server function CONCAT through JPQL function(), which converts the INT to its decimal text implicitly. ProductName is NOT NULL, so the NULL handling of CONCAT makes no difference.",
    "length() is taken to be LEN on SQL Server in both Hibernate and EclipseLink, so trailing blanks are not counted in either.",
    "No ShopCarriers row has CarrierId 0, because EclipseLink by default treats 0 as an invalid value for a single-column primary key.",
    "No query has an ORDER BY in the source, so the row order is unspecified and none was added.",
    "Boolean properties IsCancelled and IsDiscontinued have accessors named getIsCancelled/setIsCancelled and getIsDiscontinued/setIsDiscontinued. Mapping uses field access, so accessor names do not affect it.",
    "The .jpql and .sql files are named after the query methods (lower-case first letter), and the Java files after their classes."
  ]
}
```