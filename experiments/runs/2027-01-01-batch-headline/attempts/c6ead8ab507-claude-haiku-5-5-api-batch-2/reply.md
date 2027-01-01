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
    private int CustomerId;

    @Column(name = "Name")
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
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopOrderKey)) {
            return false;
        }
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
@IdClass(ShopOrderKey.class)
@Table(name = "ShopOrders", schema = "{{schema}}")
public class ShopOrder {

    @Id
    @Column(name = "CompanyId")
    private int CompanyId;

    @Id
    @Column(name = "OrderId")
    private int OrderId;

    @Column(name = "CustomerId")
    private int CustomerId;

    @Column(name = "PlacedAt")
    private LocalDateTime PlacedAt;

    @Column(name = "IsCancelled")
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
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopOrderLineKey)) {
            return false;
        }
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
@IdClass(ShopOrderLineKey.class)
@Table(name = "ShopOrderLines", schema = "{{schema}}")
public class ShopOrderLine {

    @Id
    @Column(name = "CompanyId")
    private int CompanyId;

    @Id
    @Column(name = "OrderId")
    private int OrderId;

    @Id
    @Column(name = "LineNumber")
    private int LineNumber;

    @Column(name = "ProductId")
    private int ProductId;

    @Column(name = "Description")
    private String Description;

    @Column(name = "Quantity")
    private int Quantity;

    @Column(name = "UnitPrice")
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
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopOrderLineAllocationKey)) {
            return false;
        }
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
@IdClass(ShopOrderLineAllocationKey.class)
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
public class ShopOrderLineAllocation {

    @Id
    @Column(name = "CompanyId")
    private int CompanyId;

    @Id
    @Column(name = "OrderId")
    private int OrderId;

    @Id
    @Column(name = "LineNumber")
    private int LineNumber;

    @Id
    @Column(name = "AllocationId")
    private int AllocationId;

    @Column(name = "AllocatedQuantity")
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
    @Column(name = "ProductId")
    private int ProductId;

    @Column(name = "ProductName")
    private String ProductName;

    @Column(name = "Sku")
    private String Sku;

    @Column(name = "UnitPrice")
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued")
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
    @Column(name = "DepartmentId")
    private int DepartmentId;

    @Column(name = "ParentDepartmentId")
    private Integer ParentDepartmentId;

    @Column(name = "Name")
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
    @Column(name = "LinkId")
    private int LinkId;

    @Column(name = "FromProductId")
    private int FromProductId;

    @Column(name = "ToProductId")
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
        String sql = """
            WITH Ranked AS (
                SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity,
                       ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
                FROM {{schema}}.ShopOrderLines AS ol)
            SELECT r.ProductId AS ProductId, r.LineNumber AS LineNumber, r.Quantity AS Quantity
            FROM Ranked AS r
            WHERE r.RowNumber = 1
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
WITH Ranked AS (
    SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity,
           ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
    FROM {{schema}}.ShopOrderLines AS ol)
SELECT r.ProductId AS ProductId, r.LineNumber AS LineNumber, r.Quantity AS Quantity
FROM Ranked AS r
WHERE r.RowNumber = 1
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "findResult is a window-function query (ROW_NUMBER) that JPQL cannot express, so it is kept as native T-SQL via em.createNativeQuery; its SQL is the input text verbatim, embedded as a text block in FindResult.java and also given as FindResult.sql (SqlQuery). No JpqlQuery file is written for it because no JPQL text exists.",
    "findResult returns a jakarta.persistence.Query (not TypedQuery), since a native query without a result class yields Object[] rows in the order ProductId, LineNumber, Quantity.",
    "Table names are the class names in plural, following the input's ShopOrderLines: ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks, all in {{schema}}.",
    "Column names equal the property names of the input; columns are mapped explicitly with @Column(name = ...).",
    "Primary keys are the identifying fields: the single Id property for ShopCustomer, ShopProduct, ShopDepartment, ShopProductLink; the composite keys (CompanyId, OrderId) for ShopOrder, (CompanyId, OrderId, LineNumber) for ShopOrderLine, and (CompanyId, OrderId, LineNumber, AllocationId) for ShopOrderLineAllocation. Composite keys use @IdClass with a separate key class per entity (ShopOrderKey, ShopOrderLineKey, ShopOrderLineAllocationKey), each written as a JavaEntity file.",
    "Nullable C# reference and nullable value types map to nullable columns: Notes (String) and ParentDepartmentId (Integer). Non-nullable reference types map to String without further constraints.",
    "int maps to int, bool to boolean (SQL Server bit), decimal to BigDecimal, DateTime to LocalDateTime (assumed datetime2 column, UTC server time).",
    "No relationships (@ManyToOne, @OneToMany) are mapped, since the input has no navigation properties and the findResult query needs none.",
    "Because the ROW_NUMBER ordering by Quantity DESC, LineNumber ASC does not break ties across orders and companies, rows that tie on both Quantity and LineNumber for the same ProductId may be chosen arbitrarily; the translation keeps the same SQL, so it behaves as the source does.",
    "Property names with capitals (CustomerId, IsCancelled, ...) are kept as in the input; boolean getters are named getIsCancelled / getIsDiscontinued, matching the input property names.",
    "The entity classes use field access (annotations on fields), so EclipseLink does not need the getters; the getters and setters are present for every mapped field as required.",
    "The entity classes and the key classes are compiled together with the query class; no persistence.xml or other configuration is written."
  ]
}
```