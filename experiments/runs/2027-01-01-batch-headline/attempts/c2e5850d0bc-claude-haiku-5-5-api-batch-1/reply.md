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

    public ShopCustomer() {
    }

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int value) {
        this.CustomerId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String value) {
        this.Notes = value;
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

    public ShopOrderKey(int companyId, int orderId) {
        this.CompanyId = companyId;
        this.OrderId = orderId;
    }

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int value) {
        this.CompanyId = value;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int value) {
        this.OrderId = value;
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

    public ShopOrder() {
    }

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int value) {
        this.CompanyId = value;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int value) {
        this.OrderId = value;
    }

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int value) {
        this.CustomerId = value;
    }

    public LocalDateTime getPlacedAt() {
        return PlacedAt;
    }

    public void setPlacedAt(LocalDateTime value) {
        this.PlacedAt = value;
    }

    public boolean getIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean value) {
        this.IsCancelled = value;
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

    public ShopOrderLineKey(int companyId, int orderId, int lineNumber) {
        this.CompanyId = companyId;
        this.OrderId = orderId;
        this.LineNumber = lineNumber;
    }

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int value) {
        this.CompanyId = value;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int value) {
        this.OrderId = value;
    }

    public int getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(int value) {
        this.LineNumber = value;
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

    public ShopOrderLine() {
    }

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int value) {
        this.CompanyId = value;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int value) {
        this.OrderId = value;
    }

    public int getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(int value) {
        this.LineNumber = value;
    }

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int value) {
        this.ProductId = value;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String value) {
        this.Description = value;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int value) {
        this.Quantity = value;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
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

    public ShopOrderLineAllocationKey(int companyId, int orderId, int lineNumber, int allocationId) {
        this.CompanyId = companyId;
        this.OrderId = orderId;
        this.LineNumber = lineNumber;
        this.AllocationId = allocationId;
    }

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int value) {
        this.CompanyId = value;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int value) {
        this.OrderId = value;
    }

    public int getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(int value) {
        this.LineNumber = value;
    }

    public int getAllocationId() {
        return AllocationId;
    }

    public void setAllocationId(int value) {
        this.AllocationId = value;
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

    public ShopOrderLineAllocation() {
    }

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int value) {
        this.CompanyId = value;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int value) {
        this.OrderId = value;
    }

    public int getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(int value) {
        this.LineNumber = value;
    }

    public int getAllocationId() {
        return AllocationId;
    }

    public void setAllocationId(int value) {
        this.AllocationId = value;
    }

    public int getAllocatedQuantity() {
        return AllocatedQuantity;
    }

    public void setAllocatedQuantity(int value) {
        this.AllocatedQuantity = value;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String value) {
        this.Notes = value;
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

    public ShopProduct() {
    }

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int value) {
        this.ProductId = value;
    }

    public String getProductName() {
        return ProductName;
    }

    public void setProductName(String value) {
        this.ProductName = value;
    }

    public String getSku() {
        return Sku;
    }

    public void setSku(String value) {
        this.Sku = value;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
    }

    public boolean getIsDiscontinued() {
        return IsDiscontinued;
    }

    public void setIsDiscontinued(boolean value) {
        this.IsDiscontinued = value;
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

    public ShopDepartment() {
    }

    public int getDepartmentId() {
        return DepartmentId;
    }

    public void setDepartmentId(int value) {
        this.DepartmentId = value;
    }

    public Integer getParentDepartmentId() {
        return ParentDepartmentId;
    }

    public void setParentDepartmentId(Integer value) {
        this.ParentDepartmentId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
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

    public ShopProductLink() {
    }

    public int getLinkId() {
        return LinkId;
    }

    public void setLinkId(int value) {
        this.LinkId = value;
    }

    public int getFromProductId() {
        return FromProductId;
    }

    public void setFromProductId(int value) {
        this.FromProductId = value;
    }

    public int getToProductId() {
        return ToProductId;
    }

    public void setToProductId(int value) {
        this.ToProductId = value;
    }
}
```

FILE: FindResult.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindResult {

    public static TypedQuery<ShopOrderLine> findResult(EntityManager em, int skip, int take) {
        return em.createQuery(
                        "SELECT ol FROM ShopOrderLine ol ORDER BY ol.LineNumber, ol.CompanyId, ol.OrderId",
                        ShopOrderLine.class)
                .setFirstResult(skip)
                .setMaxResults(take);
    }
}
```

FILE: findResult.jpql | JpqlQuery
```
SELECT ol FROM ShopOrderLine ol ORDER BY ol.LineNumber, ol.CompanyId, ol.OrderId
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The placeholder {{schema}} is written literally as the schema of every @Table annotation.",
    "Property names are kept as in the input (CompanyId, LineNumber, IsCancelled, ...) and used unchanged as Java field names and as JPQL attribute names; getters and setters follow them (getIsCancelled/setIsCancelled for the boolean).",
    "Access type is FIELD, because the @Id annotations sit on fields.",
    "Composite keys are mapped with @IdClass; one key class per composite-key entity (ShopOrderKey, ShopOrderLineKey, ShopOrderLineAllocationKey) holds the id fields with the same names, implements Serializable and equals/hashCode. The key classes carry no JPA annotation.",
    "ShopCustomer.CustomerId is an IDENTITY column and is mapped with @GeneratedValue(strategy = GenerationType.IDENTITY); the other keys are plain assigned keys.",
    "The input has no navigation properties, so the foreign keys of the database are not mapped as relationships; the foreign-key columns are mapped as plain scalar columns.",
    "Type mapping: NVARCHAR/VARCHAR to String, INT to int, nullable INT to Integer, DECIMAL(18,4) to BigDecimal with precision 18 and scale 4, BIT to boolean, DATETIME2(3) to java.time.LocalDateTime.",
    "Entity names are the default class names (ShopCustomer, ShopOrder, ...), so the JPQL uses them directly.",
    "FindResult orders by LineNumber as the source does, and adds CompanyId and OrderId as tie-breakers so that the order is deterministic across the page boundaries; the source leaves ties undefined. If the data has no ties, the order equals the source's order.",
    "The skip and take arguments are applied with setFirstResult and setMaxResults; the paging SQL is produced by EclipseLink's SQL Server platform. Edge cases such as take = 0 or negative skip/take are not emulated.",
    "The query method returns the TypedQuery without executing it; the caller runs getResultList().",
    "The code was neither compiled nor run; the translation is checked against the rules by reading only."
  ]
}
```