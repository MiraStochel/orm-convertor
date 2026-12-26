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

@Entity(name = "ShopCustomer")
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
@Access(AccessType.FIELD)
@Table(name = "ShopOrders", schema = "{{schema}}")
@IdClass(ShopOrder.PrimaryKey.class)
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

    public static class PrimaryKey implements Serializable {

        private static final long serialVersionUID = 1L;

        private int CompanyId;
        private int OrderId;

        public PrimaryKey() {
        }

        public PrimaryKey(int companyId, int orderId) {
            this.CompanyId = companyId;
            this.OrderId = orderId;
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
        public boolean equals(Object other) {
            if (this == other) {
                return true;
            }
            if (!(other instanceof PrimaryKey)) {
                return false;
            }
            PrimaryKey that = (PrimaryKey) other;
            return CompanyId == that.CompanyId && OrderId == that.OrderId;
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

@Entity(name = "ShopOrderLine")
@Access(AccessType.FIELD)
@Table(name = "ShopOrderLines", schema = "{{schema}}")
@IdClass(ShopOrderLine.PrimaryKey.class)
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

    public static class PrimaryKey implements Serializable {

        private static final long serialVersionUID = 1L;

        private int CompanyId;
        private int OrderId;
        private int LineNumber;

        public PrimaryKey() {
        }

        public PrimaryKey(int companyId, int orderId, int lineNumber) {
            this.CompanyId = companyId;
            this.OrderId = orderId;
            this.LineNumber = lineNumber;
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
        public boolean equals(Object other) {
            if (this == other) {
                return true;
            }
            if (!(other instanceof PrimaryKey)) {
                return false;
            }
            PrimaryKey that = (PrimaryKey) other;
            return CompanyId == that.CompanyId
                    && OrderId == that.OrderId
                    && LineNumber == that.LineNumber;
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity(name = "ShopOrderLineAllocation")
@Access(AccessType.FIELD)
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
@IdClass(ShopOrderLineAllocation.PrimaryKey.class)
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

    public static class PrimaryKey implements Serializable {

        private static final long serialVersionUID = 1L;

        private int CompanyId;
        private int OrderId;
        private int LineNumber;
        private int AllocationId;

        public PrimaryKey() {
        }

        public PrimaryKey(int companyId, int orderId, int lineNumber, int allocationId) {
            this.CompanyId = companyId;
            this.OrderId = orderId;
            this.LineNumber = lineNumber;
            this.AllocationId = allocationId;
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
        public boolean equals(Object other) {
            if (this == other) {
                return true;
            }
            if (!(other instanceof PrimaryKey)) {
                return false;
            }
            PrimaryKey that = (PrimaryKey) other;
            return CompanyId == that.CompanyId
                    && OrderId == that.OrderId
                    && LineNumber == that.LineNumber
                    && AllocationId == that.AllocationId;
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity(name = "ShopProduct")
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "ShopDepartment")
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "ShopProductLink")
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
import jakarta.persistence.Query;

public class FindResult {

    public static Query findResult(EntityManager em) {
        String jpql =
                "SELECT p.ProductName, COUNT(ol.LineNumber) AS Lines "
              + "FROM ShopOrderLine ol, ShopProduct p "
              + "WHERE ol.ProductId = p.ProductId "
              + "GROUP BY p.ProductId, p.ProductName "
              + "ORDER BY Lines DESC, p.ProductId ASC";
        Query query = em.createQuery(jpql);
        query.setMaxResults(3);
        return query;
    }
}
```

FILE: FindResult.jpql | JpqlQuery
```
SELECT p.ProductName, COUNT(ol.LineNumber) AS Lines
FROM ShopOrderLine ol, ShopProduct p
WHERE ol.ProductId = p.ProductId
GROUP BY p.ProductId, p.ProductName
ORDER BY Lines DESC, p.ProductId ASC
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a system reminder containing the user's account e-mail address; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name and ID); it was ignored except for the model name and ID used in this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of EF Core and EclipseLink only.",
    "The entities use field access with Java fields spelled exactly as the C# properties (e.g. ProductId), so the JPQL attribute names equal the source property names; getters and setters are getXxx/setXxx, including getIsCancelled and getIsDiscontinued for the booleans.",
    "Every column name is written explicitly in @Column, so EclipseLink's default upper-casing of column names does not apply.",
    "The composite keys are mapped with @IdClass, and each id class is a public static nested class named PrimaryKey inside its entity, to keep one top-level public class per file.",
    "@GeneratedValue(strategy = IDENTITY) is put only on ShopCustomer.CustomerId, the only IDENTITY column in the given DDL. The other single int keys are mapped as assigned keys, following the existing tables rather than the EF Core convention of value generation on add. This does not affect the query.",
    "Type mapping: DateTime (DATETIME2(3)) to java.time.LocalDateTime, decimal to java.math.BigDecimal, bool to boolean, int to int, int? to Integer.",
    "The LINQ inner join is written as a JPQL theta join (FROM ShopOrderLine ol, ShopProduct p WHERE ol.ProductId = p.ProductId) because the entities have no navigation properties; it returns the same rows as the INNER JOIN.",
    "g.Count() is translated as COUNT(ol.LineNumber); LineNumber is a NOT NULL primary-key column, so this equals COUNT(*) and avoids counting an entity with a composite key.",
    "The Lines value comes back as java.lang.Long, the JPQL type of COUNT, whereas EF Core returns Int32; the caller is assumed to compare numeric values rather than their runtime types.",
    "ORDER BY uses the result variable Lines (count descending) and then p.ProductId ascending, the same total order as the source; p.ProductId is in the GROUP BY but not in the SELECT, which EclipseLink and T-SQL accept.",
    "Take(3) is translated as query.setMaxResults(3) in the Java method, because JPQL has no row-limit clause; FindResult.jpql therefore does not carry the limit.",
    "{{schema}} is written unquoted as the schema attribute of every @Table; the real schema name is assumed to be a regular identifier that needs no delimiters.",
    "The query method is named findResult in the class FindResult, in the package Shop, and returns the Query without running it."
  ]
}
```