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
    @Column(name = "CustomerId", nullable = false)
    private int customerId;

    @Column(name = "Name")
    private String name;

    @Column(name = "Notes")
    private String notes;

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

public class ShopOrderId implements Serializable {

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
        if (o == null || getClass() != o.getClass()) {
            return false;
        }
        ShopOrderId other = (ShopOrderId) o;
        return companyId == other.companyId && orderId == other.orderId;
    }

    @Override
    public int hashCode() {
        return 31 * companyId + orderId;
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
        if (o == null || getClass() != o.getClass()) {
            return false;
        }
        ShopOrderLineId other = (ShopOrderLineId) o;
        return companyId == other.companyId
                && orderId == other.orderId
                && lineNumber == other.lineNumber;
    }

    @Override
    public int hashCode() {
        return (31 * (31 * companyId + orderId)) + lineNumber;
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
    private int companyId;

    @Id
    @Column(name = "OrderId", nullable = false)
    private int orderId;

    @Id
    @Column(name = "LineNumber", nullable = false)
    private int lineNumber;

    @Column(name = "ProductId", nullable = false)
    private int productId;

    @Column(name = "Description")
    private String description;

    @Column(name = "Quantity", nullable = false)
    private int quantity;

    @Column(name = "UnitPrice", nullable = false)
    private BigDecimal unitPrice;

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
        if (o == null || getClass() != o.getClass()) {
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
        return (31 * (31 * (31 * companyId + orderId) + lineNumber)) + allocationId;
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
    private int productId;

    @Column(name = "ProductName")
    private String productName;

    @Column(name = "Sku")
    private String sku;

    @Column(name = "UnitPrice", nullable = false)
    private BigDecimal unitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
    private boolean isDiscontinued;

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

    @Column(name = "Name")
    private String name;

    public int getDepartmentId() {
        return departmentId;
    }

    public void setDepartmentId(int departmentId) {
        this.departmentId = departmentId;
    }

    public Integer getParentDepartmentId() {
        return parentDepartmentId;
    }

    public void setParentDepartmentId(Integer parentDepartmentId) {
        this.parentDepartmentId = parentDepartmentId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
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

    public int getLinkId() {
        return linkId;
    }

    public void setLinkId(int linkId) {
        this.linkId = linkId;
    }

    public int getFromProductId() {
        return fromProductId;
    }

    public void setFromProductId(int fromProductId) {
        this.fromProductId = fromProductId;
    }

    public int getToProductId() {
        return toProductId;
    }

    public void setToProductId(int toProductId) {
        this.toProductId = toProductId;
    }
}
```

FILE: FindRecursiveDescentOfAHierarchy.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRecursiveDescentOfAHierarchy {

    private static final String SQL = """
        WITH DepartmentTree AS (
            SELECT d.DepartmentId AS DepartmentId, d.Name AS Name, 0 AS Depth
            FROM {{schema}}.ShopDepartments AS d
            WHERE d.ParentDepartmentId IS NULL
            UNION ALL
            SELECT c.DepartmentId, c.Name, t.Depth + 1
            FROM {{schema}}.ShopDepartments AS c
            JOIN DepartmentTree AS t ON c.ParentDepartmentId = t.DepartmentId)
        SELECT t.DepartmentId AS DepartmentId, t.Name AS Name, t.Depth AS Depth
        FROM DepartmentTree AS t
        WHERE t.Depth >= 2
        """;

    public static Query findRecursiveDescentOfAHierarchy(EntityManager em) {
        return em.createNativeQuery(SQL);
    }
}
```

FILE: FindRecursiveDescentOfAHierarchy.sql | SqlQuery
```sql
WITH DepartmentTree AS (
    SELECT d.DepartmentId AS DepartmentId, d.Name AS Name, 0 AS Depth
    FROM {{schema}}.ShopDepartments AS d
    WHERE d.ParentDepartmentId IS NULL
    UNION ALL
    SELECT c.DepartmentId, c.Name, t.Depth + 1
    FROM {{schema}}.ShopDepartments AS c
    JOIN DepartmentTree AS t ON c.ParentDepartmentId = t.DepartmentId)
SELECT t.DepartmentId AS DepartmentId, t.Name AS Name, t.Depth AS Depth
FROM DepartmentTree AS t
WHERE t.Depth >= 2
```

REPORT:
```json
{
  "model": "Claude (Anthropic language model; exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input gives only the table ShopDepartments. The other tables are assumed to follow the same pattern: ClassName plus 's' (ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopProductLinks).",
    "Column names equal the C# property names; entity field names are the camelCase forms of the properties, and the entity name defaults to the class name.",
    "Every table is in the schema {{schema}}, written in each @Table annotation and in the SQL text.",
    "Composite keys (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) use @IdClass with separate key classes ShopOrderId, ShopOrderLineId and ShopOrderLineAllocationId, each in its own file with role JavaEntity.",
    "Foreign-key columns (CustomerId, ProductId, ParentDepartmentId, FromProductId, ToProductId) are mapped as plain basic attributes, with no relationship mappings.",
    "Type mapping: int to int; int? to Integer; string to String; DateTime to LocalDateTime; decimal to BigDecimal; bool to boolean. Boolean properties keep their input names: field isX, accessors getIsX and setIsX.",
    "Nullability follows the C# declarations: a nullable attribute is set only on the Integer or String properties marked with '?'; non-nullable columns are marked nullable = false, except for name and description columns.",
    "The query FindRecursiveDescentOfAHierarchy uses a recursive common table expression, which JPQL cannot express. It is therefore written as native SQL with em.createNativeQuery, and the Java method returns jakarta.persistence.Query. Each row comes back as Object[] in the order DepartmentId, Name, Depth. No JpqlQuery file is produced, since no JPQL text exists for this query.",
    "The SQL is inlined as a Java text block so that the Java file is self-contained, and the same text is given as the SqlQuery file. The placeholder {{schema}} is kept in both.",
    "The query has no parameters, so the method takes only EntityManager em.",
    "No persistence.xml, configuration or connection string is produced, as requested.",
    "The target is EclipseLink 5.0.0 with Jakarta Persistence 3.x, compiled as Java 25. The entity classes use the package Shop."
  ]
}
```