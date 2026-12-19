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
    private int CustomerId;

    @Column(name = "Name")
    private String Name;

    @Column(name = "Notes")
    private String Notes;

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int CustomerId) { this.CustomerId = CustomerId; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public String getNotes() { return Notes; }
    public void setNotes(String Notes) { this.Notes = Notes; }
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
@IdClass(ShopOrderKey.class)
public class ShopOrder {

    @Id
    @Column(name = "CompanyId")
    private int CompanyId;

    @Id
    @Column(name = "OrderId")
    private int OrderId;

    @Column(name = "CustomerId")
    private int CustomerId;

    @Column(name = "PlacedAt")
    private LocalDateTime PlacedAt;

    @Column(name = "IsCancelled")
    private boolean IsCancelled;

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int CustomerId) { this.CustomerId = CustomerId; }

    public LocalDateTime getPlacedAt() { return PlacedAt; }
    public void setPlacedAt(LocalDateTime PlacedAt) { this.PlacedAt = PlacedAt; }

    public boolean getIsCancelled() { return IsCancelled; }
    public void setIsCancelled(boolean IsCancelled) { this.IsCancelled = IsCancelled; }
}
```

FILE: ShopOrderKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderKey implements Serializable {

    private int CompanyId;
    private int OrderId;

    public ShopOrderKey() { }

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderKey)) return false;
        ShopOrderKey other = (ShopOrderKey) o;
        return CompanyId == other.CompanyId && OrderId == other.OrderId;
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
@IdClass(ShopOrderLineKey.class)
public class ShopOrderLine {

    @Id
    @Column(name = "CompanyId")
    private int CompanyId;

    @Id
    @Column(name = "OrderId")
    private int OrderId;

    @Id
    @Column(name = "LineNumber")
    private int LineNumber;

    @Column(name = "ProductId")
    private int ProductId;

    @Column(name = "Description")
    private String Description;

    @Column(name = "Quantity")
    private int Quantity;

    @Column(name = "UnitPrice")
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
}
```

FILE: ShopOrderLineKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineKey implements Serializable {

    private int CompanyId;
    private int OrderId;
    private int LineNumber;

    public ShopOrderLineKey() { }

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int LineNumber) { this.LineNumber = LineNumber; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ShopOrderLineKey)) return false;
        ShopOrderLineKey other = (ShopOrderLineKey) o;
        return CompanyId == other.CompanyId && OrderId == other.OrderId && LineNumber == other.LineNumber;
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
@IdClass(ShopOrderLineAllocationKey.class)
public class ShopOrderLineAllocation {

    @Id
    @Column(name = "CompanyId")
    private int CompanyId;

    @Id
    @Column(name = "OrderId")
    private int OrderId;

    @Id
    @Column(name = "LineNumber")
    private int LineNumber;

    @Id
    @Column(name = "AllocationId")
    private int AllocationId;

    @Column(name = "AllocatedQuantity")
    private int AllocatedQuantity;

    @Column(name = "Notes")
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
}
```

FILE: ShopOrderLineAllocationKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineAllocationKey implements Serializable {

    private int CompanyId;
    private int OrderId;
    private int LineNumber;
    private int AllocationId;

    public ShopOrderLineAllocationKey() { }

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
        if (this == o) return true;
        if (!(o instanceof ShopOrderLineAllocationKey)) return false;
        ShopOrderLineAllocationKey other = (ShopOrderLineAllocationKey) o;
        return CompanyId == other.CompanyId && OrderId == other.OrderId
            && LineNumber == other.LineNumber && AllocationId == other.AllocationId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(CompanyId, OrderId, LineNumber, AllocationId);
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
    private int ProductId;

    @Column(name = "ProductName")
    private String ProductName;

    @Column(name = "Sku")
    private String Sku;

    @Column(name = "UnitPrice")
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued")
    private boolean IsDiscontinued;

    public int getProductId() { return ProductId; }
    public void setProductId(int ProductId) { this.ProductId = ProductId; }

    public String getProductName() { return ProductName; }
    public void setProductName(String ProductName) { this.ProductName = ProductName; }

    public String getSku() { return Sku; }
    public void setSku(String Sku) { this.Sku = Sku; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal UnitPrice) { this.UnitPrice = UnitPrice; }

    public boolean getIsDiscontinued() { return IsDiscontinued; }
    public void setIsDiscontinued(boolean IsDiscontinued) { this.IsDiscontinued = IsDiscontinued; }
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
    private int CarrierId;

    @Column(name = "Code")
    private String Code;

    @Column(name = "Name")
    private String Name;

    public int getCarrierId() { return CarrierId; }
    public void setCarrierId(int CarrierId) { this.CarrierId = CarrierId; }

    public String getCode() { return Code; }
    public void setCode(String Code) { this.Code = Code; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
}
```

FILE: FindProductsWithCheapLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithCheapLines {

    public static Query findProductsWithCheapLines(EntityManager em) {
        String jpql = """
            SELECT p.ProductId, COUNT(ol) FROM ShopProduct p, ShopOrderLine ol
            WHERE ol.ProductId = p.ProductId
            GROUP BY p.ProductId
            HAVING MIN(ol.UnitPrice) < 100
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: findProductsWithCheapLines.jpql | JpqlQuery
```jpql
SELECT p.ProductId, COUNT(ol) FROM ShopProduct p, ShopOrderLine ol
WHERE ol.ProductId = p.ProductId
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
        String jpql = """
            SELECT ol.CompanyId, ol.OrderId, COUNT(ol) FROM ShopOrderLine ol, ShopProduct p
            WHERE p.ProductId = ol.ProductId
            GROUP BY ol.CompanyId, ol.OrderId
            HAVING MIN(p.UnitPrice) >= 100
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: findPremiumOrders.jpql | JpqlQuery
```jpql
SELECT ol.CompanyId, ol.OrderId, COUNT(ol) FROM ShopOrderLine ol, ShopProduct p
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
        String jpql = """
            SELECT p.ProductId, p.ProductName FROM ShopProduct p, ShopOrderLine ol
            WHERE ol.ProductId = p.ProductId
            GROUP BY p.ProductId, p.ProductName
            HAVING COUNT(DISTINCT ol.UnitPrice) > 1
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: findProductsWithVaryingPrices.jpql | JpqlQuery
```jpql
SELECT p.ProductId, p.ProductName FROM ShopProduct p, ShopOrderLine ol
WHERE ol.ProductId = p.ProductId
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
        String jpql = """
            SELECT ol.LineNumber,
                   CASE WHEN ol.Quantity > 10 THEN 'bulk'
                        WHEN ol.Quantity > 5 THEN 'several'
                        ELSE 'single'
                   END
            FROM ShopOrderLine ol
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: findLineVolumes.jpql | JpqlQuery
```jpql
SELECT ol.LineNumber,
       CASE WHEN ol.Quantity > 10 THEN 'bulk'
            WHEN ol.Quantity > 5 THEN 'several'
            ELSE 'single'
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
            FROM {{schema}}.ShopCustomers AS c
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: findCustomerLabels.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId,
       CASE WHEN c.Notes IS NULL THEN c.Name
            ELSE c.Name + ' (' + CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END + ')'
       END AS Label
FROM {{schema}}.ShopCustomers AS c
```

FILE: FindCarriers.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCarriers {

    public static TypedQuery<ShopCarrier> findCarriers(EntityManager em) {
        String jpql = """
            SELECT c FROM ShopCarrier c
            """;
        return em.createQuery(jpql, ShopCarrier.class);
    }
}
```

FILE: findCarriers.jpql | JpqlQuery
```jpql
SELECT c FROM ShopCarrier c
```

FILE: FindCustomerLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLines {

    public static Query findCustomerLines(EntityManager em) {
        String jpql = """
            SELECT c.Name, ol.Description FROM ShopOrder o, ShopOrderLine ol, ShopCustomer c
            WHERE ol.CompanyId = o.CompanyId
              AND ol.OrderId = o.OrderId
              AND c.CustomerId = o.CustomerId
              AND ol.Quantity > 8
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: findCustomerLines.jpql | JpqlQuery
```jpql
SELECT c.Name, ol.Description FROM ShopOrder o, ShopOrderLine ol, ShopCustomer c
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
        String jpql = """
            SELECT ol.CompanyId, ol.OrderId, SUM(ol.Quantity * ol.UnitPrice) AS orderValue
            FROM ShopOrderLine ol
            GROUP BY ol.CompanyId, ol.OrderId
            ORDER BY orderValue DESC
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: findTopOrders.jpql | JpqlQuery
```jpql
SELECT ol.CompanyId, ol.OrderId, SUM(ol.Quantity * ol.UnitPrice) AS orderValue
FROM ShopOrderLine ol
GROUP BY ol.CompanyId, ol.OrderId
ORDER BY orderValue DESC
```

FILE: FindLineAllocations.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineAllocations {

    public static Query findLineAllocations(EntityManager em) {
        String jpql = """
            SELECT ol.LineNumber, p.ProductName, a.AllocationId
            FROM ShopOrderLine ol
            JOIN ShopProduct p ON p.ProductId = ol.ProductId
            LEFT JOIN ShopOrderLineAllocation a
                ON a.CompanyId = ol.CompanyId
               AND a.OrderId = ol.OrderId
               AND a.LineNumber = ol.LineNumber
               AND p.IsDiscontinued = FALSE
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: findLineAllocations.jpql | JpqlQuery
```jpql
SELECT ol.LineNumber, p.ProductName, a.AllocationId
FROM ShopOrderLine ol
JOIN ShopProduct p ON p.ProductId = ol.ProductId
LEFT JOIN ShopOrderLineAllocation a
    ON a.CompanyId = ol.CompanyId
   AND a.OrderId = ol.OrderId
   AND a.LineNumber = ol.LineNumber
   AND p.IsDiscontinued = FALSE
```

REPORT:
```json
{
  "model": "Claude (Anthropic model; exact version not stated here)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the plural names used in the SQL (ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopCarriers), each in schema {{schema}}.",
    "Primary keys are taken from the class shapes: ShopCustomer(CustomerId); ShopOrder(CompanyId, OrderId); ShopOrderLine(CompanyId, OrderId, LineNumber); ShopOrderLineAllocation(CompanyId, OrderId, LineNumber, AllocationId); ShopProduct(ProductId); ShopCarrier(CarrierId). Composite keys use @IdClass with separate public key classes ShopOrderKey, ShopOrderLineKey and ShopOrderLineAllocationKey.",
    "Column names equal the C# property names; no relationships (@ManyToOne etc.) are mapped, the joins compare the key columns as in the SQL.",
    "C# DateTime maps to java.time.LocalDateTime, C# decimal to java.math.BigDecimal with the column's default precision, C# bool to boolean; nullability is not enforced by annotations.",
    "Field names keep the C# property names (PascalCase), so JPQL attribute names are PascalCase too. Entity names are the default class names.",
    "Method names are the query names in camelCase (findCarriers, findTopOrders, ...), as the caller refers to them; each Java class is named after its file (FindCarriers.java holds class FindCarriers). JPQL files are named after the method, e.g. findCarriers.jpql; the native SQL file is findCustomerLabels.sql.",
    "COUNT(*) is written as COUNT(entityAlias) in JPQL, which has no COUNT(*); COUNT results come back as Long, not as the int of the SQL, so the caller must compare numerically.",
    "HAVING 1 < COUNT(DISTINCT ol.UnitPrice) is written as COUNT(DISTINCT ol.UnitPrice) > 1, which is the same condition.",
    "The nested CASE of FindLineVolumes is flattened into one CASE with two WHEN branches; the result is identical because Quantity is not null.",
    "FindCustomerLabels stays native T-SQL, because JPQL LENGTH and CONCAT are not guaranteed to produce SQL Server's LEN (which ignores trailing spaces) and '+' concatenation with the same null behaviour.",
    "FindTopOrders orders by a result variable (orderValue), since JPQL ORDER BY does not take aggregate expressions; no tie-breaker is added, so the order of rows with equal Value is undefined, as in the source.",
    "FindLineAllocations uses JPA 2.1 entity joins with ON clauses, including the join condition p.IsDiscontinued = FALSE that references the earlier-joined ShopProduct alias, and assumes EclipseLink translates FALSE to the SQL Server bit value.",
    "The Java query classes inline the JPQL or SQL text in a text block; the separate .jpql and .sql files carry the same text.",
    "No persistence.xml, connection string or other configuration is provided, as requested."
  ]
}
```