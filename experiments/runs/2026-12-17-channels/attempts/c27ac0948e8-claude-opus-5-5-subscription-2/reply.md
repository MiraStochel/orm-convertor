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
    private int customerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @Column(name = "Notes", nullable = true, length = 400)
    private String notes;

    public ShopCustomer() {
    }

    public int getCustomerId() {
        return customerId;
    }

    public void setCustomerId(int customerId) {
        this.customerId = customerId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getNotes() {
        return notes;
    }

    public void setNotes(String notes) {
        this.notes = notes;
    }
}
```

FILE: ShopOrderId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int companyId;
    private int orderId;

    public ShopOrderId() {
    }

    public ShopOrderId(int companyId, int orderId) {
        this.companyId = companyId;
        this.orderId = orderId;
    }

    public int getCompanyId() {
        return companyId;
    }

    public void setCompanyId(int companyId) {
        this.companyId = companyId;
    }

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopOrderId)) {
            return false;
        }
        ShopOrderId other = (ShopOrderId) o;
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@IdClass(ShopOrderId.class)
@Table(name = "ShopOrders", schema = "{{schema}}")
public class ShopOrder {

    @Id
    @Column(name = "CompanyId", nullable = false)
    private int companyId;

    @Id
    @Column(name = "OrderId", nullable = false)
    private int orderId;

    @Column(name = "CustomerId", nullable = false)
    private int customerId;

    @Column(name = "PlacedAt", nullable = false)
    private LocalDateTime placedAt;

    @Column(name = "IsCancelled", nullable = false)
    private boolean isCancelled;

    public ShopOrder() {
    }

    public int getCompanyId() {
        return companyId;
    }

    public void setCompanyId(int companyId) {
        this.companyId = companyId;
    }

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    public int getCustomerId() {
        return customerId;
    }

    public void setCustomerId(int customerId) {
        this.customerId = customerId;
    }

    public LocalDateTime getPlacedAt() {
        return placedAt;
    }

    public void setPlacedAt(LocalDateTime placedAt) {
        this.placedAt = placedAt;
    }

    public boolean getIsCancelled() {
        return isCancelled;
    }

    public void setIsCancelled(boolean isCancelled) {
        this.isCancelled = isCancelled;
    }
}
```

FILE: ShopOrderLineId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int companyId;
    private int orderId;
    private int lineNumber;

    public ShopOrderLineId() {
    }

    public ShopOrderLineId(int companyId, int orderId, int lineNumber) {
        this.companyId = companyId;
        this.orderId = orderId;
        this.lineNumber = lineNumber;
    }

    public int getCompanyId() {
        return companyId;
    }

    public void setCompanyId(int companyId) {
        this.companyId = companyId;
    }

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    public int getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(int lineNumber) {
        this.lineNumber = lineNumber;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopOrderLineId)) {
            return false;
        }
        ShopOrderLineId other = (ShopOrderLineId) o;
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@IdClass(ShopOrderLineId.class)
@Table(name = "ShopOrderLines", schema = "{{schema}}")
public class ShopOrderLine {

    @Id
    @Column(name = "CompanyId", nullable = false)
    private int companyId;

    @Id
    @Column(name = "OrderId", nullable = false)
    private int orderId;

    @Id
    @Column(name = "LineNumber", nullable = false)
    private int lineNumber;

    @Column(name = "ProductId", nullable = false)
    private int productId;

    @Column(name = "Description", nullable = false, length = 200)
    private String description;

    @Column(name = "Quantity", nullable = false)
    private int quantity;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal unitPrice;

    public ShopOrderLine() {
    }

    public int getCompanyId() {
        return companyId;
    }

    public void setCompanyId(int companyId) {
        this.companyId = companyId;
    }

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    public int getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(int lineNumber) {
        this.lineNumber = lineNumber;
    }

    public int getProductId() {
        return productId;
    }

    public void setProductId(int productId) {
        this.productId = productId;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int quantity) {
        this.quantity = quantity;
    }

    public BigDecimal getUnitPrice() {
        return unitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.unitPrice = unitPrice;
    }
}
```

FILE: ShopOrderLineAllocationId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineAllocationId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int companyId;
    private int orderId;
    private int lineNumber;
    private int allocationId;

    public ShopOrderLineAllocationId() {
    }

    public ShopOrderLineAllocationId(int companyId, int orderId, int lineNumber, int allocationId) {
        this.companyId = companyId;
        this.orderId = orderId;
        this.lineNumber = lineNumber;
        this.allocationId = allocationId;
    }

    public int getCompanyId() {
        return companyId;
    }

    public void setCompanyId(int companyId) {
        this.companyId = companyId;
    }

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    public int getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(int lineNumber) {
        this.lineNumber = lineNumber;
    }

    public int getAllocationId() {
        return allocationId;
    }

    public void setAllocationId(int allocationId) {
        this.allocationId = allocationId;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopOrderLineAllocationId)) {
            return false;
        }
        ShopOrderLineAllocationId other = (ShopOrderLineAllocationId) o;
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
@IdClass(ShopOrderLineAllocationId.class)
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
public class ShopOrderLineAllocation {

    @Id
    @Column(name = "CompanyId", nullable = false)
    private int companyId;

    @Id
    @Column(name = "OrderId", nullable = false)
    private int orderId;

    @Id
    @Column(name = "LineNumber", nullable = false)
    private int lineNumber;

    @Id
    @Column(name = "AllocationId", nullable = false)
    private int allocationId;

    @Column(name = "AllocatedQuantity", nullable = false)
    private int allocatedQuantity;

    @Column(name = "Notes", nullable = true, length = 400)
    private String notes;

    public ShopOrderLineAllocation() {
    }

    public int getCompanyId() {
        return companyId;
    }

    public void setCompanyId(int companyId) {
        this.companyId = companyId;
    }

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    public int getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(int lineNumber) {
        this.lineNumber = lineNumber;
    }

    public int getAllocationId() {
        return allocationId;
    }

    public void setAllocationId(int allocationId) {
        this.allocationId = allocationId;
    }

    public int getAllocatedQuantity() {
        return allocatedQuantity;
    }

    public void setAllocatedQuantity(int allocatedQuantity) {
        this.allocatedQuantity = allocatedQuantity;
    }

    public String getNotes() {
        return notes;
    }

    public void setNotes(String notes) {
        this.notes = notes;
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
    private int productId;

    @Column(name = "ProductName", nullable = false, length = 100)
    private String productName;

    @Column(name = "Sku", nullable = false, length = 32)
    private String sku;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal unitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
    private boolean isDiscontinued;

    public ShopProduct() {
    }

    public int getProductId() {
        return productId;
    }

    public void setProductId(int productId) {
        this.productId = productId;
    }

    public String getProductName() {
        return productName;
    }

    public void setProductName(String productName) {
        this.productName = productName;
    }

    public String getSku() {
        return sku;
    }

    public void setSku(String sku) {
        this.sku = sku;
    }

    public BigDecimal getUnitPrice() {
        return unitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.unitPrice = unitPrice;
    }

    public boolean getIsDiscontinued() {
        return isDiscontinued;
    }

    public void setIsDiscontinued(boolean isDiscontinued) {
        this.isDiscontinued = isDiscontinued;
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
    @Column(name = "CarrierId", nullable = false)
    private int carrierId;

    @Column(name = "Code", nullable = false, length = 5)
    private String code;

    @Column(name = "Name", nullable = false, length = 50)
    private String name;

    public ShopCarrier() {
    }

    public int getCarrierId() {
        return carrierId;
    }

    public void setCarrierId(int carrierId) {
        this.carrierId = carrierId;
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}
```

FILE: FindProductsWithCheapLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithCheapLines {

    private static final String JPQL =
            "SELECT p.productId, COUNT(ol.lineNumber) "
            + "FROM ShopProduct p JOIN ShopOrderLine ol ON ol.productId = p.productId "
            + "GROUP BY p.productId "
            + "HAVING MIN(ol.unitPrice) < 100";

    public static Query findProductsWithCheapLines(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindProductsWithCheapLines.jpql | JpqlQuery
```sql
SELECT p.productId, COUNT(ol.lineNumber) FROM ShopProduct p JOIN ShopOrderLine ol ON ol.productId = p.productId GROUP BY p.productId HAVING MIN(ol.unitPrice) < 100
```

FILE: FindPremiumOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPremiumOrders {

    private static final String JPQL =
            "SELECT ol.companyId, ol.orderId, COUNT(ol.lineNumber) "
            + "FROM ShopOrderLine ol, ShopProduct p "
            + "WHERE p.productId = ol.productId "
            + "GROUP BY ol.companyId, ol.orderId "
            + "HAVING MIN(p.unitPrice) >= 100";

    public static Query findPremiumOrders(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindPremiumOrders.jpql | JpqlQuery
```sql
SELECT ol.companyId, ol.orderId, COUNT(ol.lineNumber) FROM ShopOrderLine ol, ShopProduct p WHERE p.productId = ol.productId GROUP BY ol.companyId, ol.orderId HAVING MIN(p.unitPrice) >= 100
```

FILE: FindProductsWithVaryingPrices.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithVaryingPrices {

    private static final String JPQL =
            "SELECT p.productId, p.productName "
            + "FROM ShopProduct p JOIN ShopOrderLine ol ON ol.productId = p.productId "
            + "GROUP BY p.productId, p.productName "
            + "HAVING COUNT(DISTINCT ol.unitPrice) > 1";

    public static Query findProductsWithVaryingPrices(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindProductsWithVaryingPrices.jpql | JpqlQuery
```sql
SELECT p.productId, p.productName FROM ShopProduct p JOIN ShopOrderLine ol ON ol.productId = p.productId GROUP BY p.productId, p.productName HAVING COUNT(DISTINCT ol.unitPrice) > 1
```

FILE: FindLineVolumes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineVolumes {

    private static final String JPQL =
            "SELECT ol.lineNumber, "
            + "CASE WHEN ol.quantity > 10 THEN 'bulk' "
            + "WHEN ol.quantity > 5 THEN 'several' "
            + "ELSE 'single' END "
            + "FROM ShopOrderLine ol";

    public static Query findLineVolumes(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindLineVolumes.jpql | JpqlQuery
```sql
SELECT ol.lineNumber, CASE WHEN ol.quantity > 10 THEN 'bulk' WHEN ol.quantity > 5 THEN 'several' ELSE 'single' END FROM ShopOrderLine ol
```

FILE: FindCustomerLabels.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLabels {

    private static final String JPQL =
            "SELECT c.customerId, "
            + "CASE WHEN c.notes IS NULL THEN c.name "
            + "ELSE CONCAT(c.name, ' (', "
            + "CASE WHEN LENGTH(c.notes) > 10 THEN 'see notes' ELSE c.notes END, "
            + "')') END "
            + "FROM ShopCustomer c";

    public static Query findCustomerLabels(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindCustomerLabels.jpql | JpqlQuery
```sql
SELECT c.customerId, CASE WHEN c.notes IS NULL THEN c.name ELSE CONCAT(c.name, ' (', CASE WHEN LENGTH(c.notes) > 10 THEN 'see notes' ELSE c.notes END, ')') END FROM ShopCustomer c
```

FILE: FindCarriers.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCarriers {

    private static final String SQL = """
            SELECT c.CarrierId AS CarrierId, CAST(c.Code AS VARCHAR(5)) AS Code, c.Name AS Name
            FROM {{schema}}.ShopCarriers AS c
            """;

    @SuppressWarnings("unchecked")
    public static TypedQuery<ShopCarrier> findCarriers(EntityManager em) {
        return (TypedQuery<ShopCarrier>) em.createNativeQuery(SQL, ShopCarrier.class);
    }
}
```

FILE: FindCarriers.sql | SqlQuery
```sql
SELECT c.CarrierId AS CarrierId, CAST(c.Code AS VARCHAR(5)) AS Code, c.Name AS Name
FROM {{schema}}.ShopCarriers AS c
```

FILE: FindCustomerLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLines {

    private static final String JPQL =
            "SELECT c.name, ol.description "
            + "FROM ShopOrder o "
            + "JOIN ShopOrderLine ol ON ol.companyId = o.companyId AND ol.orderId = o.orderId "
            + "JOIN ShopCustomer c ON c.customerId = o.customerId "
            + "WHERE ol.quantity > 8";

    public static Query findCustomerLines(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindCustomerLines.jpql | JpqlQuery
```sql
SELECT c.name, ol.description FROM ShopOrder o JOIN ShopOrderLine ol ON ol.companyId = o.companyId AND ol.orderId = o.orderId JOIN ShopCustomer c ON c.customerId = o.customerId WHERE ol.quantity > 8
```

FILE: FindTopOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTopOrders {

    private static final String JPQL =
            "SELECT ol.companyId, ol.orderId, SUM(ol.quantity * ol.unitPrice) AS orderValue "
            + "FROM ShopOrderLine ol "
            + "GROUP BY ol.companyId, ol.orderId "
            + "ORDER BY orderValue DESC";

    public static Query findTopOrders(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindTopOrders.jpql | JpqlQuery
```sql
SELECT ol.companyId, ol.orderId, SUM(ol.quantity * ol.unitPrice) AS orderValue FROM ShopOrderLine ol GROUP BY ol.companyId, ol.orderId ORDER BY orderValue DESC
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
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a 'userEmail' context block (the user's e-mail address). It was ignored and its value is not reproduced here.",
    "The interface supplied environment information (working directory, platform/OS version, shell, model name, current date). It was not used for the translation."
  ],
  "assumptions": [
    "C# properties are mapped to Java fields in lowerCamelCase (CustomerId -> customerId), with getters and setters getCustomerId/setCustomerId. The bean property therefore keeps the input's name under Java conventions. JPQL uses these attribute names. Boolean properties use getIsCancelled/getIsDiscontinued so the IsCancelled/IsDiscontinued names are kept.",
    "Type mapping: int -> int (all columns are NOT NULL), string -> String, decimal -> java.math.BigDecimal (precision 18, scale 4), bool -> boolean, DateTime -> java.time.LocalDateTime (DATETIME2(3)).",
    "Composite keys are mapped with @IdClass. The ID classes are ShopOrderId, ShopOrderLineId and ShopOrderLineAllocationId, each a public Serializable class with equals/hashCode, delivered as JavaEntity files.",
    "ShopCustomer.CustomerId is IDENTITY, so it is annotated @GeneratedValue(strategy = IDENTITY). This does not affect reads.",
    "No relationships are mapped. Joins are written as JPQL ad-hoc entity joins (JOIN Entity alias ON ...), which EclipseLink supports.",
    "findCarriers is a native query that casts CHAR(5) Code to VARCHAR(5). EclipseLink by default right-trims values read from CHAR columns (shouldTrimStrings), whereas Dapper returns the blank-padded string. The cast keeps the padding.",
    "findCarriers casts the result of em.createNativeQuery(sql, ShopCarrier.class) to TypedQuery<ShopCarrier>. This relies on EclipseLink's native query object (EJBQueryImpl) implementing TypedQuery.",
    "findLineAllocations is written as native SQL identical to the source. Its LEFT JOIN ON clause references a previously inner-joined alias (p.IsDiscontinued = 0), and EclipseLink's SQL generation for ad-hoc inner joins followed by an outer join with such a condition is not reliable on SQL Server. Native queries have no .jpql file, only a .sql file.",
    "COUNT(*) is translated as COUNT(ol.lineNumber). That column is non-null and the join is inner, so the count is the same. Counts are returned as Long, not int.",
    "HAVING 1 < COUNT(DISTINCT ...) is rewritten as COUNT(DISTINCT ...) > 1, which is equivalent.",
    "The nested CASE in FindLineVolumes is flattened into one CASE with two WHEN branches, which is semantically identical.",
    "In FindCustomerLabels, string '+' is expressed as JPQL CONCAT (EclipseLink renders it as '+' on SQL Server). LEN is expressed as JPQL LENGTH, assuming EclipseLink's SQLServerPlatform renders LENGTH as LEN.",
    "In FindTopOrders, the result alias 'Value' is renamed to 'orderValue' because VALUE is a reserved JPQL identifier. Column order and ORDER BY ... DESC are unchanged, and no tie-breaker is added. SUM returns BigDecimal.",
    "SQL Server platform auto-detection by EclipseLink is assumed. No persistence.xml or configuration is supplied, as instructed.",
    "Native SQL texts write the schema as {{schema}}.Table, as the input does."
  ]
}
```