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
    private Integer CustomerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Notes", nullable = true, length = 400)
    private String Notes;

    public Integer getCustomerId() { return CustomerId; }
    public void setCustomerId(Integer customerId) { this.CustomerId = customerId; }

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

    private Integer CompanyId;
    private Integer OrderId;

    public ShopOrderId() {
    }

    public ShopOrderId(Integer companyId, Integer orderId) {
        this.CompanyId = companyId;
        this.OrderId = orderId;
    }

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer companyId) { this.CompanyId = companyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer orderId) { this.OrderId = orderId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderId that)) return false;
        return Objects.equals(CompanyId, that.CompanyId)
                && Objects.equals(OrderId, that.OrderId);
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
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId", nullable = false)
    private Integer OrderId;

    @Column(name = "CustomerId", nullable = false)
    private Integer CustomerId;

    @Column(name = "PlacedAt", nullable = false)
    private LocalDateTime PlacedAt;

    @Column(name = "IsCancelled", nullable = false)
    private boolean IsCancelled;

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer companyId) { this.CompanyId = companyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer orderId) { this.OrderId = orderId; }

    public Integer getCustomerId() { return CustomerId; }
    public void setCustomerId(Integer customerId) { this.CustomerId = customerId; }

    public LocalDateTime getPlacedAt() { return PlacedAt; }
    public void setPlacedAt(LocalDateTime placedAt) { this.PlacedAt = placedAt; }

    public boolean isIsCancelled() { return IsCancelled; }
    public void setIsCancelled(boolean isCancelled) { this.IsCancelled = isCancelled; }
}
```

FILE: ShopOrderLineId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineId implements Serializable {

    private Integer CompanyId;
    private Integer OrderId;
    private Integer LineNumber;

    public ShopOrderLineId() {
    }

    public ShopOrderLineId(Integer companyId, Integer orderId, Integer lineNumber) {
        this.CompanyId = companyId;
        this.OrderId = orderId;
        this.LineNumber = lineNumber;
    }

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer companyId) { this.CompanyId = companyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer orderId) { this.OrderId = orderId; }

    public Integer getLineNumber() { return LineNumber; }
    public void setLineNumber(Integer lineNumber) { this.LineNumber = lineNumber; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderLineId that)) return false;
        return Objects.equals(CompanyId, that.CompanyId)
                && Objects.equals(OrderId, that.OrderId)
                && Objects.equals(LineNumber, that.LineNumber);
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
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId", nullable = false)
    private Integer OrderId;

    @Id
    @Column(name = "LineNumber", nullable = false)
    private Integer LineNumber;

    @Column(name = "ProductId", nullable = false)
    private Integer ProductId;

    @Column(name = "Description", nullable = false, length = 200)
    private String Description;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal UnitPrice;

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer companyId) { this.CompanyId = companyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer orderId) { this.OrderId = orderId; }

    public Integer getLineNumber() { return LineNumber; }
    public void setLineNumber(Integer lineNumber) { this.LineNumber = lineNumber; }

    public Integer getProductId() { return ProductId; }
    public void setProductId(Integer productId) { this.ProductId = productId; }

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

    private Integer CompanyId;
    private Integer OrderId;
    private Integer LineNumber;
    private Integer AllocationId;

    public ShopOrderLineAllocationId() {
    }

    public ShopOrderLineAllocationId(Integer companyId, Integer orderId, Integer lineNumber, Integer allocationId) {
        this.CompanyId = companyId;
        this.OrderId = orderId;
        this.LineNumber = lineNumber;
        this.AllocationId = allocationId;
    }

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer companyId) { this.CompanyId = companyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer orderId) { this.OrderId = orderId; }

    public Integer getLineNumber() { return LineNumber; }
    public void setLineNumber(Integer lineNumber) { this.LineNumber = lineNumber; }

    public Integer getAllocationId() { return AllocationId; }
    public void setAllocationId(Integer allocationId) { this.AllocationId = allocationId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderLineAllocationId that)) return false;
        return Objects.equals(CompanyId, that.CompanyId)
                && Objects.equals(OrderId, that.OrderId)
                && Objects.equals(LineNumber, that.LineNumber)
                && Objects.equals(AllocationId, that.AllocationId);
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
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId", nullable = false)
    private Integer OrderId;

    @Id
    @Column(name = "LineNumber", nullable = false)
    private Integer LineNumber;

    @Id
    @Column(name = "AllocationId", nullable = false)
    private Integer AllocationId;

    @Column(name = "AllocatedQuantity", nullable = false)
    private int AllocatedQuantity;

    @Column(name = "Notes", nullable = true, length = 400)
    private String Notes;

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer companyId) { this.CompanyId = companyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer orderId) { this.OrderId = orderId; }

    public Integer getLineNumber() { return LineNumber; }
    public void setLineNumber(Integer lineNumber) { this.LineNumber = lineNumber; }

    public Integer getAllocationId() { return AllocationId; }
    public void setAllocationId(Integer allocationId) { this.AllocationId = allocationId; }

    public int getAllocatedQuantity() { return AllocatedQuantity; }
    public void setAllocatedQuantity(int allocatedQuantity) { this.AllocatedQuantity = allocatedQuantity; }

    public String getNotes() { return Notes; }
    public void setNotes(String notes) { this.Notes = notes; }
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
    private Integer ProductId;

    @Column(name = "ProductName", nullable = false, length = 100)
    private String ProductName;

    @Column(name = "Sku", nullable = false, length = 32)
    private String Sku;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
    private boolean IsDiscontinued;

    public Integer getProductId() { return ProductId; }
    public void setProductId(Integer productId) { this.ProductId = productId; }

    public String getProductName() { return ProductName; }
    public void setProductName(String productName) { this.ProductName = productName; }

    public String getSku() { return Sku; }
    public void setSku(String sku) { this.Sku = sku; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.UnitPrice = unitPrice; }

    public boolean isIsDiscontinued() { return IsDiscontinued; }
    public void setIsDiscontinued(boolean isDiscontinued) { this.IsDiscontinued = isDiscontinued; }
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
    private Integer DepartmentId;

    @Column(name = "ParentDepartmentId", nullable = true)
    private Integer ParentDepartmentId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    public Integer getDepartmentId() { return DepartmentId; }
    public void setDepartmentId(Integer departmentId) { this.DepartmentId = departmentId; }

    public Integer getParentDepartmentId() { return ParentDepartmentId; }
    public void setParentDepartmentId(Integer parentDepartmentId) { this.ParentDepartmentId = parentDepartmentId; }

    public String getName() { return Name; }
    public void setName(String name) { this.Name = name; }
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
    private Integer LinkId;

    @Column(name = "FromProductId", nullable = false)
    private Integer FromProductId;

    @Column(name = "ToProductId", nullable = false)
    private Integer ToProductId;

    public Integer getLinkId() { return LinkId; }
    public void setLinkId(Integer linkId) { this.LinkId = linkId; }

    public Integer getFromProductId() { return FromProductId; }
    public void setFromProductId(Integer fromProductId) { this.FromProductId = fromProductId; }

    public Integer getToProductId() { return ToProductId; }
    public void setToProductId(Integer toProductId) { this.ToProductId = toProductId; }
}
```

FILE: FindResult.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindResult {

    public static TypedQuery<ShopOrderLine> findResult(EntityManager em) {
        return em.createQuery("""
                SELECT ol FROM ShopOrderLine ol
                WHERE EXISTS (SELECT a.AllocationId FROM ShopOrderLineAllocation a
                              WHERE a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber)
                """, ShopOrderLine.class);
    }
}
```

FILE: findResult.jpql | JpqlQuery
```text
SELECT ol FROM ShopOrderLine ol
WHERE EXISTS (SELECT a.AllocationId FROM ShopOrderLineAllocation a
              WHERE a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber)
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Composite keys are mapped with @IdClass. The three id classes ShopOrderId, ShopOrderLineId and ShopOrderLineAllocationId are written as files of role JavaEntity, although they are not annotated @Entity; they are plain Serializable classes with the same attribute names and types as the entities' @Id fields.",
    "ShopCustomer.CustomerId is IDENTITY-generated, matching the table. The other primary keys are assigned by the application, as the tables have no identity on them.",
    "The foreign keys of the database are not mapped as JPA associations. The foreign-key columns (CustomerId, ProductId, FromProductId, ToProductId, ParentDepartmentId) stay plain columns, as the input entity classes declare them as plain fields.",
    "The MyBatis resultMaps in ShopMapper.xml are not queries; they are covered by the @Column and @Id mappings of the entity classes, so no query file is written for them.",
    "The only query, findResult, is translated to JPQL with an EXISTS subquery over ShopOrderLineAllocation. It returns ShopOrderLine entities, which matches the MyBatis SELECT * with the same EXISTS condition. No native SQL is used, so no SqlQuery file is written.",
    "The query class is named FindResult (file FindResult.java) and holds the method findResult(EntityManager em). The JPQL is kept in the Java text block and also written alone as findResult.jpql.",
    "Entity names are the default simple class names (ShopOrderLine, ShopOrderLineAllocation), which the JPQL uses.",
    "Hibernate uses field access, because the annotations are on the fields. The getters and setters are written for every field; for the boolean fields the JavaBeans names are isIsCancelled and isIsDiscontinued.",
    "Column names are given explicitly with @Column and equal the attribute names, so the default physical naming strategy maps them to the columns of the tables.",
    "DECIMAL(18,4) columns are mapped to BigDecimal with precision 18 and scale 4. The scale matters for DDL only; reads return the stored scale either way.",
    "Text columns are mapped as String without @Nationalized, because the nationalized-character setting is off. This affects only how values would be bound on writes; the read queries are not affected.",
    "DATETIME2(3) is mapped to LocalDateTime with the default timestamp mapping. The process runs in UTC, so no time-zone conversion is applied.",
    "The table annotations use the placeholder {{schema}} in the schema attribute, as the task requires."
  ]
}
```