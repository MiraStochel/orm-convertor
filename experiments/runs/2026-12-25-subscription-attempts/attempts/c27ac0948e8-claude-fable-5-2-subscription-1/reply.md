FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Access(AccessType.FIELD)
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

FILE: ShopOrderPK.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderPK implements Serializable {

    private static final long serialVersionUID = 1L;

    private int CompanyId;
    private int OrderId;

    public ShopOrderPK() {
    }

    public ShopOrderPK(int companyId, int orderId) {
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
        if (!(other instanceof ShopOrderPK)) {
            return false;
        }
        ShopOrderPK that = (ShopOrderPK) other;
        return CompanyId == that.CompanyId && OrderId == that.OrderId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(CompanyId, OrderId);
    }
}
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Access(AccessType.FIELD)
@IdClass(ShopOrderPK.class)
@Table(name = "ShopOrders", schema = "{{schema}}")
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

FILE: ShopOrderLinePK.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLinePK implements Serializable {

    private static final long serialVersionUID = 1L;

    private int CompanyId;
    private int OrderId;
    private int LineNumber;

    public ShopOrderLinePK() {
    }

    public ShopOrderLinePK(int companyId, int orderId, int lineNumber) {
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
        if (!(other instanceof ShopOrderLinePK)) {
            return false;
        }
        ShopOrderLinePK that = (ShopOrderLinePK) other;
        return CompanyId == that.CompanyId && OrderId == that.OrderId && LineNumber == that.LineNumber;
    }

    @Override
    public int hashCode() {
        return Objects.hash(CompanyId, OrderId, LineNumber);
    }
}
```

FILE: ShopOrderLine.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Access(AccessType.FIELD)
@IdClass(ShopOrderLinePK.class)
@Table(name = "ShopOrderLines", schema = "{{schema}}")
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

FILE: ShopOrderLineAllocationPK.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineAllocationPK implements Serializable {

    private static final long serialVersionUID = 1L;

    private int CompanyId;
    private int OrderId;
    private int LineNumber;
    private int AllocationId;

    public ShopOrderLineAllocationPK() {
    }

    public ShopOrderLineAllocationPK(int companyId, int orderId, int lineNumber, int allocationId) {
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
        if (!(other instanceof ShopOrderLineAllocationPK)) {
            return false;
        }
        ShopOrderLineAllocationPK that = (ShopOrderLineAllocationPK) other;
        return CompanyId == that.CompanyId
                && OrderId == that.OrderId
                && LineNumber == that.LineNumber
                && AllocationId == that.AllocationId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(CompanyId, OrderId, LineNumber, AllocationId);
    }
}
```

FILE: ShopOrderLineAllocation.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Access(AccessType.FIELD)
@IdClass(ShopOrderLineAllocationPK.class)
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Access(AccessType.FIELD)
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
 * EclipseLink right-trims the values of CHAR columns when it reads them (DatabasePlatform.shouldTrimStrings
 * is true by default), whereas the source returns the blank-padded CHAR(5) value. This converter restores
 * the padding of ShopCarriers.Code to its fixed length of 5 characters.
 */
@Converter
public class ShopCarrierCodeConverter implements AttributeConverter<String, String> {

    private static final int FIXED_LENGTH = 5;

    public ShopCarrierCodeConverter() {
    }

    @Override
    public String convertToDatabaseColumn(String attribute) {
        return attribute;
    }

    @Override
    public String convertToEntityAttribute(String dbData) {
        if (dbData == null) {
            return null;
        }
        if (dbData.length() >= FIXED_LENGTH) {
            return dbData;
        }
        StringBuilder padded = new StringBuilder(FIXED_LENGTH);
        padded.append(dbData);
        while (padded.length() < FIXED_LENGTH) {
            padded.append(' ');
        }
        return padded.toString();
    }
}
```

FILE: ShopCarrier.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Access(AccessType.FIELD)
@Table(name = "ShopCarriers", schema = "{{schema}}")
public class ShopCarrier {

    @Id
    @Column(name = "CarrierId", nullable = false)
    private int CarrierId;

    @Convert(converter = ShopCarrierCodeConverter.class)
    @Column(name = "Code", nullable = false, length = 5)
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
        String jpql = "SELECT p.ProductId, COUNT(ol.LineNumber) "
                + "FROM ShopProduct p, ShopOrderLine ol "
                + "WHERE ol.ProductId = p.ProductId "
                + "GROUP BY p.ProductId "
                + "HAVING MIN(ol.UnitPrice) < 100";
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductsWithCheapLines.jpql | JpqlQuery
```
SELECT p.ProductId, COUNT(ol.LineNumber)
FROM ShopProduct p, ShopOrderLine ol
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
        String jpql = "SELECT ol.CompanyId, ol.OrderId, COUNT(ol.LineNumber) "
                + "FROM ShopOrderLine ol, ShopProduct p "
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
FROM ShopOrderLine ol, ShopProduct p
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
                + "FROM ShopProduct p, ShopOrderLine ol "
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
FROM ShopProduct p, ShopOrderLine ol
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
                + "ELSE CONCAT(CONCAT(CONCAT(c.Name, ' ('), c.Notes), ')') END "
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
            ELSE CONCAT(CONCAT(CONCAT(c.Name, ' ('), c.Notes), ')') END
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
                + "WHERE ol.CompanyId = o.CompanyId "
                + "AND ol.OrderId = o.OrderId "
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
        String jpql = "SELECT ol.CompanyId, ol.OrderId, SUM(ol.Quantity * ol.UnitPrice) AS orderValue "
                + "FROM ShopOrderLine ol "
                + "GROUP BY ol.CompanyId, ol.OrderId "
                + "ORDER BY orderValue DESC";
        return em.createQuery(jpql);
    }
}
```

FILE: FindTopOrders.jpql | JpqlQuery
```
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
        String sql = "SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId "
                + "FROM {{schema}}.ShopOrderLines AS ol "
                + "INNER JOIN {{schema}}.ShopProducts AS p ON p.ProductId = ol.ProductId "
                + "LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a "
                + "ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId "
                + "AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = 0";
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
    "A system reminder from the interface with the user's e-mail address; ignored and not reproduced.",
    "Environment information from the interface (primary working directory, platform, shell, OS version, current date, model name); ignored except for the model name reported above.",
    "A system instruction stating that I am a Claude agent built on Anthropic's Claude Agent SDK."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of EclipseLink 5.0.0, Jakarta Persistence 3.2 and SQL Server.",
    "Entities use field access and keep the PascalCase property names of the input as field names (JPQL paths are therefore written p.ProductId, ol.UnitPrice, ...); getters and setters are getXxx/setXxx, including getIsCancelled and getIsDiscontinued for the boolean properties.",
    "Type mapping: int -> int, bool -> boolean, decimal -> java.math.BigDecimal, DateTime (DATETIME2(3)) -> java.time.LocalDateTime, string -> String.",
    "Three id classes (ShopOrderPK, ShopOrderLinePK, ShopOrderLineAllocationPK) were added for the composite keys and one converter (ShopCarrierCodeConverter); they have the role JavaEntity because there is no other role for Java support classes. The id classes carry no annotation and are referenced only through @IdClass.",
    "ShopCustomers.CustomerId is mapped with GenerationType.IDENTITY; foreign keys stay plain scalar columns as in the input, no relationship is mapped.",
    "FindCarriers: EclipseLink right-trims CHAR values on read by default, while the source returns the blank-padded CHAR(5) value. The converter pads Code back to 5 characters. This assumes the stored codes do not end in control characters below U+0020, which EclipseLink's trim would also remove and padding with spaces would not restore.",
    "FindLineAllocations is a native query with the source SQL unchanged. Its LEFT JOIN ... ON refers to a third table (p.IsDiscontinued = 0); I expect EclipseLink to print the inner join in the WHERE clause and the outer join in the FROM clause, which gives SQL that SQL Server rejects. It therefore has an .sql file and no .jpql file.",
    "COUNT(*) is written as COUNT(ol.LineNumber), a NOT NULL column of the inner-joined rows, to avoid EclipseLink's special handling of COUNT over an entity with a composite key. JPQL COUNT returns Long where the source returns int; I assume the caller compares numbers by value.",
    "Inner joins are written as comma joins with the join condition in WHERE; this returns the same rows as the INNER JOIN ... ON of the source.",
    "FindProductsWithVaryingPrices: 'HAVING 1 < COUNT(DISTINCT ol.UnitPrice)' is written as 'COUNT(DISTINCT ol.UnitPrice) > 1'.",
    "FindLineVolumes and FindCustomerLabels: the nested CASE expressions are flattened into one CASE with several WHEN branches, which is logically identical; in FindCustomerLabels the branch ' (' + 'see notes' + ')' is folded into the literal ' (see notes)'.",
    "FindCustomerLabels: T-SQL LEN is called through FUNCTION('LEN', ...) so that its semantics (trailing blanks ignored) are certain; string concatenation uses nested two-argument CONCAT, and no NULL can reach it because Notes is non-null in those branches and Name is NOT NULL.",
    "EclipseLink may send JPQL literals as bound parameters (strings as NVARCHAR) or inline them; both give the same values.",
    "FindTopOrders: the alias Value is renamed to orderValue because VALUE is a reserved identifier in JPQL. The ordering is the same single key (the sum, descending) as the source; the order of rows with equal sums is undefined in the source and is not fixed here either.",
    "The projections return Object[] rows in the order of the source select list: Integer for INT columns, String for character columns, BigDecimal for the SUM, Long for COUNT, and null for AllocationId where the outer join finds no row."
  ]
}
```