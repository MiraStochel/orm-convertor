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

    public ShopOrderKey(int CompanyId, int OrderId) {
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

    public ShopOrderLineKey(int CompanyId, int OrderId, int LineNumber) {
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
        if (!(o instanceof ShopOrderLineKey other)) return false;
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

    public ShopOrderLineAllocationKey(int CompanyId, int OrderId, int LineNumber, int AllocationId) {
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
        if (!(o instanceof ShopOrderLineAllocationKey other)) return false;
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

FILE: FindGroupingOverAGroupedResult.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindGroupingOverAGroupedResult {

    private static final String SQL = """
            SELECT lc.Lines AS Lines, COUNT(*) AS Orders
            FROM (SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
                  FROM {{schema}}.ShopOrderLines AS ol
                  GROUP BY ol.CompanyId, ol.OrderId) AS lc
            WHERE lc.CompanyId > 1
            GROUP BY lc.Lines
            """;

    public static Query findGroupingOverAGroupedResult(EntityManager em) {
        return em.createNativeQuery(SQL);
    }
}
```

FILE: FindGroupingOverAGroupedResult.sql | SqlQuery
```sql
SELECT lc.Lines AS Lines, COUNT(*) AS Orders
FROM (SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
      FROM {{schema}}.ShopOrderLines AS ol
      GROUP BY ol.CompanyId, ol.OrderId) AS lc
WHERE lc.CompanyId > 1
GROUP BY lc.Lines
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query FindGroupingOverAGroupedResult is written as native SQL (em.createNativeQuery) because JPQL cannot express a derived table in FROM or a grouping over a grouped subquery. The SQL is inlined as a text block in the Java query file and is also given as the SqlQuery file; no JpqlQuery file is written because no JPQL exists for it.",
    "The native query returns each row as Object[] with Lines first and Orders second; the SQL Server COUNT(*) results are read as int by the driver.",
    "The source gives no Dapper code beyond the SQL file, so no parameters were found; the method takes only EntityManager em, as the caller requires.",
    "The table name of the entity ShopOrderLine is ShopOrderLines, as the SQL shows. For the other entities the table names were assumed by adding an 's' to the class name (ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks).",
    "Column names are assumed to equal the C# property names; the columns CompanyId and OrderId of ShopOrderLines are confirmed by the SQL.",
    "Primary keys were assumed from the identifying fields: CustomerId, ProductId, DepartmentId and LinkId are single keys; ShopOrder uses (CompanyId, OrderId); ShopOrderLine uses (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation uses (CompanyId, OrderId, LineNumber, AllocationId). Composite keys use @IdClass, and each key class is written as a file of role JavaEntity.",
    "Field names keep the C# property spelling (PascalCase) so that the property names of the input are kept; getters and setters follow the same names. Boolean getters are named getIsXxx to match the property names.",
    "Type mapping: int to int, int? to Integer, string to String, DateTime to java.time.LocalDateTime, bool to boolean, decimal to java.math.BigDecimal. No precision or scale was set on decimal columns because the database definitions were not given.",
    "Nullability annotations follow the C# declarations: string? and int? columns are nullable, the other columns are not nullable.",
    "No entity relationships were mapped; all foreign-key-like columns (such as CustomerId or ParentDepartmentId) are plain columns.",
    "The schema placeholder {{schema}} is written in every @Table annotation and in the SQL text, as the rules require."
  ]
}
```