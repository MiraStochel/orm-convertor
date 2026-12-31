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

    @Column(name = "Name", nullable = false, length = 100, columnDefinition = "NVARCHAR(100)")
    private String Name;

    @Column(name = "Notes", length = 400, columnDefinition = "NVARCHAR(400)")
    private String Notes;

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int CustomerId) {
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
    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Column(name = "ProductName", nullable = false, length = 100, columnDefinition = "NVARCHAR(100)")
    private String ProductName;

    @Column(name = "Sku", nullable = false, length = 32, columnDefinition = "VARCHAR(32)")
    private String Sku;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued", nullable = false, columnDefinition = "BIT")
    private boolean IsDiscontinued;

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int ProductId) {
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

    public boolean getIsDiscontinued() {
        return IsDiscontinued;
    }

    public void setIsDiscontinued(boolean IsDiscontinued) {
        this.IsDiscontinued = IsDiscontinued;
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
import java.time.LocalDateTime;

@Entity
@Table(name = "ShopOrders", schema = "{{schema}}")
@IdClass(ShopOrderId.class)
public class ShopOrder {
    @Id
    @Column(name = "CompanyId", nullable = false)
    private int CompanyId;

    @Id
    @Column(name = "OrderId", nullable = false)
    private int OrderId;

    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "PlacedAt", nullable = false, columnDefinition = "DATETIME2(3)")
    private LocalDateTime PlacedAt;

    @Column(name = "IsCancelled", nullable = false, columnDefinition = "BIT")
    private boolean IsCancelled;

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int CompanyId) {
        this.CompanyId = CompanyId;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int OrderId) {
        this.OrderId = OrderId;
    }

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int CustomerId) {
        this.CustomerId = CustomerId;
    }

    public LocalDateTime getPlacedAt() {
        return PlacedAt;
    }

    public void setPlacedAt(LocalDateTime PlacedAt) {
        this.PlacedAt = PlacedAt;
    }

    public boolean getIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean IsCancelled) {
        this.IsCancelled = IsCancelled;
    }
}
```

FILE: ShopOrderId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderId implements Serializable {
    private static final long serialVersionUID = 1L;

    public int CompanyId;
    public int OrderId;

    public ShopOrderId() {
    }

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int CompanyId) {
        this.CompanyId = CompanyId;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int OrderId) {
        this.OrderId = OrderId;
    }

    @Override
    public boolean equals(Object other) {
        return other instanceof ShopOrderId id
                && CompanyId == id.CompanyId
                && OrderId == id.OrderId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(CompanyId, OrderId);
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
import java.math.BigDecimal;

@Entity
@Table(name = "ShopOrderLines", schema = "{{schema}}")
@IdClass(ShopOrderLineId.class)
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

    @Column(name = "Description", nullable = false, length = 200, columnDefinition = "NVARCHAR(200)")
    private String Description;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal UnitPrice;

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int CompanyId) {
        this.CompanyId = CompanyId;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int OrderId) {
        this.OrderId = OrderId;
    }

    public int getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(int LineNumber) {
        this.LineNumber = LineNumber;
    }

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int ProductId) {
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
}
```

FILE: ShopOrderLineId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineId implements Serializable {
    private static final long serialVersionUID = 1L;

    public int CompanyId;
    public int OrderId;
    public int LineNumber;

    public ShopOrderLineId() {
    }

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int CompanyId) {
        this.CompanyId = CompanyId;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int OrderId) {
        this.OrderId = OrderId;
    }

    public int getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(int LineNumber) {
        this.LineNumber = LineNumber;
    }

    @Override
    public boolean equals(Object other) {
        return other instanceof ShopOrderLineId id
                && CompanyId == id.CompanyId
                && OrderId == id.OrderId
                && LineNumber == id.LineNumber;
    }

    @Override
    public int hashCode() {
        return Objects.hash(CompanyId, OrderId, LineNumber);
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

@Entity
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
@IdClass(ShopOrderLineAllocationId.class)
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

    @Column(name = "Notes", length = 400, columnDefinition = "NVARCHAR(400)")
    private String Notes;

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int CompanyId) {
        this.CompanyId = CompanyId;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int OrderId) {
        this.OrderId = OrderId;
    }

    public int getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(int LineNumber) {
        this.LineNumber = LineNumber;
    }

    public int getAllocationId() {
        return AllocationId;
    }

    public void setAllocationId(int AllocationId) {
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
}
```

FILE: ShopOrderLineAllocationId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineAllocationId implements Serializable {
    private static final long serialVersionUID = 1L;

    public int CompanyId;
    public int OrderId;
    public int LineNumber;
    public int AllocationId;

    public ShopOrderLineAllocationId() {
    }

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int CompanyId) {
        this.CompanyId = CompanyId;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int OrderId) {
        this.OrderId = OrderId;
    }

    public int getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(int LineNumber) {
        this.LineNumber = LineNumber;
    }

    public int getAllocationId() {
        return AllocationId;
    }

    public void setAllocationId(int AllocationId) {
        this.AllocationId = AllocationId;
    }

    @Override
    public boolean equals(Object other) {
        return other instanceof ShopOrderLineAllocationId id
                && CompanyId == id.CompanyId
                && OrderId == id.OrderId
                && LineNumber == id.LineNumber
                && AllocationId == id.AllocationId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(CompanyId, OrderId, LineNumber, AllocationId);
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
    @Column(name = "CarrierId", nullable = false)
    private int CarrierId;

    @Column(name = "Code", nullable = false, length = 5, columnDefinition = "CHAR(5)")
    private String Code;

    @Column(name = "Name", nullable = false, length = 50, columnDefinition = "NVARCHAR(50)")
    private String Name;

    public int getCarrierId() {
        return CarrierId;
    }

    public void setCarrierId(int CarrierId) {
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
        String sql = """
                SELECT p.ProductId AS ProductId, COUNT(*) AS Lines
                FROM [{{schema}}].[ShopProducts] AS p
                INNER JOIN [{{schema}}].[ShopOrderLines] AS ol ON ol.ProductId = p.ProductId
                GROUP BY p.ProductId
                HAVING MIN(ol.UnitPrice) < 100
                """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindProductsWithCheapLines.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, COUNT(*) AS Lines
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
        String sql = """
                SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
                FROM [{{schema}}].[ShopOrderLines] AS ol, [{{schema}}].[ShopProducts] AS p
                WHERE p.ProductId = ol.ProductId
                GROUP BY ol.CompanyId, ol.OrderId
                HAVING MIN(p.UnitPrice) >= 100
                """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindPremiumOrders.sql | SqlQuery
```sql
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
FROM [{{schema}}].[ShopOrderLines] AS ol, [{{schema}}].[ShopProducts] AS p
WHERE p.ProductId = ol.ProductId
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
        String sql = """
                SELECT p.ProductId AS ProductId, p.ProductName AS ProductName
                FROM [{{schema}}].[ShopProducts] AS p
                INNER JOIN [{{schema}}].[ShopOrderLines] AS ol ON ol.ProductId = p.ProductId
                GROUP BY p.ProductId, p.ProductName
                HAVING 1 < COUNT(DISTINCT ol.UnitPrice)
                """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindProductsWithVaryingPrices.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName
FROM [{{schema}}].[ShopProducts] AS p
INNER JOIN [{{schema}}].[ShopOrderLines] AS ol ON ol.ProductId = p.ProductId
GROUP BY p.ProductId, p.ProductName
HAVING 1 < COUNT(DISTINCT ol.UnitPrice)
```

FILE: FindLineVolumes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineVolumes {
    public static Query findLineVolumes(EntityManager em) {
        String jpql = """
                SELECT ol.LineNumber,
                       CASE WHEN ol.Quantity > 10 THEN 'bulk'
                            ELSE CASE WHEN ol.Quantity > 5 THEN 'several' ELSE 'single' END
                       END
                FROM ShopOrderLine ol
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindLineVolumes.jpql | JpqlQuery
```jpql
SELECT ol.LineNumber,
       CASE WHEN ol.Quantity > 10 THEN 'bulk'
            ELSE CASE WHEN ol.Quantity > 5 THEN 'several' ELSE 'single' END
       END
FROM ShopOrderLine ol
```

FILE: FindCustomerLabels.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLabels {
    public static Query findCustomerLabels(EntityManager em) {
        String sql = """
                SELECT c.CustomerId AS CustomerId,
                       CASE WHEN c.Notes IS NULL THEN c.Name
                            ELSE c.Name + ' (' + CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END + ')'
                       END AS Label
                FROM [{{schema}}].[ShopCustomers] AS c
                """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindCustomerLabels.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId,
       CASE WHEN c.Notes IS NULL THEN c.Name
            ELSE c.Name + ' (' + CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END + ')'
       END AS Label
FROM [{{schema}}].[ShopCustomers] AS c
```

FILE: FindCarriers.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCarriers {
    public static TypedQuery<ShopCarrier> findCarriers(EntityManager em) {
        String jpql = """
                SELECT c
                FROM ShopCarrier c
                """;
        return em.createQuery(jpql, ShopCarrier.class);
    }
}
```

FILE: FindCarriers.jpql | JpqlQuery
```jpql
SELECT c
FROM ShopCarrier c
```

FILE: FindCustomerLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLines {
    public static Query findCustomerLines(EntityManager em) {
        String jpql = """
                SELECT c.Name, ol.Description
                FROM ShopOrder o, ShopOrderLine ol, ShopCustomer c
                WHERE ol.CompanyId = o.CompanyId
                  AND ol.OrderId = o.OrderId
                  AND c.CustomerId = o.CustomerId
                  AND ol.Quantity > 8
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerLines.jpql | JpqlQuery
```jpql
SELECT c.Name, ol.Description
FROM ShopOrder o, ShopOrderLine ol, ShopCustomer c
WHERE ol.CompanyId = o.CompanyId
  AND ol.OrderId = o.OrderId
  AND c.CustomerId = o.CustomerId
  AND ol.Quantity > 8
```

FILE: FindTopOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTopOrders {
    public static Query findTopOrders(EntityManager em) {
        String sql = """
                SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Value
                FROM [{{schema}}].[ShopOrderLines] AS ol
                GROUP BY ol.CompanyId, ol.OrderId
                ORDER BY Value DESC
                """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindTopOrders.sql | SqlQuery
```sql
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Value
FROM [{{schema}}].[ShopOrderLines] AS ol
GROUP BY ol.CompanyId, ol.OrderId
ORDER BY Value DESC
```

FILE: FindLineAllocations.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineAllocations {
    public static Query findLineAllocations(EntityManager em) {
        String sql = """
                SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId
                FROM [{{schema}}].[ShopOrderLines] AS ol
                INNER JOIN [{{schema}}].[ShopProducts] AS p ON p.ProductId = ol.ProductId
                LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] AS a
                    ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = 0
                """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindLineAllocations.sql | SqlQuery
```sql
SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId
FROM [{{schema}}].[ShopOrderLines] AS ol
INNER JOIN [{{schema}}].[ShopProducts] AS p ON p.ProductId = ol.ProductId
LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] AS a
    ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = 0
```

REPORT:
```json
{
  "model": "GPT-6 (Codex, exact model revision unavailable)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied Codex operating and style instructions, tool and skill descriptions, agent settings, sandbox permissions, previously approved command prefixes, and workspace metadata including the working directory, shell, date and time zone. I ignored these as sources for the translation."
  ],
  "assumptions": [
    "The caller replaces {{schema}} with a schema name usable directly in EclipseLink table annotations and inside SQL Server bracket-delimited identifiers.",
    "The caller uses the lower-camel-case method names specified in the request and the PascalCase query class names derived from the input filenames.",
    "The three public IdClass files use the JavaEntity role. EclipseLink discovers them through the corresponding entity annotations.",
    "Each native query has a matching SqlQuery file. Each JPQL query has a matching JpqlQuery file. JPQL resolves schemas through the entity mappings.",
    "Native SQL preserves SQL Server COUNT result types, decimal arithmetic, LEN and concatenation behavior, and the placement of the discontinued-product condition in the outer join.",
    "ShopCarrier.Code retains the CHAR(5) value supplied by the JDBC driver, including trailing padding.",
    "FindTopOrders preserves the source ordering by descending Value. SQL Server may return tied rows in different relative orders across executions because the source specifies no tie-breaker.",
    "The translation was reviewed without compiling or executing it, as requested."
  ]
}
```