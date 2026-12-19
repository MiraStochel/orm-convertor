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
@Table(schema = "{{schema}}", name = "ShopCustomers")
public class ShopCustomer {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "CustomerId", nullable = false)
    private Integer CustomerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Notes", nullable = true, length = 400)
    private String Notes;

    public Integer getCustomerId() {
        return this.CustomerId;
    }

    public void setCustomerId(Integer customerId) {
        this.CustomerId = customerId;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public String getNotes() {
        return this.Notes;
    }

    public void setNotes(String notes) {
        this.Notes = notes;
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
@Table(schema = "{{schema}}", name = "ShopOrders")
@IdClass(ShopOrder.ShopOrderId.class)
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

    public Integer getCompanyId() {
        return this.CompanyId;
    }

    public void setCompanyId(Integer companyId) {
        this.CompanyId = companyId;
    }

    public Integer getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(Integer orderId) {
        this.OrderId = orderId;
    }

    public Integer getCustomerId() {
        return this.CustomerId;
    }

    public void setCustomerId(Integer customerId) {
        this.CustomerId = customerId;
    }

    public LocalDateTime getPlacedAt() {
        return this.PlacedAt;
    }

    public void setPlacedAt(LocalDateTime placedAt) {
        this.PlacedAt = placedAt;
    }

    public boolean isIsCancelled() {
        return this.IsCancelled;
    }

    public void setIsCancelled(boolean isCancelled) {
        this.IsCancelled = isCancelled;
    }

    public static class ShopOrderId implements Serializable {

        private Integer CompanyId;
        private Integer OrderId;

        public ShopOrderId() {
        }

        public ShopOrderId(Integer companyId, Integer orderId) {
            this.CompanyId = companyId;
            this.OrderId = orderId;
        }

        public Integer getCompanyId() {
            return this.CompanyId;
        }

        public void setCompanyId(Integer companyId) {
            this.CompanyId = companyId;
        }

        public Integer getOrderId() {
            return this.OrderId;
        }

        public void setOrderId(Integer orderId) {
            this.OrderId = orderId;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof ShopOrderId other)) {
                return false;
            }
            return Objects.equals(this.CompanyId, other.CompanyId)
                    && Objects.equals(this.OrderId, other.OrderId);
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

@Entity
@Table(schema = "{{schema}}", name = "ShopOrderLines")
@IdClass(ShopOrderLine.ShopOrderLineId.class)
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

    @Column(name = "Description", nullable = false, length = 200)
    private String Description;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal UnitPrice;

    public Integer getCompanyId() {
        return this.CompanyId;
    }

    public void setCompanyId(Integer companyId) {
        this.CompanyId = companyId;
    }

    public Integer getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(Integer orderId) {
        this.OrderId = orderId;
    }

    public Integer getLineNumber() {
        return this.LineNumber;
    }

    public void setLineNumber(Integer lineNumber) {
        this.LineNumber = lineNumber;
    }

    public Integer getProductId() {
        return this.ProductId;
    }

    public void setProductId(Integer productId) {
        this.ProductId = productId;
    }

    public String getDescription() {
        return this.Description;
    }

    public void setDescription(String description) {
        this.Description = description;
    }

    public int getQuantity() {
        return this.Quantity;
    }

    public void setQuantity(int quantity) {
        this.Quantity = quantity;
    }

    public BigDecimal getUnitPrice() {
        return this.UnitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.UnitPrice = unitPrice;
    }

    public static class ShopOrderLineId implements Serializable {

        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;

        public ShopOrderLineId() {
        }

        public ShopOrderLineId(Integer companyId, Integer orderId, Integer lineNumber) {
            this.CompanyId = companyId;
            this.OrderId = orderId;
            this.LineNumber = lineNumber;
        }

        public Integer getCompanyId() {
            return this.CompanyId;
        }

        public void setCompanyId(Integer companyId) {
            this.CompanyId = companyId;
        }

        public Integer getOrderId() {
            return this.OrderId;
        }

        public void setOrderId(Integer orderId) {
            this.OrderId = orderId;
        }

        public Integer getLineNumber() {
            return this.LineNumber;
        }

        public void setLineNumber(Integer lineNumber) {
            this.LineNumber = lineNumber;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof ShopOrderLineId other)) {
                return false;
            }
            return Objects.equals(this.CompanyId, other.CompanyId)
                    && Objects.equals(this.OrderId, other.OrderId)
                    && Objects.equals(this.LineNumber, other.LineNumber);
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

@Entity
@Table(schema = "{{schema}}", name = "ShopOrderLineAllocations")
@IdClass(ShopOrderLineAllocation.ShopOrderLineAllocationId.class)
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

    @Column(name = "Notes", nullable = true, length = 400)
    private String Notes;

    public Integer getCompanyId() {
        return this.CompanyId;
    }

    public void setCompanyId(Integer companyId) {
        this.CompanyId = companyId;
    }

    public Integer getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(Integer orderId) {
        this.OrderId = orderId;
    }

    public Integer getLineNumber() {
        return this.LineNumber;
    }

    public void setLineNumber(Integer lineNumber) {
        this.LineNumber = lineNumber;
    }

    public Integer getAllocationId() {
        return this.AllocationId;
    }

    public void setAllocationId(Integer allocationId) {
        this.AllocationId = allocationId;
    }

    public int getAllocatedQuantity() {
        return this.AllocatedQuantity;
    }

    public void setAllocatedQuantity(int allocatedQuantity) {
        this.AllocatedQuantity = allocatedQuantity;
    }

    public String getNotes() {
        return this.Notes;
    }

    public void setNotes(String notes) {
        this.Notes = notes;
    }

    public static class ShopOrderLineAllocationId implements Serializable {

        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;
        private Integer AllocationId;

        public ShopOrderLineAllocationId() {
        }

        public ShopOrderLineAllocationId(Integer companyId, Integer orderId,
                                         Integer lineNumber, Integer allocationId) {
            this.CompanyId = companyId;
            this.OrderId = orderId;
            this.LineNumber = lineNumber;
            this.AllocationId = allocationId;
        }

        public Integer getCompanyId() {
            return this.CompanyId;
        }

        public void setCompanyId(Integer companyId) {
            this.CompanyId = companyId;
        }

        public Integer getOrderId() {
            return this.OrderId;
        }

        public void setOrderId(Integer orderId) {
            this.OrderId = orderId;
        }

        public Integer getLineNumber() {
            return this.LineNumber;
        }

        public void setLineNumber(Integer lineNumber) {
            this.LineNumber = lineNumber;
        }

        public Integer getAllocationId() {
            return this.AllocationId;
        }

        public void setAllocationId(Integer allocationId) {
            this.AllocationId = allocationId;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof ShopOrderLineAllocationId other)) {
                return false;
            }
            return Objects.equals(this.CompanyId, other.CompanyId)
                    && Objects.equals(this.OrderId, other.OrderId)
                    && Objects.equals(this.LineNumber, other.LineNumber)
                    && Objects.equals(this.AllocationId, other.AllocationId);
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

@Entity
@Table(schema = "{{schema}}", name = "ShopProducts")
public class ShopProduct {

    @Id
    @Column(name = "ProductId", nullable = false)
    private Integer ProductId;

    @Column(name = "ProductName", nullable = false, length = 100)
    private String ProductName;

    @Column(name = "Sku", nullable = false, length = 32)
    private String Sku;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
    private boolean IsDiscontinued;

    public Integer getProductId() {
        return this.ProductId;
    }

    public void setProductId(Integer productId) {
        this.ProductId = productId;
    }

    public String getProductName() {
        return this.ProductName;
    }

    public void setProductName(String productName) {
        this.ProductName = productName;
    }

    public String getSku() {
        return this.Sku;
    }

    public void setSku(String sku) {
        this.Sku = sku;
    }

    public BigDecimal getUnitPrice() {
        return this.UnitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.UnitPrice = unitPrice;
    }

    public boolean isIsDiscontinued() {
        return this.IsDiscontinued;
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
@Table(schema = "{{schema}}", name = "ShopDepartments")
public class ShopDepartment {

    @Id
    @Column(name = "DepartmentId", nullable = false)
    private Integer DepartmentId;

    @Column(name = "ParentDepartmentId", nullable = true)
    private Integer ParentDepartmentId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    public Integer getDepartmentId() {
        return this.DepartmentId;
    }

    public void setDepartmentId(Integer departmentId) {
        this.DepartmentId = departmentId;
    }

    public Integer getParentDepartmentId() {
        return this.ParentDepartmentId;
    }

    public void setParentDepartmentId(Integer parentDepartmentId) {
        this.ParentDepartmentId = parentDepartmentId;
    }

    public String getName() {
        return this.Name;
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
@Table(schema = "{{schema}}", name = "ShopProductLinks")
public class ShopProductLink {

    @Id
    @Column(name = "LinkId", nullable = false)
    private Integer LinkId;

    @Column(name = "FromProductId", nullable = false)
    private Integer FromProductId;

    @Column(name = "ToProductId", nullable = false)
    private Integer ToProductId;

    public Integer getLinkId() {
        return this.LinkId;
    }

    public void setLinkId(Integer linkId) {
        this.LinkId = linkId;
    }

    public Integer getFromProductId() {
        return this.FromProductId;
    }

    public void setFromProductId(Integer fromProductId) {
        this.FromProductId = fromProductId;
    }

    public Integer getToProductId() {
        return this.ToProductId;
    }

    public void setToProductId(Integer toProductId) {
        this.ToProductId = toProductId;
    }
}
```

FILE: FindOrderingByAnUnprojectedKeyUnderASlice.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOrderingByAnUnprojectedKeyUnderASlice {

    public static Query findOrderingByAnUnprojectedKeyUnderASlice(EntityManager em) {
        Query query = em.createQuery("""
                SELECT p.ProductName, COUNT(ol.LineNumber) AS Lines
                FROM ShopOrderLine ol, ShopProduct p
                WHERE p.ProductId = ol.ProductId
                GROUP BY p.ProductId, p.ProductName
                ORDER BY Lines DESC, p.ProductId ASC
                """);
        query.setMaxResults(3);
        return query;
    }
}
```

FILE: findOrderingByAnUnprojectedKeyUnderASlice.jpql | JpqlQuery
```text
SELECT p.ProductName, COUNT(ol.LineNumber) AS Lines
FROM ShopOrderLine ol, ShopProduct p
WHERE p.ProductId = ol.ProductId
GROUP BY p.ProductId, p.ProductName
ORDER BY Lines DESC, p.ProductId ASC
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated in this context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is mapped to one entity with @Table(schema = \"{{schema}}\", name = ...); the placeholder is written in every annotation as required.",
    "Foreign-key columns (CustomerId, ProductId, ParentDepartmentId, FromProductId, ToProductId) are mapped as plain basic attributes, not as @ManyToOne/@OneToMany relationships, so the entity model matches the input fields exactly and no duplicate column mappings arise.",
    "Composite keys use @IdClass with a public static nested ID class inside the entity file (ShopOrder.ShopOrderId, ShopOrderLine.ShopOrderLineId, ShopOrderLineAllocation.ShopOrderLineAllocationId); each has a public no-argument constructor, getters, setters, equals and hashCode.",
    "ShopCustomer.CustomerId is IDENTITY-generated, as the table defines IDENTITY(1,1); all other keys are assigned by the caller.",
    "Boolean fields IsCancelled and IsDiscontinued map to BIT; the getters are named isIsCancelled and isIsDiscontinued following the field names.",
    "DECIMAL(18,4) columns are mapped with precision 18 and scale 4; NVARCHAR and VARCHAR lengths follow the DDL; DATETIME2(3) is mapped to LocalDateTime.",
    "The MyBatis source selects with TOP (3) and resultType ShopOrderLine, but the columns ProductName and Lines do not exist as ShopOrderLine properties, so MyBatis would map no values to them. The translation follows the stated comparison rule instead: each row is an Object[] of ProductName and Lines in that order.",
    "The source native SQL is translated to JPQL with a theta join (FROM ShopOrderLine ol, ShopProduct p WHERE p.ProductId = ol.ProductId) because no relationship is mapped; the JPQL does not use TOP, so the row limit is applied with setMaxResults(3) on the returned Query.",
    "COUNT(*) over the joined rows is written as COUNT(ol.LineNumber); LineNumber is part of the primary key and never null, so the counts are equal.",
    "Ties in Lines are ordered by ProductId ASC as in the source, and the JPQL ORDER BY uses the result variable Lines, so the row order is deterministic and comparable.",
    "The query method returns jakarta.persistence.Query (projection) and does not execute it; the JPQL text is embedded as a text block in the Java file and also given in the .jpql file.",
    "No native SQL is used, so no SqlQuery file is produced.",
    "No persistence.xml, configuration, or connection string is produced, as required.",
    "The source comparison of entity types for the projection query is not made, because the spec defines the rows as Object[] of ProductName and Lines.",
    "No tools, web sources, memory, custom instructions, or files were used by the interface."
  ]
}
```