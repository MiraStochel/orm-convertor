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
    @Column(name = "CustomerId")
    private int CustomerId;

    @Column(name = "Name")
    private String Name;

    @Column(name = "Notes")
    private String Notes;

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int customerId) { this.CustomerId = customerId; }

    public String getName() { return Name; }
    public void setName(String name) { this.Name = name; }

    public String getNotes() { return Notes; }
    public void setNotes(String notes) { this.Notes = notes; }
}
```

FILE: ShopOrderKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderKey implements Serializable {

    private static final long serialVersionUID = 1L;

    private int CompanyId;
    private int OrderId;

    public ShopOrderKey() {
    }

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int companyId) { this.CompanyId = companyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int orderId) { this.OrderId = orderId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderKey other)) return false;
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
@IdClass(ShopOrderKey.class)
public class ShopOrder {

    @Id
    @Column(name = "CompanyId")
    private int CompanyId;

    @Id
    @Column(name = "OrderId")
    private int OrderId;

    @Column(name = "CustomerId")
    private int CustomerId;

    @Column(name = "PlacedAt")
    private LocalDateTime PlacedAt;

    @Column(name = "IsCancelled")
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

FILE: ShopOrderLineKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineKey implements Serializable {

    private static final long serialVersionUID = 1L;

    private int CompanyId;
    private int OrderId;
    private int LineNumber;

    public ShopOrderLineKey() {
    }

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int companyId) { this.CompanyId = companyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int orderId) { this.OrderId = orderId; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int lineNumber) { this.LineNumber = lineNumber; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderLineKey other)) return false;
        return CompanyId == other.CompanyId
                && OrderId == other.OrderId
                && LineNumber == other.LineNumber;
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
@IdClass(ShopOrderLineKey.class)
public class ShopOrderLine {

    @Id
    @Column(name = "CompanyId")
    private int CompanyId;

    @Id
    @Column(name = "OrderId")
    private int OrderId;

    @Id
    @Column(name = "LineNumber")
    private int LineNumber;

    @Column(name = "ProductId")
    private int ProductId;

    @Column(name = "Description")
    private String Description;

    @Column(name = "Quantity")
    private int Quantity;

    @Column(name = "UnitPrice")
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

FILE: ShopOrderLineAllocationKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineAllocationKey implements Serializable {

    private static final long serialVersionUID = 1L;

    private int CompanyId;
    private int OrderId;
    private int LineNumber;
    private int AllocationId;

    public ShopOrderLineAllocationKey() {
    }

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
        if (!(o instanceof ShopOrderLineAllocationKey other)) return false;
        return CompanyId == other.CompanyId
                && OrderId == other.OrderId
                && LineNumber == other.LineNumber
                && AllocationId == other.AllocationId;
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
@IdClass(ShopOrderLineAllocationKey.class)
public class ShopOrderLineAllocation {

    @Id
    @Column(name = "CompanyId")
    private int CompanyId;

    @Id
    @Column(name = "OrderId")
    private int OrderId;

    @Id
    @Column(name = "LineNumber")
    private int LineNumber;

    @Id
    @Column(name = "AllocationId")
    private int AllocationId;

    @Column(name = "AllocatedQuantity")
    private int AllocatedQuantity;

    @Column(name = "Notes")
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
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ProductId")
    private int ProductId;

    @Column(name = "ProductName")
    private String ProductName;

    @Column(name = "Sku")
    private String Sku;

    @Column(name = "UnitPrice")
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued")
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

FILE: ShopDepartment.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopDepartments", schema = "{{schema}}")
public class ShopDepartment {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "DepartmentId")
    private int DepartmentId;

    @Column(name = "ParentDepartmentId")
    private Integer ParentDepartmentId;

    @Column(name = "Name")
    private String Name;

    public int getDepartmentId() { return DepartmentId; }
    public void setDepartmentId(int departmentId) { this.DepartmentId = departmentId; }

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
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopProductLinks", schema = "{{schema}}")
public class ShopProductLink {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "LinkId")
    private int LinkId;

    @Column(name = "FromProductId")
    private int FromProductId;

    @Column(name = "ToProductId")
    private int ToProductId;

    public int getLinkId() { return LinkId; }
    public void setLinkId(int linkId) { this.LinkId = linkId; }

    public int getFromProductId() { return FromProductId; }
    public void setFromProductId(int fromProductId) { this.FromProductId = fromProductId; }

    public int getToProductId() { return ToProductId; }
    public void setToProductId(int toProductId) { this.ToProductId = toProductId; }
}
```

FILE: FindResult.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindResult {

    public static Query findResult(EntityManager em) {
        String sql = "SELECT ol.Description AS [Text] FROM {{schema}}.ShopOrderLines AS ol WHERE ol.Quantity > 5 "
                + "UNION "
                + "SELECT p.ProductName AS [Text] FROM {{schema}}.ShopProducts AS p WHERE p.UnitPrice > 100";
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT ol.Description AS [Text] FROM {{schema}}.ShopOrderLines AS ol WHERE ol.Quantity > 5
UNION
SELECT p.ProductName AS [Text] FROM {{schema}}.ShopProducts AS p WHERE p.UnitPrice > 100
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindResult is a UNION of two projections. JPQL has no UNION, so the query is written as native SQL (T-SQL UNION, which removes duplicates as EF Core's Union does) in FindResult.java and FindResult.sql; no FindResult.jpql is supplied.",
    "EclipseLink returns a single-column native query as a bare value per row (a String), not as Object[]. The required Object[] shape for a one-field projection cannot be produced with a native query without changing the SQL. The caller's reader must accept a String per row as the Text field.",
    "Composite keys use @IdClass with unannotated, Serializable key classes (ShopOrderKey, ShopOrderLineKey, ShopOrderLineAllocationKey). They are not listed in the persistence unit; EclipseLink loads them through the @IdClass reference.",
    "Single integer keys (ShopCustomer, ShopProduct, ShopDepartment, ShopProductLink) carry @GeneratedValue(IDENTITY), mirroring EF Core's convention for integer keys. This has no effect on the queries.",
    "Field names keep the C# property names (for example CompanyId, IsCancelled), with getters and setters named from them. Column names equal the property names, given explicitly in @Column.",
    "Type mapping: int to int, int? to Integer, string to String, DateTime to LocalDateTime (datetime2), decimal to BigDecimal, bool to boolean.",
    "Column and table names are taken as written. Schema {{schema}} is written in every @Table annotation and in the SQL text.",
    "In the SQL, the alias Text is bracket-quoted ([Text]) to avoid any conflict with the T-SQL data-type keyword, and the statement has no trailing semicolon."
  ]
}
```