FILE: ShopCustomer.java | JavaEntity

```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "{{schema}}.ShopCustomers")
public class ShopCustomer {

    @Id
    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "Name")
    private String Name;

    @Column(name = "Notes")
    private String Notes;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer CustomerId) {
        this.CustomerId = CustomerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String Notes) {
        this.Notes = Notes;
    }
}
```

FILE: ShopOrder.java | JavaEntity

```java
package Shop;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "{{schema}}.ShopOrders")
@IdClass(ShopOrder.OrderIdKey.class)
public class ShopOrder {

    @Id
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "PlacedAt")
    private LocalDateTime PlacedAt;

    @Column(name = "IsCancelled")
    private Boolean IsCancelled;

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer CompanyId) {
        this.CompanyId = CompanyId;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer OrderId) {
        this.OrderId = OrderId;
    }

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer CustomerId) {
        this.CustomerId = CustomerId;
    }

    public LocalDateTime getPlacedAt() {
        return PlacedAt;
    }

    public void setPlacedAt(LocalDateTime PlacedAt) {
        this.PlacedAt = PlacedAt;
    }

    public Boolean getIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(Boolean IsCancelled) {
        this.IsCancelled = IsCancelled;
    }

    public static class OrderIdKey implements Serializable {

        private static final long serialVersionUID = 1L;

        private Integer CompanyId;
        private Integer OrderId;

        public OrderIdKey() {
        }

        public OrderIdKey(Integer CompanyId, Integer OrderId) {
            this.CompanyId = CompanyId;
            this.OrderId = OrderId;
        }

        public Integer getCompanyId() {
            return CompanyId;
        }

        public void setCompanyId(Integer CompanyId) {
            this.CompanyId = CompanyId;
        }

        public Integer getOrderId() {
            return OrderId;
        }

        public void setOrderId(Integer OrderId) {
            this.OrderId = OrderId;
        }

        @Override
        public boolean equals(Object other) {
            if (this == other) {
                return true;
            }
            if (!(other instanceof OrderIdKey)) {
                return false;
            }
            OrderIdKey otherKey = (OrderIdKey) other;
            return Objects.equals(CompanyId, otherKey.CompanyId)
                    && Objects.equals(OrderId, otherKey.OrderId);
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

import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "{{schema}}.ShopOrderLines")
@IdClass(ShopOrderLine.OrderLineIdKey.class)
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

    @Column(name = "ProductId")
    private Integer ProductId;

    @Column(name = "Description")
    private String Description;

    @Column(name = "Quantity")
    private Integer Quantity;

    @Column(name = "UnitPrice")
    private BigDecimal UnitPrice;

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer CompanyId) {
        this.CompanyId = CompanyId;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer OrderId) {
        this.OrderId = OrderId;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer LineNumber) {
        this.LineNumber = LineNumber;
    }

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer ProductId) {
        this.ProductId = ProductId;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String Description) {
        this.Description = Description;
    }

    public Integer getQuantity() {
        return Quantity;
    }

    public void setQuantity(Integer Quantity) {
        this.Quantity = Quantity;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal UnitPrice) {
        this.UnitPrice = UnitPrice;
    }

    public static class OrderLineIdKey implements Serializable {

        private static final long serialVersionUID = 1L;

        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;

        public OrderLineIdKey() {
        }

        public OrderLineIdKey(Integer CompanyId, Integer OrderId, Integer LineNumber) {
            this.CompanyId = CompanyId;
            this.OrderId = OrderId;
            this.LineNumber = LineNumber;
        }

        public Integer getCompanyId() {
            return CompanyId;
        }

        public void setCompanyId(Integer CompanyId) {
            this.CompanyId = CompanyId;
        }

        public Integer getOrderId() {
            return OrderId;
        }

        public void setOrderId(Integer OrderId) {
            this.OrderId = OrderId;
        }

        public Integer getLineNumber() {
            return LineNumber;
        }

        public void setLineNumber(Integer LineNumber) {
            this.LineNumber = LineNumber;
        }

        @Override
        public boolean equals(Object other) {
            if (this == other) {
                return true;
            }
            if (!(other instanceof OrderLineIdKey)) {
                return false;
            }
            OrderLineIdKey otherKey = (OrderLineIdKey) other;
            return Objects.equals(CompanyId, otherKey.CompanyId)
                    && Objects.equals(OrderId, otherKey.OrderId)
                    && Objects.equals(LineNumber, otherKey.LineNumber);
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

import java.io.Serializable;
import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "{{schema}}.ShopOrderLineAllocations")
@IdClass(ShopOrderLineAllocation.AllocationIdKey.class)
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

    @Column(name = "AllocatedQuantity")
    private Integer AllocatedQuantity;

    @Column(name = "Notes")
    private String Notes;

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer CompanyId) {
        this.CompanyId = CompanyId;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer OrderId) {
        this.OrderId = OrderId;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer LineNumber) {
        this.LineNumber = LineNumber;
    }

    public Integer getAllocationId() {
        return AllocationId;
    }

    public void setAllocationId(Integer AllocationId) {
        this.AllocationId = AllocationId;
    }

    public Integer getAllocatedQuantity() {
        return AllocatedQuantity;
    }

    public void setAllocatedQuantity(Integer AllocatedQuantity) {
        this.AllocatedQuantity = AllocatedQuantity;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String Notes) {
        this.Notes = Notes;
    }

    public static class AllocationIdKey implements Serializable {

        private static final long serialVersionUID = 1L;

        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;
        private Integer AllocationId;

        public AllocationIdKey() {
        }

        public AllocationIdKey(Integer CompanyId, Integer OrderId, Integer LineNumber, Integer AllocationId) {
            this.CompanyId = CompanyId;
            this.OrderId = OrderId;
            this.LineNumber = LineNumber;
            this.AllocationId = AllocationId;
        }

        public Integer getCompanyId() {
            return CompanyId;
        }

        public void setCompanyId(Integer CompanyId) {
            this.CompanyId = CompanyId;
        }

        public Integer getOrderId() {
            return OrderId;
        }

        public void setOrderId(Integer OrderId) {
            this.OrderId = OrderId;
        }

        public Integer getLineNumber() {
            return LineNumber;
        }

        public void setLineNumber(Integer LineNumber) {
            this.LineNumber = LineNumber;
        }

        public Integer getAllocationId() {
            return AllocationId;
        }

        public void setAllocationId(Integer AllocationId) {
            this.AllocationId = AllocationId;
        }

        @Override
        public boolean equals(Object other) {
            if (this == other) {
                return true;
            }
            if (!(other instanceof AllocationIdKey)) {
                return false;
            }
            AllocationIdKey otherKey = (AllocationIdKey) other;
            return Objects.equals(CompanyId, otherKey.CompanyId)
                    && Objects.equals(OrderId, otherKey.OrderId)
                    && Objects.equals(LineNumber, otherKey.LineNumber)
                    && Objects.equals(AllocationId, otherKey.AllocationId);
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

import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "{{schema}}.ShopProducts")
public class ShopProduct {

    @Id
    @Column(name = "ProductId")
    private Integer ProductId;

    @Column(name = "ProductName")
    private String ProductName;

    @Column(name = "Sku")
    private String Sku;

    @Column(name = "UnitPrice")
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued")
    private Boolean IsDiscontinued;

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer ProductId) {
        this.ProductId = ProductId;
    }

    public String getProductName() {
        return ProductName;
    }

    public void setProductName(String ProductName) {
        this.ProductName = ProductName;
    }

    public String getSku() {
        return Sku;
    }

    public void setSku(String Sku) {
        this.Sku = Sku;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal UnitPrice) {
        this.UnitPrice = UnitPrice;
    }

    public Boolean getIsDiscontinued() {
        return IsDiscontinued;
    }

    public void setIsDiscontinued(Boolean IsDiscontinued) {
        this.IsDiscontinued = IsDiscontinued;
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
@Table(name = "{{schema}}.ShopCarriers")
public class ShopCarrier {

    @Id
    @Column(name = "CarrierId")
    private Integer CarrierId;

    @Column(name = "Code")
    private String Code;

    @Column(name = "Name")
    private String Name;

    public Integer getCarrierId() {
        return CarrierId;
    }

    public void setCarrierId(Integer CarrierId) {
        this.CarrierId = CarrierId;
    }

    public String getCode() {
        return Code;
    }

    public void setCode(String Code) {
        this.Code = Code;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }
}
```

FILE: FindProductsWithCheapLines.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithCheapLines {

    public static Query FindProductsWithCheapLines(EntityManager em) {
        return em.createNativeQuery("""
                SELECT p.ProductId AS ProductId, COUNT(*) AS Lines
                FROM {{schema}}.ShopProducts AS p
                INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId
                GROUP BY p.ProductId
                HAVING MIN(ol.UnitPrice) < 100
                """);
    }
}
```

FILE: FindProductsWithCheapLines.sql | SqlQuery

```sql
SELECT p.ProductId AS ProductId, COUNT(*) AS Lines
FROM {{schema}}.ShopProducts AS p
INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId
GROUP BY p.ProductId
HAVING MIN(ol.UnitPrice) < 100
```

FILE: FindPremiumOrders.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPremiumOrders {

    public static Query FindPremiumOrders(EntityManager em) {
        return em.createNativeQuery("""
                SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
                FROM {{schema}}.ShopOrderLines AS ol, {{schema}}.ShopProducts AS p
                WHERE p.ProductId = ol.ProductId
                GROUP BY ol.CompanyId, ol.OrderId
                HAVING MIN(p.UnitPrice) >= 100
                """);
    }
}
```

FILE: FindPremiumOrders.sql | SqlQuery

```sql
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
FROM {{schema}}.ShopOrderLines AS ol, {{schema}}.ShopProducts AS p
WHERE p.ProductId = ol.ProductId
GROUP BY ol.CompanyId, ol.OrderId
HAVING MIN(p.UnitPrice) >= 100
```

FILE: FindProductsWithVaryingPrices.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithVaryingPrices {

    public static Query FindProductsWithVaryingPrices(EntityManager em) {
        return em.createNativeQuery("""
                SELECT p.ProductId AS ProductId, p.ProductName AS ProductName
                FROM {{schema}}.ShopProducts AS p
                INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId
                GROUP BY p.ProductId, p.ProductName
                HAVING 1 < COUNT(DISTINCT ol.UnitPrice)
                """);
    }
}
```

FILE: FindProductsWithVaryingPrices.sql | SqlQuery

```sql
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName
FROM {{schema}}.ShopProducts AS p
INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId
GROUP BY p.ProductId, p.ProductName
HAVING 1 < COUNT(DISTINCT ol.UnitPrice)
```

FILE: FindLineVolumes.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineVolumes {

    public static Query FindLineVolumes(EntityManager em) {
        return em.createNativeQuery("""
                SELECT ol.LineNumber AS LineNumber,
                       CASE WHEN ol.Quantity > 10 THEN 'bulk'
                            ELSE CASE WHEN ol.Quantity > 5 THEN 'several' ELSE 'single' END
                       END AS Volume
                FROM {{schema}}.ShopOrderLines AS ol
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
FROM {{schema}}.ShopOrderLines AS ol
```

FILE: FindCustomerLabels.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLabels {

    public static Query FindCustomerLabels(EntityManager em) {
        return em.createNativeQuery("""
                SELECT c.CustomerId AS CustomerId,
                       CASE WHEN c.Notes IS NULL THEN c.Name
                            ELSE c.Name + ' (' + CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END + ')'
                       END AS Label
                FROM {{schema}}.ShopCustomers AS c
                """);
    }
}
```

FILE: FindCustomerLabels.sql | SqlQuery

```sql
SELECT c.CustomerId AS CustomerId,
       CASE WHEN c.Notes IS NULL THEN c.Name
            ELSE c.Name + ' (' + CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END + ')'
       END AS Label
FROM {{schema}}.ShopCustomers AS c
```

FILE: FindCarriers.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCarriers {

    public static TypedQuery<ShopCarrier> FindCarriers(EntityManager em) {
        return em.createQuery("SELECT c FROM ShopCarrier c", ShopCarrier.class);
    }
}
```

FILE: FindCarriers.jpql | JpqlQuery

```
SELECT c FROM ShopCarrier c
```

FILE: FindCustomerLines.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLines {

    public static Query FindCustomerLines(EntityManager em) {
        return em.createNativeQuery("""
                SELECT c.Name AS CustomerName, ol.Description AS Description
                FROM {{schema}}.ShopOrders AS o
                INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId
                INNER JOIN {{schema}}.ShopCustomers AS c ON c.CustomerId = o.CustomerId
                WHERE ol.Quantity > 8
                """);
    }
}
```

FILE: FindCustomerLines.sql | SqlQuery

```sql
SELECT c.Name AS CustomerName, ol.Description AS Description
FROM {{schema}}.ShopOrders AS o
INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId
INNER JOIN {{schema}}.ShopCustomers AS c ON c.CustomerId = o.CustomerId
WHERE ol.Quantity > 8
```

FILE: FindTopOrders.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTopOrders {

    public static Query FindTopOrders(EntityManager em) {
        return em.createNativeQuery("""
                SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Value
                FROM {{schema}}.ShopOrderLines AS ol
                GROUP BY ol.CompanyId, ol.OrderId
                ORDER BY Value DESC
                """);
    }
}
```

FILE: FindTopOrders.sql | SqlQuery

```sql
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Value
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.CompanyId, ol.OrderId
ORDER BY Value DESC
```

FILE: FindLineAllocations.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineAllocations {

    public static Query FindLineAllocations(EntityManager em) {
        return em.createNativeQuery("""
                SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId
                FROM {{schema}}.ShopOrderLines AS ol
                INNER JOIN {{schema}}.ShopProducts AS p ON p.ProductId = ol.ProductId
                LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a
                    ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = 0
                """);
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
  "model": "Claude (Anthropic) - large language model, answering as the assistant in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every projection query is written as native SQL (em.createNativeQuery) with the source T-SQL text unchanged, so that the column values keep exactly the SQL Server types the Dapper rows had (COUNT(*) -> int/Integer, SUM(Quantity * UnitPrice) -> decimal/BigDecimal, CASE over string literals -> varchar/String, LEN, the '+' string concatenation and the LEFT JOIN predicate all evaluated by T-SQL as before). Only findCarriers is JPQL, because it must return ShopCarrier entities.",
    "Each query method keeps the query name of the input verbatim (PascalCase, e.g. FindProductsWithCheapLines), which is also the class name; a method may carry the same name as its class in Java.",
    "The package is 'Shop', taken from the C# namespace, even though Java convention would lowercase it.",
    "Mapped fields keep the C# property spellings (CustomerId, IsCancelled, LineNumber, ...); identifiers are placed on the fields, so the mapping uses field access and the property-name derivation rules of the bean convention do not matter.",
    "Composite primary keys are modelled with @IdClass; the id classes are public static nested classes of the entity, so that each file still holds exactly one top-level public class named after the file. They implement Serializable with equals/hashCode.",
    "Column types were mapped as: int -> Integer, bit -> Boolean, decimal -> java.math.BigDecimal, datetime -> java.time.LocalDateTime, nvarchar/varchar -> String. Nullable columns (Notes) are plain String.",
    "No associations were mapped: the relationships of the source SQL (product -> lines, order -> lines, order -> customer, line -> allocations) are plain foreign-key columns, matching the join predicates of the input queries.",
    "{{schema}} is written literally as the schema in every @Table name (as '{{schema}}.TableName') and in every SQL text; the caller replaces it before compilation. Table and column names are emitted verbatim, unquoted, with no case or catalog rewriting.",
    "EclipseLink 5.0.0 is assumed to run on Jakarta Persistence 3.2 with the SQLServer platform; native statements are passed through to the driver unchanged and the entities are read-only for this translation, so no insert/update/column-definition details matter.",
    "findCarriers has no ORDER BY in the source, so no ordering is imposed; findTopOrders keeps its ORDER BY Value DESC and therefore stays ordered.",
    "No persistence unit, persistence.xml, orm.xml, schema generation or connection settings are provided, as required."
  ]
}
```