FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopCustomers", schema = "{{schema}}")
@Access(AccessType.FIELD)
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

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "ShopOrders", schema = "{{schema}}")
@IdClass(ShopOrder.Key.class)
@Access(AccessType.FIELD)
public class ShopOrder {

    public static class Key implements Serializable {

        private static final long serialVersionUID = 1L;

        private int CompanyId;
        private int OrderId;

        public Key() {
        }

        public Key(int companyId, int orderId) {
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
            if (!(other instanceof Key)) {
                return false;
            }
            Key that = (Key) other;
            return this.CompanyId == that.CompanyId && this.OrderId == that.OrderId;
        }

        @Override
        public int hashCode() {
            return Objects.hash(this.CompanyId, this.OrderId);
        }
    }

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

FILE: ShopOrderLine.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;

@Entity
@Table(name = "ShopOrderLines", schema = "{{schema}}")
@IdClass(ShopOrderLine.Key.class)
@Access(AccessType.FIELD)
public class ShopOrderLine {

    public static class Key implements Serializable {

        private static final long serialVersionUID = 1L;

        private int CompanyId;
        private int OrderId;
        private int LineNumber;

        public Key() {
        }

        public Key(int companyId, int orderId, int lineNumber) {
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
            if (!(other instanceof Key)) {
                return false;
            }
            Key that = (Key) other;
            return this.CompanyId == that.CompanyId
                    && this.OrderId == that.OrderId
                    && this.LineNumber == that.LineNumber;
        }

        @Override
        public int hashCode() {
            return Objects.hash(this.CompanyId, this.OrderId, this.LineNumber);
        }
    }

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

FILE: ShopOrderLineAllocation.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
@IdClass(ShopOrderLineAllocation.Key.class)
@Access(AccessType.FIELD)
public class ShopOrderLineAllocation {

    public static class Key implements Serializable {

        private static final long serialVersionUID = 1L;

        private int CompanyId;
        private int OrderId;
        private int LineNumber;
        private int AllocationId;

        public Key() {
        }

        public Key(int companyId, int orderId, int lineNumber, int allocationId) {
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
            if (!(other instanceof Key)) {
                return false;
            }
            Key that = (Key) other;
            return this.CompanyId == that.CompanyId
                    && this.OrderId == that.OrderId
                    && this.LineNumber == that.LineNumber
                    && this.AllocationId == that.AllocationId;
        }

        @Override
        public int hashCode() {
            return Objects.hash(this.CompanyId, this.OrderId, this.LineNumber, this.AllocationId);
        }
    }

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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
@Access(AccessType.FIELD)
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopDepartments", schema = "{{schema}}")
@Access(AccessType.FIELD)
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopProductLinks", schema = "{{schema}}")
@Access(AccessType.FIELD)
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

public class FindResult {

    private static final String SQL = """
            WITH DepartmentTree AS (
                SELECT d.DepartmentId AS DepartmentId, d.Name AS Name, 0 AS Depth
                FROM {{schema}}.ShopDepartments AS d
                WHERE d.ParentDepartmentId IS NULL
                UNION ALL
                SELECT c.DepartmentId, c.Name, t.Depth + 1
                FROM {{schema}}.ShopDepartments AS c
                JOIN DepartmentTree AS t ON c.ParentDepartmentId = t.DepartmentId)
            SELECT t.DepartmentId AS DepartmentId, t.Name AS Name, t.Depth AS Depth
            FROM DepartmentTree AS t
            WHERE t.Depth >= 2""";

    public static Query findResult(EntityManager em) {
        return em.createNativeQuery(SQL);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
WITH DepartmentTree AS (
    SELECT d.DepartmentId AS DepartmentId, d.Name AS Name, 0 AS Depth
    FROM {{schema}}.ShopDepartments AS d
    WHERE d.ParentDepartmentId IS NULL
    UNION ALL
    SELECT c.DepartmentId, c.Name, t.Depth + 1
    FROM {{schema}}.ShopDepartments AS c
    JOIN DepartmentTree AS t ON c.ParentDepartmentId = t.DepartmentId)
SELECT t.DepartmentId AS DepartmentId, t.Name AS Name, t.Depth AS Depth
FROM DepartmentTree AS t
WHERE t.Depth >= 2
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a context note with the user's e-mail address; it was ignored and is not reproduced here.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); it was ignored for the translation, except that the model name is used in this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of EclipseLink 5.0.0 and Jakarta Persistence only.",
    "The source query is a recursive common table expression. JPQL has no recursive CTE, and EclipseLink's hierarchical CONNECT BY extension is not supported on SQL Server, so findResult is a native query (em.createNativeQuery) that keeps the source T-SQL unchanged.",
    "Because the query is native there is no JPQL text, so no FindResult.jpql file is delivered; FindResult.sql (role SqlQuery) holds the statement instead.",
    "The native query has no result class or result-set mapping, so each row comes back as an Object[] of DepartmentId (Integer), Name (String), Depth (Integer) in the order of the select list.",
    "The schema is written as {{schema}} without delimiters in the SQL text, as in the source, and as schema = \"{{schema}}\" in every @Table annotation.",
    "The query method is the static method findResult in the public class FindResult (file FindResult.java), package Shop.",
    "Entities use field access (@Access(AccessType.FIELD)); the Java fields keep the PascalCase property names of the input, with getX/setX accessors (getIsCancelled and getIsDiscontinued for the booleans).",
    "Type mapping: int to int, int? to Integer, string to String, decimal to java.math.BigDecimal, bool to boolean, DateTime (DATETIME2(3)) to java.time.LocalDateTime.",
    "Composite primary keys are mapped with @IdClass, using a public static nested class Key inside each of ShopOrder, ShopOrderLine and ShopOrderLineAllocation, so each file still has one top-level public class and the key classes need no listing in the persistence unit.",
    "ShopCustomer.CustomerId is marked @GeneratedValue(strategy = GenerationType.IDENTITY) because the column is IDENTITY(1,1); this has no effect on the read-only query.",
    "No relationships (@ManyToOne and the like) are mapped, because the Dapper classes carry only scalar foreign-key properties.",
    "No MAXRECURSION option is added, as in the source: the default limit of 100 recursion levels applies to both the source and the translation."
  ]
}
```