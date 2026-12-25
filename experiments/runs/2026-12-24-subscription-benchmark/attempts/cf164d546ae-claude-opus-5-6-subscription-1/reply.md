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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">

  <class name="FINANCIALSERVICEACCOUNT" table="FINANCIALSERVICEACCOUNT" schema="{{schema}}">
    <id name="FINANCIALSERVICEACCOUNTID" column="FINANCIALSERVICEACCOUNTID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISOWNEDBY" column="ISOWNEDBY" type="Int64" />
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" type="Int64" />
    <property name="HASACCOUNTNUMBER" column="HASACCOUNTNUMBER" type="Int32" />
    <property name="HASSTARTDATE" column="HASSTARTDATE" type="DateTime" />
  </class>

  <class name="HOLDING" table="HOLDING" schema="{{schema}}">
    <id name="HOLDINGID" column="HOLDINGID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISHELDBY" column="ISHELDBY" type="Int64" />
    <property name="REFERSTO" column="REFERSTO" type="Int64" />
    <property name="HASDESCRIPTION" column="HASDESCRIPTION" type="String" length="1024" />
    <property name="HASCOUNT" column="HASCOUNT" type="Double" />
  </class>

  <class name="LISTEDSECURITY" table="LISTEDSECURITY" schema="{{schema}}">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" type="Int64" />
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" type="DateTime" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" length="1024" />
  </class>

  <class name="PERSON" table="PERSON" schema="{{schema}}">
    <id name="PERSONID" column="PERSONID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASPLACEOFBIRTH" column="HASPLACEOFBIRTH" type="Int64" />
    <property name="HASCITIZENSHIP" column="HASCITIZENSHIP" type="Int64" />
    <property name="HASGENDER" column="HASGENDER" type="String" length="1024" />
    <property name="HASDATEOFBIRTH" column="HASDATEOFBIRTH" type="DateTime" />
    <property name="HASPERSONNAME" column="HASPERSONNAME" type="String" length="1024" />
    <property name="HASLASTNAME" column="HASLASTNAME" type="String" length="1024" />
    <property name="HASFIRSTNAME" column="HASFIRSTNAME" type="String" length="1024" />
    <property name="HASMIDDLENAMEORINITIAL" column="HASMIDDLENAMEORINITIAL" type="String" length="1024" />
  </class>

</hibernate-mapping>
```

FILE: Fiben160.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben160Query
{
    private const string Hql = """
        select count(oOuterPerson.HASPERSONNAME) as AggResult1
        from PERSON oOuterPerson
        where oOuterPerson.HASPERSONNAME in (
            select oPerson.HASPERSONNAME
            from HOLDING oHolding, LISTEDSECURITY oListedSecurity, FINANCIALSERVICEACCOUNT oAccount, PERSON oPerson
            where oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID
                and oHolding.ISHELDBY = oAccount.FINANCIALSERVICEACCOUNTID
                and oAccount.ISOWNEDBY = oPerson.PERSONID
            group by oPerson.HASPERSONNAME, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME
            having sum(oHolding.HASCOUNT) > 1000.0)
        """;

    public static IQuery Fiben160(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: Fiben160.hql | HqlQuery
```
select count(oOuterPerson.HASPERSONNAME) as AggResult1
from PERSON oOuterPerson
where oOuterPerson.HASPERSONNAME in (
    select oPerson.HASPERSONNAME
    from HOLDING oHolding, LISTEDSECURITY oListedSecurity, FINANCIALSERVICEACCOUNT oAccount, PERSON oPerson
    where oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID
        and oHolding.ISHELDBY = oAccount.FINANCIALSERVICEACCOUNTID
        and oAccount.ISOWNEDBY = oPerson.PERSONID
    group by oPerson.HASPERSONNAME, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME
    having sum(oHolding.HASCOUNT) > 1000.0)
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address as account context; it was not used in the translation.",
    "The interface supplied a system prompt with agent identity, a note on writing speed and time estimates, and environment details (working directory, platform, shell, OS version, model name, current date); only the model name was used, for this report."
  ],
  "assumptions": [
    "The code was neither compiled nor run; it is written from knowledge of NHibernate 5.x.",
    "The foreign key columns stay scalar nullable properties (long?) as in the input; no many-to-one associations are mapped.",
    "The identifiers use the generator 'assigned', because the key columns are not IDENTITY columns.",
    "The explicit inner joins of the subquery are written as an HQL theta-style join (comma-separated entities with the join conditions in the where clause), which is equivalent for inner joins.",
    "The column alias inside the IN subquery (oPerson_hasPersonName) is dropped because it has no effect on the result, and the alias FinancialServiceAccount1 is renamed oAccount.",
    "HQL count returns Int64 in .NET, whereas the T-SQL COUNT returns INT; the numeric value is the same.",
    "The select clause has a single item, so IQuery.List() returns each row as the scalar value itself and not as an object[] of length one; this is standard NHibernate behaviour, and the caller is assumed to handle it.",
    "The holder class is named Fiben160Query because a C# class cannot contain a method with its own name; the method keeps the query name Fiben160.",
    "The DATETIME2(6) columns are mapped with the NHibernate type DateTime, which uses datetime2 with the MsSql2012Dialect.",
    "The mapping root carries namespace=\"Fiben\" and no assembly attribute, as the caller's build supplies the assembly."
  ]
}
```