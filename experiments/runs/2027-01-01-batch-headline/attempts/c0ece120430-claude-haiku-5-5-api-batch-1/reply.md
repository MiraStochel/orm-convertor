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

    @Column(name = "Name", nullable = false)
    private String Name;

    @Column(name = "Notes")
    private String Notes;

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int value) { this.CustomerId = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public String getNotes() { return Notes; }
    public void setNotes(String value) { this.Notes = value; }
}
```

FILE: ShopOrderId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderId implements Serializable {

    private int CompanyId;
    private int OrderId;

    public ShopOrderId() {
    }

    public ShopOrderId(int CompanyId, int OrderId) {
        this.CompanyId = CompanyId;
        this.OrderId = OrderId;
    }

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int value) { this.CompanyId = value; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int value) { this.OrderId = value; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderId)) return false;
        ShopOrderId other = (ShopOrderId) o;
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
@IdClass(ShopOrderId.class)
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
    public void setCompanyId(int value) { this.CompanyId = value; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int value) { this.OrderId = value; }

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int value) { this.CustomerId = value; }

    public LocalDateTime getPlacedAt() { return PlacedAt; }
    public void setPlacedAt(LocalDateTime value) { this.PlacedAt = value; }

    public boolean getIsCancelled() { return IsCancelled; }
    public void setIsCancelled(boolean value) { this.IsCancelled = value; }
}
```

FILE: ShopOrderLineId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineId implements Serializable {

    private int CompanyId;
    private int OrderId;
    private int LineNumber;

    public ShopOrderLineId() {
    }

    public ShopOrderLineId(int CompanyId, int OrderId, int LineNumber) {
        this.CompanyId = CompanyId;
        this.OrderId = OrderId;
        this.LineNumber = LineNumber;
    }

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int value) { this.CompanyId = value; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int value) { this.OrderId = value; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int value) { this.LineNumber = value; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderLineId)) return false;
        ShopOrderLineId other = (ShopOrderLineId) o;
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
@IdClass(ShopOrderLineId.class)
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

    @Column(name = "Description", nullable = false)
    private String Description;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal UnitPrice;

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int value) { this.CompanyId = value; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int value) { this.OrderId = value; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int value) { this.LineNumber = value; }

    public int getProductId() { return ProductId; }
    public void setProductId(int value) { this.ProductId = value; }

    public String getDescription() { return Description; }
    public void setDescription(String value) { this.Description = value; }

    public int getQuantity() { return Quantity; }
    public void setQuantity(int value) { this.Quantity = value; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal value) { this.UnitPrice = value; }
}
```

FILE: ShopOrderLineAllocationId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineAllocationId implements Serializable {

    private int CompanyId;
    private int OrderId;
    private int LineNumber;
    private int AllocationId;

    public ShopOrderLineAllocationId() {
    }

    public ShopOrderLineAllocationId(int CompanyId, int OrderId, int LineNumber, int AllocationId) {
        this.CompanyId = CompanyId;
        this.OrderId = OrderId;
        this.LineNumber = LineNumber;
        this.AllocationId = AllocationId;
    }

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int value) { this.CompanyId = value; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int value) { this.OrderId = value; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int value) { this.LineNumber = value; }

    public int getAllocationId() { return AllocationId; }
    public void setAllocationId(int value) { this.AllocationId = value; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderLineAllocationId)) return false;
        ShopOrderLineAllocationId other = (ShopOrderLineAllocationId) o;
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
@IdClass(ShopOrderLineAllocationId.class)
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

    @Column(name = "Notes")
    private String Notes;

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int value) { this.CompanyId = value; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int value) { this.OrderId = value; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int value) { this.LineNumber = value; }

    public int getAllocationId() { return AllocationId; }
    public void setAllocationId(int value) { this.AllocationId = value; }

    public int getAllocatedQuantity() { return AllocatedQuantity; }
    public void setAllocatedQuantity(int value) { this.AllocatedQuantity = value; }

    public String getNotes() { return Notes; }
    public void setNotes(String value) { this.Notes = value; }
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

    @Column(name = "ProductName", nullable = false)
    private String ProductName;

    @Column(name = "Sku", nullable = false)
    private String Sku;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
    private boolean IsDiscontinued;

    public int getProductId() { return ProductId; }
    public void setProductId(int value) { this.ProductId = value; }

    public String getProductName() { return ProductName; }
    public void setProductName(String value) { this.ProductName = value; }

    public String getSku() { return Sku; }
    public void setSku(String value) { this.Sku = value; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal value) { this.UnitPrice = value; }

    public boolean getIsDiscontinued() { return IsDiscontinued; }
    public void setIsDiscontinued(boolean value) { this.IsDiscontinued = value; }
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

    @Column(name = "ParentDepartmentId")
    private Integer ParentDepartmentId;

    @Column(name = "Name", nullable = false)
    private String Name;

    public int getDepartmentId() { return DepartmentId; }
    public void setDepartmentId(int value) { this.DepartmentId = value; }

    public Integer getParentDepartmentId() { return ParentDepartmentId; }
    public void setParentDepartmentId(Integer value) { this.ParentDepartmentId = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }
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
    public void setLinkId(int value) { this.LinkId = value; }

    public int getFromProductId() { return FromProductId; }
    public void setFromProductId(int value) { this.FromProductId = value; }

    public int getToProductId() { return ToProductId; }
    public void setToProductId(int value) { this.ToProductId = value; }
}
```

FILE: FindResult.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindResult {

    public static Query findResult(EntityManager em) {
        String jpql = "SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total FROM ShopOrderLine ol";
        return em.createQuery(jpql);
    }
}
```

FILE: FindResult.jpql | JpqlQuery
```text
SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total FROM ShopOrderLine ol
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The mapping of Shop.hbm.xml is carried as jakarta.persistence annotations on the entity classes; no XML mapping file is produced, since the answer allows no persistence.xml or orm.xml.",
    "The .NET classes have no associations, so only scalar columns are mapped; the foreign keys (ShopOrders to ShopCustomers, ShopOrderLines to ShopOrders and ShopProducts, and so on) are not mapped as relationships. The rows returned are therefore unaffected.",
    "Composite keys are mapped with @IdClass, using one id class file per composite key (ShopOrderId, ShopOrderLineId, ShopOrderLineAllocationId). These id classes are not entities; they are given role JavaEntity because no other role fits them.",
    "Property names are kept in PascalCase as in the input, so the JPQL refers to them unchanged (for example ol.LineNumber).",
    "ShopCustomer.CustomerId is an IDENTITY column (generator identity) and is mapped with GenerationType.IDENTITY. ShopProduct, ShopDepartment and ShopProductLink use assigned keys, so they carry no generation strategy.",
    "int maps to int, bool to boolean, nullable int to Integer, decimal(18,4) to BigDecimal with precision 18 and scale 4, and DATETIME2(3) to java.time.LocalDateTime.",
    "String properties map to VARCHAR or NVARCHAR as the column demands; the Sku column is VARCHAR(32) and is mapped as a plain String. Because hibernate.use_nationalized_character_data is off, Hibernate writes String as VARCHAR, which is consistent with the column. The query does not filter on Sku.",
    "The HQL in FindResult.hql is valid JPQL once its keywords are written in upper case, so it is carried over unchanged in its logic. The projection aliases LineNumber and Total are kept. The entity name is the simple class name ShopOrderLine, since no entity name is given.",
    "The product Quantity * UnitPrice is int times BigDecimal, so Total comes back as a BigDecimal in each Object[] row, and LineNumber comes back as an Integer.",
    "The query file FindResult.java inlines the JPQL string, which is identical to FindResult.jpql, and returns a Query, because the result is a projection. It does not execute the query.",
    "No query has parameters, so findResult takes only the EntityManager, as the caller requires.",
    "The {{schema}} placeholder is written as the schema in every @Table annotation, as required.",
    "Nothing was executed, compiled or verified against the database; the translation is written from the input alone."
  ]
}
```