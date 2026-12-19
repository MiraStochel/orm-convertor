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
    private Integer CustomerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Notes", length = 400)
    private String Notes;

    public Integer getCustomerId() { return CustomerId; }
    public void setCustomerId(Integer CustomerId) { this.CustomerId = CustomerId; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public String getNotes() { return Notes; }
    public void setNotes(String Notes) { this.Notes = Notes; }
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

    public ShopOrderKey(Integer CompanyId, Integer OrderId) {
        this.CompanyId = CompanyId;
        this.OrderId = OrderId;
    }

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer CompanyId) { this.CompanyId = CompanyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer OrderId) { this.OrderId = OrderId; }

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

    @Column(name = "CustomerId", nullable = false)
    private Integer CustomerId;

    @Column(name = "PlacedAt", nullable = false)
    private LocalDateTime PlacedAt;

    @Column(name = "IsCancelled", nullable = false)
    private boolean IsCancelled;

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer CompanyId) { this.CompanyId = CompanyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer OrderId) { this.OrderId = OrderId; }

    public Integer getCustomerId() { return CustomerId; }
    public void setCustomerId(Integer CustomerId) { this.CustomerId = CustomerId; }

    public LocalDateTime getPlacedAt() { return PlacedAt; }
    public void setPlacedAt(LocalDateTime PlacedAt) { this.PlacedAt = PlacedAt; }

    public boolean getIsCancelled() { return IsCancelled; }
    public void setIsCancelled(boolean IsCancelled) { this.IsCancelled = IsCancelled; }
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

    public ShopOrderLineKey(Integer CompanyId, Integer OrderId, Integer LineNumber) {
        this.CompanyId = CompanyId;
        this.OrderId = OrderId;
        this.LineNumber = LineNumber;
    }

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer CompanyId) { this.CompanyId = CompanyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer OrderId) { this.OrderId = OrderId; }

    public Integer getLineNumber() { return LineNumber; }
    public void setLineNumber(Integer LineNumber) { this.LineNumber = LineNumber; }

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

    @Column(name = "ProductId", nullable = false)
    private Integer ProductId;

    @Column(name = "Description", nullable = false, length = 200)
    private String Description;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal UnitPrice;

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer CompanyId) { this.CompanyId = CompanyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer OrderId) { this.OrderId = OrderId; }

    public Integer getLineNumber() { return LineNumber; }
    public void setLineNumber(Integer LineNumber) { this.LineNumber = LineNumber; }

    public Integer getProductId() { return ProductId; }
    public void setProductId(Integer ProductId) { this.ProductId = ProductId; }

    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }

    public int getQuantity() { return Quantity; }
    public void setQuantity(int Quantity) { this.Quantity = Quantity; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal UnitPrice) { this.UnitPrice = UnitPrice; }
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

    public ShopOrderLineAllocationKey(Integer CompanyId, Integer OrderId, Integer LineNumber, Integer AllocationId) {
        this.CompanyId = CompanyId;
        this.OrderId = OrderId;
        this.LineNumber = LineNumber;
        this.AllocationId = AllocationId;
    }

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer CompanyId) { this.CompanyId = CompanyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer OrderId) { this.OrderId = OrderId; }

    public Integer getLineNumber() { return LineNumber; }
    public void setLineNumber(Integer LineNumber) { this.LineNumber = LineNumber; }

    public Integer getAllocationId() { return AllocationId; }
    public void setAllocationId(Integer AllocationId) { this.AllocationId = AllocationId; }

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

    @Column(name = "Notes", length = 400)
    private String Notes;

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer CompanyId) { this.CompanyId = CompanyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer OrderId) { this.OrderId = OrderId; }

    public Integer getLineNumber() { return LineNumber; }
    public void setLineNumber(Integer LineNumber) { this.LineNumber = LineNumber; }

    public Integer getAllocationId() { return AllocationId; }
    public void setAllocationId(Integer AllocationId) { this.AllocationId = AllocationId; }

    public int getAllocatedQuantity() { return AllocatedQuantity; }
    public void setAllocatedQuantity(int AllocatedQuantity) { this.AllocatedQuantity = AllocatedQuantity; }

    public String getNotes() { return Notes; }
    public void setNotes(String Notes) { this.Notes = Notes; }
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

    @Column(name = "ProductName", nullable = false, length = 100)
    private String ProductName;

    @Column(name = "Sku", nullable = false, length = 32)
    private String Sku;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
    private boolean IsDiscontinued;

    public Integer getProductId() { return ProductId; }
    public void setProductId(Integer ProductId) { this.ProductId = ProductId; }

    public String getProductName() { return ProductName; }
    public void setProductName(String ProductName) { this.ProductName = ProductName; }

    public String getSku() { return Sku; }
    public void setSku(String Sku) { this.Sku = Sku; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal UnitPrice) { this.UnitPrice = UnitPrice; }

    public boolean getIsDiscontinued() { return IsDiscontinued; }
    public void setIsDiscontinued(boolean IsDiscontinued) { this.IsDiscontinued = IsDiscontinued; }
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

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    public Integer getDepartmentId() { return DepartmentId; }
    public void setDepartmentId(Integer DepartmentId) { this.DepartmentId = DepartmentId; }

    public Integer getParentDepartmentId() { return ParentDepartmentId; }
    public void setParentDepartmentId(Integer ParentDepartmentId) { this.ParentDepartmentId = ParentDepartmentId; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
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

    @Column(name = "FromProductId", nullable = false)
    private Integer FromProductId;

    @Column(name = "ToProductId", nullable = false)
    private Integer ToProductId;

    public Integer getLinkId() { return LinkId; }
    public void setLinkId(Integer LinkId) { this.LinkId = LinkId; }

    public Integer getFromProductId() { return FromProductId; }
    public void setFromProductId(Integer FromProductId) { this.FromProductId = FromProductId; }

    public Integer getToProductId() { return ToProductId; }
    public void setToProductId(Integer ToProductId) { this.ToProductId = ToProductId; }
}
```

FILE: FindGroupingByAnExpression.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindGroupingByAnExpression {
    public static Query findGroupingByAnExpression(EntityManager em) {
        String sql = """
                SELECT YEAR(o.PlacedAt) AS PlacedYear, o.CompanyId AS CompanyId, CASE WHEN o.CustomerId = 1 THEN 1 ELSE 0 END AS KeyAccount, COUNT(*) AS OrderCount
                FROM [{{schema}}].[ShopOrders] AS o
                WHERE o.CustomerId > 0
                GROUP BY YEAR(o.PlacedAt), o.CompanyId, CASE WHEN o.CustomerId = 1 THEN 1 ELSE 0 END
                """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindGroupingByAnExpression.sql | SqlQuery
```sql
SELECT YEAR(o.PlacedAt) AS PlacedYear, o.CompanyId AS CompanyId, CASE WHEN o.CustomerId = 1 THEN 1 ELSE 0 END AS KeyAccount, COUNT(*) AS OrderCount
FROM [{{schema}}].[ShopOrders] AS o
WHERE o.CustomerId > 0
GROUP BY YEAR(o.PlacedAt), o.CompanyId, CASE WHEN o.CustomerId = 1 THEN 1 ELSE 0 END
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The only query is findGroupingByAnExpression. The ShopMapper.xml resultMaps have no queries, so each one became an entity mapping only.",
    "The query is written as native SQL (em.createNativeQuery) rather than JPQL. JPQL would need GROUP BY on a CASE expression and on YEAR(), which the JPA grammar does not define and EclipseLink may reject. The native SQL is the T-SQL of the source, so the rows match exactly. The method returns jakarta.persistence.Query and each row is an Object[] of PlacedYear, CompanyId, KeyAccount, OrderCount.",
    "Because the query is native, the SQL text exists both as a string literal in FindGroupingByAnExpression.java and as FindGroupingByAnExpression.sql. The two copies are identical apart from the Java text block indentation. The source's &gt; was written as >.",
    "The source writes {{schema}} unbracketed. The translation writes [{{schema}}] with brackets, matching the DDL; the placeholder is replaced before compilation either way.",
    "Composite primary keys use @IdClass. Four id classes were added (ShopOrderKey, ShopOrderLineKey, ShopOrderLineAllocationKey), each with a public no-arg constructor, getters, setters, equals and hashCode. They are classified as JavaEntity because they are plain Java classes in the same package.",
    "Foreign keys are mapped as plain basic columns (CustomerId, ProductId, ParentDepartmentId, FromProductId, ToProductId and the composite order references). No @ManyToOne or @OneToMany relationships were added, so inserts and selects do not depend on relationship loading.",
    "ShopCustomers.CustomerId uses IDENTITY generation, matching the table. The other tables have assigned keys with no generation.",
    "The boolean fields IsCancelled and IsDiscontinued map to SQL Server BIT. Their getters are named getIsCancelled and getIsDiscontinued, following the input's property names, not isIsCancelled.",
    "LocalDateTime maps to DATETIME2(3) for PlacedAt. The column precision is not declared in the annotation, so EclipseLink uses the database's own value on read and write.",
    "The annotation length and precision values (length 100, 200, 400 and 32; precision 18 and scale 4) follow the DDL. The nullability values follow the NOT NULL and NULL clauses.",
    "The entity classes follow the input's package Shop and the input's file and class names. The schema is passed as the string \"{{schema}}\" in each @Table annotation."
  ]
}
```