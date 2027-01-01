FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopCustomers", schema = "{{schema}}")
public class ShopCustomer {

    @Id
    private int CustomerId;
    private String Name;
    private String Notes;

    public ShopCustomer() {
    }

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int value) {
        this.CustomerId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String value) {
        this.Notes = value;
    }
}
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopOrders", schema = "{{schema}}")
@IdClass(ShopOrder.Key.class)
public class ShopOrder {

    @Id
    private int CompanyId;
    @Id
    private int OrderId;
    private int CustomerId;
    private LocalDateTime PlacedAt;
    private boolean IsCancelled;

    public ShopOrder() {
    }

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int value) {
        this.CompanyId = value;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int value) {
        this.OrderId = value;
    }

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int value) {
        this.CustomerId = value;
    }

    public LocalDateTime getPlacedAt() {
        return PlacedAt;
    }

    public void setPlacedAt(LocalDateTime value) {
        this.PlacedAt = value;
    }

    public boolean getIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean value) {
        this.IsCancelled = value;
    }

    public static class Key implements Serializable {

        private static final long serialVersionUID = 1L;

        private int CompanyId;
        private int OrderId;

        public Key() {
        }

        public int getCompanyId() {
            return CompanyId;
        }

        public void setCompanyId(int value) {
            this.CompanyId = value;
        }

        public int getOrderId() {
            return OrderId;
        }

        public void setOrderId(int value) {
            this.OrderId = value;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof Key other)) {
                return false;
            }
            return CompanyId == other.CompanyId && OrderId == other.OrderId;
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
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopOrderLines", schema = "{{schema}}")
@IdClass(ShopOrderLine.Key.class)
public class ShopOrderLine {

    @Id
    private int CompanyId;
    @Id
    private int OrderId;
    @Id
    private int LineNumber;
    private int ProductId;
    private String Description;
    private int Quantity;
    private BigDecimal UnitPrice;

    public ShopOrderLine() {
    }

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int value) {
        this.CompanyId = value;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int value) {
        this.OrderId = value;
    }

    public int getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(int value) {
        this.LineNumber = value;
    }

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int value) {
        this.ProductId = value;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String value) {
        this.Description = value;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int value) {
        this.Quantity = value;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
    }

    public static class Key implements Serializable {

        private static final long serialVersionUID = 1L;

        private int CompanyId;
        private int OrderId;
        private int LineNumber;

        public Key() {
        }

        public int getCompanyId() {
            return CompanyId;
        }

        public void setCompanyId(int value) {
            this.CompanyId = value;
        }

        public int getOrderId() {
            return OrderId;
        }

        public void setOrderId(int value) {
            this.OrderId = value;
        }

        public int getLineNumber() {
            return LineNumber;
        }

        public void setLineNumber(int value) {
            this.LineNumber = value;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof Key other)) {
                return false;
            }
            return CompanyId == other.CompanyId
                    && OrderId == other.OrderId
                    && LineNumber == other.LineNumber;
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
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
@IdClass(ShopOrderLineAllocation.Key.class)
public class ShopOrderLineAllocation {

    @Id
    private int CompanyId;
    @Id
    private int OrderId;
    @Id
    private int LineNumber;
    @Id
    private int AllocationId;
    private int AllocatedQuantity;
    private String Notes;

    public ShopOrderLineAllocation() {
    }

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int value) {
        this.CompanyId = value;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int value) {
        this.OrderId = value;
    }

    public int getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(int value) {
        this.LineNumber = value;
    }

    public int getAllocationId() {
        return AllocationId;
    }

    public void setAllocationId(int value) {
        this.AllocationId = value;
    }

    public int getAllocatedQuantity() {
        return AllocatedQuantity;
    }

    public void setAllocatedQuantity(int value) {
        this.AllocatedQuantity = value;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String value) {
        this.Notes = value;
    }

    public static class Key implements Serializable {

        private static final long serialVersionUID = 1L;

        private int CompanyId;
        private int OrderId;
        private int LineNumber;
        private int AllocationId;

        public Key() {
        }

        public int getCompanyId() {
            return CompanyId;
        }

        public void setCompanyId(int value) {
            this.CompanyId = value;
        }

        public int getOrderId() {
            return OrderId;
        }

        public void setOrderId(int value) {
            this.OrderId = value;
        }

        public int getLineNumber() {
            return LineNumber;
        }

        public void setLineNumber(int value) {
            this.LineNumber = value;
        }

        public int getAllocationId() {
            return AllocationId;
        }

        public void setAllocationId(int value) {
            this.AllocationId = value;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof Key other)) {
                return false;
            }
            return CompanyId == other.CompanyId
                    && OrderId == other.OrderId
                    && LineNumber == other.LineNumber
                    && AllocationId == other.AllocationId;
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
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {

    @Id
    private int ProductId;
    private String ProductName;
    private String Sku;
    private BigDecimal UnitPrice;
    private boolean IsDiscontinued;

    public ShopProduct() {
    }

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int value) {
        this.ProductId = value;
    }

    public String getProductName() {
        return ProductName;
    }

    public void setProductName(String value) {
        this.ProductName = value;
    }

    public String getSku() {
        return Sku;
    }

    public void setSku(String value) {
        this.Sku = value;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
    }

    public boolean getIsDiscontinued() {
        return IsDiscontinued;
    }

    public void setIsDiscontinued(boolean value) {
        this.IsDiscontinued = value;
    }
}
```

FILE: ShopDepartment.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopDepartments", schema = "{{schema}}")
public class ShopDepartment {

    @Id
    private int DepartmentId;
    private Integer ParentDepartmentId;
    private String Name;

    public ShopDepartment() {
    }

    public int getDepartmentId() {
        return DepartmentId;
    }

    public void setDepartmentId(int value) {
        this.DepartmentId = value;
    }

    public Integer getParentDepartmentId() {
        return ParentDepartmentId;
    }

    public void setParentDepartmentId(Integer value) {
        this.ParentDepartmentId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }
}
```

FILE: ShopProductLink.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopProductLinks", schema = "{{schema}}")
public class ShopProductLink {

    @Id
    private int LinkId;
    private int FromProductId;
    private int ToProductId;

    public ShopProductLink() {
    }

    public int getLinkId() {
        return LinkId;
    }

    public void setLinkId(int value) {
        this.LinkId = value;
    }

    public int getFromProductId() {
        return FromProductId;
    }

    public void setFromProductId(int value) {
        this.FromProductId = value;
    }

    public int getToProductId() {
        return ToProductId;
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

    public static TypedQuery<ShopOrderLine> findResult(EntityManager em) {
        return em.createQuery(
                "SELECT ol FROM ShopOrderLine ol WHERE EXISTS (SELECT a FROM ShopOrderLineAllocation a WHERE a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber)",
                ShopOrderLine.class);
    }
}
```

FILE: findResult.jpql | JpqlQuery
```jpql
SELECT ol FROM ShopOrderLine ol WHERE EXISTS (SELECT a FROM ShopOrderLineAllocation a WHERE a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber)
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java field and property names keep the C# spelling (PascalCase), so JPQL attribute names match the input; default EclipseLink column names equal these names, which match the SQL Server column names of the input tables.",
    "Composite keys use @IdClass with a nested public static Key class inside each entity (not a separate top-level file), so each file holds one top-level public class.",
    "The Key classes are Serializable with equals and hashCode; they are not annotated and not listed in the persistence unit, which is built from the @Entity classes.",
    "Type mapping: C# int to int, int? to Integer, string to String, bool to boolean (SQL Server bit), decimal to BigDecimal, DateTime to java.time.LocalDateTime (assumed to be stored as datetime2 or datetime).",
    "No column lengths, precision, nullability or other column definitions are added, because the input gives none and the tables already exist.",
    "findResult is translated as an entity query: the C# Any(...) correlation on CompanyId, OrderId and LineNumber becomes a correlated EXISTS subquery in JPQL; EXISTS yields each ShopOrderLine once, so no DISTINCT is needed.",
    "The JPQL text is kept both inside the Java query method (as a string literal) and in the separate findResult.jpql file; both are identical.",
    "The query class is FindResult in FindResult.java, and its method is findResult(EntityManager em), as the caller expects; the JPQL file is named findResult.jpql after the method.",
    "The schema placeholder {{schema}} is written as the schema of every @Table annotation; no native SQL is used, so no SqlQuery file is needed.",
    "Getters for boolean fields are named getIsCancelled and getIsDiscontinued (not isIsCancelled), to keep the property names of the input; EclipseLink uses field access, so the getter names do not affect mapping.",
    "Only the findResult query is translated; the input contains no other queries."
  ]
}
```