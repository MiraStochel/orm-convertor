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
        if (!(o instanceof ShopOrderLineKey)) return false;
        ShopOrderLineKey other = (ShopOrderLineKey) o;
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
        if (!(o instanceof ShopOrderLineAllocationKey)) return false;
        ShopOrderLineAllocationKey other = (ShopOrderLineAllocationKey) o;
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
    public void setLinkId(int linkId) { this.LinkId = linkId; }

    public int getFromProductId() { return FromProductId; }
    public void setFromProductId(int fromProductId) { this.FromProductId = fromProductId; }

    public int getToProductId() { return ToProductId; }
    public void setToProductId(int toProductId) { this.ToProductId = toProductId; }
}
```

FILE: FindAverageInFloatingPoint.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindAverageInFloatingPoint {

    public static Query findAverageInFloatingPoint(EntityManager em) {
        return em.createQuery("SELECT ol.ProductId, AVG(ol.Quantity * 1.0E0) FROM ShopOrderLine ol GROUP BY ol.ProductId");
    }
}
```

FILE: FindAverageInFloatingPoint.jpql | JpqlQuery
```jpql
SELECT ol.ProductId, AVG(ol.Quantity * 1.0E0) FROM ShopOrderLine ol GROUP BY ol.ProductId
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written literally as the schema of every table in the table annotations.",
    "Composite primary keys are mapped with @Id on several fields plus @IdClass; one Serializable key class per composite entity (ShopOrderKey, ShopOrderLineKey, ShopOrderLineAllocationKey) with equals and hashCode is added as a JavaEntity file.",
    "The input declares no navigation properties, so the foreign keys in the database are not mapped as relationships; only the columns are mapped as basic attributes.",
    "Property names are kept as in the input and are used as the field names, so the JPQL attribute names equal the Java field names; column names are given explicitly and equal the property names.",
    "ShopCustomer.CustomerId uses IDENTITY generation, matching the identity column and the EF default for an int key; the other single-key entities have no generation, matching their tables.",
    "Types: int -> int, nullable int -> Integer, bool -> boolean, decimal(18,4) -> BigDecimal with precision 18 and scale 4, DATETIME2(3) -> LocalDateTime, string -> String.",
    "Boolean getters are named getIsCancelled and getIsDiscontinued, keeping the property names as written in the input rather than the JavaBeans is-prefix.",
    "FindAverageInFloatingPoint is a projection, so its method returns jakarta.persistence.Query and the JPQL is inlined in the Java file as well as provided in the .jpql file.",
    "The EF Average over int is translated as AVG(Quantity * 1.0E0), so SQL Server computes a float average and does not truncate an integer average; AVG then yields a Double, as the EF result does.",
    "The query groups all order lines by ProductId without filters, across all companies and orders, as the EF query does."
  ]
}
```