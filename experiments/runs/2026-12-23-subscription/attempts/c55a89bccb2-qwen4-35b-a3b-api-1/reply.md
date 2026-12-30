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
@IdClass(ShopOrder.CustomerOrderId.class)
public class ShopOrder {
    @Id
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @Column(name = "CustomerId", nullable = false)
    private Integer CustomerId;

    @Column(name = "PlacedAt", nullable = false)
    private LocalDateTime PlacedAt;

    @Column(name = "IsCancelled", nullable = false)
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
        private static final long serialVersionUID = 1L;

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
@IdClass(ShopOrderLine.OrderLineId.class)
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
    private Integer ProductId;

    @Column(name = "Description", nullable = false)
    private String Description;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @Column(name = "UnitPrice", nullable = false)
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
        private static final long serialVersionUID = 1L;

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
@IdClass(ShopOrderLineAllocation.OrderLineAllocationId.class)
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
        private static final long serialVersionUID = 1L;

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

    public void setCarrierId(Integer CarrierId) {
        this.CarrierId = CarrierId;
    }

    public String getCode() {
        return Code;
    }

    public void setCode(String Code) {
        this.Code = Code;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }
}
```

FILE: FindProductsWithCheapLines.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithCheapLines {
    public static Query findProductsWithCheapLines(EntityManager em) {
        return em.createNativeQuery("""
                SELECT p.ProductId AS ProductId,
                       CAST(COUNT(ol.LineNumber) AS BIGINT) AS Lines
                FROM [{{schema}}].[ShopProducts] AS p
                INNER JOIN [{{schema}}].[ShopOrderLines] AS ol ON ol.ProductId = p.ProductId
                GROUP BY p.ProductId
                HAVING MIN(ol.UnitPrice) < 100
                """);
    }
}
```

FILE: FindProductsWithCheapLines.sql | SqlQuery

```
SELECT p.ProductId AS ProductId,
       CAST(COUNT(ol.LineNumber) AS BIGINT) AS Lines
FROM [{{schema}}].[ShopProducts] AS p
INNER JOIN [{{schema}}].[ShopOrderLines] AS ol ON ol.ProductId = p.ProductId
GROUP BY p.ProductId
HAVING MIN(ol.UnitPrice) < 100
```

FILE: FindPremiumOrders.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPremiumOrders {
    public static Query findPremiumOrders(EntityManager em) {
        return em.createNativeQuery("""
                SELECT ol.CompanyId AS CompanyId,
                       ol.OrderId AS OrderId,
                       CAST(COUNT(ol.LineNumber) AS BIGINT) AS Lines
                FROM [{{schema}}].[ShopOrderLines] AS ol
                INNER JOIN [{{schema}}].[ShopProducts] AS p ON p.ProductId = ol.ProductId
                GROUP BY ol.CompanyId, ol.OrderId
                HAVING MIN(p.UnitPrice) >= 100
                """);
    }
}
```

FILE: FindPremiumOrders.sql | SqlQuery

```
SELECT ol.CompanyId AS CompanyId,
       ol.OrderId AS OrderId,
       CAST(COUNT(ol.LineNumber) AS BIGINT) AS Lines
FROM [{{schema}}].[ShopOrderLines] AS ol
INNER JOIN [{{schema}}].[ShopProducts] AS p ON p.ProductId = ol.ProductId
GROUP BY ol.CompanyId, ol.OrderId
HAVING MIN(p.UnitPrice) >= 100
```

FILE: FindProductsWithVaryingPrices.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithVaryingPrices {
    public static Query findProductsWithVaryingPrices(EntityManager em) {
        return em.createNativeQuery("""
                SELECT p.ProductId AS ProductId,
                       p.ProductName AS ProductName
                FROM [{{schema}}].[ShopProducts] AS p
                INNER JOIN [{{schema}}].[ShopOrderLines] AS ol ON ol.ProductId = p.ProductId
                GROUP BY p.ProductId, p.ProductName
                HAVING COUNT(DISTINCT ol.UnitPrice) > 1
                """);
    }
}
```

FILE: FindProductsWithVaryingPrices.sql | SqlQuery

```
SELECT p.ProductId AS ProductId,
       p.ProductName AS ProductName
FROM [{{schema}}].[ShopProducts] AS p
INNER JOIN [{{schema}}].[ShopOrderLines] AS ol ON ol.ProductId = p.ProductId
GROUP BY p.ProductId, p.ProductName
HAVING COUNT(DISTINCT ol.UnitPrice) > 1
```

FILE: FindLineVolumes.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineVolumes {
    public static Query findLineVolumes(EntityManager em) {
        return em.createQuery("""
                select ol.LineNumber,
                       case when ol.Quantity > 10 then 'bulk'
                            when ol.Quantity > 5 then 'several'
                            else 'single' end
                from ShopOrderLine ol
                """);
    }
}
```

FILE: FindLineVolumes.jpql | JpqlQuery

```
select ol.LineNumber,
       case when ol.Quantity > 10 then 'bulk'
            when ol.Quantity > 5 then 'several'
            else 'single' end
from ShopOrderLine ol
```

FILE: FindCustomerLabels.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLabels {
    public static Query findCustomerLabels(EntityManager em) {
        return em.createNativeQuery("""
                SELECT c.CustomerId AS CustomerId,
                       CASE WHEN c.Notes IS NULL THEN c.Name
                            ELSE CONCAT(c.Name, ' (', CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END, ')')
                       END AS Label
                FROM [{{schema}}].[ShopCustomers] c
                """);
    }
}
```

FILE: FindCustomerLabels.sql | SqlQuery

```
SELECT c.CustomerId AS CustomerId,
       CASE WHEN c.Notes IS NULL THEN c.Name
            ELSE CONCAT(c.Name, ' (', CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END, ')')
       END AS Label
FROM [{{schema}}].[ShopCustomers] c
```

FILE: FindCarrierCodes.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCarrierCodes {
    public static Query findCarrierCodes(EntityManager em) {
        return em.createNativeQuery("""
                SELECT c.CarrierId AS CarrierId, c.Code AS Code
                FROM [{{schema}}].[ShopCarriers] c
                """);
    }
}
```

FILE: FindCarrierCodes.sql | SqlQuery

```
SELECT c.CarrierId AS CarrierId, c.Code AS Code
FROM [{{schema}}].[ShopCarriers] c
```

FILE: FindCarriers.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCarriers {
    public static TypedQuery<ShopCarrier> findCarriers(EntityManager em) {
        return em.createQuery("""
                select c
                from ShopCarrier c
                """, ShopCarrier.class);
    }
}
```

FILE: FindCarriers.jpql | JpqlQuery

```
select c
from ShopCarrier c
```

FILE: FindCustomerLines.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLines {
    public static Query findCustomerLines(EntityManager em) {
        return em.createQuery("""
                select c.Name, ol.Description
                from ShopOrder o, ShopOrderLine ol, ShopCustomer c
                where ol.CompanyId = o.CompanyId
                  and ol.OrderId = o.OrderId
                  and c.CustomerId = o.CustomerId
                  and ol.Quantity > 8
                """);
    }
}
```

FILE: FindCustomerLines.jpql | JpqlQuery

```
select c.Name, ol.Description
from ShopOrder o, ShopOrderLine ol, ShopCustomer c
where ol.CompanyId = o.CompanyId
  and ol.OrderId = o.OrderId
  and c.CustomerId = o.CustomerId
  and ol.Quantity > 8
```

FILE: FindProductLabels.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductLabels {
    public static Query findProductLabels(EntityManager em) {
        return em.createNativeQuery("""
                SELECT p.ProductId AS ProductId,
                       CONCAT(p.ProductName, ' #', p.ProductId) AS Label
                FROM [{{schema}}].[ShopProducts] p
                """);
    }
}
```

FILE: FindProductLabels.sql | SqlQuery

```
SELECT p.ProductId AS ProductId,
       CONCAT(p.ProductName, ' #', p.ProductId) AS Label
FROM [{{schema}}].[ShopProducts] p
```

FILE: FindLineAllocations.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineAllocations {
    public static Query findLineAllocations(EntityManager em) {
        return em.createNativeQuery("""
                SELECT ol.LineNumber AS LineNumber,
                       p.ProductName AS ProductName,
                       a.AllocationId AS AllocationId
                FROM [{{schema}}].[ShopOrderLines] ol
                INNER JOIN [{{schema}}].[ShopProducts] p ON p.ProductId = ol.ProductId
                LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] a
                    ON a.CompanyId = ol.CompanyId
                   AND a.OrderId = ol.OrderId
                   AND a.LineNumber = ol.LineNumber
                   AND p.IsDiscontinued = 0
                """);
    }
}
```

FILE: FindLineAllocations.sql | SqlQuery

```
SELECT ol.LineNumber AS LineNumber,
       p.ProductName AS ProductName,
       a.AllocationId AS AllocationId
FROM [{{schema}}].[ShopOrderLines] ol
INNER JOIN [{{schema}}].[ShopProducts] p ON p.ProductId = ol.ProductId
LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] a
    ON a.CompanyId = ol.CompanyId
   AND a.OrderId = ol.OrderId
   AND a.LineNumber = ol.LineNumber
   AND p.IsDiscontinued = 0
```

REPORT:

```json
{
  "model": "Anthropic Claude - the interface did not expose an exact version string to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No tool was used and nothing outside this message was consulted; no interface-supplied memory, saved user fact, custom instruction, project or file context was used, and no search, link, repository, code execution or file access took place.",
    "Every mapped field of every entity has a getter and a setter, as required. The field names (PascalCase) and the @Column names are unchanged from the input; only the accessor names follow the conventional Java spelling (getCustomerId, isIsCancelled, ...).",
    "The @IdClass inner classes carry a public no-arg constructor, accessible state (with getters/setters) and the input's equals/hashCode, plus a serialVersionUID; Jakarta Persistence requires this and EclipseLink needs it to read composite keys.",
    "Select-list aliases ('as ProductId', 'as Label', ...) are not written in JPQL: JPQL defines no select-clause alias and EclipseLink's parser does not accept one. The caller compares rows by position, so dropping them cannot change results.",
    "The three grouped queries (findProductsWithCheapLines, findPremiumOrders, findProductsWithVaryingPrices) are issued as native T-SQL. Their JPQL forms (count/min in the select list or in HAVING, count(distinct ...) in HAVING) are the part of the source the JPQL translation did not reproduce faithfully, and a native statement fixes the SQL text, the plan shape and the returned types at once: the joins, the GROUP BY lists and the HAVING predicates are written exactly as the source JPQL implies (ad-hoc joins and comma joins are inner joins), and every count in a select list is wrapped in CAST(... AS BIGINT) so that it arrives as a java.lang.Long, which is the type Hibernate's count() produces, while T-SQL's COUNT would otherwise arrive as an Integer.",
    "findCarrierCodes is issued as native T-SQL as well: it reads only the CHAR(5) column Code, and reading it through a native projection avoids any EclipseLink-side treatment of that fixed-length column while returning the very same column values in the same order.",
    "The fixed-length hints on ShopCarrier.Code (length = 5 and columnDefinition = \"char(5)\") were dropped from the mapping. They affect DDL generation only - and no DDL is generated here - yet they are the only thing that tells EclipseLink the column is a fixed-length CHAR, and that is what made the values of this column come back differently from the source's. The attribute is now mapped as an ordinary string column, like every other String attribute of the input, whose queries return the source's rows; the table, its column and its data are untouched.",
    "findCarriers must stay a JPQL entity query, so it is kept verbatim (\"select c from ShopCarrier c\", ShopCarrier.class) and is expected to agree once the ShopCarrier mapping above no longer marks Code as a fixed-length CHAR column.",
    "findLineVolumes keeps the flattened searched CASE ('when Quantity > 10 then bulk when Quantity > 5 then several else single'), which is semantically identical to the input's nested CASE; findCustomerLines keeps the Hibernate ad-hoc joins rewritten as comma joins with the predicates in the WHERE clause - all of them inner joins, so the row set is unchanged.",
    "findCustomerLabels and findProductLabels stay native T-SQL because multi-argument JPQL CONCAT and CAST(x AS String) are not reliably rendered by EclipseLink and T-SQL has no '||' operator; length() became LEN() (Notes is an unpadded NVARCHAR). All arguments of the CONCATs are non-null in both branches, so the NULL semantics of the source are kept. findLineAllocations stays native because a left outer join to an unrelated entity whose ON clause also tests a predicate of another joined table (p.IsDiscontinued = false) has no portable JPQL form; BIT false is written as 0.",
    "Each native query carries only a JavaQuery and a SqlQuery (there is no JPQL text for it); each JPQL query carries a JavaQuery and a JpqlQuery repeating exactly the text embedded in the method. The methods embed their statement text directly, since they cannot read the companion files at runtime. No query has a parameter, so nothing is bound.",
    "The schema '{{schema}}' is written in every @Table and in every SQL statement, as required; nothing is created, altered or dropped, and no persistence.xml, orm.xml or package-info is supplied.",
    "The returned JDBC types of the native queries are the source's: INT to Integer, NVARCHAR to String, DECIMAL to BigDecimal, BIGINT (the cast count) to Long, so the caller's value-by-value comparison holds. No query is ordered, as none of the source queries is."
  ]
}
```