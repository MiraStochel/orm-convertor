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
    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "Name")
    private String Name;

    @Column(name = "Notes")
    private String Notes;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer customerId) {
        CustomerId = customerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String notes) {
        Notes = notes;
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
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "PlacedAt")
    private LocalDateTime PlacedAt;

    @Column(name = "IsCancelled")
    private boolean IsCancelled;

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer companyId) {
        CompanyId = companyId;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer orderId) {
        OrderId = orderId;
    }

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer customerId) {
        CustomerId = customerId;
    }

    public LocalDateTime getPlacedAt() {
        return PlacedAt;
    }

    public void setPlacedAt(LocalDateTime placedAt) {
        PlacedAt = placedAt;
    }

    public boolean isIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean isCancelled) {
        IsCancelled = isCancelled;
    }

    public static class Key implements Serializable {

        private Integer CompanyId;
        private Integer OrderId;

        public Key() {
        }

        public Key(Integer companyId, Integer orderId) {
            CompanyId = companyId;
            OrderId = orderId;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof Key other)) {
                return false;
            }
            return Objects.equals(CompanyId, other.CompanyId)
                    && Objects.equals(OrderId, other.OrderId);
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;

@Entity
@Table(name = "ShopOrderLines", schema = "{{schema}}")
@IdClass(ShopOrderLine.Key.class)
public class ShopOrderLine {

    @Id
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @Id
    @Column(name = "LineNumber")
    private Integer LineNumber;

    @Column(name = "ProductId")
    private Integer ProductId;

    @Column(name = "Description")
    private String Description;

    @Column(name = "Quantity")
    private int Quantity;

    @Column(name = "UnitPrice")
    private BigDecimal UnitPrice;

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer companyId) {
        CompanyId = companyId;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer orderId) {
        OrderId = orderId;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer lineNumber) {
        LineNumber = lineNumber;
    }

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer productId) {
        ProductId = productId;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String description) {
        Description = description;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int quantity) {
        Quantity = quantity;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        UnitPrice = unitPrice;
    }

    public static class Key implements Serializable {

        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;

        public Key() {
        }

        public Key(Integer companyId, Integer orderId, Integer lineNumber) {
            CompanyId = companyId;
            OrderId = orderId;
            LineNumber = lineNumber;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof Key other)) {
                return false;
            }
            return Objects.equals(CompanyId, other.CompanyId)
                    && Objects.equals(OrderId, other.OrderId)
                    && Objects.equals(LineNumber, other.LineNumber);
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
@IdClass(ShopOrderLineAllocation.Key.class)
public class ShopOrderLineAllocation {

    @Id
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @Id
    @Column(name = "LineNumber")
    private Integer LineNumber;

    @Id
    @Column(name = "AllocationId")
    private Integer AllocationId;

    @Column(name = "AllocatedQuantity")
    private int AllocatedQuantity;

    @Column(name = "Notes")
    private String Notes;

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer companyId) {
        CompanyId = companyId;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer orderId) {
        OrderId = orderId;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer lineNumber) {
        LineNumber = lineNumber;
    }

    public Integer getAllocationId() {
        return AllocationId;
    }

    public void setAllocationId(Integer allocationId) {
        AllocationId = allocationId;
    }

    public int getAllocatedQuantity() {
        return AllocatedQuantity;
    }

    public void setAllocatedQuantity(int allocatedQuantity) {
        AllocatedQuantity = allocatedQuantity;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String notes) {
        Notes = notes;
    }

    public static class Key implements Serializable {

        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;
        private Integer AllocationId;

        public Key() {
        }

        public Key(Integer companyId, Integer orderId, Integer lineNumber, Integer allocationId) {
            CompanyId = companyId;
            OrderId = orderId;
            LineNumber = lineNumber;
            AllocationId = allocationId;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof Key other)) {
                return false;
            }
            return Objects.equals(CompanyId, other.CompanyId)
                    && Objects.equals(OrderId, other.OrderId)
                    && Objects.equals(LineNumber, other.LineNumber)
                    && Objects.equals(AllocationId, other.AllocationId);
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {

    @Id
    @Column(name = "ProductId")
    private Integer ProductId;

    @Column(name = "ProductName")
    private String ProductName;

    @Column(name = "Sku")
    private String Sku;

    @Column(name = "UnitPrice")
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued")
    private boolean IsDiscontinued;

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer productId) {
        ProductId = productId;
    }

    public String getProductName() {
        return ProductName;
    }

    public void setProductName(String productName) {
        ProductName = productName;
    }

    public String getSku() {
        return Sku;
    }

    public void setSku(String sku) {
        Sku = sku;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        UnitPrice = unitPrice;
    }

    public boolean isIsDiscontinued() {
        return IsDiscontinued;
    }

    public void setIsDiscontinued(boolean isDiscontinued) {
        IsDiscontinued = isDiscontinued;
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
    @Column(name = "DepartmentId")
    private Integer DepartmentId;

    @Column(name = "ParentDepartmentId")
    private Integer ParentDepartmentId;

    @Column(name = "Name")
    private String Name;

    public Integer getDepartmentId() {
        return DepartmentId;
    }

    public void setDepartmentId(Integer departmentId) {
        DepartmentId = departmentId;
    }

    public Integer getParentDepartmentId() {
        return ParentDepartmentId;
    }

    public void setParentDepartmentId(Integer parentDepartmentId) {
        ParentDepartmentId = parentDepartmentId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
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
    @Column(name = "LinkId")
    private Integer LinkId;

    @Column(name = "FromProductId")
    private Integer FromProductId;

    @Column(name = "ToProductId")
    private Integer ToProductId;

    public Integer getLinkId() {
        return LinkId;
    }

    public void setLinkId(Integer linkId) {
        LinkId = linkId;
    }

    public Integer getFromProductId() {
        return FromProductId;
    }

    public void setFromProductId(Integer fromProductId) {
        FromProductId = fromProductId;
    }

    public Integer getToProductId() {
        return ToProductId;
    }

    public void setToProductId(Integer toProductId) {
        ToProductId = toProductId;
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
        String sql = """
            SELECT lc.Lines AS Lines, COUNT(*) AS Orders
            FROM (SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
                  FROM {{schema}}.ShopOrderLines AS ol
                  GROUP BY ol.CompanyId, ol.OrderId) AS lc
            WHERE lc.CompanyId > 1
            GROUP BY lc.Lines
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT lc.Lines AS Lines, COUNT(*) AS Orders
FROM (SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
      FROM {{schema}}.ShopOrderLines AS ol
      GROUP BY ol.CompanyId, ol.OrderId) AS lc
WHERE lc.CompanyId > 1
GROUP BY lc.Lines
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not confirmed from my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are not given in the input except ShopOrderLines. The others were inferred from the class names with a plural 's': ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks. All are in schema {{schema}}.",
    "Column names equal the property names, since the MyBatis resultMap columns equal the properties.",
    "Composite keys (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) use @IdClass with a public static nested class Key in the same file, so that each file holds one public top-level class.",
    "findResult is translated as native SQL (createNativeQuery) because JPQL does not allow a subquery in the FROM clause. Each row is an Object[] of Lines and Orders, in that order. The resultType ShopOrderLine of the MyBatis select is not applied, since the result is a projection.",
    "The SQL text is inlined in FindResult.java and also given as FindResult.sql. The two are identical apart from indentation.",
    "The ShopMapper.xml resultMaps define no queries, so they produce only entity mappings and no query files. No JPQL query exists, so no JpqlQuery file is written.",
    "Column types and lengths are not given, so Hibernate defaults apply (String as varchar, LocalDateTime as datetime2, BigDecimal with default precision, boolean as bit). Primary key columns do not declare nullable=false.",
    "Boolean getters are named isIsCancelled and isIsDiscontinued, so that the getter matches the field name with the 'is' prefix.",
    "Field access is used, with @Id annotations on the fields, so the getters and setters are not needed for mapping."
  ]
}
```