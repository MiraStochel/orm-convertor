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

Each query method takes the entity manager (`EntityManager em`) first and then one parameter for each parameter of its source query, under the name the source gives it. The caller compiles the translation and lets the framework accept it.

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
CREATE TABLE [{{schema}}].[Album]
(
    [Id] INT NOT NULL,
    [Title] NVARCHAR(160) NOT NULL,
    [ArtistId] INT NOT NULL,
    CONSTRAINT [PK_Album] PRIMARY KEY CLUSTERED ([Id])
);

CREATE TABLE [{{schema}}].[Artist]
(
    [Id] INT NOT NULL,
    [Name] NVARCHAR(120),
    CONSTRAINT [PK_Artist] PRIMARY KEY CLUSTERED ([Id])
);

CREATE TABLE [{{schema}}].[Customer]
(
    [Id] INT NOT NULL,
    [FirstName] NVARCHAR(40) NOT NULL,
    [LastName] NVARCHAR(20) NOT NULL,
    [Company] NVARCHAR(80),
    [Address] NVARCHAR(70),
    [City] NVARCHAR(40),
    [State] NVARCHAR(40),
    [Country] NVARCHAR(40),
    [PostalCode] NVARCHAR(10),
    [Phone] NVARCHAR(24),
    [Fax] NVARCHAR(24),
    [Email] NVARCHAR(60) NOT NULL,
    [SupportRepId] INT,
    CONSTRAINT [PK_Customer] PRIMARY KEY CLUSTERED ([Id])
);

CREATE TABLE [{{schema}}].[Employee]
(
    [Id] INT NOT NULL,
    [LastName] NVARCHAR(20) NOT NULL,
    [FirstName] NVARCHAR(20) NOT NULL,
    [Title] NVARCHAR(30),
    [ReportsTo] INT,
    [BirthDate] DATETIME,
    [HireDate] DATETIME,
    [Address] NVARCHAR(70),
    [City] NVARCHAR(40),
    [State] NVARCHAR(40),
    [Country] NVARCHAR(40),
    [PostalCode] NVARCHAR(10),
    [Phone] NVARCHAR(24),
    [Fax] NVARCHAR(24),
    [Email] NVARCHAR(60),
    CONSTRAINT [PK_Employee] PRIMARY KEY CLUSTERED ([Id])
);

CREATE TABLE [{{schema}}].[Genre]
(
    [Id] INT NOT NULL,
    [Name] NVARCHAR(120),
    CONSTRAINT [PK_Genre] PRIMARY KEY CLUSTERED ([Id])
);

CREATE TABLE [{{schema}}].[Invoice]
(
    [Id] INT NOT NULL,
    [CustomerId] INT NOT NULL,
    [InvoiceDate] DATETIME NOT NULL,
    [BillingAddress] NVARCHAR(70),
    [BillingCity] NVARCHAR(40),
    [BillingState] NVARCHAR(40),
    [BillingCountry] NVARCHAR(40),
    [BillingPostalCode] NVARCHAR(10),
    [Total] NUMERIC(10,2) NOT NULL,
    CONSTRAINT [PK_Invoice] PRIMARY KEY CLUSTERED ([Id])
);

CREATE TABLE [{{schema}}].[InvoiceLine]
(
    [Id] INT NOT NULL,
    [InvoiceId] INT NOT NULL,
    [TrackId] INT NOT NULL,
    [UnitPrice] NUMERIC(10,2) NOT NULL,
    [Quantity] INT NOT NULL,
    CONSTRAINT [PK_InvoiceLine] PRIMARY KEY CLUSTERED ([Id])
);

CREATE TABLE [{{schema}}].[MediaType]
(
    [Id] INT NOT NULL,
    [Name] NVARCHAR(120),
    CONSTRAINT [PK_MediaType] PRIMARY KEY CLUSTERED ([Id])
);

CREATE TABLE [{{schema}}].[Playlist]
(
    [Id] INT NOT NULL,
    [Name] NVARCHAR(120),
    CONSTRAINT [PK_Playlist] PRIMARY KEY CLUSTERED ([Id])
);

CREATE TABLE [{{schema}}].[PlaylistTrack]
(
    [PlaylistId] INT NOT NULL,
    [TrackId] INT NOT NULL,
    CONSTRAINT [PK_PlaylistTrack] PRIMARY KEY NONCLUSTERED ([PlaylistId], [TrackId])
);

CREATE TABLE [{{schema}}].[Track]
(
    [Id] INT NOT NULL,
    [Name] NVARCHAR(200) NOT NULL,
    [AlbumId] INT,
    [MediaTypeId] INT NOT NULL,
    [GenreId] INT,
    [Composer] NVARCHAR(220),
    [Milliseconds] INT NOT NULL,
    [Bytes] INT,
    [UnitPrice] NUMERIC(10,2) NOT NULL,
    CONSTRAINT [PK_Track] PRIMARY KEY CLUSTERED ([Id])
);

ALTER TABLE [{{schema}}].[Album] ADD CONSTRAINT [FK_AlbumArtistId]
    FOREIGN KEY ([ArtistId]) REFERENCES [{{schema}}].[Artist] ([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE [{{schema}}].[Customer] ADD CONSTRAINT [FK_CustomerSupportRepId]
    FOREIGN KEY ([SupportRepId]) REFERENCES [{{schema}}].[Employee] ([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE [{{schema}}].[Employee] ADD CONSTRAINT [FK_EmployeeReportsTo]
    FOREIGN KEY ([ReportsTo]) REFERENCES [{{schema}}].[Employee] ([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE [{{schema}}].[Invoice] ADD CONSTRAINT [FK_InvoiceCustomerId]
    FOREIGN KEY ([CustomerId]) REFERENCES [{{schema}}].[Customer] ([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE [{{schema}}].[InvoiceLine] ADD CONSTRAINT [FK_InvoiceLineInvoiceId]
    FOREIGN KEY ([InvoiceId]) REFERENCES [{{schema}}].[Invoice] ([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE [{{schema}}].[InvoiceLine] ADD CONSTRAINT [FK_InvoiceLineTrackId]
    FOREIGN KEY ([TrackId]) REFERENCES [{{schema}}].[Track] ([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE [{{schema}}].[PlaylistTrack] ADD CONSTRAINT [FK_PlaylistTrackPlaylistId]
    FOREIGN KEY ([PlaylistId]) REFERENCES [{{schema}}].[Playlist] ([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE [{{schema}}].[PlaylistTrack] ADD CONSTRAINT [FK_PlaylistTrackTrackId]
    FOREIGN KEY ([TrackId]) REFERENCES [{{schema}}].[Track] ([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE [{{schema}}].[Track] ADD CONSTRAINT [FK_TrackAlbumId]
    FOREIGN KEY ([AlbumId]) REFERENCES [{{schema}}].[Album] ([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE [{{schema}}].[Track] ADD CONSTRAINT [FK_TrackGenreId]
    FOREIGN KEY ([GenreId]) REFERENCES [{{schema}}].[Genre] ([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE [{{schema}}].[Track] ADD CONSTRAINT [FK_TrackMediaTypeId]
    FOREIGN KEY ([MediaTypeId]) REFERENCES [{{schema}}].[MediaType] ([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;
```

## Documentation of the target

The excerpts below are taken from the documentation of EclipseLink 5.0.0. They were chosen automatically, by a search of that documentation for the words of the input, and they are part of this message. Some of them may be irrelevant to the task, and the documentation may also describe other versions of EclipseLink. Where an excerpt conflicts with this message, this message wins.

### Excerpt 1: docs/docs.jpa/src/main/asciidoc/annotations_ref.adoc - Annotation Extensions Reference > @NoSql

EclipseLink supports several NoSQL and EIS platforms, as well as generic
NoSQL and EIS datasources through the JavaEE Connector Architecture CCI
(Common Client Interface) API. You can also define your own
`EISPlatform` subclass and JCA adapter

EclipseLink supports the following datasources:

* MongoDB
* Oracle NoSQL
* XML Files
* JMS
* Oracle AQ

Examples

Example 2-78 shows using `@NoSql` with an XML data
source.

Example 2-78 Using @NoSql Annotation with XML

```oac_no_warn
@Entity
@NoSql(dataType="order")
public class Order {
  @Id
  @GeneratedValue
  @Field(name="@id")
  private long id;
  @Basic
  @Field(name="@description")
  private String description;
  @Embedded
  @Field(name="delivery-address")
  private Address deliveryAddress
  @ElementCollection
  @Field(name="orderLines/order-line")
  private List<OrderLine> orderLines;
  @ManyToOne
  @JoinField(name="customer-id")
  private Customer customer;
}

@Embeddable
@NoSql
public class OrderLine {
    @Field(name="@line-number")
    private int lineNumber;
    @Field(name="@item-name")
    private String itemName;
    @Field(name="@quantity")
    private int quantity;
}
```

This would produce the following XML data:

### Excerpt 2: docs/docs.concepts/src/main/asciidoc/mappingintro003.adoc - MOXy Mapping Concepts

* Java values can be mapped to XML attributes, text nodes, schema types,
or simple type translators
* collections of simple Java values can be mapped to text nodes, text
nodes within a grouping element, list elements, or a collection of
`XmlAttributes` or `XmlValues`
* multiple Java mappings can be created for a single property using OXM
metadata, with the caveat that at most one mapping will be readable (the
rest will be "write-only")
* Java `enums` can be mapped to XML using the `@XmlEnum` and
`@XmlEnumValue` annotations
* dates and time: EclipseLink MOXy supports the following types which
are not covered in the JAXB specification: `java.sql.Date`
`java.sql.Time` , and `java.sql.Timestamp`.
* union files: When EclipseLink unmarshalls the XML document, such as an
XML Schema Union, it tries each of the union types until it can make a
successful conversion. Currently, EclipseLink does not support the
mapping of Unions using Annotations or OXM Metadata. However, an
EclipseLink XML Customizer can be used to create the mapping.
* binary types: EclipseLink supports marshalling and unmarshalling
binary data in two different representation formats: `base64Binary`
(default) and `hexBinary`. You can specify the desired binary format
using the `@XmlSchemaType` annotation, or `<xml-schema-type>` element in
EclipseLink OXM.

### Excerpt 3: docs/docs.concepts/src/main/asciidoc/mappingintro001.adoc - Common Mapping Concepts > Mapping Converters > Type Conversion Converter

The type conversion converter can be used with direct and direct
collection mappings, allowing you to map complex objects into binary
fields. For example, a `Number` in the data source can be mapped to a
`String` in Java, or a `java.util.Date` in Java can be mapped to a
`java.sql.Date` in the data source.

Figure 6-4 illustrates a type conversion mapping
(relational). Because the `java.util.Date` class is stored by default as
a `Timestamp` in the database, it must first be converted to an explicit
database type such as `java.sql.Date` (required only for DB2–most other
databases have a single date data type that can store any date or time).

Figure 6-4 Type Conversion Mapping (relational)

image:{imagesrelativedir}/tcmapfig.png[Description of Figure 6-4 follows,title="Description of Figure 6-4 follows"] +
Description of "Figure 6-4 Type Conversion Mapping (relational) " +

Figure 6-5 illustrates a type conversion mapping
(nonrelational). `java.util.Date` object is mapped to a String in a XML
schema.

Figure 6-5 Type Conversion Mapping (nonrelational)

image:{imagesrelativedir}/tcmapxml.png[Description of Figure 6-5 follows,title="Description of Figure 6-5 follows"] +
Description of "Figure 6-5 Type Conversion Mapping (nonrelational)" +

### Excerpt 4: docs/docs.concepts/src/main/asciidoc/mappingintro004.adoc - Object-JSON Mapping Concepts

EclipseLink MOXy supports the ability to convert objects to and from
JSON (JavaScript Object Notation). This feature is useful when creating
RESTful services; JAX-RS services can accept both XML and JSON messages.

EclipseLink supports all MOXy object-to-XML options when reading and
writing JSON, including:

* EclipseLink's advanced and extended mapping features (in addition to
the JAXB specification)
* Storing mappings in external bindings files
* Creating dynamic models with Dynamic JAXB
* Building extensible models that support multitenant applications

EclipseLink provides the following support for mapping JSON documents:

### Excerpt 5: docs/docs.ug/src/main/asciidoc/jpa/Developing_Applications_Using_EclipseLink_JPA_(ELUG).adoc - Querying for an Entity > What You May Need to Know About Named and Dynamic Queries

Defining Multiple Named Queries for an Entity

```java
@NamedQueries({
    @NamedQuery(name="Employee.findAll",
                query="SELECT e FROM Employee.e"),
    @NamedQuery(name="Employee.findByPrimaryKey",
                query="SELECT e FROM Employee.e WHERE e.id = :id"),
    @NamedQuery(name="Employee.findByName",
                query="SELECT e FROM Employee.e WHERE e.name = :name"),
})
```

Because the query string is defined in the annotation, your application
cannot alter it at run time. If you need to specify additional criteria,
you must do it using query parameters. This example shows how you can
use the `createNamedQuery` method of the `EntityManager` to create a
named query that requires a query parameter.

```java
''''' Creating a Named Query with Parameters'''''
 @PersistenceContext
 public EntityManager em;
 ...
 customers = em.createNamedQuery("findAllCustomersWithName")
               .setParameter("custName", "Smith").getResultList();
```

### Excerpt 6: docs/docs.concepts/src/main/asciidoc/queries004.adoc - About the Criteria API

Several database functions are supported by the Criteria API. All
supported functions are defined on `CriteriaBuilder`. Some functions may
not be supported by some databases, if they are not SQL compliant, and
offer no equivalent function.

The Criteria API defines several special operations that are not
database functions, but have special meaning in JPA. Some of these
operations are defined on `CriteriaBuilder` and some are on specific
Expression interfaces.

JPA defines a meta-model that can be used at runtime to query
information about the ORM mapping metadata. The meta-model includes the
list of mapped attributes for a class, and their mapping types and
cardinality. The meta-model can be used with the Criteria API in place
of using strings to reference the class attributes.

JPA defines a set of "`_`" classes ("`_MyEntity.java`", for example)
that are to be generated by the JPA provider, or IDE, that give compile
time access to the meta-model. This allows typed static variables to be
used in the Criteria API. This can reduce the occurrence of typos, or
invalid queries in application code, by catching query issues at compile
time, instead of during testing. It does however add complexity to the
development process, as the meta-model static class needs to be
generated, and be part of the development cycle.

### Excerpt 7: docs/docs.jpa/src/main/asciidoc/annotations_ref.adoc - Annotation Extensions Reference > @MapKeyConvert

Example 2-56 shows using a `@MapKeyConvert` annotation
to apply a converter to a map's key.

Example 2-56 Using @MapKeyConvert Annotation

```oac_no_warn
@Entity
public class Entity
 …
    @ElementCollection
    @MapKeyColumn(name=”BANK”)
    @Column(name=”ACCOUNT”)
    @Convert(”Long2String”)
    @MapKeyConvert(”CreditLine”)
    public Map<String,Long> getCreditLines() {
        return creditLines;
    }
```

Example 2-57 shows how to use the `<map-key-convert>`
element in the `eclipselink-orm.xml` file.

Example 2-57 Using <map-key-convert> XML

```oac_no_warn
<element-collection name="creditLines">
  <map-key-convert>CreditLine</map-key-convert>
  <map-key-column name="BANK"/>
  <column name="ACCOUNT"/>
  <convert>Long2String</convert>
  <object-type-converter name="CreditLine">
    <conversion-value data-value="RBC" object-value="RoyalBank"/>
    <conversion-value data-value="CIBC" object-value="CanadianImperial"/>
    <conversion-value data-value="SB" object-value="Scotiabank"/>
    <conversion-value data-value="TD" object-value="TorontoDominion"/>
  </object-type-converter>
  <type-converter name="Long2String" data-type="String" object-type="Long"/>
  <collection-table name="EMP_CREDITLINES">
    <join-column name="EMP_ID"/>
  </collection-table>
</element-collection>
```

See Also

For more information, see:

* "@Converter"
* "@Convert"

### Excerpt 8: docs/docs.jpa/src/main/asciidoc/annotations_ref.adoc - Annotation Extensions Reference > @Array

Use `@Array` to define object-relational data types supported by
specific databases, such as Oracle `VARRAY` types or PostgreSQL JDBC
`Array` types.

Annotation Elements

Table 2-2 describes this annotation's elements.

Table 2-2 @Array Annotation Elements

|Annotation Element |Description |Default
|`databaseType` |(Required) The name of the database array structure
type |

|`targetClass` |(Optional only if the collection field or property is
defined using Java generics; otherwise Required) The class (basic or
embeddable) that is the element type of the collection |Parameterized
type of the collection.

Usage

Use `@Array` on a collection attribute that is persisted to an `Array`
type. The collection can be of basic types or embeddable class mapped
using a `Struct`.

Examples

Example 2-5 shows how to use this annotation with an
Oracle `VARRAY` type.

Example 2-5 Using @Array with Oracle VARRAY

```oac_no_warn
VARRAY DDL:
CREATE TYPE TASKS_TYPE AS VARRAY(10) OF VARCHAR(100)
```

```oac_no_warn
@Struct
@Entity
public class Employee {
    @Id
    private long id;
    @Array(databaseType="TASKS_TYPE")
    private List<String> tasks;
}
```

Example 2-6 shows how to use this annotation with an
PostgreSQL `Struct` type.

Example 2-6 Using @Array with PostgreSQL Struct

```oac_no_warn
DDL:
CREATE TABLE EMPLOYEE (ID BIGINT, TASKS TEXT[])
```

### Excerpt 9: docs/docs.concepts/src/main/asciidoc/queries007.adoc - About Query Casting > EclipseLink Expression Support for Downcasting

EclipseLink extends the `Criteria` API to allow a cast using
`Expression.as(type)`. The as method checks the hierarchy; and if type
is a subclass of the type for the expression that is being called on, a
cast is implemented.

The `Expression.as(Class)` can also be used for downcasting. The
behavior of using `Expression.as(Class)` is as follows:

* An exception is thrown at query execution time if the class that is
cast to is not a subclass of the class of the query key being cast.
* Casts are only allowed on `ObjectExpressions` (`QueryKeyExpression`
and `ExpressionBuilder`). The parent expression of a cast must be an
`ObjectExpression`.
* Casts use the same outer join settings as the `ObjectExpression` they
modify.
* Casts modify their parent expression. As a result, when using a cast
with a parallel expression, you must use a new instance of the parent
expression.
* Casting is not supported for `TablePerClass` inheritance.
* It is prudent to do a check for type in a query that does a cast.
* EclipseLink automatically appends type information for cases where the
cast results in a single type; but for classes in the middle of a
hierarchy, no type information is appended to the SQL.

### Excerpt 10: docs/docs.ug/src/main/asciidoc/jpa/Developing_Applications_Using_EclipseLink_JPA_(ELUG).adoc - Persisting Domain Model Changes > What You May Need to Know About Persisting with JP QL

You may define queries in metadata annotations or the XML descriptor.

You can use update and delete queries to persist your changes with JP
QL.

You can perform bulk update of entities with the `UPDATE` statement.
This statement operates on a single entity type and sets one or more
single-valued properties of the entity subject to the condition in the
`WHERE` clause. Update queries provide an equivalent to the
`SQL UPDATE` statement, but with JP QL conditional expressions.

This example demonstrates how to use an update query to give employees a
raise. The `WHERE` clause contains the conditional expression.

Update Query

```sql
UPDATE Employee e
SET e.salary = 60000
WHERE e.salary = 50000
```

You can perform bulk removal of entities with the `DELETE` statement.
Delete queries provide an equivalent to the `SQL DELETE` statement,
but with JP QL conditional expressions.

This example demonstrates how to use a delete query to remove all
employees who are not assigned to a department. The `WHERE` clause
contains the conditional expression.

Delete Query

```sql
DELETE FROM Employee e
WHERE e.department IS NULL
```

|Note: Delete queries are polymorphic: any entity subclass instances
that meet the criteria of the delete query will be deleted. However,
delete queries do not honor cascade rules: no entities other than the
type referenced in the query and its subclasses will be removed, even if
the entity has relationships to other entities with cascade removes
enabled.

### Excerpt 11: docs/docs.concepts/src/main/asciidoc/mappingintro002.adoc - Object-Relational Mapping Concepts > About JPA Mapping Types > Basic Mappings

Simple Java types are mapped as part of the immediate state of an entity
in its fields or properties. Mappings of simple Java types are called
basic mappings.

By default, the EclipseLink persistence provider automatically
configures a basic mapping for simple types.

Use the following annotations to fine-tune how your application
implements these mappings:

* `@Basic`
* `@Enumerated`
* `@Temporal`
* `@Lob`
* `@Transient`
* `@Column`
* Lazy Basics (See Using Indirection with Collections)

For all mapping types there are a common set of options:

* Read-Only: Specifies that the mapping should populate the value on
read and copy. Required when multiple mappings share the same database
column.
* Converters: Allows custom data types and data conversions to be used
with most mapping types
** Annotations: `@Converter`, `@TypeConverter`, `@ObjectTypeConverter`,
`@StructConverter`, `@Convert`
** External Metadata: `<converter>`, `<type-converter>`,
`<object-type-converter>`, `<struct-converter>`, `<convert>`

For more information on these annotations, see _Jakarta Persistence API
(JPA) Extensions Reference for EclipseLink_.

### Excerpt 12: docs/docs.ug/src/main/asciidoc/jpa/Developing_Applications_Using_EclipseLink_JPA_(ELUG).adoc - Persisting Domain Model Changes > What You May Need to Know About Persisting Results of Named and Dynamic Queries

Expressions listed in the `SELECT` clause of a query determine the
result type of the query. The following are some of the type that may
result from JP QL queries:

* Basic types: `String`, primitive types, JDBC types
* Entity types
* An array of `Object` instances
* User-defined types created from a constructor-expressions

The collection or single result corresponds directly to the result type
of the query.

The `Query` interface provides three different ways to execute a
query, depending on whether or not the query returns results and how
many results are expected. For queries that return values, you can call
either the following methods:

* `getResultList`–use this method if you expect the query to return
more than one result. This method returns a collection (`List`)
containing query results. If there are no results to return, this method
returns an empty collection.
* `getSingleResult`–use this method if you expect the query to return
a single result. In case of unexpected results, such as there are no
results to return or multiple results are available, this method throws
an exception.

Use the `executeUpdate` method of the `Query` interface to invoke
bulk update and delete queries (see
link:#What_You_May_Need_to_Know_About_Persisting_with_JP_QL[What You May
Need to Know About Persisting with JP QL]).

### Excerpt 13: docs/docs.ug/src/main/asciidoc/jpa/Developing_Applications_Using_EclipseLink_JPA_(ELUG).adoc - Querying for an Entity > What You May Need to Know About Querying with Java Persistence Query Language

You can use the Java Persistence query language (JP QL) to define
queries over entities and their persistent state.

JP QL is an extension of EJB QL, and adds the following features:

* Single and multiple value result types;
* Aggregate functions with sorting and grouping clauses;
* A more natural jon syntax, including support for both inner and outer
joins;
* Conditional expressions involving subqueries;
* Update and delete queries for bulk data changes;
* Result projection into nonpersistent classes.

JP QL supports the use of dynamic queries and the use of named
parameters. You can use it to define queries over the persistent
entities, as well as their persistent state and relationships

You may define queries in metadata annotations or the XML descriptor.

A JP QL statement may be either a select statement, an update statement,
or a delete statement. All statement types may have parameters. Any
statement may be constructed dynamically or may be statically defined in
a metadata annotation or XML descriptor element.

This example demonstrates how to create a simple query that finds all
orders using JP QL.

Simple Query to Find All Objects

```sql
SELECT order
FROM Order order
```

This example demonstrates how to create a simple query that finds all
orders to ship to California using JP QL.

Simple Query to Find Some Objects

```sql
SELECT order
FROM Order order
WHERE order.shippingAddress.state = 'CA'
```

For more information and examples, see the following:

### Excerpt 14: docs/docs.jpa/src/main/asciidoc/annotations_ref.adoc - Annotation Extensions Reference > @JoinFetch

Use the `@JoinFetch` annotation to enable the joining and reading of the
related objects in the same query as the source object.

NOTE: You should set join fetching at the query level, as not all queries
require joining.

Annotation Elements

Table 2-28 describes this annotation's elements.

Table 2-28 @JoinFetch Annotation Elements

|Annotation Element |Description |Default
|`value` a|
(Optional) Set this attribute to the
`org.eclipse.persistence.annotations.``JoinFetchType` enumerated type of
the fetch that you will be using.

The following are the valid values for the `JoinFetchType`:

* `INNER`—This option provides the inner join fetching of the related
object.

Note: Inner joining does not allow for null or empty values.
* `OUTER`—This option provides the outer join fetching of the related
object.

Note: Outer joining allows for null or empty values.

 |`JoinFetchType.INNER`

Usage

You can specify the `@JoinFetch` annotation for the following mappings:

* `@OneToOne`
* `@OneToMany`
* `@ManyToOne`
* `@ManyToMany`
* `@ElementCollection`

Alternatively, you can use batch fetching which is more efficient,
especially for collection relationships.

Examples

The following example shows how to use the `@JoinFetch` annotation to
specify Employee field `managedEmployees`.

Example 2-52 Using @JoinFetch Annotation

## The input

FILE: Album.cs
```csharp
using Chinook.Domain.Converters;
using Chinook.Domain.ApiModels;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Chinook.Domain.Entities
{
    public class Album : IConvertModel<Album, AlbumApiModel>
    {
        public Album()
        {
            Tracks = new HashSet<Track>();
        }

        [Key] public int Id { get; set; }
        public string Title { get; set; }
        public int ArtistId { get; set; }
        public virtual Artist Artist { get; set; }
        public virtual ICollection<Track> Tracks { get; set; }

        public AlbumApiModel Convert() =>
            new()
            {
                Id = Id,
                ArtistId = ArtistId,
                Title = Title
            };

        public async Task<AlbumApiModel> ConvertAsync() =>
            new()
            {
                Id = Id,
                ArtistId = ArtistId,
                Title = Title
            };
    }
}
```

FILE: Artist.cs
```csharp
using Chinook.Domain.Converters;
using Chinook.Domain.ApiModels;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Chinook.Domain.Entities
{
    public class Artist : IConvertModel<Artist, ArtistApiModel>
    {
        public Artist()
        {
            Albums = new HashSet<Album>();
        }

        public int Id { get; set; }
        public string? Name { get; set; }

        public virtual ICollection<Album> Albums { get; set; }

        public ArtistApiModel Convert() =>
            new()
            {
                Id = Id,
                Name = Name
            };

        public async Task<ArtistApiModel> ConvertAsync() =>
            new()
            {
                Id = Id,
                Name = Name
            };
    }
}
```

FILE: Customer.cs
```csharp
using Chinook.Domain.Converters;
using Chinook.Domain.ApiModels;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Chinook.Domain.Entities
{
    public class Customer : IConvertModel<Customer, CustomerApiModel>
    {
        public Customer()
        {
            Invoices = new HashSet<Invoice>();
        }

        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? Company { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        public string? Phone { get; set; }
        public string? Fax { get; set; }
        public string Email { get; set; }
        public int? SupportRepId { get; set; }


        public virtual Employee SupportRep { get; set; }

        public virtual ICollection<Invoice> Invoices { get; set; }

        public CustomerApiModel Convert() =>
            new()
            {
                Id = Id,
                FirstName = FirstName,
                LastName = LastName,
                Company = Company,
                Address = Address,
                City = City,
                State = State,
                Country = Country,
                PostalCode = PostalCode,
                Phone = Phone,
                Fax = Fax,
                Email = Email,
                SupportRepId = SupportRepId
            };

        public async Task<CustomerApiModel> ConvertAsync() =>
            new()
            {
                Id = Id,
                FirstName = FirstName,
                LastName = LastName,
                Company = Company,
                Address = Address,
                City = City,
                State = State,
                Country = Country,
                PostalCode = PostalCode,
                Phone = Phone,
                Fax = Fax,
                Email = Email,
                SupportRepId = SupportRepId
            };
    }
}
```

FILE: Employee.cs
```csharp
using Chinook.Domain.Converters;
using Chinook.Domain.ApiModels;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Chinook.Domain.Entities
{
    public class Employee : IConvertModel<Employee, EmployeeApiModel>
    {
        public Employee()
        {
            Customers = new HashSet<Customer>();
            InverseReportsToNavigation = new HashSet<Employee>();
        }

        public int Id { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string? Title { get; set; }
        public int? ReportsTo { get; set; }
        public DateTime? BirthDate { get; set; }
        public DateTime? HireDate { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        public string? Phone { get; set; }
        public string? Fax { get; set; }
        public string? Email { get; set; }


        public virtual Employee ReportsToNavigation { get; set; }

        public virtual ICollection<Customer> Customers { get; set; }

        public virtual ICollection<Employee> InverseReportsToNavigation { get; set; }

        public EmployeeApiModel Convert() =>
            new()
            {
                Id = Id,
                LastName = LastName,
                FirstName = FirstName,
                Title = Title,
                ReportsTo = ReportsTo,
                BirthDate = BirthDate,
                HireDate = HireDate,
                Address = Address,
                City = City,
                State = State,
                Country = Country,
                PostalCode = PostalCode,
                Phone = Phone,
                Fax = Fax,
                Email = Email
            };

        public async Task<EmployeeApiModel> ConvertAsync() =>
            new()
            {
                Id = Id,
                LastName = LastName,
                FirstName = FirstName,
                Title = Title,
                ReportsTo = ReportsTo,
                BirthDate = BirthDate,
                HireDate = HireDate,
                Address = Address,
                City = City,
                State = State,
                Country = Country,
                PostalCode = PostalCode,
                Phone = Phone,
                Fax = Fax,
                Email = Email
            };
    }
}
```

FILE: Genre.cs
```csharp
using Chinook.Domain.Converters;
using Chinook.Domain.ApiModels;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Chinook.Domain.Entities
{
    public class Genre : IConvertModel<Genre, GenreApiModel>
    {
        public Genre()
        {
            Tracks = new HashSet<Track>();
        }

        public int Id { get; set; }
        public string? Name { get; set; }
        public virtual ICollection<Track> Tracks { get; set; }

        public GenreApiModel Convert() =>
            new()
            {
                Id = Id,
                Name = Name
            };

        public async Task<GenreApiModel> ConvertAsync() =>
            new()
            {
                Id = Id,
                Name = Name
            };
    }
}
```

FILE: Invoice.cs
```csharp
using Chinook.Domain.Converters;
using Chinook.Domain.ApiModels;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Chinook.Domain.Entities
{
    public class Invoice : IConvertModel<Invoice, InvoiceApiModel>
    {
        public Invoice()
        {
            InvoiceLines = new HashSet<InvoiceLine>();
        }

        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string? BillingAddress { get; set; }
        public string? BillingCity { get; set; }
        public string? BillingState { get; set; }
        public string? BillingCountry { get; set; }
        public string? BillingPostalCode { get; set; }
        public decimal Total { get; set; }
        public virtual Customer Customer { get; set; }
        public virtual ICollection<InvoiceLine> InvoiceLines { get; set; }

        public InvoiceApiModel Convert() =>
            new()
            {
                Id = Id,
                CustomerId = CustomerId,
                InvoiceDate = InvoiceDate,
                BillingAddress = BillingAddress,
                BillingCity = BillingCity,
                BillingState = BillingState,
                BillingCountry = BillingCountry,
                BillingPostalCode = BillingPostalCode,
                Total = Total
            };

        public async Task<InvoiceApiModel> ConvertAsync() =>
            new()
            {
                Id = Id,
                CustomerId = CustomerId,
                InvoiceDate = InvoiceDate,
                BillingAddress = BillingAddress,
                BillingCity = BillingCity,
                BillingState = BillingState,
                BillingCountry = BillingCountry,
                BillingPostalCode = BillingPostalCode,
                Total = Total
            };
    }
}
```

FILE: InvoiceLine.cs
```csharp
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Chinook.Domain.Converters;
using Chinook.Domain.ApiModels;

namespace Chinook.Domain.Entities
{
    public class InvoiceLine : IConvertModel<InvoiceLine, InvoiceLineApiModel>
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public int TrackId { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }


        public virtual Invoice Invoice { get; set; }

        public virtual Track Track { get; set; }

        public InvoiceLineApiModel Convert() =>
            new()
            {
                Id = Id,
                InvoiceId = InvoiceId,
                TrackId = TrackId,
                UnitPrice = UnitPrice,
                Quantity = Quantity
            };

        public async Task<InvoiceLineApiModel> ConvertAsync() =>
            new()
            {
                Id = Id,
                InvoiceId = InvoiceId,
                TrackId = TrackId,
                UnitPrice = UnitPrice,
                Quantity = Quantity
            };
    }
}
```

FILE: MediaType.cs
```csharp
using Chinook.Domain.Converters;
using Chinook.Domain.ApiModels;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Chinook.Domain.Entities
{
    public class MediaType : IConvertModel<MediaType, MediaTypeApiModel>
    {
        public MediaType()
        {
            Tracks = new HashSet<Track>();
        }

        public int Id { get; set; }
        public string? Name { get; set; }


        public virtual ICollection<Track> Tracks { get; set; }

        public MediaTypeApiModel Convert() =>
            new()
            {
                Id = Id,
                Name = Name
            };

        public async Task<MediaTypeApiModel> ConvertAsync() =>
            new()
            {
                Id = Id,
                Name = Name
            };
    }
}
```

FILE: Playlist.cs
```csharp
using Chinook.Domain.Converters;
using Chinook.Domain.ApiModels;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Chinook.Domain.Entities
{
    public class Playlist : IConvertModel<Playlist, PlaylistApiModel>
    {
        public Playlist()
        {
            PlaylistTracks = new HashSet<PlaylistTrack>();
        }

        public int Id { get; set; }
        public string? Name { get; set; }


        public virtual ICollection<PlaylistTrack> PlaylistTracks { get; set; }

        public PlaylistApiModel Convert() =>
            new()
            {
                Id = Id,
                Name = Name
            };

        public async Task<PlaylistApiModel> ConvertAsync() =>
            new()
            {
                Id = Id,
                Name = Name
            };
    }
}
```

FILE: PlaylistTrack.cs
```csharp
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Chinook.Domain.Converters;
using Chinook.Domain.ApiModels;

namespace Chinook.Domain.Entities
{
    public class PlaylistTrack : IConvertModel<PlaylistTrack, PlaylistTrackApiModel>
    {
        public int PlaylistId { get; set; }
        public int TrackId { get; set; }
        public virtual Playlist Playlist { get; set; }
        public virtual Track Track { get; set; }

        public PlaylistTrackApiModel Convert() =>
            new()
            {
                PlaylistId = PlaylistId,
                TrackId = TrackId
            };

        public async Task<PlaylistTrackApiModel> ConvertAsync() =>
            new()
            {
                PlaylistId = PlaylistId,
                TrackId = TrackId
            };
    }
}
```

FILE: Track.cs
```csharp
using Chinook.Domain.Converters;
using Chinook.Domain.ApiModels;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Chinook.Domain.Entities
{
    public class Track : IConvertModel<Track, TrackApiModel>
    {
        public Track()
        {
            InvoiceLines = new HashSet<InvoiceLine>();
            PlaylistTracks = new HashSet<PlaylistTrack>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public int? AlbumId { get; set; }
        public int MediaTypeId { get; set; }
        public int? GenreId { get; set; }
        public string? Composer { get; set; }
        public int Milliseconds { get; set; }
        public int? Bytes { get; set; }
        public decimal UnitPrice { get; set; }
        public virtual Album? Album { get; set; }
        public virtual Genre? Genre { get; set; }
        public virtual MediaType? MediaType { get; set; }
        public virtual ICollection<InvoiceLine> InvoiceLines { get; set; }


        public virtual ICollection<PlaylistTrack> PlaylistTracks { get; set; }

        public TrackApiModel Convert() =>
            new()
            {
                Id = Id,
                Name = Name,
                AlbumId = AlbumId,
                MediaTypeId = MediaTypeId,
                GenreId = GenreId,
                Composer = Composer,
                Milliseconds = Milliseconds,
                Bytes = Bytes,
                UnitPrice = UnitPrice
            };

        public async Task<TrackApiModel> ConvertAsync() =>
            new()
            {
                Id = Id,
                Name = Name,
                AlbumId = AlbumId,
                MediaTypeId = MediaTypeId,
                GenreId = GenreId,
                Composer = Composer,
                Milliseconds = Milliseconds,
                Bytes = Bytes,
                UnitPrice = UnitPrice
            };
    }
}
```

FILE: AlbumRepository.cs
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Chinook.Domain.DbInfo;
using Chinook.Domain.Entities;
using Chinook.Domain.Repositories;
using Microsoft.Data.SqlClient;
using Dapper;

namespace Chinook.DataDapper.Repositories
{
    public class AlbumRepository : IAlbumRepository
    {
        private readonly DbInfo _dbInfo;

        public AlbumRepository(DbInfo dbInfo)
        {
            _dbInfo = dbInfo;
        }

        private IDbConnection Connection => new SqlConnection(_dbInfo.ConnectionStrings);

        public void Dispose()
        {
        }

        public async Task<List<Album>> GetAll()
        {
            using IDbConnection cn = Connection;
            cn.Open();
            var albums = await cn.QueryAsync<Album>("Select * From Album");
            return albums.ToList();
        }

        public async Task<Album> GetById(int? id)
        {
            using var cn = Connection;
            cn.Open();
            var album = await cn.QueryFirstOrDefaultAsync<Album>("Select * From Album WHERE Id = @id", new { id });
            return album;
        }

        public async Task<List<Album>> GetByArtistId(int id)
        {
            using var cn = Connection;
            cn.Open();
            var albums = await cn.QueryAsync<Album>("Select * From Album WHERE ArtistId = @Id", new { id });
            return albums.ToList();
        }
    }
}
```

FILE: ArtistRepository.cs
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Chinook.Domain.DbInfo;
using Chinook.Domain.Entities;
using Chinook.Domain.Repositories;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Chinook.DataDapper.Repositories
{
    public class ArtistRepository : IArtistRepository
    {
        private readonly DbInfo _dbInfo;

        public ArtistRepository(DbInfo dbInfo)
        {
            _dbInfo = dbInfo;
        }

        private IDbConnection Connection => new SqlConnection(_dbInfo.ConnectionStrings);

        public void Dispose()
        {
        }

        public async Task<List<Artist>> GetAll()
        {
            using IDbConnection cn = Connection;
            cn.Open();
            var artists = await cn.QueryAsync<Artist>("Select * From Artist");
            return artists.ToList();
        }

        public async Task<Artist> GetById(int id)
        {
            using var cn = Connection;
            cn.Open();
            return cn.QueryFirstOrDefault<Artist>("Select * From Artist WHERE Id = @Id", new { id });
        }
    }
}
```

FILE: CustomerRepository.cs
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Chinook.Domain.DbInfo;
using Chinook.Domain.Entities;
using Chinook.Domain.Repositories;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Chinook.DataDapper.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly DbInfo _dbInfo;

        public CustomerRepository(DbInfo dbInfo)
        {
            _dbInfo = dbInfo;
        }

        private IDbConnection Connection => new SqlConnection(_dbInfo.ConnectionStrings);

        public void Dispose()
        {
        }

        public async Task<List<Customer>> GetAll()
        {
            using IDbConnection cn = Connection;
            cn.Open();
            var customers = await cn.QueryAsync<Customer>("Select * From Customer");
            return customers.ToList();
        }

        public async Task<Customer> GetById(int id)
        {
            using var cn = Connection;
            cn.Open();
            return cn.QueryFirstOrDefault<Customer>("Select * From Customer WHERE Id = @Id", new { id });
        }

        public async Task<List<Customer>> GetBySupportRepId(int id)
        {
            using var cn = Connection;
            cn.Open();
            var customers = await cn.QueryAsync<Customer>("Select * From Customer WHERE SupportRepId = @Id", new { id });
            return customers.ToList();
        }
    }
}
```

FILE: EmployeeRepository.cs
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Chinook.Domain.DbInfo;
using Chinook.Domain.Entities;
using Chinook.Domain.Repositories;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Chinook.DataDapper.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly DbInfo _dbInfo;

        public EmployeeRepository(DbInfo dbInfo)
        {
            _dbInfo = dbInfo;
        }

        private IDbConnection Connection => new SqlConnection(_dbInfo.ConnectionStrings);

        public void Dispose()
        {
        }

        public async Task<List<Employee>> GetAll()
        {
            using IDbConnection cn = Connection;
            cn.Open();
            var employees = await cn.QueryAsync<Employee>("Select * From Employee");
            return employees.ToList();
        }

        public async Task<Employee> GetById(int id)
        {
            using var cn = Connection;
            cn.Open();
            return cn.QueryFirstOrDefault<Employee>("Select * From Employee WHERE Id = @Id", new { id });
        }

        public async Task<Employee> GetReportsTo(int id)
        {
            using var cn = Connection;
            cn.Open();
            return cn.QueryFirstOrDefault<Employee>("Select * From Employee WHERE ReportsTo = @Id", new { id });
        }

        public async Task<List<Employee>> GetDirectReports(int id)
        {
            using var cn = Connection;
            cn.Open();
            var employees = await cn.QueryAsync<Employee>("Select * From Employee WHERE ReportsTo = @Id", new { id });
            return employees.ToList();
        }
    }
}
```

FILE: GenreRepository.cs
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Chinook.Domain.DbInfo;
using Chinook.Domain.Entities;
using Chinook.Domain.Repositories;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Chinook.DataDapper.Repositories
{
    public class GenreRepository : IGenreRepository
    {
        private readonly DbInfo _dbInfo;

        public GenreRepository(DbInfo dbInfo)
        {
            _dbInfo = dbInfo;
        }

        private IDbConnection Connection => new SqlConnection(_dbInfo.ConnectionStrings);

        public void Dispose()
        {
        }

        public async Task<List<Genre>> GetAll()
        {
            using IDbConnection cn = Connection;
            cn.Open();
            var genres = await cn.QueryAsync<Genre>("Select * From Genre");
            return genres.ToList();
        }

        public async Task<Genre> GetById(int id)
        {
            using var cn = Connection;
            cn.Open();
            return cn.QueryFirstOrDefault<Genre>("Select * From Genre WHERE Id = @Id", new { id });
        }
    }
}
```

FILE: InvoiceLineRepository.cs
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Chinook.Domain.DbInfo;
using Chinook.Domain.Entities;
using Chinook.Domain.Repositories;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Chinook.DataDapper.Repositories
{
    public class InvoiceLineRepository : IInvoiceLineRepository
    {
        private readonly DbInfo _dbInfo;

        public InvoiceLineRepository(DbInfo dbInfo)
        {
            _dbInfo = dbInfo;
        }

        private IDbConnection Connection => new SqlConnection(_dbInfo.ConnectionStrings);

        public void Dispose()
        {
        }

        public async Task<List<InvoiceLine>> GetAll()
        {
            using IDbConnection cn = Connection;
            cn.Open();
            var invoiceLines = await cn.QueryAsync<InvoiceLine>("Select * From InvoiceLine");
            return invoiceLines.ToList();
        }

        public async Task<InvoiceLine> GetById(int id)
        {
            using var cn = Connection;
            cn.Open();
            return cn.QueryFirstOrDefault<InvoiceLine>("Select * From InvoiceLine WHERE Id = @Id", new { id });
        }

        public async Task<List<InvoiceLine>> GetByInvoiceId(int id)
        {
            using var cn = Connection;
            cn.Open();
            var invoiceLines =
                await cn.QueryAsync<InvoiceLine>("Select * From InvoiceLine WHERE InvoiceId = @Id", new { id });
            return invoiceLines.ToList();
        }

        public async Task<List<InvoiceLine>> GetByTrackId(int id)
        {
            using var cn = Connection;
            cn.Open();
            var invoiceLines = cn.Query<InvoiceLine>("Select * From InvoiceLine WHERE TrackId = @Id", new { id });
            return invoiceLines.ToList();
        }
    }
}
```

FILE: InvoiceRepository.cs
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Chinook.Domain.DbInfo;
using Chinook.Domain.Entities;
using Chinook.Domain.Repositories;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Chinook.DataDapper.Repositories
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly DbInfo _dbInfo;

        public InvoiceRepository(DbInfo dbInfo)
        {
            _dbInfo = dbInfo;
        }

        private IDbConnection Connection => new SqlConnection(_dbInfo.ConnectionStrings);

        public void Dispose()
        {
        }

        public async Task<List<Invoice>> GetAll()
        {
            using IDbConnection cn = Connection;
            cn.Open();
            var invoices = Connection.Query<Invoice>("Select * From Invoice");
            return invoices.ToList();
        }

        public async Task<Invoice> GetById(int id)
        {
            using var cn = Connection;
            cn.Open();
            return cn.QueryFirstOrDefault<Invoice>("Select * From Invoice WHERE Id = @Id", new { id });
        }

        public async Task<List<Invoice>> GetByCustomerId(int id)
        {
            using var cn = Connection;
            cn.Open();
            var invoices = await cn.QueryAsync<Invoice>("Select * From Invoice WHERE CustomerId = @Id", new { id });
            return invoices.ToList();
        }

        public Task<List<Invoice>> GetByEmployeeId(int id)
        {
            throw new NotImplementedException();
        }
    }
}
```

FILE: MediaTypeRepository.cs
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Chinook.Domain.DbInfo;
using Chinook.Domain.Entities;
using Chinook.Domain.Repositories;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Chinook.DataDapper.Repositories
{
    public class MediaTypeRepository : IMediaTypeRepository
    {
        private readonly DbInfo _dbInfo;

        public MediaTypeRepository(DbInfo dbInfo)
        {
            _dbInfo = dbInfo;
        }

        private IDbConnection Connection => new SqlConnection(_dbInfo.ConnectionStrings);

        public void Dispose()
        {
        }

        public async Task<List<MediaType>> GetAll()
        {
            using IDbConnection cn = Connection;
            cn.Open();
            var mediaTypes = await cn.QueryAsync<MediaType>("Select * From MediaType");
            return mediaTypes.ToList();
        }

        public async Task<MediaType> GetById(int id)
        {
            using var cn = Connection;
            cn.Open();
            return cn.QueryFirstOrDefault<MediaType>("Select * From MediaType WHERE Id = @Id", new { id });
        }
    }
}
```

FILE: PlaylistRepository.cs
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Chinook.Domain.DbInfo;
using Chinook.Domain.Entities;
using Chinook.Domain.Repositories;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Chinook.DataDapper.Repositories
{
    public class PlaylistRepository : IPlaylistRepository
    {
        private readonly DbInfo _dbInfo;

        public PlaylistRepository(DbInfo dbInfo)
        {
            _dbInfo = dbInfo;
        }

        private IDbConnection Connection => new SqlConnection(_dbInfo.ConnectionStrings);

        public void Dispose()
        {
        }

        public async Task<List<Playlist>> GetAll()
        {
            using IDbConnection cn = Connection;
            cn.Open();
            var playlists = await cn.QueryAsync<Playlist>("Select * From Playlist");
            return playlists.ToList();
        }

        public async Task<Playlist> GetById(int id)
        {
            using var cn = Connection;
            cn.Open();
            return cn.QueryFirstOrDefault<Playlist>("Select * From Playlist WHERE Id = @Id", new { id });
        }

        public async Task<List<Track>> GetTrackByPlaylistId(int id)
        {
            using var cn = Connection;
            cn.Open();
            var tracks = await cn.QueryAsync<Track>(
                "SELECT Track.* FROM Playlist INNER JOIN PlaylistTrack ON Playlist.Id = PlaylistTrack.PlaylistId INNER JOIN Track ON PlaylistTrack.TrackId = Track.Id WHERE Playlist.Id = @Id",
                new { id });
            return tracks.ToList();
        }

        public async Task<List<Playlist>> GetByTrackId(int id)
        {
            //SELECT PL.PlaylistId, PL.Name FROM Playlist AS PL INNER JOIN PlaylistTrack PLT ON PL.PlaylistId = PLT.PlaylistId WHERE PLT.TrackID = 5
            using var cn = Connection;
            cn.Open();
            var playlists = await cn.QueryAsync<Playlist>(
                "SELECT PL.Id, PL.Name FROM Playlist AS PL INNER JOIN PlaylistTrack PLT ON PL.Id = PLT.PlaylistId WHERE PLT.TrackID = @Id",
                new { id });
            return playlists.ToList();
        }
    }
}
```

FILE: PlaylistTrackRepository.cs
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Chinook.Domain.DbInfo;
using Chinook.Domain.Entities;
using Chinook.Domain.Repositories;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Chinook.DataDapper.Repositories
{
    public class PlaylistTrackRepository : IPlaylistTrackRepository
    {
        private readonly DbInfo _dbInfo;

        public PlaylistTrackRepository(DbInfo dbInfo)
        {
            _dbInfo = dbInfo;
        }

        private IDbConnection Connection => new SqlConnection(_dbInfo.ConnectionStrings);

        public void Dispose()
        {
        }

        public async Task<List<PlaylistTrack>> GetAll()
        {
            using IDbConnection cn = Connection;
            cn.Open();
            var playListTracks = await cn.QueryAsync<PlaylistTrack>("Select * From PlaylistTrack");
            return playListTracks.ToList();
        }

        public async Task<List<PlaylistTrack>> GetByPlaylistId(int id)
        {
            using var cn = Connection;
            cn.Open();
            var playListTracks =
                await cn.QueryAsync<PlaylistTrack>("Select * From PlaylistTrack WHERE PlaylistId = @Id", new { id });
            return playListTracks.ToList();
        }

        public async Task<List<PlaylistTrack>> GetByTrackId(int id)
        {
            using var cn = Connection;
            cn.Open();
            var playListTracks =
                await cn.QueryAsync<PlaylistTrack>("Select * From PlaylistTrack WHERE TrackId = @Id", new { id });
            return playListTracks.ToList();
        }
    }
}
```

FILE: TrackRepository.cs
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Chinook.Domain.DbInfo;
using Chinook.Domain.Entities;
using Chinook.Domain.Repositories;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Chinook.DataDapper.Repositories
{
    public class TrackRepository : ITrackRepository
    {
        private readonly DbInfo _dbInfo;

        public TrackRepository(DbInfo dbInfo)
        {
            _dbInfo = dbInfo;
        }

        private IDbConnection Connection => new SqlConnection(_dbInfo.ConnectionStrings);

        public void Dispose()
        {
        }

        public async Task<List<Track>> GetAll()
        {
            using IDbConnection cn = Connection;
            cn.Open();
            var tracks = await cn.QueryAsync<Track>("Select * From Track");
            return tracks.ToList();
        }

        public async Task<Track> GetById(int id)
        {
            using var cn = Connection;
            cn.Open();
            return await cn.QueryFirstOrDefaultAsync<Track>("Select * From Track WHERE Id = @Id", new { id });
        }

        public async Task<List<Track>> GetByInvoiceId(int id)
        {
            using var cn = Connection;
            cn.Open();
            var tracks = await cn.QueryAsync<Track>(
                "SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM Track AS T INNER JOIN InvoiceLine AS IL ON T.Id = IL.TrackId WHERE IL.InvoiceID = @Id",
                new { id });
            return tracks.ToList();
        }

        public async Task<List<Track>> GetByPlaylistId(int id)
        {
            using var cn = Connection;
            cn.Open();
            var tracks = await cn.QueryAsync<Track>(
                "SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM Track AS T INNER JOIN PlaylistTrack AS PLT ON T.Id = PLT.TrackId WHERE PLT.PlayListId = @Id",
                new { id });
            return tracks.ToList();
        }

        public async Task<List<Track>> GetByArtistId(int id)
        {
            using var cn = Connection;
            cn.Open();
            var tracks = await cn.QueryAsync<Track>(
                "SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM Track AS T INNER JOIN Album AS A ON T.AlbumId = A.Id WHERE A.Id = @Id",
                new { id });
            return tracks.ToList();
        }

        public async Task<List<Track>> GetByAlbumId(int id)
        {
            using var cn = Connection;
            cn.Open();
            var tracks = await cn.QueryAsync<Track>("Select * From Track WHERE AlbumId = @Id", new { id });
            return tracks.ToList();
        }

        public async Task<List<Track>> GetByGenreId(int id)
        {
            using var cn = Connection;
            cn.Open();
            var tracks = await cn.QueryAsync<Track>("Select * From Track WHERE GenreId = @Id", new { id });
            return tracks.ToList();
        }

        public async Task<List<Track>> GetByMediaTypeId(int id)
        {
            using var cn = Connection;
            cn.Open();
            var tracks = await cn.QueryAsync<Track>("Select * From Track WHERE MediaTypeId = @Id", new { id });
            return tracks.ToList();
        }
    }
}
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

In the report, name the model you are. List every tool you or your interface used, every source you consulted and every piece of context your interface supplied beyond this message - a memory, a saved fact about the user, a custom instruction, a project, a file -, and leave all three lists empty if there were none. The excerpts of the documentation are part of this message and no source you consulted. List the assumptions you made.
