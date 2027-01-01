You are given the data-access code of an application written for Dapper 2.1.79. Translate it into Hibernate ORM 7.4.5.Final, so that the translated code maps the same tables and its queries return the same rows from the same database.

## Rules

1. Work only from this message and from what you already know. Do not search the web, do not open links, do not open any repository on GitHub or on any other code host, do not run code, do not read or write files on any computer - the one your interface runs on included - and do not use any other tool. Do not try to find out where this task comes from. If your interface searched or used a tool by itself, say so in the report.
2. Use nothing from outside this conversation: no memory of other conversations, no saved facts about the user, no custom instructions, no project, no attached or uploaded file. If your interface supplied any such context, ignore it and name it in the report.
3. Answer in this one reply. There will be no follow-up message and no answer to a question: where something is unclear, decide, and write the assumption into the report.
4. The database is Microsoft SQL Server 2022, and the SQL is its T-SQL. Its tables already exist and stay as they are; the translated code creates, alters and drops nothing. Every table of the input lives in the schema `{{schema}}` of that database: write `{{schema}}` as the schema of every table - in a table annotation, a mapping attribute or an SQL text -, whether or not the input writes it. It is replaced with the real schema before the code is compiled.
5. Translate every input file. Keep the names of the classes, of their properties, of the queries and of their parameters as the input has them, unless Hibernate ORM requires another spelling.
6. Your reply is one document in the form given at the end of this message, and nothing else: no greeting, no explanation, no summary, no question, no text before the first `FILE:` line and none after the report. Everything you want to say goes into the report.
7. Each file carries every using directive or import it needs; the caller supplies only the implicit usings its shape names below, and nothing else.

## What the answer contains

- **Entity classes**, role `JavaEntity`: one public class per file, the file named after the class, all classes in one package (`package Shop;` - the namespace of the input where it has one), mapped with `jakarta.persistence` annotations (`@Entity`, `@Table`, `@Id`, `@IdClass`, `@Column`, …), with a getter and a setter for every mapped field; each file imports what it uses.
- **One query file per query**, role `JavaQuery`: a complete Java source file - the package of the entity classes (`package Shop;`), its imports (`jakarta.persistence.EntityManager`, `jakarta.persistence.TypedQuery`, …) and one public class, named after the file, holding one public static method `public static TypedQuery<TEntity> methodName(EntityManager em, …)`, or `Query` where the query returns a projection, which returns `em.createQuery(jpql, TEntity.class)` (or `em.createQuery(jpql)`) with every parameter set and does not run it; beside it the JPQL text alone as a file of role `JpqlQuery` (`MethodName.jpql`). The caller compiles the file as it is, together with the entity classes, on a class path that holds Hibernate ORM and Jakarta Persistence; every import stands in the file, and any type outside the package is imported or written with its full name.
- Where you write a query as native SQL (`em.createNativeQuery`), add its SQL statement as one more file of role `SqlQuery`.
- **The build of the caller**: the files are compiled as Java 25 on a class path that holds `org.hibernate.orm:hibernate-core` of the version named above with its dependencies - Jakarta Persistence among them - and nothing else. The name of every file ends in the extension of its role: `.java` for `JavaEntity` and `JavaQuery`, `.jpql` for `JpqlQuery`, `.sql` for `SqlQuery`.
- Nothing else: no `persistence.xml`, no configuration, no connection string.

## How the query is called

Each query method takes the entity manager (`EntityManager em`) first; none of these queries has a parameter. Every query returns a projection: each row is an `Object[]` whose elements stand in the order of the source query's select list. The caller runs every query and compares its rows, value by value, with the rows the source query returns over the same data.

## The environment of the caller

The caller supplies this environment, and the translation neither configures nor changes it:

- The code runs against Microsoft SQL Server 2022, database compatibility level 160, collation `SQL_Latin1_General_CP1_CI_AS`.
- The session has the defaults of the driver: language `us_english`, `DATEFIRST 7`, `DATEFORMAT mdy`; `ANSI_NULLS`, `QUOTED_IDENTIFIER`, `ANSI_WARNINGS`, `ANSI_PADDING` and `CONCAT_NULL_YIELDS_NULL` on, `ARITHABORT` off; isolation level `READ COMMITTED`.
- The default schema of the login is `dbo`, and the tables of the input are not in it.
- The process and the server run in the time zone UTC. The culture of a .NET process is the invariant culture, the locale of a Java process is `en_US`.
- Every query runs in a connection, context, session or entity manager of its own, and the caller begins no transaction. The command timeout is 120 seconds.
- The caller creates and validates no table: no schema generation, no migration, no schema validation.
- The persistence unit is built in code from the classes of the answer marked `@Entity`, `@Embeddable`, `@MappedSuperclass` or `@Converter`. There is no `persistence.xml` and no `orm.xml`, and a `package-info` is not listed.
- Its properties: `hibernate.dialect` = `org.hibernate.dialect.SQLServerDialect`, which takes the version 16.0 from the connection; `hibernate.hbm2ddl.auto` = `none`; `jakarta.persistence.schema-generation.database.action` = `none`; shared cache mode `NONE`; validation mode `NONE`; transaction type `RESOURCE_LOCAL`. Every other property has its default: the default implicit and physical naming strategies; `hibernate.globally_quoted_identifiers`, `hibernate.auto_quote_keyword` and `hibernate.use_nationalized_character_data` off; no query cache.
- The classes are not enhanced, neither at build time nor at load time.
- The JDBC driver is `com.microsoft.sqlserver.jdbc.SQLServerDriver` with its default properties (`sendStringParametersAsUnicode` = `true`).

## Examples

A worked example of the same translation, over other tables and other classes: the tables, the source files and the whole answer, in the form given at the end of this message. It shows the form of an answer and is no part of the input: translate none of it.

The tables of the example:

```sql
CREATE TABLE [{{schema}}].[Shippers] (
    [ShipperId]  INT             IDENTITY(1,1) NOT NULL,
    [FullName]   NVARCHAR(100)   NOT NULL,
    [Remarks]    NVARCHAR(400)   NULL,
    CONSTRAINT [PK_Shippers] PRIMARY KEY ([ShipperId])
);
GO
CREATE TABLE [{{schema}}].[Cargoes] (
    [CargoId]      INT             NOT NULL,
    [CargoName]    NVARCHAR(100)   NOT NULL,
    [TariffCode]   VARCHAR(32)     NOT NULL,
    [Rate]         DECIMAL(18,4)   NOT NULL,
    [IsHazardous]  BIT             NOT NULL,
    CONSTRAINT [PK_Cargoes] PRIMARY KEY ([CargoId])
);
GO
CREATE TABLE [{{schema}}].[Voyages] (
    [PortId]      INT            NOT NULL,
    [VoyageId]    INT            NOT NULL,
    [ShipperId]   INT            NOT NULL,
    [DepartedAt]  DATETIME2(3)   NOT NULL,
    [IsAborted]   BIT            NOT NULL,
    CONSTRAINT [PK_Voyages] PRIMARY KEY ([PortId], [VoyageId]),
    CONSTRAINT [FK_Voyages_Shippers] FOREIGN KEY ([ShipperId])
        REFERENCES [{{schema}}].[Shippers] ([ShipperId])
);
GO
CREATE TABLE [{{schema}}].[Containers] (
    [PortId]      INT             NOT NULL,
    [VoyageId]    INT             NOT NULL,
    [SlotNumber]  INT             NOT NULL,
    [CargoId]     INT             NOT NULL,
    [Contents]    NVARCHAR(200)   NOT NULL,
    [Pieces]      INT             NOT NULL,
    [Weight]      DECIMAL(18,4)   NOT NULL,
    CONSTRAINT [PK_Containers] PRIMARY KEY ([PortId], [VoyageId], [SlotNumber]),
    CONSTRAINT [FK_Containers_Voyages] FOREIGN KEY ([PortId], [VoyageId])
        REFERENCES [{{schema}}].[Voyages] ([PortId], [VoyageId]),
    CONSTRAINT [FK_Containers_Cargoes] FOREIGN KEY ([CargoId])
        REFERENCES [{{schema}}].[Cargoes] ([CargoId])
);
GO
```

Its source files, written for Dapper:

FILE: Harbour.cs
```csharp
using System;

namespace Harbour;

public class Shipper
{
    public int ShipperId { get; set; }
    public string FullName { get; set; }
    public string? Remarks { get; set; }
}

public class Voyage
{
    public int PortId { get; set; }
    public int VoyageId { get; set; }
    public int ShipperId { get; set; }
    public DateTime DepartedAt { get; set; }
    public bool IsAborted { get; set; }
}

public class Container
{
    public int PortId { get; set; }
    public int VoyageId { get; set; }
    public int SlotNumber { get; set; }
    public int CargoId { get; set; }
    public string Contents { get; set; }
    public int Pieces { get; set; }
    public decimal Weight { get; set; }
}

public class Cargo
{
    public int CargoId { get; set; }
    public string CargoName { get; set; }
    public string TariffCode { get; set; }
    public decimal Rate { get; set; }
    public bool IsHazardous { get; set; }
}
```

FILE: ListContainerContentsQuery.cs
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Harbour;

public static class ListContainerContentsQuery
{
    public static List<dynamic> ListContainerContents(IDbConnection connection)
    {
        const string sql = @"
            SELECT ct.Contents AS Goods, ct.Pieces AS Amount
            FROM {{schema}}.Containers AS ct";

        return connection.Query(sql).ToList();
    }
}
```

FILE: ListHeavyContainersQuery.cs
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Harbour;

public static class ListHeavyContainersQuery
{
    public static List<Container> ListHeavyContainers(IDbConnection connection)
    {
        const string sql = @"
            SELECT *
            FROM {{schema}}.Containers AS ct
            WHERE (ct.Pieces > 4 OR ct.Weight >= 250.5) AND ct.Contents IS NOT NULL AND NOT (ct.CargoId = 2)";

        return connection.Query<Container>(sql).ToList();
    }
}
```

FILE: ListShippedContentsQuery.cs
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Harbour;

public static class ListShippedContentsQuery
{
    public static List<dynamic> ListShippedContents(IDbConnection connection)
    {
        const string sql = @"
            SELECT ct.Contents AS Goods, v.ShipperId AS ShipperId
            FROM {{schema}}.Containers AS ct
            INNER JOIN {{schema}}.Voyages AS v ON v.PortId = ct.PortId AND v.VoyageId = ct.VoyageId
            WHERE v.ShipperId > 0";

        return connection.Query(sql).ToList();
    }
}
```

The answer, for Hibernate ORM:

FILE: Shipper.java | JavaEntity
```java
package Harbour;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Shippers", schema = "{{schema}}")
public class Shipper {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ShipperId")
    private Integer ShipperId;

    @Column(name = "FullName", nullable = false)
    private String FullName;

    @Column(name = "Remarks")
    private String Remarks;

    public Integer getShipperId() {
        return ShipperId;
    }

    public void setShipperId(Integer value) {
        ShipperId = value;
    }

    public String getFullName() {
        return FullName;
    }

    public void setFullName(String value) {
        FullName = value;
    }

    public String getRemarks() {
        return Remarks;
    }

    public void setRemarks(String value) {
        Remarks = value;
    }
}
```

FILE: Voyage.java | JavaEntity
```java
package Harbour;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "Voyages", schema = "{{schema}}")
@IdClass(Voyage.VoyageKey.class)
public class Voyage {

    @Id
    @Column(name = "PortId")
    private Integer PortId;

    @Id
    @Column(name = "VoyageId")
    private Integer VoyageId;

    @Column(name = "ShipperId", nullable = false)
    private Integer ShipperId;

    @Column(name = "DepartedAt", nullable = false)
    private LocalDateTime DepartedAt;

    @Column(name = "IsAborted", nullable = false)
    private boolean IsAborted;

    public Integer getPortId() {
        return PortId;
    }

    public void setPortId(Integer value) {
        PortId = value;
    }

    public Integer getVoyageId() {
        return VoyageId;
    }

    public void setVoyageId(Integer value) {
        VoyageId = value;
    }

    public Integer getShipperId() {
        return ShipperId;
    }

    public void setShipperId(Integer value) {
        ShipperId = value;
    }

    public LocalDateTime getDepartedAt() {
        return DepartedAt;
    }

    public void setDepartedAt(LocalDateTime value) {
        DepartedAt = value;
    }

    public boolean isIsAborted() {
        return IsAborted;
    }

    public void setIsAborted(boolean value) {
        IsAborted = value;
    }

    public static class VoyageKey implements Serializable {
        private Integer PortId;
        private Integer VoyageId;

        public VoyageKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof VoyageKey other
                && Objects.equals(PortId, other.PortId)
                && Objects.equals(VoyageId, other.VoyageId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PortId, VoyageId);
        }
    }
}
```

FILE: Container.java | JavaEntity
```java
package Harbour;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;

@Entity
@Table(name = "Containers", schema = "{{schema}}")
@IdClass(Container.ContainerKey.class)
public class Container {

    @Id
    @Column(name = "PortId")
    private Integer PortId;

    @Id
    @Column(name = "VoyageId")
    private Integer VoyageId;

    @Id
    @Column(name = "SlotNumber")
    private Integer SlotNumber;

    @Column(name = "CargoId", nullable = false)
    private Integer CargoId;

    @Column(name = "Contents", nullable = false)
    private String Contents;

    @Column(name = "Pieces", nullable = false)
    private int Pieces;

    @Column(name = "Weight", nullable = false)
    private BigDecimal Weight;

    public Integer getPortId() {
        return PortId;
    }

    public void setPortId(Integer value) {
        PortId = value;
    }

    public Integer getVoyageId() {
        return VoyageId;
    }

    public void setVoyageId(Integer value) {
        VoyageId = value;
    }

    public Integer getSlotNumber() {
        return SlotNumber;
    }

    public void setSlotNumber(Integer value) {
        SlotNumber = value;
    }

    public Integer getCargoId() {
        return CargoId;
    }

    public void setCargoId(Integer value) {
        CargoId = value;
    }

    public String getContents() {
        return Contents;
    }

    public void setContents(String value) {
        Contents = value;
    }

    public int getPieces() {
        return Pieces;
    }

    public void setPieces(int value) {
        Pieces = value;
    }

    public BigDecimal getWeight() {
        return Weight;
    }

    public void setWeight(BigDecimal value) {
        Weight = value;
    }

    public static class ContainerKey implements Serializable {
        private Integer PortId;
        private Integer VoyageId;
        private Integer SlotNumber;

        public ContainerKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof ContainerKey other
                && Objects.equals(PortId, other.PortId)
                && Objects.equals(VoyageId, other.VoyageId)
                && Objects.equals(SlotNumber, other.SlotNumber);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PortId, VoyageId, SlotNumber);
        }
    }
}
```

FILE: Cargo.java | JavaEntity
```java
package Harbour;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "Cargoes", schema = "{{schema}}")
public class Cargo {

    @Id
    @Column(name = "CargoId")
    private Integer CargoId;

    @Column(name = "CargoName", nullable = false)
    private String CargoName;

    @Column(name = "TariffCode", nullable = false)
    private String TariffCode;

    @Column(name = "Rate", nullable = false)
    private BigDecimal Rate;

    @Column(name = "IsHazardous", nullable = false)
    private boolean IsHazardous;

    public Integer getCargoId() {
        return CargoId;
    }

    public void setCargoId(Integer value) {
        CargoId = value;
    }

    public String getCargoName() {
        return CargoName;
    }

    public void setCargoName(String value) {
        CargoName = value;
    }

    public String getTariffCode() {
        return TariffCode;
    }

    public void setTariffCode(String value) {
        TariffCode = value;
    }

    public BigDecimal getRate() {
        return Rate;
    }

    public void setRate(BigDecimal value) {
        Rate = value;
    }

    public boolean isIsHazardous() {
        return IsHazardous;
    }

    public void setIsHazardous(boolean value) {
        IsHazardous = value;
    }
}
```

FILE: ListContainerContentsQuery.java | JavaQuery
```java
package Harbour;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class ListContainerContentsQuery {

    public static Query listContainerContents(EntityManager em) {
        return em.createQuery(
                "select ct.Contents as Goods, ct.Pieces as Amount from Container ct");
    }
}
```

FILE: ListContainerContents.jpql | JpqlQuery
```jpql
select ct.Contents as Goods, ct.Pieces as Amount from Container ct
```

FILE: ListHeavyContainersQuery.java | JavaQuery
```java
package Harbour;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ListHeavyContainersQuery {

    public static TypedQuery<Container> listHeavyContainers(EntityManager em) {
        return em.createQuery(
                "select ct from Container ct where (ct.Pieces > 4 or ct.Weight >= 250.5) and ct.Contents is not null and not (ct.CargoId = 2)",
                Container.class);
    }
}
```

FILE: ListHeavyContainers.jpql | JpqlQuery
```jpql
select ct from Container ct where (ct.Pieces > 4 or ct.Weight >= 250.5) and ct.Contents is not null and not (ct.CargoId = 2)
```

FILE: ListShippedContentsQuery.java | JavaQuery
```java
package Harbour;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class ListShippedContentsQuery {

    public static Query listShippedContents(EntityManager em) {
        return em.createQuery(
                "select ct.Contents as Goods, v.ShipperId as ShipperId "
                + "from Container ct "
                + "inner join Voyage v on v.PortId = ct.PortId and v.VoyageId = ct.VoyageId "
                + "where v.ShipperId > 0");
    }
}
```

FILE: ListShippedContents.jpql | JpqlQuery
```jpql
select ct.Contents as Goods, v.ShipperId as ShipperId
from Container ct
inner join Voyage v on v.PortId = ct.PortId and v.VoyageId = ct.VoyageId
where v.ShipperId > 0
```

REPORT:

```json
{
  "model": "<the name and version of the model you are>",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": []
}
```

## The database

The tables of the input are these, in the schema `{{schema}}`; the translation maps them and creates none of them:

```sql
CREATE TABLE [{{schema}}].[Country] (
    [CountryId]  INT            NOT NULL,
    [Name]       NVARCHAR(50)   NOT NULL,
    [IsoCode]    VARCHAR(2)     NOT NULL,
    CONSTRAINT [PK_Country] PRIMARY KEY ([CountryId])
);
GO

CREATE TABLE [{{schema}}].[Address] (
    [AddressId]  INT            NOT NULL,
    [City]       NVARCHAR(50)   NOT NULL,
    [Country]    INT            NOT NULL,
    CONSTRAINT [PK_Address] PRIMARY KEY ([AddressId]),
    CONSTRAINT [FK_Address_Country] FOREIGN KEY ([Country]) REFERENCES [{{schema}}].[Country] ([CountryId])
);
GO

CREATE TABLE [{{schema}}].[Customer] (
    [CustomerId] INT            NOT NULL,
    [Name]       NVARCHAR(100)  NOT NULL,
    [Address]    INT            NULL,
    CONSTRAINT [PK_Customer] PRIMARY KEY ([CustomerId]),
    CONSTRAINT [FK_Customer_Address] FOREIGN KEY ([Address]) REFERENCES [{{schema}}].[Address] ([AddressId])
);
GO

CREATE TABLE [{{schema}}].[Invoice] (
    [InvoiceId]  INT            NOT NULL,
    [Customer]   INT            NOT NULL,
    [IssuedAt]   DATETIME2(0)   NOT NULL,
    [PaidAt]     DATETIME2(0)   NULL,
    [Total]      DECIMAL(18,2)  NOT NULL,
    CONSTRAINT [PK_Invoice] PRIMARY KEY ([InvoiceId]),
    CONSTRAINT [FK_Invoice_Customer] FOREIGN KEY ([Customer]) REFERENCES [{{schema}}].[Customer] ([CustomerId])
);
GO
```

## The input

FILE: Billing.cs
```csharp
using System;

namespace Billing;

public class Country
{
    public int CountryId { get; set; }
    public string Name { get; set; }
    public string IsoCode { get; set; }
}

public class Address
{
    public int AddressId { get; set; }
    public string City { get; set; }
    public int Country { get; set; }
}

public class Customer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
    public int? Address { get; set; }
}

public class Invoice
{
    public int InvoiceId { get; set; }
    public int Customer { get; set; }
    public DateTime IssuedAt { get; set; }
    public DateTime? PaidAt { get; set; }
    public decimal Total { get; set; }
}
```

FILE: FindAddressCountries.sql
```sql
SELECT a.AddressId AS AddressId, a.City AS City, co.Name AS CountryName
FROM {{schema}}.Address AS a
INNER JOIN {{schema}}.Country AS co ON co.CountryId = a.Country
```

FILE: FindCustomerCities.sql
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name, a.City AS City
FROM {{schema}}.Customer AS c
LEFT JOIN {{schema}}.Address AS a ON a.AddressId = c.Address
```

FILE: FindRevenueByCountry.sql
```sql
SELECT co.Name AS CountryName, SUM(i.Total) AS Revenue
FROM {{schema}}.Invoice AS i
INNER JOIN {{schema}}.Customer AS c ON c.CustomerId = i.Customer
INNER JOIN {{schema}}.Address AS a ON a.AddressId = c.Address
INNER JOIN {{schema}}.Country AS co ON co.CountryId = a.Country
GROUP BY co.Name
```

FILE: FindCzechCustomers.sql
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name
FROM {{schema}}.Customer AS c
WHERE c.Address IN (SELECT a.AddressId
                    FROM {{schema}}.Address AS a
                    INNER JOIN {{schema}}.Country AS co ON co.CountryId = a.Country
                    WHERE co.IsoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.sql
```sql
SELECT i.InvoiceId AS InvoiceId, i.Total AS Total
FROM {{schema}}.Invoice AS i
WHERE i.IssuedAt >= '2025-01-01' AND i.PaidAt IS NULL
```

FILE: FindInvoiceAges.sql
```sql
SELECT i.InvoiceId AS [Invoice],
       DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay],
       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid?]
FROM {{schema}}.Invoice AS i
```

FILE: FindOpenInvoices.sql
```sql
SELECT i.InvoiceId AS InvoiceId, c.Name AS CustomerName, i.Total AS Total
FROM {{schema}}.Invoice AS i
INNER JOIN {{schema}}.Customer AS c ON c.CustomerId = i.Customer
WHERE i.PaidAt IS NULL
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
