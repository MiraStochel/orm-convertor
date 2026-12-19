FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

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

    @JdbcTypeCode(SqlTypes.NVARCHAR)
    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @JdbcTypeCode(SqlTypes.NVARCHAR)
    @Column(name = "Notes", nullable = true, length = 400)
    private String Notes;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer CustomerId) {
        this.CustomerId = CustomerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String Notes) {
        this.Notes = Notes;
    }
}
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopOrders", schema = "{{schema}}")
@IdClass(ShopOrder.ShopOrderId.class)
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
        return CompanyId;
    }

    public void setCompanyId(Integer CompanyId) {
        this.CompanyId = CompanyId;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer OrderId) {
        this.OrderId = OrderId;
    }

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer CustomerId) {
        this.CustomerId = CustomerId;
    }

    public LocalDateTime getPlacedAt() {
        return PlacedAt;
    }

    public void setPlacedAt(LocalDateTime PlacedAt) {
        this.PlacedAt = PlacedAt;
    }

    public boolean isIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean IsCancelled) {
        this.IsCancelled = IsCancelled;
    }

    public static class ShopOrderId implements Serializable {

        private static final long serialVersionUID = 1L;

        private Integer CompanyId;
        private Integer OrderId;

        public ShopOrderId() {
        }

        public ShopOrderId(Integer CompanyId, Integer OrderId) {
            this.CompanyId = CompanyId;
            this.OrderId = OrderId;
        }

        public Integer getCompanyId() {
            return CompanyId;
        }

        public void setCompanyId(Integer CompanyId) {
            this.CompanyId = CompanyId;
        }

        public Integer getOrderId() {
            return OrderId;
        }

        public void setOrderId(Integer OrderId) {
            this.OrderId = OrderId;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof ShopOrderId that)) {
                return false;
            }
            return Objects.equals(CompanyId, that.CompanyId)
                    && Objects.equals(OrderId, that.OrderId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(CompanyId, OrderId);
        }
    }
}
```

FILE: ShopOrderLine.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;

import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopOrderLines", schema = "{{schema}}")
@IdClass(ShopOrderLine.ShopOrderLineId.class)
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

    @JdbcTypeCode(SqlTypes.NVARCHAR)
    @Column(name = "Description", nullable = false, length = 200)
    private String Description;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal UnitPrice;

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer CompanyId) {
        this.CompanyId = CompanyId;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer OrderId) {
        this.OrderId = OrderId;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer LineNumber) {
        this.LineNumber = LineNumber;
    }

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer ProductId) {
        this.ProductId = ProductId;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String Description) {
        this.Description = Description;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int Quantity) {
        this.Quantity = Quantity;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal UnitPrice) {
        this.UnitPrice = UnitPrice;
    }

    public static class ShopOrderLineId implements Serializable {

        private static final long serialVersionUID = 1L;

        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;

        public ShopOrderLineId() {
        }

        public ShopOrderLineId(Integer CompanyId, Integer OrderId, Integer LineNumber) {
            this.CompanyId = CompanyId;
            this.OrderId = OrderId;
            this.LineNumber = LineNumber;
        }

        public Integer getCompanyId() {
            return CompanyId;
        }

        public void setCompanyId(Integer CompanyId) {
            this.CompanyId = CompanyId;
        }

        public Integer getOrderId() {
            return OrderId;
        }

        public void setOrderId(Integer OrderId) {
            this.OrderId = OrderId;
        }

        public Integer getLineNumber() {
            return LineNumber;
        }

        public void setLineNumber(Integer LineNumber) {
            this.LineNumber = LineNumber;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof ShopOrderLineId that)) {
                return false;
            }
            return Objects.equals(CompanyId, that.CompanyId)
                    && Objects.equals(OrderId, that.OrderId)
                    && Objects.equals(LineNumber, that.LineNumber);
        }

        @Override
        public int hashCode() {
            return Objects.hash(CompanyId, OrderId, LineNumber);
        }
    }
}
```

FILE: ShopOrderLineAllocation.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
@IdClass(ShopOrderLineAllocation.ShopOrderLineAllocationId.class)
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

    @JdbcTypeCode(SqlTypes.NVARCHAR)
    @Column(name = "Notes", nullable = true, length = 400)
    private String Notes;

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer CompanyId) {
        this.CompanyId = CompanyId;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer OrderId) {
        this.OrderId = OrderId;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer LineNumber) {
        this.LineNumber = LineNumber;
    }

    public Integer getAllocationId() {
        return AllocationId;
    }

    public void setAllocationId(Integer AllocationId) {
        this.AllocationId = AllocationId;
    }

    public int getAllocatedQuantity() {
        return AllocatedQuantity;
    }

    public void setAllocatedQuantity(int AllocatedQuantity) {
        this.AllocatedQuantity = AllocatedQuantity;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String Notes) {
        this.Notes = Notes;
    }

    public static class ShopOrderLineAllocationId implements Serializable {

        private static final long serialVersionUID = 1L;

        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;
        private Integer AllocationId;

        public ShopOrderLineAllocationId() {
        }

        public ShopOrderLineAllocationId(Integer CompanyId, Integer OrderId,
                                         Integer LineNumber, Integer AllocationId) {
            this.CompanyId = CompanyId;
            this.OrderId = OrderId;
            this.LineNumber = LineNumber;
            this.AllocationId = AllocationId;
        }

        public Integer getCompanyId() {
            return CompanyId;
        }

        public void setCompanyId(Integer CompanyId) {
            this.CompanyId = CompanyId;
        }

        public Integer getOrderId() {
            return OrderId;
        }

        public void setOrderId(Integer OrderId) {
            this.OrderId = OrderId;
        }

        public Integer getLineNumber() {
            return LineNumber;
        }

        public void setLineNumber(Integer LineNumber) {
            this.LineNumber = LineNumber;
        }

        public Integer getAllocationId() {
            return AllocationId;
        }

        public void setAllocationId(Integer AllocationId) {
            this.AllocationId = AllocationId;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof ShopOrderLineAllocationId that)) {
                return false;
            }
            return Objects.equals(CompanyId, that.CompanyId)
                    && Objects.equals(OrderId, that.OrderId)
                    && Objects.equals(LineNumber, that.LineNumber)
                    && Objects.equals(AllocationId, that.AllocationId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(CompanyId, OrderId, LineNumber, AllocationId);
        }
    }
}
```

FILE: ShopProduct.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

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

    @JdbcTypeCode(SqlTypes.NVARCHAR)
    @Column(name = "ProductName", nullable = false, length = 100)
    private String ProductName;

    @Column(name = "Sku", nullable = false, length = 32)
    private String Sku;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
    private boolean IsDiscontinued;

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer ProductId) {
        this.ProductId = ProductId;
    }

    public String getProductName() {
        return ProductName;
    }

    public void setProductName(String ProductName) {
        this.ProductName = ProductName;
    }

    public String getSku() {
        return Sku;
    }

    public void setSku(String Sku) {
        this.Sku = Sku;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal UnitPrice) {
        this.UnitPrice = UnitPrice;
    }

    public boolean isIsDiscontinued() {
        return IsDiscontinued;
    }

    public void setIsDiscontinued(boolean IsDiscontinued) {
        this.IsDiscontinued = IsDiscontinued;
    }
}
```

FILE: ShopDepartment.java | JavaEntity
```java
package Shop;

import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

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

    @Column(name = "ParentDepartmentId", nullable = true)
    private Integer ParentDepartmentId;

    @JdbcTypeCode(SqlTypes.NVARCHAR)
    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    public Integer getDepartmentId() {
        return DepartmentId;
    }

    public void setDepartmentId(Integer DepartmentId) {
        this.DepartmentId = DepartmentId;
    }

    public Integer getParentDepartmentId() {
        return ParentDepartmentId;
    }

    public void setParentDepartmentId(Integer ParentDepartmentId) {
        this.ParentDepartmentId = ParentDepartmentId;
    }

    public String getName() {
        return Name;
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
        return LinkId;
    }

    public void setLinkId(Integer LinkId) {
        this.LinkId = LinkId;
    }

    public Integer getFromProductId() {
        return FromProductId;
    }

    public void setFromProductId(Integer FromProductId) {
        this.FromProductId = FromProductId;
    }

    public Integer getToProductId() {
        return ToProductId;
    }

    public void setToProductId(Integer ToProductId) {
        this.ToProductId = ToProductId;
    }
}
```

FILE: FindRecursiveDescentOfAHierarchy.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRecursiveDescentOfAHierarchy {

    public static Query findRecursiveDescentOfAHierarchy(EntityManager em) {
        String sql = """
            WITH DepartmentTree AS (
                SELECT d.DepartmentId AS DepartmentId, d.Name AS Name, 0 AS Depth
                FROM [{{schema}}].[ShopDepartments] AS d
                WHERE d.ParentDepartmentId IS NULL
                UNION ALL
                SELECT c.DepartmentId, c.Name, t.Depth + 1
                FROM [{{schema}}].[ShopDepartments] AS c
                JOIN DepartmentTree AS t ON c.ParentDepartmentId = t.DepartmentId)
            SELECT t.DepartmentId AS DepartmentId, t.Name AS Name, t.Depth AS Depth
            FROM DepartmentTree AS t
            WHERE t.Depth >= 2
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindRecursiveDescentOfAHierarchy.sql | SqlQuery
```sql
WITH DepartmentTree AS (
    SELECT d.DepartmentId AS DepartmentId, d.Name AS Name, 0 AS Depth
    FROM [{{schema}}].[ShopDepartments] AS d
    WHERE d.ParentDepartmentId IS NULL
    UNION ALL
    SELECT c.DepartmentId, c.Name, t.Depth + 1
    FROM [{{schema}}].[ShopDepartments] AS c
    JOIN DepartmentTree AS t ON c.ParentDepartmentId = t.DepartmentId)
SELECT t.DepartmentId AS DepartmentId, t.Name AS Name, t.Depth AS Depth
FROM DepartmentTree AS t
WHERE t.Depth >= 2
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input contains only one query statement, findRecursiveDescentOfAHierarchy in FindRecursiveDescentOfAHierarchyMapper.xml. The ShopMapper.xml file holds only resultMaps, which are translated into the entity mappings; it yields no query files.",
    "The recursive CTE cannot be expressed in JPQL/HQL, so the query is written as native SQL with em.createNativeQuery. Its Java file returns jakarta.persistence.Query, and its SQL is in the SqlQuery file FindRecursiveDescentOfAHierarchy.sql. No JpqlQuery file is produced for it, because there is no JPQL text.",
    "The native query returns each row as Object[] in the order DepartmentId, Name, Depth, as the select clause lists them.",
    "The SQL text is the same in the .java and .sql files. The schema placeholder is written as [{{schema}}] with brackets; the input's {{schema}}.ShopDepartments form was bracketed for safety with names that may need quoting.",
    "Composite primary keys (ShopOrders, ShopOrderLines, ShopOrderLineAllocations) are mapped with @IdClass. Each key class is a public static nested class in the entity's own file, so no extra top-level files are created.",
    "Foreign keys are not mapped as JPA associations. CustomerId, ProductId, ParentDepartmentId, FromProductId and ToProductId stay plain scalar columns, so each entity maps exactly its own table's columns and no extra joins or lazy loads occur.",
    "Entity names default to the simple class names, and each table is given explicitly with the schema {{schema}}.",
    "ShopCustomer.CustomerId uses IDENTITY generation, as the table's IDENTITY(1,1) column requires. All other keys are assigned by the caller and have no generation strategy.",
    "NVARCHAR columns are mapped with @JdbcTypeCode(SqlTypes.NVARCHAR) so that Hibernate binds them as Unicode. Sku, the VARCHAR(32) column, uses the default mapping.",
    "Decimal columns use precision 18 and scale 4. Boolean fields map to BIT and LocalDateTime to DATETIME2 through Hibernate's default mappings.",
    "Boolean getters follow the is-prefix convention (isIsCancelled, isIsDiscontinued). Hibernate uses field access because @Id is on the fields, so the getter names do not affect mapping.",
    "Length, nullable and precision attributes are informational only, since the translation creates no DDL and the schema is not validated.",
    "No persistence.xml, configuration, connection string or transaction handling is provided, as the rules require."
  ]
}
```