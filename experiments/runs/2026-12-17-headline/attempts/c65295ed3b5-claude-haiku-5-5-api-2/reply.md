FILE: Shop/ShopCustomer.java | JavaEntity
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

    @Column(name = "Notes", length = 400)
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
        if (!(o instanceof ShopOrderId other)) return false;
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
        if (!(o instanceof ShopOrderLineId other)) return false;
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

    @Column(name = "Description", nullable = false, length = 200)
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
        if (!(o instanceof ShopOrderLineAllocationId other)) return false;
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

    @Column(name = "Notes", length = 400)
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

    @Column(name = "ProductName", nullable = false, length = 100)
    private String ProductName;

    @Column(name = "Sku", nullable = false, length = 32)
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

    @Column(name = "Name", nullable = false, length = 100)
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

FILE: FindBestRowPerGroup.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindBestRowPerGroup {

    public static Query findBestRowPerGroup(EntityManager em) {
        String sql = """
            WITH Ranked AS (
                SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity,
                       ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
                FROM [{{schema}}].[ShopOrderLines] AS ol)
            SELECT r.ProductId AS ProductId, r.LineNumber AS LineNumber, r.Quantity AS Quantity
            FROM Ranked AS r
            WHERE r.RowNumber = 1
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: findBestRowPerGroup.sql | SqlQuery
```sql
WITH Ranked AS (
    SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity,
           ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
    FROM [{{schema}}].[ShopOrderLines] AS ol)
SELECT r.ProductId AS ProductId, r.LineNumber AS LineNumber, r.Quantity AS Quantity
FROM Ranked AS r
WHERE r.RowNumber = 1
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "findBestRowPerGroup uses a native SQL query, not JPQL: JPQL has no ROW_NUMBER window function, and a JPQL rewrite with aggregates or NOT EXISTS would not return exactly one row per ProductId in all tie cases. Because of this, the query has a JavaQuery file and a SqlQuery file but no JpqlQuery file.",
    "The native SQL is the source T-SQL unchanged, except that the table is written as [{{schema}}].[ShopOrderLines]. It is inlined as a text block in the Java method and also written to findBestRowPerGroup.sql.",
    "The query class is FindBestRowPerGroup (named after its file), and the method is findBestRowPerGroup(EntityManager em), returning javax-free jakarta.persistence.Query from em.createNativeQuery; the method runs nothing.",
    "Each row comes back as Object[] in the order ProductId, LineNumber, Quantity, as the native select lists them.",
    "Composite primary keys use @IdClass with separate Serializable key classes ShopOrderId, ShopOrderLineId and ShopOrderLineAllocationId, each in its own file with role JavaEntity. Their field names and types match the @Id fields of the entities.",
    "Property names are kept as the input has them (for example CustomerId, UnitPrice), used as Java field names, with getters and setters named get<Name>/set<Name>. The boolean properties use getIsCancelled/getIsDiscontinued, which return the primitive boolean.",
    "The entity classes map only their own columns as basic attributes. Foreign keys (CustomerId, ProductId, ParentDepartmentId, FromProductId, ToProductId) are plain columns; no @ManyToOne or @OneToMany relationships are mapped, so no join behaviour is added.",
    "Only ShopCustomers uses IDENTITY generation (strategy GenerationType.IDENTITY), matching the IDENTITY column in the table; every other primary key is assigned by the caller.",
    "Types: NOT NULL INT maps to int, nullable INT maps to Integer, NVARCHAR/VARCHAR maps to String, DECIMAL(18,4) maps to BigDecimal with precision 18 and scale 4, BIT maps to boolean, DATETIME2(3) maps to java.time.LocalDateTime.",
    "The schema is written as {{schema}} in every @Table annotation and in the SQL text, as required.",
    "Fields are private and accessed through the getters and setters; the entity classes rely on the default public no-argument constructor, which JPA requires.",
    "The method and the SQL file are named findBestRowPerGroup, following the query name given in the calling contract, while the Java class and its file are named FindBestRowPerGroup."
  ]
}
```