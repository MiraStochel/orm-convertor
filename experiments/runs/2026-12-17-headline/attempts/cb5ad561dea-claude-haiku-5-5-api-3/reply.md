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
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Notes", nullable = true, length = 400)
    private String Notes;

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int CustomerId) { this.CustomerId = CustomerId; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public String getNotes() { return Notes; }
    public void setNotes(String Notes) { this.Notes = Notes; }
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

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int CustomerId) { this.CustomerId = CustomerId; }

    public LocalDateTime getPlacedAt() { return PlacedAt; }
    public void setPlacedAt(LocalDateTime PlacedAt) { this.PlacedAt = PlacedAt; }

    public boolean getIsCancelled() { return IsCancelled; }
    public void setIsCancelled(boolean IsCancelled) { this.IsCancelled = IsCancelled; }

    public static class Key implements Serializable {

        private int CompanyId;
        private int OrderId;

        public Key() { }

        public Key(int CompanyId, int OrderId) {
            this.CompanyId = CompanyId;
            this.OrderId = OrderId;
        }

        public int getCompanyId() { return CompanyId; }
        public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

        public int getOrderId() { return OrderId; }
        public void setOrderId(int OrderId) { this.OrderId = OrderId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Key other)) return false;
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

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int LineNumber) { this.LineNumber = LineNumber; }

    public int getProductId() { return ProductId; }
    public void setProductId(int ProductId) { this.ProductId = ProductId; }

    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }

    public int getQuantity() { return Quantity; }
    public void setQuantity(int Quantity) { this.Quantity = Quantity; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal UnitPrice) { this.UnitPrice = UnitPrice; }

    public static class Key implements Serializable {

        private int CompanyId;
        private int OrderId;
        private int LineNumber;

        public Key() { }

        public Key(int CompanyId, int OrderId, int LineNumber) {
            this.CompanyId = CompanyId;
            this.OrderId = OrderId;
            this.LineNumber = LineNumber;
        }

        public int getCompanyId() { return CompanyId; }
        public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

        public int getOrderId() { return OrderId; }
        public void setOrderId(int OrderId) { this.OrderId = OrderId; }

        public int getLineNumber() { return LineNumber; }
        public void setLineNumber(int LineNumber) { this.LineNumber = LineNumber; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Key other)) return false;
            return CompanyId == other.CompanyId && OrderId == other.OrderId && LineNumber == other.LineNumber;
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

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int LineNumber) { this.LineNumber = LineNumber; }

    public int getAllocationId() { return AllocationId; }
    public void setAllocationId(int AllocationId) { this.AllocationId = AllocationId; }

    public int getAllocatedQuantity() { return AllocatedQuantity; }
    public void setAllocatedQuantity(int AllocatedQuantity) { this.AllocatedQuantity = AllocatedQuantity; }

    public String getNotes() { return Notes; }
    public void setNotes(String Notes) { this.Notes = Notes; }

    public static class Key implements Serializable {

        private int CompanyId;
        private int OrderId;
        private int LineNumber;
        private int AllocationId;

        public Key() { }

        public Key(int CompanyId, int OrderId, int LineNumber, int AllocationId) {
            this.CompanyId = CompanyId;
            this.OrderId = OrderId;
            this.LineNumber = LineNumber;
            this.AllocationId = AllocationId;
        }

        public int getCompanyId() { return CompanyId; }
        public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

        public int getOrderId() { return OrderId; }
        public void setOrderId(int OrderId) { this.OrderId = OrderId; }

        public int getLineNumber() { return LineNumber; }
        public void setLineNumber(int LineNumber) { this.LineNumber = LineNumber; }

        public int getAllocationId() { return AllocationId; }
        public void setAllocationId(int AllocationId) { this.AllocationId = AllocationId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Key other)) return false;
            return CompanyId == other.CompanyId && OrderId == other.OrderId
                    && LineNumber == other.LineNumber && AllocationId == other.AllocationId;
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
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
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

    public int getProductId() { return ProductId; }
    public void setProductId(int ProductId) { this.ProductId = ProductId; }

    public String getProductName() { return ProductName; }
    public void setProductName(String ProductName) { this.ProductName = ProductName; }

    public String getSku() { return Sku; }
    public void setSku(String Sku) { this.Sku = Sku; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal UnitPrice) { this.UnitPrice = UnitPrice; }

    public boolean getIsDiscontinued() { return IsDiscontinued; }
    public void setIsDiscontinued(boolean IsDiscontinued) { this.IsDiscontinued = IsDiscontinued; }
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
    @Column(name = "DepartmentId", nullable = false)
    private int DepartmentId;

    @Column(name = "ParentDepartmentId", nullable = true)
    private Integer ParentDepartmentId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    public int getDepartmentId() { return DepartmentId; }
    public void setDepartmentId(int DepartmentId) { this.DepartmentId = DepartmentId; }

    public Integer getParentDepartmentId() { return ParentDepartmentId; }
    public void setParentDepartmentId(Integer ParentDepartmentId) { this.ParentDepartmentId = ParentDepartmentId; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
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
    private int LinkId;

    @Column(name = "FromProductId", nullable = false)
    private int FromProductId;

    @Column(name = "ToProductId", nullable = false)
    private int ToProductId;

    public int getLinkId() { return LinkId; }
    public void setLinkId(int LinkId) { this.LinkId = LinkId; }

    public int getFromProductId() { return FromProductId; }
    public void setFromProductId(int FromProductId) { this.FromProductId = FromProductId; }

    public int getToProductId() { return ToProductId; }
    public void setToProductId(int ToProductId) { this.ToProductId = ToProductId; }
}
```

FILE: FindRoundingAndSquareRoot.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRoundingAndSquareRoot {

    public static Query findRoundingAndSquareRoot(EntityManager em) {
        String jpql = "SELECT p.ProductId, FUNC('ROUND', p.UnitPrice, 0), FUNC('SQRT', p.UnitPrice) FROM ShopProduct p WHERE FUNC('ROUND', p.UnitPrice, 0) > 50";
        return em.createQuery(jpql);
    }
}
```

FILE: FindRoundingAndSquareRoot.jpql | JpqlQuery
```text
SELECT p.ProductId, FUNC('ROUND', p.UnitPrice, 0), FUNC('SQRT', p.UnitPrice) FROM ShopProduct p WHERE FUNC('ROUND', p.UnitPrice, 0) > 50
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written unchanged in every @Table annotation as schema = \"{{schema}}\".",
    "Foreign keys are not mapped as JPA relationships; the foreign-key columns (CustomerId, ProductId, ParentDepartmentId, FromProductId, ToProductId) are mapped as basic attributes, matching the properties of the input classes.",
    "Composite primary keys use @IdClass with a public static nested class Key inside ShopOrder, ShopOrderLine and ShopOrderLineAllocation, so no extra top-level file is needed.",
    "Type mapping: INT NOT NULL to int, INT NULL to Integer, NVARCHAR/VARCHAR to String, DECIMAL(18,4) to BigDecimal with precision 18 and scale 4, BIT to boolean, DATETIME2(3) to LocalDateTime.",
    "ShopCustomer.CustomerId is IDENTITY and uses GenerationType.IDENTITY; the other tables have no generated keys and their keys are assigned by the caller.",
    "Boolean properties use the getter names getIsCancelled and getIsDiscontinued (the property names kept), with the setter names setIsCancelled and setIsDiscontinued.",
    "Field names equal the input property names (PascalCase), and entity names are the default unqualified class names, so JPQL uses ShopProduct.",
    "The source SQL uses ROUND and SQRT, which JPQL does not provide; they are written as FUNC('ROUND', ...) and FUNC('SQRT', ...), which EclipseLink passes to SQL Server as the functions ROUND and SQRT.",
    "The projection returns the rows as raw Query results (Object[] per row) with ProductId as int, RoundedPrice as BigDecimal (ROUND on DECIMAL) and PriceRoot as Double (SQRT returns float in SQL Server).",
    "The literal 0 and 50 in the FUNC and WHERE clauses are passed through as literals.",
    "No persistence.xml, configuration or connection string is provided, as the task requires.",
    "The C# nullability of non-nullable string properties is mapped as nullable = false, matching the NOT NULL columns of the database."
  ]
}
```