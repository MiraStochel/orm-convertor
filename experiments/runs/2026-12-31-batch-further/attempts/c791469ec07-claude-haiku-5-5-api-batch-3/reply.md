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
    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "Name", nullable = false)
    private String Name;

    @Column(name = "Notes")
    private String Notes;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer value) {
        CustomerId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String value) {
        Notes = value;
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
@IdClass(ShopOrder.ShopOrderKey.class)
public class ShopOrder {

    @Id
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "PlacedAt", nullable = false)
    private LocalDateTime PlacedAt;

    @Column(name = "IsCancelled", nullable = false)
    private boolean IsCancelled;

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer value) {
        CompanyId = value;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer value) {
        OrderId = value;
    }

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int value) {
        CustomerId = value;
    }

    public LocalDateTime getPlacedAt() {
        return PlacedAt;
    }

    public void setPlacedAt(LocalDateTime value) {
        PlacedAt = value;
    }

    public boolean isIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean value) {
        IsCancelled = value;
    }

    public static class ShopOrderKey implements Serializable {
        private Integer CompanyId;
        private Integer OrderId;

        public ShopOrderKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof ShopOrderKey other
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
@IdClass(ShopOrderLine.ShopOrderLineKey.class)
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

    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Column(name = "Description", nullable = false)
    private String Description;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @Column(name = "UnitPrice", nullable = false)
    private BigDecimal UnitPrice;

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer value) {
        CompanyId = value;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer value) {
        OrderId = value;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer value) {
        LineNumber = value;
    }

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int value) {
        ProductId = value;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String value) {
        Description = value;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int value) {
        Quantity = value;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        UnitPrice = value;
    }

    public static class ShopOrderLineKey implements Serializable {
        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;

        public ShopOrderLineKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof ShopOrderLineKey other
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
@IdClass(ShopOrderLineAllocation.ShopOrderLineAllocationKey.class)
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

    @Column(name = "AllocatedQuantity", nullable = false)
    private int AllocatedQuantity;

    @Column(name = "Notes")
    private String Notes;

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer value) {
        CompanyId = value;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer value) {
        OrderId = value;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer value) {
        LineNumber = value;
    }

    public Integer getAllocationId() {
        return AllocationId;
    }

    public void setAllocationId(Integer value) {
        AllocationId = value;
    }

    public int getAllocatedQuantity() {
        return AllocatedQuantity;
    }

    public void setAllocatedQuantity(int value) {
        AllocatedQuantity = value;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String value) {
        Notes = value;
    }

    public static class ShopOrderLineAllocationKey implements Serializable {
        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;
        private Integer AllocationId;

        public ShopOrderLineAllocationKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof ShopOrderLineAllocationKey other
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

    @Column(name = "ProductName", nullable = false)
    private String ProductName;

    @Column(name = "Sku", nullable = false)
    private String Sku;

    @Column(name = "UnitPrice", nullable = false)
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
    private boolean IsDiscontinued;

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer value) {
        ProductId = value;
    }

    public String getProductName() {
        return ProductName;
    }

    public void setProductName(String value) {
        ProductName = value;
    }

    public String getSku() {
        return Sku;
    }

    public void setSku(String value) {
        Sku = value;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        UnitPrice = value;
    }

    public boolean isIsDiscontinued() {
        return IsDiscontinued;
    }

    public void setIsDiscontinued(boolean value) {
        IsDiscontinued = value;
    }
}
```

FILE: ShopCarrier.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopCarriers", schema = "{{schema}}")
public class ShopCarrier {

    @Id
    @Column(name = "CarrierId")
    private Integer CarrierId;

    @Column(name = "Code", nullable = false)
    private String Code;

    @Column(name = "Name", nullable = false)
    private String Name;

    public Integer getCarrierId() {
        return CarrierId;
    }

    public void setCarrierId(Integer value) {
        CarrierId = value;
    }

    public String getCode() {
        return Code;
    }

    public void setCode(String value) {
        Code = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }
}
```

FILE: FindProductsWithCheapLinesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindProductsWithCheapLinesQuery {

    public static Query findProductsWithCheapLines(EntityManager em) {
        return em.createNativeQuery(
                "SELECT p.ProductId AS ProductId, COUNT(*) AS Lines "
                + "FROM {{schema}}.ShopProducts AS p "
                + "INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId "
                + "GROUP BY p.ProductId "
                + "HAVING MIN(ol.UnitPrice) < 100");
    }
}
```

FILE: FindProductsWithCheapLines.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, COUNT(*) AS Lines
FROM {{schema}}.ShopProducts AS p
INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId
GROUP BY p.ProductId
HAVING MIN(ol.UnitPrice) < 100
```

FILE: FindPremiumOrdersQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindPremiumOrdersQuery {

    public static Query findPremiumOrders(EntityManager em) {
        return em.createNativeQuery(
                "SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines "
                + "FROM {{schema}}.ShopOrderLines AS ol, {{schema}}.ShopProducts AS p "
                + "WHERE p.ProductId = ol.ProductId "
                + "GROUP BY ol.CompanyId, ol.OrderId "
                + "HAVING MIN(p.UnitPrice) >= 100");
    }
}
```

FILE: FindPremiumOrders.sql | SqlQuery
```sql
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
FROM {{schema}}.ShopOrderLines AS ol, {{schema}}.ShopProducts AS p
WHERE p.ProductId = ol.ProductId
GROUP BY ol.CompanyId, ol.OrderId
HAVING MIN(p.UnitPrice) >= 100
```

FILE: FindProductsWithVaryingPricesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindProductsWithVaryingPricesQuery {

    public static Query findProductsWithVaryingPrices(EntityManager em) {
        return em.createNativeQuery(
                "SELECT p.ProductId AS ProductId, p.ProductName AS ProductName "
                + "FROM {{schema}}.ShopProducts AS p "
                + "INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId "
                + "GROUP BY p.ProductId, p.ProductName "
                + "HAVING 1 < COUNT(DISTINCT ol.UnitPrice)");
    }
}
```

FILE: FindProductsWithVaryingPrices.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName
FROM {{schema}}.ShopProducts AS p
INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId
GROUP BY p.ProductId, p.ProductName
HAVING 1 < COUNT(DISTINCT ol.UnitPrice)
```

FILE: FindLineVolumesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindLineVolumesQuery {

    public static Query findLineVolumes(EntityManager em) {
        return em.createNativeQuery(
                "SELECT ol.LineNumber AS LineNumber, "
                + "CASE WHEN ol.Quantity > 10 THEN 'bulk' "
                + "ELSE CASE WHEN ol.Quantity > 5 THEN 'several' ELSE 'single' END "
                + "END AS Volume "
                + "FROM {{schema}}.ShopOrderLines AS ol");
    }
}
```

FILE: FindLineVolumes.sql | SqlQuery
```sql
SELECT ol.LineNumber AS LineNumber,
       CASE WHEN ol.Quantity > 10 THEN 'bulk'
            ELSE CASE WHEN ol.Quantity > 5 THEN 'several' ELSE 'single' END
       END AS Volume
FROM {{schema}}.ShopOrderLines AS ol
```

FILE: FindCustomerLabelsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindCustomerLabelsQuery {

    public static Query findCustomerLabels(EntityManager em) {
        return em.createNativeQuery(
                "SELECT c.CustomerId AS CustomerId, "
                + "CASE WHEN c.Notes IS NULL THEN c.Name "
                + "ELSE c.Name + ' (' + CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END + ')' "
                + "END AS Label "
                + "FROM {{schema}}.ShopCustomers AS c");
    }
}
```

FILE: FindCustomerLabels.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId,
       CASE WHEN c.Notes IS NULL THEN c.Name
            ELSE c.Name + ' (' + CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END + ')'
       END AS Label
FROM {{schema}}.ShopCustomers AS c
```

FILE: FindCarriersQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class FindCarriersQuery {

    public static TypedQuery<ShopCarrier> findCarriers(EntityManager em) {
        return em.createQuery("select c from ShopCarrier c", ShopCarrier.class);
    }
}
```

FILE: FindCarriers.jpql | JpqlQuery
```jpql
select c from ShopCarrier c
```

FILE: FindCustomerLinesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindCustomerLinesQuery {

    public static Query findCustomerLines(EntityManager em) {
        return em.createQuery(
                "select c.Name, ol.Description "
                + "from ShopOrder o "
                + "inner join ShopOrderLine ol on ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId "
                + "inner join ShopCustomer c on c.CustomerId = o.CustomerId "
                + "where ol.Quantity > 8");
    }
}
```

FILE: FindCustomerLines.jpql | JpqlQuery
```jpql
select c.Name, ol.Description
from ShopOrder o
inner join ShopOrderLine ol on ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId
inner join ShopCustomer c on c.CustomerId = o.CustomerId
where ol.Quantity > 8
```

FILE: FindTopOrdersQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindTopOrdersQuery {

    public static Query findTopOrders(EntityManager em) {
        return em.createNativeQuery(
                "SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Value "
                + "FROM {{schema}}.ShopOrderLines AS ol "
                + "GROUP BY ol.CompanyId, ol.OrderId "
                + "ORDER BY Value DESC");
    }
}
```

FILE: FindTopOrders.sql | SqlQuery
```sql
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Value
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.CompanyId, ol.OrderId
ORDER BY Value DESC
```

FILE: FindLineAllocationsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindLineAllocationsQuery {

    public static Query findLineAllocations(EntityManager em) {
        return em.createNativeQuery(
                "SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId "
                + "FROM {{schema}}.ShopOrderLines AS ol "
                + "INNER JOIN {{schema}}.ShopProducts AS p ON p.ProductId = ol.ProductId "
                + "LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a "
                + "ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = 0");
    }
}
```

FILE: FindLineAllocations.sql | SqlQuery
```sql
SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId
FROM {{schema}}.ShopOrderLines AS ol
INNER JOIN {{schema}}.ShopProducts AS p ON p.ProductId = ol.ProductId
LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a
    ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = 0
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic; the exact version is not stated in this conversation and I cannot determine it reliably",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes mirror the six input classes, one per file, in package Shop, with the input class and property names. Keys are Integer, other non-null int columns are int, the bit columns are boolean with getters named isX as in the worked example, DECIMAL(18,4) is BigDecimal, DATETIME2(3) is LocalDateTime, and nullable NVARCHAR is String.",
    "ShopCustomers.CustomerId is IDENTITY and is mapped with GenerationType.IDENTITY, as in the worked example. The composite keys of ShopOrders, ShopOrderLines and ShopOrderLineAllocations are mapped with IdClass and public static nested key classes, as in the worked example.",
    "No relationships are mapped. The queries join by explicit ON conditions, and the foreign keys are not needed for them. Each table is mapped with its schema placeholder.",
    "Seven queries (FindProductsWithCheapLines, FindPremiumOrders, FindProductsWithVaryingPrices, FindLineVolumes, FindCustomerLabels, FindLineAllocations, FindTopOrders) are written as native SQL with the input SQL text unchanged apart from the schema placeholder. Reasons: COUNT and SUM in JPQL return Long rather than the SQL Server int that Dapper returns; SUM(Quantity * UnitPrice) would have a different decimal scale in JPQL; CASE, LEN and the string + operator have no JPQL equivalent; Value is a reserved word in JPQL; the BIT comparison to 0 in the LEFT JOIN condition depends on how a boolean literal is rendered; and select aliases with AS are not part of the JPA grammar. Native results come back as Object[] in select-list order with the SQL Server types.",
    "FindCarriers returns ShopCarrier entities through a TypedQuery, and its CHAR(5) Code keeps the padding that Dapper gets. FindCustomerLines is JPQL with entity joins that use ON conditions, which I assume EclipseLink 5.0.0 supports. Its select list has no aliases, because the JPQL grammar has none, and the projection order is unchanged.",
    "Method names are camelCase (findCarriers and so on), as the task specifies for findCarriers. Java classes are named <Name>Query, and JPQL and SQL files keep the input PascalCase names, as in the worked example.",
    "The query methods take only the EntityManager. Inline SQL and JPQL text in the Java files is identical to the .jpql and .sql files.",
    "The input has no ORDER BY except in FindTopOrders, which keeps ORDER BY Value DESC unchanged. Ties in that query and row order in the other queries are left to the database, because the same statement is run.",
    "The input SQL contains no parameters, so no parameter binding is needed.",
    "The persistence unit, its properties and the data source are not part of the answer, as the task requires."
  ]
}
```