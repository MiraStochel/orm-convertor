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

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopOrders", schema = "{{schema}}")
@IdClass(ShopOrder.Key.class)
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

    public boolean isIsCancelled() { return isCancelled; }
    public void setIsCancelled(boolean isCancelled) { this.isCancelled = isCancelled; }

    public static class Key implements Serializable {
        private static final long serialVersionUID = 1L;

        private int companyId;
        private int orderId;

        public Key() {
        }

        public Key(int companyId, int orderId) {
            this.companyId = companyId;
            this.orderId = orderId;
        }

        public int getCompanyId() { return companyId; }
        public void setCompanyId(int companyId) { this.companyId = companyId; }

        public int getOrderId() { return orderId; }
        public void setOrderId(int orderId) { this.orderId = orderId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof Key)) {
                return false;
            }
            Key other = (Key) o;
            return companyId == other.companyId && orderId == other.orderId;
        }

        @Override
        public int hashCode() {
            return Objects.hash(companyId, orderId);
        }
    }
}
```

FILE: ShopOrderLine.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopOrderLines", schema = "{{schema}}")
@IdClass(ShopOrderLine.Key.class)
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

    public static class Key implements Serializable {
        private static final long serialVersionUID = 1L;

        private int companyId;
        private int orderId;
        private int lineNumber;

        public Key() {
        }

        public Key(int companyId, int orderId, int lineNumber) {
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
            if (this == o) {
                return true;
            }
            if (!(o instanceof Key)) {
                return false;
            }
            Key other = (Key) o;
            return companyId == other.companyId
                && orderId == other.orderId
                && lineNumber == other.lineNumber;
        }

        @Override
        public int hashCode() {
            return Objects.hash(companyId, orderId, lineNumber);
        }
    }
}
```

FILE: ShopOrderLineAllocation.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
@IdClass(ShopOrderLineAllocation.Key.class)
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

    public static class Key implements Serializable {
        private static final long serialVersionUID = 1L;

        private int companyId;
        private int orderId;
        private int lineNumber;
        private int allocationId;

        public Key() {
        }

        public Key(int companyId, int orderId, int lineNumber, int allocationId) {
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
            if (this == o) {
                return true;
            }
            if (!(o instanceof Key)) {
                return false;
            }
            Key other = (Key) o;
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

    public boolean isIsDiscontinued() { return isDiscontinued; }
    public void setIsDiscontinued(boolean isDiscontinued) { this.isDiscontinued = isDiscontinued; }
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
    @Column(name = "DepartmentId")
    private int departmentId;

    @Column(name = "ParentDepartmentId")
    private Integer parentDepartmentId;

    @Column(name = "Name")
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
    @Column(name = "LinkId")
    private int linkId;

    @Column(name = "FromProductId")
    private int fromProductId;

    @Column(name = "ToProductId")
    private int toProductId;

    public int getLinkId() { return linkId; }
    public void setLinkId(int linkId) { this.linkId = linkId; }

    public int getFromProductId() { return fromProductId; }
    public void setFromProductId(int fromProductId) { this.fromProductId = fromProductId; }

    public int getToProductId() { return toProductId; }
    public void setToProductId(int toProductId) { this.toProductId = toProductId; }
}
```

FILE: FindCaseOverExistsInAProjection.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCaseOverExistsInAProjection {

    public static Query findCaseOverExistsInAProjection(EntityManager em) {
        String jpql = "SELECT ol.lineNumber, CASE WHEN EXISTS (SELECT a.allocationId FROM ShopOrderLineAllocation a WHERE a.companyId = ol.companyId AND a.orderId = ol.orderId AND a.lineNumber = ol.lineNumber) THEN 1 ELSE 0 END FROM ShopOrderLine ol WHERE ol.quantity > 1";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCaseOverExistsInAProjection.jpql | JpqlQuery
```text
SELECT ol.lineNumber, CASE WHEN EXISTS (SELECT a.allocationId FROM ShopOrderLineAllocation a WHERE a.companyId = ol.companyId AND a.orderId = ol.orderId AND a.lineNumber = ol.lineNumber) THEN 1 ELSE 0 END FROM ShopOrderLine ol WHERE ol.quantity > 1
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not stated to me by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is mapped with @Table(name, schema = \"{{schema}}\") exactly as the source names it; the placeholder is written in every table annotation.",
    "Composite keys (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) use @IdClass with a public static nested Key class in the entity file, so each file still holds one top-level public class.",
    "Column names equal the C# property names, because the source has no column attributes; the Java field names equal the property names as well.",
    "C# DateTime maps to java.time.LocalDateTime (assumed to be a datetime2 column); decimal maps to java.math.BigDecimal; bool maps to boolean (bit); int? maps to Integer; string maps to String, with nullability left to the database.",
    "The source declares no navigation properties or foreign keys, so no relationship mappings are generated.",
    "Boolean properties are named isIsCancelled / isIsDiscontinued in Java getters and setters, so the field names stay identical to the property names.",
    "The source's ctx.ShopOrderLineAllocations.Any(...) correlated subquery is translated as a JPQL EXISTS inside a CASE WHEN in the SELECT clause, with the CASE yielding 1 or 0 as an integer; I assume EclipseLink 5.0.0 accepts EXISTS as a condition inside a SELECT-clause CASE and returns the value as Integer.",
    "The projection's rows are read as Object[] in the order LineNumber, IsAllocated, which matches the SELECT clause order; row order is not compared.",
    "The query has no parameters, so the method takes only EntityManager em and returns an unexecuted Query.",
    "No native SQL is used, so no SqlQuery file is produced.",
    "The entity classes are not given any EclipseLink-specific annotations; only jakarta.persistence annotations are used."
  ]
}
```