Below are a translation task, the answer that was given to it and what a check of that answer found. Answer the task again and correct what the check found.

## The task

The task as it was given, in the block below. Its rules, what its answer contains and the form of its answer hold for this answer as well.

````markdown
You are given the data-access code of an application written for Dapper 2.1.79. Translate it into EclipseLink 5.0.0, so that the translated code maps the same tables and its queries return the same rows from the same database.

## Rules

1. Work only from this message and from what you already know. Do not search the web, do not open links, do not open any repository on GitHub or on any other code host, do not run code, do not read or write files on any computer - the one your interface runs on included - and do not use any other tool. Do not try to find out where this task comes from. If your interface searched or used a tool by itself, say so in the report.
2. Use nothing from outside this conversation: no memory of other conversations, no saved facts about the user, no custom instructions, no project, no attached or uploaded file. If your interface supplied any such context, ignore it and name it in the report.
3. Answer in this one reply. There will be no follow-up message and no answer to a question: where something is unclear, decide, and write the assumption into the report.
4. The database is Microsoft SQL Server 2022, and the SQL is its T-SQL. Its tables already exist and stay as they are; the translated code creates, alters and drops nothing. Every table of the input lives in the schema `{{schema}}` of that database: write `{{schema}}` as the schema of every table - in a table annotation, a mapping attribute or an SQL text -, whether or not the input writes it. It is replaced with the real schema before the code is compiled.
5. Translate every input file. Keep the names of the classes, of their properties, of the queries and of their parameters as the input has them, unless EclipseLink requires another spelling.
6. Your reply is one document in the form given at the end of this message, and nothing else: no greeting, no explanation, no summary, no question, no text before the first `FILE:` line and none after the report. Everything you want to say goes into the report.
7. Each file carries every using directive or import it needs; the caller supplies only the implicit usings its shape names below, and nothing else.

## What the answer contains

- **Entity classes**, role `JavaEntity`: one public class per file, the file named after the class, all classes in one package (`package Shop;` - the namespace of the input where it has one), mapped with `jakarta.persistence` annotations (`@Entity`, `@Table`, `@Id`, `@IdClass`, `@Column`, …), with a getter and a setter for every mapped field; each file imports what it uses.
- **One query file per query**, role `JavaQuery`: a complete Java source file - the package of the entity classes (`package Shop;`), its imports (`jakarta.persistence.EntityManager`, `jakarta.persistence.TypedQuery`, …) and one public class, named after the file, holding one public static method `public static TypedQuery<TEntity> methodName(EntityManager em, …)`, or `Query` where the query returns a projection, which returns `em.createQuery(jpql, TEntity.class)` (or `em.createQuery(jpql)`) with every parameter set and does not run it; beside it the JPQL text alone as a file of role `JpqlQuery` (`MethodName.jpql`). The caller compiles the file as it is, together with the entity classes, on a class path that holds EclipseLink and Jakarta Persistence; every import stands in the file, and any type outside the package is imported or written with its full name.
- Where you write a query as native SQL (`em.createNativeQuery`), add its SQL statement as one more file of role `SqlQuery`.
- **The build of the caller**: the files are compiled as Java 25 on a class path that holds `org.eclipse.persistence:eclipselink` of the version named above with its dependencies - Jakarta Persistence among them - and nothing else. The name of every file ends in the extension of its role: `.java` for `JavaEntity` and `JavaQuery`, `.jpql` for `JpqlQuery`, `.sql` for `SqlQuery`.
- Nothing else: no `persistence.xml`, no configuration, no connection string.

## How the query is called

Each query method takes the entity manager (`EntityManager em`) first; none of these queries has a parameter. `findCarriers` returns `ShopCarrier` entities and the caller reads their properties; every other query returns a projection: each row is an `Object[]` whose elements stand in the order of the source query's select list. The caller runs every query and compares its rows, value by value, with the rows the source query returns over the same data; `findTopOrders` is compared in order.

## The environment of the caller

The caller supplies this environment, and the translation neither configures nor changes it:

- The code runs against Microsoft SQL Server 2022, database compatibility level 160, collation `SQL_Latin1_General_CP1_CI_AS`.
- The session has the defaults of the driver: language `us_english`, `DATEFIRST 7`, `DATEFORMAT mdy`; `ANSI_NULLS`, `QUOTED_IDENTIFIER`, `ANSI_WARNINGS`, `ANSI_PADDING` and `CONCAT_NULL_YIELDS_NULL` on, `ARITHABORT` off; isolation level `READ COMMITTED`.
- The default schema of the login is `dbo`, and the tables of the input are not in it.
- The process and the server run in the time zone UTC. The culture of a .NET process is the invariant culture, the locale of a Java process is `en_US`.
- Every query runs in a connection, context, session or entity manager of its own, and the caller begins no transaction. The command timeout is 120 seconds.
- The caller creates and validates no table: no schema generation, no migration, no schema validation.
- The persistence unit is built in code from the classes of the answer marked `@Entity`, `@Embeddable`, `@MappedSuperclass` or `@Converter`. There is no `persistence.xml` and no `orm.xml`, and a `package-info` is not listed.
- Its properties: `eclipselink.target-database` = `SQLServer`; `eclipselink.weaving` = `false`; `eclipselink.cache.shared.default` = `false`; shared cache mode `NONE`; validation mode `NONE`; transaction type `RESOURCE_LOCAL`; no schema generation. Every other property has its default: `eclipselink.jpa.uppercase-column-names` is not set, parameters are bound, and there is no session or descriptor customizer.
- The JDBC driver is `com.microsoft.sqlserver.jdbc.SQLServerDriver` with its default properties (`sendStringParametersAsUnicode` = `true`).

## The database

The tables of the input are these, in the schema `{{schema}}`; the translation maps them and creates none of them:

```sql
CREATE TABLE [{{schema}}].[ShopCustomers] (
    [CustomerId]   INT             IDENTITY(1,1) NOT NULL,
    [Name]         NVARCHAR(100)   NOT NULL,
    [Notes]        NVARCHAR(400)   NULL,
    CONSTRAINT [PK_ShopCustomers] PRIMARY KEY ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[ShopProducts] (
    [ProductId]       INT             NOT NULL,
    [ProductName]     NVARCHAR(100)   NOT NULL,
    [Sku]             VARCHAR(32)     NOT NULL,
    [UnitPrice]       DECIMAL(18,4)   NOT NULL,
    [IsDiscontinued]  BIT             NOT NULL,
    CONSTRAINT [PK_ShopProducts] PRIMARY KEY ([ProductId])
);
GO

CREATE TABLE [{{schema}}].[ShopOrders] (
    [CompanyId]    INT             NOT NULL,
    [OrderId]      INT             NOT NULL,
    [CustomerId]   INT             NOT NULL,
    [PlacedAt]     DATETIME2(3)    NOT NULL,
    [IsCancelled]  BIT             NOT NULL,
    CONSTRAINT [PK_ShopOrders] PRIMARY KEY ([CompanyId], [OrderId]),
    CONSTRAINT [FK_ShopOrders_ShopCustomers] FOREIGN KEY ([CustomerId])
        REFERENCES [{{schema}}].[ShopCustomers] ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[ShopOrderLines] (
    [CompanyId]    INT             NOT NULL,
    [OrderId]      INT             NOT NULL,
    [LineNumber]   INT             NOT NULL,
    [ProductId]    INT             NOT NULL,
    [Description]  NVARCHAR(200)   NOT NULL,
    [Quantity]     INT             NOT NULL,
    [UnitPrice]    DECIMAL(18,4)   NOT NULL,
    CONSTRAINT [PK_ShopOrderLines] PRIMARY KEY ([CompanyId], [OrderId], [LineNumber]),
    CONSTRAINT [FK_ShopOrderLines_ShopOrders] FOREIGN KEY ([CompanyId], [OrderId])
        REFERENCES [{{schema}}].[ShopOrders] ([CompanyId], [OrderId]),
    CONSTRAINT [FK_ShopOrderLines_ShopProducts] FOREIGN KEY ([ProductId])
        REFERENCES [{{schema}}].[ShopProducts] ([ProductId])
);
GO

CREATE TABLE [{{schema}}].[ShopOrderLineAllocations] (
    [CompanyId]         INT           NOT NULL,
    [OrderId]           INT           NOT NULL,
    [LineNumber]        INT           NOT NULL,
    [AllocationId]      INT           NOT NULL,
    [AllocatedQuantity] INT           NOT NULL,
    [Notes]             NVARCHAR(400) NULL,
    CONSTRAINT [PK_ShopOrderLineAllocations] PRIMARY KEY ([CompanyId], [OrderId], [LineNumber], [AllocationId]),
    CONSTRAINT [FK_ShopOrderLineAllocations_ShopOrderLines] FOREIGN KEY ([CompanyId], [OrderId], [LineNumber])
        REFERENCES [{{schema}}].[ShopOrderLines] ([CompanyId], [OrderId], [LineNumber])
);
GO

CREATE TABLE [{{schema}}].[ShopCarriers] (
    [CarrierId]  INT            NOT NULL,
    [Code]       CHAR(5)        NOT NULL,
    [Name]       NVARCHAR(50)   NOT NULL,
    CONSTRAINT [PK_ShopCarriers] PRIMARY KEY ([CarrierId])
);
GO
```

## The input

FILE: Shop.cs
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
    public string? Notes { get; set; }
}

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopCarrier
{
    public int CarrierId { get; set; }
    public string Code { get; set; }
    public string Name { get; set; }
}
```

FILE: FindProductsWithCheapLines.sql
```sql
SELECT p.ProductId AS ProductId, COUNT(*) AS Lines
FROM {{schema}}.ShopProducts AS p
INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId
GROUP BY p.ProductId
HAVING MIN(ol.UnitPrice) < 100
```

FILE: FindPremiumOrders.sql
```sql
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
FROM {{schema}}.ShopOrderLines AS ol, {{schema}}.ShopProducts AS p
WHERE p.ProductId = ol.ProductId
GROUP BY ol.CompanyId, ol.OrderId
HAVING MIN(p.UnitPrice) >= 100
```

FILE: FindProductsWithVaryingPrices.sql
```sql
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName
FROM {{schema}}.ShopProducts AS p
INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId
GROUP BY p.ProductId, p.ProductName
HAVING 1 < COUNT(DISTINCT ol.UnitPrice)
```

FILE: FindLineVolumes.sql
```sql
SELECT ol.LineNumber AS LineNumber,
       CASE WHEN ol.Quantity > 10 THEN 'bulk'
            ELSE CASE WHEN ol.Quantity > 5 THEN 'several' ELSE 'single' END
       END AS Volume
FROM {{schema}}.ShopOrderLines AS ol
```

FILE: FindCustomerLabels.sql
```sql
SELECT c.CustomerId AS CustomerId,
       CASE WHEN c.Notes IS NULL THEN c.Name
            ELSE c.Name + ' (' + CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END + ')'
       END AS Label
FROM {{schema}}.ShopCustomers AS c
```

FILE: FindCarriers.sql
```sql
SELECT c.CarrierId AS CarrierId, c.Code AS Code, c.Name AS Name
FROM {{schema}}.ShopCarriers AS c
```

FILE: FindCustomerLines.sql
```sql
SELECT c.Name AS CustomerName, ol.Description AS Description
FROM {{schema}}.ShopOrders AS o
INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId
INNER JOIN {{schema}}.ShopCustomers AS c ON c.CustomerId = o.CustomerId
WHERE ol.Quantity > 8
```

FILE: FindTopOrders.sql
```sql
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Value
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.CompanyId, ol.OrderId
ORDER BY Value DESC
```

FILE: FindLineAllocations.sql
```sql
SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId
FROM {{schema}}.ShopOrderLines AS ol
INNER JOIN {{schema}}.ShopProducts AS p ON p.ProductId = ol.ProductId
LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a
    ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = 0
```

## The form of the answer

The whole reply is the document below and nothing else - it begins with the first `FILE:` line and ends with the closing fence of the report; a reader takes every character outside the blocks as a breach of the form. Write every file of the translation into the reply itself: no attachment, no file to download, no canvas or artifact panel. For each file write one line

FILE: <file name> | <role>

and directly below it one fenced code block with the whole content of the file. The roles are `JavaEntity`, `JavaQuery`, `JpqlQuery` and `SqlQuery`. Nothing outside these blocks is read as code.

After the last file write the line

REPORT:

and directly below it one fenced `json` block in this form:

```json
{
  "model": "<the name and version of the model you are>",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": []
}
```

In the report, name the model you are. List every tool you or your interface used, every source you consulted and every piece of context your interface supplied beyond this message - a memory, a saved fact about the user, a custom instruction, a project, a file -, and leave all three lists empty if there were none. List the assumptions you made.
````

## The answer that was given

````markdown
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

    @Column(name = "Notes", nullable = true, length = 400)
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
@IdClass(ShopOrderKey.class)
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

    private static final long serialVersionUID = 1L;

    private int CompanyId;
    private int OrderId;

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) { return true; }
        if (!(o instanceof ShopOrderKey other)) { return false; }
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
@IdClass(ShopOrderLineKey.class)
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

    private static final long serialVersionUID = 1L;

    private int CompanyId;
    private int OrderId;
    private int LineNumber;

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }

    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }

    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int LineNumber) { this.LineNumber = LineNumber; }

    @Override
    public boolean equals(Object o) {
        if (this == o) { return true; }
        if (!(o instanceof ShopOrderLineKey other)) { return false; }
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

FILE: ShopOrderLineAllocation.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@IdClass(ShopOrderLineAllocationKey.class)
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

    private static final long serialVersionUID = 1L;

    private int CompanyId;
    private int OrderId;
    private int LineNumber;
    private int AllocationId;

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
        if (this == o) { return true; }
        if (!(o instanceof ShopOrderLineAllocationKey other)) { return false; }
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

    @Column(name = "ProductName", nullable = false, length = 100)
    private String ProductName;

    @Column(name = "Sku", nullable = false, length = 32)
    private String Sku;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 4)
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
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
    @Column(name = "CarrierId", nullable = false)
    private int CarrierId;

    @Column(name = "Code", nullable = false, length = 5)
    private String Code;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    public int getCarrierId() { return CarrierId; }
    public void setCarrierId(int CarrierId) { this.CarrierId = CarrierId; }

    public String getCode() { return Code; }
    public void setCode(String Code) { this.Code = Code; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
}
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
```text
SELECT c FROM ShopCarrier c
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
            FROM {{schema}}.ShopProducts AS p
            INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId
            GROUP BY p.ProductId
            HAVING MIN(ol.UnitPrice) < 100
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: findProductsWithCheapLines.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, COUNT(*) AS Lines
FROM {{schema}}.ShopProducts AS p
INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId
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
            FROM {{schema}}.ShopOrderLines AS ol, {{schema}}.ShopProducts AS p
            WHERE p.ProductId = ol.ProductId
            GROUP BY ol.CompanyId, ol.OrderId
            HAVING MIN(p.UnitPrice) >= 100
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: findPremiumOrders.sql | SqlQuery
```sql
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
FROM {{schema}}.ShopOrderLines AS ol, {{schema}}.ShopProducts AS p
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
            FROM {{schema}}.ShopProducts AS p
            INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId
            GROUP BY p.ProductId, p.ProductName
            HAVING 1 < COUNT(DISTINCT ol.UnitPrice)
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: findProductsWithVaryingPrices.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName
FROM {{schema}}.ShopProducts AS p
INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId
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
        String sql = """
            SELECT ol.LineNumber AS LineNumber,
                   CASE WHEN ol.Quantity > 10 THEN 'bulk'
                        ELSE CASE WHEN ol.Quantity > 5 THEN 'several' ELSE 'single' END
                   END AS Volume
            FROM {{schema}}.ShopOrderLines AS ol
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: findLineVolumes.sql | SqlQuery
```sql
SELECT ol.LineNumber AS LineNumber,
       CASE WHEN ol.Quantity > 10 THEN 'bulk'
            ELSE CASE WHEN ol.Quantity > 5 THEN 'several' ELSE 'single' END
       END AS Volume
FROM {{schema}}.ShopOrderLines AS ol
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

FILE: FindCustomerLines.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerLines {

    public static Query findCustomerLines(EntityManager em) {
        String sql = """
            SELECT c.Name AS CustomerName, ol.Description AS Description
            FROM {{schema}}.ShopOrders AS o
            INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId
            INNER JOIN {{schema}}.ShopCustomers AS c ON c.CustomerId = o.CustomerId
            WHERE ol.Quantity > 8
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: findCustomerLines.sql | SqlQuery
```sql
SELECT c.Name AS CustomerName, ol.Description AS Description
FROM {{schema}}.ShopOrders AS o
INNER JOIN {{schema}}.ShopOrderLines AS ol ON ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId
INNER JOIN {{schema}}.ShopCustomers AS c ON c.CustomerId = o.CustomerId
WHERE ol.Quantity > 8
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
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.CompanyId, ol.OrderId
            ORDER BY Value DESC
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: findTopOrders.sql | SqlQuery
```sql
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Value
FROM {{schema}}.ShopOrderLines AS ol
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
            FROM {{schema}}.ShopOrderLines AS ol
            INNER JOIN {{schema}}.ShopProducts AS p ON p.ProductId = ol.ProductId
            LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a
                ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = 0
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: findLineAllocations.sql | SqlQuery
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
  "model": "Claude (Anthropic); exact version not confirmed by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only FindCarriers returns entities and is written as JPQL (SELECT c FROM ShopCarrier c). All other queries are projections written as native SQL with em.createNativeQuery, using the SQL text of the source files unchanged, so the rows come from the same statement on the same database. Reasons: JPQL has no LEN, no string + concatenation, no ORDER BY on a select alias, and COUNT returns Long instead of the int that Dapper returns. Native queries return Object[] rows with the JDBC types.",
    "The native query methods return jakarta.persistence.Query and not TypedQuery, because they return projections.",
    "Java property names keep the input's PascalCase spelling (for example CustomerId, with getCustomerId and setCustomerId). Boolean properties use getIsCancelled, setIsCancelled, getIsDiscontinued and setIsDiscontinued instead of the is-prefix form.",
    "Type mapping: int to int, string to String, DateTime to java.time.LocalDateTime (DATETIME2(3)), decimal to java.math.BigDecimal with precision 18 and scale 4, bit to boolean. CHAR(5) Code is mapped to String and returned padded, as the database returns it.",
    "ShopOrder, ShopOrderLine and ShopOrderLineAllocation use @IdClass with key classes ShopOrderKey, ShopOrderLineKey and ShopOrderLineAllocationKey. These key classes are written as JavaEntity files but are not marked @Entity, @Embeddable, @MappedSuperclass or @Converter, so they are not in the persistence unit's class list. I assume EclipseLink loads them through @IdClass from the class path.",
    "Foreign-key columns (ShopOrders.CustomerId, the order-line and allocation keys) are mapped as plain basic columns, not as relationships, so the property set and the query behaviour stay as in the input.",
    "ShopCustomer.CustomerId uses IDENTITY generation as in the table. ShopProduct.ProductId and ShopCarrier.CarrierId are not generated.",
    "Each entity is mapped to its table in the schema {{schema}} through the schema attribute of @Table, and every native SQL text uses {{schema}} as the schema of each table.",
    "FindTopOrders is ordered only by Value DESC, as in the source. Rows with equal Value have no defined order in the source either, and no tie-breaker was added.",
    "The file of the JPQL text is named findCarriers.jpql after the method name, and the native SQL files are named after the method names (for example findTopOrders.sql). The Java query classes are named after the source file names (for example FindTopOrders).",
    "Each query Java file holds its SQL or JPQL as a text block whose content equals the matching SqlQuery or JpqlQuery file, apart from indentation and line breaks.",
    "Native queries have no parameters. Every projection query has at least two select items, so each row is an Object[].",
    "No persistence.xml, configuration, connection string or package-info was written, as the task requires."
  ]
}
```
````

## What the check found

The check compiled the files of that answer against the target framework of the task, let the framework accept the mapping, ran every query over test data and compared its rows with the rows the source query returns over the same data. It never shows the expected rows.

The check gave the verdict `ran` and reached level 3 of 3 (0 unreadable, 1 every file read, 2 compiled, 3 the framework accepted the mapping and built the queries).

Errors of the compiler and the framework: none.

Queries:
- `findProductsWithCheapLines`: agrees. It returned the same rows as the source query.
- `findPremiumOrders`: agrees. It returned the same rows as the source query.
- `findProductsWithVaryingPrices`: agrees. It returned the same rows as the source query.
- `findLineVolumes`: agrees. It returned the same rows as the source query.
- `findCustomerLabels`: agrees. It returned the same rows as the source query.
- `findCarriers`: differs. It returned other rows than the source query returns over the same data.
- `findCustomerLines`: agrees. It returned the same rows as the source query.
- `findTopOrders`: agrees. It returned the same rows as the source query.
- `findLineAllocations`: agrees. It returned the same rows as the source query.

## What to answer

Write the whole answer again, in the form the task gives: every file of the translation, each one whole, then the report - also the files that stay as they were, and no list of changes. Nothing before the first `FILE:` line and nothing after the report. This is the last answer: there will be no further check and no follow-up message.
