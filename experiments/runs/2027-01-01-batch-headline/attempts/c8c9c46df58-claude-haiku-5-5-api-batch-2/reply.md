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
    public void setCompanyId(int value) { this.CompanyId = value; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int value) { this.OrderId = value; }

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
    public void setCompanyId(int value) { this.CompanyId = value; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int value) { this.OrderId = value; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int value) { this.LineNumber = value; }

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

    @Column(name = "Description", nullable = false)
    private String Description;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @Column(name = "UnitPrice", nullable = false)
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

    @Column(name = "UnitPrice", nullable = false)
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

    public static final String JPQL =
            "SELECT ol.LineNumber, CASE WHEN ol.Quantity > 5 THEN 'bulk' ELSE 'single' END FROM ShopOrderLine ol";

    public static Query findResult(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindResult.jpql | JpqlQuery
```jpql
SELECT ol.LineNumber, CASE WHEN ol.Quantity > 5 THEN 'bulk' ELSE 'single' END FROM ShopOrderLine ol
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Property names are kept as the input spells them (for example field LineNumber, getter getLineNumber), so JPQL uses the same names; this departs from Java camelCase convention, as the rules allow.",
    "Each entity with a composite key uses @IdClass with a separate public key class (ShopOrderKey, ShopOrderLineKey, ShopOrderLineAllocationKey); the key classes are not annotated as entities.",
    "ShopCustomer uses IDENTITY generation; ShopProduct, ShopDepartment and ShopProductLink use assigned keys (no @GeneratedValue), as in the mapping file.",
    "The input has no associations, so no relationships are mapped; foreign-key-like columns (CustomerId, ProductId, etc.) stay plain scalar columns.",
    "Table and column names are given explicitly with the {{schema}} placeholder as schema on every @Table.",
    "Type mapping: Int32 to int (Integer for the nullable ParentDepartmentId), Boolean to boolean, Decimal to BigDecimal, DateTime to LocalDateTime, String and AnsiString to String; no length, precision or scale annotations are added because the tables already exist.",
    "Nullability is stated on @Column only where the mapping file states not-null; nullable=false is a mapping hint and does not change the existing schema.",
    "The FindResult JPQL has no result aliases (LineNumber, Volume), because JPQL select items do not take AS aliases; the caller reads the fields by position, and the Volume column is the CASE expression in the second position.",
    "The query text is kept in a public constant JPQL in FindResult.java and in FindResult.jpql; the two are identical.",
    "The query returns a projection, so the method returns a plain Query (not TypedQuery) and the caller receives Object[] rows.",
    "The IdClass key classes are loaded by reflection from the class path, so they need not be listed in the persistence unit, which is built only from the classes annotated @Entity.",
    "Equal property names with a 'Is' prefix (IsCancelled, IsDiscontinued) keep their input names; their getters are named getIsCancelled and getIsDiscontinued."
  ]
}
```