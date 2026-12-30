FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string? Name { get; set; }
    public virtual ShopCard? Card { get; set; }
    public virtual ShopProfile? Profile { get; set; }
}
```
FILE: ShopCard.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCard
{
    public virtual int CardId { get; set; }
    public virtual string? CardNumber { get; set; }
    public virtual ShopCustomer? Customer { get; set; }
}
```
FILE: ShopProfile.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProfile
{
    public virtual int CustomerId { get; set; }
    public virtual string? Nickname { get; set; }
    public virtual ShopCustomer? Customer { get; set; }
}
```
FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual string? PlacedBy { get; set; }
    public virtual ShopOrderNote? Note { get; set; }
}
```
FILE: ShopOrderNote.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderNote
{
    public virtual int OrderId { get; set; }
    public virtual int CompanyId { get; set; }
    public virtual string? Text { get; set; }
    public virtual ShopOrder? Order { get; set; }
}
```
FILE: ShopShipment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopShipment
{
    public virtual int ShipmentId { get; set; }
    public virtual string? Carrier { get; set; }
    public virtual ShopOrder? Order { get; set; }
}
```
FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true">
  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" type="Int32">
      <column name="CustomerId" />
      <generator class="assigned" />
    </id>
    <property name="Name" type="String" length="100" not-null="true" />
    <one-to-one name="Card" class="Shop.ShopCard" property-ref="Customer" />
    <one-to-one name="Profile" class="Shop.ShopProfile" property-ref="Customer" />
  </class>

  <class name="Shop.ShopCard" table="ShopCards" schema="{{schema}}">
    <id name="CardId" type="Int32">
      <column name="CardId" />
      <generator class="assigned" />
    </id>
    <property name="CardNumber" type="String" length="20" not-null="true" />
    <many-to-one name="Customer" class="Shop.ShopCustomer" column="CustomerId" not-null="true" unique="true" />
  </class>

  <class name="Shop.ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <id name="CustomerId" type="Int32">
      <column name="CustomerId" />
      <generator class="assigned" />
    </id>
    <property name="Nickname" type="String" length="50" />
    <many-to-one name="Customer" class="Shop.ShopCustomer" column="CustomerId" not-null="true" unique="true" insert="false" update="false" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" type="Int32" column="CompanyId" />
      <key-property name="OrderId" type="Int32" column="OrderId" />
    </composite-id>
    <property name="PlacedBy" type="String" length="50" not-null="true" />
    <one-to-one name="Note" class="Shop.ShopOrderNote" property-ref="Order" />
  </class>

  <class name="Shop.ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <composite-id>
      <key-property name="OrderId" type="Int32" column="OrderId" />
      <key-property name="CompanyId" type="Int32" column="CompanyId" />
    </composite-id>
    <property name="Text" type="String" length="200" not-null="true" />
    <many-to-one name="Order" class="Shop.ShopOrder" not-null="true" insert="false" update="false">
      <column name="CompanyId" />
      <column name="OrderId" />
    </many-to-one>
  </class>

  <class name="Shop.ShopShipment" table="ShopShipments" schema="{{schema}}">
    <id name="ShipmentId" type="Int32">
      <column name="ShipmentId" />
      <generator class="assigned" />
    </id>
    <property name="Carrier" type="String" length="50" not-null="true" />
    <many-to-one name="Order" class="Shop.ShopOrder" not-null="true">
      <column name="CompanyRef" />
      <column name="OrderRef" />
    </many-to-one>
  </class>
</hibernate-mapping>
```
FILE: FindCardNumbers.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCardNumbersQuery
{
    public static IQuery FindCardNumbers(ISession session)
    {
        const string hql = "select c.Name as Name, k.CardNumber as CardNumber from ShopCustomer c join c.Card k";
        return session.CreateQuery(hql);
    }
}
```
FILE: FindCardNumbers.hql | HqlQuery
```hql
select c.Name as Name, k.CardNumber as CardNumber from ShopCustomer c join c.Card k
```
FILE: FindNicknames.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindNicknamesQuery
{
    public static IQuery FindNicknames(ISession session)
    {
        const string hql = "select c.Name as Name, p.Nickname as Nickname from ShopCustomer c join c.Profile p";
        return session.CreateQuery(hql);
    }
}
```
FILE: FindNicknames.hql | HqlQuery
```hql
select c.Name as Name, p.Nickname as Nickname from ShopCustomer c join c.Profile p
```
FILE: FindOrderNotes.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderNotesQuery
{
    public static IQuery FindOrderNotes(ISession session)
    {
        const string hql = "select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text from ShopOrder o join o.Note n";
        return session.CreateQuery(hql);
    }
}
```
FILE: FindOrderNotes.hql | HqlQuery
```hql
select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text from ShopOrder o join o.Note n
```
FILE: FindShipmentOrders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindShipmentOrdersQuery
{
    public static IQuery FindShipmentOrders(ISession session)
    {
        const string hql = "select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy from ShopShipment s join s.Order o";
        return session.CreateQuery(hql);
    }
}
```
FILE: FindShipmentOrders.hql | HqlQuery
```hql
select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy from ShopShipment s join s.Order o
```
REPORT:

```json
{
  "model": "Qwen (Qwen3 series), running in the assistant interface of this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The name of the static holder class of a query method is not fixed by the input (only the query, i.e. the method, is named after the .jpql file), and C# forbids a member with the same name as its enclosing type (CS0542); the holder classes are therefore named FindCardNumbersQuery, FindNicknamesQuery, FindOrderNotesQuery and FindShipmentOrdersQuery, while each method keeps the query's own name (FindCardNumbers, FindNicknames, FindOrderNotes, FindShipmentOrders) and takes (ISession session).",
    "NHibernate 5.7 accepts an association column that is the same physical column as the entity identifier (the 'primary key is also a foreign key' pattern) for ShopProfile (CustomerId is both <id> and the ShopCustomer many-to-one column) and for ShopOrderNote (OrderId/CompanyId are composite-id key-properties and the ShopOrder many-to-one columns); the association side is marked insert=false/update=false so it is never written through the association, which is irrelevant to the read-only queries here.",
    "A <many-to-one> with several <column> elements maps positionally onto the target entity's composite-id <key-property> entries in their declaration order. ShopOrder's composite-id is declared (CompanyId, OrderId), so ShopOrderNote.Order lists columns (CompanyId, OrderId) and ShopShipment.Order lists (CompanyRef, OrderRef), reproducing the foreign keys (CompanyId,OrderId)->(CompanyId,OrderId) and (CompanyRef,OrderRef)->(CompanyId,OrderId).",
    "The Java @IdClass helper types (ShopOrder.Key, ShopOrderNote.Key) are not emitted as C# types; NHibernate maps the composite identifiers directly with <composite-id>/<key-property> on the entities, so the id-bearing property names (CompanyId, OrderId) are preserved on the entity classes.",
    "Inverse one-to-one associations use <one-to-one property-ref=...> pointing at the owning side's many-to-one property (ShopCard.Customer, ShopProfile.Customer, ShopOrderNote.Order), the standard NHibernate way to express the JPA mappedBy one-to-one; HQL 'join' is kept as an inner join to match the JPQL inner join.",
    "Select-item aliases present in the JPQL (for example 'c.Name as Name') are kept verbatim in the HQL; NHibernate supports them and they do not change the object[] result values compared by the caller.",
    "Integer id/key columns are mapped to C# 'int' and string columns to 'string?' under nullable reference types; nullability of the data is enforced by the database, not the CLR type. type=String maps to nvarchar, matching the NVARCHAR columns.",
    "The column name 'Text' is not a T-SQL reserved word, so with hbm2ddl.keywords=none it is emitted unquoted without trouble; no other mapped column or table name is reserved.",
    "The JPQL carries no ORDER BY, so row order is unspecified; the HQL likewise has no ORDER BY and the comparison is assumed to be order-insensitive (or to yield a consistent order on the same data).",
    "All four queries are HQL (no native SQL), so no SqlQuery files are produced; the single mapping document carries every class and the {{schema}} placeholder is written on every <class> schema attribute.",
    "No tool was used and nothing was searched, opened, run, read or written; no context beyond this message was supplied or used."
  ]
}
```