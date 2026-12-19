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
    private Integer CustomerId;

    @Column(name = "Name")
    private String Name;

    @Column(name = "Notes")
    private String Notes;

    public Integer getCustomerId() { return CustomerId; }
    public void setCustomerId(Integer customerId) { this.CustomerId = customerId; }

    public String getName() { return Name; }
    public void setName(String name) { this.Name = name; }

    public String getNotes() { return Notes; }
    public void setNotes(String notes) { this.Notes = notes; }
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
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId", nullable = false)
    private Integer OrderId;

    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "PlacedAt")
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

FILE: ShopOrderKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderKey implements Serializable {
    private Integer CompanyId;
    private Integer OrderId;

    public ShopOrderKey() {
    }

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer companyId) { this.CompanyId = companyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer orderId) { this.OrderId = orderId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderKey other)) return false;
        return Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(OrderId, other.OrderId);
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
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId", nullable = false)
    private Integer OrderId;

    @Id
    @Column(name = "LineNumber", nullable = false)
    private Integer LineNumber;

    @Column(name = "ProductId")
    private Integer ProductId;

    @Column(name = "Description")
    private String Description;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @Column(name = "UnitPrice")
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

FILE: ShopOrderLineKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineKey implements Serializable {
    private Integer CompanyId;
    private Integer OrderId;
    private Integer LineNumber;

    public ShopOrderLineKey() {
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
        if (!(o instanceof ShopOrderLineKey other)) return false;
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

    @Column(name = "Notes")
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

FILE: ShopOrderLineAllocationKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineAllocationKey implements Serializable {
    private Integer CompanyId;
    private Integer OrderId;
    private Integer LineNumber;
    private Integer AllocationId;

    public ShopOrderLineAllocationKey() {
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
        if (!(o instanceof ShopOrderLineAllocationKey other)) return false;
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
    private Integer ProductId;

    @Column(name = "ProductName")
    private String ProductName;

    @Column(name = "Sku")
    private String Sku;

    @Column(name = "UnitPrice")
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

    @Column(name = "ParentDepartmentId")
    private Integer ParentDepartmentId;

    @Column(name = "Name")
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

    @Column(name = "FromProductId")
    private Integer FromProductId;

    @Column(name = "ToProductId")
    private Integer ToProductId;

    public Integer getLinkId() { return LinkId; }
    public void setLinkId(Integer linkId) { this.LinkId = linkId; }

    public Integer getFromProductId() { return FromProductId; }
    public void setFromProductId(Integer fromProductId) { this.FromProductId = fromProductId; }

    public Integer getToProductId() { return ToProductId; }
    public void setToProductId(Integer toProductId) { this.ToProductId = toProductId; }
}
```

FILE: FindGroupingByAnExpression.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindGroupingByAnExpression {
    public static final String SQL = """
        SELECT YEAR(o.PlacedAt) AS PlacedYear, o.CompanyId AS CompanyId, CASE WHEN o.CustomerId = 1 THEN 1 ELSE 0 END AS KeyAccount, COUNT(*) AS OrderCount
        FROM {{schema}}.ShopOrders AS o
        WHERE o.CustomerId > 0
        GROUP BY YEAR(o.PlacedAt), o.CompanyId, CASE WHEN o.CustomerId = 1 THEN 1 ELSE 0 END
        """;

    public static Query findGroupingByAnExpression(EntityManager em) {
        return em.createNativeQuery(SQL);
    }
}
```

FILE: FindGroupingByAnExpression.sql | SqlQuery
```sql
SELECT YEAR(o.PlacedAt) AS PlacedYear, o.CompanyId AS CompanyId, CASE WHEN o.CustomerId = 1 THEN 1 ELSE 0 END AS KeyAccount, COUNT(*) AS OrderCount
FROM {{schema}}.ShopOrders AS o
WHERE o.CustomerId > 0
GROUP BY YEAR(o.PlacedAt), o.CompanyId, CASE WHEN o.CustomerId = 1 THEN 1 ELSE 0 END
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not confirmed by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only ShopOrders is named as a table in the input. The other table names are assumed to be the entity names in plural form: ShopCustomers, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments and ShopProductLinks, all in schema {{schema}}.",
    "Column names equal the property names, as the MyBatis resultMaps map them (for example CompanyId, PlacedAt, IsCancelled), and each column is written explicitly with @Column(name = ...).",
    "Composite keys use @IdClass with three extra key classes (ShopOrderKey, ShopOrderLineKey, ShopOrderLineAllocationKey), each with field names identical to the id attribute names, and they are given role JavaEntity.",
    "The ShopMapper.xml resultMaps are replaced by the field-level JPA mappings of the entities. ShopMapper.xml contains no statements, so it produces no query files.",
    "The findGroupingByAnExpression query is written as native T-SQL and not as JPQL, because YEAR(), a CASE expression in GROUP BY and COUNT(*) are then executed exactly as the source SQL executes them, with SQL Server result types (int values come back as Integer). The method returns Query and is not run; the caller runs it.",
    "The native query has no result class, so EclipseLink returns each row as an Object[] in the order PlacedYear, CompanyId, KeyAccount, OrderCount.",
    "The SQL text is held in a Java text block constant and also written as the SqlQuery file; both are identical.",
    "The source resultType ShopOrder of the grouping query is not applied, because the query returns a projection and not ShopOrder entities.",
    "The class FindGroupingByAnExpression holds the method findGroupingByAnExpression; the mapper namespace FindGroupingByAnExpressionMapper is not kept as a name.",
    "Boolean properties IsCancelled and IsDiscontinued are mapped by field access, so the getters are named isIsCancelled and isIsDiscontinued, following the JavaBeans rule for a boolean named Is....",
    "Entities have no relationship mappings, since the input declares no foreign keys or navigation properties; they map scalar columns only.",
    "The class and package names follow the input: package Shop, and entity names equal the input class names."
  ]
}
```