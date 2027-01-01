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

    public ShopCustomer() {
    }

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

    public ShopOrder() {
    }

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
        if (this == o) return true;
        if (!(o instanceof ShopOrderKey other)) return false;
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

    public ShopOrderLine() {
    }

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
        if (this == o) return true;
        if (!(o instanceof ShopOrderLineKey other)) return false;
        return CompanyId == other.CompanyId && OrderId == other.OrderId && LineNumber == other.LineNumber;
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

    public ShopOrderLineAllocation() {
    }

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
        if (this == o) return true;
        if (!(o instanceof ShopOrderLineAllocationKey other)) return false;
        return CompanyId == other.CompanyId && OrderId == other.OrderId
            && LineNumber == other.LineNumber && AllocationId == other.AllocationId;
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

    public ShopProduct() {
    }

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

    public ShopCarrier() {
    }

    public int getCarrierId() { return CarrierId; }
    public void setCarrierId(int CarrierId) { this.CarrierId = CarrierId; }

    public String getCode() { return Code; }
    public void setCode(String Code) { this.Code = Code; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
}
```

FILE: findProductsWithCheapLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class findProductsWithCheapLines {
    public static Query findProductsWithCheapLines(EntityManager em) {
        String sql = "SELECT p.ProductId AS ProductId, COUNT(*) AS Lines FROM {{schema}}.ShopProducts AS p INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId GROUP BY p.ProductId HAVING MIN(ol.UnitPrice) < 100";
        return em.createNativeQuery(sql);
    }
}
```

FILE: findProductsWithCheapLines.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, COUNT(*) AS Lines
FROM {{schema}}.ShopProducts AS p
INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId
GROUP BY p.ProductId
HAVING MIN(ol.UnitPrice) < 100
```

FILE: findPremiumOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class findPremiumOrders {
    public static Query findPremiumOrders(EntityManager em) {
        String sql = "SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines FROM {{schema}}.ShopOrderLines AS ol, {{schema}}.ShopProducts AS p WHERE p.ProductId = ol.ProductId GROUP BY ol.CompanyId, ol.OrderId HAVING MIN(p.UnitPrice) >= 100";
        return em.createNativeQuery(sql);
    }
}
```

FILE: findPremiumOrders.sql | SqlQuery
```sql
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
FROM {{schema}}.ShopOrderLines AS ol, {{schema}}.ShopProducts AS p
WHERE p.ProductId = ol.ProductId
GROUP BY ol.CompanyId, ol.OrderId
HAVING MIN(p.UnitPrice) >= 100
```

FILE: findProductsWithVaryingPrices.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class findProductsWithVaryingPrices {
    public static Query findProductsWithVaryingPrices(EntityManager em) {
        String jpql = "SELECT p.ProductId, p.ProductName FROM ShopProduct p JOIN ShopOrderLine ol ON ol.ProductId = p.ProductId GROUP BY p.ProductId, p.ProductName HAVING COUNT(DISTINCT ol.UnitPrice) > 1";
        return em.createQuery(jpql);
    }
}
```

FILE: findProductsWithVaryingPrices.jpql | JpqlQuery
```
SELECT p.ProductId, p.ProductName FROM ShopProduct p JOIN ShopOrderLine ol ON ol.ProductId = p.ProductId GROUP BY p.ProductId, p.ProductName HAVING COUNT(DISTINCT ol.UnitPrice) > 1
```

FILE: findLineVolumes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class findLineVolumes {
    public static Query findLineVolumes(EntityManager em) {
        String jpql = "SELECT ol.LineNumber, CASE WHEN ol.Quantity > 10 THEN 'bulk' ELSE CASE WHEN ol.Quantity > 5 THEN 'several' ELSE 'single' END END FROM ShopOrderLine ol";
        return em.createQuery(jpql);
    }
}
```

FILE: findLineVolumes.jpql | JpqlQuery
```
SELECT ol.LineNumber, CASE WHEN ol.Quantity > 10 THEN 'bulk' ELSE CASE WHEN ol.Quantity > 5 THEN 'several' ELSE 'single' END END FROM ShopOrderLine ol
```

FILE: findCustomerLabels.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class findCustomerLabels {
    public static Query findCustomerLabels(EntityManager em) {
        String sql = "SELECT c.CustomerId AS CustomerId, CASE WHEN c.Notes IS NULL THEN c.Name ELSE c.Name + ' (' + CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END + ')' END AS Label FROM {{schema}}.ShopCustomers AS c";
        return em.createNativeQuery(sql);
    }
}
```

FILE: findCustomerLabels.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId,
       CASE WHEN c.Notes IS NULL THEN c.Name
            ELSE c.Name + ' (' + CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END + ')'
       END AS Label
FROM {{schema}}.ShopCustomers AS c
```

FILE: findCarriers.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class findCarriers {
    public static TypedQuery<ShopCarrier> findCarriers(EntityManager em) {
        String jpql = "SELECT c FROM ShopCarrier c";
        return em.createQuery(jpql, ShopCarrier.class);
    }
}
```

FILE: findCarriers.jpql | JpqlQuery
```
SELECT c FROM ShopCarrier c
```

FILE: findCustomerLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class findCustomerLines {
    public static Query findCustomerLines(EntityManager em) {
        String jpql = "SELECT c.Name, ol.Description FROM ShopOrder o JOIN ShopOrderLine ol ON ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId JOIN ShopCustomer c ON c.CustomerId = o.CustomerId WHERE ol.Quantity > 8";
        return em.createQuery(jpql);
    }
}
```

FILE: findCustomerLines.jpql | JpqlQuery
```
SELECT c.Name, ol.Description FROM ShopOrder o JOIN ShopOrderLine ol ON ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId JOIN ShopCustomer c ON c.CustomerId = o.CustomerId WHERE ol.Quantity > 8
```

FILE: findTopOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class findTopOrders {
    public static Query findTopOrders(EntityManager em) {
        String sql = "SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Value FROM {{schema}}.ShopOrderLines AS ol GROUP BY ol.CompanyId, ol.OrderId ORDER BY Value DESC";
        return em.createNativeQuery(sql);
    }
}
```

FILE: findTopOrders.sql | SqlQuery
```sql
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Value
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.CompanyId, ol.OrderId
ORDER BY Value DESC
```

FILE: findLineAllocations.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class findLineAllocations {
    public static Query findLineAllocations(EntityManager em) {
        String jpql = "SELECT ol.LineNumber, p.ProductName, a.AllocationId FROM ShopOrderLine ol JOIN ShopProduct p ON p.ProductId = ol.ProductId LEFT JOIN ShopOrderLineAllocation a ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = FALSE";
        return em.createQuery(jpql);
    }
}
```

FILE: findLineAllocations.jpql | JpqlQuery
```
SELECT ol.LineNumber, p.ProductName, a.AllocationId FROM ShopOrderLine ol JOIN ShopProduct p ON p.ProductId = ol.ProductId LEFT JOIN ShopOrderLineAllocation a ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = FALSE
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are taken from the SQL text (ShopCustomers, ShopOrders, ShopOrderLines, ShopProducts, ShopOrderLineAllocations, ShopCarriers); every table annotation and every SQL text carries {{schema}} as the schema.",
    "Column names equal the property names; the SQL text uses these names. Types: int -> int, string -> String, string? -> String (nullable, Notes columns), DateTime -> LocalDateTime, bool -> boolean, decimal -> BigDecimal.",
    "Entity fields keep the input property names (CustomerId, IsCancelled, ...) so JPQL paths match the input; getters and setters keep the same names, boolean getters are getX.",
    "Composite keys are mapped with @IdClass. The key classes (ShopOrderKey, ShopOrderLineKey, ShopOrderLineAllocationKey) are public, have no annotation, are written as files of role JavaEntity and are not meant to be listed in the persistence unit; EclipseLink loads them through @IdClass.",
    "Entity ids: ShopCustomer.CustomerId, ShopOrder(CompanyId, OrderId), ShopOrderLine(CompanyId, OrderId, LineNumber), ShopOrderLineAllocation(CompanyId, OrderId, LineNumber, AllocationId), ShopProduct.ProductId, ShopCarrier.CarrierId. The input does not state keys, so these are inferred from the join conditions and the GROUP BY clauses.",
    "Query and method names are the camelCase names used in the prose (findCarriers, findTopOrders, ...). Each Java query file is named after its method and its class, so the class names start with a lowercase letter, as the file-name rule requires. The JPQL file has the method name.",
    "findCarriers returns TypedQuery<ShopCarrier> and is JPQL over the entity. The other queries return Query and each row is an Object[] in select-list order.",
    "findProductsWithCheapLines, findPremiumOrders, findCustomerLabels and findTopOrders are written as native SQL (em.createNativeQuery), with the SQL text copied from the input and its SqlQuery file added. Reasons: COUNT(*) returns int in SQL Server and Long in JPQL, SUM returns decimal in SQL and its JPQL type is uncertain, the input uses LEN, which ignores trailing blanks, and the concatenation is not expressible with certainty in JPQL. These queries have no JpqlQuery file.",
    "The JPQL queries use entity joins with ON (JPA 2.1 entity join syntax), not relationships, because the input has no foreign-key relationships. findCustomerLines and findLineAllocations rely on EclipseLink support for JOIN and LEFT JOIN with ON.",
    "HAVING 1 < COUNT(DISTINCT ol.UnitPrice) in findProductsWithVaryingPrices is written as COUNT(DISTINCT ol.UnitPrice) > 1, which has the same meaning.",
    "The boolean comparison p.IsDiscontinued = 0 is written as p.IsDiscontinued = FALSE; EclipseLink prints it as 0 on SQL Server, where bit is used.",
    "The SQL text that goes into each Java file is identical to the text in the matching SqlQuery or JpqlQuery file, with line breaks replaced by spaces.",
    "None of the input queries has an ORDER BY except findTopOrders, so the row order of the other queries is unspecified in both the source and the translation. findTopOrders orders by SUM DESC; rows with equal sums have no defined order in either version.",
    "Nullable columns are assumed where the C# type is string? (Notes) and the non-null types are assumed to be NOT NULL in the database. No constraint is written into the mapping because nothing is created or validated.",
    "Java 25 allows pattern matching in equals() and text-free single-line strings; the SQL and JPQL strings are single-line to avoid whitespace questions.",
    "The SQL and JPQL text is never read from the .sql or .jpql files at run time; the Java files contain their own copy of the text."
  ]
}
```