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
    private int CustomerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Notes", nullable = true, length = 400)
    private String Notes;

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int CustomerId) {
        this.CustomerId = CustomerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String Notes) {
        this.Notes = Notes;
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
        return CompanyId;
    }

    public void setCompanyId(int CompanyId) {
        this.CompanyId = CompanyId;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int OrderId) {
        this.OrderId = OrderId;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopOrderKey other)) {
            return false;
        }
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

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int CompanyId) {
        this.CompanyId = CompanyId;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int OrderId) {
        this.OrderId = OrderId;
    }

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int CustomerId) {
        this.CustomerId = CustomerId;
    }

    public LocalDateTime getPlacedAt() {
        return PlacedAt;
    }

    public void setPlacedAt(LocalDateTime PlacedAt) {
        this.PlacedAt = PlacedAt;
    }

    public boolean getIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean IsCancelled) {
        this.IsCancelled = IsCancelled;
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
        return CompanyId;
    }

    public void setCompanyId(int CompanyId) {
        this.CompanyId = CompanyId;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int OrderId) {
        this.OrderId = OrderId;
    }

    public int getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(int LineNumber) {
        this.LineNumber = LineNumber;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopOrderLineKey other)) {
            return false;
        }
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

    @Column(name = "Description", nullable = false, length = 200)
    private String Description;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal UnitPrice;

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int CompanyId) {
        this.CompanyId = CompanyId;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int OrderId) {
        this.OrderId = OrderId;
    }

    public int getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(int LineNumber) {
        this.LineNumber = LineNumber;
    }

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int ProductId) {
        this.ProductId = ProductId;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String Description) {
        this.Description = Description;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int Quantity) {
        this.Quantity = Quantity;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal UnitPrice) {
        this.UnitPrice = UnitPrice;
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
        return CompanyId;
    }

    public void setCompanyId(int CompanyId) {
        this.CompanyId = CompanyId;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int OrderId) {
        this.OrderId = OrderId;
    }

    public int getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(int LineNumber) {
        this.LineNumber = LineNumber;
    }

    public int getAllocationId() {
        return AllocationId;
    }

    public void setAllocationId(int AllocationId) {
        this.AllocationId = AllocationId;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopOrderLineAllocationKey other)) {
            return false;
        }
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

    @Column(name = "Notes", nullable = true, length = 400)
    private String Notes;

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int CompanyId) {
        this.CompanyId = CompanyId;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int OrderId) {
        this.OrderId = OrderId;
    }

    public int getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(int LineNumber) {
        this.LineNumber = LineNumber;
    }

    public int getAllocationId() {
        return AllocationId;
    }

    public void setAllocationId(int AllocationId) {
        this.AllocationId = AllocationId;
    }

    public int getAllocatedQuantity() {
        return AllocatedQuantity;
    }

    public void setAllocatedQuantity(int AllocatedQuantity) {
        this.AllocatedQuantity = AllocatedQuantity;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String Notes) {
        this.Notes = Notes;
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
    private int ProductId;

    @Column(name = "ProductName", nullable = false, length = 100)
    private String ProductName;

    @Column(name = "Sku", nullable = false, length = 32)
    private String Sku;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
    private boolean IsDiscontinued;

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int ProductId) {
        this.ProductId = ProductId;
    }

    public String getProductName() {
        return ProductName;
    }

    public void setProductName(String ProductName) {
        this.ProductName = ProductName;
    }

    public String getSku() {
        return Sku;
    }

    public void setSku(String Sku) {
        this.Sku = Sku;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal UnitPrice) {
        this.UnitPrice = UnitPrice;
    }

    public boolean getIsDiscontinued() {
        return IsDiscontinued;
    }

    public void setIsDiscontinued(boolean IsDiscontinued) {
        this.IsDiscontinued = IsDiscontinued;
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
    private int DepartmentId;

    @Column(name = "ParentDepartmentId", nullable = true)
    private Integer ParentDepartmentId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    public int getDepartmentId() {
        return DepartmentId;
    }

    public void setDepartmentId(int DepartmentId) {
        this.DepartmentId = DepartmentId;
    }

    public Integer getParentDepartmentId() {
        return ParentDepartmentId;
    }

    public void setParentDepartmentId(Integer ParentDepartmentId) {
        this.ParentDepartmentId = ParentDepartmentId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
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
    private int LinkId;

    @Column(name = "FromProductId", nullable = false)
    private int FromProductId;

    @Column(name = "ToProductId", nullable = false)
    private int ToProductId;

    public int getLinkId() {
        return LinkId;
    }

    public void setLinkId(int LinkId) {
        this.LinkId = LinkId;
    }

    public int getFromProductId() {
        return FromProductId;
    }

    public void setFromProductId(int FromProductId) {
        this.FromProductId = FromProductId;
    }

    public int getToProductId() {
        return ToProductId;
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
import jakarta.persistence.Query;

public class FindResult {

    public static final String JPQL = """
            SELECT DISTINCT ol.ProductId, ol.LineNumber, ol.Quantity
            FROM ShopOrderLine ol
            WHERE NOT EXISTS (
                SELECT o2.ProductId FROM ShopOrderLine o2
                WHERE o2.ProductId = ol.ProductId
                  AND (o2.Quantity > ol.Quantity
                       OR (o2.Quantity = ol.Quantity AND o2.LineNumber < ol.LineNumber)))
            """;

    public static Query findResult(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindResult.jpql | JpqlQuery
```jpql
SELECT DISTINCT ol.ProductId, ol.LineNumber, ol.Quantity
FROM ShopOrderLine ol
WHERE NOT EXISTS (
    SELECT o2.ProductId FROM ShopOrderLine o2
    WHERE o2.ProductId = ol.ProductId
      AND (o2.Quantity > ol.Quantity
           OR (o2.Quantity = ol.Quantity AND o2.LineNumber < ol.LineNumber)))
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is mapped to an entity with @Table(name, schema = \"{{schema}}\"); the schema placeholder is used unchanged in all annotations.",
    "Composite primary keys use @IdClass with a separate key class per entity (ShopOrderKey, ShopOrderLineKey, ShopOrderLineAllocationKey). The key classes carry no @Entity or @Embeddable annotation, so they are not in the persistence unit list; EclipseLink loads them by reference from @IdClass.",
    "Foreign-key columns (ShopOrders.CustomerId, ShopOrderLines.ProductId, ShopProductLinks.FromProductId/ToProductId, ShopDepartments.ParentDepartmentId, and the composite references from ShopOrderLines and ShopOrderLineAllocations) are mapped as plain basic columns, not as relationships, so each entity keeps the same scalar properties as the input and no extra relationship fields are introduced.",
    "Property and field names are kept exactly as in the input (for example CustomerId, IsCancelled). Fields use field access (annotations on fields); boolean getters are named getIsCancelled / getIsDiscontinued, following the input property names.",
    "ShopCustomers.CustomerId is IDENTITY, so it carries @GeneratedValue(strategy = GenerationType.IDENTITY); all other primary keys are application-assigned and have no generation annotation, since the database defines no identity for them.",
    "C# DateTime maps to java.time.LocalDateTime (DATETIME2(3)); C# decimal maps to java.math.BigDecimal with precision 18 and scale 4; C# int? and string? map to Integer and nullable String columns.",
    "The input query FindResult.sql is a ROW_NUMBER window query, which JPQL cannot express. It is translated to an equivalent JPQL query instead of native SQL: a row is kept when no other row of the same ProductId has a greater Quantity, or the same Quantity with a smaller LineNumber. Under DISTINCT, this yields exactly one (ProductId, LineNumber, Quantity) triple per product, the same triple the ROW_NUMBER = 1 row gives, since only ProductId, LineNumber and Quantity are projected and ties in those values produce identical output rows. Because of this, no SqlQuery file is written and the JPQL file is the query's text.",
    "The query is a projection, so its method returns jakarta.persistence.Query (not TypedQuery) and the result rows are Object[] with the columns in the order ProductId, LineNumber, Quantity.",
    "The JPQL text is held both as a constant inside FindResult.java and as the standalone FindResult.jpql file; both are identical.",
    "Entity and key classes are in package Shop, and the query class is in package Shop as well, so the query can reference the entity names without imports.",
    "No persistence.xml, orm.xml, connection string or other configuration was written, as the rules require."
  ]
}
```