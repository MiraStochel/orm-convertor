FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopCustomers", schema = "{{schema}}")
public class ShopCustomer {

    @Id
    @Column(name = "CustomerId")
    private int CustomerId;

    @Column(name = "Name")
    private String Name;

    @Column(name = "Notes")
    private String Notes;

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int CustomerId) { this.CustomerId = CustomerId; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public String getNotes() { return Notes; }
    public void setNotes(String Notes) { this.Notes = Notes; }
}
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopOrders", schema = "{{schema}}")
@IdClass(ShopOrderKey.class)
public class ShopOrder {

    @Id
    @Column(name = "CompanyId")
    private int CompanyId;

    @Id
    @Column(name = "OrderId")
    private int OrderId;

    @Column(name = "CustomerId")
    private int CustomerId;

    @Column(name = "PlacedAt")
    private LocalDateTime PlacedAt;

    @Column(name = "IsCancelled")
    private boolean IsCancelled;

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int CustomerId) { this.CustomerId = CustomerId; }

    public LocalDateTime getPlacedAt() { return PlacedAt; }
    public void setPlacedAt(LocalDateTime PlacedAt) { this.PlacedAt = PlacedAt; }

    public boolean getIsCancelled() { return IsCancelled; }
    public void setIsCancelled(boolean IsCancelled) { this.IsCancelled = IsCancelled; }
}
```

FILE: ShopOrderKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderKey implements Serializable {

    private int CompanyId;
    private int OrderId;

    public ShopOrderKey() {
    }

    public ShopOrderKey(int CompanyId, int OrderId) {
        this.CompanyId = CompanyId;
        this.OrderId = OrderId;
    }

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopOrderKey)) {
            return false;
        }
        ShopOrderKey other = (ShopOrderKey) o;
        return CompanyId == other.CompanyId && OrderId == other.OrderId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(CompanyId, OrderId);
    }
}
```

FILE: ShopOrderLine.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopOrderLines", schema = "{{schema}}")
@IdClass(ShopOrderLineKey.class)
public class ShopOrderLine {

    @Id
    @Column(name = "CompanyId")
    private int CompanyId;

    @Id
    @Column(name = "OrderId")
    private int OrderId;

    @Id
    @Column(name = "LineNumber")
    private int LineNumber;

    @Column(name = "ProductId")
    private int ProductId;

    @Column(name = "Description")
    private String Description;

    @Column(name = "Quantity")
    private int Quantity;

    @Column(name = "UnitPrice")
    private BigDecimal UnitPrice;

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int LineNumber) { this.LineNumber = LineNumber; }

    public int getProductId() { return ProductId; }
    public void setProductId(int ProductId) { this.ProductId = ProductId; }

    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }

    public int getQuantity() { return Quantity; }
    public void setQuantity(int Quantity) { this.Quantity = Quantity; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal UnitPrice) { this.UnitPrice = UnitPrice; }
}
```

FILE: ShopOrderLineKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineKey implements Serializable {

    private int CompanyId;
    private int OrderId;
    private int LineNumber;

    public ShopOrderLineKey() {
    }

    public ShopOrderLineKey(int CompanyId, int OrderId, int LineNumber) {
        this.CompanyId = CompanyId;
        this.OrderId = OrderId;
        this.LineNumber = LineNumber;
    }

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int LineNumber) { this.LineNumber = LineNumber; }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopOrderLineKey)) {
            return false;
        }
        ShopOrderLineKey other = (ShopOrderLineKey) o;
        return CompanyId == other.CompanyId
                && OrderId == other.OrderId
                && LineNumber == other.LineNumber;
    }

    @Override
    public int hashCode() {
        return Objects.hash(CompanyId, OrderId, LineNumber);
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

@Entity
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
@IdClass(ShopOrderLineAllocationKey.class)
public class ShopOrderLineAllocation {

    @Id
    @Column(name = "CompanyId")
    private int CompanyId;

    @Id
    @Column(name = "OrderId")
    private int OrderId;

    @Id
    @Column(name = "LineNumber")
    private int LineNumber;

    @Id
    @Column(name = "AllocationId")
    private int AllocationId;

    @Column(name = "AllocatedQuantity")
    private int AllocatedQuantity;

    @Column(name = "Notes")
    private String Notes;

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int LineNumber) { this.LineNumber = LineNumber; }

    public int getAllocationId() { return AllocationId; }
    public void setAllocationId(int AllocationId) { this.AllocationId = AllocationId; }

    public int getAllocatedQuantity() { return AllocatedQuantity; }
    public void setAllocatedQuantity(int AllocatedQuantity) { this.AllocatedQuantity = AllocatedQuantity; }

    public String getNotes() { return Notes; }
    public void setNotes(String Notes) { this.Notes = Notes; }
}
```

FILE: ShopOrderLineAllocationKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineAllocationKey implements Serializable {

    private int CompanyId;
    private int OrderId;
    private int LineNumber;
    private int AllocationId;

    public ShopOrderLineAllocationKey() {
    }

    public ShopOrderLineAllocationKey(int CompanyId, int OrderId, int LineNumber, int AllocationId) {
        this.CompanyId = CompanyId;
        this.OrderId = OrderId;
        this.LineNumber = LineNumber;
        this.AllocationId = AllocationId;
    }

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int LineNumber) { this.LineNumber = LineNumber; }

    public int getAllocationId() { return AllocationId; }
    public void setAllocationId(int AllocationId) { this.AllocationId = AllocationId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopOrderLineAllocationKey)) {
            return false;
        }
        ShopOrderLineAllocationKey other = (ShopOrderLineAllocationKey) o;
        return CompanyId == other.CompanyId
                && OrderId == other.OrderId
                && LineNumber == other.LineNumber
                && AllocationId == other.AllocationId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(CompanyId, OrderId, LineNumber, AllocationId);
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
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {

    @Id
    @Column(name = "ProductId")
    private int ProductId;

    @Column(name = "ProductName")
    private String ProductName;

    @Column(name = "Sku")
    private String Sku;

    @Column(name = "UnitPrice")
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued")
    private boolean IsDiscontinued;

    public int getProductId() { return ProductId; }
    public void setProductId(int ProductId) { this.ProductId = ProductId; }

    public String getProductName() { return ProductName; }
    public void setProductName(String ProductName) { this.ProductName = ProductName; }

    public String getSku() { return Sku; }
    public void setSku(String Sku) { this.Sku = Sku; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal UnitPrice) { this.UnitPrice = UnitPrice; }

    public boolean getIsDiscontinued() { return IsDiscontinued; }
    public void setIsDiscontinued(boolean IsDiscontinued) { this.IsDiscontinued = IsDiscontinued; }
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
    private int CarrierId;

    @Column(name = "Code")
    private String Code;

    @Column(name = "Name")
    private String Name;

    public int getCarrierId() { return CarrierId; }
    public void setCarrierId(int CarrierId) { this.CarrierId = CarrierId; }

    public String getCode() { return Code; }
    public void setCode(String Code) { this.Code = Code; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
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
        return em.createQuery("""
            SELECT ol.LineNumber,
                   CASE WHEN ol.Quantity > 10 THEN 'bulk'
                        ELSE CASE WHEN ol.Quantity > 5 THEN 'several' ELSE 'single' END
                   END
            FROM ShopOrderLine ol
            """);
    }
}
```

FILE: FindLineVolumes.jpql | JpqlQuery
```
SELECT ol.LineNumber,
       CASE WHEN ol.Quantity > 10 THEN 'bulk'
            ELSE CASE WHEN ol.Quantity > 5 THEN 'several' ELSE 'single' END
       END
FROM ShopOrderLine ol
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
        return em.createQuery("""
            SELECT c FROM ShopCarrier c
            """, ShopCarrier.class);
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
        return em.createQuery("""
            SELECT c.Name, ol.Description
            FROM ShopOrder o
            INNER JOIN ShopOrderLine ol ON ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId
            INNER JOIN ShopCustomer c ON c.CustomerId = o.CustomerId
            WHERE ol.Quantity > 8
            """);
    }
}
```

FILE: FindCustomerLines.jpql | JpqlQuery
```
SELECT c.Name, ol.Description
FROM ShopOrder o
INNER JOIN ShopOrderLine ol ON ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId
INNER JOIN ShopCustomer c ON c.CustomerId = o.CustomerId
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
        return em.createQuery("""
            SELECT ol.LineNumber, p.ProductName, a.AllocationId
            FROM ShopOrderLine ol
            INNER JOIN ShopProduct p ON p.ProductId = ol.ProductId
            LEFT JOIN ShopOrderLineAllocation a
                ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = FALSE
            """);
    }
}
```

FILE: FindLineAllocations.jpql | JpqlQuery
```
SELECT ol.LineNumber, p.ProductName, a.AllocationId
FROM ShopOrderLine ol
INNER JOIN ShopProduct p ON p.ProductId = ol.ProductId
LEFT JOIN ShopOrderLineAllocation a
    ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = FALSE
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact model version not stated to me in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the plural forms used in the SQL texts: ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopCarriers. Every table carries the schema {{schema}} in its @Table annotation and in every native SQL text.",
    "Column names equal the C# property names. Java field names are the C# property names kept as written (PascalCase); getters and setters follow them (getIsCancelled/setIsCancelled, getIsDiscontinued/setIsDiscontinued for the boolean properties).",
    "Primary keys were inferred from the C# shape and from the join conditions of the SQL texts: ShopCustomer(CustomerId), ShopOrder(CompanyId, OrderId), ShopOrderLine(CompanyId, OrderId, LineNumber), ShopOrderLineAllocation(CompanyId, OrderId, LineNumber, AllocationId), ShopProduct(ProductId), ShopCarrier(CarrierId).",
    "Composite keys use @IdClass with the key classes ShopOrderKey, ShopOrderLineKey and ShopOrderLineAllocationKey. Each key class is a separate file of role JavaEntity; they are not marked @Entity, so they are not part of the persistence unit. Flat field names were kept so that the JPQL can address CompanyId, OrderId and LineNumber directly.",
    "Type mapping: int to int, string to String, DateTime to LocalDateTime (datetime2), bool to boolean (bit), decimal to BigDecimal (decimal). Nullable string properties (Notes) are plain String fields; no nullability constraints are declared because the database definitions are not known.",
    "Entity names are the default unqualified class names, so JPQL uses ShopOrder, ShopOrderLine, ShopOrderLineAllocation, ShopProduct, ShopCustomer and ShopCarrier.",
    "Queries FindProductsWithCheapLines, FindPremiumOrders, FindProductsWithVaryingPrices, FindCustomerLabels and FindTopOrders are written as native SQL with em.createNativeQuery, with the T-SQL text copied verbatim. Reasons: JPQL has no string concatenation with + or LEN, COUNT in JPQL returns Long where SQL Server returns int, the comma join and HAVING/ORDER BY on aliases are not reliably expressible in JPQL, and FindTopOrders must keep its ORDER BY exactly. Because these queries have no JPQL text, they have no JpqlQuery file; their SQL is in the SqlQuery files and inline in the Java files.",
    "Queries FindLineVolumes, FindCarriers, FindCustomerLines and FindLineAllocations are written in JPQL. Their results are Object[] rows for projections and ShopCarrier entities for FindCarriers. The JPQL depends on EclipseLink 5.0.0 support for CASE in the SELECT clause and for JOIN ... ON with entity joins without relationships, including LEFT JOIN.",
    "In FindLineAllocations the condition p.IsDiscontinued = 0 of the original is written as p.IsDiscontinued = FALSE in the ON clause; the assumption is that EclipseLink renders the boolean literal as the SQL Server bit value 0.",
    "Each query method is named as the query (FindCarriers, FindPremiumOrders, ...), so the JPQL file names match the query names (FindCarriers.jpql). The methods return TypedQuery<ShopCarrier> for FindCarriers and Query for the projections.",
    "Queries are written with the SQL text in Java text blocks; the {{schema}} placeholder inside Java string literals and the SQL files is assumed to be replaced before compilation, as the rules say.",
    "The row order of FindTopOrders is kept by its ORDER BY; ties in SUM(Quantity * UnitPrice) are not ordered by the source, so tied rows may come back in a different order from the source's order.",
    "The persistence unit is assumed to include the entity classes only; key classes are not marked and are not listed, as the rules state.",
    "No tools, sources or outside context were used; the answer was written from the message alone."
  ]
}
```