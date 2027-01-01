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
    private int CustomerId;

    @Column(nullable = false)
    private String Name;

    private String Notes;

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int customerId) {
        this.CustomerId = customerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String notes) {
        this.Notes = notes;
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
@IdClass(ShopOrder.Key.class)
public class ShopOrder {

    @Id
    private int CompanyId;

    @Id
    private int OrderId;

    private int CustomerId;

    @Column(nullable = false)
    private LocalDateTime PlacedAt;

    private boolean IsCancelled;

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int companyId) {
        this.CompanyId = companyId;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int orderId) {
        this.OrderId = orderId;
    }

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int customerId) {
        this.CustomerId = customerId;
    }

    public LocalDateTime getPlacedAt() {
        return PlacedAt;
    }

    public void setPlacedAt(LocalDateTime placedAt) {
        this.PlacedAt = placedAt;
    }

    public boolean getIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean isCancelled) {
        this.IsCancelled = isCancelled;
    }

    public static class Key implements Serializable {

        private int CompanyId;
        private int OrderId;

        public Key() {
        }

        public Key(int companyId, int orderId) {
            this.CompanyId = companyId;
            this.OrderId = orderId;
        }

        public int getCompanyId() {
            return CompanyId;
        }

        public void setCompanyId(int companyId) {
            this.CompanyId = companyId;
        }

        public int getOrderId() {
            return OrderId;
        }

        public void setOrderId(int orderId) {
            this.OrderId = orderId;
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

import jakarta.persistence.Column;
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

    @Column(nullable = false)
    private String Description;

    private int Quantity;

    @Column(nullable = false, precision = 18, scale = 2)
    private BigDecimal UnitPrice;

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int companyId) {
        this.CompanyId = companyId;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int orderId) {
        this.OrderId = orderId;
    }

    public int getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(int lineNumber) {
        this.LineNumber = lineNumber;
    }

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int productId) {
        this.ProductId = productId;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String description) {
        this.Description = description;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int quantity) {
        this.Quantity = quantity;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.UnitPrice = unitPrice;
    }

    public static class Key implements Serializable {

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
            return CompanyId;
        }

        public void setCompanyId(int companyId) {
            this.CompanyId = companyId;
        }

        public int getOrderId() {
            return OrderId;
        }

        public void setOrderId(int orderId) {
            this.OrderId = orderId;
        }

        public int getLineNumber() {
            return LineNumber;
        }

        public void setLineNumber(int lineNumber) {
            this.LineNumber = lineNumber;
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

import jakarta.persistence.Column;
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

    @Column(nullable = true)
    private String Notes;

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int companyId) {
        this.CompanyId = companyId;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int orderId) {
        this.OrderId = orderId;
    }

    public int getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(int lineNumber) {
        this.LineNumber = lineNumber;
    }

    public int getAllocationId() {
        return AllocationId;
    }

    public void setAllocationId(int allocationId) {
        this.AllocationId = allocationId;
    }

    public int getAllocatedQuantity() {
        return AllocatedQuantity;
    }

    public void setAllocatedQuantity(int allocatedQuantity) {
        this.AllocatedQuantity = allocatedQuantity;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String notes) {
        this.Notes = notes;
    }

    public static class Key implements Serializable {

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
            return CompanyId;
        }

        public void setCompanyId(int companyId) {
            this.CompanyId = companyId;
        }

        public int getOrderId() {
            return OrderId;
        }

        public void setOrderId(int orderId) {
            this.OrderId = orderId;
        }

        public int getLineNumber() {
            return LineNumber;
        }

        public void setLineNumber(int lineNumber) {
            this.LineNumber = lineNumber;
        }

        public int getAllocationId() {
            return AllocationId;
        }

        public void setAllocationId(int allocationId) {
            this.AllocationId = allocationId;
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int ProductId;

    @Column(nullable = false)
    private String ProductName;

    @Column(nullable = false)
    private String Sku;

    @Column(nullable = false, precision = 18, scale = 2)
    private BigDecimal UnitPrice;

    private boolean IsDiscontinued;

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int productId) {
        this.ProductId = productId;
    }

    public String getProductName() {
        return ProductName;
    }

    public void setProductName(String productName) {
        this.ProductName = productName;
    }

    public String getSku() {
        return Sku;
    }

    public void setSku(String sku) {
        this.Sku = sku;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.UnitPrice = unitPrice;
    }

    public boolean getIsDiscontinued() {
        return IsDiscontinued;
    }

    public void setIsDiscontinued(boolean isDiscontinued) {
        this.IsDiscontinued = isDiscontinued;
    }
}
```

FILE: ShopDepartment.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopDepartments", schema = "{{schema}}")
public class ShopDepartment {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int DepartmentId;

    @Column(nullable = true)
    private Integer ParentDepartmentId;

    @Column(nullable = false)
    private String Name;

    public int getDepartmentId() {
        return DepartmentId;
    }

    public void setDepartmentId(int departmentId) {
        this.DepartmentId = departmentId;
    }

    public Integer getParentDepartmentId() {
        return ParentDepartmentId;
    }

    public void setParentDepartmentId(Integer parentDepartmentId) {
        this.ParentDepartmentId = parentDepartmentId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }
}
```

FILE: ShopProductLink.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopProductLinks", schema = "{{schema}}")
public class ShopProductLink {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int LinkId;

    private int FromProductId;

    private int ToProductId;

    public int getLinkId() {
        return LinkId;
    }

    public void setLinkId(int linkId) {
        this.LinkId = linkId;
    }

    public int getFromProductId() {
        return FromProductId;
    }

    public void setFromProductId(int fromProductId) {
        this.FromProductId = fromProductId;
    }

    public int getToProductId() {
        return ToProductId;
    }

    public void setToProductId(int toProductId) {
        this.ToProductId = toProductId;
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
        String jpql = "SELECT ol FROM ShopOrderLine ol WHERE ol.UnitPrice > (SELECT AVG(p.UnitPrice) FROM ShopProduct p WHERE p.UnitPrice > 1)";
        return em.createQuery(jpql, ShopOrderLine.class);
    }
}
```

FILE: findResult.jpql | JpqlQuery
```
SELECT ol FROM ShopOrderLine ol WHERE ol.UnitPrice > (SELECT AVG(p.UnitPrice) FROM ShopProduct p WHERE p.UnitPrice > 1)
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Composite keys are mapped with @IdClass; each id class is a public static nested class named Key inside its entity file, so no extra files are needed. Key classes implement Serializable, provide getters, setters, equals and hashCode.",
    "Entity field names are the C# property names (for example CompanyId), so JPQL attribute names and default column names match the input. Getters and setters use the C# names with a Java get/set prefix.",
    "Default implicit and physical naming strategies map each field to a column with the same name; table names are ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments and ShopProductLinks in the schema {{schema}}.",
    "Single-column integer keys (ShopCustomer, ShopProduct, ShopDepartment, ShopProductLink) carry @GeneratedValue(IDENTITY), matching the EF Core convention. This only affects inserts, which the translation does not run.",
    "DateTime maps to java.time.LocalDateTime, decimal to java.math.BigDecimal with precision 18 and scale 2 (EF Core default), int? to Integer, and string? to a nullable String. Non-nullable reference properties are marked nullable = false. Column types are left to the dialect defaults, since no schema is generated or validated.",
    "The query is a JPQL subquery: ShopOrderLine rows whose UnitPrice is greater than the SQL AVG of ShopProduct.UnitPrice over products with UnitPrice greater than 1. The averaging is done by SQL Server in both versions, so the result scale and truncation are the same.",
    "If no product has UnitPrice greater than 1, SQL AVG is NULL and the comparison yields no rows. EF Core may behave differently for a non-nullable decimal average on an empty set (it may throw instead); this was not verified and the translation follows the SQL semantics.",
    "The query class is FindResult with method findResult(EntityManager em); the JPQL is also inlined as a Java string constant, identical to findResult.jpql. The file name findResult.jpql follows the method name, as the form requires MethodName.jpql.",
    "The source query has no parameters, so the query method takes only the entity manager.",
    "Entity names default to the class names, so the JPQL uses ShopOrderLine and ShopProduct.",
    "The input's Shop.cs file contains no native SQL, so no SqlQuery file is produced."
  ]
}
```