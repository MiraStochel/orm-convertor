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

@Entity
@Access(AccessType.FIELD)
@IdClass(ShopOrder.PK.class)
@Table(name = "ShopOrders", schema = "{{schema}}")
public class ShopOrder {

    public static class PK implements Serializable {

        private int CompanyId;
        private int OrderId;

        public PK() {
        }

        public PK(int companyId, int orderId) {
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
        public boolean equals(Object obj) {
            if (this == obj) {
                return true;
            }
            if (!(obj instanceof PK)) {
                return false;
            }
            PK other = (PK) obj;
            return this.CompanyId == other.CompanyId && this.OrderId == other.OrderId;
        }

        @Override
        public int hashCode() {
            return 31 * this.CompanyId + this.OrderId;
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

@Entity
@Access(AccessType.FIELD)
@IdClass(ShopOrderLine.PK.class)
@Table(name = "ShopOrderLines", schema = "{{schema}}")
public class ShopOrderLine {

    public static class PK implements Serializable {

        private int CompanyId;
        private int OrderId;
        private int LineNumber;

        public PK() {
        }

        public PK(int companyId, int orderId, int lineNumber) {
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
        public boolean equals(Object obj) {
            if (this == obj) {
                return true;
            }
            if (!(obj instanceof PK)) {
                return false;
            }
            PK other = (PK) obj;
            return this.CompanyId == other.CompanyId
                    && this.OrderId == other.OrderId
                    && this.LineNumber == other.LineNumber;
        }

        @Override
        public int hashCode() {
            int result = this.CompanyId;
            result = 31 * result + this.OrderId;
            result = 31 * result + this.LineNumber;
            return result;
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

@Entity
@Access(AccessType.FIELD)
@IdClass(ShopOrderLineAllocation.PK.class)
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
public class ShopOrderLineAllocation {

    public static class PK implements Serializable {

        private int CompanyId;
        private int OrderId;
        private int LineNumber;
        private int AllocationId;

        public PK() {
        }

        public PK(int companyId, int orderId, int lineNumber, int allocationId) {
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
        public boolean equals(Object obj) {
            if (this == obj) {
                return true;
            }
            if (!(obj instanceof PK)) {
                return false;
            }
            PK other = (PK) obj;
            return this.CompanyId == other.CompanyId
                    && this.OrderId == other.OrderId
                    && this.LineNumber == other.LineNumber
                    && this.AllocationId == other.AllocationId;
        }

        @Override
        public int hashCode() {
            int result = this.CompanyId;
            result = 31 * result + this.OrderId;
            result = 31 * result + this.LineNumber;
            result = 31 * result + this.AllocationId;
            return result;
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
@Access(AccessType.FIELD)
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
@Access(AccessType.FIELD)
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
import jakarta.persistence.TypedQuery;

public class FindResult {

    public static TypedQuery<ShopProduct> findResult(EntityManager em) {
        String jpql = "SELECT p FROM ShopProduct p WHERE FUNCTION('LEN', p.ProductName) = 6";
        return em.createQuery(jpql, ShopProduct.class);
    }
}
```

FILE: FindResult.jpql | JpqlQuery
```jpql
SELECT p FROM ShopProduct p WHERE FUNCTION('LEN', p.ProductName) = 6
```

REPORT:
```json
{
  "model": "Claude (Fable 5.2, model ID claude-fable-5-2), running as an agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder holding the user's e-mail address; it was ignored and is not used anywhere in the translation.",
    "The interface supplied a system prompt with environment details (working directory, platform, shell, OS version, today's date, model identity) and general safety instructions for handling downloaded files; apart from the model identity reported above, none of it was used for the translation."
  ],
  "assumptions": [
    "NHibernate 5.7.0 on its SQL Server dialects renders the HQL function length(...) as the T-SQL function LEN(...), which does not count trailing spaces. To get the same rows whatever EclipseLink's SQLServer platform emits for the JPQL LENGTH function, the query calls LEN explicitly through JPQL FUNCTION('LEN', ...).",
    "The mapped Java fields keep the PascalCase names of the input (ProductId, ProductName, ...) and the entities use field access, so the JPQL attribute names are spelled as in the source HQL (p.ProductName).",
    "Getters and setters follow the pattern getX/setX for every field, including boolean fields (getIsDiscontinued, getIsCancelled); no isX variant is provided.",
    "The composite keys are mapped with @IdClass, using a public static nested class PK inside each entity (ShopOrder.PK, ShopOrderLine.PK, ShopOrderLineAllocation.PK), so that every file holds one public top-level class named after the file.",
    "NHibernate type DateTime on DATETIME2(3) is mapped to java.time.LocalDateTime, Decimal to java.math.BigDecimal, Boolean to boolean, Int32 to int and the nullable Int32 to Integer; AnsiString (VARCHAR) is mapped to String.",
    "The identity generator of ShopCustomer is mapped to @GeneratedValue(strategy = GenerationType.IDENTITY); the assigned generators are mapped to a plain @Id.",
    "The schema placeholder {{schema}} is written undelimited in @Table(schema = ...), as in the input mapping, on the assumption that the real schema name is a regular identifier.",
    "The JPQL file is named FindResult.jpql after the query (FindResult.hql in the input), with the class FindResult and the static method findResult.",
    "No associations are mapped, because the input maps the foreign-key columns as plain scalar properties.",
    "Nothing was compiled or run; the translation is untested."
  ]
}
```