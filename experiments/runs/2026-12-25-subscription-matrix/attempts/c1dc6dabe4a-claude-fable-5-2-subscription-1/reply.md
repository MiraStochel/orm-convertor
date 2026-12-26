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
@Access(AccessType.FIELD)
@Table(name = "ShopCustomers", schema = "{{schema}}")
public class ShopCustomer {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "CustomerId", nullable = false)
    private Integer CustomerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Notes", nullable = true, length = 400)
    private String Notes;

    public ShopCustomer() {
    }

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
@Access(AccessType.FIELD)
@IdClass(ShopOrder.ShopOrderId.class)
@Table(name = "ShopOrders", schema = "{{schema}}")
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

    public ShopOrder() {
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

    public boolean getIsCancelled() {
        return this.IsCancelled;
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
        public boolean equals(Object other) {
            if (this == other) {
                return true;
            }
            if (!(other instanceof ShopOrderId)) {
                return false;
            }
            ShopOrderId that = (ShopOrderId) other;
            return Objects.equals(this.CompanyId, that.CompanyId)
                    && Objects.equals(this.OrderId, that.OrderId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(this.CompanyId, this.OrderId);
        }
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
@Access(AccessType.FIELD)
@IdClass(ShopOrderLine.ShopOrderLineId.class)
@Table(name = "ShopOrderLines", schema = "{{schema}}")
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

    public ShopOrderLine() {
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
        public boolean equals(Object other) {
            if (this == other) {
                return true;
            }
            if (!(other instanceof ShopOrderLineId)) {
                return false;
            }
            ShopOrderLineId that = (ShopOrderLineId) other;
            return Objects.equals(this.CompanyId, that.CompanyId)
                    && Objects.equals(this.OrderId, that.OrderId)
                    && Objects.equals(this.LineNumber, that.LineNumber);
        }

        @Override
        public int hashCode() {
            return Objects.hash(this.CompanyId, this.OrderId, this.LineNumber);
        }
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
@Access(AccessType.FIELD)
@IdClass(ShopOrderLineAllocation.ShopOrderLineAllocationId.class)
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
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

    @Column(name = "Notes", nullable = true, length = 400)
    private String Notes;

    public ShopOrderLineAllocation() {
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

    public static class ShopOrderLineAllocationId implements Serializable {
        private static final long serialVersionUID = 1L;

        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;
        private Integer AllocationId;

        public ShopOrderLineAllocationId() {
        }

        public ShopOrderLineAllocationId(Integer CompanyId, Integer OrderId, Integer LineNumber, Integer AllocationId) {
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
        public boolean equals(Object other) {
            if (this == other) {
                return true;
            }
            if (!(other instanceof ShopOrderLineAllocationId)) {
                return false;
            }
            ShopOrderLineAllocationId that = (ShopOrderLineAllocationId) other;
            return Objects.equals(this.CompanyId, that.CompanyId)
                    && Objects.equals(this.OrderId, that.OrderId)
                    && Objects.equals(this.LineNumber, that.LineNumber)
                    && Objects.equals(this.AllocationId, that.AllocationId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(this.CompanyId, this.OrderId, this.LineNumber, this.AllocationId);
        }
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
@Access(AccessType.FIELD)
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

    public ShopProduct() {
    }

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

    public boolean getIsDiscontinued() {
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Access(AccessType.FIELD)
@Table(name = "ShopDepartments", schema = "{{schema}}")
public class ShopDepartment {
    @Id
    @Column(name = "DepartmentId", nullable = false)
    private Integer DepartmentId;

    @Column(name = "ParentDepartmentId", nullable = true)
    private Integer ParentDepartmentId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    public ShopDepartment() {
    }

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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Access(AccessType.FIELD)
@Table(name = "ShopProductLinks", schema = "{{schema}}")
public class ShopProductLink {
    @Id
    @Column(name = "LinkId", nullable = false)
    private Integer LinkId;

    @Column(name = "FromProductId", nullable = false)
    private Integer FromProductId;

    @Column(name = "ToProductId", nullable = false)
    private Integer ToProductId;

    public ShopProductLink() {
    }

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
import jakarta.persistence.TypedQuery;

public class FindResult {
    public static TypedQuery<ShopCustomer> findResult(EntityManager em) {
        String jpql = "SELECT c FROM ShopCustomer c WHERE COALESCE(c.Notes, 'none') = 'none'";
        return em.createQuery(jpql, ShopCustomer.class);
    }
}
```

FILE: FindResult.jpql | JpqlQuery
```
SELECT c FROM ShopCustomer c WHERE COALESCE(c.Notes, 'none') = 'none'
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached the user's email address as account context; it was ignored and is not used anywhere in the answer.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date); it was ignored."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from the message and from prior knowledge only.",
    "ShopMapper.xml holds only result maps, so it is translated into the jakarta.persistence annotations of the seven entity classes and has no file of its own. FindResultMapper.xml is translated into FindResult.java and FindResult.jpql.",
    "The query file and its class are named FindResult (the method name in Pascal case); the static method keeps the source name findResult.",
    "Entities use field access with the field names of the input (CustomerId, Name, Notes, ...), so the JPQL attribute names keep that exact spelling. Getters and setters are getX/setX; the boolean fields IsCancelled and IsDiscontinued use getIsCancelled and getIsDiscontinued.",
    "Every @Column carries the explicit column name from the DDL, so nothing depends on EclipseLink's default upper-casing of column names.",
    "The composite primary keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation use @IdClass with a public static nested class (ShopOrderId, ShopOrderLineId, ShopOrderLineAllocationId) inside the entity file, which keeps one public top-level class per file and adds no file beyond those of the input.",
    "ShopCustomer.CustomerId is marked @GeneratedValue(strategy = IDENTITY) to mirror the IDENTITY column; this has no effect on reads.",
    "No relationships are mapped: the input classes hold foreign keys as plain scalar properties, and the translation keeps them so.",
    "The JPQL keeps COALESCE(c.Notes, 'none') = 'none'. EclipseLink may send the literal 'none' as a bound nvarchar parameter instead of an inline varchar literal; the comparison still runs under the column's collation SQL_Latin1_General_CP1_CI_AS (case-insensitive, trailing spaces ignored), so the same rows are returned as from the source query.",
    "SELECT * with resultType ShopCustomer in MyBatis auto-maps the columns CustomerId, Name and Notes to the properties of the same name; the entity query SELECT c returns the same three values per row.",
    "The schema placeholder {{schema}} is written unquoted in @Table(schema = ...), as the input SQL writes it unquoted."
  ]
}
```