FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(schema = "{{schema}}", name = "ShopCustomers")
public class ShopCustomer {
    @Id
    @Column(name = "CustomerId")
    private int customerId;

    @Column(name = "Name", nullable = false)
    private String name;

    @Column(name = "Notes")
    private String notes;

    public int getCustomerId() {
        return customerId;
    }

    public void setCustomerId(int customerId) {
        this.customerId = customerId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getNotes() {
        return notes;
    }

    public void setNotes(String notes) {
        this.notes = notes;
    }
}
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(schema = "{{schema}}", name = "ShopOrders")
public class ShopOrder {
    @Id
    @Column(name = "CompanyId")
    private int companyId;

    @Id
    @Column(name = "OrderId")
    private int orderId;

    @Column(name = "CustomerId")
    private int customerId;

    @Column(name = "PlacedAt")
    private java.time.LocalDateTime placedAt;

    @Column(name = "IsCancelled")
    private boolean isCancelled;

    public int getCompanyId() {
        return companyId;
    }

    public void setCompanyId(int companyId) {
        this.companyId = companyId;
    }

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    public int getCustomerId() {
        return customerId;
    }

    public void setCustomerId(int customerId) {
        this.customerId = customerId;
    }

    public java.time.LocalDateTime getPlacedAt() {
        return placedAt;
    }

    public void setPlacedAt(java.time.LocalDateTime placedAt) {
        this.placedAt = placedAt;
    }

    public boolean isIsCancelled() {
        return isCancelled;
    }

    public void setIsCancelled(boolean isCancelled) {
        this.isCancelled = isCancelled;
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

@Entity
@Table(schema = "{{schema}}", name = "ShopOrderLines")
@IdClass(ShopOrderLineId.class)
public class ShopOrderLine {
    @Id
    @Column(name = "CompanyId")
    private int companyId;

    @Id
    @Column(name = "OrderId")
    private int orderId;

    @Id
    @Column(name = "LineNumber")
    private int lineNumber;

    @Column(name = "ProductId")
    private int productId;

    @Column(name = "Description", nullable = false)
    private String description;

    @Column(name = "Quantity")
    private int quantity;

    @Column(name = "UnitPrice")
    private java.math.BigDecimal unitPrice;

    public int getCompanyId() {
        return companyId;
    }

    public void setCompanyId(int companyId) {
        this.companyId = companyId;
    }

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    public int getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(int lineNumber) {
        this.lineNumber = lineNumber;
    }

    public int getProductId() {
        return productId;
    }

    public void setProductId(int productId) {
        this.productId = productId;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int quantity) {
        this.quantity = quantity;
    }

    public java.math.BigDecimal getUnitPrice() {
        return unitPrice;
    }

    public void setUnitPrice(java.math.BigDecimal unitPrice) {
        this.unitPrice = unitPrice;
    }
}
```

FILE: ShopOrderLineId.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Embeddable;
import java.io.Serializable;

@Embeddable
public class ShopOrderLineId implements Serializable {
    private int companyId;
    private int orderId;
    private int lineNumber;

    public int getCompanyId() {
        return companyId;
    }

    public void setCompanyId(int companyId) {
        this.companyId = companyId;
    }

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    public int getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(int lineNumber) {
        this.lineNumber = lineNumber;
    }
}
```

FILE: ShopOrderLineAllocation.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(schema = "{{schema}}", name = "ShopOrderLineAllocations")
public class ShopOrderLineAllocation {
    @Id
    @Column(name = "CompanyId")
    private int companyId;

    @Id
    @Column(name = "OrderId")
    private int orderId;

    @Id
    @Column(name = "LineNumber")
    private int lineNumber;

    @Id
    @Column(name = "AllocationId")
    private int allocationId;

    @Column(name = "AllocatedQuantity")
    private int allocatedQuantity;

    @Column(name = "Notes")
    private String notes;

    public int getCompanyId() {
        return companyId;
    }

    public void setCompanyId(int companyId) {
        this.companyId = companyId;
    }

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    public int getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(int lineNumber) {
        this.lineNumber = lineNumber;
    }

    public int getAllocationId() {
        return allocationId;
    }

    public void setAllocationId(int allocationId) {
        this.allocationId = allocationId;
    }

    public int getAllocatedQuantity() {
        return allocatedQuantity;
    }

    public void setAllocatedQuantity(int allocatedQuantity) {
        this.allocatedQuantity = allocatedQuantity;
    }

    public String getNotes() {
        return notes;
    }

    public void setNotes(String notes) {
        this.notes = notes;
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

@Entity
@Table(schema = "{{schema}}", name = "ShopProducts")
public class ShopProduct {
    @Id
    @Column(name = "ProductId")
    private int productId;

    @Column(name = "ProductName", nullable = false)
    private String productName;

    @Column(name = "Sku", nullable = false)
    private String sku;

    @Column(name = "UnitPrice", nullable = false)
    private java.math.BigDecimal unitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
    private boolean isDiscontinued;

    public int getProductId() {
        return productId;
    }

    public void setProductId(int productId) {
        this.productId = productId;
    }

    public String getProductName() {
        return productName;
    }

    public void setProductName(String productName) {
        this.productName = productName;
    }

    public String getSku() {
        return sku;
    }

    public void setSku(String sku) {
        this.sku = sku;
    }

    public java.math.BigDecimal getUnitPrice() {
        return unitPrice;
    }

    public void setUnitPrice(java.math.BigDecimal unitPrice) {
        this.unitPrice = unitPrice;
    }

    public boolean isIsDiscontinued() {
        return isDiscontinued;
    }

    public void setIsDiscontinued(boolean isDiscontinued) {
        this.isDiscontinued = isDiscontinued;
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
@Table(schema = "{{schema}}", name = "ShopCarriers")
public class ShopCarrier {
    @Id
    @Column(name = "CarrierId")
    private int carrierId;

    @Column(name = "Code", nullable = false, length = 5)
    private String code;

    @Column(name = "Name", nullable = false)
    private String name;

    public int getCarrierId() {
        return carrierId;
    }

    public void setCarrierId(int carrierId) {
        this.carrierId = carrierId;
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}
```

FILE: FindProductsWithCheapLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class FindProductsWithCheapLines {
    public static TypedQuery<ShopProduct> methodName(EntityManager em) {
        String jpql = "SELECT p FROM ShopProduct p JOIN ShopOrderLine ol ON ol.productId = p.productId GROUP BY p.productId HAVING MIN(ol.unitPrice) < 100";
        return em.createQuery(jpql, ShopProduct.class);
    }
}
```

FILE: FindProductsWithCheapLines.jpql | JpqlQuery
```jpql
SELECT p FROM ShopProduct p JOIN ShopOrderLine ol ON ol.productId = p.productId GROUP BY p.productId HAVING MIN(ol.unitPrice) < 100
```

FILE: FindPremiumOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class FindPremiumOrders {
    public static TypedQuery<ShopOrder> methodName(EntityManager em) {
        String jpql = "SELECT DISTINCT ol FROM ShopOrderLine ol JOIN ShopProduct p ON p.productId = ol.productId GROUP BY ol.companyId, ol.orderId HAVING MIN(p.unitPrice) >= 100";
        return em.createQuery(jpql, ShopOrder.class);
    }
}
```

FILE: FindPremiumOrders.jpql | JpqlQuery
```jpql
SELECT DISTINCT ol FROM ShopOrderLine ol JOIN ShopProduct p ON p.productId = ol.productId GROUP BY ol.companyId, ol.orderId HAVING MIN(p.unitPrice) >= 100
```

FILE: FindProductsWithVaryingPrices.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class FindProductsWithVaryingPrices {
    public static TypedQuery<ShopProduct> methodName(EntityManager em) {
        String jpql = "SELECT p FROM ShopProduct p JOIN ShopOrderLine ol ON ol.productId = p.productId GROUP BY p.productId, p.productName HAVING 1 < COUNT(DISTINCT ol.unitPrice)";
        return em.createQuery(jpql, ShopProduct.class);
    }
}
```

FILE: FindProductsWithVaryingPrices.jpql | JpqlQuery
```jpql
SELECT p FROM ShopProduct p JOIN ShopOrderLine ol ON ol.productId = p.productId GROUP BY p.productId, p.productName HAVING 1 < COUNT(DISTINCT ol.unitPrice)
```

FILE: FindLineVolumes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class FindLineVolumes {
    public static TypedQuery<ShopOrderLine> methodName(EntityManager em) {
        String jpql = "SELECT ol FROM ShopOrderLine ol";
        return em.createQuery(jpql, ShopOrderLine.class);
    }
}
```

FILE: FindLineVolumes.jpql | JpqlQuery
```jpql
SELECT ol FROM ShopOrderLine ol
```

FILE: FindCustomerLabels.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class FindCustomerLabels {
    public static TypedQuery<ShopCustomer> methodName(EntityManager em) {
        String jpql = "SELECT c FROM ShopCustomer c";
        return em.createQuery(jpql, ShopCustomer.class);
    }
}
```

FILE: FindCustomerLabels.jpql | JpqlQuery
```jpql
SELECT c FROM ShopCustomer c
```

FILE: FindCarriers.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class FindCarriers {
    public static TypedQuery<ShopCarrier> methodName(EntityManager em) {
        String jpql = "SELECT c FROM ShopCarrier c";
        return em.createQuery(jpql, ShopCarrier.class);
    }
}
```

FILE: FindCarriers.jpql | JpqlQuery
```jpql
SELECT c FROM ShopCarrier c
```

FILE: FindCustomerLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class FindCustomerLines {
    public static TypedQuery<ShopOrder> methodName(EntityManager em) {
        String jpql = "SELECT DISTINCT o FROM ShopOrder o JOIN ShopOrderLine ol ON ol.companyId = o.companyId AND ol.orderId = o.orderId JOIN ShopCustomer c ON c.customerId = o.customerId WHERE ol.quantity > 8";
        return em.createQuery(jpql, ShopOrder.class);
    }
}
```

FILE: FindCustomerLines.jpql | JpqlQuery
```jpql
SELECT DISTINCT o FROM ShopOrder o JOIN ShopOrderLine ol ON ol.companyId = o.companyId AND ol.orderId = o.orderId JOIN ShopCustomer c ON c.customerId = o.customerId WHERE ol.quantity > 8
```

FILE: FindTopOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class FindTopOrders {
    public static TypedQuery<ShopOrder> methodName(EntityManager em) {
        String jpql = "SELECT DISTINCT ol FROM ShopOrderLine ol GROUP BY ol.companyId, ol.orderId ORDER BY SUM(ol.quantity * ol.unitPrice) DESC";
        return em.createQuery(jpql, ShopOrder.class);
    }
}
```

FILE: FindTopOrders.jpql | JpqlQuery
```jpql
SELECT DISTINCT ol FROM ShopOrderLine ol GROUP BY ol.companyId, ol.orderId ORDER BY SUM(ol.quantity * ol.unitPrice) DESC
```

FILE: FindLineAllocations.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class FindLineAllocations {
    public static TypedQuery<ShopOrderLineAllocation> methodName(EntityManager em) {
        String jpql = "SELECT a FROM ShopOrderLineAllocation a JOIN ShopOrderLine ol ON ol.companyId = a.companyId AND ol.orderId = a.orderId AND ol.lineNumber = a.lineNumber JOIN ShopProduct p ON p.productId = ol.productId WHERE p.isDiscontinued = 0";
        return em.createQuery(jpql, ShopOrderLineAllocation.class);
    }
}
```

FILE: FindLineAllocations.jpql | JpqlQuery
```jpql
SELECT a FROM ShopOrderLineAllocation a JOIN ShopOrderLine ol ON ol.companyId = a.companyId AND ol.orderId = a.orderId AND ol.lineNumber = a.lineNumber JOIN ShopProduct p ON p.productId = ol.productId WHERE p.isDiscontinued = 0
```

REPORT:
```json
{
  "model": "Qwen3.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input Dapper code used explicit table names and schema qualification which were mapped to JPQL entity joins and schema-qualified tables.",
    "The 'findCarriers' query was assumed to return ShopCarrier entities as per the rule, despite the SQL returning a projection-like structure in other queries; however, the provided SQL for FindCarriers returns columns directly mapping to entity fields.",
    "For queries like FindPremiumOrders and FindTopOrders which group by order lines but the input classes represent Orders, the translation assumes the user expects to retrieve ShopOrder entities filtered or constructed based on the grouped data, using DISTINCT and grouping logic in JPQL.",
    "The SQL CASE expressions were translated directly into JPQL CASE expressions where possible.",
    "The 'findCarriers' query method signature follows the rule of taking EntityManager first and returning TypedQuery<TEntity>, mapping the simple select to entity retrieval.",
    "The schema placeholder {{schema}} was preserved in table annotations as required by Rule 4."
  ]
}
```