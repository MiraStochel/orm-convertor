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
    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "Name")
    private String Name;

    @Column(name = "Notes")
    private String Notes;

    public Integer getCustomerId() { return CustomerId; }
    public void setCustomerId(Integer customerId) { CustomerId = customerId; }

    public String getName() { return Name; }
    public void setName(String name) { Name = name; }

    public String getNotes() { return Notes; }
    public void setNotes(String notes) { Notes = notes; }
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
    public void setCompanyId(Integer companyId) { CompanyId = companyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer orderId) { OrderId = orderId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderId that)) return false;
        return Objects.equals(CompanyId, that.CompanyId)
                && Objects.equals(OrderId, that.OrderId);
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
@IdClass(ShopOrderId.class)
public class ShopOrder {
    @Id
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "PlacedAt")
    private LocalDateTime PlacedAt;

    @Column(name = "IsCancelled")
    private boolean IsCancelled;

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer companyId) { CompanyId = companyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer orderId) { OrderId = orderId; }

    public Integer getCustomerId() { return CustomerId; }
    public void setCustomerId(Integer customerId) { CustomerId = customerId; }

    public LocalDateTime getPlacedAt() { return PlacedAt; }
    public void setPlacedAt(LocalDateTime placedAt) { PlacedAt = placedAt; }

    public boolean isIsCancelled() { return IsCancelled; }
    public void setIsCancelled(boolean isCancelled) { IsCancelled = isCancelled; }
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
    public void setCompanyId(Integer companyId) { CompanyId = companyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer orderId) { OrderId = orderId; }

    public Integer getLineNumber() { return LineNumber; }
    public void setLineNumber(Integer lineNumber) { LineNumber = lineNumber; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderLineId that)) return false;
        return Objects.equals(CompanyId, that.CompanyId)
                && Objects.equals(OrderId, that.OrderId)
                && Objects.equals(LineNumber, that.LineNumber);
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
@IdClass(ShopOrderLineId.class)
public class ShopOrderLine {
    @Id
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @Id
    @Column(name = "LineNumber")
    private Integer LineNumber;

    @Column(name = "ProductId")
    private Integer ProductId;

    @Column(name = "Description")
    private String Description;

    @Column(name = "Quantity")
    private int Quantity;

    @Column(name = "UnitPrice")
    private BigDecimal UnitPrice;

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer companyId) { CompanyId = companyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer orderId) { OrderId = orderId; }

    public Integer getLineNumber() { return LineNumber; }
    public void setLineNumber(Integer lineNumber) { LineNumber = lineNumber; }

    public Integer getProductId() { return ProductId; }
    public void setProductId(Integer productId) { ProductId = productId; }

    public String getDescription() { return Description; }
    public void setDescription(String description) { Description = description; }

    public int getQuantity() { return Quantity; }
    public void setQuantity(int quantity) { Quantity = quantity; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { UnitPrice = unitPrice; }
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
    public void setCompanyId(Integer companyId) { CompanyId = companyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer orderId) { OrderId = orderId; }

    public Integer getLineNumber() { return LineNumber; }
    public void setLineNumber(Integer lineNumber) { LineNumber = lineNumber; }

    public Integer getAllocationId() { return AllocationId; }
    public void setAllocationId(Integer allocationId) { AllocationId = allocationId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderLineAllocationId that)) return false;
        return Objects.equals(CompanyId, that.CompanyId)
                && Objects.equals(OrderId, that.OrderId)
                && Objects.equals(LineNumber, that.LineNumber)
                && Objects.equals(AllocationId, that.AllocationId);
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
@IdClass(ShopOrderLineAllocationId.class)
public class ShopOrderLineAllocation {
    @Id
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @Id
    @Column(name = "LineNumber")
    private Integer LineNumber;

    @Id
    @Column(name = "AllocationId")
    private Integer AllocationId;

    @Column(name = "AllocatedQuantity")
    private int AllocatedQuantity;

    @Column(name = "Notes")
    private String Notes;

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer companyId) { CompanyId = companyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer orderId) { OrderId = orderId; }

    public Integer getLineNumber() { return LineNumber; }
    public void setLineNumber(Integer lineNumber) { LineNumber = lineNumber; }

    public Integer getAllocationId() { return AllocationId; }
    public void setAllocationId(Integer allocationId) { AllocationId = allocationId; }

    public int getAllocatedQuantity() { return AllocatedQuantity; }
    public void setAllocatedQuantity(int allocatedQuantity) { AllocatedQuantity = allocatedQuantity; }

    public String getNotes() { return Notes; }
    public void setNotes(String notes) { Notes = notes; }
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
    @Column(name = "ProductId")
    private Integer ProductId;

    @Column(name = "ProductName")
    private String ProductName;

    @Column(name = "Sku")
    private String Sku;

    @Column(name = "UnitPrice")
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued")
    private boolean IsDiscontinued;

    public Integer getProductId() { return ProductId; }
    public void setProductId(Integer productId) { ProductId = productId; }

    public String getProductName() { return ProductName; }
    public void setProductName(String productName) { ProductName = productName; }

    public String getSku() { return Sku; }
    public void setSku(String sku) { Sku = sku; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { UnitPrice = unitPrice; }

    public boolean isIsDiscontinued() { return IsDiscontinued; }
    public void setIsDiscontinued(boolean isDiscontinued) { IsDiscontinued = isDiscontinued; }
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
    @Column(name = "DepartmentId")
    private Integer DepartmentId;

    @Column(name = "ParentDepartmentId")
    private Integer ParentDepartmentId;

    @Column(name = "Name")
    private String Name;

    public Integer getDepartmentId() { return DepartmentId; }
    public void setDepartmentId(Integer departmentId) { DepartmentId = departmentId; }

    public Integer getParentDepartmentId() { return ParentDepartmentId; }
    public void setParentDepartmentId(Integer parentDepartmentId) { ParentDepartmentId = parentDepartmentId; }

    public String getName() { return Name; }
    public void setName(String name) { Name = name; }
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
    @Column(name = "LinkId")
    private Integer LinkId;

    @Column(name = "FromProductId")
    private Integer FromProductId;

    @Column(name = "ToProductId")
    private Integer ToProductId;

    public Integer getLinkId() { return LinkId; }
    public void setLinkId(Integer linkId) { LinkId = linkId; }

    public Integer getFromProductId() { return FromProductId; }
    public void setFromProductId(Integer fromProductId) { FromProductId = fromProductId; }

    public Integer getToProductId() { return ToProductId; }
    public void setToProductId(Integer toProductId) { ToProductId = toProductId; }
}
```

FILE: FindLikeWithAnAnchoredPattern.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindLikeWithAnAnchoredPattern {
    public static TypedQuery<ShopProduct> findLikeWithAnAnchoredPattern(EntityManager em) {
        return em.createQuery("SELECT p FROM ShopProduct p WHERE p.ProductName LIKE 'W%'", ShopProduct.class);
    }
}
```

FILE: FindLikeWithAnAnchoredPattern.jpql | JpqlQuery
```jpql
SELECT p FROM ShopProduct p WHERE p.ProductName LIKE 'W%'
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model; exact version not confirmed)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input gives table names only for ShopProducts (from the SQL of the find query). The other tables are assumed to be ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopDepartments and ShopProductLinks, all in {{schema}}.",
    "Column names equal the property names of the input, and the Java types map as in the input (Integer, String, int, boolean, BigDecimal, LocalDateTime).",
    "Composite keys (ShopOrder: CompanyId, OrderId; ShopOrderLine: CompanyId, OrderId, LineNumber; ShopOrderLineAllocation: CompanyId, OrderId, LineNumber, AllocationId) are mapped with @IdClass. Their key classes ShopOrderId, ShopOrderLineId and ShopOrderLineAllocationId are written as separate public files of role JavaEntity.",
    "The XML mapper resultMaps are translated into the annotations of the entity classes. The mapper XML files are not part of the output roles and are not translated as files.",
    "No relationships are mapped, because the input has none; all mappings are scalar.",
    "Boolean getters are named isIsDiscontinued and isIsCancelled, keeping the input property names unchanged.",
    "The JPQL SELECT p FROM ShopProduct p WHERE p.ProductName LIKE 'W%' is taken as the equivalent of the native SELECT * over ShopProducts with the same LIKE pattern; the query returns whole ShopProduct entities.",
    "The JPQL file is named FindLikeWithAnAnchoredPattern.jpql to match the Java class of the query file; the method name is findLikeWithAnAnchoredPattern.",
    "The query text is written inline in the Java file and is identical to the JPQL file.",
    "The schema placeholder {{schema}} is written in each @Table annotation as required; no SQL text is written as a native query, so no SqlQuery file is produced.",
    "Dates are mapped to LocalDateTime, which EclipseLink 5.0.0 with Jakarta Persistence 3.2 supports."
  ]
}
```