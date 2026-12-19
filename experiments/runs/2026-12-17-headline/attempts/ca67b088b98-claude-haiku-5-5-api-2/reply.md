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
    public void setCompanyId(Integer companyId) { this.CompanyId = companyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer orderId) { this.OrderId = orderId; }

    public Integer getCustomerId() { return CustomerId; }
    public void setCustomerId(Integer customerId) { this.CustomerId = customerId; }

    public LocalDateTime getPlacedAt() { return PlacedAt; }
    public void setPlacedAt(LocalDateTime placedAt) { this.PlacedAt = placedAt; }

    public boolean getIsCancelled() { return IsCancelled; }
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
        if (!(o instanceof ShopOrderKey)) return false;
        ShopOrderKey other = (ShopOrderKey) o;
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
        if (!(o instanceof ShopOrderLineKey)) return false;
        ShopOrderLineKey other = (ShopOrderLineKey) o;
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
        if (!(o instanceof ShopOrderLineAllocationKey)) return false;
        ShopOrderLineAllocationKey other = (ShopOrderLineAllocationKey) o;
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
    public void setProductId(Integer productId) { this.ProductId = productId; }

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
    @Column(name = "DepartmentId")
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
    @Column(name = "LinkId")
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

FILE: FindCoalesceInAFilter.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCoalesceInAFilter {

    public static TypedQuery<ShopCustomer> findCoalesceInAFilter(EntityManager em) {
        String jpql = "SELECT c FROM ShopCustomer c WHERE COALESCE(c.Notes, 'none') = 'none'";
        return em.createQuery(jpql, ShopCustomer.class);
    }
}
```

FILE: FindCoalesceInAFilter.jpql | JpqlQuery
```jpql
SELECT c FROM ShopCustomer c WHERE COALESCE(c.Notes, 'none') = 'none'
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names not given in the input were derived from the entity names in plural form: ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks. ShopCustomers is taken from the SQL of FindCoalesceInAFilterMapper.xml.",
    "Every table is written as schema {{schema}} in its @Table annotation, and the JPQL does not name a schema.",
    "Column names are identical to the property names of the input, as the resultMap elements of ShopMapper.xml state.",
    "ShopMapper.xml contains only resultMaps; each one is represented by the mapping of the corresponding entity class, so no separate query file was needed for it.",
    "Tables with composite keys (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) use @IdClass with a public key class per entity (ShopOrderKey, ShopOrderLineKey, ShopOrderLineAllocationKey). These key classes are written with role JavaEntity because they are Java classes of the entity package, not entities themselves.",
    "Key classes implement Serializable and define equals and hashCode over their key fields, as the JPA specification requires; each entity id field has the same name and type as its key class field.",
    "Entity classes use field access (annotations on fields) with the input's field names, and the getters and setters follow the input's names; boolean getters are named getIsCancelled and getIsDiscontinued.",
    "No @GeneratedValue is declared, because the input states no generation strategy and the translated code inserts no rows.",
    "Column types follow the input's Java types: boolean maps to a SQL Server bit, LocalDateTime to a date-time column, BigDecimal to a decimal column, int and Integer to integer columns.",
    "The query findCoalesceInAFilter is written as JPQL with the entity name ShopCustomer (the class name, as no @Entity(name) is given). The COALESCE condition and the literal 'none' are evaluated in the database, so the rows match the SQL source, and the SELECT * columns equal the mapped columns CustomerId, Name and Notes.",
    "The JPQL text is inlined in the Java method, and the same text is also given as the separate FindCoalesceInAFilter.jpql file.",
    "No native SQL is used, so no SqlQuery file is included.",
    "The schema placeholder {{schema}} is left in the code as required, and no persistence.xml or other configuration is provided."
  ]
}
```