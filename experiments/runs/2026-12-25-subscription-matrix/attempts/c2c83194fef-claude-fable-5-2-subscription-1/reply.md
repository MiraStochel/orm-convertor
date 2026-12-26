FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

public class ShopCustomer {
    private Integer CustomerId;
    private String Name;
    private String Notes;

    public ShopCustomer() {
    }

    public Integer getCustomerId() {
        return this.CustomerId;
    }

    public void setCustomerId(Integer value) {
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

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

public class ShopOrder {
    private Integer CompanyId;
    private Integer OrderId;
    private Integer CustomerId;
    private LocalDateTime PlacedAt;
    private boolean IsCancelled;

    public ShopOrder() {
    }

    public Integer getCompanyId() {
        return this.CompanyId;
    }

    public void setCompanyId(Integer value) {
        this.CompanyId = value;
    }

    public Integer getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(Integer value) {
        this.OrderId = value;
    }

    public Integer getCustomerId() {
        return this.CustomerId;
    }

    public void setCustomerId(Integer value) {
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

    public boolean isIsCancelled() {
        return this.IsCancelled;
    }

    public void setIsCancelled(boolean value) {
        this.IsCancelled = value;
    }

    public static class CustomerOrderId implements Serializable {
        private static final long serialVersionUID = 1L;

        private Integer CompanyId;
        private Integer OrderId;

        public CustomerOrderId() {
        }

        public Integer getCompanyId() {
            return this.CompanyId;
        }

        public void setCompanyId(Integer value) {
            this.CompanyId = value;
        }

        public Integer getOrderId() {
            return this.OrderId;
        }

        public void setOrderId(Integer value) {
            this.OrderId = value;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof CustomerOrderId other
                && Objects.equals(CompanyId, other.CompanyId)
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

    public ShopOrderLine() {
    }

    public Integer getCompanyId() {
        return this.CompanyId;
    }

    public void setCompanyId(Integer value) {
        this.CompanyId = value;
    }

    public Integer getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(Integer value) {
        this.OrderId = value;
    }

    public Integer getLineNumber() {
        return this.LineNumber;
    }

    public void setLineNumber(Integer value) {
        this.LineNumber = value;
    }

    public Integer getProductId() {
        return this.ProductId;
    }

    public void setProductId(Integer value) {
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

    public static class OrderLineId implements Serializable {
        private static final long serialVersionUID = 1L;

        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;

        public OrderLineId() {
        }

        public Integer getCompanyId() {
            return this.CompanyId;
        }

        public void setCompanyId(Integer value) {
            this.CompanyId = value;
        }

        public Integer getOrderId() {
            return this.OrderId;
        }

        public void setOrderId(Integer value) {
            this.OrderId = value;
        }

        public Integer getLineNumber() {
            return this.LineNumber;
        }

        public void setLineNumber(Integer value) {
            this.LineNumber = value;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof OrderLineId other
                && Objects.equals(CompanyId, other.CompanyId)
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

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineAllocation {
    private Integer CompanyId;
    private Integer OrderId;
    private Integer LineNumber;
    private Integer AllocationId;
    private int AllocatedQuantity;
    private String Notes;

    public ShopOrderLineAllocation() {
    }

    public Integer getCompanyId() {
        return this.CompanyId;
    }

    public void setCompanyId(Integer value) {
        this.CompanyId = value;
    }

    public Integer getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(Integer value) {
        this.OrderId = value;
    }

    public Integer getLineNumber() {
        return this.LineNumber;
    }

    public void setLineNumber(Integer value) {
        this.LineNumber = value;
    }

    public Integer getAllocationId() {
        return this.AllocationId;
    }

    public void setAllocationId(Integer value) {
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

    public static class OrderLineAllocationId implements Serializable {
        private static final long serialVersionUID = 1L;

        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;
        private Integer AllocationId;

        public OrderLineAllocationId() {
        }

        public Integer getCompanyId() {
            return this.CompanyId;
        }

        public void setCompanyId(Integer value) {
            this.CompanyId = value;
        }

        public Integer getOrderId() {
            return this.OrderId;
        }

        public void setOrderId(Integer value) {
            this.OrderId = value;
        }

        public Integer getLineNumber() {
            return this.LineNumber;
        }

        public void setLineNumber(Integer value) {
            this.LineNumber = value;
        }

        public Integer getAllocationId() {
            return this.AllocationId;
        }

        public void setAllocationId(Integer value) {
            this.AllocationId = value;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof OrderLineAllocationId other
                && Objects.equals(CompanyId, other.CompanyId)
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

import java.math.BigDecimal;

public class ShopProduct {
    private Integer ProductId;
    private String ProductName;
    private String Sku;
    private BigDecimal UnitPrice;
    private boolean IsDiscontinued;

    public ShopProduct() {
    }

    public Integer getProductId() {
        return this.ProductId;
    }

    public void setProductId(Integer value) {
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

    public boolean isIsDiscontinued() {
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

public class ShopDepartment {
    private Integer DepartmentId;
    private Integer ParentDepartmentId;
    private String Name;

    public ShopDepartment() {
    }

    public Integer getDepartmentId() {
        return this.DepartmentId;
    }

    public void setDepartmentId(Integer value) {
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

public class ShopProductLink {
    private Integer LinkId;
    private Integer FromProductId;
    private Integer ToProductId;

    public ShopProductLink() {
    }

    public Integer getLinkId() {
        return this.LinkId;
    }

    public void setLinkId(Integer value) {
        this.LinkId = value;
    }

    public Integer getFromProductId() {
        return this.FromProductId;
    }

    public void setFromProductId(Integer value) {
        this.FromProductId = value;
    }

    public Integer getToProductId() {
        return this.ToProductId;
    }

    public void setToProductId(Integer value) {
        this.ToProductId = value;
    }
}
```

FILE: FindResultMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindResultMapper">
  <select id="findResult" resultType="Shop.ShopOrder">
    SELECT
      o.[CompanyId] AS [CompanyId],
      o.[OrderId] AS [OrderId],
      o.[CustomerId] AS [CustomerId],
      o.[PlacedAt] AS [PlacedAt],
      o.[IsCancelled] AS [IsCancelled]
    FROM [{{schema}}].[ShopOrders] AS o
    WHERE o.[PlacedAt] &gt; CAST('2025-01-01T00:00:00.000' AS DATETIME2(3))
  </select>
</mapper>
```

FILE: FindResultMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface FindResultMapper {
    List<ShopOrder> findResult();
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder holding the user's account email address; it was ignored and is not used anywhere in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model identity); it was ignored except for naming the model in this report."
  ],
  "assumptions": [
    "The mapper for the query in FindResult.jpql is named FindResultMapper (files FindResultMapper.java and FindResultMapper.xml, namespace Shop.FindResultMapper), and its method is findResult with no parameters, because the JPQL has none.",
    "The JDBC escape literal {ts '2025-01-01 00:00:00'} is translated as CAST('2025-01-01T00:00:00.000' AS DATETIME2(3)). This ISO 8601 form does not depend on DATEFORMAT or language, and it is the same instant, midnight of 1 January 2025, compared with the strict greater-than of the source.",
    "The fields keep the exact PascalCase names of the input. The getters and setters are getX/setX, so MyBatis derives the property names companyId, orderId, customerId, placedAt and isCancelled, and its auto-mapping matches the result columns to them case-insensitively. No resultMap is needed, and mapUnderscoreToCamelCase stays false.",
    "For the primitive boolean fields IsCancelled and IsDiscontinued, both getIsX() and isIsX() are provided, so that a caller reading by either JavaBeans convention finds a getter. MyBatis resolves this boolean getter pair without ambiguity.",
    "The JPA @IdClass classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are kept as public static nested classes without annotations, with getters and setters added, to keep the class names of the input. MyBatis does not use them, and the composite keys exist only in the tables.",
    "PlacedAt (DATETIME2(3)) is read as java.time.LocalDateTime through the built-in LocalDateTimeTypeHandler of MyBatis, and IsCancelled (BIT) as boolean through its BooleanTypeHandler. No type handler is registered.",
    "The entity query selects exactly the five mapped columns of ShopOrders, with no joins, because the source entity has only basic attributes and no relationships.",
    "The query has no ORDER BY, as in the source; the order of the rows is not defined.",
    "The schema is written as [{{schema}}], bracket-quoted as in the DDL, on the assumption that the placeholder is replaced with a plain schema name without brackets.",
    "The mapper document declares the MyBatis Mapper 3.0 DTD, which MyBatis resolves from its own jar without network access.",
    "No tool, search or file access was used; the translation was written from the message and from prior knowledge only, and nothing was compiled or run."
  ]
}
```