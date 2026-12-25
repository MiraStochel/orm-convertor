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
    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "Name", nullable = false)
    private String Name;

    @Column(name = "Notes")
    private String Notes;

    public ShopCustomer() {
    }

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer value) {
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
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Access(AccessType.FIELD)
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

    public ShopOrder() {
    }

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer value) {
        this.CompanyId = value;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer value) {
        this.OrderId = value;
    }

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer value) {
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

    public static class CustomerOrderId implements Serializable {
        private Integer CompanyId;
        private Integer OrderId;

        public CustomerOrderId() {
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;

@Entity
@Access(AccessType.FIELD)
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

    public ShopOrderLine() {
    }

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer value) {
        this.CompanyId = value;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer value) {
        this.OrderId = value;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer value) {
        this.LineNumber = value;
    }

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer value) {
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

    public static class OrderLineId implements Serializable {
        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;

        public OrderLineId() {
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Access(AccessType.FIELD)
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

    public ShopOrderLineAllocation() {
    }

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer value) {
        this.CompanyId = value;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer value) {
        this.OrderId = value;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer value) {
        this.LineNumber = value;
    }

    public Integer getAllocationId() {
        return AllocationId;
    }

    public void setAllocationId(Integer value) {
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

    public static class OrderLineAllocationId implements Serializable {
        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;
        private Integer AllocationId;

        public OrderLineAllocationId() {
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

    public ShopProduct() {
    }

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer value) {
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
    @Column(name = "CarrierId")
    private Integer CarrierId;

    // CHAR(5): EclipseLink right-trims CHAR values when it reads them; the converter
    // restores the blank padding so that the value equals what the database holds.
    @Column(name = "Code", length = 5, nullable = false, columnDefinition = "char(5)")
    @Convert(converter = ShopCarrierCodeConverter.class)
    private String Code;

    @Column(name = "Name", nullable = false)
    private String Name;

    public ShopCarrier() {
    }

    public Integer getCarrierId() {
        return CarrierId;
    }

    public void setCarrierId(Integer value) {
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

FILE: ShopCarrierCodeConverter.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

/**
 * The column ShopCarriers.Code is CHAR(5), so the database always holds five characters,
 * padded with blanks. EclipseLink trims the trailing blanks of CHAR columns when it reads
 * them (its default "should trim strings" setting); this converter pads the value back to
 * the width of the column, which reproduces the stored value exactly.
 */
@Converter
public class ShopCarrierCodeConverter implements AttributeConverter<String, String> {
    private static final int WIDTH = 5;

    public ShopCarrierCodeConverter() {
    }

    @Override
    public String convertToDatabaseColumn(String attribute) {
        return attribute;
    }

    @Override
    public String convertToEntityAttribute(String dbData) {
        if (dbData == null || dbData.length() >= WIDTH) {
            return dbData;
        }
        StringBuilder padded = new StringBuilder(WIDTH);
        padded.append(dbData);
        while (padded.length() < WIDTH) {
            padded.append(' ');
        }
        return padded.toString();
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
        return em.createQuery("""
                select p.ProductId, count(ol.LineNumber)
                from ShopProduct p, ShopOrderLine ol
                where ol.ProductId = p.ProductId
                group by p.ProductId
                having min(ol.UnitPrice) < 100
                """);
    }
}
```

FILE: FindProductsWithCheapLines.jpql | JpqlQuery
```
select p.ProductId, count(ol.LineNumber)
from ShopProduct p, ShopOrderLine ol
where ol.ProductId = p.ProductId
group by p.ProductId
having min(ol.UnitPrice) < 100
```

FILE: FindPremiumOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPremiumOrders {
    public static Query findPremiumOrders(EntityManager em) {
        return em.createQuery("""
                select ol.CompanyId, ol.OrderId, count(ol.LineNumber)
                from ShopOrderLine ol, ShopProduct p
                where p.ProductId = ol.ProductId
                group by ol.CompanyId, ol.OrderId
                having min(p.UnitPrice) >= 100
                """);
    }
}
```

FILE: FindPremiumOrders.jpql | JpqlQuery
```
select ol.CompanyId, ol.OrderId, count(ol.LineNumber)
from ShopOrderLine ol, ShopProduct p
where p.ProductId = ol.ProductId
group by ol.CompanyId, ol.OrderId
having min(p.UnitPrice) >= 100
```

FILE: FindProductsWithVaryingPrices.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithVaryingPrices {
    public static Query findProductsWithVaryingPrices(EntityManager em) {
        return em.createQuery("""
                select p.ProductId, p.ProductName
                from ShopProduct p, ShopOrderLine ol
                where ol.ProductId = p.ProductId
                group by p.ProductId, p.ProductName
                having count(distinct ol.UnitPrice) > 1
                """);
    }
}
```

FILE: FindProductsWithVaryingPrices.jpql | JpqlQuery
```
select p.ProductId, p.ProductName
from ShopProduct p, ShopOrderLine ol
where ol.ProductId = p.ProductId
group by p.ProductId, p.ProductName
having count(distinct ol.UnitPrice) > 1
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
                            else 'single'
                       end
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
            else 'single'
       end
from ShopOrderLine ol
```

FILE: FindCustomerLabels.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLabels {
    public static Query findCustomerLabels(EntityManager em) {
        return em.createQuery("""
                select c.CustomerId,
                       case when c.Notes is null then c.Name
                            when FUNCTION('LEN', c.Notes) > 10 then concat(c.Name, ' (see notes)')
                            else concat(c.Name, ' (', c.Notes, ')')
                       end
                from ShopCustomer c
                """);
    }
}
```

FILE: FindCustomerLabels.jpql | JpqlQuery
```
select c.CustomerId,
       case when c.Notes is null then c.Name
            when FUNCTION('LEN', c.Notes) > 10 then concat(c.Name, ' (see notes)')
            else concat(c.Name, ' (', c.Notes, ')')
       end
from ShopCustomer c
```

FILE: FindCarrierCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCarrierCodes {
    public static Query findCarrierCodes(EntityManager em) {
        return em.createQuery("""
                select c.CarrierId, c.Code
                from ShopCarrier c
                """);
    }
}
```

FILE: FindCarrierCodes.jpql | JpqlQuery
```
select c.CarrierId, c.Code
from ShopCarrier c
```

FILE: FindCarriers.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCarriers {
    public static TypedQuery<ShopCarrier> findCarriers(EntityManager em) {
        return em.createQuery("""
                select c from ShopCarrier c
                """, ShopCarrier.class);
    }
}
```

FILE: FindCarriers.jpql | JpqlQuery
```
select c from ShopCarrier c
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
        return em.createQuery("""
                select p.ProductId, FUNCTION('CONCAT', p.ProductName, ' #', p.ProductId)
                from ShopProduct p
                """);
    }
}
```

FILE: FindProductLabels.jpql | JpqlQuery
```
select p.ProductId, FUNCTION('CONCAT', p.ProductName, ' #', p.ProductId)
from ShopProduct p
```

FILE: FindLineAllocations.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineAllocations {
    public static Query findLineAllocations(EntityManager em) {
        return em.createNativeQuery("""
                SELECT ol.[LineNumber], p.[ProductName], a.[AllocationId]
                FROM [{{schema}}].[ShopOrderLines] ol
                INNER JOIN [{{schema}}].[ShopProducts] p
                    ON p.[ProductId] = ol.[ProductId]
                LEFT OUTER JOIN [{{schema}}].[ShopOrderLineAllocations] a
                    ON a.[CompanyId] = ol.[CompanyId]
                   AND a.[OrderId] = ol.[OrderId]
                   AND a.[LineNumber] = ol.[LineNumber]
                   AND p.[IsDiscontinued] = 0
                """);
    }
}
```

FILE: FindLineAllocations.sql | SqlQuery
```sql
SELECT ol.[LineNumber], p.[ProductName], a.[AllocationId]
FROM [{{schema}}].[ShopOrderLines] ol
INNER JOIN [{{schema}}].[ShopProducts] p
    ON p.[ProductId] = ol.[ProductId]
LEFT OUTER JOIN [{{schema}}].[ShopOrderLineAllocations] a
    ON a.[CompanyId] = ol.[CompanyId]
   AND a.[OrderId] = ol.[OrderId]
   AND a.[LineNumber] = ol.[LineNumber]
   AND p.[IsDiscontinued] = 0
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder supplied by the interface with the user's e-mail address: ignored, not used and not reproduced.",
    "Environment information supplied by the interface (primary working directory, platform, shell, OS version, current date, model name and ID, handling rules for downloaded files): ignored, except the model name, which is used in the field 'model'.",
    "A system instruction naming the agent identity (Claude agent built on Anthropic's Claude Agent SDK): used only for the field 'model'.",
    "No memory, saved fact, custom instruction, project or attached file was used. The interface ran no search and no tool."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on what I know of EclipseLink 5.0.0 and Hibernate 7.4.5.",
    "All entities use field access (made explicit with @Access(AccessType.FIELD)), so the JPQL attribute names are the field names of the input (CustomerId, ProductName, ...). Getters and setters are named get<Field>/set<Field>, also for the boolean fields (getIsCancelled, getIsDiscontinued).",
    "The schema is written unquoted in @Table (schema = \"{{schema}}\") as the input writes it, and as [{{schema}}] in the native SQL. I assume the real schema name is a regular identifier that needs no quoting.",
    "ShopCarriers.Code is CHAR(5). Hibernate returns the blank-padded five-character value; EclipseLink right-trims CHAR columns on read by default and the session may not be reconfigured. ShopCarrierCodeConverter (a JPA AttributeConverter) pads the value back to five characters; it is a no-op if the value already has five. It serves both findCarriers and findCarrierCodes.",
    "ShopCarrierCodeConverter.java is an extra file with role JavaEntity, since no other role fits. I assume the caller lists it in the persistence unit because it is marked @Converter, as the environment description states; EclipseLink needs it listed for @Convert(converter = ...) to resolve.",
    "Hibernate's joins to an unrelated entity (join Entity x on ...) are inner joins in findProductsWithCheapLines, findProductsWithVaryingPrices and findCustomerLines; I rewrote them as standard JPQL comma joins with the join condition in WHERE, which returns the same rows.",
    "findLineAllocations is written as native SQL. Its left join condition references the inner-joined product; EclipseLink prints inner joins in the WHERE clause and the outer join in ANSI form, which I expect to produce T-SQL where the product alias cannot be bound in the ON clause. There is therefore no FindLineAllocations.jpql, only FindLineAllocations.sql. Its rows are Object[] of Integer, String, Integer (null when no allocation is joined).",
    "The select-list aliases (as ProductId, as Lines, ...) are dropped; they do not affect the Object[] rows or the order of their elements.",
    "'having 1 < count(distinct ol.UnitPrice)' is written as 'having count(distinct ol.UnitPrice) > 1', which is equivalent.",
    "The nested CASE expressions in findLineVolumes and findCustomerLabels are flattened into single CASE expressions with several WHEN branches; the results are identical for every input, including the NULL and empty Notes cases.",
    "Hibernate renders length() as T-SQL LEN() on SQL Server (trailing blanks not counted). I wrote FUNCTION('LEN', c.Notes) so that EclipseLink calls the same function regardless of how its platform maps LENGTH.",
    "Hibernate's cast(p.ProductId as String) inside concat is translated as FUNCTION('CONCAT', p.ProductName, ' #', p.ProductId): T-SQL CONCAT converts the INT to the same digit string, and ProductName is NOT NULL, so the labels are equal. This avoids relying on how EclipseLink 5 renders CAST ... AS String for SQL Server.",
    "count(...) returns Long in both Hibernate and EclipseLink; the identifier columns come back as Integer and the string expressions as String.",
    "No query has ORDER BY in the source, so row order is undefined on both sides; I assume the caller compares the rows regardless of order.",
    "EclipseLink binds the JPQL literals as JDBC parameters (its default); with the Microsoft driver they are typed, so the CASE and concatenation expressions return the same strings as Hibernate's inlined literals."
  ]
}
```