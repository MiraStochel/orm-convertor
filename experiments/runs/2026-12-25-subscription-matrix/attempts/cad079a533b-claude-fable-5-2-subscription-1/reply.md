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
    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "Name", nullable = false)
    private String Name;

    @Column(name = "Notes")
    private String Notes;

    public ShopCustomer() {
    }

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
@IdClass(ShopOrder.CustomerOrderId.class)
public class ShopOrder {
    @Id
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId")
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

    public boolean getIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean IsCancelled) {
        this.IsCancelled = IsCancelled;
    }

    public static class CustomerOrderId implements Serializable {
        private static final long serialVersionUID = 1L;

        private Integer CompanyId;
        private Integer OrderId;

        public CustomerOrderId() {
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
        public boolean equals(Object obj) {
            return obj instanceof CustomerOrderId other
                && Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(OrderId, other.OrderId);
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
@IdClass(ShopOrderLine.OrderLineId.class)
public class ShopOrderLine {
    @Id
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @Id
    @Column(name = "LineNumber")
    private Integer LineNumber;

    @Column(name = "ProductId", nullable = false)
    private Integer ProductId;

    @Column(name = "Description", nullable = false)
    private String Description;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @Column(name = "UnitPrice", nullable = false)
    private BigDecimal UnitPrice;

    public ShopOrderLine() {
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

    public static class OrderLineId implements Serializable {
        private static final long serialVersionUID = 1L;

        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;

        public OrderLineId() {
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
        public boolean equals(Object obj) {
            return obj instanceof OrderLineId other
                && Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(OrderId, other.OrderId)
                && Objects.equals(LineNumber, other.LineNumber);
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
@IdClass(ShopOrderLineAllocation.OrderLineAllocationId.class)
public class ShopOrderLineAllocation {
    @Id
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @Id
    @Column(name = "LineNumber")
    private Integer LineNumber;

    @Id
    @Column(name = "AllocationId")
    private Integer AllocationId;

    @Column(name = "AllocatedQuantity", nullable = false)
    private int AllocatedQuantity;

    @Column(name = "Notes")
    private String Notes;

    public ShopOrderLineAllocation() {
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

    public static class OrderLineAllocationId implements Serializable {
        private static final long serialVersionUID = 1L;

        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;
        private Integer AllocationId;

        public OrderLineAllocationId() {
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
        public boolean equals(Object obj) {
            return obj instanceof OrderLineAllocationId other
                && Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(OrderId, other.OrderId)
                && Objects.equals(LineNumber, other.LineNumber)
                && Objects.equals(AllocationId, other.AllocationId);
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {
    @Id
    @Column(name = "ProductId")
    private Integer ProductId;

    @Column(name = "ProductName", nullable = false)
    private String ProductName;

    @Column(name = "Sku", nullable = false)
    private String Sku;

    @Column(name = "UnitPrice", nullable = false)
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
    private boolean IsDiscontinued;

    public ShopProduct() {
    }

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

    public boolean getIsDiscontinued() {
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopDepartments", schema = "{{schema}}")
public class ShopDepartment {
    @Id
    @Column(name = "DepartmentId")
    private Integer DepartmentId;

    @Column(name = "ParentDepartmentId")
    private Integer ParentDepartmentId;

    @Column(name = "Name", nullable = false)
    private String Name;

    public ShopDepartment() {
    }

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
    @Column(name = "LinkId")
    private Integer LinkId;

    @Column(name = "FromProductId", nullable = false)
    private Integer FromProductId;

    @Column(name = "ToProductId", nullable = false)
    private Integer ToProductId;

    public ShopProductLink() {
    }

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

FILE: FindResult.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindResult {
    private static final String JPQL =
        "select p.ProductName as ProductName, ol.Description as Description "
        + "from ShopProduct p "
        + "left join ShopOrderLine ol on ol.ProductId = p.ProductId and ol.Quantity > 5";

    private FindResult() {
    }

    public static Query findResult(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindResult.jpql | JpqlQuery
```jpql
select p.ProductName as ProductName, ol.Description as Description
from ShopProduct p
left join ShopOrderLine ol on ol.ProductId = p.ProductId and ol.Quantity > 5
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a context note with the user's account email address; it was ignored and not used in the translation.",
    "The interface supplied an environment block (working directory, platform, shell, OS version, current date, model name and knowledge cutoff); only the model name was used, for the report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of Hibernate ORM 7.x behaviour.",
    "The mapping annotations stay on the fields, so Hibernate uses field access and the attribute names are the field names exactly as the input spells them (capitalised, e.g. ProductName, Description, Quantity); the JPQL therefore keeps the input's paths unchanged.",
    "Getters and setters were added for every mapped field as get<Field>/set<Field> (boolean fields included, e.g. getIsCancelled); with field access they do not affect the mapping.",
    "The nested @IdClass types are kept as public static nested classes with the same field names as the entity's @Id fields; getters, setters and a serialVersionUID were added and do not change the mapping.",
    "Hibernate's HQL supports the input's left join to an unrelated entity with an ON condition, so the query text is unchanged and translates to a T-SQL LEFT JOIN whose ON clause carries both predicates; products without a matching line with Quantity > 5 return a null Description, as in EclipseLink.",
    "The query is created with em.createQuery(jpql) without a result type, so each row comes back as an Object[] of (ProductName, Description) in that order.",
    "String attributes are left without @Nationalized or column definitions: no schema is generated or validated, and reading NVARCHAR/VARCHAR columns through the default String mapping returns the same values.",
    "The default physical naming strategy of plain Hibernate (no Spring) leaves the explicit table and column names as written, and the literal {{schema}} in @Table(schema = ...) is replaced before compilation.",
    "No native SQL was needed, so there is no SqlQuery file."
  ]
}
```