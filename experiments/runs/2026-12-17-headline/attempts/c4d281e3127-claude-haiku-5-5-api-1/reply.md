FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopCustomers", schema = "{{schema}}")
public class ShopCustomer {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private Integer CustomerId;

    @Column(name = "Name")
    private String Name;

    @Column(name = "Notes")
    private String Notes;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer customerId) {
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
@IdClass(ShopOrder.ShopOrderKey.class)
public class ShopOrder {

    @Id
    @Column(name = "CompanyId", nullable = false)
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId", nullable = false)
    private Integer OrderId;

    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "PlacedAt")
    private LocalDateTime PlacedAt;

    @Column(name = "IsCancelled", nullable = false)
    private boolean IsCancelled;

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer companyId) {
        this.CompanyId = companyId;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer orderId) {
        this.OrderId = orderId;
    }

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer customerId) {
        this.CustomerId = customerId;
    }

    public LocalDateTime getPlacedAt() {
        return PlacedAt;
    }

    public void setPlacedAt(LocalDateTime placedAt) {
        this.PlacedAt = placedAt;
    }

    public boolean isIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean isCancelled) {
        this.IsCancelled = isCancelled;
    }

    public static class ShopOrderKey implements Serializable {

        private static final long serialVersionUID = 1L;

        private Integer CompanyId;
        private Integer OrderId;

        public ShopOrderKey() {
        }

        public ShopOrderKey(Integer companyId, Integer orderId) {
            this.CompanyId = companyId;
            this.OrderId = orderId;
        }

        public Integer getCompanyId() {
            return CompanyId;
        }

        public void setCompanyId(Integer companyId) {
            this.CompanyId = companyId;
        }

        public Integer getOrderId() {
            return OrderId;
        }

        public void setOrderId(Integer orderId) {
            this.OrderId = orderId;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof ShopOrderKey that)) {
                return false;
            }
            return Objects.equals(CompanyId, that.CompanyId)
                    && Objects.equals(OrderId, that.OrderId);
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
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId", nullable = false)
    private Integer OrderId;

    @Id
    @Column(name = "LineNumber", nullable = false)
    private Integer LineNumber;

    @Column(name = "ProductId")
    private Integer ProductId;

    @Column(name = "Description")
    private String Description;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @Column(name = "UnitPrice")
    private BigDecimal UnitPrice;

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer companyId) {
        this.CompanyId = companyId;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer orderId) {
        this.OrderId = orderId;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer lineNumber) {
        this.LineNumber = lineNumber;
    }

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer productId) {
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

    public static class ShopOrderLineKey implements Serializable {

        private static final long serialVersionUID = 1L;

        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;

        public ShopOrderLineKey() {
        }

        public ShopOrderLineKey(Integer companyId, Integer orderId, Integer lineNumber) {
            this.CompanyId = companyId;
            this.OrderId = orderId;
            this.LineNumber = lineNumber;
        }

        public Integer getCompanyId() {
            return CompanyId;
        }

        public void setCompanyId(Integer companyId) {
            this.CompanyId = companyId;
        }

        public Integer getOrderId() {
            return OrderId;
        }

        public void setOrderId(Integer orderId) {
            this.OrderId = orderId;
        }

        public Integer getLineNumber() {
            return LineNumber;
        }

        public void setLineNumber(Integer lineNumber) {
            this.LineNumber = lineNumber;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof ShopOrderLineKey that)) {
                return false;
            }
            return Objects.equals(CompanyId, that.CompanyId)
                    && Objects.equals(OrderId, that.OrderId)
                    && Objects.equals(LineNumber, that.LineNumber);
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

    @Column(name = "Notes")
    private String Notes;

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer companyId) {
        this.CompanyId = companyId;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer orderId) {
        this.OrderId = orderId;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer lineNumber) {
        this.LineNumber = lineNumber;
    }

    public Integer getAllocationId() {
        return AllocationId;
    }

    public void setAllocationId(Integer allocationId) {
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

    public static class ShopOrderLineAllocationKey implements Serializable {

        private static final long serialVersionUID = 1L;

        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;
        private Integer AllocationId;

        public ShopOrderLineAllocationKey() {
        }

        public ShopOrderLineAllocationKey(Integer companyId, Integer orderId,
                                          Integer lineNumber, Integer allocationId) {
            this.CompanyId = companyId;
            this.OrderId = orderId;
            this.LineNumber = lineNumber;
            this.AllocationId = allocationId;
        }

        public Integer getCompanyId() {
            return CompanyId;
        }

        public void setCompanyId(Integer companyId) {
            this.CompanyId = companyId;
        }

        public Integer getOrderId() {
            return OrderId;
        }

        public void setOrderId(Integer orderId) {
            this.OrderId = orderId;
        }

        public Integer getLineNumber() {
            return LineNumber;
        }

        public void setLineNumber(Integer lineNumber) {
            this.LineNumber = lineNumber;
        }

        public Integer getAllocationId() {
            return AllocationId;
        }

        public void setAllocationId(Integer allocationId) {
            this.AllocationId = allocationId;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof ShopOrderLineAllocationKey that)) {
                return false;
            }
            return Objects.equals(CompanyId, that.CompanyId)
                    && Objects.equals(OrderId, that.OrderId)
                    && Objects.equals(LineNumber, that.LineNumber)
                    && Objects.equals(AllocationId, that.AllocationId);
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
    private Integer ProductId;

    @Column(name = "ProductName")
    private String ProductName;

    @Column(name = "Sku")
    private String Sku;

    @Column(name = "UnitPrice")
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
    private boolean IsDiscontinued;

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer productId) {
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

    public boolean isIsDiscontinued() {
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
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopDepartments", schema = "{{schema}}")
public class ShopDepartment {

    @Id
    @Column(name = "DepartmentId", nullable = false)
    private Integer DepartmentId;

    @Column(name = "ParentDepartmentId")
    private Integer ParentDepartmentId;

    @Column(name = "Name")
    private String Name;

    public Integer getDepartmentId() {
        return DepartmentId;
    }

    public void setDepartmentId(Integer departmentId) {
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

    @Column(name = "FromProductId")
    private Integer FromProductId;

    @Column(name = "ToProductId")
    private Integer ToProductId;

    public Integer getLinkId() {
        return LinkId;
    }

    public void setLinkId(Integer linkId) {
        this.LinkId = linkId;
    }

    public Integer getFromProductId() {
        return FromProductId;
    }

    public void setFromProductId(Integer fromProductId) {
        this.FromProductId = fromProductId;
    }

    public Integer getToProductId() {
        return ToProductId;
    }

    public void setToProductId(Integer toProductId) {
        this.ToProductId = toProductId;
    }
}
```

FILE: FindProjection.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProjection {

    public static Query findProjection(EntityManager em) {
        String jpql = "SELECT ol.Description, ol.Quantity FROM ShopOrderLine ol";
        return em.createQuery(jpql);
    }
}
```

FILE: FindProjection.jpql | JpqlQuery
```text
SELECT ol.Description, ol.Quantity FROM ShopOrderLine ol
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the table ShopOrderLines is named in the input (in the findProjection SQL); it is used as given. The other table names are inferred as the class name plus 's': ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks.",
    "Every table is written as schema = \"{{schema}}\" in its @Table annotation, as required.",
    "Column names equal the property names, because the resultMaps map each column to the property of the same name.",
    "The MyBatis resultMaps define no relationships, so no @ManyToOne, @OneToMany or similar mappings are made; foreign-key-like fields (CustomerId, ProductId, ParentDepartmentId, FromProductId, ToProductId) stay scalar columns.",
    "Composite keys (ShopOrder: CompanyId, OrderId; ShopOrderLine: CompanyId, OrderId, LineNumber; ShopOrderLineAllocation: CompanyId, OrderId, LineNumber, AllocationId) are mapped with @Id on each key field plus @IdClass. The key classes are public static nested classes inside the entity files, because JPA requires a public id class; this is the only place where a file holds more than one public type, and the nested class is not a top-level class.",
    "Field access is used (annotations on fields), so the getters and setters are for the caller and do not change the mapping.",
    "Getters and setters for boolean fields are named isIsCancelled/setIsCancelled and isIsDiscontinued/setIsDiscontinued, following the bean convention applied to the property names as given.",
    "No generated values or sequences are declared, because the input states none; the key values are assumed to be supplied by the data.",
    "The only query is findProjection, the one <select> in the input. The resultMaps are not queries and get no query files.",
    "The findProjection query is written in JPQL with no column aliases, because JPQL has no AS aliases in the select clause. The positions are kept: Description (Text) first, Quantity (Qty) second. The rows are returned as Object[] with the values in that order.",
    "The MyBatis resultType ShopOrderLine does not have properties Text or Qty, so MyBatis would have auto-mapped only the columns that match; the translation follows the caller's position-based reading of the two fields, as specified.",
    "The JPQL has no WHERE clause, so it returns every row of ShopOrderLines, as the source does. The entity name is the default ShopOrderLine.",
    "The Java class name is FindProjection (the file name, in PascalCase) for the method findProjection, and the JPQL file is FindProjection.jpql, so that the class, the file and the JPQL share one base name.",
    "The query needs no native SQL, so no SqlQuery file is produced.",
    "The key classes are named ShopOrderKey, ShopOrderLineKey and ShopOrderLineAllocationKey.",
    "The entity classes use Integer for nullable id and reference columns and int for primitive fields, matching the input's types; nullable=false is set only on the id columns, the int columns and the boolean columns, which the input types cannot hold as NULL."
  ]
}
```