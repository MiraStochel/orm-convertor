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

    @Column(name = "Name", nullable = false)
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
@Table(name = "ShopOrders", schema = "{{schema}}")
@IdClass(ShopOrderId.class)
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

    public int getCompanyId() { return companyId; }
    public void setCompanyId(int companyId) { this.companyId = companyId; }

    public int getOrderId() { return orderId; }
    public void setOrderId(int orderId) { this.orderId = orderId; }

    public int getCustomerId() { return customerId; }
    public void setCustomerId(int customerId) { this.customerId = customerId; }

    public LocalDateTime getPlacedAt() { return placedAt; }
    public void setPlacedAt(LocalDateTime placedAt) { this.placedAt = placedAt; }

    public boolean isCancelled() { return isCancelled; }
    public void setCancelled(boolean isCancelled) { this.isCancelled = isCancelled; }
}
```

FILE: ShopOrderId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderId implements Serializable {

    private int companyId;
    private int orderId;

    public ShopOrderId() {
    }

    public ShopOrderId(int companyId, int orderId) {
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
        if (!(o instanceof ShopOrderId that)) return false;
        return companyId == that.companyId && orderId == that.orderId;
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "ShopOrderLines", schema = "{{schema}}")
@IdClass(ShopOrderLineId.class)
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

    @Column(name = "Description", nullable = false)
    private String description;

    @Column(name = "Quantity", nullable = false)
    private int quantity;

    @Column(name = "UnitPrice", nullable = false)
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

FILE: ShopOrderLineId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineId implements Serializable {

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

    public int getCompanyId() { return companyId; }
    public void setCompanyId(int companyId) { this.companyId = companyId; }

    public int getOrderId() { return orderId; }
    public void setOrderId(int orderId) { this.orderId = orderId; }

    public int getLineNumber() { return lineNumber; }
    public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderLineId that)) return false;
        return companyId == that.companyId && orderId == that.orderId && lineNumber == that.lineNumber;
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

FILE: ShopOrderLineAllocationId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineAllocationId implements Serializable {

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
        if (!(o instanceof ShopOrderLineAllocationId that)) return false;
        return companyId == that.companyId && orderId == that.orderId
                && lineNumber == that.lineNumber && allocationId == that.allocationId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(companyId, orderId, lineNumber, allocationId);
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
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;
import java.math.BigDecimal;

@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int productId;

    @Column(name = "ProductName", nullable = false)
    private String productName;

    @JdbcTypeCode(SqlTypes.VARCHAR)
    @Column(name = "Sku", nullable = false)
    private String sku;

    @Column(name = "UnitPrice", nullable = false)
    private BigDecimal unitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
    private boolean isDiscontinued;

    public int getProductId() { return productId; }
    public void setProductId(int productId) { this.productId = productId; }

    public String getProductName() { return productName; }
    public void setProductName(String productName) { this.productName = productName; }

    public String getSku() { return sku; }
    public void setSku(String sku) { this.sku = sku; }

    public BigDecimal getUnitPrice() { return unitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.unitPrice = unitPrice; }

    public boolean isDiscontinued() { return isDiscontinued; }
    public void setDiscontinued(boolean isDiscontinued) { this.isDiscontinued = isDiscontinued; }
}
```

FILE: ShopDepartment.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopDepartments", schema = "{{schema}}")
public class ShopDepartment {

    @Id
    @Column(name = "DepartmentId", nullable = false)
    private int departmentId;

    @Column(name = "ParentDepartmentId")
    private Integer parentDepartmentId;

    @Column(name = "Name", nullable = false)
    private String name;

    public int getDepartmentId() { return departmentId; }
    public void setDepartmentId(int departmentId) { this.departmentId = departmentId; }

    public Integer getParentDepartmentId() { return parentDepartmentId; }
    public void setParentDepartmentId(Integer parentDepartmentId) { this.parentDepartmentId = parentDepartmentId; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
}
```

FILE: ShopProductLink.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopProductLinks", schema = "{{schema}}")
public class ShopProductLink {

    @Id
    @Column(name = "LinkId", nullable = false)
    private int linkId;

    @Column(name = "FromProductId", nullable = false)
    private int fromProductId;

    @Column(name = "ToProductId", nullable = false)
    private int toProductId;

    public int getLinkId() { return linkId; }
    public void setLinkId(int linkId) { this.linkId = linkId; }

    public int getFromProductId() { return fromProductId; }
    public void setFromProductId(int fromProductId) { this.fromProductId = fromProductId; }

    public int getToProductId() { return toProductId; }
    public void setToProductId(int toProductId) { this.toProductId = toProductId; }
}
```

FILE: FindNativeSqlInCode.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNativeSqlInCode {

    public static Query findNativeSqlInCode(EntityManager em, int minPrice) {
        return em.createNativeQuery(
                "SELECT p.ProductId AS ProductId, p.ProductName AS ProductName FROM {{schema}}.ShopProducts AS p WHERE p.UnitPrice > :minPrice ORDER BY p.UnitPrice DESC, p.ProductId ASC")
            .setParameter("minPrice", minPrice);
    }
}
```

FILE: FindNativeSqlInCode.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName FROM {{schema}}.ShopProducts AS p WHERE p.UnitPrice > :minPrice ORDER BY p.UnitPrice DESC, p.ProductId ASC
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The call specification gives minPrice as an integer, so the method parameter is int, although the source query takes a decimal; for integral thresholds the rows are the same.",
    "The source query is native SQL (CreateSQLQuery), so it is translated with EntityManager.createNativeQuery and returns jakarta.persistence.Query; each row is an Object[] of ProductId and ProductName.",
    "The native SQL is embedded in the Java method and also given as FindNativeSqlInCode.sql; the named parameter :minPrice is kept.",
    "The input has no relationships or navigation, so no associations are mapped.",
    "Each entity is mapped to the table of the same role in the schema placeholder {{schema}}; entity names equal the class names.",
    "Composite keys are mapped with @IdClass; each id class is a separate public JavaEntity file (ShopOrderId, ShopOrderLineId, ShopOrderLineAllocationId) with equals and hashCode.",
    "ShopCustomer uses an identity generator (GenerationType.IDENTITY); ShopProduct, ShopDepartment and ShopProductLink use assigned identifiers with no generator.",
    "NHibernate DateTime is mapped to java.time.LocalDateTime; Hibernate maps it to datetime2 on SQL Server, whereas NHibernate's DateTime type maps to datetime.",
    "NHibernate AnsiString for Sku is mapped with @JdbcTypeCode(SqlTypes.VARCHAR) so that it stays a non-Unicode varchar; plain String elsewhere uses the Hibernate default (nvarchar).",
    "NHibernate Decimal is mapped to java.math.BigDecimal without explicit precision and scale, because the input gives none; this affects only DDL and parameter binding, not the rows of the query.",
    "Boolean properties are mapped to primitive boolean; Int32 not-null properties to primitive int; the nullable ParentDepartmentId to Integer and the nullable string columns to String.",
    "Column nullability follows the not-null attributes of the input; no column lengths are set because the input gives none.",
    "The order of the rows is produced by the ORDER BY clause in the database, which is kept unchanged.",
    "No persistence.xml, configuration or connection string is provided, as the rules require."
  ]
}
```