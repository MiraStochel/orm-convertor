FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "ShopCustomers", schema = "{{schema}}")
public class ShopCustomer {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "CustomerId", nullable = false)
    private Integer CustomerId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Nationalized
    @Column(name = "Notes", nullable = true, length = 400)
    private String Notes;

    public ShopCustomer() {
    }

    public Integer getCustomerId() {
        return this.CustomerId;
    }

    public void setCustomerId(Integer value) {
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

    public void setCompanyId(Integer value) {
        this.CompanyId = value;
    }

    public Integer getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(Integer value) {
        this.OrderId = value;
    }

    public Integer getCustomerId() {
        return this.CustomerId;
    }

    public void setCustomerId(Integer value) {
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

    public static class Key implements Serializable {

        private static final long serialVersionUID = 1L;

        private Integer CompanyId;
        private Integer OrderId;

        public Key() {
        }

        public Key(Integer companyId, Integer orderId) {
            this.CompanyId = companyId;
            this.OrderId = orderId;
        }

        public Integer getCompanyId() {
            return this.CompanyId;
        }

        public void setCompanyId(Integer value) {
            this.CompanyId = value;
        }

        public Integer getOrderId() {
            return this.OrderId;
        }

        public void setOrderId(Integer value) {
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "ShopOrderLines", schema = "{{schema}}")
@IdClass(ShopOrderLine.Key.class)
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

    @Nationalized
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

    public void setCompanyId(Integer value) {
        this.CompanyId = value;
    }

    public Integer getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(Integer value) {
        this.OrderId = value;
    }

    public Integer getLineNumber() {
        return this.LineNumber;
    }

    public void setLineNumber(Integer value) {
        this.LineNumber = value;
    }

    public Integer getProductId() {
        return this.ProductId;
    }

    public void setProductId(Integer value) {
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

    public static class Key implements Serializable {

        private static final long serialVersionUID = 1L;

        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;

        public Key() {
        }

        public Key(Integer companyId, Integer orderId, Integer lineNumber) {
            this.CompanyId = companyId;
            this.OrderId = orderId;
            this.LineNumber = lineNumber;
        }

        public Integer getCompanyId() {
            return this.CompanyId;
        }

        public void setCompanyId(Integer value) {
            this.CompanyId = value;
        }

        public Integer getOrderId() {
            return this.OrderId;
        }

        public void setOrderId(Integer value) {
            this.OrderId = value;
        }

        public Integer getLineNumber() {
            return this.LineNumber;
        }

        public void setLineNumber(Integer value) {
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
@IdClass(ShopOrderLineAllocation.Key.class)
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

    @Nationalized
    @Column(name = "Notes", nullable = true, length = 400)
    private String Notes;

    public ShopOrderLineAllocation() {
    }

    public Integer getCompanyId() {
        return this.CompanyId;
    }

    public void setCompanyId(Integer value) {
        this.CompanyId = value;
    }

    public Integer getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(Integer value) {
        this.OrderId = value;
    }

    public Integer getLineNumber() {
        return this.LineNumber;
    }

    public void setLineNumber(Integer value) {
        this.LineNumber = value;
    }

    public Integer getAllocationId() {
        return this.AllocationId;
    }

    public void setAllocationId(Integer value) {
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

    public static class Key implements Serializable {

        private static final long serialVersionUID = 1L;

        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;
        private Integer AllocationId;

        public Key() {
        }

        public Key(Integer companyId, Integer orderId, Integer lineNumber, Integer allocationId) {
            this.CompanyId = companyId;
            this.OrderId = orderId;
            this.LineNumber = lineNumber;
            this.AllocationId = allocationId;
        }

        public Integer getCompanyId() {
            return this.CompanyId;
        }

        public void setCompanyId(Integer value) {
            this.CompanyId = value;
        }

        public Integer getOrderId() {
            return this.OrderId;
        }

        public void setOrderId(Integer value) {
            this.OrderId = value;
        }

        public Integer getLineNumber() {
            return this.LineNumber;
        }

        public void setLineNumber(Integer value) {
            this.LineNumber = value;
        }

        public Integer getAllocationId() {
            return this.AllocationId;
        }

        public void setAllocationId(Integer value) {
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {

    @Id
    @Column(name = "ProductId", nullable = false)
    private Integer ProductId;

    @Nationalized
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

    public void setProductId(Integer value) {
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
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "ShopDepartments", schema = "{{schema}}")
public class ShopDepartment {

    @Id
    @Column(name = "DepartmentId", nullable = false)
    private Integer DepartmentId;

    @Column(name = "ParentDepartmentId", nullable = true)
    private Integer ParentDepartmentId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    public ShopDepartment() {
    }

    public Integer getDepartmentId() {
        return this.DepartmentId;
    }

    public void setDepartmentId(Integer value) {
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

    public ShopProductLink() {
    }

    public Integer getLinkId() {
        return this.LinkId;
    }

    public void setLinkId(Integer value) {
        this.LinkId = value;
    }

    public Integer getFromProductId() {
        return this.FromProductId;
    }

    public void setFromProductId(Integer value) {
        this.FromProductId = value;
    }

    public Integer getToProductId() {
        return this.ToProductId;
    }

    public void setToProductId(Integer value) {
        this.ToProductId = value;
    }
}
```

FILE: FindResult.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindResult {

    public static TypedQuery<ShopOrderLine> findResult(EntityManager em, int skip, int take) {
        String jpql = "select ol from ShopOrderLine ol order by ol.LineNumber asc offset :skip rows fetch next :take rows only";
        TypedQuery<ShopOrderLine> query = em.createQuery(jpql, ShopOrderLine.class);
        query.setParameter("skip", Integer.valueOf(skip));
        query.setParameter("take", Integer.valueOf(take));
        return query;
    }
}
```

FILE: FindResult.jpql | JpqlQuery
```
select ol from ShopOrderLine ol order by ol.LineNumber asc offset :skip rows fetch next :take rows only
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a note holding the user's account email address; it was ignored and is not used anywhere in the translation.",
    "The interface's system prompt supplied an environment description (working directory, platform, shell, OS version, current date, model name); it was ignored except for naming the model in this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of Hibernate ORM 7 and Jakarta Persistence only.",
    "The source orders by LineNumber alone, which is not unique in ShopOrderLines, so the order of rows with equal LineNumber (and which of them fall inside the page) is not defined by the source query. No tie-breaker was added, because that would change the query; the translation keeps the same ORDER BY and the same parameterised OFFSET/FETCH form, so SQL Server should choose the same plan and return the same rows as the source, but this is not guaranteed by SQL semantics.",
    "Paging is written in the query text with Hibernate's HQL offset/fetch clauses ('offset :skip rows fetch next :take rows only'), an HQL extension of JPQL accepted by em.createQuery under Hibernate's default (non-strict) JPA compliance. The parameters keep the source names skip and take and are bound as Integer.",
    "As in the source, skip must be >= 0 and take must be > 0; other values make SQL Server reject the statement in both versions.",
    "The query file and class are named FindResult (FindResult.java, FindResult.jpql) and the static method is named findResult, after the source query id.",
    "Entities use field access (annotations on fields) and keep the capitalised property names of the input (CompanyId, LineNumber, ...), so those are the attribute names in JPQL. Getters and setters are named getX/setX; boolean properties use getIsCancelled/getIsDiscontinued.",
    "Composite primary keys are mapped with @IdClass, using a public static nested class Key inside each entity (ShopOrder.Key, ShopOrderLine.Key, ShopOrderLineAllocation.Key), so that there is still one file per entity.",
    "The input models foreign keys as plain Integer columns, so no associations (@ManyToOne/@OneToMany) were introduced.",
    "ShopCustomer.CustomerId is mapped with GenerationType.IDENTITY because the column is IDENTITY(1,1); all other keys are assigned.",
    "NVARCHAR columns are annotated with Hibernate's @Nationalized; the VARCHAR column Sku is left as a plain String. Lengths, precision, scale and nullability in @Column are informational only, since no schema generation or validation takes place.",
    "Every @Table carries schema = \"{{schema}}\" literally, to be replaced before compilation as the task states.",
    "MyBatis mapper XML files (ShopMapper.xml, FindResultMapper.xml) have no separate counterpart file: their result maps are expressed by the entity annotations and the select statement by FindResult.java / FindResult.jpql."
  ]
}
```