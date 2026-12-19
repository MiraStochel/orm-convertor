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
    private int customerId;

    @Column(name = "Name")
    private String name;

    @Column(name = "Notes")
    private String notes;

    public int getCustomerId() { return customerId; }
    public void setCustomerId(int customerId) { this.customerId = customerId; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public String getNotes() { return notes; }
    public void setNotes(String notes) { this.notes = notes; }
}
```

FILE: ShopOrderKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderKey implements Serializable {

    private int companyId;
    private int orderId;

    public ShopOrderKey() {
    }

    public ShopOrderKey(int companyId, int orderId) {
        this.companyId = companyId;
        this.orderId = orderId;
    }

    public int getCompanyId() { return companyId; }
    public void setCompanyId(int companyId) { this.companyId = companyId; }

    public int getOrderId() { return orderId; }
    public void setOrderId(int orderId) { this.orderId = orderId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderKey other)) return false;
        return companyId == other.companyId && orderId == other.orderId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(companyId, orderId);
    }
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
    private int companyId;

    @Id
    @Column(name = "OrderId")
    private int orderId;

    @Column(name = "CustomerId")
    private int customerId;

    @Column(name = "PlacedAt")
    private LocalDateTime placedAt;

    @Column(name = "IsCancelled")
    private boolean isCancelled;

    public int getCompanyId() { return companyId; }
    public void setCompanyId(int companyId) { this.companyId = companyId; }

    public int getOrderId() { return orderId; }
    public void setOrderId(int orderId) { this.orderId = orderId; }

    public int getCustomerId() { return customerId; }
    public void setCustomerId(int customerId) { this.customerId = customerId; }

    public LocalDateTime getPlacedAt() { return placedAt; }
    public void setPlacedAt(LocalDateTime placedAt) { this.placedAt = placedAt; }

    public boolean getIsCancelled() { return isCancelled; }
    public void setIsCancelled(boolean isCancelled) { this.isCancelled = isCancelled; }
}
```

FILE: ShopOrderLineKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineKey implements Serializable {

    private int companyId;
    private int orderId;
    private int lineNumber;

    public ShopOrderLineKey() {
    }

    public ShopOrderLineKey(int companyId, int orderId, int lineNumber) {
        this.companyId = companyId;
        this.orderId = orderId;
        this.lineNumber = lineNumber;
    }

    public int getCompanyId() { return companyId; }
    public void setCompanyId(int companyId) { this.companyId = companyId; }

    public int getOrderId() { return orderId; }
    public void setOrderId(int orderId) { this.orderId = orderId; }

    public int getLineNumber() { return lineNumber; }
    public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderLineKey other)) return false;
        return companyId == other.companyId
                && orderId == other.orderId
                && lineNumber == other.lineNumber;
    }

    @Override
    public int hashCode() {
        return Objects.hash(companyId, orderId, lineNumber);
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
    private int companyId;

    @Id
    @Column(name = "OrderId")
    private int orderId;

    @Id
    @Column(name = "LineNumber")
    private int lineNumber;

    @Column(name = "ProductId")
    private int productId;

    @Column(name = "Description")
    private String description;

    @Column(name = "Quantity")
    private int quantity;

    @Column(name = "UnitPrice")
    private BigDecimal unitPrice;

    public int getCompanyId() { return companyId; }
    public void setCompanyId(int companyId) { this.companyId = companyId; }

    public int getOrderId() { return orderId; }
    public void setOrderId(int orderId) { this.orderId = orderId; }

    public int getLineNumber() { return lineNumber; }
    public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }

    public int getProductId() { return productId; }
    public void setProductId(int productId) { this.productId = productId; }

    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }

    public int getQuantity() { return quantity; }
    public void setQuantity(int quantity) { this.quantity = quantity; }

    public BigDecimal getUnitPrice() { return unitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.unitPrice = unitPrice; }
}
```

FILE: ShopOrderLineAllocationKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineAllocationKey implements Serializable {

    private int companyId;
    private int orderId;
    private int lineNumber;
    private int allocationId;

    public ShopOrderLineAllocationKey() {
    }

    public ShopOrderLineAllocationKey(int companyId, int orderId, int lineNumber, int allocationId) {
        this.companyId = companyId;
        this.orderId = orderId;
        this.lineNumber = lineNumber;
        this.allocationId = allocationId;
    }

    public int getCompanyId() { return companyId; }
    public void setCompanyId(int companyId) { this.companyId = companyId; }

    public int getOrderId() { return orderId; }
    public void setOrderId(int orderId) { this.orderId = orderId; }

    public int getLineNumber() { return lineNumber; }
    public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }

    public int getAllocationId() { return allocationId; }
    public void setAllocationId(int allocationId) { this.allocationId = allocationId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderLineAllocationKey other)) return false;
        return companyId == other.companyId
                && orderId == other.orderId
                && lineNumber == other.lineNumber
                && allocationId == other.allocationId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(companyId, orderId, lineNumber, allocationId);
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
    private int companyId;

    @Id
    @Column(name = "OrderId")
    private int orderId;

    @Id
    @Column(name = "LineNumber")
    private int lineNumber;

    @Id
    @Column(name = "AllocationId")
    private int allocationId;

    @Column(name = "AllocatedQuantity")
    private int allocatedQuantity;

    @Column(name = "Notes")
    private String notes;

    public int getCompanyId() { return companyId; }
    public void setCompanyId(int companyId) { this.companyId = companyId; }

    public int getOrderId() { return orderId; }
    public void setOrderId(int orderId) { this.orderId = orderId; }

    public int getLineNumber() { return lineNumber; }
    public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }

    public int getAllocationId() { return allocationId; }
    public void setAllocationId(int allocationId) { this.allocationId = allocationId; }

    public int getAllocatedQuantity() { return allocatedQuantity; }
    public void setAllocatedQuantity(int allocatedQuantity) { this.allocatedQuantity = allocatedQuantity; }

    public String getNotes() { return notes; }
    public void setNotes(String notes) { this.notes = notes; }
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
    private int productId;

    @Column(name = "ProductName")
    private String productName;

    @Column(name = "Sku")
    private String sku;

    @Column(name = "UnitPrice")
    private BigDecimal unitPrice;

    @Column(name = "IsDiscontinued")
    private boolean isDiscontinued;

    public int getProductId() { return productId; }
    public void setProductId(int productId) { this.productId = productId; }

    public String getProductName() { return productName; }
    public void setProductName(String productName) { this.productName = productName; }

    public String getSku() { return sku; }
    public void setSku(String sku) { this.sku = sku; }

    public BigDecimal getUnitPrice() { return unitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.unitPrice = unitPrice; }

    public boolean getIsDiscontinued() { return isDiscontinued; }
    public void setIsDiscontinued(boolean isDiscontinued) { this.isDiscontinued = isDiscontinued; }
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
    private int carrierId;

    @Column(name = "Code")
    private String code;

    @Column(name = "Name")
    private String name;

    public int getCarrierId() { return carrierId; }
    public void setCarrierId(int carrierId) { this.carrierId = carrierId; }

    public String getCode() { return code; }
    public void setCode(String code) { this.code = code; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
}
```

FILE: FindCarriers.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCarriers {

    private static final String JPQL = """
        SELECT c FROM ShopCarrier c
        """;

    public static TypedQuery<ShopCarrier> findCarriers(EntityManager em) {
        return em.createQuery(JPQL, ShopCarrier.class);
    }
}
```

FILE: FindCarriers.jpql | JpqlQuery
```text
SELECT c FROM ShopCarrier c
```

FILE: FindCustomerLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLines {

    private static final String JPQL = """
        SELECT c.name, ol.description
        FROM ShopOrder o, ShopOrderLine ol, ShopCustomer c
        WHERE ol.companyId = o.companyId
          AND ol.orderId = o.orderId
          AND c.customerId = o.customerId
          AND ol.quantity > 8
        """;

    public static Query findCustomerLines(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindCustomerLines.jpql | JpqlQuery
```text
SELECT c.name, ol.description
FROM ShopOrder o, ShopOrderLine ol, ShopCustomer c
WHERE ol.companyId = o.companyId
  AND ol.orderId = o.orderId
  AND c.customerId = o.customerId
  AND ol.quantity > 8
```

FILE: FindLineVolumes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineVolumes {

    private static final String JPQL = """
        SELECT ol.lineNumber,
               CASE WHEN ol.quantity > 10 THEN 'bulk'
                    WHEN ol.quantity > 5 THEN 'several'
                    ELSE 'single'
               END
        FROM ShopOrderLine ol
        """;

    public static Query findLineVolumes(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindLineVolumes.jpql | JpqlQuery
```text
SELECT ol.lineNumber,
       CASE WHEN ol.quantity > 10 THEN 'bulk'
            WHEN ol.quantity > 5 THEN 'several'
            ELSE 'single'
       END
FROM ShopOrderLine ol
```

FILE: FindProductsWithVaryingPrices.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithVaryingPrices {

    private static final String JPQL = """
        SELECT p.productId, p.productName
        FROM ShopProduct p, ShopOrderLine ol
        WHERE ol.productId = p.productId
        GROUP BY p.productId, p.productName
        HAVING COUNT(DISTINCT ol.unitPrice) > 1
        """;

    public static Query findProductsWithVaryingPrices(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindProductsWithVaryingPrices.jpql | JpqlQuery
```text
SELECT p.productId, p.productName
FROM ShopProduct p, ShopOrderLine ol
WHERE ol.productId = p.productId
GROUP BY p.productId, p.productName
HAVING COUNT(DISTINCT ol.unitPrice) > 1
```

FILE: FindProductsWithCheapLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithCheapLines {

    private static final String SQL = """
        SELECT p.ProductId AS ProductId, COUNT(*) AS Lines
        FROM {{schema}}.ShopProducts AS p
        INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId
        GROUP BY p.ProductId
        HAVING MIN(ol.UnitPrice) < 100
        """;

    public static Query findProductsWithCheapLines(EntityManager em) {
        return em.createNativeQuery(SQL);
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

    private static final String SQL = """
        SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
        FROM {{schema}}.ShopOrderLines AS ol, {{schema}}.ShopProducts AS p
        WHERE p.ProductId = ol.ProductId
        GROUP BY ol.CompanyId, ol.OrderId
        HAVING MIN(p.UnitPrice) >= 100
        """;

    public static Query findPremiumOrders(EntityManager em) {
        return em.createNativeQuery(SQL);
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

FILE: FindCustomerLabels.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLabels {

    private static final String SQL = """
        SELECT c.CustomerId AS CustomerId,
               CASE WHEN c.Notes IS NULL THEN c.Name
                    ELSE c.Name + ' (' + CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END + ')'
               END AS Label
        FROM {{schema}}.ShopCustomers AS c
        """;

    public static Query findCustomerLabels(EntityManager em) {
        return em.createNativeQuery(SQL);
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

FILE: FindTopOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTopOrders {

    private static final String SQL = """
        SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Value
        FROM {{schema}}.ShopOrderLines AS ol
        GROUP BY ol.CompanyId, ol.OrderId
        ORDER BY Value DESC
        """;

    public static Query findTopOrders(EntityManager em) {
        return em.createNativeQuery(SQL);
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

    private static final String SQL = """
        SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId
        FROM {{schema}}.ShopOrderLines AS ol
        INNER JOIN {{schema}}.ShopProducts AS p ON p.ProductId = ol.ProductId
        LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a
            ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = 0
        """;

    public static Query findLineAllocations(EntityManager em) {
        return em.createNativeQuery(SQL);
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
  "model": "Claude (Anthropic); the exact version is not reported to me by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes map to the plural tables named in the SQL: ShopCustomer to ShopCustomers, ShopOrder to ShopOrders, ShopOrderLine to ShopOrderLines, ShopOrderLineAllocation to ShopOrderLineAllocations, ShopProduct to ShopProducts, ShopCarrier to ShopCarriers, all in the schema {{schema}}.",
    "Primary keys are inferred: ShopCustomer.CustomerId; ShopOrder (CompanyId, OrderId); ShopOrderLine (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId); ShopProduct.ProductId; ShopCarrier.CarrierId.",
    "Composite keys use @IdClass with one key class per entity (ShopOrderKey, ShopOrderLineKey, ShopOrderLineAllocationKey); the key classes are also given role JavaEntity because they are classes of the package.",
    "Column names equal the C# property names; field names are the camelCase forms of them; boolean properties keep the getter names getIsCancelled, getIsDiscontinued.",
    "Types: int to int, string to String, bool to boolean, DateTime to LocalDateTime, decimal to BigDecimal; no precision or length is given because the input does not state it.",
    "FindCarriers returns ShopCarrier entities through a TypedQuery; the JPQL selects the entity, which yields the same rows as the source select list.",
    "FindCustomerLines, FindLineVolumes and FindProductsWithVaryingPrices are written in JPQL. The inner joins are written as comma-separated FROM items with WHERE conditions, which select the same rows as the source ON joins. The CASE in FindLineVolumes is written flat, which gives the same value as the nested source CASE.",
    "FindProductsWithVaryingPrices writes 'HAVING 1 < COUNT(DISTINCT ...)' as 'HAVING COUNT(DISTINCT ...) > 1', which is the same condition.",
    "FindProductsWithCheapLines, FindPremiumOrders, FindCustomerLabels, FindTopOrders and FindLineAllocations are written as native T-SQL. Reasons: the COUNT results stay int as in the Dapper source instead of becoming Long; LEN, the + concatenation and the ORDER BY on an aggregate alias keep their SQL Server meaning; the LEFT JOIN condition on p.IsDiscontinued keeps its exact placement in the ON clause.",
    "Each native query's SQL is held in a private Java text block that is identical to the matching .sql file, so the Java file is self-contained for compilation; the {{schema}} placeholder is replaced inside the text block as well.",
    "Each JPQL query is likewise held in a private Java text block identical to the matching .jpql file.",
    "The JPQL file is named after the query (for example FindCarriers.jpql), not after the lower-case method name, so it sits beside the class file of the same name.",
    "Method names are the lower-camel-case forms of the query names (findCarriers and so on); the classes keep the names of the input files.",
    "The source queries have no ORDER BY, except FindTopOrders. Row order is therefore not guaranteed for those queries; only FindTopOrders is compared in order, and it is given the same ORDER BY as its source.",
    "The source queries that return DISTINCT counts or MIN/MAX values rely on SQL Server's arithmetic and comparison of decimal values; the native queries keep these semantics unchanged.",
    "The native queries return Object[] rows; COUNT values arrive as Integer and SUM values as BigDecimal, which corresponds to the int and decimal types of the Dapper source.",
    "The Name column is assumed to be non-null where the input's C# type is non-nullable string; the native label query keeps the original + semantics, so a NULL Name yields a NULL label, as in the source.",
    "No persistence.xml, connection string or EclipseLink property is given, as the task requires."
  ]
}
```