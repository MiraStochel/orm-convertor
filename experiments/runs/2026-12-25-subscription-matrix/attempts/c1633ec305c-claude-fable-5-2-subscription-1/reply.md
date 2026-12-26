FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "ShopCustomer")
@Table(name = "ShopCustomers", schema = "{{schema}}")
public class ShopCustomer {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Notes", nullable = true, length = 400)
    private String Notes;

    public ShopCustomer() {
    }

    public int getCustomerId() {
        return this.CustomerId;
    }

    public void setCustomerId(int value) {
        this.CustomerId = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getNotes() {
        return this.Notes;
    }

    public void setNotes(String value) {
        this.Notes = value;
    }
}
```

FILE: ShopOrderKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

public class ShopOrderKey implements Serializable {

    private static final long serialVersionUID = 1L;

    private int CompanyId;
    private int OrderId;

    public ShopOrderKey() {
    }

    public ShopOrderKey(int companyId, int orderId) {
        this.CompanyId = companyId;
        this.OrderId = orderId;
    }

    public int getCompanyId() {
        return this.CompanyId;
    }

    public void setCompanyId(int value) {
        this.CompanyId = value;
    }

    public int getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(int value) {
        this.OrderId = value;
    }

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof ShopOrderKey)) {
            return false;
        }
        ShopOrderKey that = (ShopOrderKey) other;
        return this.CompanyId == that.CompanyId && this.OrderId == that.OrderId;
    }

    @Override
    public int hashCode() {
        return 31 * this.CompanyId + this.OrderId;
    }
}
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity(name = "ShopOrder")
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

    public ShopOrder() {
    }

    public int getCompanyId() {
        return this.CompanyId;
    }

    public void setCompanyId(int value) {
        this.CompanyId = value;
    }

    public int getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(int value) {
        this.OrderId = value;
    }

    public int getCustomerId() {
        return this.CustomerId;
    }

    public void setCustomerId(int value) {
        this.CustomerId = value;
    }

    public LocalDateTime getPlacedAt() {
        return this.PlacedAt;
    }

    public void setPlacedAt(LocalDateTime value) {
        this.PlacedAt = value;
    }

    public boolean getIsCancelled() {
        return this.IsCancelled;
    }

    public void setIsCancelled(boolean value) {
        this.IsCancelled = value;
    }
}
```

FILE: ShopOrderLineKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

public class ShopOrderLineKey implements Serializable {

    private static final long serialVersionUID = 1L;

    private int CompanyId;
    private int OrderId;
    private int LineNumber;

    public ShopOrderLineKey() {
    }

    public ShopOrderLineKey(int companyId, int orderId, int lineNumber) {
        this.CompanyId = companyId;
        this.OrderId = orderId;
        this.LineNumber = lineNumber;
    }

    public int getCompanyId() {
        return this.CompanyId;
    }

    public void setCompanyId(int value) {
        this.CompanyId = value;
    }

    public int getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(int value) {
        this.OrderId = value;
    }

    public int getLineNumber() {
        return this.LineNumber;
    }

    public void setLineNumber(int value) {
        this.LineNumber = value;
    }

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof ShopOrderLineKey)) {
            return false;
        }
        ShopOrderLineKey that = (ShopOrderLineKey) other;
        return this.CompanyId == that.CompanyId
                && this.OrderId == that.OrderId
                && this.LineNumber == that.LineNumber;
    }

    @Override
    public int hashCode() {
        return 31 * (31 * this.CompanyId + this.OrderId) + this.LineNumber;
    }
}
```

FILE: ShopOrderLine.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity(name = "ShopOrderLine")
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

    @Column(name = "Description", nullable = false, length = 200)
    private String Description;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal UnitPrice;

    public ShopOrderLine() {
    }

    public int getCompanyId() {
        return this.CompanyId;
    }

    public void setCompanyId(int value) {
        this.CompanyId = value;
    }

    public int getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(int value) {
        this.OrderId = value;
    }

    public int getLineNumber() {
        return this.LineNumber;
    }

    public void setLineNumber(int value) {
        this.LineNumber = value;
    }

    public int getProductId() {
        return this.ProductId;
    }

    public void setProductId(int value) {
        this.ProductId = value;
    }

    public String getDescription() {
        return this.Description;
    }

    public void setDescription(String value) {
        this.Description = value;
    }

    public int getQuantity() {
        return this.Quantity;
    }

    public void setQuantity(int value) {
        this.Quantity = value;
    }

    public BigDecimal getUnitPrice() {
        return this.UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
    }
}
```

FILE: ShopOrderLineAllocationKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

public class ShopOrderLineAllocationKey implements Serializable {

    private static final long serialVersionUID = 1L;

    private int CompanyId;
    private int OrderId;
    private int LineNumber;
    private int AllocationId;

    public ShopOrderLineAllocationKey() {
    }

    public ShopOrderLineAllocationKey(int companyId, int orderId, int lineNumber, int allocationId) {
        this.CompanyId = companyId;
        this.OrderId = orderId;
        this.LineNumber = lineNumber;
        this.AllocationId = allocationId;
    }

    public int getCompanyId() {
        return this.CompanyId;
    }

    public void setCompanyId(int value) {
        this.CompanyId = value;
    }

    public int getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(int value) {
        this.OrderId = value;
    }

    public int getLineNumber() {
        return this.LineNumber;
    }

    public void setLineNumber(int value) {
        this.LineNumber = value;
    }

    public int getAllocationId() {
        return this.AllocationId;
    }

    public void setAllocationId(int value) {
        this.AllocationId = value;
    }

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof ShopOrderLineAllocationKey)) {
            return false;
        }
        ShopOrderLineAllocationKey that = (ShopOrderLineAllocationKey) other;
        return this.CompanyId == that.CompanyId
                && this.OrderId == that.OrderId
                && this.LineNumber == that.LineNumber
                && this.AllocationId == that.AllocationId;
    }

    @Override
    public int hashCode() {
        return 31 * (31 * (31 * this.CompanyId + this.OrderId) + this.LineNumber) + this.AllocationId;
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

@Entity(name = "ShopOrderLineAllocation")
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

    @Column(name = "Notes", nullable = true, length = 400)
    private String Notes;

    public ShopOrderLineAllocation() {
    }

    public int getCompanyId() {
        return this.CompanyId;
    }

    public void setCompanyId(int value) {
        this.CompanyId = value;
    }

    public int getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(int value) {
        this.OrderId = value;
    }

    public int getLineNumber() {
        return this.LineNumber;
    }

    public void setLineNumber(int value) {
        this.LineNumber = value;
    }

    public int getAllocationId() {
        return this.AllocationId;
    }

    public void setAllocationId(int value) {
        this.AllocationId = value;
    }

    public int getAllocatedQuantity() {
        return this.AllocatedQuantity;
    }

    public void setAllocatedQuantity(int value) {
        this.AllocatedQuantity = value;
    }

    public String getNotes() {
        return this.Notes;
    }

    public void setNotes(String value) {
        this.Notes = value;
    }
}
```

FILE: ShopProduct.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity(name = "ShopProduct")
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

    public ShopProduct() {
    }

    public int getProductId() {
        return this.ProductId;
    }

    public void setProductId(int value) {
        this.ProductId = value;
    }

    public String getProductName() {
        return this.ProductName;
    }

    public void setProductName(String value) {
        this.ProductName = value;
    }

    public String getSku() {
        return this.Sku;
    }

    public void setSku(String value) {
        this.Sku = value;
    }

    public BigDecimal getUnitPrice() {
        return this.UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
    }

    public boolean getIsDiscontinued() {
        return this.IsDiscontinued;
    }

    public void setIsDiscontinued(boolean value) {
        this.IsDiscontinued = value;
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

@Entity(name = "ShopDepartment")
@Table(name = "ShopDepartments", schema = "{{schema}}")
public class ShopDepartment {

    @Id
    @Column(name = "DepartmentId", nullable = false)
    private int DepartmentId;

    @Column(name = "ParentDepartmentId", nullable = true)
    private Integer ParentDepartmentId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    public ShopDepartment() {
    }

    public int getDepartmentId() {
        return this.DepartmentId;
    }

    public void setDepartmentId(int value) {
        this.DepartmentId = value;
    }

    public Integer getParentDepartmentId() {
        return this.ParentDepartmentId;
    }

    public void setParentDepartmentId(Integer value) {
        this.ParentDepartmentId = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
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

@Entity(name = "ShopProductLink")
@Table(name = "ShopProductLinks", schema = "{{schema}}")
public class ShopProductLink {

    @Id
    @Column(name = "LinkId", nullable = false)
    private int LinkId;

    @Column(name = "FromProductId", nullable = false)
    private int FromProductId;

    @Column(name = "ToProductId", nullable = false)
    private int ToProductId;

    public ShopProductLink() {
    }

    public int getLinkId() {
        return this.LinkId;
    }

    public void setLinkId(int value) {
        this.LinkId = value;
    }

    public int getFromProductId() {
        return this.FromProductId;
    }

    public void setFromProductId(int value) {
        this.FromProductId = value;
    }

    public int getToProductId() {
        return this.ToProductId;
    }

    public void setToProductId(int value) {
        this.ToProductId = value;
    }
}
```

FILE: FindResult.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.ArrayList;
import java.util.LinkedHashSet;
import java.util.List;

public class FindResult {

    private static final String JPQL =
            "SELECT o.CompanyId, o.OrderId, COUNT(ol.LineNumber) "
            + "FROM ShopOrder o, ShopOrderLine ol "
            + "WHERE ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId "
            + "AND ol.ProductId IN :ids "
            + "GROUP BY o.CompanyId, o.OrderId";

    // Used only when ids holds no value: an empty IN list is not valid T-SQL,
    // and the source query returns no row in that case.
    private static final String JPQL_NO_IDS =
            "SELECT o.CompanyId, o.OrderId, COUNT(ol.LineNumber) "
            + "FROM ShopOrder o, ShopOrderLine ol "
            + "WHERE ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId "
            + "AND ol.ProductId <> ol.ProductId "
            + "GROUP BY o.CompanyId, o.OrderId";

    public static Query findResult(EntityManager em, List<Integer> ids) {
        LinkedHashSet<Integer> distinct = new LinkedHashSet<Integer>();
        if (ids != null) {
            for (Integer id : ids) {
                if (id != null) {
                    distinct.add(id);
                }
            }
        }
        if (distinct.isEmpty()) {
            return em.createQuery(JPQL_NO_IDS);
        }
        Query query = em.createQuery(JPQL);
        query.setParameter("ids", new ArrayList<Integer>(distinct));
        return query;
    }
}
```

FILE: FindResult.jpql | JpqlQuery
```
SELECT o.CompanyId, o.OrderId, COUNT(ol.LineNumber) FROM ShopOrder o, ShopOrderLine ol WHERE ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId AND ol.ProductId IN :ids GROUP BY o.CompanyId, o.OrderId
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface that holds the e-mail address of the user (userEmail); ignored and not used in the translation.",
    "An environment description supplied by the interface (primary working directory, platform, shell, OS version, current date, name and ID of the model); ignored except for the model name written into this report.",
    "A system instruction that describes the assistant as a Claude agent built on the Claude Agent SDK; not used in the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of EF Core and EclipseLink only.",
    "The entities use field access, with Java fields spelled exactly as the C# properties (PascalCase), so the JPQL attribute names equal the property names of the input; getters and setters are getX/setX.",
    "The three composite keys are mapped with @IdClass. The key classes ShopOrderKey, ShopOrderLineKey and ShopOrderLineAllocationKey are added as separate files of role JavaEntity (one public class per file); they are plain serializable classes without @Entity, so they are not listed in the persistence unit.",
    "ShopCustomer.CustomerId is mapped with GenerationType.IDENTITY because the column is IDENTITY(1,1); the other keys are not generated, as their columns are not identity columns. This matters only for inserts, which the task does not run.",
    "Type mapping: int -> int, int? -> Integer, string -> String, decimal -> java.math.BigDecimal, bool -> boolean, DateTime (datetime2(3)) -> java.time.LocalDateTime.",
    "The EF query (inner join of ShopOrders with the lines grouped by CompanyId and OrderId and filtered by ProductId) is written as one JPQL theta join with GROUP BY on the order key; it returns the same rows: one row for each order with at least one line whose ProductId is in ids, with the count of those lines.",
    "COUNT(ol.LineNumber) is used instead of COUNT(ol), because LineNumber is NOT NULL and this avoids counting an entity with a composite key; it counts every matching line, as g.Count() does.",
    "The column Lines comes back as java.lang.Long (JPQL COUNT), where EF returns Int32; the caller is assumed to compare the numeric values, not the types.",
    "The select clause has no aliases; each row is an Object[] in the order CompanyId, OrderId, Lines.",
    "If ids is null, empty or holds only nulls, the method returns a query over a variant JPQL text with the always-false predicate ol.ProductId <> ol.ProductId instead of the IN predicate, because an empty IN list is not valid T-SQL; the source query returns no rows for an empty list, and so does this one. FindResult.jpql holds the main text.",
    "Null elements and duplicates are removed from ids before binding; this does not change the result of a positive IN predicate.",
    "The number of distinct values in ids is assumed to stay below the SQL Server limit of 2100 parameters per statement, since EclipseLink binds one parameter per element.",
    "The real schema name that replaces {{schema}} is assumed to be a regular identifier that needs no delimiting; table and column names are written undelimited.",
    "The parameter ids is declared as java.util.List<Integer>."
  ]
}
```