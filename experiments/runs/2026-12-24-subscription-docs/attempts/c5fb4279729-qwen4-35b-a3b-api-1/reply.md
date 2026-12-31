FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Basic;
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
    private Integer customerId;

    @Basic
    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @Basic
    @Column(name = "Notes", length = 400)
    private String notes;

    public Integer getCustomerId() {
        return customerId;
    }

    public void setCustomerId(Integer customerId) {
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

FILE: ShopProduct.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

import jakarta.persistence.Basic;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {

    @Id
    @Column(name = "ProductId", nullable = false)
    private Integer productId;

    @Basic
    @Column(name = "ProductName", nullable = false, length = 100)
    private String productName;

    @Basic
    @Column(name = "Sku", nullable = false, length = 32)
    private String sku;

    @Basic
    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal unitPrice;

    @Basic
    @Column(name = "IsDiscontinued", nullable = false)
    private Boolean isDiscontinued;

    public Integer getProductId() {
        return productId;
    }

    public void setProductId(Integer productId) {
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

    public Boolean getIsDiscontinued() {
        return isDiscontinued;
    }

    public void setIsDiscontinued(Boolean isDiscontinued) {
        this.isDiscontinued = isDiscontinued;
    }
}
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

import jakarta.persistence.Basic;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@IdClass(ShopOrderPK.class)
@Table(name = "ShopOrders", schema = "{{schema}}")
public class ShopOrder {

    @Id
    @Column(name = "CompanyId", nullable = false)
    private Integer companyId;

    @Id
    @Column(name = "OrderId", nullable = false)
    private Integer orderId;

    @Basic
    @Column(name = "CustomerId", nullable = false)
    private Integer customerId;

    @Basic
    @Column(name = "PlacedAt", nullable = false)
    private LocalDateTime placedAt;

    @Basic
    @Column(name = "IsCancelled", nullable = false)
    private Boolean isCancelled;

    public Integer getCompanyId() {
        return companyId;
    }

    public void setCompanyId(Integer companyId) {
        this.companyId = companyId;
    }

    public Integer getOrderId() {
        return orderId;
    }

    public void setOrderId(Integer orderId) {
        this.orderId = orderId;
    }

    public Integer getCustomerId() {
        return customerId;
    }

    public void setCustomerId(Integer customerId) {
        this.customerId = customerId;
    }

    public LocalDateTime getPlacedAt() {
        return placedAt;
    }

    public void setPlacedAt(LocalDateTime placedAt) {
        this.placedAt = placedAt;
    }

    public Boolean getIsCancelled() {
        return isCancelled;
    }

    public void setIsCancelled(Boolean isCancelled) {
        this.isCancelled = isCancelled;
    }
}
```

FILE: ShopOrderPK.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderPK implements Serializable {

    private static final long serialVersionUID = 1L;

    private Integer companyId;
    private Integer orderId;

    public ShopOrderPK() {
    }

    public Integer getCompanyId() {
        return companyId;
    }

    public void setCompanyId(Integer companyId) {
        this.companyId = companyId;
    }

    public Integer getOrderId() {
        return orderId;
    }

    public void setOrderId(Integer orderId) {
        this.orderId = orderId;
    }

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof ShopOrderPK)) {
            return false;
        }
        ShopOrderPK otherKey = (ShopOrderPK) other;
        return Objects.equals(companyId, otherKey.companyId)
                && Objects.equals(orderId, otherKey.orderId);
    }

    @Override
    public int hashCode() {
        return Objects.hash(companyId, orderId);
    }
}
```

FILE: ShopOrderLine.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

import jakarta.persistence.Basic;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@IdClass(ShopOrderLinePK.class)
@Table(name = "ShopOrderLines", schema = "{{schema}}")
public class ShopOrderLine {

    @Id
    @Column(name = "CompanyId", nullable = false)
    private Integer companyId;

    @Id
    @Column(name = "OrderId", nullable = false)
    private Integer orderId;

    @Id
    @Column(name = "LineNumber", nullable = false)
    private Integer lineNumber;

    @Basic
    @Column(name = "ProductId", nullable = false)
    private Integer productId;

    @Basic
    @Column(name = "Description", nullable = false, length = 200)
    private String description;

    @Basic
    @Column(name = "Quantity", nullable = false)
    private Integer quantity;

    @Basic
    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal unitPrice;

    public Integer getCompanyId() {
        return companyId;
    }

    public void setCompanyId(Integer companyId) {
        this.companyId = companyId;
    }

    public Integer getOrderId() {
        return orderId;
    }

    public void setOrderId(Integer orderId) {
        this.orderId = orderId;
    }

    public Integer getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(Integer lineNumber) {
        this.lineNumber = lineNumber;
    }

    public Integer getProductId() {
        return productId;
    }

    public void setProductId(Integer productId) {
        this.productId = productId;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public Integer getQuantity() {
        return quantity;
    }

    public void setQuantity(Integer quantity) {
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

FILE: ShopOrderLinePK.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLinePK implements Serializable {

    private static final long serialVersionUID = 1L;

    private Integer companyId;
    private Integer orderId;
    private Integer lineNumber;

    public ShopOrderLinePK() {
    }

    public Integer getCompanyId() {
        return companyId;
    }

    public void setCompanyId(Integer companyId) {
        this.companyId = companyId;
    }

    public Integer getOrderId() {
        return orderId;
    }

    public void setOrderId(Integer orderId) {
        this.orderId = orderId;
    }

    public Integer getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(Integer lineNumber) {
        this.lineNumber = lineNumber;
    }

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof ShopOrderLinePK)) {
            return false;
        }
        ShopOrderLinePK otherKey = (ShopOrderLinePK) other;
        return Objects.equals(companyId, otherKey.companyId)
                && Objects.equals(orderId, otherKey.orderId)
                && Objects.equals(lineNumber, otherKey.lineNumber);
    }

    @Override
    public int hashCode() {
        return Objects.hash(companyId, orderId, lineNumber);
    }
}
```

FILE: ShopOrderLineAllocation.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Basic;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@IdClass(ShopOrderLineAllocationPK.class)
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
public class ShopOrderLineAllocation {

    @Id
    @Column(name = "CompanyId", nullable = false)
    private Integer companyId;

    @Id
    @Column(name = "OrderId", nullable = false)
    private Integer orderId;

    @Id
    @Column(name = "LineNumber", nullable = false)
    private Integer lineNumber;

    @Id
    @Column(name = "AllocationId", nullable = false)
    private Integer allocationId;

    @Basic
    @Column(name = "AllocatedQuantity", nullable = false)
    private Integer allocatedQuantity;

    @Basic
    @Column(name = "Notes", length = 400)
    private String notes;

    public Integer getCompanyId() {
        return companyId;
    }

    public void setCompanyId(Integer companyId) {
        this.companyId = companyId;
    }

    public Integer getOrderId() {
        return orderId;
    }

    public void setOrderId(Integer orderId) {
        this.orderId = orderId;
    }

    public Integer getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(Integer lineNumber) {
        this.lineNumber = lineNumber;
    }

    public Integer getAllocationId() {
        return allocationId;
    }

    public void setAllocationId(Integer allocationId) {
        this.allocationId = allocationId;
    }

    public Integer getAllocatedQuantity() {
        return allocatedQuantity;
    }

    public void setAllocatedQuantity(Integer allocatedQuantity) {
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

FILE: ShopOrderLineAllocationPK.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineAllocationPK implements Serializable {

    private static final long serialVersionUID = 1L;

    private Integer companyId;
    private Integer orderId;
    private Integer lineNumber;
    private Integer allocationId;

    public ShopOrderLineAllocationPK() {
    }

    public Integer getCompanyId() {
        return companyId;
    }

    public void setCompanyId(Integer companyId) {
        this.companyId = companyId;
    }

    public Integer getOrderId() {
        return orderId;
    }

    public void setOrderId(Integer orderId) {
        this.orderId = orderId;
    }

    public Integer getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(Integer lineNumber) {
        this.lineNumber = lineNumber;
    }

    public Integer getAllocationId() {
        return allocationId;
    }

    public void setAllocationId(Integer allocationId) {
        this.allocationId = allocationId;
    }

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof ShopOrderLineAllocationPK)) {
            return false;
        }
        ShopOrderLineAllocationPK otherKey = (ShopOrderLineAllocationPK) other;
        return Objects.equals(companyId, otherKey.companyId)
                && Objects.equals(orderId, otherKey.orderId)
                && Objects.equals(lineNumber, otherKey.lineNumber)
                && Objects.equals(allocationId, otherKey.allocationId);
    }

    @Override
    public int hashCode() {
        return Objects.hash(companyId, orderId, lineNumber, allocationId);
    }
}
```

FILE: ShopCarrier.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Basic;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopCarriers", schema = "{{schema}}")
public class ShopCarrier {

    @Id
    @Column(name = "CarrierId", nullable = false)
    private Integer carrierId;

    @Basic
    @Column(name = "Code", nullable = false, length = 5)
    private String code;

    @Basic
    @Column(name = "Name", nullable = false, length = 50)
    private String name;

    public Integer getCarrierId() {
        return carrierId;
    }

    public void setCarrierId(Integer carrierId) {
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

    private static final String SQL =
            "SELECT p.ProductId AS ProductId, COUNT(*) AS Lines "
            + "FROM {{schema}}.ShopProducts AS p "
            + "INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId "
            + "GROUP BY p.ProductId "
            + "HAVING MIN(ol.UnitPrice) < 100";

    public static Query FindProductsWithCheapLines(EntityManager em) {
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

    private static final String SQL =
            "SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines "
            + "FROM {{schema}}.ShopOrderLines AS ol, {{schema}}.ShopProducts AS p "
            + "WHERE p.ProductId = ol.ProductId "
            + "GROUP BY ol.CompanyId, ol.OrderId "
            + "HAVING MIN(p.UnitPrice) >= 100";

    public static Query FindPremiumOrders(EntityManager em) {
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

FILE: FindProductsWithVaryingPrices.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithVaryingPrices {

    private static final String JPQL =
            "SELECT p.productId, p.productName FROM ShopProduct p "
            + "INNER JOIN ShopOrderLine ol ON ol.productId = p.productId "
            + "GROUP BY p.productId, p.productName "
            + "HAVING MIN(ol.unitPrice) < MAX(ol.unitPrice)";

    public static Query FindProductsWithVaryingPrices(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindProductsWithVaryingPrices.jpql | JpqlQuery
```
SELECT p.productId, p.productName FROM ShopProduct p INNER JOIN ShopOrderLine ol ON ol.productId = p.productId GROUP BY p.productId, p.productName HAVING MIN(ol.unitPrice) < MAX(ol.unitPrice)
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

    public static Query FindLineVolumes(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindLineVolumes.jpql | JpqlQuery
```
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
            + "ELSE c.name || ' (' || CASE WHEN LENGTH(c.notes) > 10 THEN 'see notes' ELSE c.notes END || ')' END "
            + "FROM ShopCustomer c";

    public static Query FindCustomerLabels(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindCustomerLabels.jpql | JpqlQuery
```
SELECT c.customerId, CASE WHEN c.notes IS NULL THEN c.name ELSE c.name || ' (' || CASE WHEN LENGTH(c.notes) > 10 THEN 'see notes' ELSE c.notes END || ')' END FROM ShopCustomer c
```

FILE: FindCarriers.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCarriers {

    private static final String JPQL = "SELECT c FROM ShopCarrier c";

    public static TypedQuery<ShopCarrier> FindCarriers(EntityManager em) {
        return em.createQuery(JPQL, ShopCarrier.class);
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

    private static final String JPQL =
            "SELECT c.name, ol.description FROM ShopOrder o "
            + "INNER JOIN ShopOrderLine ol ON ol.companyId = o.companyId AND ol.orderId = o.orderId "
            + "INNER JOIN ShopCustomer c ON c.customerId = o.customerId "
            + "WHERE ol.quantity > 8";

    public static Query FindCustomerLines(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindCustomerLines.jpql | JpqlQuery
```
SELECT c.name, ol.description FROM ShopOrder o INNER JOIN ShopOrderLine ol ON ol.companyId = o.companyId AND ol.orderId = o.orderId INNER JOIN ShopCustomer c ON c.customerId = o.customerId WHERE ol.quantity > 8
```

FILE: FindTopOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTopOrders {

    private static final String SQL =
            "SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Value "
            + "FROM {{schema}}.ShopOrderLines AS ol "
            + "GROUP BY ol.CompanyId, ol.OrderId "
            + "ORDER BY Value DESC";

    public static Query FindTopOrders(EntityManager em) {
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

    private static final String JPQL =
            "SELECT ol.lineNumber, p.productName, a.allocationId FROM ShopOrderLine ol "
            + "INNER JOIN ShopProduct p ON p.productId = ol.productId "
            + "LEFT JOIN ShopOrderLineAllocation a "
            + "ON a.companyId = ol.companyId AND a.orderId = ol.orderId "
            + "AND a.lineNumber = ol.lineNumber AND p.isDiscontinued = false";

    public static Query FindLineAllocations(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindLineAllocations.jpql | JpqlQuery
```
SELECT ol.lineNumber, p.productName, a.allocationId FROM ShopOrderLine ol INNER JOIN ShopProduct p ON p.productId = ol.productId LEFT JOIN ShopOrderLineAllocation a ON a.companyId = ol.companyId AND a.orderId = ol.orderId AND a.lineNumber = ol.lineNumber AND p.isDiscontinued = false
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (as delivered through this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No tool, web access, repository, file or external context was used; everything comes from the task message (including its documentation excerpts) and from prior knowledge of JPA/EclipseLink.",
    "Class, method and file names keep the input names verbatim: class FindX equals file FindX.java equals method FindX(EntityManager em). Java allows a method name that starts with an upper-case letter and even matches the enclosing class name (it has a return type, so it is a method, not a constructor).",
    "Foreign-key columns (ShopOrder.CustomerId, ShopOrderLine.ProductId, ShopOrderLineAllocation.CompanyId/OrderId/LineNumber) are mapped as basic @Basic attributes, not as relationships; all joins are expressed in the queries. This keeps every join of the source SQL expressible in JPQL without adding association mappings that the input does not have.",
    "Composite keys use @IdClass with separate top-level key classes (ShopOrderPK, ShopOrderLinePK, ShopOrderLineAllocationPK). One public class per file forbids nesting them in the entity files, so each key class got its own file with role JavaEntity (they are mapping support classes, not @Entity).",
    "Type mapping of the C# model: int -> Integer, decimal(18,4) -> BigDecimal (precision 18, scale 4), bit -> Boolean, nvarchar -> String, datetime2(3) -> java.time.LocalDateTime (no @Temporal needed), identity column -> @GeneratedValue(IDENTITY). Property names are the camelCase Java spelling of the input property names (CustomerId -> getCustomerId/setCustomerId).",
    "JPQL COUNT() yields a java.lang.Long in EclipseLink, while the source queries project COUNT(*) as int. FindProductsWithCheapLines and FindPremiumOrders are therefore written as native SQL (em.createNativeQuery) so that the projected rows keep exactly the SQL Server types of the source query. The same reason made FindTopOrders native: it is compared in order (ORDER BY Value DESC) and multiplies an INT by a DECIMAL(18,4), where JPQL mixed-numeric arithmetic typing and ordering by a select alias are not guaranteed to reproduce the T-SQL result exactly.",
    "The remaining queries are JPQL. FindProductsWithVaryingPrices cannot use COUNT(DISTINCT ...) in portable JPQL, so 1 < COUNT(DISTINCT ol.UnitPrice) is rewritten as the strictly equivalent MIN(ol.unitPrice) < MAX(ol.unitPrice); UnitPrice is NOT NULL, so no NULL edge case arises.",
    "FindCustomerLabels relies on EclipseLink translating || to SQL Server string concatenation and LENGTH to the T-SQL LEN function. Inside the ELSE branch all operands are non-NULL, so CONCAT-style null handling (CONCAT_NULL_YIELDS_NULL) cannot change the result; the residual risk is only that LEN ignores trailing blanks while a byte/character counting variant would not.",
    "FindLineAllocations uses the EclipseLink join-between-independent-entities extension with an ON clause that also references the previously joined ShopProduct (p.isDiscontinued = false), mirroring the T-SQL LEFT JOIN condition literally.",
    "No ORDER BY was added anywhere except FindTopOrders, because the source queries have no ordering; rows of the other queries are returned in whatever order the database produces, as in the source.",
    "Every table annotation carries schema = \"{{schema}}\" and every native SQL text carries {{schema}} as the schema qualifier, exactly as required.",
    "The .jpql and .sql files hold the same statement text that is inlined in the corresponding Java constant, because no resource loading (persistence.xml, classpath files) is available at run time."
  ]
}
```