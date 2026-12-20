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
        private static final long serialVersionUID = 1L;

        private Integer CompanyId;
        private Integer OrderId;

        public CustomerOrderId() {
        }

        public CustomerOrderId(Integer companyId, Integer orderId) {
            this.CompanyId = companyId;
            this.OrderId = orderId;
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
        private static final long serialVersionUID = 1L;

        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;

        public OrderLineId() {
        }

        public OrderLineId(Integer companyId, Integer orderId, Integer lineNumber) {
            this.CompanyId = companyId;
            this.OrderId = orderId;
            this.LineNumber = lineNumber;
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
        private static final long serialVersionUID = 1L;

        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;
        private Integer AllocationId;

        public OrderLineAllocationId() {
        }

        public OrderLineAllocationId(Integer companyId, Integer orderId, Integer lineNumber, Integer allocationId) {
            this.CompanyId = companyId;
            this.OrderId = orderId;
            this.LineNumber = lineNumber;
            this.AllocationId = allocationId;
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
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.PostLoad;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopCarriers", schema = "{{schema}}")
public class ShopCarrier {
    private static final int CODE_LENGTH = 5;

    @Id
    @Column(name = "CarrierId")
    private Integer CarrierId;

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

    /**
     * EclipseLink right-trims values read from CHAR columns by default;
     * SQL Server always returns a CHAR(5) value blank-padded to 5 characters
     * (as Hibernate passes it on), so the padding is restored after loading.
     */
    @PostLoad
    protected void restoreCodePadding() {
        if (Code != null && Code.length() < CODE_LENGTH) {
            StringBuilder padded = new StringBuilder(Code);
            while (padded.length() < CODE_LENGTH) {
                padded.append(' ');
            }
            Code = padded.toString();
        }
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
        String jpql = """
                select p.ProductId, count(ol.LineNumber)
                from ShopProduct p, ShopOrderLine ol
                where ol.ProductId = p.ProductId
                group by p.ProductId
                having min(ol.UnitPrice) < 100
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductsWithCheapLines.jpql | JpqlQuery
```sql
select p.ProductId, count(ol.LineNumber)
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
        String jpql = """
                select ol.CompanyId, ol.OrderId, count(ol.LineNumber)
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
```sql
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
        String jpql = """
                select p.ProductId, p.ProductName
                from ShopProduct p, ShopOrderLine ol
                where ol.ProductId = p.ProductId
                group by p.ProductId, p.ProductName
                having count(distinct ol.UnitPrice) > 1
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductsWithVaryingPrices.jpql | JpqlQuery
```sql
select p.ProductId, p.ProductName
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
        String jpql = """
                select ol.LineNumber,
                       case when ol.Quantity > 10 then 'bulk'
                            when ol.Quantity > 5 then 'several'
                            else 'single'
                       end
                from ShopOrderLine ol
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindLineVolumes.jpql | JpqlQuery
```sql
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
        String jpql = """
                select c.CustomerId,
                       case when c.Notes is null then c.Name
                            when length(c.Notes) > 10 then concat(c.Name, ' (see notes)')
                            else concat(concat(c.Name, ' ('), concat(c.Notes, ')'))
                       end
                from ShopCustomer c
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerLabels.jpql | JpqlQuery
```sql
select c.CustomerId,
       case when c.Notes is null then c.Name
            when length(c.Notes) > 10 then concat(c.Name, ' (see notes)')
            else concat(concat(c.Name, ' ('), concat(c.Notes, ')'))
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
        String sql = """
                SELECT c.[CarrierId], CAST(c.[Code] AS VARCHAR(5))
                FROM [{{schema}}].[ShopCarriers] c
                """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindCarrierCodes.sql | SqlQuery
```sql
SELECT c.[CarrierId], CAST(c.[Code] AS VARCHAR(5))
FROM [{{schema}}].[ShopCarriers] c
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
```sql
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
                select c.Name, ol.Description
                from ShopOrder o, ShopOrderLine ol, ShopCustomer c
                where ol.CompanyId = o.CompanyId
                  and ol.OrderId = o.OrderId
                  and c.CustomerId = o.CustomerId
                  and ol.Quantity > 8
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerLines.jpql | JpqlQuery
```sql
select c.Name, ol.Description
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
        String sql = """
                SELECT p.[ProductId], CONCAT(p.[ProductName], N' #', CAST(p.[ProductId] AS NVARCHAR(11)))
                FROM [{{schema}}].[ShopProducts] p
                """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindProductLabels.sql | SqlQuery
```sql
SELECT p.[ProductId], CONCAT(p.[ProductName], N' #', CAST(p.[ProductId] AS NVARCHAR(11)))
FROM [{{schema}}].[ShopProducts] p
```

FILE: FindLineAllocations.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineAllocations {
    public static Query findLineAllocations(EntityManager em) {
        String sql = """
                SELECT ol.[LineNumber], p.[ProductName], a.[AllocationId]
                FROM [{{schema}}].[ShopOrderLines] ol
                INNER JOIN [{{schema}}].[ShopProducts] p
                    ON p.[ProductId] = ol.[ProductId]
                LEFT OUTER JOIN [{{schema}}].[ShopOrderLineAllocations] a
                    ON a.[CompanyId] = ol.[CompanyId]
                   AND a.[OrderId] = ol.[OrderId]
                   AND a.[LineNumber] = ol.[LineNumber]
                   AND p.[IsDiscontinued] = 0
                """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindLineAllocations.sql | SqlQuery
```sql
SELECT ol.[LineNumber], p.[ProductName], a.[AllocationId]
FROM [{{schema}}].[ShopOrderLines] ol
INNER JOIN [{{schema}}].[ShopProducts] p
    ON p.[ProductId] = ol.[ProductId]
LEFT OUTER JOIN [{{schema}}].[ShopOrderLineAllocations] a
    ON a.[CompanyId] = ol.[CompanyId]
   AND a.[OrderId] = ol.[OrderId]
   AND a.[LineNumber] = ol.[LineNumber]
   AND p.[IsDiscontinued] = 0
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a 'userEmail' context item (the user's email address) in a system reminder; it was ignored and its value is not repeated here",
    "The interface supplied environment information (working directory C:\\exp-client, Windows 11, PowerShell/Bash shells, model name and date); it was ignored"
  ],
  "assumptions": [
    "Field access is kept, as in the input (the @Id annotations stand on fields). The JPQL attribute names are therefore the field names (ProductId, LineNumber, ...). Getters and setters were added for every mapped field and for the fields of the nested @IdClass classes.",
    "The nested @IdClass classes keep their names and nesting (ShopOrder.CustomerOrderId, etc.). Convenience constructors and serialVersionUID were added; equals/hashCode are unchanged.",
    "The select-list aliases ('as ProductId', 'as Lines', ...) were dropped from the JPQL. They do not change the Object[] rows, and dropping them avoids result-variable parsing issues in EclipseLink.",
    "Inner joins to unrelated entities ('join Entity x on ...') were rewritten as comma joins with the ON condition moved into WHERE. This returns the same rows for inner joins.",
    "'having 1 < count(distinct ...)' was rewritten as 'count(distinct ...) > 1'. The nested CASE in FindLineVolumes was flattened into one searched CASE with the same semantics.",
    "FindCustomerLabels was restructured as a single searched CASE with nested two-argument concat calls. This is equivalent, because Name is NOT NULL and the inner CASE is never NULL when Notes is not NULL.",
    "length() is assumed to map to LEN() on SQL Server in both Hibernate and EclipseLink. LEN ignores trailing blanks.",
    "COUNT queries stay in JPQL so that the count values are java.lang.Long, as Hibernate returns them.",
    "EclipseLink right-trims values read from CHAR columns by default (shouldTrimStrings), while Hibernate returns the padded CHAR(5) value. ShopCarrier therefore restores the padding to 5 characters in a @PostLoad callback.",
    "The @PostLoad padding assumes a single-byte (non-UTF-8) collation, so that a CHAR(5) value is always exactly 5 characters.",
    "FindCarrierCodes is written as native SQL with CAST(Code AS VARCHAR(5)). The padded value then comes back without EclipseLink trimming it.",
    "FindProductLabels is written as native SQL. EclipseLink JPQL CAST to a string type is not portable. CAST(ProductId AS NVARCHAR(11)) yields the same digit string as Hibernate's cast(... as String).",
    "FindLineAllocations is written as native SQL. In EclipseLink, a LEFT JOIN to an unrelated entity with an ON clause that refers to two earlier aliases is unreliable on SQL Server. The literal 'false' becomes BIT 0.",
    "For the three native queries only a SqlQuery file was added, and no JpqlQuery file, since no JPQL is executed for them.",
    "Native queries return Object[] rows whose column order matches the source select lists. The INT columns come back as Integer and the string columns as String, matching the Hibernate result types."
  ]
}
```