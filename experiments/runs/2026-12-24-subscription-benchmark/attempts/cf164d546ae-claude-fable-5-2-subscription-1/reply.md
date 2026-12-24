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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben" schema="{{schema}}">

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
    public static IQuery Fiben160(ISession session)
    {
        const string hql =
            "select cast(count(oOuterPerson.HASPERSONNAME) as int) " +
            "from PERSON oOuterPerson " +
            "where oOuterPerson.HASPERSONNAME in (" +
            "select oPerson.HASPERSONNAME " +
            "from HOLDING oHolding, LISTEDSECURITY oListedSecurity, FINANCIALSERVICEACCOUNT FinancialServiceAccount1, PERSON oPerson " +
            "where oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID " +
            "and oHolding.ISHELDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID " +
            "and FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID " +
            "group by oPerson.HASPERSONNAME, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME " +
            "having sum(oHolding.HASCOUNT) > 1000.0)";

        return session.CreateQuery(hql);
    }
}
```

FILE: Fiben160.hql | HqlQuery
```hql
select cast(count(oOuterPerson.HASPERSONNAME) as int) from PERSON oOuterPerson where oOuterPerson.HASPERSONNAME in (select oPerson.HASPERSONNAME from HOLDING oHolding, LISTEDSECURITY oListedSecurity, FINANCIALSERVICEACCOUNT FinancialServiceAccount1, PERSON oPerson where oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID and oHolding.ISHELDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID and FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID group by oPerson.HASPERSONNAME, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME having sum(oHolding.HASCOUNT) > 1000.0)
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface containing the user's e-mail address; ignored and not used in the translation.",
    "An environment description in the system prompt (working directory, platform, shell, OS version, current date, model name); ignored except for the model name reported here."
  ],
  "assumptions": [
    "The foreign-key columns (ISOWNEDBY, ISMANAGEDBY, ISHELDBY, REFERSTO) stay scalar Int64 properties as in the input; no many-to-one associations are mapped.",
    "The three inner joins of the subquery are written as theta joins (comma-separated from list with the join conditions in the where clause) because no associations are mapped; for inner joins this returns the same rows.",
    "The outer aggregate is written as cast(count(...) as int) so that AggResult1 comes back as a 32-bit integer like T-SQL COUNT in the source; plain HQL count would return Int64.",
    "The query selects a single column, so NHibernate returns each row as the scalar value itself rather than an object array of length one; the caller is assumed to handle this.",
    "The static class is named Fiben160Query because C# does not allow a method to carry the name of its enclosing type; the method keeps the name Fiben160.",
    "All ids are mapped with the generator 'assigned', since the tables have no identity columns and the translation only reads.",
    "The literal 1000.0 is kept as an HQL numeric literal and rendered inline into the SQL as in the source.",
    "The schema placeholder {{schema}} is written unquoted on the hibernate-mapping root and on every class, as the source SQL writes it unquoted.",
    "The mapping document carries no assembly attribute; the caller's build supplies it, and the namespace attribute 'Fiben' resolves the unqualified class names.",
    "DATETIME2(6) columns are mapped with the NHibernate type DateTime, which the MsSql2012 dialect binds as datetime2."
  ]
}
```