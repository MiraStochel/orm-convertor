You are given the data-access code of an application written for NHibernate 5.7.0. Translate it into EclipseLink 5.0.0, so that the translated code maps the same tables and its queries return the same rows from the same database.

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

The HQL of each `.hql` file is one query of the application, passed to `session.CreateQuery` with its parameters set and listed; the target method is named after the file with a lower-case first letter (`FindItemCodes.hql` becomes `findItemCodes`). Each query method takes the entity manager (`EntityManager em`) first and then one parameter for each named parameter of its HQL, under that name (`FindUserByKey` takes `key`, a string). Every query returns a projection: each row is an `Object[]` whose elements stand in the order of the select list. The caller compiles the translation, runs every query and compares its rows, value by value, with the rows the HQL returns through NHibernate over the same data.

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
    [CustomerId]  INT            NOT NULL,
    [Name]        NVARCHAR(100)  NOT NULL,
    CONSTRAINT [PK_ShopCustomers] PRIMARY KEY ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[ShopProfiles] (
    [CustomerId]  INT           NOT NULL,
    [Nickname]    NVARCHAR(50)  NULL,
    CONSTRAINT [PK_ShopProfiles] PRIMARY KEY ([CustomerId]),
    CONSTRAINT [FK_ShopProfiles_ShopCustomers] FOREIGN KEY ([CustomerId]) REFERENCES [{{schema}}].[ShopCustomers] ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[ShopProducts] (
    [ProductId]  INT            NOT NULL,
    [Name]       NVARCHAR(100)  NOT NULL,
    [Version]    ROWVERSION     NOT NULL,
    CONSTRAINT [PK_ShopProducts] PRIMARY KEY ([ProductId])
);
GO

CREATE TABLE [{{schema}}].[User] (
    [UserId]  INT           NOT NULL,
    [Key]     NVARCHAR(20)  NOT NULL,
    [Login]   NVARCHAR(50)  NOT NULL,
    CONSTRAINT [PK_User] PRIMARY KEY ([UserId])
);
GO

CREATE TABLE [{{schema}}].[ShopItems] (
    [ItemId]  INT      NOT NULL,
    [Code]    CHAR(6)  NOT NULL,
    CONSTRAINT [PK_ShopItems] PRIMARY KEY ([ItemId])
);
GO
```

## Documentation of the target

The excerpts below are taken from the documentation of EclipseLink 5.0.0. They were chosen automatically, by a search of that documentation for the words of the input, and they are part of this message. Some of them may be irrelevant to the task, and the documentation may also describe other versions of EclipseLink. Where an excerpt conflicts with this message, this message wins.

### Excerpt 1: docs/docs.jpa/src/main/asciidoc/jpql.adoc - Java Persistence Query Language Extensions > TABLE

Use `TABLE` to access unmapped tables.

Usage

With the `TABLE` function, you use join, collection, history, auditing,
or system tables in a JPQL query.

Examples

Example 3-13 shows how to use an audit table
(unmapped) within a `SELECT` statement.

Example 3-13 Using TABLE EQL

```oac_no_warn
SELECT e, a.LAST_UPDATE_USER FROM Employee e, TABLE('AUDIT') a WHERE a.TABLE = 'EMPLOYEE' AND a.ROWID = COLUMN('ROWID', e)
```

See Also

For more information, see:

* "JPQL"
`http://wiki.eclipse.org/EclipseLink/UserGuide/JPA/Basic_JPA_Development/Querying/JPQL`

### Excerpt 2: docs/docs.ug/src/main/asciidoc/jpa/Introduction_to_EclipseLink_JPA_(ELUG).adoc - Declaring Basic Property Mappings > @Lob

By default, EclipseLink persistence provider assumes that all persistent
data can be represented as typical database data types.

Use the `@Lob` annotation with the `@Basic` mapping to
specify that a persistent property or field should be persisted as a
large object to a database-supported large object type.

A `Lob` may be either a binary or character type. The persistence
provider infers the `Lob` type from the type of the persistent field
or property.

For `String` and character-based types, the default is `Clob`. In
all other cases, the default is `Blob`.

You can also use the `@Column` attribute `columnDefinition` (see
Section 9.1.5 "`Column Annotation`" of the
JPA Specification) to further
refine the `Lob` type.

The `@Lob` annotation does not have attributes.

This example shows how to use this `@Lob` annotation to specify that
persistent field `pic` should be persisted as a `Blob`.

Usage of the @Lob Annotation

```java
@Entity
public class Employee implements Serializable {
    ...
    @Lob
    @Basic(fetch=LAZY)
    @Column(name="EMP_PIC", columnDefinition="BLOB NOT NULL")
    protected byte[] pic;
    ...
}
```

For more information and examples, see Section 9.1.20 "`Temporal
Annotation`" of the http://jcp.org/en/jsr/detail?id=220[JPA
Specification].

### Excerpt 3: docs/docs.ug/src/main/asciidoc/jpa/Introduction_to_EclipseLink_JPA_(ELUG).adoc - Configuring an Entity > Configuring Sequence Generation > @TableGenerator

If you use the `@GeneratedValue` annotation to
specify a primary key generator of type `TABLE`, then you can use the
`@TableGenerator` annotation to fine-tune this primary key generator
to do the following:

* change the name of the primary key generator’s table, because the name
is awkward, a reserved word, incompatible with a preexisting data model,
or invalid as a table name in your database;
* change the allocation size to match your application requirements or
database performance parameters;
* change the initial value to match an existing data model (for example,
if you are building on an existing data set, for which a range of
primary key values has already been assigned or reserved);
* configure the primary key generator’s table with a specific catalog or
schema;
* configure a unique constraint on one or more columns of the primary
key generator’s table;

The `@TableGenerator` annotation has the following attributes:

* `name` – The name of the generator must match the name of a
`GeneratedValue` with its `strategy` attribute set to `TABLE`. The
scope of the generator name is global to the persistence unit (across
all generator types).

You are required to specify the value of this attribute.
* `allocationSize` – By default, EclipseLink persistence provider uses
an allocation size of 50. If this allocation size does not match your
application requirements or database performance parameters, set this
attribute to the `int` value you want.

### Excerpt 4: docs/docs.jpa/src/main/asciidoc/annotations_ref.adoc - Annotation Extensions Reference > @TenantDiscriminatorColumn

The `@TenantDiscriminator` annotation is used with the `@Multitenant`
annotation and the `SINGLE-TABLE` mulitenant type to limit what a
persistence context can access in single-table mulitenancy.

Annotation Elements

Table 2-74 describes this annotation's elements.

Table 2-74 @TenantDiscriminatorColumn Properties

|Annotation Element |Description |Default
|`java.lang.String` `columnDefinition` |(Optional) The SQL fragment that
is used when generating the DDL for the discriminator column |The
provider-generated SQL to create a column of the specified discriminator
type.

|`java.lang.String` `contextProperty` |(Optional) The name of the
context property to apply to the tenant discriminator column
|`eclipselink.tenant-id`

|`DiscriminatorType` `discriminatorType` |(Optional) The type of
object/column to use as a class discriminator
|`jakarta.persistence.DiscriminatorType.STRING`

|`int` `length` |(Optional) The column length for String-based
discriminator types |The column length for String-based discriminator
types. Ignored for other discriminator types.

|`java.lang.String` `name` |(Optional) The name of column to be used for
the tenant discriminator |`TENANT_ID`

|`boolean` `primaryKey` |Specifies that the tenant discriminator column
is part of the primary key of the tables. |`false`

### Excerpt 5: docs/docs.concepts/src/main/asciidoc/entities006.adoc - Entities and Sequence Generation

* `@SequenceGenerator`—If you use the `@GeneratedValue` annotation to
specify a primary key generator of type `SEQUENCE`, then you can use the
`@SequenceGenerator` annotation to fine-tune this primary key generator
to do the following:
** change the allocation size to match your application requirements or
database performance parameters
** change the initial value to match an existing data model (for
example, if you are building on an existing data set for which a range
of primary key values has already been assigned or reserved)
** use a predefined sequence in an existing data model
* `@TableGenerator`—If you use the `@GeneratedValue` annotation to
specify a primary key generator of type `TABLE`, then you can use the
`@TableGenerator` annotation to fine-tune this primary key generator to
do the following:
** change the name of the primary key generator's table, because the
name is awkward, a reserved word, incompatible with a preexisting data
model, or invalid as a table name in your database
** change the allocation size to match your application requirements or
database performance parameters
** change the initial value to match an existing data model (for
example, if you are building on an existing data set, for which a range
of primary key values has already been assigned or reserved)
** configure the primary key generator's table with a specific catalog
or schema
** configure a unique constraint on one or more columns of the primary
key generator's table

### Excerpt 6: docs/docs.concepts/src/main/asciidoc/mappingintro003.adoc - MOXy Mapping Concepts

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

### Excerpt 7: docs/docs.jpa/src/main/asciidoc/jpql.adoc - Java Persistence Query Language Extensions > INTERSECT

When performing multiple queries, use `INTERSECT` to return only results
that are found in both queries.

Examples

Example 3-8 shows how to use this JPQL extension.

Example 3-8 Using INTERSECT EQL

```oac_no_warn
SELECT MAX(e.salary) FROM Employee e WHERE e.address.city = :city1
UNION SELECT MAX(e.salary) FROM Employee e WHERE e.address.city = :city2
SELECT e FROM Employee e JOIN e.phones p WHERE p.areaCode = :areaCode1
INTERSECT SELECT e FROM Employee e JOIN e.phones p WHERE p.areaCode = :areaCode2
SELECT e FROM Employee e
EXCEPT SELECT e FROM Employee e WHERE e.salary > e.manager.salary
```

See Also

For more information, see:

* "UNION"
* "EXCEPT"

### Excerpt 8: docs/docs.ug/src/main/asciidoc/jpa/Introduction_to_EclipseLink_JPA_(ELUG).adoc - Configuring an Entity > Configuring Sequence Generation > @SequenceGenerator

If you use the @GeneratedValue annotation to
specify a primary key generator of type `SEQUENCE`, then you can use
the `@SequenceGenerator` annotation to fine-tune this primary key
generator to do the following:

* change the allocation size to match your application requirements or
database performance parameters;
* change the initial value to match an existing data model (for example,
if you are building on an existing data set for which a range of primary
key values has already been assigned or reserved);
* use a predefined sequence in an existing data model.

The `@SequenceGenerator` annotation has the following attributes:

* `name` – The name of the generator must match the name of a
`GeneratedValue` with its `strategy` attribute set to `SEQUENCE`.

You are required to specify the value of this attribute.
* `allocationSize` – By default, EclipseLink persistence provider uses
an allocation size of 50.

The value of this attribute must match the increment size on the
database sequence object. If this allocation size does not match your
application requirements or database performance parameters, set this
attribute to the `int` value you want.

You are not required to specify the value of the `allocationSize`
attribute.
* `initialValue` – By default, EclipseLink persistence provider starts
all primary key values from 0. If this does not match an existing data
model, set this attribute to the `int` value you want.

### Excerpt 9: docs/docs.jpa/src/main/asciidoc/annotations_ref.adoc - Annotation Extensions Reference > @VariableOneToOne

Use `@VariableOneToOne` to represent a pointer references between a java
object and an implementer of an interface. This mapping is usually
represented by a single pointer (stored in an instance variable) between
the source and target objects. In the relational database tables, these
mappings are normally implemented using a foreign key and a type code.

Annotation Elements

Table 2-86 describes this annotation's elements.

Table 2-86 @VariableOneToOne Annotation Elements

|Annotation Element |Description |Default
|`CascadeType` |(Optional) Array of operations that must be cascaded to
the target of the association |

|`DiscriminatorClasses` |(Optional) Array of discriminator types that
can be used with this mapping a|
If none are specified, EclipseLink adds entities within the persistence
unit that implement the target interface.

If `DiscriminatorColumn` is `STRING`, EclipseLink uses `Entity.name()`.

If `DiscriminatorColumn` is `CHAR`, EclipseLink uses the first letter of
the entity class.

If `DiscriminatorColumn` is `INTEGER`, EclipseLink uses the next integer
after the highest integer explicitly stated.

|`DiscriminatorColumn` |(Optional) The discriminator column that
contains the type identifiers |`DTYPE`

|`FetchType` a|
(Optional) Specify how the value of the field or property should be
loaded:

* Eager: Requires that the persistence provider runtime must eagerly
fetch the value
* Lazy: Hints that the persistence provider should lazily load the
value

 |`Eager`

### Excerpt 10: docs/docs.jpa/src/main/asciidoc/jpql.adoc - Java Persistence Query Language Extensions > ON

Use the `ON` clause to append additional conditions to a `JOIN`
condition, such as for outer joins.

Usage

EclipseLink supports using the `ON` clause between two root level
objects.

Examples

Example 3-9 shows how to use this JPQL extension.

Example 3-9 Using ON Clause EQ

```oac_no_warn
SELECT e FROM Employee e LEFT JOIN e.address ON a.city = :city
```

```oac_no_warn
SELECT e FROM Employee e LEFT JOIN MailingAddress a ON e.address = a.address
```

See Also

For more information, see:

* "JPQL"
`http://wiki.eclipse.org/EclipseLink/UserGuide/JPA/Basic_JPA_Development/Querying/JPQL`

### Excerpt 11: docs/docs.ug/src/main/asciidoc/jpa/Introduction_to_EclipseLink_JPA_(ELUG).adoc - Using XML

You can use XML mapping metadata on its own, or in combination with
annotation metadata, or you can use it to override the annotation
metadata.

If you choose to include one or more mapping XML files in your
persistence unit, each file must conform and be valid against the
`orm_1_0.xsd` schema located at
`http://java.sun.com/xml/ns/persistence/orm_1_0.xsd`.
This schema defines a namespace called
`http://java.sun.com/xml/ns/persistence/orm`
that includes all of the ORM elements that you can use in your mapping
file.

This example shows a typical XML header for a mapping file:

XML Header for Mapping File

```xml
<?xml version="1.0" encoding="UTF-8"?>
<entity-mappings ns="http://java.sun.com/xml/ns/persistence/orm"
    xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
    xdi:schemaLocation="http://java.sun.com/xml/ns/persistence/orm
                        http://java.sun.com/xml/ns/persistence/orm_1_0.xsd"
    version="1.0">
```

The root element of the mapping file is called `entity-mappings`. All
object relational XML metadata is contained within this element. The
subelements of `entity-mappings` can be categorized into four main
scoping and functional groups: persistence unit defaults, mapping file
defaults, queries and generators, and managed classes and mappings.
There is also a special setting that determines whether annotations
should be considered in the metadata for the persistence unit.

### Excerpt 12: docs/docs.jpa/src/main/asciidoc/annotations_ref.adoc - Annotation Extensions Reference > @UuidGenerator

Use `@UuidGenerator` to defines a primary key generator that may be
referenced by name when a generator element is specified for the
`@GeneratedValue` annotation. A UUID (universally unique identifier)
generator may be specified on the entity class or on the primary key
field or property.

The generator name is global to the persistence unit (that is, across
all generator types).

Annotation Elements

Table 2-82 describes this annotation's elements.

Table 2-82 @UuidGenerator Annotation Elements

|Annotation Element |Description |Default
|`name` |Name of the UUID generator, which must be unique for the
persistence unit |

Examples

Example 2-125 shows how to use this annotation.

Example 2-125 Using @UuidGenerator Annotation

```oac_no_warn
@Entity
@UuidGenerator(name="EMP_ID_GEN")
public class Employee {
    @Id
    @GeneratedValue(generator="EMP_ID_GEN")
    private String id;
}
```

You can also specify the `SessionCustomizer` and configure the named
sequence in your `eclipselink-orm.xml` file, as shown in
Example 2-126.

Example 2-126 Using <generated-value> XML

```oac_no_warn
<id name="id">
    <column name="PROJ_ID" />
    <generated-value generator="system-uuid"/>
</id>
```

You can also specify the named sequence at the persistence unit level
(in the `persistence.xml` file) as shown in link:#CFAJEEEJ[Example
2-127].

Example 2-127 Specifying Generator in persistence.xml

### Excerpt 13: docs/docs.jpa/src/main/asciidoc/jpql.adoc - Java Persistence Query Language Extensions > UNION

Use `UNION` to combine the results of two queries into a single query.

Usage

With `UNION`, the unique results from both queries will be returned. If
you include the `ALL` option, the results found in both queries will be
duplicated.

Examples

Example 3-15 shows how to use this JPQL extension.

Example 3-15 Using UNION EQL

```oac_no_warn
SELECT MAX(e.salary) FROM Employee e WHERE e.address.city = :city1
UNION SELECT MAX(e.salary) FROM Employee e WHERE e.address.city = :city2
```

See Also

For more information, see:

* "EXCEPT"
* "INTERSECT"
* "JPQL"
`http://wiki.eclipse.org/EclipseLink/UserGuide/JPA/Basic_JPA_Development/Querying/JPQL`

### Excerpt 14: docs/docs.ug/src/main/asciidoc/jpa/Introduction_to_EclipseLink_JPA_(ELUG).adoc - Mapping Inheritance > @DiscriminatorColumn

By default, when @Inheritance attribute strategy is
`InheritanceType.SINGLE_TABLE` or `JOINED`, EclipseLink persistence
provider creates a discriminator column named `DTYPE` to differentiate
classes in an inheritance hierarchy.

Use the `@DiscriminatorColumn` annotation to do the following:

* specify a discriminator column name if the column name in your data
model is not the default column name `DTYPE`;
* specify a discriminator column length that is appropriate for your
application or a preexisting data model;
* fine-tune the characteristics of the discriminator column in your
database.

The `@DiscriminatorColumn` annotation has the following attributes:

* `columnDefinition` – By default, EclipseLink persistence provider
creates a database table column with minimal SQL: empty `String`. If
you want the column created with more specialized options, set the value
of this attribute to the SQL fragment that you want JPA to use when
generating the DDL for the column.

You are not required to specify the value of this attribute.
* `discriminatorType` – By default, EclipseLink persistence provider
assumes that the discriminator type is a `String`:
`DiscriminatorType.STRING`. If you want to use a different type, set
the value of this attribute to `DiscriminatorType.CHAR` or
`DiscriminatorType.INTEGER`.

Your @DiscriminatorValue must conform to this
type.

### Excerpt 15: docs/docs.jpa/src/main/asciidoc/jpql.adoc - Java Persistence Query Language Extensions > OPERATOR

Example 3-10 shows how to use this JPQL extension.

Example 3-10 Using OPERATOR EQL

```oac_no_warn
SELECT e FROM Employee e WHERE OPERATOR('ExtractXml', e.resume, '@years-experience') > 10
```

See Also

For more information, see:

* "FUNCTION"
* "JPQL"
`http://wiki.eclipse.org/EclipseLink/UserGuide/JPA/Basic_JPA_Development/Querying/JPQL`

## The input

FILE: Shop.cs
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual ShopProfile? Profile { get; set; }
}

public class ShopProfile
{
    public virtual int CustomerId { get; set; }
    public virtual string? Nickname { get; set; }
    public virtual ShopCustomer Customer { get; set; } = null!;
}

public class ShopProduct
{
    public virtual int ProductId { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual byte[]? Version { get; set; }
}

public class ShopUser
{
    public virtual int UserId { get; set; }
    public virtual string Key { get; set; } = null!;
    public virtual string Login { get; set; } = null!;
}

public class ShopItem
{
    public virtual int ItemId { get; set; }
    public virtual string Code { get; set; } = null!;
}
```

FILE: Shop.hbm.xml
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <one-to-one name="Profile" class="ShopProfile" />
  </class>

  <class name="ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="foreign">
        <param name="property">Customer</param>
      </generator>
    </id>
    <property name="Nickname" column="Nickname" type="String" length="50" />
    <one-to-one name="Customer" class="ShopCustomer" constrained="true" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <version name="Version" column="Version" type="BinaryBlob" generated="always" unsaved-value="null" />
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
  </class>

  <class name="ShopUser" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Key" column="`Key`" type="String" length="20" not-null="true" />
    <property name="Login" column="Login" type="String" length="50" not-null="true" />
  </class>

  <class name="ShopItem" table="ShopItems" schema="{{schema}}">
    <id name="ItemId" column="ItemId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Code" type="AnsiString" not-null="true">
      <column name="Code" length="6" sql-type="char(6)" />
    </property>
  </class>

</hibernate-mapping>
```

FILE: FindProductVersions.hql
```hql
select p.ProductId, p.Version
from ShopProduct p
```

FILE: FindUserByKey.hql
```hql
select u.UserId, u.Login
from ShopUser u
where u.Key = :key
```

FILE: FindItemCodes.hql
```hql
select i.ItemId, i.Code
from ShopItem i
```

FILE: FindNicknames.hql
```hql
select c.Name, p.Nickname
from ShopCustomer c
    join c.Profile p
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
