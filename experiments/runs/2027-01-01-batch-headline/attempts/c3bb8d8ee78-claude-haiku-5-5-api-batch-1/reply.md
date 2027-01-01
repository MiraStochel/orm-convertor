FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "ShopCustomers", schema = "{{schema}}")
public class ShopCustomer {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "CustomerId", nullable = false)
    private Integer CustomerId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Nationalized
    @Column(name = "Notes", nullable = true, length = 400)
    private String Notes;

    public Integer getCustomerId() { return CustomerId; }
    public void setCustomerId(Integer CustomerId) { this.CustomerId = CustomerId; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public String getNotes() { return Notes; }
    public void setNotes(String Notes) { this.Notes = Notes; }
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

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer CompanyId) { this.CompanyId = CompanyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer OrderId) { this.OrderId = OrderId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderId)) return false;
        ShopOrderId other = (ShopOrderId) o;
        return Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(OrderId, other.OrderId);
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
    public void setCompanyId(Integer CompanyId) { this.CompanyId = CompanyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer OrderId) { this.OrderId = OrderId; }

    public Integer getCustomerId() { return CustomerId; }
    public void setCustomerId(Integer CustomerId) { this.CustomerId = CustomerId; }

    public LocalDateTime getPlacedAt() { return PlacedAt; }
    public void setPlacedAt(LocalDateTime PlacedAt) { this.PlacedAt = PlacedAt; }

    public boolean isIsCancelled() { return IsCancelled; }
    public void setIsCancelled(boolean IsCancelled) { this.IsCancelled = IsCancelled; }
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

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer CompanyId) { this.CompanyId = CompanyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer OrderId) { this.OrderId = OrderId; }

    public Integer getLineNumber() { return LineNumber; }
    public void setLineNumber(Integer LineNumber) { this.LineNumber = LineNumber; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderLineId)) return false;
        ShopOrderLineId other = (ShopOrderLineId) o;
        return Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(OrderId, other.OrderId)
                && Objects.equals(LineNumber, other.LineNumber);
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
import org.hibernate.annotations.Nationalized;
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

    @Nationalized
    @Column(name = "Description", nullable = false, length = 200)
    private String Description;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal UnitPrice;

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer CompanyId) { this.CompanyId = CompanyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer OrderId) { this.OrderId = OrderId; }

    public Integer getLineNumber() { return LineNumber; }
    public void setLineNumber(Integer LineNumber) { this.LineNumber = LineNumber; }

    public Integer getProductId() { return ProductId; }
    public void setProductId(Integer ProductId) { this.ProductId = ProductId; }

    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }

    public int getQuantity() { return Quantity; }
    public void setQuantity(int Quantity) { this.Quantity = Quantity; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal UnitPrice) { this.UnitPrice = UnitPrice; }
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

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer CompanyId) { this.CompanyId = CompanyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer OrderId) { this.OrderId = OrderId; }

    public Integer getLineNumber() { return LineNumber; }
    public void setLineNumber(Integer LineNumber) { this.LineNumber = LineNumber; }

    public Integer getAllocationId() { return AllocationId; }
    public void setAllocationId(Integer AllocationId) { this.AllocationId = AllocationId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderLineAllocationId)) return false;
        ShopOrderLineAllocationId other = (ShopOrderLineAllocationId) o;
        return Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(OrderId, other.OrderId)
                && Objects.equals(LineNumber, other.LineNumber)
                && Objects.equals(AllocationId, other.AllocationId);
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
import org.hibernate.annotations.Nationalized;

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

    @Nationalized
    @Column(name = "Notes", nullable = true, length = 400)
    private String Notes;

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer CompanyId) { this.CompanyId = CompanyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer OrderId) { this.OrderId = OrderId; }

    public Integer getLineNumber() { return LineNumber; }
    public void setLineNumber(Integer LineNumber) { this.LineNumber = LineNumber; }

    public Integer getAllocationId() { return AllocationId; }
    public void setAllocationId(Integer AllocationId) { this.AllocationId = AllocationId; }

    public int getAllocatedQuantity() { return AllocatedQuantity; }
    public void setAllocatedQuantity(int AllocatedQuantity) { this.AllocatedQuantity = AllocatedQuantity; }

    public String getNotes() { return Notes; }
    public void setNotes(String Notes) { this.Notes = Notes; }
}
```

FILE: ShopProduct.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;
import java.math.BigDecimal;

@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {
    @Id
    @Column(name = "ProductId", nullable = false)
    private Integer ProductId;

    @Nationalized
    @Column(name = "ProductName", nullable = false, length = 100)
    private String ProductName;

    @Column(name = "Sku", nullable = false, length = 32)
    private String Sku;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
    private boolean IsDiscontinued;

    public Integer getProductId() { return ProductId; }
    public void setProductId(Integer ProductId) { this.ProductId = ProductId; }

    public String getProductName() { return ProductName; }
    public void setProductName(String ProductName) { this.ProductName = ProductName; }

    public String getSku() { return Sku; }
    public void setSku(String Sku) { this.Sku = Sku; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal UnitPrice) { this.UnitPrice = UnitPrice; }

    public boolean isIsDiscontinued() { return IsDiscontinued; }
    public void setIsDiscontinued(boolean IsDiscontinued) { this.IsDiscontinued = IsDiscontinued; }
}
```

FILE: ShopDepartment.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "ShopDepartments", schema = "{{schema}}")
public class ShopDepartment {
    @Id
    @Column(name = "DepartmentId", nullable = false)
    private Integer DepartmentId;

    @Column(name = "ParentDepartmentId", nullable = true)
    private Integer ParentDepartmentId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    public Integer getDepartmentId() { return DepartmentId; }
    public void setDepartmentId(Integer DepartmentId) { this.DepartmentId = DepartmentId; }

    public Integer getParentDepartmentId() { return ParentDepartmentId; }
    public void setParentDepartmentId(Integer ParentDepartmentId) { this.ParentDepartmentId = ParentDepartmentId; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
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
    public void setLinkId(Integer LinkId) { this.LinkId = LinkId; }

    public Integer getFromProductId() { return FromProductId; }
    public void setFromProductId(Integer FromProductId) { this.FromProductId = FromProductId; }

    public Integer getToProductId() { return ToProductId; }
    public void setToProductId(Integer ToProductId) { this.ToProductId = ToProductId; }
}
```

FILE: FindResult.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindResult {
    public static Query findResult(EntityManager em) {
        String jpql = "SELECT COUNT(ol.OrderId), SUM(ol.Quantity) FROM ShopOrderLine ol WHERE ol.Quantity > 5";
        return em.createQuery(jpql);
    }
}
```

FILE: FindResult.jpql | JpqlQuery
```jpql
SELECT COUNT(ol.OrderId), SUM(ol.Quantity) FROM ShopOrderLine ol WHERE ol.Quantity > 5
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is mapped with @Table(name, schema = \"{{schema}}\"); the placeholder is written as-is in annotations.",
    "Composite primary keys use @IdClass with id classes ShopOrderId, ShopOrderLineId and ShopOrderLineAllocationId, each in its own JavaEntity file; the id attribute names and types match the entity fields.",
    "ShopCustomer.CustomerId is IDENTITY (IDENTITY column in the table); the other primary keys are assigned by the caller, so they carry no generation strategy.",
    "Foreign keys are mapped as plain scalar columns, as the input declares them; no @ManyToOne, @OneToMany or FK association is mapped, so self-reference ShopDepartments.ParentDepartmentId is a plain column too.",
    "Field names, getter and setter names and property names follow the input exactly (for example getIsCancelled is named isIsCancelled for the boolean property IsCancelled).",
    "Entity names are the default ones (the simple class names), so JPQL refers to ShopOrderLine and the other classes.",
    "NVARCHAR columns carry @Nationalized; the VARCHAR(32) Sku column does not. LocalDateTime maps to the default timestamp type, which SQL Server holds as DATETIME2; no writes are made, so the DATETIME2(3) precision is not enforced by the translation.",
    "The MyBatis mapper id findResult is translated into the query class FindResult (file FindResult.java) with the method findResult, and its JPQL text is in FindResult.jpql and repeated in the Java source; the class name is chosen after the query, since the input has no class for it.",
    "The MyBatis SQL is translated into JPQL rather than native SQL, so no SqlQuery file is written. The projection lists COUNT(ol.OrderId) instead of COUNT(*); both count the same rows because OrderId is NOT NULL. Column aliases Lines and Quantity cannot be written in JPQL, so the caller reads the two values by position.",
    "Hibernate returns SUM of an int as Long and COUNT as Long, while SQL Server returns INT; no cast was added to keep the text standard JPQL, so the numeric values match but their Java types may differ from the MyBatis result.",
    "The resultType ShopOrderLine of findResult is not used, since the required result is Object[] rows; the resultMap elements of the XML mapper are replaced by the entity mappings and the XML files produce no files of their own.",
    "The queries are not run; only the query method builds and returns the Query object, as the form requires.",
    "Classes declare no explicit constructor and rely on the implicit public no-argument constructor."
  ]
}
```