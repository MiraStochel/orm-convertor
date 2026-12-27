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

    public ShopCustomer() {
    }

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

    public ShopOrder() {
    }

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

    public ShopOrderLine() {
    }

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

    public ShopOrderLineAllocation() {
    }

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

    public ShopProduct() {
    }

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

    public ShopCarrier() {
    }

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
@Converter(autoApply = false)
public class CarrierCodeConverter implements AttributeConverter<String, String> {
    private static final int WIDTH = 5;

    public CarrierCodeConverter() {
    }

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
                from ShopProduct p
                join ShopOrderLine ol on ol.ProductId = p.ProductId
                group by p.ProductId
                having min(ol.UnitPrice) < 100
                """);
    }
}
```

FILE: findProductsWithCheapLines.jpql | JpqlQuery
```jpql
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
                from ShopProduct p
                join ShopOrderLine ol on ol.ProductId = p.ProductId
                group by p.ProductId, p.ProductName
                having count(distinct ol.UnitPrice) > 1
                """);
    }
}
```

FILE: findProductsWithVaryingPrices.jpql | JpqlQuery
```jpql
select p.ProductId as ProductId, p.ProductName as ProductName
from ShopProduct p
join ShopOrderLine ol on ol.ProductId = p.ProductId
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
                            when function('LEN', c.Notes) > 10 then concat(c.Name, ' (see notes)')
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
            when function('LEN', c.Notes) > 10 then concat(c.Name, ' (see notes)')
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
                SELECT ol.[LineNumber] AS [LineNumber], p.[ProductName] AS [ProductName], a.[AllocationId] AS [AllocationId]
                FROM [{{schema}}].[ShopOrderLines] AS ol
                INNER JOIN [{{schema}}].[ShopProducts] AS p ON p.[ProductId] = ol.[ProductId]
                LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] AS a ON a.[CompanyId] = ol.[CompanyId]
                    AND a.[OrderId] = ol.[OrderId]
                    AND a.[LineNumber] = ol.[LineNumber]
                    AND p.[IsDiscontinued] = 0
                """);
    }
}
```

FILE: findLineAllocations.sql | SqlQuery
```sql
SELECT ol.[LineNumber] AS [LineNumber], p.[ProductName] AS [ProductName], a.[AllocationId] AS [AllocationId]
FROM [{{schema}}].[ShopOrderLines] AS ol
INNER JOIN [{{schema}}].[ShopProducts] AS p ON p.[ProductId] = ol.[ProductId]
LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] AS a ON a.[CompanyId] = ol.[CompanyId]
    AND a.[OrderId] = ol.[OrderId]
    AND a.[LineNumber] = ol.[LineNumber]
    AND p.[IsDiscontinued] = 0
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address as account context; it was not used.",
    "The interface supplied environment details (working directory, platform, shell, OS version, current date, model name) and general agent instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of EclipseLink's behaviour.",
    "EclipseLink trims trailing blanks of CHAR columns when reading, while Hibernate returns CHAR(5) values padded. The added class CarrierCodeConverter (a jakarta.persistence @Converter, delivered under the role JavaEntity) pads ShopCarrier.Code back to 5 characters, for the entity and for the projection. It is assumed that the caller registers it, as the environment lists classes marked @Converter.",
    "FindLineAllocations is native SQL because the ON condition of the left join refers to a third entity (p.IsDiscontinued), and EclipseLink might not place that table before the outer join in the FROM clause. It therefore has an SqlQuery file and no JpqlQuery file.",
    "FindCustomerLines writes its two inner joins as a list of range variables with the join conditions in WHERE; for inner joins the rows are the same.",
    "FindLineVolumes and FindCustomerLabels flatten the nested CASE expressions into further WHEN branches, evaluated in the same order with the same results.",
    "FindCustomerLabels calls LEN through FUNCTION, on the assumption that Hibernate's length() renders as LEN on SQL Server; trailing blanks are not counted in either.",
    "FindProductLabels uses the T-SQL function CONCAT through FUNCTION, which converts the INT ProductId to text implicitly, instead of cast(... as String), whose rendering by EclipseLink on SQL Server was uncertain. ProductName and ProductId are NOT NULL, so null handling does not differ.",
    "FindProductsWithVaryingPrices writes the HAVING comparison as count(...) > 1 instead of 1 < count(...), which is equivalent.",
    "No query has an ORDER BY in the input, so none was added and row order is taken as unspecified.",
    "The getters of the boolean fields IsCancelled and IsDiscontinued are named getIsCancelled and getIsDiscontinued.",
    "The .jpql and .sql files are named after the query methods, in lower camel case, reading 'MethodName.jpql' as the name of the method."
  ]
}
```