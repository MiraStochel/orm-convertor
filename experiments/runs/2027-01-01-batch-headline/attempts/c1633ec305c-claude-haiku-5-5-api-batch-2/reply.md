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
    private Boolean IsDiscontinued;

    public int getProductId() { return ProductId; }
    public void setProductId(int ProductId) { this.ProductId = ProductId; }

    public String getProductName() { return ProductName; }
    public void setProductName(String ProductName) { this.ProductName = ProductName; }

    public String getSku() { return Sku; }
    public void setSku(String Sku) { this.Sku = Sku; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal UnitPrice) { this.UnitPrice = UnitPrice; }

    public Boolean getIsDiscontinued() { return IsDiscontinued; }
    public void setIsDiscontinued(Boolean IsDiscontinued) { this.IsDiscontinued = IsDiscontinued; }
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
@IdClass(ShopOrder.ShopOrderKey.class)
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
    private Boolean IsCancelled;

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int CustomerId) { this.CustomerId = CustomerId; }

    public LocalDateTime getPlacedAt() { return PlacedAt; }
    public void setPlacedAt(LocalDateTime PlacedAt) { this.PlacedAt = PlacedAt; }

    public Boolean getIsCancelled() { return IsCancelled; }
    public void setIsCancelled(Boolean IsCancelled) { this.IsCancelled = IsCancelled; }

    public static class ShopOrderKey implements Serializable {
        private static final long serialVersionUID = 1L;

        private int CompanyId;
        private int OrderId;

        public ShopOrderKey() {
        }

        public int getCompanyId() { return CompanyId; }
        public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

        public int getOrderId() { return OrderId; }
        public void setOrderId(int OrderId) { this.OrderId = OrderId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof ShopOrderKey)) {
                return false;
            }
            ShopOrderKey other = (ShopOrderKey) o;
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
@IdClass(ShopOrderLine.ShopOrderLineKey.class)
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

    public static class ShopOrderLineKey implements Serializable {
        private static final long serialVersionUID = 1L;

        private int CompanyId;
        private int OrderId;
        private int LineNumber;

        public ShopOrderLineKey() {
        }

        public int getCompanyId() { return CompanyId; }
        public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

        public int getOrderId() { return OrderId; }
        public void setOrderId(int OrderId) { this.OrderId = OrderId; }

        public int getLineNumber() { return LineNumber; }
        public void setLineNumber(int LineNumber) { this.LineNumber = LineNumber; }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof ShopOrderLineKey)) {
                return false;
            }
            ShopOrderLineKey other = (ShopOrderLineKey) o;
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
@IdClass(ShopOrderLineAllocation.ShopOrderLineAllocationKey.class)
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

    public static class ShopOrderLineAllocationKey implements Serializable {
        private static final long serialVersionUID = 1L;

        private int CompanyId;
        private int OrderId;
        private int LineNumber;
        private int AllocationId;

        public ShopOrderLineAllocationKey() {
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
            if (this == o) {
                return true;
            }
            if (!(o instanceof ShopOrderLineAllocationKey)) {
                return false;
            }
            ShopOrderLineAllocationKey other = (ShopOrderLineAllocationKey) o;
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

FILE: FindResult.java | JavaQuery
```java
package Shop;

import java.util.List;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindResult {

    public static Query findResult(EntityManager em, List<Integer> ids) {
        String jpql = "SELECT o.CompanyId, o.OrderId, COUNT(ol) FROM ShopOrder o, ShopOrderLine ol "
                + "WHERE ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId "
                + "AND ol.ProductId IN :ids "
                + "GROUP BY o.CompanyId, o.OrderId";
        Query query = em.createQuery(jpql);
        query.setParameter("ids", ids);
        return query;
    }
}
```

FILE: findResult.jpql | JpqlQuery
```
SELECT o.CompanyId, o.OrderId, COUNT(ol) FROM ShopOrder o, ShopOrderLine ol WHERE ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId AND ol.ProductId IN :ids GROUP BY o.CompanyId, o.OrderId
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is mapped with @Table(name, schema=\"{{schema}}\"); the placeholder is left as written.",
    "Java field names keep the C# property names (CompanyId, OrderId, ...), with getters and setters named by bean convention, e.g. getIsCancelled() for the Boolean field IsCancelled.",
    "Types: int -> int for NOT NULL columns, nullable int -> Integer, string -> String, decimal(18,4) -> BigDecimal with precision 18 and scale 4, bool -> Boolean (BIT), DateTime (DATETIME2(3)) -> LocalDateTime.",
    "Composite keys use @IdClass with a nested public static key class inside the entity file, so that each entity stays in one file. The nested key classes are not annotated and are not listed as entities.",
    "ShopCustomers.CustomerId is IDENTITY and is mapped with GenerationType.IDENTITY. The other primary keys are not generated, because their tables have no identity column, although the C# [Key] convention would suggest otherwise.",
    "The C# model has no navigation properties, so no relationships are mapped. Foreign-key columns such as ShopOrders.CustomerId, ShopOrderLines.ProductId and ShopDepartments.ParentDepartmentId stay plain columns.",
    "findResult is translated as a JPQL query with a comma join between ShopOrder and ShopOrderLine, filtered by ProductId IN :ids and grouped by CompanyId and OrderId. Counting the filtered lines per order reproduces the inner join of the grouped count in the source. The query returns Query, and each row is an Object[] of CompanyId, OrderId and the count.",
    "JPA COUNT returns Long, while the C# Count() returns int. The values are equal, but the Java type of the third column is Long.",
    "JPQL select items have no alias, because JPQL has no column alias for projections. The field order of the select clause supplies the names CompanyId, OrderId and Lines positionally.",
    "An empty ids list gives IN with an empty collection, which yields no rows, matching the C# Contains on an empty list.",
    "The JPQL text is embedded as a string literal in FindResult.java and also written in findResult.jpql, and the two are identical apart from the line structure.",
    "No native SQL is used, so no SqlQuery file is written.",
    "String lengths in @Column follow the NVARCHAR and VARCHAR sizes of the DDL. Nullable columns are marked nullable=true."
  ]
}
```