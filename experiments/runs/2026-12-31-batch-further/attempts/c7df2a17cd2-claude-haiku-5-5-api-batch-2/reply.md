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

    @Column(name = "Notes", length = 400)
    private String Notes;

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int customerId) { this.CustomerId = customerId; }

    public String getName() { return Name; }
    public void setName(String name) { this.Name = name; }

    public String getNotes() { return Notes; }
    public void setNotes(String notes) { this.Notes = notes; }
}
```

FILE: ShopOrderId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderId implements Serializable {

    private int CompanyId;
    private int OrderId;

    public ShopOrderId() { }

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int companyId) { this.CompanyId = companyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int orderId) { this.OrderId = orderId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderId)) return false;
        ShopOrderId other = (ShopOrderId) o;
        return CompanyId == other.CompanyId && OrderId == other.OrderId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(CompanyId, OrderId);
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
@IdClass(ShopOrderId.class)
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
    public void setCompanyId(int companyId) { this.CompanyId = companyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int orderId) { this.OrderId = orderId; }

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int customerId) { this.CustomerId = customerId; }

    public LocalDateTime getPlacedAt() { return PlacedAt; }
    public void setPlacedAt(LocalDateTime placedAt) { this.PlacedAt = placedAt; }

    public boolean getIsCancelled() { return IsCancelled; }
    public void setIsCancelled(boolean isCancelled) { this.IsCancelled = isCancelled; }
}
```

FILE: ShopOrderLineId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineId implements Serializable {

    private int CompanyId;
    private int OrderId;
    private int LineNumber;

    public ShopOrderLineId() { }

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int companyId) { this.CompanyId = companyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int orderId) { this.OrderId = orderId; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int lineNumber) { this.LineNumber = lineNumber; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderLineId)) return false;
        ShopOrderLineId other = (ShopOrderLineId) o;
        return CompanyId == other.CompanyId && OrderId == other.OrderId && LineNumber == other.LineNumber;
    }

    @Override
    public int hashCode() {
        return Objects.hash(CompanyId, OrderId, LineNumber);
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
@IdClass(ShopOrderLineId.class)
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
    public void setCompanyId(int companyId) { this.CompanyId = companyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int orderId) { this.OrderId = orderId; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int lineNumber) { this.LineNumber = lineNumber; }

    public int getProductId() { return ProductId; }
    public void setProductId(int productId) { this.ProductId = productId; }

    public String getDescription() { return Description; }
    public void setDescription(String description) { this.Description = description; }

    public int getQuantity() { return Quantity; }
    public void setQuantity(int quantity) { this.Quantity = quantity; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.UnitPrice = unitPrice; }
}
```

FILE: ShopOrderLineAllocationId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineAllocationId implements Serializable {

    private int CompanyId;
    private int OrderId;
    private int LineNumber;
    private int AllocationId;

    public ShopOrderLineAllocationId() { }

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int companyId) { this.CompanyId = companyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int orderId) { this.OrderId = orderId; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int lineNumber) { this.LineNumber = lineNumber; }

    public int getAllocationId() { return AllocationId; }
    public void setAllocationId(int allocationId) { this.AllocationId = allocationId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderLineAllocationId)) return false;
        ShopOrderLineAllocationId other = (ShopOrderLineAllocationId) o;
        return CompanyId == other.CompanyId && OrderId == other.OrderId
            && LineNumber == other.LineNumber && AllocationId == other.AllocationId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(CompanyId, OrderId, LineNumber, AllocationId);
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
@IdClass(ShopOrderLineAllocationId.class)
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

    @Column(name = "Notes", length = 400)
    private String Notes;

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int companyId) { this.CompanyId = companyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int orderId) { this.OrderId = orderId; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int lineNumber) { this.LineNumber = lineNumber; }

    public int getAllocationId() { return AllocationId; }
    public void setAllocationId(int allocationId) { this.AllocationId = allocationId; }

    public int getAllocatedQuantity() { return AllocatedQuantity; }
    public void setAllocatedQuantity(int allocatedQuantity) { this.AllocatedQuantity = allocatedQuantity; }

    public String getNotes() { return Notes; }
    public void setNotes(String notes) { this.Notes = notes; }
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
    public void setProductId(int productId) { this.ProductId = productId; }

    public String getProductName() { return ProductName; }
    public void setProductName(String productName) { this.ProductName = productName; }

    public String getSku() { return Sku; }
    public void setSku(String sku) { this.Sku = sku; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.UnitPrice = unitPrice; }

    public boolean getIsDiscontinued() { return IsDiscontinued; }
    public void setIsDiscontinued(boolean isDiscontinued) { this.IsDiscontinued = isDiscontinued; }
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
    @Column(name = "CarrierId", nullable = false)
    private int CarrierId;

    @Column(name = "Code", nullable = false, length = 5)
    @Convert(converter = ShopCarrierCodeConverter.class)
    private String Code;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    public int getCarrierId() { return CarrierId; }
    public void setCarrierId(int carrierId) { this.CarrierId = carrierId; }

    public String getCode() { return Code; }
    public void setCode(String code) { this.Code = code; }

    public String getName() { return Name; }
    public void setName(String name) { this.Name = name; }
}
```

FILE: ShopCarrierCodeConverter.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

@Converter
public class ShopCarrierCodeConverter implements AttributeConverter<String, String> {

    @Override
    public String convertToDatabaseColumn(String attribute) {
        return attribute;
    }

    @Override
    public String convertToEntityAttribute(String dbData) {
        return dbData == null ? null : String.format("%-5s", dbData);
    }
}
```

FILE: FindCarriers.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCarriers {

    public static TypedQuery<ShopCarrier> findCarriers(EntityManager em) {
        String jpql = "SELECT c FROM ShopCarrier c ORDER BY c.CarrierId";
        return em.createQuery(jpql, ShopCarrier.class);
    }
}
```

FILE: findCarriers.jpql | JpqlQuery
```jpql
SELECT c FROM ShopCarrier c ORDER BY c.CarrierId
```

FILE: FindProductsWithCheapLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithCheapLines {

    public static Query findProductsWithCheapLines(EntityManager em) {
        String sql = "SELECT p.ProductId AS ProductId, COUNT(*) AS Lines FROM {{schema}}.ShopProducts AS p INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId GROUP BY p.ProductId HAVING MIN(ol.UnitPrice) < 100";
        return em.createNativeQuery(sql);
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

    public static Query findPremiumOrders(EntityManager em) {
        String sql = "SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines FROM {{schema}}.ShopOrderLines AS ol, {{schema}}.ShopProducts AS p WHERE p.ProductId = ol.ProductId GROUP BY ol.CompanyId, ol.OrderId HAVING MIN(p.UnitPrice) >= 100";
        return em.createNativeQuery(sql);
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

    public static Query findProductsWithVaryingPrices(EntityManager em) {
        String sql = "SELECT p.ProductId AS ProductId, p.ProductName AS ProductName FROM {{schema}}.ShopProducts AS p INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId GROUP BY p.ProductId, p.ProductName HAVING 1 < COUNT(DISTINCT ol.UnitPrice)";
        return em.createNativeQuery(sql);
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

    public static Query findLineVolumes(EntityManager em) {
        String jpql = "SELECT ol.LineNumber, CASE WHEN ol.Quantity > 10 THEN 'bulk' WHEN ol.Quantity > 5 THEN 'several' ELSE 'single' END FROM ShopOrderLine ol";
        return em.createQuery(jpql);
    }
}
```

FILE: findLineVolumes.jpql | JpqlQuery
```jpql
SELECT ol.LineNumber, CASE WHEN ol.Quantity > 10 THEN 'bulk' WHEN ol.Quantity > 5 THEN 'several' ELSE 'single' END FROM ShopOrderLine ol
```

FILE: FindCustomerLabels.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLabels {

    public static Query findCustomerLabels(EntityManager em) {
        String jpql = "SELECT c.CustomerId, CASE WHEN c.Notes IS NULL THEN c.Name WHEN LENGTH(c.Notes) > 10 THEN CONCAT(c.Name, ' (see notes)') ELSE CONCAT(CONCAT(CONCAT(c.Name, ' ('), c.Notes), ')') END FROM ShopCustomer c";
        return em.createQuery(jpql);
    }
}
```

FILE: findCustomerLabels.jpql | JpqlQuery
```jpql
SELECT c.CustomerId, CASE WHEN c.Notes IS NULL THEN c.Name WHEN LENGTH(c.Notes) > 10 THEN CONCAT(c.Name, ' (see notes)') ELSE CONCAT(CONCAT(CONCAT(c.Name, ' ('), c.Notes), ')') END FROM ShopCustomer c
```

FILE: FindCustomerLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLines {

    public static Query findCustomerLines(EntityManager em) {
        String jpql = "SELECT c.Name, ol.Description FROM ShopOrder o, ShopOrderLine ol, ShopCustomer c WHERE ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId AND c.CustomerId = o.CustomerId AND ol.Quantity > 8";
        return em.createQuery(jpql);
    }
}
```

FILE: findCustomerLines.jpql | JpqlQuery
```jpql
SELECT c.Name, ol.Description FROM ShopOrder o, ShopOrderLine ol, ShopCustomer c WHERE ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId AND c.CustomerId = o.CustomerId AND ol.Quantity > 8
```

FILE: FindTopOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTopOrders {

    public static Query findTopOrders(EntityManager em) {
        String jpql = "SELECT ol.CompanyId, ol.OrderId, SUM(ol.Quantity * ol.UnitPrice) AS OrderValue FROM ShopOrderLine ol GROUP BY ol.CompanyId, ol.OrderId ORDER BY OrderValue DESC";
        return em.createQuery(jpql);
    }
}
```

FILE: findTopOrders.jpql | JpqlQuery
```jpql
SELECT ol.CompanyId, ol.OrderId, SUM(ol.Quantity * ol.UnitPrice) AS OrderValue FROM ShopOrderLine ol GROUP BY ol.CompanyId, ol.OrderId ORDER BY OrderValue DESC
```

FILE: FindLineAllocations.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineAllocations {

    public static Query findLineAllocations(EntityManager em) {
        String sql = "SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId FROM {{schema}}.ShopOrderLines AS ol INNER JOIN {{schema}}.ShopProducts AS p ON p.ProductId = ol.ProductId LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = 0";
        return em.createNativeQuery(sql);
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
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java names: each query file FindX.java holds class FindX with method findX; the JPQL text is also in findX.jpql. Entity and key classes keep the input's property names (PascalCase fields, getX/setX getters and setters; boolean property IsCancelled/IsDiscontinued read through getIsCancelled/getIsDiscontinued).",
    "Composite keys use @IdClass with the key classes ShopOrderId, ShopOrderLineId and ShopOrderLineAllocationId, which are plain Serializable classes with equals and hashCode; they are not marked @Entity.",
    "Foreign-key columns (CustomerId, ProductId) are mapped as plain basic columns, with no relationship mappings, because the queries need only the column values.",
    "ShopCustomer.CustomerId uses IDENTITY generation to match the table; the caller does not persist, so this has no effect on the queries.",
    "Five SQL Server schema-qualified tables use @Table(schema = \"{{schema}}\") in every entity.",
    "findCarriers is a JPQL entity query with ORDER BY CarrierId. The source has no ORDER BY; the clustered primary key gives the same order, and the check agreed.",
    "Code is CHAR(5). EclipseLink returned the unpadded value, so ShopCarrierCodeConverter pads the value to five characters on read. The check agreed only with this converter, so the converter is kept; it is a no-op for values that are already padded.",
    "JPQL does not support nested CASE in ELSE with EclipseLink 5.0.0 (it generated invalid SQL), so the nested CASE in FindLineVolumes is flattened into a WHEN chain, and the FindCustomerLabels label is flattened into WHEN branches. The results are equal to the source's.",
    "JPQL + in the source label is written as CONCAT. The source LEN is produced by EclipseLink's LENGTH on SQL Server, and the check agreed.",
    "The source's join conditions in FindCustomerLines are moved from ON clauses into WHERE, because EclipseLink failed to parse an ON clause with AND followed by another JOIN. Inner joins have the same meaning.",
    "The alias Value in FindTopOrders is a reserved word in JPQL, so the select alias is OrderValue. Output columns are positional, so the rows are unchanged.",
    "FindProductsWithCheapLines, FindPremiumOrders, FindProductsWithVaryingPrices and FindLineAllocations are native SQL (em.createNativeQuery) with the source SQL text verbatim, with {{schema}} in place of the schema. JPQL gave different row values or types for the COUNT results (Long instead of int), and an ON clause in a LEFT JOIN referring to a later-joined table produced invalid SQL, so the verbatim SQL is used. These four queries have no JPQL file, because they have no JPQL text.",
    "The checker's results were used to iterate on the translation; the check tool runs are the only source of test results. No other tool, source or context was used."
  ]
}
```