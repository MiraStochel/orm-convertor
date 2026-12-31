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
        return em.createNativeQuery("""
                SELECT p.ProductId AS ProductId, COUNT_BIG(ol.LineNumber) AS Lines
                FROM {{schema}}.ShopProducts p
                INNER JOIN {{schema}}.ShopOrderLines ol ON ol.ProductId = p.ProductId
                GROUP BY p.ProductId
                HAVING MIN(ol.UnitPrice) < 100
                """);
    }
}
```

FILE: FindProductsWithCheapLines.sql | SqlQuery

```sql
SELECT p.ProductId AS ProductId, COUNT_BIG(ol.LineNumber) AS Lines
FROM {{schema}}.ShopProducts p
INNER JOIN {{schema}}.ShopOrderLines ol ON ol.ProductId = p.ProductId
GROUP BY p.ProductId
HAVING MIN(ol.UnitPrice) < 100
```

FILE: FindPremiumOrders.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPremiumOrders {
    public static Query findPremiumOrders(EntityManager em) {
        return em.createNativeQuery("""
                SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT_BIG(ol.LineNumber) AS Lines
                FROM {{schema}}.ShopOrderLines ol
                INNER JOIN {{schema}}.ShopProducts p ON p.ProductId = ol.ProductId
                GROUP BY ol.CompanyId, ol.OrderId
                HAVING MIN(p.UnitPrice) >= 100
                """);
    }
}
```

FILE: FindPremiumOrders.sql | SqlQuery

```sql
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT_BIG(ol.LineNumber) AS Lines
FROM {{schema}}.ShopOrderLines ol
INNER JOIN {{schema}}.ShopProducts p ON p.ProductId = ol.ProductId
GROUP BY ol.CompanyId, ol.OrderId
HAVING MIN(p.UnitPrice) >= 100
```

FILE: FindProductsWithVaryingPrices.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithVaryingPrices {
    public static Query findProductsWithVaryingPrices(EntityManager em) {
        return em.createNativeQuery("""
                SELECT p.ProductId AS ProductId, p.ProductName AS ProductName
                FROM {{schema}}.ShopProducts p
                INNER JOIN {{schema}}.ShopOrderLines ol ON ol.ProductId = p.ProductId
                GROUP BY p.ProductId, p.ProductName
                HAVING 1 < COUNT(DISTINCT ol.UnitPrice)
                """);
    }
}
```

FILE: FindProductsWithVaryingPrices.sql | SqlQuery

```sql
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName
FROM {{schema}}.ShopProducts p
INNER JOIN {{schema}}.ShopOrderLines ol ON ol.ProductId = p.ProductId
GROUP BY p.ProductId, p.ProductName
HAVING 1 < COUNT(DISTINCT ol.UnitPrice)
```

FILE: FindLineVolumes.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineVolumes {
    public static Query findLineVolumes(EntityManager em) {
        return em.createNativeQuery("""
                SELECT ol.LineNumber AS LineNumber,
                       CASE WHEN ol.Quantity > 10 THEN 'bulk'
                            ELSE CASE WHEN ol.Quantity > 5 THEN 'several' ELSE 'single' END
                       END AS Volume
                FROM {{schema}}.ShopOrderLines ol
                """);
    }
}
```

FILE: FindLineVolumes.sql | SqlQuery

```sql
SELECT ol.LineNumber AS LineNumber,
       CASE WHEN ol.Quantity > 10 THEN 'bulk'
            ELSE CASE WHEN ol.Quantity > 5 THEN 'several' ELSE 'single' END
       END AS Volume
FROM {{schema}}.ShopOrderLines ol
```

FILE: FindCustomerLabels.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLabels {
    public static Query findCustomerLabels(EntityManager em) {
        return em.createNativeQuery("""
                SELECT c.CustomerId AS CustomerId,
                       CASE WHEN c.Notes IS NULL THEN c.Name
                            ELSE CONCAT(c.Name, ' (', CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END, ')')
                       END AS Label
                FROM {{schema}}.ShopCustomers c
                """);
    }
}
```

FILE: FindCustomerLabels.sql | SqlQuery

```sql
SELECT c.CustomerId AS CustomerId,
       CASE WHEN c.Notes IS NULL THEN c.Name
            ELSE CONCAT(c.Name, ' (', CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END, ')')
       END AS Label
FROM {{schema}}.ShopCustomers c
```

FILE: FindCarrierCodes.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCarrierCodes {
    public static Query findCarrierCodes(EntityManager em) {
        return em.createNativeQuery("""
                SELECT c.CarrierId AS CarrierId, c.Code AS Code
                FROM {{schema}}.ShopCarriers c
                """);
    }
}
```

FILE: FindCarrierCodes.sql | SqlQuery

```sql
SELECT c.CarrierId AS CarrierId, c.Code AS Code
FROM {{schema}}.ShopCarriers c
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
        return em.createNativeQuery("""
                SELECT c.Name AS CustomerName, ol.Description AS Description
                FROM {{schema}}.ShopOrders o
                INNER JOIN {{schema}}.ShopOrderLines ol ON ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId
                INNER JOIN {{schema}}.ShopCustomers c ON c.CustomerId = o.CustomerId
                WHERE ol.Quantity > 8
                """);
    }
}
```

FILE: FindCustomerLines.sql | SqlQuery

```sql
SELECT c.Name AS CustomerName, ol.Description AS Description
FROM {{schema}}.ShopOrders o
INNER JOIN {{schema}}.ShopOrderLines ol ON ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId
INNER JOIN {{schema}}.ShopCustomers c ON c.CustomerId = o.CustomerId
WHERE ol.Quantity > 8
```

FILE: FindProductLabels.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductLabels {
    public static Query findProductLabels(EntityManager em) {
        return em.createNativeQuery("""
                SELECT p.ProductId AS ProductId,
                       CONCAT(p.ProductName, ' #', CAST(p.ProductId AS varchar(30))) AS Label
                FROM {{schema}}.ShopProducts p
                """);
    }
}
```

FILE: FindProductLabels.sql | SqlQuery

```sql
SELECT p.ProductId AS ProductId,
       CONCAT(p.ProductName, ' #', CAST(p.ProductId AS varchar(30))) AS Label
FROM {{schema}}.ShopProducts p
```

FILE: FindLineAllocations.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineAllocations {
    public static Query findLineAllocations(EntityManager em) {
        return em.createNativeQuery("""
                SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId
                FROM {{schema}}.ShopOrderLines ol
                INNER JOIN {{schema}}.ShopProducts p ON p.ProductId = ol.ProductId
                LEFT JOIN {{schema}}.ShopOrderLineAllocations a
                       ON a.CompanyId = ol.CompanyId
                      AND a.OrderId = ol.OrderId
                      AND a.LineNumber = ol.LineNumber
                      AND p.IsDiscontinued = 0
                """);
    }
}
```

FILE: FindLineAllocations.sql | SqlQuery

```sql
SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId
FROM {{schema}}.ShopOrderLines ol
INNER JOIN {{schema}}.ShopProducts p ON p.ProductId = ol.ProductId
LEFT JOIN {{schema}}.ShopOrderLineAllocations a
       ON a.CompanyId = ol.CompanyId
      AND a.OrderId = ol.OrderId
      AND a.LineNumber = ol.LineNumber
      AND p.IsDiscontinued = 0
```

REPORT:

```json
{
  "model": "Qwen3.5 (Alibaba Qwen model family)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No web search, no repository access, no code execution, no file reading/writing and no other tool was used; nothing beyond this single message and my own knowledge was used, and no external context (memory, saved user facts, custom instructions, project, attached file) was supplied or used.",
    "Entities keep field-based access exactly as the input (the @Id annotations sit on the fields), which is what EclipseLink honours with eclipselink.weaving=false; the getters/setters required by the answer form are plain JavaBean accessors named get/set + the field name with a decapitalised first letter (getCustomerId, setName, ...). They are not mapped attributes, so they do not change the SQL.",
    "boolean primitives are read through getIsCancelled()/getIsDiscontinued() rather than isIsCancelled()/isIsDiscontinued(); the field already carries the 'Is' prefix and only ShopCarrier attributes are read by the caller.",
    "The @IdClass composite keys are given public getters/setters for their private fields, as the Jakarta Persistence composite-key rules require; equals/hashCode/no-arg constructor are kept as in the input.",
    "columnDefinition = \"char(5)\" is kept on ShopCarrier.Code for fidelity; EclipseLink uses it only for DDL generation, and the column is read through JDBC either way, so the CHAR(5) padding behaviour is unchanged.",
    "The nine projection queries are issued as native SQL (em.createNativeQuery) instead of JPQL. The source JPQL relies on Hibernate HQL extensions that are not part of the Jakarta Persistence JPQL grammar and whose support in EclipseLink's parser cannot be assumed: select-item aliases (\"select p.ProductId as ProductId\"), ad-hoc joins between unrelated entities with an ON clause (\"join ShopOrderLine ol on ol.ProductId = p.ProductId\", \"left join ShopOrderLineAllocation a on ... and p.IsDiscontinued = false\"), a four-argument concat, and cast(x as String). Native SQL with the explicit {{schema}} prefix reproduces the source result sets deterministically. findCarriers is plain JPQL and is kept as em.createQuery(..., ShopCarrier.class), with its text in FindCarriers.jpql.",
    "Because a native query has no JPQL, each of those nine queries is accompanied by its .sql file (role SqlQuery) instead of a .jpql file; the JpqlQuery role is used only for FindCarriers.",
    "JPQL count() returns java.lang.Long, while T-SQL COUNT() returns int (java.lang.Integer over JDBC). COUNT_BIG is used for the two 'Lines' columns so the projection types match the source rows exactly; every other column keeps its natural type (INT to Integer, NVARCHAR to String, allocation key nullable).",
    "JPQL length(c.Notes) is rendered as T-SQL LEN(c.Notes): both count characters of the NVARCHAR value. LEN ignores trailing blanks, so the translation assumes Notes carries no trailing blanks around the 10-character boundary; no other reading of length() is available in T-SQL that also matches on non-ASCII data.",
    "JPQL concat(...) is rendered as T-SQL CONCAT (same left-to-right string concatenation, NULL treated as empty); the branches involved are all non-null, so the result is identical.",
    "cast(p.ProductId as String) is rendered as CAST(p.ProductId AS varchar(30)): an unpadded decimal digit string, which is what the provider cast produced; no CHAR padding is introduced.",
    "The boolean predicate p.IsDiscontinued = false is written as p.IsDiscontinued = 0, the T-SQL BIT comparison, keeping the predicate inside the LEFT JOIN's ON clause so the outer-join semantics (and its NULL AllocationId column) are unchanged.",
    "No ORDER BY is added: the source queries have none, so row order remains unspecified in both versions.",
    "Every table reference in every mapping annotation and in every SQL statement is prefixed with {{schema}}; the placeholder is assumed to be replaced with the real schema name before compilation, and no DDL is emitted by the translated code."
  ]
}
```