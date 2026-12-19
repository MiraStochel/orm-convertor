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

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Notes", length = 400)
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

FILE: ShopOrderKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderKey implements Serializable {

    private int CompanyId;
    private int OrderId;

    public ShopOrderKey() {
    }

    public ShopOrderKey(int CompanyId, int OrderId) {
        this.CompanyId = CompanyId;
        this.OrderId = OrderId;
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
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopOrderKey)) {
            return false;
        }
        ShopOrderKey other = (ShopOrderKey) o;
        return CompanyId == other.CompanyId && OrderId == other.OrderId;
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

import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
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

FILE: ShopOrderLineKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineKey implements Serializable {

    private int CompanyId;
    private int OrderId;
    private int LineNumber;

    public ShopOrderLineKey() {
    }

    public ShopOrderLineKey(int CompanyId, int OrderId, int LineNumber) {
        this.CompanyId = CompanyId;
        this.OrderId = OrderId;
        this.LineNumber = LineNumber;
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
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopOrderLineKey)) {
            return false;
        }
        ShopOrderLineKey other = (ShopOrderLineKey) o;
        return CompanyId == other.CompanyId
                && OrderId == other.OrderId
                && LineNumber == other.LineNumber;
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

import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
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

    public ShopOrderLineAllocationKey() {
    }

    public ShopOrderLineAllocationKey(int CompanyId, int OrderId, int LineNumber, int AllocationId) {
        this.CompanyId = CompanyId;
        this.OrderId = OrderId;
        this.LineNumber = LineNumber;
        this.AllocationId = AllocationId;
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
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopOrderLineAllocationKey)) {
            return false;
        }
        ShopOrderLineAllocationKey other = (ShopOrderLineAllocationKey) o;
        return CompanyId == other.CompanyId
                && OrderId == other.OrderId
                && LineNumber == other.LineNumber
                && AllocationId == other.AllocationId;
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

    @Column(name = "Notes", length = 400)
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

FILE: ShopProduct.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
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

    @Column(name = "Code", nullable = false, length = 5)
    private String Code;

    @Column(name = "Name", nullable = false, length = 50)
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
        return em.createQuery("SELECT p.ProductId, COUNT(ol.ProductId) FROM ShopProduct p JOIN ShopOrderLine ol ON ol.ProductId = p.ProductId GROUP BY p.ProductId HAVING MIN(ol.UnitPrice) < 100");
    }
}
```

FILE: FindProductsWithCheapLines.jpql | JpqlQuery
```text
SELECT p.ProductId, COUNT(ol.ProductId) FROM ShopProduct p JOIN ShopOrderLine ol ON ol.ProductId = p.ProductId GROUP BY p.ProductId HAVING MIN(ol.UnitPrice) < 100
```

FILE: FindPremiumOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPremiumOrders {

    public static Query findPremiumOrders(EntityManager em) {
        return em.createQuery("SELECT ol.CompanyId, ol.OrderId, COUNT(ol.ProductId) FROM ShopOrderLine ol, ShopProduct p WHERE p.ProductId = ol.ProductId GROUP BY ol.CompanyId, ol.OrderId HAVING MIN(p.UnitPrice) >= 100");
    }
}
```

FILE: FindPremiumOrders.jpql | JpqlQuery
```text
SELECT ol.CompanyId, ol.OrderId, COUNT(ol.ProductId) FROM ShopOrderLine ol, ShopProduct p WHERE p.ProductId = ol.ProductId GROUP BY ol.CompanyId, ol.OrderId HAVING MIN(p.UnitPrice) >= 100
```

FILE: FindProductsWithVaryingPrices.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindProductsWithVaryingPrices {

    public static Query findProductsWithVaryingPrices(EntityManager em) {
        return em.createQuery("SELECT p.ProductId, p.ProductName FROM ShopProduct p JOIN ShopOrderLine ol ON ol.ProductId = p.ProductId GROUP BY p.ProductId, p.ProductName HAVING 1 < COUNT(DISTINCT ol.UnitPrice)");
    }
}
```

FILE: FindProductsWithVaryingPrices.jpql | JpqlQuery
```text
SELECT p.ProductId, p.ProductName FROM ShopProduct p JOIN ShopOrderLine ol ON ol.ProductId = p.ProductId GROUP BY p.ProductId, p.ProductName HAVING 1 < COUNT(DISTINCT ol.UnitPrice)
```

FILE: FindLineVolumes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineVolumes {

    public static Query findLineVolumes(EntityManager em) {
        return em.createQuery("SELECT ol.LineNumber, CASE WHEN ol.Quantity > 10 THEN 'bulk' ELSE CASE WHEN ol.Quantity > 5 THEN 'several' ELSE 'single' END END FROM ShopOrderLine ol");
    }
}
```

FILE: FindLineVolumes.jpql | JpqlQuery
```text
SELECT ol.LineNumber, CASE WHEN ol.Quantity > 10 THEN 'bulk' ELSE CASE WHEN ol.Quantity > 5 THEN 'several' ELSE 'single' END END FROM ShopOrderLine ol
```

FILE: FindCustomerLabels.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLabels {

    public static Query findCustomerLabels(EntityManager em) {
        return em.createQuery("SELECT c.CustomerId, CASE WHEN c.Notes IS NULL THEN c.Name ELSE CONCAT(CONCAT(CONCAT(c.Name, ' ('), CASE WHEN LENGTH(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END), ')') END FROM ShopCustomer c");
    }
}
```

FILE: FindCustomerLabels.jpql | JpqlQuery
```text
SELECT c.CustomerId, CASE WHEN c.Notes IS NULL THEN c.Name ELSE CONCAT(CONCAT(CONCAT(c.Name, ' ('), CASE WHEN LENGTH(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END), ')') END FROM ShopCustomer c
```

FILE: FindCarriers.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCarriers {

    public static TypedQuery<ShopCarrier> findCarriers(EntityManager em) {
        return em.createQuery("SELECT c FROM ShopCarrier c", ShopCarrier.class);
    }
}
```

FILE: FindCarriers.jpql | JpqlQuery
```text
SELECT c FROM ShopCarrier c
```

FILE: FindCustomerLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLines {

    public static Query findCustomerLines(EntityManager em) {
        return em.createQuery("SELECT c.Name, ol.Description FROM ShopOrder o JOIN ShopOrderLine ol ON ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId JOIN ShopCustomer c ON c.CustomerId = o.CustomerId WHERE ol.Quantity > 8");
    }
}
```

FILE: FindCustomerLines.jpql | JpqlQuery
```text
SELECT c.Name, ol.Description FROM ShopOrder o JOIN ShopOrderLine ol ON ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId JOIN ShopCustomer c ON c.CustomerId = o.CustomerId WHERE ol.Quantity > 8
```

FILE: FindTopOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTopOrders {

    public static Query findTopOrders(EntityManager em) {
        return em.createQuery("SELECT ol.CompanyId, ol.OrderId, SUM(ol.Quantity * ol.UnitPrice) AS OrderValue FROM ShopOrderLine ol GROUP BY ol.CompanyId, ol.OrderId ORDER BY OrderValue DESC");
    }
}
```

FILE: FindTopOrders.jpql | JpqlQuery
```text
SELECT ol.CompanyId, ol.OrderId, SUM(ol.Quantity * ol.UnitPrice) AS OrderValue FROM ShopOrderLine ol GROUP BY ol.CompanyId, ol.OrderId ORDER BY OrderValue DESC
```

FILE: FindLineAllocations.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLineAllocations {

    public static Query findLineAllocations(EntityManager em) {
        return em.createQuery("SELECT ol.LineNumber, p.ProductName, a.AllocationId FROM ShopOrderLine ol JOIN ShopProduct p ON p.ProductId = ol.ProductId LEFT JOIN ShopOrderLineAllocation a ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = FALSE");
    }
}
```

FILE: FindLineAllocations.jpql | JpqlQuery
```text
SELECT ol.LineNumber, p.ProductName, a.AllocationId FROM ShopOrderLine ol JOIN ShopProduct p ON p.ProductId = ol.ProductId LEFT JOIN ShopOrderLineAllocation a ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = FALSE
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes keep the PascalCase property names of the input as Java field names, getter and setter names, so the JPQL attribute paths use the same names.",
    "Each entity maps to the table of the same name in schema {{schema}} through @Table; field access is used because the annotations sit on the fields.",
    "Composite keys use @IdClass with a separate public key class per entity (ShopOrderKey, ShopOrderLineKey, ShopOrderLineAllocationKey); these files carry role JavaEntity.",
    "ShopCustomer.CustomerId is IDENTITY-generated; the other keys are assigned by the caller and carry no generation strategy.",
    "No ORM relationships are mapped; foreign-key columns are plain basic columns, and every join in the queries is a JPQL ad-hoc join with an ON clause (JPA 2.1 syntax).",
    "DECIMAL(18,4) maps to BigDecimal with precision 18 and scale 4; DATETIME2(3) maps to LocalDateTime; BIT maps to boolean; CHAR(5) maps to String and keeps the padding the database returns.",
    "Method names are the camelCase form of the query names, for example findCarriers as given in the task; class and file names are the PascalCase query names of the input SQL files, so FindCarriers.java holds class FindCarriers with method findCarriers.",
    "The JPQL text is written as a string literal in each JavaQuery file and, unchanged, in the matching JpqlQuery file; no query reads a file at run time.",
    "Projection queries return jakarta.persistence.Query and are not executed; FindCarriers returns TypedQuery<ShopCarrier>, since it returns entities.",
    "COUNT(*) is written as COUNT(ol.ProductId), a NOT NULL column, which gives the same count; JPQL returns it as Long.",
    "The column alias Value of FindTopOrders is renamed to OrderValue, because VALUE is a reserved word of JPQL; the alias is not part of the row values, and the ORDER BY uses the result variable.",
    "The other column aliases of the source SQL are dropped, because they only name the result columns and rows are compared by position.",
    "The T-SQL string concatenation with + is written as nested two-argument CONCAT calls, because JPQL CONCAT takes two arguments.",
    "LENGTH in JPQL is assumed to be emitted by EclipseLink as LEN on SQL Server, the same function as the source; this was not verified against the EclipseLink SQL Server platform.",
    "The comparison p.IsDiscontinued = FALSE replaces p.IsDiscontinued = 0; the assumption is that EclipseLink prints the boolean false literal as 0 on SQL Server; this was not verified.",
    "FindTopOrders keeps the source ORDER BY without a tie-breaker, so rows with equal totals appear in an order the database chooses, as in the source.",
    "The translation uses no native SQL, so no SqlQuery file is written.",
    "The package is Shop, taken from the namespace of the input.",
    "The code was not compiled or run; the correctness of the mapping and of the JPQL against the database is assumed from the EclipseLink documentation as I know it."
  ]
}
```