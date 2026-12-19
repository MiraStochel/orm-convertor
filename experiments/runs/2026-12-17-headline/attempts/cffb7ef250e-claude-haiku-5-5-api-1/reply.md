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
    private int CustomerId;

    @Column(name = "Name", nullable = false)
    private String Name;

    @Column(name = "Notes")
    private String Notes;

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int CustomerId) { this.CustomerId = CustomerId; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public String getNotes() { return Notes; }
    public void setNotes(String Notes) { this.Notes = Notes; }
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
@IdClass(ShopOrderKey.class)
@Table(name = "ShopOrders", schema = "{{schema}}")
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
    public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int CustomerId) { this.CustomerId = CustomerId; }

    public LocalDateTime getPlacedAt() { return PlacedAt; }
    public void setPlacedAt(LocalDateTime PlacedAt) { this.PlacedAt = PlacedAt; }

    public boolean getIsCancelled() { return IsCancelled; }
    public void setIsCancelled(boolean IsCancelled) { this.IsCancelled = IsCancelled; }
}
```

FILE: ShopOrderKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderKey implements Serializable {
    private int CompanyId;
    private int OrderId;

    public ShopOrderKey() {
    }

    public ShopOrderKey(int CompanyId, int OrderId) {
        this.CompanyId = CompanyId;
        this.OrderId = OrderId;
    }

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderKey)) return false;
        ShopOrderKey other = (ShopOrderKey) o;
        return CompanyId == other.CompanyId && OrderId == other.OrderId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(CompanyId, OrderId);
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
@IdClass(ShopOrderLineKey.class)
@Table(name = "ShopOrderLines", schema = "{{schema}}")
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

    @Column(name = "Description", nullable = false)
    private String Description;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @Column(name = "UnitPrice", nullable = false)
    private BigDecimal UnitPrice;

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int LineNumber) { this.LineNumber = LineNumber; }

    public int getProductId() { return ProductId; }
    public void setProductId(int ProductId) { this.ProductId = ProductId; }

    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }

    public int getQuantity() { return Quantity; }
    public void setQuantity(int Quantity) { this.Quantity = Quantity; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal UnitPrice) { this.UnitPrice = UnitPrice; }
}
```

FILE: ShopOrderLineKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineKey implements Serializable {
    private int CompanyId;
    private int OrderId;
    private int LineNumber;

    public ShopOrderLineKey() {
    }

    public ShopOrderLineKey(int CompanyId, int OrderId, int LineNumber) {
        this.CompanyId = CompanyId;
        this.OrderId = OrderId;
        this.LineNumber = LineNumber;
    }

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int LineNumber) { this.LineNumber = LineNumber; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderLineKey)) return false;
        ShopOrderLineKey other = (ShopOrderLineKey) o;
        return CompanyId == other.CompanyId && OrderId == other.OrderId && LineNumber == other.LineNumber;
    }

    @Override
    public int hashCode() {
        return Objects.hash(CompanyId, OrderId, LineNumber);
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
@IdClass(ShopOrderLineAllocationKey.class)
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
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

    @Column(name = "Notes")
    private String Notes;

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int LineNumber) { this.LineNumber = LineNumber; }

    public int getAllocationId() { return AllocationId; }
    public void setAllocationId(int AllocationId) { this.AllocationId = AllocationId; }

    public int getAllocatedQuantity() { return AllocatedQuantity; }
    public void setAllocatedQuantity(int AllocatedQuantity) { this.AllocatedQuantity = AllocatedQuantity; }

    public String getNotes() { return Notes; }
    public void setNotes(String Notes) { this.Notes = Notes; }
}
```

FILE: ShopOrderLineAllocationKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineAllocationKey implements Serializable {
    private int CompanyId;
    private int OrderId;
    private int LineNumber;
    private int AllocationId;

    public ShopOrderLineAllocationKey() {
    }

    public ShopOrderLineAllocationKey(int CompanyId, int OrderId, int LineNumber, int AllocationId) {
        this.CompanyId = CompanyId;
        this.OrderId = OrderId;
        this.LineNumber = LineNumber;
        this.AllocationId = AllocationId;
    }

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int LineNumber) { this.LineNumber = LineNumber; }

    public int getAllocationId() { return AllocationId; }
    public void setAllocationId(int AllocationId) { this.AllocationId = AllocationId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderLineAllocationKey)) return false;
        ShopOrderLineAllocationKey other = (ShopOrderLineAllocationKey) o;
        return CompanyId == other.CompanyId && OrderId == other.OrderId
                && LineNumber == other.LineNumber && AllocationId == other.AllocationId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(CompanyId, OrderId, LineNumber, AllocationId);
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
    private int ProductId;

    @Column(name = "ProductName", nullable = false)
    private String ProductName;

    @Column(name = "Sku", nullable = false)
    private String Sku;

    @Column(name = "UnitPrice", nullable = false)
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
    private boolean IsDiscontinued;

    public int getProductId() { return ProductId; }
    public void setProductId(int ProductId) { this.ProductId = ProductId; }

    public String getProductName() { return ProductName; }
    public void setProductName(String ProductName) { this.ProductName = ProductName; }

    public String getSku() { return Sku; }
    public void setSku(String Sku) { this.Sku = Sku; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal UnitPrice) { this.UnitPrice = UnitPrice; }

    public boolean getIsDiscontinued() { return IsDiscontinued; }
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

@Entity
@Table(name = "ShopDepartments", schema = "{{schema}}")
public class ShopDepartment {
    @Id
    @Column(name = "DepartmentId", nullable = false)
    private int DepartmentId;

    @Column(name = "ParentDepartmentId")
    private Integer ParentDepartmentId;

    @Column(name = "Name", nullable = false)
    private String Name;

    public int getDepartmentId() { return DepartmentId; }
    public void setDepartmentId(int DepartmentId) { this.DepartmentId = DepartmentId; }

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
    private int LinkId;

    @Column(name = "FromProductId", nullable = false)
    private int FromProductId;

    @Column(name = "ToProductId", nullable = false)
    private int ToProductId;

    public int getLinkId() { return LinkId; }
    public void setLinkId(int LinkId) { this.LinkId = LinkId; }

    public int getFromProductId() { return FromProductId; }
    public void setFromProductId(int FromProductId) { this.FromProductId = FromProductId; }

    public int getToProductId() { return ToProductId; }
    public void setToProductId(int ToProductId) { this.ToProductId = ToProductId; }
}
```

FILE: FindRoundingAndSquareRoot.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRoundingAndSquareRoot {
    public static Query findRoundingAndSquareRoot(EntityManager em) {
        String jpql = "SELECT p.ProductId, ROUND(p.UnitPrice, 0), SQRT(p.UnitPrice) "
                + "FROM ShopProduct p WHERE ROUND(p.UnitPrice, 0) > 50";
        return em.createQuery(jpql);
    }
}
```

FILE: FindRoundingAndSquareRoot.jpql | JpqlQuery
```text
SELECT p.ProductId, ROUND(p.UnitPrice, 0), SQRT(p.UnitPrice) FROM ShopProduct p WHERE ROUND(p.UnitPrice, 0) > 50
```

REPORT:
```json
{
  "model": "Claude, an AI model made by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the plural of the entity class names (ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopDepartments, ShopProductLinks); ShopProducts is taken from the input SQL.",
    "Column names equal the C# property names; Java field names keep the input's PascalCase spelling.",
    "Primary keys are inferred from the C# shape: CustomerId, ProductId, DepartmentId and LinkId are single keys; ShopOrder uses (CompanyId, OrderId); ShopOrderLine uses (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation uses (CompanyId, OrderId, LineNumber, AllocationId).",
    "Composite keys use @IdClass with the key classes ShopOrderKey, ShopOrderLineKey and ShopOrderLineAllocationKey, each written as a JavaEntity file because they are classes of the package.",
    "Non-nullable C# value types and non-nullable strings map to nullable=false columns; string? (Notes) and int? (ParentDepartmentId) map to nullable columns, with int? mapped to Integer.",
    "DateTime maps to java.time.LocalDateTime and decimal maps to java.math.BigDecimal with the default precision and scale, since no column types are given; no DDL is generated.",
    "No relationships are mapped; foreign-key columns (CustomerId, CompanyId, OrderId, ProductId, ParentDepartmentId, FromProductId, ToProductId) are plain scalar columns, as in the input.",
    "The query is written as JPQL, not native SQL, so no SqlQuery file is needed. The query is wrapped in FindRoundingAndSquareRoot.java with the class named after the file and the method returning jakarta.persistence.Query, since it is a projection.",
    "EclipseLink's JPQL parser is assumed to accept the two-argument ROUND function and SQRT, and to translate them to SQL Server ROUND(decimal, 0) and SQRT.",
    "JPQL has no column aliases, so the AS aliases of the source SQL are dropped; the order of the selected fields is kept, which fixes the Object[] order.",
    "The source SQL's {{schema}} placeholder is written as the schema of the @Table annotations; the JPQL refers to entities, so it contains no schema.",
    "No ORDER BY is used, since the row order is not compared."
  ]
}
```