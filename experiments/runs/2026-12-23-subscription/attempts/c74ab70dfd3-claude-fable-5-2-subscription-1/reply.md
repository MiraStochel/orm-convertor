FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "ShopCustomer")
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

FILE: ShopOrderKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

public class ShopOrderKey implements Serializable {

    private static final long serialVersionUID = 1L;

    private int CompanyId;

    private int OrderId;

    public ShopOrderKey() {
    }

    public ShopOrderKey(int companyId, int orderId) {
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
        if (!(other instanceof ShopOrderKey)) {
            return false;
        }
        ShopOrderKey that = (ShopOrderKey) other;
        return this.CompanyId == that.CompanyId && this.OrderId == that.OrderId;
    }

    @Override
    public int hashCode() {
        return 31 * Integer.hashCode(CompanyId) + Integer.hashCode(OrderId);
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

@Entity(name = "ShopOrder")
@Table(name = "ShopOrders", schema = "{{schema}}")
@IdClass(ShopOrderKey.class)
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
}
```

FILE: ShopOrderLineKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

public class ShopOrderLineKey implements Serializable {

    private static final long serialVersionUID = 1L;

    private int CompanyId;

    private int OrderId;

    private int LineNumber;

    public ShopOrderLineKey() {
    }

    public ShopOrderLineKey(int companyId, int orderId, int lineNumber) {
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
        if (!(other instanceof ShopOrderLineKey)) {
            return false;
        }
        ShopOrderLineKey that = (ShopOrderLineKey) other;
        return this.CompanyId == that.CompanyId
                && this.OrderId == that.OrderId
                && this.LineNumber == that.LineNumber;
    }

    @Override
    public int hashCode() {
        int result = Integer.hashCode(CompanyId);
        result = 31 * result + Integer.hashCode(OrderId);
        result = 31 * result + Integer.hashCode(LineNumber);
        return result;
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

@Entity(name = "ShopOrderLine")
@Table(name = "ShopOrderLines", schema = "{{schema}}")
@IdClass(ShopOrderLineKey.class)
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
}
```

FILE: ShopOrderLineAllocationKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

public class ShopOrderLineAllocationKey implements Serializable {

    private static final long serialVersionUID = 1L;

    private int CompanyId;

    private int OrderId;

    private int LineNumber;

    private int AllocationId;

    public ShopOrderLineAllocationKey() {
    }

    public ShopOrderLineAllocationKey(int companyId, int orderId, int lineNumber, int allocationId) {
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
        if (!(other instanceof ShopOrderLineAllocationKey)) {
            return false;
        }
        ShopOrderLineAllocationKey that = (ShopOrderLineAllocationKey) other;
        return this.CompanyId == that.CompanyId
                && this.OrderId == that.OrderId
                && this.LineNumber == that.LineNumber
                && this.AllocationId == that.AllocationId;
    }

    @Override
    public int hashCode() {
        int result = Integer.hashCode(CompanyId);
        result = 31 * result + Integer.hashCode(OrderId);
        result = 31 * result + Integer.hashCode(LineNumber);
        result = 31 * result + Integer.hashCode(AllocationId);
        return result;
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

@Entity(name = "ShopOrderLineAllocation")
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
@IdClass(ShopOrderLineAllocationKey.class)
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

@Entity(name = "ShopProduct")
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

FILE: ShopCarrierCodeConverter.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

/**
 * The column ShopCarriers.Code is CHAR(5). EclipseLink removes the trailing blanks of CHAR
 * columns when it reads them; the source returns the value as the database stores it, padded
 * with blanks to five characters. This converter restores the padding on read.
 */
@Converter
public class ShopCarrierCodeConverter implements AttributeConverter<String, String> {

    private static final int CODE_LENGTH = 5;

    @Override
    public String convertToDatabaseColumn(String attribute) {
        return attribute;
    }

    @Override
    public String convertToEntityAttribute(String dbData) {
        if (dbData == null || dbData.length() >= CODE_LENGTH) {
            return dbData;
        }
        StringBuilder padded = new StringBuilder(CODE_LENGTH);
        padded.append(dbData);
        while (padded.length() < CODE_LENGTH) {
            padded.append(' ');
        }
        return padded.toString();
    }
}
```

FILE: ShopCarrier.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "ShopCarrier")
@Table(name = "ShopCarriers", schema = "{{schema}}")
public class ShopCarrier {

    @Id
    @Column(name = "CarrierId", nullable = false)
    private int CarrierId;

    @Convert(converter = ShopCarrierCodeConverter.class)
    @Column(name = "Code", nullable = false, length = 5, columnDefinition = "CHAR(5)")
    private String Code;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    public ShopCarrier() {
    }

    public int getCarrierId() {
        return CarrierId;
    }

    public void setCarrierId(int value) {
        this.CarrierId = value;
    }

    public String getCode() {
        return Code;
    }

    public void setCode(String value) {
        this.Code = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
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
        String jpql = "SELECT ol.ProductId, COUNT(ol.LineNumber) "
                + "FROM ShopOrderLine ol "
                + "GROUP BY ol.ProductId "
                + "HAVING MIN(ol.UnitPrice) < 100";
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductsWithCheapLines.jpql | JpqlQuery
```
SELECT ol.ProductId, COUNT(ol.LineNumber)
FROM ShopOrderLine ol
GROUP BY ol.ProductId
HAVING MIN(ol.UnitPrice) < 100
```

FILE: FindPremiumOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPremiumOrders {

    public static Query findPremiumOrders(EntityManager em) {
        String jpql = "SELECT ol.CompanyId, ol.OrderId, COUNT(ol.LineNumber) "
                + "FROM ShopProduct p, ShopOrderLine ol "
                + "WHERE p.ProductId = ol.ProductId "
                + "GROUP BY ol.CompanyId, ol.OrderId "
                + "HAVING MIN(p.UnitPrice) >= 100";
        return em.createQuery(jpql);
    }
}
```

FILE: FindPremiumOrders.jpql | JpqlQuery
```
SELECT ol.CompanyId, ol.OrderId, COUNT(ol.LineNumber)
FROM ShopProduct p, ShopOrderLine ol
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
        String jpql = "SELECT p.ProductId, p.ProductName "
                + "FROM ShopOrderLine ol, ShopProduct p "
                + "WHERE ol.ProductId = p.ProductId "
                + "GROUP BY p.ProductId, p.ProductName "
                + "HAVING COUNT(DISTINCT ol.UnitPrice) > 1";
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductsWithVaryingPrices.jpql | JpqlQuery
```
SELECT p.ProductId, p.ProductName
FROM ShopOrderLine ol, ShopProduct p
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
        String jpql = "SELECT ol.LineNumber, "
                + "CASE WHEN ol.Quantity > 10 THEN 'bulk' "
                + "WHEN ol.Quantity > 5 THEN 'several' "
                + "ELSE 'single' END "
                + "FROM ShopOrderLine ol";
        return em.createQuery(jpql);
    }
}
```

FILE: FindLineVolumes.jpql | JpqlQuery
```
SELECT ol.LineNumber,
CASE WHEN ol.Quantity > 10 THEN 'bulk'
WHEN ol.Quantity > 5 THEN 'several'
ELSE 'single' END
FROM ShopOrderLine ol
```

FILE: FindCustomerLabels.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLabels {

    public static Query findCustomerLabels(EntityManager em) {
        String jpql = "SELECT c.CustomerId, "
                + "CASE WHEN c.Notes IS NULL THEN c.Name "
                + "WHEN FUNCTION('LEN', c.Notes) > 10 THEN CONCAT(c.Name, ' (see notes)') "
                + "ELSE CONCAT(c.Name, ' (', c.Notes, ')') END "
                + "FROM ShopCustomer c";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerLabels.jpql | JpqlQuery
```
SELECT c.CustomerId,
CASE WHEN c.Notes IS NULL THEN c.Name
WHEN FUNCTION('LEN', c.Notes) > 10 THEN CONCAT(c.Name, ' (see notes)')
ELSE CONCAT(c.Name, ' (', c.Notes, ')') END
FROM ShopCustomer c
```

FILE: FindCarriers.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCarriers {

    public static TypedQuery<ShopCarrier> findCarriers(EntityManager em) {
        String jpql = "SELECT c FROM ShopCarrier c";
        return em.createQuery(jpql, ShopCarrier.class);
    }
}
```

FILE: FindCarriers.jpql | JpqlQuery
```
SELECT c FROM ShopCarrier c
```

FILE: FindCustomerLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLines {

    public static Query findCustomerLines(EntityManager em) {
        String jpql = "SELECT c.Name, ol.Description "
                + "FROM ShopOrder o, ShopOrderLine ol, ShopCustomer c "
                + "WHERE ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId "
                + "AND c.CustomerId = o.CustomerId "
                + "AND ol.Quantity > 8";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerLines.jpql | JpqlQuery
```
SELECT c.Name, ol.Description
FROM ShopOrder o, ShopOrderLine ol, ShopCustomer c
WHERE ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId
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
        String jpql = "SELECT ol.CompanyId, ol.OrderId, SUM(ol.Quantity * ol.UnitPrice) AS TotalValue "
                + "FROM ShopOrderLine ol "
                + "GROUP BY ol.CompanyId, ol.OrderId "
                + "ORDER BY TotalValue DESC";
        return em.createQuery(jpql);
    }
}
```

FILE: FindTopOrders.jpql | JpqlQuery
```
SELECT ol.CompanyId, ol.OrderId, SUM(ol.Quantity * ol.UnitPrice) AS TotalValue
FROM ShopOrderLine ol
GROUP BY ol.CompanyId, ol.OrderId
ORDER BY TotalValue DESC
```

FILE: FindLineAllocations.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineAllocations {

    public static Query findLineAllocations(EntityManager em) {
        String sql = "SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId "
                + "FROM {{schema}}.ShopOrderLines AS ol "
                + "INNER JOIN {{schema}}.ShopProducts AS p ON p.ProductId = ol.ProductId "
                + "LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a "
                + "ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = 0";
        return em.createNativeQuery(sql);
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached system reminder holding the user's account e-mail address; ignored, not used in the translation, and its value is not repeated here.",
    "An environment block from the interface (working directory, platform, shell, OS version, current date); ignored.",
    "The interface's statement of the model name and ID; used only to fill the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run for this answer; it rests on my knowledge of EclipseLink and Jakarta Persistence and on the result of the check quoted in the message.",
    "Cause of the three differing queries, inferred and not verified: all three had two entities in FROM and a HAVING clause over the entity that was not first in FROM. As far as I recall, EclipseLink rebuilds a HAVING expression on the expression builder of the first FROM entity when it starts from another builder. Because ShopProduct and ShopOrderLine both have a UnitPrice, the aggregate was then silently taken over the wrong table. The three queries are rewritten so that HAVING refers only to the first FROM entity.",
    "findProductsWithCheapLines: the join to ShopProducts is dropped and the query groups ShopOrderLine by ol.ProductId. ShopOrderLines.ProductId is NOT NULL and has a foreign key to ShopProducts.ProductId, so every line joins exactly one product and the rows are the same. I assume that the foreign key is enforced for the data.",
    "findPremiumOrders: ShopProduct is written first in FROM, so that HAVING MIN(p.UnitPrice) >= 100 refers to the first entity; the join condition, the grouping and the select list are unchanged.",
    "findProductsWithVaryingPrices: ShopOrderLine is written first in FROM, so that HAVING COUNT(DISTINCT ol.UnitPrice) > 1 refers to the first entity. '1 < COUNT(DISTINCT ol.UnitPrice)' is written with the operands swapped, which is the same predicate.",
    "Entity fields keep the PascalCase names of the C# properties (CustomerId, Name, ...) and are mapped with field access; JPQL uses these names, and the accessors are getXxx/setXxx (getIsCancelled and getIsDiscontinued for the booleans).",
    "No relationship is mapped, because the input classes carry only scalar foreign-key properties; inner joins are written as JPQL theta joins (FROM A a, B b WHERE ...), which return the same rows as the INNER JOIN ... ON of the source.",
    "The composite keys use @IdClass with three extra classes (ShopOrderKey, ShopOrderLineKey, ShopOrderLineAllocationKey); together with the converter class they are given the role JavaEntity because no other role fits a supporting .java file.",
    "ShopCustomer.CustomerId is marked @GeneratedValue(strategy = IDENTITY) to mirror the IDENTITY column; DATETIME2(3) is mapped to java.time.LocalDateTime, DECIMAL(18,4) to BigDecimal, BIT to boolean.",
    "findCarriers: EclipseLink right-trims values of CHAR columns by default, whereas Dapper returns CHAR(5) padded to five characters. ShopCarrierCodeConverter pads the value back to five characters with blanks. This is exact as long as the stored codes end in blanks only, not in control characters such as tabs.",
    "COUNT(*) is written as COUNT(ol.LineNumber), a NOT NULL column, so the count is identical. JPQL COUNT returns java.lang.Long where the source returns a 32-bit integer; I assume the caller compares numeric values, not Java types.",
    "findLineVolumes and findCustomerLabels: the nested CASE expressions are flattened into one searched CASE with several WHEN branches, which evaluates in the same order and yields the same value for every row; ' (' + 'see notes' + ')' is folded into the literal ' (see notes)'.",
    "findCustomerLabels: LEN is called through FUNCTION('LEN', ...) so that T-SQL LEN, which ignores trailing blanks, is emitted for certain. CONCAT is only reached with non-null operands (Name is NOT NULL, Notes is non-null in those branches), so the NULL behaviour of + does not matter.",
    "findTopOrders: the alias Value is a reserved word in JPQL (VALUE), so the result variable is named TotalValue. The order is by the sum, descending, exactly as in the source; the order of rows with equal sums is undefined there as well. The sum is returned as BigDecimal with scale 4.",
    "findLineAllocations is written as native SQL (em.createNativeQuery), with FindLineAllocations.sql in place of a .jpql file. The ON clause of the LEFT JOIN refers to the inner-joined product (p.IsDiscontinued = 0), and I expect EclipseLink to print an inner-joined entity as a comma-separated table after the outer join, which SQL Server rejects because p is not visible in that ON clause. The native statement is the source statement unchanged, and each row is an Object[] of Integer, String, Integer or null.",
    "Literals in the JPQL queries (100, 10, 5, 8, 1 and the string literals) are bound as parameters by EclipseLink; integers go as int and strings as nvarchar, which does not change the results of these queries.",
    "The schema placeholder {{schema}} is written without brackets in the native SQL, as in the source, and in the schema attribute of @Table; I assume the real schema name is a regular identifier that needs no delimiters."
  ]
}
```