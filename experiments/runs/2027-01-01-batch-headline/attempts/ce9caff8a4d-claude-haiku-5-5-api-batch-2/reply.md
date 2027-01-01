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

    public Integer getCustomerId() {
        return this.CustomerId;
    }

    public void setCustomerId(Integer CustomerId) {
        this.CustomerId = CustomerId;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getNotes() {
        return this.Notes;
    }

    public void setNotes(String Notes) {
        this.Notes = Notes;
    }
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

    public Integer getCompanyId() {
        return this.CompanyId;
    }

    public void setCompanyId(Integer CompanyId) {
        this.CompanyId = CompanyId;
    }

    public Integer getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(Integer OrderId) {
        this.OrderId = OrderId;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopOrderKey)) {
            return false;
        }
        ShopOrderKey other = (ShopOrderKey) o;
        return Objects.equals(this.CompanyId, other.CompanyId)
                && Objects.equals(this.OrderId, other.OrderId);
    }

    @Override
    public int hashCode() {
        return Objects.hash(this.CompanyId, this.OrderId);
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

    public Integer getCompanyId() {
        return this.CompanyId;
    }

    public void setCompanyId(Integer CompanyId) {
        this.CompanyId = CompanyId;
    }

    public Integer getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(Integer OrderId) {
        this.OrderId = OrderId;
    }

    public Integer getCustomerId() {
        return this.CustomerId;
    }

    public void setCustomerId(Integer CustomerId) {
        this.CustomerId = CustomerId;
    }

    public LocalDateTime getPlacedAt() {
        return this.PlacedAt;
    }

    public void setPlacedAt(LocalDateTime PlacedAt) {
        this.PlacedAt = PlacedAt;
    }

    public boolean isIsCancelled() {
        return this.IsCancelled;
    }

    public void setIsCancelled(boolean IsCancelled) {
        this.IsCancelled = IsCancelled;
    }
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

    public Integer getCompanyId() {
        return this.CompanyId;
    }

    public void setCompanyId(Integer CompanyId) {
        this.CompanyId = CompanyId;
    }

    public Integer getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(Integer OrderId) {
        this.OrderId = OrderId;
    }

    public Integer getLineNumber() {
        return this.LineNumber;
    }

    public void setLineNumber(Integer LineNumber) {
        this.LineNumber = LineNumber;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopOrderLineKey)) {
            return false;
        }
        ShopOrderLineKey other = (ShopOrderLineKey) o;
        return Objects.equals(this.CompanyId, other.CompanyId)
                && Objects.equals(this.OrderId, other.OrderId)
                && Objects.equals(this.LineNumber, other.LineNumber);
    }

    @Override
    public int hashCode() {
        return Objects.hash(this.CompanyId, this.OrderId, this.LineNumber);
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

    public Integer getCompanyId() {
        return this.CompanyId;
    }

    public void setCompanyId(Integer CompanyId) {
        this.CompanyId = CompanyId;
    }

    public Integer getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(Integer OrderId) {
        this.OrderId = OrderId;
    }

    public Integer getLineNumber() {
        return this.LineNumber;
    }

    public void setLineNumber(Integer LineNumber) {
        this.LineNumber = LineNumber;
    }

    public Integer getProductId() {
        return this.ProductId;
    }

    public void setProductId(Integer ProductId) {
        this.ProductId = ProductId;
    }

    public String getDescription() {
        return this.Description;
    }

    public void setDescription(String Description) {
        this.Description = Description;
    }

    public int getQuantity() {
        return this.Quantity;
    }

    public void setQuantity(int Quantity) {
        this.Quantity = Quantity;
    }

    public BigDecimal getUnitPrice() {
        return this.UnitPrice;
    }

    public void setUnitPrice(BigDecimal UnitPrice) {
        this.UnitPrice = UnitPrice;
    }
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

    public Integer getCompanyId() {
        return this.CompanyId;
    }

    public void setCompanyId(Integer CompanyId) {
        this.CompanyId = CompanyId;
    }

    public Integer getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(Integer OrderId) {
        this.OrderId = OrderId;
    }

    public Integer getLineNumber() {
        return this.LineNumber;
    }

    public void setLineNumber(Integer LineNumber) {
        this.LineNumber = LineNumber;
    }

    public Integer getAllocationId() {
        return this.AllocationId;
    }

    public void setAllocationId(Integer AllocationId) {
        this.AllocationId = AllocationId;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopOrderLineAllocationKey)) {
            return false;
        }
        ShopOrderLineAllocationKey other = (ShopOrderLineAllocationKey) o;
        return Objects.equals(this.CompanyId, other.CompanyId)
                && Objects.equals(this.OrderId, other.OrderId)
                && Objects.equals(this.LineNumber, other.LineNumber)
                && Objects.equals(this.AllocationId, other.AllocationId);
    }

    @Override
    public int hashCode() {
        return Objects.hash(this.CompanyId, this.OrderId, this.LineNumber, this.AllocationId);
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

    public Integer getCompanyId() {
        return this.CompanyId;
    }

    public void setCompanyId(Integer CompanyId) {
        this.CompanyId = CompanyId;
    }

    public Integer getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(Integer OrderId) {
        this.OrderId = OrderId;
    }

    public Integer getLineNumber() {
        return this.LineNumber;
    }

    public void setLineNumber(Integer LineNumber) {
        this.LineNumber = LineNumber;
    }

    public Integer getAllocationId() {
        return this.AllocationId;
    }

    public void setAllocationId(Integer AllocationId) {
        this.AllocationId = AllocationId;
    }

    public int getAllocatedQuantity() {
        return this.AllocatedQuantity;
    }

    public void setAllocatedQuantity(int AllocatedQuantity) {
        this.AllocatedQuantity = AllocatedQuantity;
    }

    public String getNotes() {
        return this.Notes;
    }

    public void setNotes(String Notes) {
        this.Notes = Notes;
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

    @Column(name = "ProductName", nullable = false, length = 100)
    private String ProductName;

    @Column(name = "Sku", nullable = false, length = 32)
    private String Sku;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
    private boolean IsDiscontinued;

    public Integer getProductId() {
        return this.ProductId;
    }

    public void setProductId(Integer ProductId) {
        this.ProductId = ProductId;
    }

    public String getProductName() {
        return this.ProductName;
    }

    public void setProductName(String ProductName) {
        this.ProductName = ProductName;
    }

    public String getSku() {
        return this.Sku;
    }

    public void setSku(String Sku) {
        this.Sku = Sku;
    }

    public BigDecimal getUnitPrice() {
        return this.UnitPrice;
    }

    public void setUnitPrice(BigDecimal UnitPrice) {
        this.UnitPrice = UnitPrice;
    }

    public boolean isIsDiscontinued() {
        return this.IsDiscontinued;
    }

    public void setIsDiscontinued(boolean IsDiscontinued) {
        this.IsDiscontinued = IsDiscontinued;
    }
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

    public Integer getDepartmentId() {
        return this.DepartmentId;
    }

    public void setDepartmentId(Integer DepartmentId) {
        this.DepartmentId = DepartmentId;
    }

    public Integer getParentDepartmentId() {
        return this.ParentDepartmentId;
    }

    public void setParentDepartmentId(Integer ParentDepartmentId) {
        this.ParentDepartmentId = ParentDepartmentId;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }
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

    public Integer getLinkId() {
        return this.LinkId;
    }

    public void setLinkId(Integer LinkId) {
        this.LinkId = LinkId;
    }

    public Integer getFromProductId() {
        return this.FromProductId;
    }

    public void setFromProductId(Integer FromProductId) {
        this.FromProductId = FromProductId;
    }

    public Integer getToProductId() {
        return this.ToProductId;
    }

    public void setToProductId(Integer ToProductId) {
        this.ToProductId = ToProductId;
    }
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
            SELECT lc.Lines AS Lines, COUNT(*) AS Orders
            FROM (SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
                  FROM [{{schema}}].[ShopOrderLines] AS ol
                  GROUP BY ol.CompanyId, ol.OrderId) AS lc
            WHERE lc.CompanyId > 1
            GROUP BY lc.Lines
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT lc.Lines AS Lines, COUNT(*) AS Orders
FROM (SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
      FROM [{{schema}}].[ShopOrderLines] AS ol
      GROUP BY ol.CompanyId, ol.OrderId) AS lc
WHERE lc.CompanyId > 1
GROUP BY lc.Lines
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "findResult is written as a native SQL query (em.createNativeQuery) because its FROM-clause subquery with a nested GROUP BY cannot be expressed in JPQL/HQL; it is therefore provided as FindResult.sql (SqlQuery) and no FindResult.jpql file is written.",
    "The query class is FindResult in FindResult.java; its static method is findResult(EntityManager em) and returns Query, with rows as Object[] (Lines, Orders).",
    "The SQL text in FindResult.java is the same as in FindResult.sql; the table name is written as [{{schema}}].[ShopOrderLines], the bracketed form of the input's {{schema}}.ShopOrderLines.",
    "The resultMaps of ShopMapper.xml are absorbed into the entity annotations; ShopMapper.xml and FindResultMapper.xml have no output file because the roles named in the form do not include XML, and the query they hold is translated to FindResult.java.",
    "Composite keys are mapped with @IdClass; the key classes ShopOrderKey, ShopOrderLineKey and ShopOrderLineAllocationKey are written as JavaEntity files in package Shop, with equals and hashCode.",
    "Foreign-key columns (CustomerId, ProductId, ParentDepartmentId, FromProductId, ToProductId) are mapped as plain scalar columns, not as associations, matching the input's scalar properties.",
    "ShopCustomer uses GenerationType.IDENTITY for CustomerId; the other single-column keys are assigned by the application, as the tables have no identity on them.",
    "Entities use field access (annotations on fields); entity names equal the class names; the schema is {{schema}} on every @Table.",
    "Boolean properties IsCancelled and IsDiscontinued use JavaBeans accessors isIsCancelled/setIsCancelled and isIsDiscontinued/setIsDiscontinued.",
    "String columns use the default String mapping (no @JdbcTypeCode); the driver's sendStringParametersAsUnicode=true provides the NVARCHAR parameter binding.",
    "Decimal columns carry precision 18 and scale 4; datetime columns are mapped as LocalDateTime without any zone conversion, as the process runs in UTC.",
    "Text columns declare their lengths (100, 200, 400, 32) to match the table definitions; no DDL is generated."
  ]
}
```