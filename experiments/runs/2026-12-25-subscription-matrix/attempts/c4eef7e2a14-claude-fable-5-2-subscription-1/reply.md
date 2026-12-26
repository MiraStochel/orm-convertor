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
import org.hibernate.annotations.Nationalized;

@Entity(name = "ShopCustomer")
@Table(name = "ShopCustomers", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class ShopCustomer {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Nationalized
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

@Entity(name = "ShopOrder")
@Table(name = "ShopOrders", schema = "{{schema}}")
@IdClass(ShopOrder.Key.class)
@Access(AccessType.FIELD)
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

    @Access(AccessType.FIELD)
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
import org.hibernate.annotations.Nationalized;

@Entity(name = "ShopOrderLine")
@Table(name = "ShopOrderLines", schema = "{{schema}}")
@IdClass(ShopOrderLine.Key.class)
@Access(AccessType.FIELD)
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

    @Nationalized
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

    @Access(AccessType.FIELD)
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
import org.hibernate.annotations.Nationalized;

@Entity(name = "ShopOrderLineAllocation")
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
@IdClass(ShopOrderLineAllocation.Key.class)
@Access(AccessType.FIELD)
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

    @Nationalized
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

    @Access(AccessType.FIELD)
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
import org.hibernate.annotations.Nationalized;

@Entity(name = "ShopProduct")
@Table(name = "ShopProducts", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class ShopProduct {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int ProductId;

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
import org.hibernate.annotations.Nationalized;

@Entity(name = "ShopDepartment")
@Table(name = "ShopDepartments", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class ShopDepartment {

    @Id
    @Column(name = "DepartmentId", nullable = false)
    private int DepartmentId;

    @Column(name = "ParentDepartmentId", nullable = true)
    private Integer ParentDepartmentId;

    @Nationalized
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

@Entity(name = "ShopProductLink")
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

    public static Query findResult(EntityManager em) {
        String jpql =
                "select ol.Description as Text, o.CustomerId as CustomerId "
                + "from ShopOrderLine ol, ShopOrder o "
                + "where o.CompanyId = ol.CompanyId and o.OrderId = ol.OrderId and o.CustomerId > 0";
        return em.createQuery(jpql);
    }
}
```

FILE: FindResult.jpql | JpqlQuery
```jpql
select ol.Description as Text, o.CustomerId as CustomerId
from ShopOrderLine ol, ShopOrder o
where o.CompanyId = ol.CompanyId and o.OrderId = ol.OrderId and o.CustomerId > 0
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface carrying the user's account e-mail address: ignored, not used in the translation and not repeated here.",
    "Environment information supplied by the interface (working directory, platform, shell, OS version, current date): ignored, not used in the translation.",
    "The model name and identifier supplied by the interface: used only to fill the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.7 and Hibernate ORM 7.4 only.",
    "The entities use field access (annotations on fields, plus an explicit @Access(AccessType.FIELD)), and the Java fields keep the PascalCase names of the C# properties, so the attribute names in JPQL (ol.Description, o.CustomerId, o.CompanyId, ...) are spelled exactly as in the source HQL. Getters and setters are named get<Property>/set<Property>.",
    "Each NHibernate <composite-id> without a class is mapped as several @Id fields with an @IdClass. The id class is a public static nested class 'Key' inside its entity (ShopOrder.Key, ShopOrderLine.Key, ShopOrderLineAllocation.Key), so every file still has one top-level public class and one file per entity. The id classes carry no @Entity or @Embeddable annotation and need not be listed in the persistence unit.",
    "The package is 'Shop', the namespace of the input, spelled with the same capital letter.",
    "Type mapping: Int32 -> int (Integer for the nullable ParentDepartmentId), String on NVARCHAR columns -> String with @Nationalized, AnsiString on the VARCHAR column Sku -> plain String, Decimal -> java.math.BigDecimal with precision 18 and scale 4, DateTime on DATETIME2(3) -> java.time.LocalDateTime, Boolean on BIT -> boolean.",
    "generator class 'identity' -> @GeneratedValue(strategy = GenerationType.IDENTITY); generator class 'assigned' -> a plain @Id without a generator.",
    "The source maps no associations (foreign keys are plain scalar properties), so the translation maps none either; the query keeps the theta-style join in the where clause.",
    "The schema is written literally as {{schema}} in every @Table annotation, as required; the query is JPQL/HQL and contains no table name.",
    "The query returns a projection, so the method returns jakarta.persistence.Query built by em.createQuery(jpql) without a result class; each row is an Object[] of { Text (String), CustomerId (Integer) }. The select aliases 'Text' and 'CustomerId' of the source are kept; Hibernate 7 HQL is assumed to accept them as identification variables after 'as'.",
    "The query file is named after the source file (FindResult.java / FindResult.jpql), the class is 'FindResult' and the static method is 'findResult', as the caller names it.",
    "The query has no parameters, so the method takes only the EntityManager."
  ]
}
```