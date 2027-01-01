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

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "ShopOrders", schema = "{{schema}}")
@IdClass(ShopOrder.ShopOrderKey.class)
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

    public static class ShopOrderKey implements Serializable {

        private static final long serialVersionUID = 1L;

        private int companyId;
        private int orderId;

        public ShopOrderKey() {
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof ShopOrderKey other)) {
                return false;
            }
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;

@Entity
@Table(name = "ShopOrderLines", schema = "{{schema}}")
@IdClass(ShopOrderLine.ShopOrderLineKey.class)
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

    public static class ShopOrderLineKey implements Serializable {

        private static final long serialVersionUID = 1L;

        private int companyId;
        private int orderId;
        private int lineNumber;

        public ShopOrderLineKey() {
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof ShopOrderLineKey other)) {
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
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
@IdClass(ShopOrderLineAllocation.ShopOrderLineAllocationKey.class)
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

    public static class ShopOrderLineAllocationKey implements Serializable {

        private static final long serialVersionUID = 1L;

        private int companyId;
        private int orderId;
        private int lineNumber;
        private int allocationId;

        public ShopOrderLineAllocationKey() {
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof ShopOrderLineAllocationKey other)) {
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
    @Column(name = "DepartmentId")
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
    @Column(name = "LinkId")
    private int linkId;

    @Column(name = "FromProductId")
    private int fromProductId;

    @Column(name = "ToProductId")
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
import jakarta.persistence.Query;

public class FindResult {

    public static Query findResult(EntityManager em) {
        String sql = """
            SELECT lc.Lines AS Lines, COUNT(*) AS Orders
            FROM (SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
                  FROM {{schema}}.ShopOrderLines AS ol
                  GROUP BY ol.CompanyId, ol.OrderId) AS lc
            WHERE lc.CompanyId > 1
            GROUP BY lc.Lines
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT lc.Lines AS Lines, COUNT(*) AS Orders
FROM (SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
      FROM {{schema}}.ShopOrderLines AS ol
      GROUP BY ol.CompanyId, ol.OrderId) AS lc
WHERE lc.CompanyId > 1
GROUP BY lc.Lines
```

REPORT:

```json
{
  "model": "Claude (Anthropic), version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names: ShopOrderLines is taken from the SQL text; the other tables are assumed to be named by pluralising the class name (ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks).",
    "Primary keys are not stated in the input and were assumed: ShopCustomer.CustomerId; ShopOrder (CompanyId, OrderId); ShopOrderLine (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId); ShopProduct.ProductId; ShopDepartment.DepartmentId; ShopProductLink.LinkId.",
    "Composite keys are mapped with @IdClass; each id class is a public static nested class inside its entity file, so each file holds one top-level public class.",
    "Column names equal the property names of the input; no column name is changed.",
    "Type mapping: int to int, int? to Integer, string to String, bool to boolean, DateTime to LocalDateTime (datetime2), decimal to BigDecimal with no precision or scale set.",
    "No relationships are mapped, because the input declares no navigation properties and the foreign-key-like fields (CustomerId, ProductId, ParentDepartmentId, FromProductId, ToProductId) are kept as plain columns.",
    "The entity getters for boolean properties are named getIsCancelled and getIsDiscontinued to match the property names; field access is used through the @Id annotations on fields.",
    "findResult is a native query: JPQL has no FROM-subquery, so the SQL text is kept verbatim and embedded in the Java file as a text block. No JpqlQuery file is written because no JPQL query exists.",
    "The native query returns no entity; each row is an Object[] of two values, Lines and Orders, which are int columns and arrive as Integer objects.",
    "The Java method is named findResult, takes only EntityManager em, and returns the unexecuted Query, as the call contract requires.",
    "The nullable Notes and ParentDepartmentId columns are mapped without a nullable constraint, since no schema generation or validation takes place.",
    "The translation was not run or compiled; correctness is based on reading the input and the stated environment."
  ]
}
```