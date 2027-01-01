FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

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
    private int CustomerId;

    private String Name;

    private String Notes;

    public int getCustomerId() {
        return this.CustomerId;
    }

    public void setCustomerId(int CustomerId) {
        this.CustomerId = CustomerId;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getNotes() {
        return this.Notes;
    }

    public void setNotes(String Notes) {
        this.Notes = Notes;
    }
}
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "ShopOrders", schema = "{{schema}}")
@IdClass(ShopOrderKey.class)
public class ShopOrder {

    @Id
    private int CompanyId;

    @Id
    private int OrderId;

    private int CustomerId;

    private LocalDateTime PlacedAt;

    private boolean IsCancelled;

    public int getCompanyId() {
        return this.CompanyId;
    }

    public void setCompanyId(int CompanyId) {
        this.CompanyId = CompanyId;
    }

    public int getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(int OrderId) {
        this.OrderId = OrderId;
    }

    public int getCustomerId() {
        return this.CustomerId;
    }

    public void setCustomerId(int CustomerId) {
        this.CustomerId = CustomerId;
    }

    public LocalDateTime getPlacedAt() {
        return this.PlacedAt;
    }

    public void setPlacedAt(LocalDateTime PlacedAt) {
        this.PlacedAt = PlacedAt;
    }

    public boolean getIsCancelled() {
        return this.IsCancelled;
    }

    public void setIsCancelled(boolean IsCancelled) {
        this.IsCancelled = IsCancelled;
    }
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

    public int getCompanyId() {
        return this.CompanyId;
    }

    public void setCompanyId(int CompanyId) {
        this.CompanyId = CompanyId;
    }

    public int getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(int OrderId) {
        this.OrderId = OrderId;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopOrderKey)) {
            return false;
        }
        ShopOrderKey other = (ShopOrderKey) o;
        return this.CompanyId == other.CompanyId && this.OrderId == other.OrderId;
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
@Table(name = "ShopOrderLines", schema = "{{schema}}")
@IdClass(ShopOrderLineKey.class)
public class ShopOrderLine {

    @Id
    private int CompanyId;

    @Id
    private int OrderId;

    @Id
    private int LineNumber;

    private int ProductId;

    private String Description;

    private int Quantity;

    @Column(precision = 18, scale = 2)
    private BigDecimal UnitPrice;

    public int getCompanyId() {
        return this.CompanyId;
    }

    public void setCompanyId(int CompanyId) {
        this.CompanyId = CompanyId;
    }

    public int getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(int OrderId) {
        this.OrderId = OrderId;
    }

    public int getLineNumber() {
        return this.LineNumber;
    }

    public void setLineNumber(int LineNumber) {
        this.LineNumber = LineNumber;
    }

    public int getProductId() {
        return this.ProductId;
    }

    public void setProductId(int ProductId) {
        this.ProductId = ProductId;
    }

    public String getDescription() {
        return this.Description;
    }

    public void setDescription(String Description) {
        this.Description = Description;
    }

    public int getQuantity() {
        return this.Quantity;
    }

    public void setQuantity(int Quantity) {
        this.Quantity = Quantity;
    }

    public BigDecimal getUnitPrice() {
        return this.UnitPrice;
    }

    public void setUnitPrice(BigDecimal UnitPrice) {
        this.UnitPrice = UnitPrice;
    }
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

    public int getCompanyId() {
        return this.CompanyId;
    }

    public void setCompanyId(int CompanyId) {
        this.CompanyId = CompanyId;
    }

    public int getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(int OrderId) {
        this.OrderId = OrderId;
    }

    public int getLineNumber() {
        return this.LineNumber;
    }

    public void setLineNumber(int LineNumber) {
        this.LineNumber = LineNumber;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopOrderLineKey)) {
            return false;
        }
        ShopOrderLineKey other = (ShopOrderLineKey) o;
        return this.CompanyId == other.CompanyId
                && this.OrderId == other.OrderId
                && this.LineNumber == other.LineNumber;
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

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
@IdClass(ShopOrderLineAllocationKey.class)
public class ShopOrderLineAllocation {

    @Id
    private int CompanyId;

    @Id
    private int OrderId;

    @Id
    private int LineNumber;

    @Id
    private int AllocationId;

    private int AllocatedQuantity;

    private String Notes;

    public int getCompanyId() {
        return this.CompanyId;
    }

    public void setCompanyId(int CompanyId) {
        this.CompanyId = CompanyId;
    }

    public int getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(int OrderId) {
        this.OrderId = OrderId;
    }

    public int getLineNumber() {
        return this.LineNumber;
    }

    public void setLineNumber(int LineNumber) {
        this.LineNumber = LineNumber;
    }

    public int getAllocationId() {
        return this.AllocationId;
    }

    public void setAllocationId(int AllocationId) {
        this.AllocationId = AllocationId;
    }

    public int getAllocatedQuantity() {
        return this.AllocatedQuantity;
    }

    public void setAllocatedQuantity(int AllocatedQuantity) {
        this.AllocatedQuantity = AllocatedQuantity;
    }

    public String getNotes() {
        return this.Notes;
    }

    public void setNotes(String Notes) {
        this.Notes = Notes;
    }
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

    public int getCompanyId() {
        return this.CompanyId;
    }

    public void setCompanyId(int CompanyId) {
        this.CompanyId = CompanyId;
    }

    public int getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(int OrderId) {
        this.OrderId = OrderId;
    }

    public int getLineNumber() {
        return this.LineNumber;
    }

    public void setLineNumber(int LineNumber) {
        this.LineNumber = LineNumber;
    }

    public int getAllocationId() {
        return this.AllocationId;
    }

    public void setAllocationId(int AllocationId) {
        this.AllocationId = AllocationId;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopOrderLineAllocationKey)) {
            return false;
        }
        ShopOrderLineAllocationKey other = (ShopOrderLineAllocationKey) o;
        return this.CompanyId == other.CompanyId
                && this.OrderId == other.OrderId
                && this.LineNumber == other.LineNumber
                && this.AllocationId == other.AllocationId;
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
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int ProductId;

    private String ProductName;

    private String Sku;

    @Column(precision = 18, scale = 2)
    private BigDecimal UnitPrice;

    private boolean IsDiscontinued;

    public int getProductId() {
        return this.ProductId;
    }

    public void setProductId(int ProductId) {
        this.ProductId = ProductId;
    }

    public String getProductName() {
        return this.ProductName;
    }

    public void setProductName(String ProductName) {
        this.ProductName = ProductName;
    }

    public String getSku() {
        return this.Sku;
    }

    public void setSku(String Sku) {
        this.Sku = Sku;
    }

    public BigDecimal getUnitPrice() {
        return this.UnitPrice;
    }

    public void setUnitPrice(BigDecimal UnitPrice) {
        this.UnitPrice = UnitPrice;
    }

    public boolean getIsDiscontinued() {
        return this.IsDiscontinued;
    }

    public void setIsDiscontinued(boolean IsDiscontinued) {
        this.IsDiscontinued = IsDiscontinued;
    }
}
```

FILE: ShopDepartment.java | JavaEntity
```java
package Shop;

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
    private int DepartmentId;

    private Integer ParentDepartmentId;

    private String Name;

    public int getDepartmentId() {
        return this.DepartmentId;
    }

    public void setDepartmentId(int DepartmentId) {
        this.DepartmentId = DepartmentId;
    }

    public Integer getParentDepartmentId() {
        return this.ParentDepartmentId;
    }

    public void setParentDepartmentId(Integer ParentDepartmentId) {
        this.ParentDepartmentId = ParentDepartmentId;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }
}
```

FILE: ShopProductLink.java | JavaEntity
```java
package Shop;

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
    private int LinkId;

    private int FromProductId;

    private int ToProductId;

    public int getLinkId() {
        return this.LinkId;
    }

    public void setLinkId(int LinkId) {
        this.LinkId = LinkId;
    }

    public int getFromProductId() {
        return this.FromProductId;
    }

    public void setFromProductId(int FromProductId) {
        this.FromProductId = FromProductId;
    }

    public int getToProductId() {
        return this.ToProductId;
    }

    public void setToProductId(int ToProductId) {
        this.ToProductId = ToProductId;
    }
}
```

FILE: FindResult.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindResult {

    private static final String JPQL =
            "SELECT o FROM ShopOrder o WHERE (SELECT COUNT(ol) FROM ShopOrderLine ol "
            + "WHERE ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId) >= :minLines";

    public static TypedQuery<ShopOrder> findResult(EntityManager em, int minLines) {
        return em.createQuery(JPQL, ShopOrder.class)
                .setParameter("minLines", minLines);
    }
}
```

FILE: findResult.jpql | JpqlQuery
```jpql
SELECT o FROM ShopOrder o WHERE (SELECT COUNT(ol) FROM ShopOrderLine ol WHERE ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId) >= :minLines
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Composite keys use @IdClass. Each key class is a separate public class in its own file (ShopOrderKey, ShopOrderLineKey, ShopOrderLineAllocationKey), because the rule is one public class per file. Key classes are role JavaEntity, implement Serializable, and define equals and hashCode.",
    "Property names are kept in the spelling of the C# source (for example field CompanyId, getter getCompanyId). The boolean getters are named getIsCancelled and getIsDiscontinued, not isIsCancelled, to keep the C# names.",
    "Fields are private with getters and setters; Hibernate uses field access because @Id is placed on the fields.",
    "Single integer keys (ShopCustomer.CustomerId, ShopProduct.ProductId, ShopDepartment.DepartmentId, ShopProductLink.LinkId) carry @GeneratedValue(IDENTITY), matching the EF Core convention for an integer [Key]. This does not affect reads.",
    "Non-nullable string and int properties carry no nullable=false or DDL attributes, because the schema is not generated and these attributes do not change reads. The nullable C# properties (Notes, ParentDepartmentId) map to String and Integer.",
    "DateTime maps to java.time.LocalDateTime (datetime2 on SQL Server; the process runs in UTC, so no conversion applies). decimal maps to BigDecimal with precision 18 and scale 2, the EF Core default for decimal on SQL Server. bool maps to boolean (bit).",
    "The table names and the schema placeholder {{schema}} are written as in the input, in @Table on every entity.",
    "The query is a correlated scalar subquery, (SELECT COUNT(ol) ...) >= :minLines, which mirrors the EF Core Count() comparison. It returns ShopOrder entities, so the method returns TypedQuery<ShopOrder>. The JPQL text is kept both as a constant in FindResult.java and as findResult.jpql.",
    "The query method is static, takes EntityManager em first, then int minLines, and does not execute the query.",
    "No native SQL is used, so no SqlQuery file is produced."
  ]
}
```