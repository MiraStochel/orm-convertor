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

    // EclipseLink trims the trailing blanks of CHAR columns; the converter restores them.
    @Convert(converter = Char5Converter.class)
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

FILE: Char5Converter.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

/**
 * Pads a value read from a CHAR(5) column back to its full width,
 * because EclipseLink removes the trailing blanks of CHAR columns by default.
 */
@Converter
public class Char5Converter implements AttributeConverter<String, String> {
    private static final int WIDTH = 5;

    public Char5Converter() {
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
        return em.createNativeQuery("""
                SELECT p.[ProductId] AS [ProductId], COUNT_BIG(ol.[LineNumber]) AS [Lines]
                FROM [{{schema}}].[ShopProducts] AS p
                INNER JOIN [{{schema}}].[ShopOrderLines] AS ol ON ol.[ProductId] = p.[ProductId]
                GROUP BY p.[ProductId]
                HAVING MIN(ol.[UnitPrice]) < 100
                """);
    }
}
```

FILE: FindProductsWithCheapLines.sql | SqlQuery
```sql
SELECT p.[ProductId] AS [ProductId], COUNT_BIG(ol.[LineNumber]) AS [Lines]
FROM [{{schema}}].[ShopProducts] AS p
INNER JOIN [{{schema}}].[ShopOrderLines] AS ol ON ol.[ProductId] = p.[ProductId]
GROUP BY p.[ProductId]
HAVING MIN(ol.[UnitPrice]) < 100
```

FILE: FindPremiumOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPremiumOrders {
    public static Query findPremiumOrders(EntityManager em) {
        return em.createNativeQuery("""
                SELECT ol.[CompanyId] AS [CompanyId], ol.[OrderId] AS [OrderId], COUNT_BIG(ol.[LineNumber]) AS [Lines]
                FROM [{{schema}}].[ShopOrderLines] AS ol
                INNER JOIN [{{schema}}].[ShopProducts] AS p ON p.[ProductId] = ol.[ProductId]
                GROUP BY ol.[CompanyId], ol.[OrderId]
                HAVING MIN(p.[UnitPrice]) >= 100
                """);
    }
}
```

FILE: FindPremiumOrders.sql | SqlQuery
```sql
SELECT ol.[CompanyId] AS [CompanyId], ol.[OrderId] AS [OrderId], COUNT_BIG(ol.[LineNumber]) AS [Lines]
FROM [{{schema}}].[ShopOrderLines] AS ol
INNER JOIN [{{schema}}].[ShopProducts] AS p ON p.[ProductId] = ol.[ProductId]
GROUP BY ol.[CompanyId], ol.[OrderId]
HAVING MIN(p.[UnitPrice]) >= 100
```

FILE: FindProductsWithVaryingPrices.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithVaryingPrices {
    public static Query findProductsWithVaryingPrices(EntityManager em) {
        return em.createNativeQuery("""
                SELECT p.[ProductId] AS [ProductId], p.[ProductName] AS [ProductName]
                FROM [{{schema}}].[ShopProducts] AS p
                INNER JOIN [{{schema}}].[ShopOrderLines] AS ol ON ol.[ProductId] = p.[ProductId]
                GROUP BY p.[ProductId], p.[ProductName]
                HAVING 1 < COUNT_BIG(DISTINCT ol.[UnitPrice])
                """);
    }
}
```

FILE: FindProductsWithVaryingPrices.sql | SqlQuery
```sql
SELECT p.[ProductId] AS [ProductId], p.[ProductName] AS [ProductName]
FROM [{{schema}}].[ShopProducts] AS p
INNER JOIN [{{schema}}].[ShopOrderLines] AS ol ON ol.[ProductId] = p.[ProductId]
GROUP BY p.[ProductId], p.[ProductName]
HAVING 1 < COUNT_BIG(DISTINCT ol.[UnitPrice])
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
                            when length(c.Notes) > 10 then concat(c.Name, ' (see notes)')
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
            when length(c.Notes) > 10 then concat(c.Name, ' (see notes)')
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
                from ShopOrder o, ShopOrderLine ol, ShopCustomer c
                where ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId
                    and c.CustomerId = o.CustomerId
                    and ol.Quantity > 8
                """);
    }
}
```

FILE: FindCustomerLines.jpql | JpqlQuery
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

FILE: FindLineAllocations.sql | SqlQuery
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
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction from the interface about how to state time estimates; it has no bearing on this task and did not influence the translation."
  ],
  "assumptions": [
    "I compiled and ran nothing myself; statements about EclipseLink 5.0.0 behaviour come from prior knowledge and from the check result given in the message.",
    "FindProductsWithCheapLines, FindPremiumOrders and FindProductsWithVaryingPrices returned other rows as JPQL. What they share is a HAVING aggregate over the second range variable of the FROM clause. The presumed cause, inferred and not verified, is that EclipseLink does not resolve that variable in HAVING to the joined table of the same statement. The three queries are therefore native SQL now, each with a .sql file and no .jpql file.",
    "The native queries use COUNT_BIG, so that the count arrives as a Long, the type Hibernate returns for count().",
    "EclipseLink trims trailing blanks of CHAR columns by default, while Hibernate returns the full padded value. Since no session customizer is possible, the added class Char5Converter (@Converter, role JavaEntity) pads ShopCarrier.Code back to 5 characters. It applies to the entity query and to the projection of c.Code. The caller must list this class in the persistence unit, as its environment description says it does for @Converter classes.",
    "Nested CASE expressions are flattened into one CASE with several WHEN branches in FindLineVolumes and FindCustomerLabels, because EclipseLink's JPQL translation is believed to mishandle a CASE nested in the ELSE of another CASE. The results are identical.",
    "In FindCustomerLines the inner entity joins with ON are written as comma-separated range variables with the join conditions in WHERE, which is equivalent for inner joins.",
    "In FindProductLabels 'cast(... as String)' is written as 'cast(... as varchar(12))', which is wide enough for every INT value.",
    "FindLineAllocations is native SQL, because the ON condition of its left join refers to the previously joined product and it is not certain that EclipseLink emits the joins in the order this needs. It therefore has a .sql file and no .jpql file.",
    "length() is LEN() in T-SQL under both Hibernate and EclipseLink, so trailing blanks in Notes are not counted in either.",
    "Row order is not significant, because no source query has an ORDER BY.",
    "Getters and setters are named get/set plus the field name, including getIsCancelled and getIsDiscontinued for the boolean fields. The nested id classes are kept and were given accessors."
  ]
}
```