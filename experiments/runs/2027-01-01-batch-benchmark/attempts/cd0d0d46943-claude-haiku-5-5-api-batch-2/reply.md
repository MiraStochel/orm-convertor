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

FILE: SECURITIESTRANSACTION.cs | CSharpEntity
```csharp
namespace Fiben;

public class SECURITIESTRANSACTION
{
    public virtual long SECURITIESTRANSACTIONID { get; set; }

    public virtual long? ISFACILITATEDBY { get; set; }

    public virtual long? HASPRICE { get; set; }

    public virtual long? REFERSTO { get; set; }

    public virtual string? HASTYPE { get; set; }

    public virtual DateTime? HASSETTLEMENTDATE { get; set; }

    public virtual double? HASCOUNT { get; set; }
}
```

FILE: Fiben.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Fiben.FINANCIALSERVICEACCOUNT" table="FINANCIALSERVICEACCOUNT" schema="{{schema}}">
    <id name="FINANCIALSERVICEACCOUNTID" column="FINANCIALSERVICEACCOUNTID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISOWNEDBY" column="ISOWNEDBY" type="Int64" />
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" type="Int64" />
    <property name="HASACCOUNTNUMBER" column="HASACCOUNTNUMBER" type="Int32" />
    <property name="HASSTARTDATE" column="HASSTARTDATE" type="DateTime" />
  </class>

  <class name="Fiben.LISTEDSECURITY" table="LISTEDSECURITY" schema="{{schema}}">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" type="Int64" />
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" type="DateTime" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" length="1024" />
  </class>

  <class name="Fiben.PERSON" table="PERSON" schema="{{schema}}">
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

  <class name="Fiben.SECURITIESTRANSACTION" table="SECURITIESTRANSACTION" schema="{{schema}}">
    <id name="SECURITIESTRANSACTIONID" column="SECURITIESTRANSACTIONID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISFACILITATEDBY" column="ISFACILITATEDBY" type="Int64" />
    <property name="HASPRICE" column="HASPRICE" type="Int64" />
    <property name="REFERSTO" column="REFERSTO" type="Int64" />
    <property name="HASTYPE" column="HASTYPE" type="String" length="1024" />
    <property name="HASSETTLEMENTDATE" column="HASSETTLEMENTDATE" type="DateTime" />
    <property name="HASCOUNT" column="HASCOUNT" type="Double" />
  </class>
</hibernate-mapping>
```

FILE: Fiben117.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben117Queries
{
    private const string Hql = """
        select oPerson.HASPERSONNAME, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME, oSecuritiesTransaction.HASTYPE, oSecuritiesTransaction.HASSETTLEMENTDATE, oSecuritiesTransaction.HASCOUNT
        from SECURITIESTRANSACTION oSecuritiesTransaction, LISTEDSECURITY oListedSecurity, FINANCIALSERVICEACCOUNT FinancialServiceAccount1, PERSON oPerson
        where oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
          and oSecuritiesTransaction.ISFACILITATEDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
          and FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
          and oSecuritiesTransaction.HASTYPE = '2'
          and oSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
          and oSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
          and oListedSecurity.HASLEGALNAME in (
            select oInnerListedSecurity.HASLEGALNAME
            from SECURITIESTRANSACTION oInnerSecuritiesTransaction, LISTEDSECURITY oInnerListedSecurity, FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1, PERSON oInnerPerson
            where oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
              and oInnerSecuritiesTransaction.ISFACILITATEDBY = innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
              and innerFinancialServiceAccount1.ISOWNEDBY = oInnerPerson.PERSONID
              and oInnerPerson.HASPERSONNAME = 'Koji Lucas'
              and oInnerSecuritiesTransaction.HASTYPE = '2'
              and oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
              and oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
          )
        """;

    public static IQuery Fiben117(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: Fiben117.hql | HqlQuery
```hql
select oPerson.HASPERSONNAME, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME, oSecuritiesTransaction.HASTYPE, oSecuritiesTransaction.HASSETTLEMENTDATE, oSecuritiesTransaction.HASCOUNT
from SECURITIESTRANSACTION oSecuritiesTransaction, LISTEDSECURITY oListedSecurity, FINANCIALSERVICEACCOUNT FinancialServiceAccount1, PERSON oPerson
where oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
  and oSecuritiesTransaction.ISFACILITATEDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
  and FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
  and oSecuritiesTransaction.HASTYPE = '2'
  and oSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
  and oSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
  and oListedSecurity.HASLEGALNAME in (
    select oInnerListedSecurity.HASLEGALNAME
    from SECURITIESTRANSACTION oInnerSecuritiesTransaction, LISTEDSECURITY oInnerListedSecurity, FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1, PERSON oInnerPerson
    where oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
      and oInnerSecuritiesTransaction.ISFACILITATEDBY = innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
      and innerFinancialServiceAccount1.ISOWNEDBY = oInnerPerson.PERSONID
      and oInnerPerson.HASPERSONNAME = 'Koji Lucas'
      and oInnerSecuritiesTransaction.HASTYPE = '2'
      and oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
      and oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
  )
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity namespace is Fiben, the namespace of the input; entity classes keep their names and property names.",
    "Entity classes are plain scalar classes with public virtual properties; foreign-key columns (ISOWNEDBY, ISMANAGEDBY, ISFACILITATEDBY, REFERSTO) are mapped as scalar properties, not as associations, so the query joins are written explicitly.",
    "Primary keys use the 'assigned' generator because the input and the table definitions specify no identity generation.",
    "All mapping entries are in one file Fiben.hbm.xml; class names are written without an assembly qualifier and the root element has no assembly attribute; every class carries schema=\"{{schema}}\".",
    "Column and property names are the uppercase names of the database; types are Int64, Int32, Double, String (length 1024) and DateTime (DATETIME2(6) is read and written through DateTime without a sql-type override).",
    "The query is written in HQL rather than LINQ; it is a single method Fiben117(ISession session) in the static class Fiben117Queries, because a class and a method cannot share the name Fiben117 in C#.",
    "The inner joins of the source are written as comma-separated entity joins with the join conditions in the where clause, which yields the same inner-join semantics.",
    "The IN subquery is kept as an HQL subquery with the same correlation-free structure as the source.",
    "The date and string literals of the source are kept verbatim in the HQL text and are compared by SQL Server exactly as the source compares them.",
    "The HQL text is duplicated as a raw string constant in the C# file and as the .hql file; the two contents are identical.",
    "The projection is returned as object[] rows in the order of the select clause, as the caller expects."
  ]
}
```