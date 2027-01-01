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
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Notes", nullable = true, length = 400)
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@IdClass(ShopOrderKey.class)
@Table(name = "ShopOrders", schema = "{{schema}}")
public class ShopOrder {

    @Id
    @Column(name = "CompanyId", nullable = false)
    private int CompanyId;

    @Id
    @Column(name = "OrderId", nullable = false)
    private int OrderId;

    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "PlacedAt", nullable = false)
    private LocalDateTime PlacedAt;

    @Column(name = "IsCancelled", nullable = false)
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

    private static final long serialVersionUID = 1L;

    private int CompanyId;
    private int OrderId;

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) { return true; }
        if (!(o instanceof ShopOrderKey other)) { return false; }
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@IdClass(ShopOrderLineKey.class)
@Table(name = "ShopOrderLines", schema = "{{schema}}")
public class ShopOrderLine {

    @Id
    @Column(name = "CompanyId", nullable = false)
    private int CompanyId;

    @Id
    @Column(name = "OrderId", nullable = false)
    private int OrderId;

    @Id
    @Column(name = "LineNumber", nullable = false)
    private int LineNumber;

    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Column(name = "Description", nullable = false, length = 200)
    private String Description;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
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

    private static final long serialVersionUID = 1L;

    private int CompanyId;
    private int OrderId;
    private int LineNumber;

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int LineNumber) { this.LineNumber = LineNumber; }

    @Override
    public boolean equals(Object o) {
        if (this == o) { return true; }
        if (!(o instanceof ShopOrderLineKey other)) { return false; }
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
@IdClass(ShopOrderLineAllocationKey.class)
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
public class ShopOrderLineAllocation {

    @Id
    @Column(name = "CompanyId", nullable = false)
    private int CompanyId;

    @Id
    @Column(name = "OrderId", nullable = false)
    private int OrderId;

    @Id
    @Column(name = "LineNumber", nullable = false)
    private int LineNumber;

    @Id
    @Column(name = "AllocationId", nullable = false)
    private int AllocationId;

    @Column(name = "AllocatedQuantity", nullable = false)
    private int AllocatedQuantity;

    @Column(name = "Notes", nullable = true, length = 400)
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

    private static final long serialVersionUID = 1L;

    private int CompanyId;
    private int OrderId;
    private int LineNumber;
    private int AllocationId;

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
        if (this == o) { return true; }
        if (!(o instanceof ShopOrderLineAllocationKey other)) { return false; }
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Column(name = "ProductName", nullable = false, length = 100)
    private String ProductName;

    @Column(name = "Sku", nullable = false, length = 32)
    private String Sku;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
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
    @Column(name = "CarrierId", nullable = false)
    private int CarrierId;

    @Column(name = "Code", nullable = false, length = 5)
    private String Code;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    public int getCarrierId() { return CarrierId; }
    public void setCarrierId(int CarrierId) { this.CarrierId = CarrierId; }

    public String getCode() { return Code; }
    public void setCode(String Code) { this.Code = Code; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
}
```

FILE: FindCarriers.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCarriers {

    public static TypedQuery<ShopCarrier> findCarriers(EntityManager em) {
        String jpql = """
            SELECT c FROM ShopCarrier c ORDER BY c.CarrierId
            """;
        return em.createQuery(jpql, ShopCarrier.class);
    }
}
```

FILE: findCarriers.jpql | JpqlQuery
```text
SELECT c FROM ShopCarrier c ORDER BY c.CarrierId
```

FILE: FindProductsWithCheapLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithCheapLines {

    public static Query findProductsWithCheapLines(EntityManager em) {
        String sql = """
            SELECT p.ProductId AS ProductId, COUNT(*) AS Lines
            FROM {{schema}}.ShopProducts AS p
            INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId
            GROUP BY p.ProductId
            HAVING MIN(ol.UnitPrice) < 100
            """;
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

FILE: FindPremiumOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPremiumOrders {

    public static Query findPremiumOrders(EntityManager em) {
        String sql = """
            SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
            FROM {{schema}}.ShopOrderLines AS ol, {{schema}}.ShopProducts AS p
            WHERE p.ProductId = ol.ProductId
            GROUP BY ol.CompanyId, ol.OrderId
            HAVING MIN(p.UnitPrice) >= 100
            """;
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

FILE: FindProductsWithVaryingPrices.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithVaryingPrices {

    public static Query findProductsWithVaryingPrices(EntityManager em) {
        String sql = """
            SELECT p.ProductId AS ProductId, p.ProductName AS ProductName
            FROM {{schema}}.ShopProducts AS p
            INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId
            GROUP BY p.ProductId, p.ProductName
            HAVING 1 < COUNT(DISTINCT ol.UnitPrice)
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: findProductsWithVaryingPrices.sql | SqlQuery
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

    public static Query findLineVolumes(EntityManager em) {
        String sql = """
            SELECT ol.LineNumber AS LineNumber,
                   CASE WHEN ol.Quantity > 10 THEN 'bulk'
                        ELSE CASE WHEN ol.Quantity > 5 THEN 'several' ELSE 'single' END
                   END AS Volume
            FROM {{schema}}.ShopOrderLines AS ol
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: findLineVolumes.sql | SqlQuery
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

    public static Query findCustomerLabels(EntityManager em) {
        String sql = """
            SELECT c.CustomerId AS CustomerId,
                   CASE WHEN c.Notes IS NULL THEN c.Name
                        ELSE c.Name + ' (' + CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END + ')'
                   END AS Label
            FROM {{schema}}.ShopCustomers AS c
            """;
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

FILE: FindCustomerLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLines {

    public static Query findCustomerLines(EntityManager em) {
        String sql = """
            SELECT c.Name AS CustomerName, ol.Description AS Description
            FROM {{schema}}.ShopOrders AS o
            INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId
            INNER JOIN {{schema}}.ShopCustomers AS c ON c.CustomerId = o.CustomerId
            WHERE ol.Quantity > 8
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: findCustomerLines.sql | SqlQuery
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

    public static Query findTopOrders(EntityManager em) {
        String sql = """
            SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Value
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.CompanyId, ol.OrderId
            ORDER BY Value DESC
            """;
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

FILE: FindLineAllocations.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineAllocations {

    public static Query findLineAllocations(EntityManager em) {
        String sql = """
            SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId
            FROM {{schema}}.ShopOrderLines AS ol
            INNER JOIN {{schema}}.ShopProducts AS p ON p.ProductId = ol.ProductId
            LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a
                ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = 0
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: findLineAllocations.sql | SqlQuery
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
  "model": "Claude (Anthropic); exact version not confirmed by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only FindCarriers returns entities and is written as JPQL (SELECT c FROM ShopCarrier c). All other queries are projections written as native SQL with em.createNativeQuery, using the SQL text of the source files unchanged, so the rows come from the same statement on the same database. Reasons: JPQL has no LEN, no string + concatenation, no ORDER BY on a select alias, and COUNT returns Long instead of the int that Dapper returns. Native queries return Object[] rows with the JDBC types.",
    "The native query methods return jakarta.persistence.Query and not TypedQuery, because they return projections.",
    "Java property names keep the input's PascalCase spelling (for example CustomerId, with getCustomerId and setCustomerId). Boolean properties use getIsCancelled, setIsCancelled, getIsDiscontinued and setIsDiscontinued instead of the is-prefix form.",
    "Type mapping: int to int, string to String, DateTime to java.time.LocalDateTime (DATETIME2(3)), decimal to java.math.BigDecimal with precision 18 and scale 4, bit to boolean. CHAR(5) Code is mapped to String and returned padded, as the database returns it.",
    "ShopOrder, ShopOrderLine and ShopOrderLineAllocation use @IdClass with key classes ShopOrderKey, ShopOrderLineKey and ShopOrderLineAllocationKey. These key classes are written as JavaEntity files but are not marked @Entity, @Embeddable, @MappedSuperclass or @Converter, so they are not in the persistence unit's class list. I assume EclipseLink loads them through @IdClass from the class path.",
    "Foreign-key columns (ShopOrders.CustomerId, the order-line and allocation keys) are mapped as plain basic columns, not as relationships, so the property set and the query behaviour stay as in the input.",
    "ShopCustomer.CustomerId uses IDENTITY generation as in the table. ShopProduct.ProductId and ShopCarrier.CarrierId are not generated.",
    "Each entity is mapped to its table in the schema {{schema}} through the schema attribute of @Table, and every native SQL text uses {{schema}} as the schema of each table.",
    "FindTopOrders is ordered only by Value DESC, as in the source. Rows with equal Value have no defined order in the source either, and no tie-breaker was added.",
    "The file of the JPQL text is named findCarriers.jpql after the method name, and the native SQL files are named after the method names (for example findTopOrders.sql). The Java query classes are named after the source file names (for example FindTopOrders).",
    "Each query Java file holds its SQL or JPQL as a text block whose content equals the matching SqlQuery or JpqlQuery file, apart from indentation and line breaks.",
    "Native queries have no parameters. Every projection query has at least two select items, so each row is an Object[].",
    "No persistence.xml, configuration, connection string or package-info was written, as the task requires.",
    "The check reported that findCarriers returned other rows than the source query, but it did not show the expected rows, so the cause is not confirmed. My best reading is that the entity query had no defined order, so I added ORDER BY c.CarrierId to the JPQL (in both FindCarriers.java and findCarriers.jpql). This matches the clustered primary key order that a plain scan of ShopCarriers normally returns. If the difference lies elsewhere, this change may not fix it.",
    "The entity mapping of findCarriers (ShopCarrier, with Code as CHAR(5) read as a padded String) is kept unchanged, because the contract requires ShopCarrier entities as the result."
  ]
}
```