FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopCustomers", schema = "{{schema}}")
public class ShopCustomer {
    @Id
    private int CustomerId;
    private String Name;
    private String Notes;

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int customerId) { CustomerId = customerId; }

    public String getName() { return Name; }
    public void setName(String name) { Name = name; }

    public String getNotes() { return Notes; }
    public void setNotes(String notes) { Notes = notes; }
}
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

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

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int companyId) { CompanyId = companyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int orderId) { OrderId = orderId; }

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int customerId) { CustomerId = customerId; }

    public LocalDateTime getPlacedAt() { return PlacedAt; }
    public void setPlacedAt(LocalDateTime placedAt) { PlacedAt = placedAt; }

    public boolean getIsCancelled() { return IsCancelled; }
    public void setIsCancelled(boolean isCancelled) { IsCancelled = isCancelled; }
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
    public void setCompanyId(int companyId) { CompanyId = companyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int orderId) { OrderId = orderId; }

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

FILE: ShopOrderLine.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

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
    private BigDecimal UnitPrice;

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int companyId) { CompanyId = companyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int orderId) { OrderId = orderId; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int lineNumber) { LineNumber = lineNumber; }

    public int getProductId() { return ProductId; }
    public void setProductId(int productId) { ProductId = productId; }

    public String getDescription() { return Description; }
    public void setDescription(String description) { Description = description; }

    public int getQuantity() { return Quantity; }
    public void setQuantity(int quantity) { Quantity = quantity; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { UnitPrice = unitPrice; }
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
    public void setCompanyId(int companyId) { CompanyId = companyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int orderId) { OrderId = orderId; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int lineNumber) { LineNumber = lineNumber; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderLineKey other)) return false;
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

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int companyId) { CompanyId = companyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int orderId) { OrderId = orderId; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int lineNumber) { LineNumber = lineNumber; }

    public int getAllocationId() { return AllocationId; }
    public void setAllocationId(int allocationId) { AllocationId = allocationId; }

    public int getAllocatedQuantity() { return AllocatedQuantity; }
    public void setAllocatedQuantity(int allocatedQuantity) { AllocatedQuantity = allocatedQuantity; }

    public String getNotes() { return Notes; }
    public void setNotes(String notes) { Notes = notes; }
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
    public void setCompanyId(int companyId) { CompanyId = companyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int orderId) { OrderId = orderId; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int lineNumber) { LineNumber = lineNumber; }

    public int getAllocationId() { return AllocationId; }
    public void setAllocationId(int allocationId) { AllocationId = allocationId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderLineAllocationKey other)) return false;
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

import java.math.BigDecimal;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {
    @Id
    private int ProductId;
    private String ProductName;
    private String Sku;
    private BigDecimal UnitPrice;
    private boolean IsDiscontinued;

    public int getProductId() { return ProductId; }
    public void setProductId(int productId) { ProductId = productId; }

    public String getProductName() { return ProductName; }
    public void setProductName(String productName) { ProductName = productName; }

    public String getSku() { return Sku; }
    public void setSku(String sku) { Sku = sku; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { UnitPrice = unitPrice; }

    public boolean getIsDiscontinued() { return IsDiscontinued; }
    public void setIsDiscontinued(boolean isDiscontinued) { IsDiscontinued = isDiscontinued; }
}
```

FILE: ShopDepartment.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopDepartments", schema = "{{schema}}")
public class ShopDepartment {
    @Id
    private int DepartmentId;
    private Integer ParentDepartmentId;
    private String Name;

    public int getDepartmentId() { return DepartmentId; }
    public void setDepartmentId(int departmentId) { DepartmentId = departmentId; }

    public Integer getParentDepartmentId() { return ParentDepartmentId; }
    public void setParentDepartmentId(Integer parentDepartmentId) { ParentDepartmentId = parentDepartmentId; }

    public String getName() { return Name; }
    public void setName(String name) { Name = name; }
}
```

FILE: ShopProductLink.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopProductLinks", schema = "{{schema}}")
public class ShopProductLink {
    @Id
    private int LinkId;
    private int FromProductId;
    private int ToProductId;

    public int getLinkId() { return LinkId; }
    public void setLinkId(int linkId) { LinkId = linkId; }

    public int getFromProductId() { return FromProductId; }
    public void setFromProductId(int fromProductId) { FromProductId = fromProductId; }

    public int getToProductId() { return ToProductId; }
    public void setToProductId(int toProductId) { ToProductId = toProductId; }
}
```

FILE: FindResult.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindResult {
    public static Query findResult(EntityManager em) {
        return em.createNativeQuery("""
            SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
            FROM {{schema}}.ShopProducts AS p
            WHERE p.UnitPrice > 20
            """);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
FROM {{schema}}.ShopProducts AS p
WHERE p.UnitPrice > 20
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input gives no table mapping for the entities except the two tables named in the SQL: ShopProducts and ShopOrderLines. The other tables are assumed to be named by the same convention: ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopDepartments, ShopProductLinks.",
    "Column names equal the property names of the input classes; no @Column annotations are written, so EclipseLink uses its defaults.",
    "Primary keys are assumed from the key-like properties: ShopCustomer(CustomerId), ShopOrder(CompanyId, OrderId), ShopOrderLine(CompanyId, OrderId, LineNumber), ShopOrderLineAllocation(CompanyId, OrderId, LineNumber, AllocationId), ShopProduct(ProductId), ShopDepartment(DepartmentId), ShopProductLink(LinkId).",
    "Composite keys are mapped with @IdClass. The key classes ShopOrderKey, ShopOrderLineKey and ShopOrderLineAllocationKey were added as separate public Serializable classes with equals and hashCode; they are not entities and are not listed in the persistence unit.",
    "No associations are mapped; the entities hold only the scalar columns of the input, as Dapper does.",
    "DateTime maps to java.time.LocalDateTime, decimal to java.math.BigDecimal, bool to boolean, and int? to Integer. Nullable string and int properties are mapped to nullable Java types.",
    "FindResult cannot be written in JPQL: JPQL has no subquery in the select clause and no STRING_AGG ... WITHIN GROUP function. It is therefore written as a native SQL query with em.createNativeQuery, which returns Query and yields Object[] rows in the order ProductId, ProductName, Descriptions. The SQL is given as FindResult.sql (SqlQuery) and embedded unchanged in the Java method.",
    "Because the query is native, no FindResult.jpql (JpqlQuery) file is written, since no JPQL text exists for it.",
    "The {{schema}} placeholder is written literally in the annotation schema attributes, in the SQL file and in the text block of FindResult.java, and is replaced before compilation.",
    "The SQL text is identical in the .sql file and in the Java method, and the Java method does not read the .sql file at run time.",
    "The translated code uses no relationships, no persistence.xml, no configuration and no transaction, and it creates, alters and drops no table."
  ]
}
```