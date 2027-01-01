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
        if (!(o instanceof ShopOrderId other)) {
            return false;
        }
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
    private boolean cancelled;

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

    public boolean isCancelled() {
        return cancelled;
    }

    public void setCancelled(boolean cancelled) {
        this.cancelled = cancelled;
    }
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
        if (!(o instanceof ShopOrderLineId other)) {
            return false;
        }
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

    @Column(name = "Description", nullable = false, length = 200)
    private String description;

    @Column(name = "Quantity", nullable = false)
    private int quantity;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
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
        if (!(o instanceof ShopOrderLineAllocationId other)) {
            return false;
        }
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

    @Column(name = "Notes", nullable = true, length = 400)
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

    @Column(name = "ProductName", nullable = false, length = 100)
    private String productName;

    @Column(name = "Sku", nullable = false, length = 32)
    private String sku;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal unitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
    private boolean discontinued;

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

    public boolean isDiscontinued() {
        return discontinued;
    }

    public void setDiscontinued(boolean discontinued) {
        this.discontinued = discontinued;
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

    @Column(name = "ParentDepartmentId", nullable = true)
    private Integer parentDepartmentId;

    @Column(name = "Name", nullable = false, length = 100)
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

FILE: FindResult.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindResult {

    public static TypedQuery<ShopOrder> findResult(EntityManager em, int minLines) {
        String jpql = "SELECT o FROM ShopOrder o WHERE (SELECT COUNT(ol) FROM ShopOrderLine ol WHERE ol.companyId = o.companyId AND ol.orderId = o.orderId) >= :minLines";
        return em.createQuery(jpql, ShopOrder.class)
                .setParameter("minLines", minLines);
    }
}
```

FILE: FindResult.jpql | JpqlQuery
```jpql
SELECT o FROM ShopOrder o WHERE (SELECT COUNT(ol) FROM ShopOrderLine ol WHERE ol.companyId = o.companyId AND ol.orderId = o.orderId) >= :minLines
```

REPORT:
```json
{
  "model": "Claude, Anthropic (exact model version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is mapped with @Table(name, schema = \"{{schema}}\") as required; the placeholder is written literally.",
    "Composite keys (ShopOrders, ShopOrderLines, ShopOrderLineAllocations) are mapped with @IdClass; each id class is a separate public file (role JavaEntity) with fields named like the entity id attributes, a no-arg and an all-args constructor, Serializable, equals and hashCode. The id classes are not annotated as entities, so they are not part of the persistence unit.",
    "Single-column keys ShopCustomers.CustomerId and the other single-key tables use int primitives; ShopCustomers.CustomerId uses IDENTITY generation, the other keys have no generation because the DDL has none.",
    "Foreign-key columns (ShopOrders.CustomerId, ShopOrderLines.ProductId, ShopDepartments.ParentDepartmentId, ShopProductLinks.FromProductId/ToProductId, and the composite references) are mapped as scalar columns, as the source maps them, and no association mappings are added. The self-reference in ShopDepartments is therefore a plain Integer.",
    "Java field names are camelCase versions of the C# property names (for example companyId for CompanyId), with getters and setters named after them. The boolean properties IsCancelled and IsDiscontinued are stored in fields named cancelled and discontinued, with getters isCancelled/isDiscontinued and setters setCancelled/setDiscontinued, because a field named isCancelled would yield awkward accessor names. Field access is used, so Hibernate does not depend on the accessor names.",
    "DateTime maps to java.time.LocalDateTime (DATETIME2(3) column read and written as datetime2); decimal(18,4) maps to BigDecimal with precision 18 and scale 4; NVARCHAR/VARCHAR columns map to String with their lengths. The nationalized-character setting is off as specified, so String columns are treated as varchar for DDL purposes only; since no DDL is generated and the driver sends string parameters as Unicode, reads and the query are unaffected.",
    "Nullable columns (Notes, Notes of ShopOrderLineAllocations, ParentDepartmentId) are mapped as nullable; the other columns are mapped as not nullable.",
    "The source query is translated as a JPQL entity query: the correlated count subquery over ShopOrderLine is a scalar subquery in the WHERE clause, and COUNT(ol) is equivalent to the EF COUNT(*) because the primary key of ShopOrderLines is not null. The comparison is the same numeric comparison with the int parameter minLines, which is bound by setParameter.",
    "The query method returns TypedQuery<ShopOrder> and does not run the query; the JPQL text is kept both as a local string constant in FindResult.java and as FindResult.jpql, so the two are identical.",
    "Entity names default to the class names (ShopOrder, ShopOrderLine), so the JPQL uses them directly.",
    "The query file is named FindResult.java, as the source file FindResult.query.cs is named after its query; the method is named findResult as the query is.",
    "No native SQL is used, so no SqlQuery file is produced.",
    "No tools, searches, files or external context were used in producing this translation."
  ]
}
```