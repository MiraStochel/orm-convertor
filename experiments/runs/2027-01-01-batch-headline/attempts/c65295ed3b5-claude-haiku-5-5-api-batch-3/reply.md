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

    public void setCustomerId(int customerId) {
        this.CustomerId = customerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String notes) {
        this.Notes = notes;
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

    public void setCompanyId(int companyId) {
        this.CompanyId = companyId;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int orderId) {
        this.OrderId = orderId;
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

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int companyId) {
        this.CompanyId = companyId;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int orderId) {
        this.OrderId = orderId;
    }

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int customerId) {
        this.CustomerId = customerId;
    }

    public LocalDateTime getPlacedAt() {
        return PlacedAt;
    }

    public void setPlacedAt(LocalDateTime placedAt) {
        this.PlacedAt = placedAt;
    }

    public boolean isIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean isCancelled) {
        this.IsCancelled = isCancelled;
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

    public void setCompanyId(int companyId) {
        this.CompanyId = companyId;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int orderId) {
        this.OrderId = orderId;
    }

    public int getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(int lineNumber) {
        this.LineNumber = lineNumber;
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

    @Column(name = "Description", nullable = false, length = 200)
    private String Description;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal UnitPrice;

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int companyId) {
        this.CompanyId = companyId;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int orderId) {
        this.OrderId = orderId;
    }

    public int getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(int lineNumber) {
        this.LineNumber = lineNumber;
    }

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int productId) {
        this.ProductId = productId;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String description) {
        this.Description = description;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int quantity) {
        this.Quantity = quantity;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.UnitPrice = unitPrice;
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

    public void setCompanyId(int companyId) {
        this.CompanyId = companyId;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int orderId) {
        this.OrderId = orderId;
    }

    public int getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(int lineNumber) {
        this.LineNumber = lineNumber;
    }

    public int getAllocationId() {
        return AllocationId;
    }

    public void setAllocationId(int allocationId) {
        this.AllocationId = allocationId;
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

    @Column(name = "Notes", nullable = true, length = 400)
    private String Notes;

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int companyId) {
        this.CompanyId = companyId;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int orderId) {
        this.OrderId = orderId;
    }

    public int getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(int lineNumber) {
        this.LineNumber = lineNumber;
    }

    public int getAllocationId() {
        return AllocationId;
    }

    public void setAllocationId(int allocationId) {
        this.AllocationId = allocationId;
    }

    public int getAllocatedQuantity() {
        return AllocatedQuantity;
    }

    public void setAllocatedQuantity(int allocatedQuantity) {
        this.AllocatedQuantity = allocatedQuantity;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String notes) {
        this.Notes = notes;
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

    public void setProductId(int productId) {
        this.ProductId = productId;
    }

    public String getProductName() {
        return ProductName;
    }

    public void setProductName(String productName) {
        this.ProductName = productName;
    }

    public String getSku() {
        return Sku;
    }

    public void setSku(String sku) {
        this.Sku = sku;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.UnitPrice = unitPrice;
    }

    public boolean isIsDiscontinued() {
        return IsDiscontinued;
    }

    public void setIsDiscontinued(boolean isDiscontinued) {
        this.IsDiscontinued = isDiscontinued;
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

    public void setDepartmentId(int departmentId) {
        this.DepartmentId = departmentId;
    }

    public Integer getParentDepartmentId() {
        return ParentDepartmentId;
    }

    public void setParentDepartmentId(Integer parentDepartmentId) {
        this.ParentDepartmentId = parentDepartmentId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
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

    public void setLinkId(int linkId) {
        this.LinkId = linkId;
    }

    public int getFromProductId() {
        return FromProductId;
    }

    public void setFromProductId(int fromProductId) {
        this.FromProductId = fromProductId;
    }

    public int getToProductId() {
        return ToProductId;
    }

    public void setToProductId(int toProductId) {
        this.ToProductId = toProductId;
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
        String jpql = """
            SELECT DISTINCT ol.ProductId, ol.LineNumber, ol.Quantity
            FROM ShopOrderLine ol
            WHERE ol.Quantity = (SELECT MAX(ol3.Quantity)
                                 FROM ShopOrderLine ol3
                                 WHERE ol3.ProductId = ol.ProductId)
              AND ol.LineNumber = (SELECT MIN(ol2.LineNumber)
                                   FROM ShopOrderLine ol2
                                   WHERE ol2.ProductId = ol.ProductId
                                     AND ol2.Quantity = ol.Quantity)
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindResult.jpql | JpqlQuery
```text
SELECT DISTINCT ol.ProductId, ol.LineNumber, ol.Quantity
FROM ShopOrderLine ol
WHERE ol.Quantity = (SELECT MAX(ol3.Quantity)
                     FROM ShopOrderLine ol3
                     WHERE ol3.ProductId = ol.ProductId)
  AND ol.LineNumber = (SELECT MIN(ol2.LineNumber)
                       FROM ShopOrderLine ol2
                       WHERE ol2.ProductId = ol.ProductId
                         AND ol2.Quantity = ol.Quantity)
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindResult.sql uses a CTE with ROW_NUMBER(), which JPQL cannot express, so findResult is rewritten as JPQL instead of native SQL. No SqlQuery file is produced because no native query is used.",
    "The JPQL rewrite returns, per ProductId, the row with the maximum Quantity and, among those, the minimum LineNumber. This matches ROW_NUMBER() = 1 with ORDER BY Quantity DESC, LineNumber ASC. Where two rows tie on both Quantity and LineNumber, the projected tuples (ProductId, LineNumber, Quantity) are identical, so the source returns one such tuple per product. DISTINCT collapses the tied tuples to the same result.",
    "findResult returns jakarta.persistence.Query (untyped), so each row is an Object[] of (ProductId, LineNumber, Quantity) in that order, as the specification requires.",
    "The JPQL file is named FindResult.jpql to match the JavaQuery class FindResult, rather than the lowercase method name.",
    "The JPQL text is embedded as a text block in FindResult.java and also written to FindResult.jpql; both carry the same text.",
    "Composite keys use @IdClass with separate key classes (ShopOrderKey, ShopOrderLineKey, ShopOrderLineAllocationKey), each written as a JavaEntity file. Key field names match the entity id attribute names.",
    "Foreign keys are mapped as plain basic columns (for example ShopOrder.CustomerId, ShopDepartment.ParentDepartmentId, ShopProductLink.FromProductId/ToProductId), not as JPA relationships. This avoids relationship-mapping side effects and keeps the mapping to the same tables and columns.",
    "ShopCustomer.CustomerId is IDENTITY-generated, as in the table definition. The other tables have application-assigned primary keys.",
    "C# DateTime maps to java.time.LocalDateTime for DATETIME2(3). C# decimal maps to java.math.BigDecimal with precision 18 and scale 4. C# bool maps to boolean, and int? maps to Integer.",
    "Boolean getters follow the bean convention (isIsCancelled, isIsDiscontinued) so that property names match the input exactly.",
    "Every @Table carries schema = \"{{schema}}\" as the placeholder required by the specification.",
    "Mapping uses field access, since the @Id annotations are placed on fields.",
    "Column names equal the property names, which match the SQL column names exactly. No column names are quoted and no uppercase conversion is used."
  ]
}
```