FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

public class ShopCustomer {
    private Integer CustomerId;
    private String Name;
    private String Notes;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer CustomerId) {
        this.CustomerId = CustomerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String Notes) {
        this.Notes = Notes;
    }
}
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

public class ShopOrder {
    private Integer CompanyId;
    private Integer OrderId;
    private Integer CustomerId;
    private LocalDateTime PlacedAt;
    private boolean IsCancelled;

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer CompanyId) {
        this.CompanyId = CompanyId;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer OrderId) {
        this.OrderId = OrderId;
    }

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer CustomerId) {
        this.CustomerId = CustomerId;
    }

    public LocalDateTime getPlacedAt() {
        return PlacedAt;
    }

    public void setPlacedAt(LocalDateTime PlacedAt) {
        this.PlacedAt = PlacedAt;
    }

    public boolean isIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean IsCancelled) {
        this.IsCancelled = IsCancelled;
    }

    public static class CustomerOrderId implements Serializable {
        private Integer CompanyId;
        private Integer OrderId;

        public CustomerOrderId() {
        }

        public Integer getCompanyId() {
            return CompanyId;
        }

        public void setCompanyId(Integer CompanyId) {
            this.CompanyId = CompanyId;
        }

        public Integer getOrderId() {
            return OrderId;
        }

        public void setOrderId(Integer OrderId) {
            this.OrderId = OrderId;
        }

        public boolean equals(Object obj) {
            return obj instanceof CustomerOrderId other
                && Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(OrderId, other.OrderId);
        }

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

public class ShopOrderLine {
    private Integer CompanyId;
    private Integer OrderId;
    private Integer LineNumber;
    private Integer ProductId;
    private String Description;
    private int Quantity;
    private BigDecimal UnitPrice;

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer CompanyId) {
        this.CompanyId = CompanyId;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer OrderId) {
        this.OrderId = OrderId;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer LineNumber) {
        this.LineNumber = LineNumber;
    }

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer ProductId) {
        this.ProductId = ProductId;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String Description) {
        this.Description = Description;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int Quantity) {
        this.Quantity = Quantity;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal UnitPrice) {
        this.UnitPrice = UnitPrice;
    }

    public static class OrderLineId implements Serializable {
        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;

        public OrderLineId() {
        }

        public Integer getCompanyId() {
            return CompanyId;
        }

        public void setCompanyId(Integer CompanyId) {
            this.CompanyId = CompanyId;
        }

        public Integer getOrderId() {
            return OrderId;
        }

        public void setOrderId(Integer OrderId) {
            this.OrderId = OrderId;
        }

        public Integer getLineNumber() {
            return LineNumber;
        }

        public void setLineNumber(Integer LineNumber) {
            this.LineNumber = LineNumber;
        }

        public boolean equals(Object obj) {
            return obj instanceof OrderLineId other
                && Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(OrderId, other.OrderId)
                && Objects.equals(LineNumber, other.LineNumber);
        }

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

public class ShopOrderLineAllocation {
    private Integer CompanyId;
    private Integer OrderId;
    private Integer LineNumber;
    private Integer AllocationId;
    private int AllocatedQuantity;
    private String Notes;

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer CompanyId) {
        this.CompanyId = CompanyId;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer OrderId) {
        this.OrderId = OrderId;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer LineNumber) {
        this.LineNumber = LineNumber;
    }

    public Integer getAllocationId() {
        return AllocationId;
    }

    public void setAllocationId(Integer AllocationId) {
        this.AllocationId = AllocationId;
    }

    public int getAllocatedQuantity() {
        return AllocatedQuantity;
    }

    public void setAllocatedQuantity(int AllocatedQuantity) {
        this.AllocatedQuantity = AllocatedQuantity;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String Notes) {
        this.Notes = Notes;
    }

    public static class OrderLineAllocationId implements Serializable {
        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;
        private Integer AllocationId;

        public OrderLineAllocationId() {
        }

        public Integer getCompanyId() {
            return CompanyId;
        }

        public void setCompanyId(Integer CompanyId) {
            this.CompanyId = CompanyId;
        }

        public Integer getOrderId() {
            return OrderId;
        }

        public void setOrderId(Integer OrderId) {
            this.OrderId = OrderId;
        }

        public Integer getLineNumber() {
            return LineNumber;
        }

        public void setLineNumber(Integer LineNumber) {
            this.LineNumber = LineNumber;
        }

        public Integer getAllocationId() {
            return AllocationId;
        }

        public void setAllocationId(Integer AllocationId) {
            this.AllocationId = AllocationId;
        }

        public boolean equals(Object obj) {
            return obj instanceof OrderLineAllocationId other
                && Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(OrderId, other.OrderId)
                && Objects.equals(LineNumber, other.LineNumber)
                && Objects.equals(AllocationId, other.AllocationId);
        }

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

public class ShopProduct {
    private Integer ProductId;
    private String ProductName;
    private String Sku;
    private BigDecimal UnitPrice;
    private boolean IsDiscontinued;

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer ProductId) {
        this.ProductId = ProductId;
    }

    public String getProductName() {
        return ProductName;
    }

    public void setProductName(String ProductName) {
        this.ProductName = ProductName;
    }

    public String getSku() {
        return Sku;
    }

    public void setSku(String Sku) {
        this.Sku = Sku;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal UnitPrice) {
        this.UnitPrice = UnitPrice;
    }

    public boolean isIsDiscontinued() {
        return IsDiscontinued;
    }

    public void setIsDiscontinued(boolean IsDiscontinued) {
        this.IsDiscontinued = IsDiscontinued;
    }
}
```

FILE: ShopDepartment.java | JavaEntity
```java
package Shop;

public class ShopDepartment {
    private Integer DepartmentId;
    private Integer ParentDepartmentId;
    private String Name;

    public Integer getDepartmentId() {
        return DepartmentId;
    }

    public void setDepartmentId(Integer DepartmentId) {
        this.DepartmentId = DepartmentId;
    }

    public Integer getParentDepartmentId() {
        return ParentDepartmentId;
    }

    public void setParentDepartmentId(Integer ParentDepartmentId) {
        this.ParentDepartmentId = ParentDepartmentId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }
}
```

FILE: ShopProductLink.java | JavaEntity
```java
package Shop;

public class ShopProductLink {
    private Integer LinkId;
    private Integer FromProductId;
    private Integer ToProductId;

    public Integer getLinkId() {
        return LinkId;
    }

    public void setLinkId(Integer LinkId) {
        this.LinkId = LinkId;
    }

    public Integer getFromProductId() {
        return FromProductId;
    }

    public void setFromProductId(Integer FromProductId) {
        this.FromProductId = FromProductId;
    }

    public Integer getToProductId() {
        return ToProductId;
    }

    public void setToProductId(Integer ToProductId) {
        this.ToProductId = ToProductId;
    }
}
```

FILE: FindRecursiveWalkOfACyclicGraph.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindRecursiveWalkOfACyclicGraph">
    <select id="findRecursiveWalkOfACyclicGraph" resultType="map">
        WITH Walk AS (
            SELECT l.ToProductId AS ProductId,
                   CAST(CONCAT(',1,', CAST(l.ToProductId AS VARCHAR(11)), ',') AS VARCHAR(MAX)) AS [Path]
            FROM [{{schema}}].[ShopProductLinks] l
            WHERE l.FromProductId = 1
            UNION ALL
            SELECT n.ToProductId,
                   CAST(CONCAT(w.[Path], CAST(n.ToProductId AS VARCHAR(11)), ',') AS VARCHAR(MAX))
            FROM Walk w
            JOIN [{{schema}}].[ShopProductLinks] n ON n.FromProductId = w.ProductId
            WHERE w.[Path] NOT LIKE CONCAT('%,', CAST(n.ToProductId AS VARCHAR(11)), ',%')
        )
        SELECT DISTINCT w.ProductId AS [ProductId]
        FROM Walk w
    </select>
</mapper>
```

FILE: FindRecursiveWalkOfACyclicGraph.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindRecursiveWalkOfACyclicGraph {
    List<Map<String, Object>> findRecursiveWalkOfACyclicGraph();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The HQL entity names ShopProductLink and the Walk CTE were translated to the T-SQL table [{{schema}}].[ShopProductLinks] and a T-SQL recursive CTE named Walk; the table and column names are bracketed where needed.",
    "The Hibernate hint addQueryHint(\"MAXRECURSION 10\") is not a Hibernate hint and is assumed not to be emitted into the SQL, so no OPTION (MAXRECURSION ...) clause is written and SQL Server's default recursion limit of 100 applies.",
    "The Path column is cast to VARCHAR(MAX) in the anchor and in the recursive member so that the recursive CTE does not silently truncate long paths; the path semantics are otherwise unchanged.",
    "CAST of the integer ProductId to text uses VARCHAR(11), which fits any 32-bit signed integer including its sign.",
    "The LIKE check, the anchor filter FromProductId = 1, the join direction and the DISTINCT are kept exactly as in the HQL.",
    "The result column is labelled ProductId; with resultType=\"map\" the map keys are these column labels.",
    "The nested static classes CustomerOrderId, OrderLineId and OrderLineAllocationId, which only served as JPA @IdClass types, are kept as public static nested classes with fields, getters, setters, equals and hashCode, and without JPA annotations or @Override.",
    "Boolean properties IsCancelled and IsDiscontinued use the JavaBean accessors isIsCancelled / isIsDiscontinued and setIsCancelled / setIsDiscontinued.",
    "Entity classes are plain POJOs with no annotations, since the spec forbids annotations; the mapping is carried by the mapper document, which lists the table through the SQL text.",
    "The mapper interface takes no parameters because the query has none, and returns List<Map<String, Object>>.",
    "The mapper document uses the MyBatis 3.0 mapper DTD public identifier, which MyBatis resolves locally without network access.",
    "No mybatis-config.xml is supplied, as the specification requires; the caller is expected to register the mapper.",
    "The translation was not compiled or executed; correctness was reasoned from the SQL and the Java sources only."
  ]
}
```