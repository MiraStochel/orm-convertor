FILE: FINANCIALSERVICEACCOUNT.cs | CSharpEntity

```csharp
namespace Fiben;

public class FINANCIALSERVICEACCOUNT
{
    public virtual long FINANCIALSERVICEACCOUNTID { get; set; }

    public virtual long? ISOWNEDBY { get; set; }

    public virtual long? ISMANAGEDBY { get; set; }

    public virtual int? HASACCOUNTNUMBER { get; set; }

    public virtual DateTime? HASSTARTDATE { get; set; }
}
```

FILE: HOLDING.cs | CSharpEntity

```csharp
namespace Fiben;

public class HOLDING
{
    public virtual long HOLDINGID { get; set; }

    public virtual long? ISHELDBY { get; set; }

    public virtual long? REFERSTO { get; set; }

    public virtual string? HASDESCRIPTION { get; set; }

    public virtual double? HASCOUNT { get; set; }
}
```

FILE: LISTEDSECURITY.cs | CSharpEntity

```csharp
namespace Fiben;

public class LISTEDSECURITY
{
    public virtual long LISTEDSECURITYID { get; set; }

    public virtual long? HASLASTTRADEDVALUE { get; set; }

    public virtual DateTime? HASLISTINGDATE { get; set; }

    public virtual string? HASTICKERSYMBOL { get; set; }

    public virtual string? HASLEGALNAME { get; set; }
}
```

FILE: PERSON.cs | CSharpEntity

```csharp
namespace Fiben;

public class PERSON
{
    public virtual long PERSONID { get; set; }

    public virtual long? HASPLACEOFBIRTH { get; set; }

    public virtual long? HASCITIZENSHIP { get; set; }

    public virtual string? HASGENDER { get; set; }

    public virtual DateTime? HASDATEOFBIRTH { get; set; }

    public virtual string? HASPERSONNAME { get; set; }

    public virtual string? HASLASTNAME { get; set; }

    public virtual string? HASFIRSTNAME { get; set; }

    public virtual string? HASMIDDLENAMEORINITIAL { get; set; }
}
```

FILE: Fiben.hbm.xml | XML

```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Fiben.FINANCIALSERVICEACCOUNT" table="{{schema}}.FINANCIALSERVICEACCOUNT">
    <id name="FINANCIALSERVICEACCOUNTID" column="FINANCIALSERVICEACCOUNTID" type="Int64" unsaved-value="0">
      <generator class="assigned" />
    </id>
    <property name="ISOWNEDBY" column="ISOWNEDBY" type="Int64" not-null="false" />
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" type="Int64" not-null="false" />
    <property name="HASACCOUNTNUMBER" column="HASACCOUNTNUMBER" type="Int32" not-null="false" />
    <property name="HASSTARTDATE" column="HASSTARTDATE" type="DateTime" not-null="false" />
  </class>

  <class name="Fiben.HOLDING" table="{{schema}}.HOLDING">
    <id name="HOLDINGID" column="HOLDINGID" type="Int64" unsaved-value="0">
      <generator class="assigned" />
    </id>
    <property name="ISHELDBY" column="ISHELDBY" type="Int64" not-null="false" />
    <property name="REFERSTO" column="REFERSTO" type="Int64" not-null="false" />
    <property name="HASDESCRIPTION" column="HASDESCRIPTION" type="String" length="1024" not-null="false" />
    <property name="HASCOUNT" column="HASCOUNT" type="Double" not-null="false" />
  </class>

  <class name="Fiben.LISTEDSECURITY" table="{{schema}}.LISTEDSECURITY">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID" type="Int64" unsaved-value="0">
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" type="Int64" not-null="false" />
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" type="DateTime" not-null="false" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" length="1024" not-null="false" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" length="1024" not-null="false" />
  </class>

  <class name="Fiben.PERSON" table="{{schema}}.PERSON">
    <id name="PERSONID" column="PERSONID" type="Int64" unsaved-value="0">
      <generator class="assigned" />
    </id>
    <property name="HASPLACEOFBIRTH" column="HASPLACEOFBIRTH" type="Int64" not-null="false" />
    <property name="HASCITIZENSHIP" column="HASCITIZENSHIP" type="Int64" not-null="false" />
    <property name="HASGENDER" column="HASGENDER" type="String" length="1024" not-null="false" />
    <property name="HASDATEOFBIRTH" column="HASDATEOFBIRTH" type="DateTime" not-null="false" />
    <property name="HASPERSONNAME" column="HASPERSONNAME" type="String" length="1024" not-null="false" />
    <property name="HASLASTNAME" column="HASLASTNAME" type="String" length="1024" not-null="false" />
    <property name="HASFIRSTNAME" column="HASFIRSTNAME" type="String" length="1024" not-null="false" />
    <property name="HASMIDDLENAMEORINITIAL" column="HASMIDDLENAMEORINITIAL" type="String" length="1024" not-null="false" />
  </class>

</hibernate-mapping>
```

FILE: Fiben160.cs | CSharpQuery

```csharp
using NHibernate;

namespace Fiben;

public static class Fiben160Query
{
    public static IQuery Fiben160(ISession session)
    {
        IQuery query = session.CreateQuery("select count(oOuterPerson.HASPERSONNAME) from Fiben.PERSON oOuterPerson where oOuterPerson.HASPERSONNAME in (select oPerson.HASPERSONNAME from Fiben.HOLDING oHolding, Fiben.LISTEDSECURITY oListedSecurity, Fiben.FINANCIALSERVICEACCOUNT FinancialServiceAccount1, Fiben.PERSON oPerson where oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID and oHolding.ISHELDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID and FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID group by oPerson.HASPERSONNAME, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME having sum(oHolding.HASCOUNT) > 1000.0)");
        return query;
    }
}
```

FILE: Fiben160.hql | HqlQuery

```hql
select count(oOuterPerson.HASPERSONNAME) from Fiben.PERSON oOuterPerson where oOuterPerson.HASPERSONNAME in (select oPerson.HASPERSONNAME from Fiben.HOLDING oHolding, Fiben.LISTEDSECURITY oListedSecurity, Fiben.FINANCIALSERVICEACCOUNT FinancialServiceAccount1, Fiben.PERSON oPerson where oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID and oHolding.ISHELDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID and FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID group by oPerson.HASPERSONNAME, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME having sum(oHolding.HASCOUNT) > 1000.0)
```

REPORT:

```json
{
  "model": "Claude Sonnet 4.5 (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source query Fiben160 has no parameters, so the translated method takes only the open ISession and sets no parameter on the returned IQuery.",
    "The four tables are mapped as four unmapped-association POCO classes: the foreign-key columns (ISOWNEDBY, ISMANAGEDBY, ISHELDBY, REFERSTO) stay scalar Int64 properties exactly as the input exposes them, because the input entity classes declare them as long? and the query only reads those columns.",
    "Because no many-to-one associations are mapped, the inner joins of the source SQL are expressed in HQL as a theta-style (comma) FROM list with the join predicates in the WHERE clause; this yields the same join semantics as the source INNER JOINs.",
    "HQL select items cannot carry a column alias, so the projected field AggResult1 is written without an alias; it is the single item of the select clause, matching the input's only field, and each row comes back as that projected value (NHibernate unwraps a single HQL selection).",
    "The counting expression keeps the source form count(oOuterPerson.HASPERSONNAME) (count of non-null names) rather than count(*), so the value equals the source COUNT column.",
    "The literal 1000.0 and the HAVING/SUM aggregation are carried over unchanged; NHibernate renders them over the FLOAT column, giving the same grouping and filter as the source.",
    "Identifiers are primary keys with the 'assigned' generator; the translated code neither creates, alters nor drops anything and issues no write.",
    "The literal {{schema}} is written into the table attribute of every mapped class, so every table is read from that schema.",
    "String columns are mapped as type String with length 1024, DATETIME2(6) columns as DateTime, FLOAT as Double, INT as Int32, BIGINT as Int64; column names are given explicitly so no naming strategy is needed.",
    "The holder class of the query is named Fiben160Query and its single method Fiben160 (the name of the source query); the input supplies no C# class or method name for it.",
    "Entity files declare no using directives: System (for DateTime) comes from the caller project's implicit usings listed in the task."
  ]
}
```