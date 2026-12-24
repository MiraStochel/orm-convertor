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

FILE: FindProductsWithCheapLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithCheapLines {
    public static Query findProductsWithCheapLines(EntityManager em) {
        return em.createQuery(
                "SELECT p.ProductId, COUNT(ol.LineNumber) "
                + "FROM ShopProduct p, ShopOrderLine ol "
                + "WHERE ol.ProductId = p.ProductId "
                + "GROUP BY p.ProductId "
                + "HAVING MIN(ol.UnitPrice) < 100");
    }
}
```

FILE: FindProductsWithCheapLines.jpql | JpqlQuery
```
SELECT p.ProductId, COUNT(ol.LineNumber) FROM ShopProduct p, ShopOrderLine ol WHERE ol.ProductId = p.ProductId GROUP BY p.ProductId HAVING MIN(ol.UnitPrice) < 100
```

FILE: FindPremiumOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPremiumOrders {
    public static Query findPremiumOrders(EntityManager em) {
        return em.createQuery(
                "SELECT ol.CompanyId, ol.OrderId, COUNT(ol.LineNumber) "
                + "FROM ShopOrderLine ol, ShopProduct p "
                + "WHERE p.ProductId = ol.ProductId "
                + "GROUP BY ol.CompanyId, ol.OrderId "
                + "HAVING MIN(p.UnitPrice) >= 100");
    }
}
```

FILE: FindPremiumOrders.jpql | JpqlQuery
```
SELECT ol.CompanyId, ol.OrderId, COUNT(ol.LineNumber) FROM ShopOrderLine ol, ShopProduct p WHERE p.ProductId = ol.ProductId GROUP BY ol.CompanyId, ol.OrderId HAVING MIN(p.UnitPrice) >= 100
```

FILE: FindProductsWithVaryingPrices.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithVaryingPrices {
    public static Query findProductsWithVaryingPrices(EntityManager em) {
        return em.createQuery(
                "SELECT p.ProductId, p.ProductName "
                + "FROM ShopProduct p, ShopOrderLine ol "
                + "WHERE ol.ProductId = p.ProductId "
                + "GROUP BY p.ProductId, p.ProductName "
                + "HAVING COUNT(DISTINCT ol.UnitPrice) > 1");
    }
}
```

FILE: FindProductsWithVaryingPrices.jpql | JpqlQuery
```
SELECT p.ProductId, p.ProductName FROM ShopProduct p, ShopOrderLine ol WHERE ol.ProductId = p.ProductId GROUP BY p.ProductId, p.ProductName HAVING COUNT(DISTINCT ol.UnitPrice) > 1
```

FILE: FindLineVolumes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineVolumes {
    public static Query findLineVolumes(EntityManager em) {
        return em.createQuery(
                "SELECT ol.LineNumber, "
                + "CASE WHEN ol.Quantity > 10 THEN 'bulk' "
                + "WHEN ol.Quantity > 5 THEN 'several' "
                + "ELSE 'single' END "
                + "FROM ShopOrderLine ol");
    }
}
```

FILE: FindLineVolumes.jpql | JpqlQuery
```
SELECT ol.LineNumber, CASE WHEN ol.Quantity > 10 THEN 'bulk' WHEN ol.Quantity > 5 THEN 'several' ELSE 'single' END FROM ShopOrderLine ol
```

FILE: FindCustomerLabels.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLabels {
    public static Query findCustomerLabels(EntityManager em) {
        return em.createQuery(
                "SELECT c.CustomerId, "
                + "CASE WHEN c.Notes IS NULL THEN c.Name "
                + "WHEN FUNCTION('LEN', c.Notes) > 10 THEN CONCAT(c.Name, ' (see notes)') "
                + "ELSE CONCAT(c.Name, ' (', c.Notes, ')') END "
                + "FROM ShopCustomer c");
    }
}
```

FILE: FindCustomerLabels.jpql | JpqlQuery
```
SELECT c.CustomerId, CASE WHEN c.Notes IS NULL THEN c.Name WHEN FUNCTION('LEN', c.Notes) > 10 THEN CONCAT(c.Name, ' (see notes)') ELSE CONCAT(c.Name, ' (', c.Notes, ')') END FROM ShopCustomer c
```

FILE: FindCarrierCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCarrierCodes {
    public static Query findCarrierCodes(EntityManager em) {
        return em.createQuery(
                "SELECT c.CarrierId, SQL('CAST(? AS VARCHAR(5))', c.Code) "
                + "FROM ShopCarrier c");
    }
}
```

FILE: FindCarrierCodes.jpql | JpqlQuery
```
SELECT c.CarrierId, SQL('CAST(? AS VARCHAR(5))', c.Code) FROM ShopCarrier c
```

FILE: FindCarriers.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCarriers {
    @SuppressWarnings("unchecked")
    public static TypedQuery<ShopCarrier> findCarriers(EntityManager em) {
        return (TypedQuery<ShopCarrier>) em.createNativeQuery(
                "SELECT c.[CarrierId] AS [CarrierId], "
                + "CAST(c.[Code] AS VARCHAR(5)) AS [Code], "
                + "c.[Name] AS [Name] "
                + "FROM [{{schema}}].[ShopCarriers] c",
                ShopCarrier.class);
    }
}
```

FILE: FindCarriers.sql | SqlQuery
```sql
SELECT c.[CarrierId] AS [CarrierId], CAST(c.[Code] AS VARCHAR(5)) AS [Code], c.[Name] AS [Name] FROM [{{schema}}].[ShopCarriers] c
```

FILE: FindCustomerLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLines {
    public static Query findCustomerLines(EntityManager em) {
        return em.createQuery(
                "SELECT c.Name, ol.Description "
                + "FROM ShopOrder o, ShopOrderLine ol, ShopCustomer c "
                + "WHERE ol.CompanyId = o.CompanyId "
                + "AND ol.OrderId = o.OrderId "
                + "AND c.CustomerId = o.CustomerId "
                + "AND ol.Quantity > 8");
    }
}
```

FILE: FindCustomerLines.jpql | JpqlQuery
```
SELECT c.Name, ol.Description FROM ShopOrder o, ShopOrderLine ol, ShopCustomer c WHERE ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId AND c.CustomerId = o.CustomerId AND ol.Quantity > 8
```

FILE: FindProductLabels.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductLabels {
    public static Query findProductLabels(EntityManager em) {
        return em.createQuery(
                "SELECT p.ProductId, "
                + "CONCAT(p.ProductName, ' #', SQL('CAST(? AS VARCHAR(11))', p.ProductId)) "
                + "FROM ShopProduct p");
    }
}
```

FILE: FindProductLabels.jpql | JpqlQuery
```
SELECT p.ProductId, CONCAT(p.ProductName, ' #', SQL('CAST(? AS VARCHAR(11))', p.ProductId)) FROM ShopProduct p
```

FILE: FindLineAllocations.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineAllocations {
    public static Query findLineAllocations(EntityManager em) {
        return em.createNativeQuery(
                "SELECT ol.[LineNumber], p.[ProductName], a.[AllocationId] "
                + "FROM [{{schema}}].[ShopOrderLines] ol "
                + "INNER JOIN [{{schema}}].[ShopProducts] p ON p.[ProductId] = ol.[ProductId] "
                + "LEFT OUTER JOIN [{{schema}}].[ShopOrderLineAllocations] a "
                + "ON a.[CompanyId] = ol.[CompanyId] "
                + "AND a.[OrderId] = ol.[OrderId] "
                + "AND a.[LineNumber] = ol.[LineNumber] "
                + "AND p.[IsDiscontinued] = 0");
    }
}
```

FILE: FindLineAllocations.sql | SqlQuery
```sql
SELECT ol.[LineNumber], p.[ProductName], a.[AllocationId] FROM [{{schema}}].[ShopOrderLines] ol INNER JOIN [{{schema}}].[ShopProducts] p ON p.[ProductId] = ol.[ProductId] LEFT OUTER JOIN [{{schema}}].[ShopOrderLineAllocations] a ON a.[CompanyId] = ol.[CompanyId] AND a.[OrderId] = ol.[OrderId] AND a.[LineNumber] = ol.[LineNumber] AND p.[IsDiscontinued] = 0
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder supplied by the interface with the e-mail address of the user: ignored and not used anywhere in the answer.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name): ignored, except that the model name is the one reported here."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of EclipseLink and on the excerpts in the message.",
    "EclipseLink right-trims values read from CHAR columns by default (the platform setting shouldTrimStrings), whereas Hibernate returns ShopCarriers.Code blank-padded to 5 characters. The environment may not be changed, so the trimming is avoided in the queries: FindCarrierCodes selects SQL('CAST(? AS VARCHAR(5))', c.Code), and FindCarriers is a native query with the same cast. Casting CHAR(5) to VARCHAR(5) keeps the trailing blanks and is not trimmed by EclipseLink.",
    "FindCarriers is a native entity query (createNativeQuery with ShopCarrier.class), with column aliases spelled exactly as the @Column names. It returns managed ShopCarrier entities. EclipseLink's query object implements TypedQuery, so the result is cast to TypedQuery<ShopCarrier> to keep the required signature. A ShopCarrier loaded any other way (em.find, plain JPQL) would still have Code trimmed.",
    "FindLineAllocations is native SQL: the ON clause of its left join refers to a third table (p.IsDiscontinued). EclipseLink is assumed to put the inner join of ShopProduct into the WHERE clause and to list that table after the outer join, which SQL Server rejects. The native statement reproduces the source join exactly and returns Integer, String, Integer (or null) per row.",
    "The two native queries have a .sql file and no .jpql file, since they have no JPQL text.",
    "In native SQL the schema is written as [{{schema}}]; the placeholder is assumed to be replaced textually in Java string literals and in .sql files as well as in annotations.",
    "Inner joins between unrelated entities (JOIN ... ON in the source) are written as several FROM entities with the join conditions in WHERE. This gives the same rows.",
    "The result aliases of the select lists (as ProductId, as Lines, ...) are dropped; rows are read by position as Object[] in the order of the source select list.",
    "The nested CASE expressions of FindLineVolumes and FindCustomerLabels are flattened into one CASE with several WHEN branches. This is equivalent: in FindCustomerLabels the inner CASE is only reached when Notes is not null, and Name is NOT NULL, so no concatenation argument is null.",
    "length(c.Notes) is written as FUNCTION('LEN', c.Notes), because Hibernate renders length as LEN on SQL Server (trailing blanks not counted).",
    "cast(p.ProductId as String) is written as SQL('CAST(? AS VARCHAR(11))', p.ProductId); 11 characters hold every INT value, so the text is the same as with Hibernate's cast.",
    "'having 1 < count(distinct ol.UnitPrice)' is written as 'COUNT(DISTINCT ol.UnitPrice) > 1'.",
    "EclipseLink binds JPQL literals as JDBC parameters by default; with the Microsoft driver they are typed (int, nvarchar), so the CASE and concatenation results have the same values as with Hibernate's inlined literals.",
    "COUNT is returned as Long, as with Hibernate.",
    "The entities keep the field names of the input (capitalised) with field access, so JPQL paths such as p.ProductId are unchanged. Getters and setters were added for every mapped field; boolean fields use getIsCancelled / getIsDiscontinued.",
    "The IdClass types stay nested static classes with the input names; a second constructor and accessors were added to them.",
    "GenerationType.IDENTITY on ShopCustomer.CustomerId is kept; nothing is inserted by the queries."
  ]
}
```