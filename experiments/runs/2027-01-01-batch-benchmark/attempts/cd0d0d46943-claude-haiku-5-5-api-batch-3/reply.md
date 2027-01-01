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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben" default-lazy="false">
  <class name="FINANCIALSERVICEACCOUNT" table="FINANCIALSERVICEACCOUNT" schema="{{schema}}">
    <id name="FINANCIALSERVICEACCOUNTID" column="FINANCIALSERVICEACCOUNTID" type="long">
      <generator class="assigned" />
    </id>
    <property name="ISOWNEDBY" column="ISOWNEDBY" type="long" />
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" type="long" />
    <property name="HASACCOUNTNUMBER" column="HASACCOUNTNUMBER" type="int" />
    <property name="HASSTARTDATE" column="HASSTARTDATE" type="DateTime" />
  </class>

  <class name="LISTEDSECURITY" table="LISTEDSECURITY" schema="{{schema}}">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID" type="long">
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" type="long" />
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" type="DateTime" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="string" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="string" length="1024" />
  </class>

  <class name="PERSON" table="PERSON" schema="{{schema}}">
    <id name="PERSONID" column="PERSONID" type="long">
      <generator class="assigned" />
    </id>
    <property name="HASPLACEOFBIRTH" column="HASPLACEOFBIRTH" type="long" />
    <property name="HASCITIZENSHIP" column="HASCITIZENSHIP" type="long" />
    <property name="HASGENDER" column="HASGENDER" type="string" length="1024" />
    <property name="HASDATEOFBIRTH" column="HASDATEOFBIRTH" type="DateTime" />
    <property name="HASPERSONNAME" column="HASPERSONNAME" type="string" length="1024" />
    <property name="HASLASTNAME" column="HASLASTNAME" type="string" length="1024" />
    <property name="HASFIRSTNAME" column="HASFIRSTNAME" type="string" length="1024" />
    <property name="HASMIDDLENAMEORINITIAL" column="HASMIDDLENAMEORINITIAL" type="string" length="1024" />
  </class>

  <class name="SECURITIESTRANSACTION" table="SECURITIESTRANSACTION" schema="{{schema}}">
    <id name="SECURITIESTRANSACTIONID" column="SECURITIESTRANSACTIONID" type="long">
      <generator class="assigned" />
    </id>
    <property name="ISFACILITATEDBY" column="ISFACILITATEDBY" type="long" />
    <property name="HASPRICE" column="HASPRICE" type="long" />
    <property name="REFERSTO" column="REFERSTO" type="long" />
    <property name="HASTYPE" column="HASTYPE" type="string" length="1024" />
    <property name="HASSETTLEMENTDATE" column="HASSETTLEMENTDATE" type="DateTime" />
    <property name="HASCOUNT" column="HASCOUNT" type="double" />
  </class>
</hibernate-mapping>
```

FILE: Fiben117Query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben117Query
{
    public static IQuery Fiben117(ISession session)
    {
        const string hql = """
            select oPerson.HASPERSONNAME, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME, oSecuritiesTransaction.HASTYPE, oSecuritiesTransaction.HASSETTLEMENTDATE, oSecuritiesTransaction.HASCOUNT
            from SECURITIESTRANSACTION oSecuritiesTransaction
            inner join LISTEDSECURITY oListedSecurity on oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
            inner join FINANCIALSERVICEACCOUNT FinancialServiceAccount1 on oSecuritiesTransaction.ISFACILITATEDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
            inner join PERSON oPerson on FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
            where oSecuritiesTransaction.HASTYPE = '2'
              and oSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
              and oSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
              and oListedSecurity.HASLEGALNAME in (
                select oInnerListedSecurity.HASLEGALNAME
                from SECURITIESTRANSACTION oInnerSecuritiesTransaction
                inner join LISTEDSECURITY oInnerListedSecurity on oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
                inner join FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1 on oInnerSecuritiesTransaction.ISFACILITATEDBY = innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
                inner join PERSON oInnerPerson on innerFinancialServiceAccount1.ISOWNEDBY = oInnerPerson.PERSONID
                where oInnerSecuritiesTransaction.HASTYPE = '2'
                  and oInnerPerson.HASPERSONNAME = 'Koji Lucas'
                  and oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
                  and oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
              )
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: Fiben117.hql | HqlQuery
```sql
select oPerson.HASPERSONNAME, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME, oSecuritiesTransaction.HASTYPE, oSecuritiesTransaction.HASSETTLEMENTDATE, oSecuritiesTransaction.HASCOUNT
from SECURITIESTRANSACTION oSecuritiesTransaction
inner join LISTEDSECURITY oListedSecurity on oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
inner join FINANCIALSERVICEACCOUNT FinancialServiceAccount1 on oSecuritiesTransaction.ISFACILITATEDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
inner join PERSON oPerson on FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
where oSecuritiesTransaction.HASTYPE = '2'
  and oSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
  and oSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
  and oListedSecurity.HASLEGALNAME in (
    select oInnerListedSecurity.HASLEGALNAME
    from SECURITIESTRANSACTION oInnerSecuritiesTransaction
    inner join LISTEDSECURITY oInnerListedSecurity on oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
    inner join FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1 on oInnerSecuritiesTransaction.ISFACILITATEDBY = innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
    inner join PERSON oInnerPerson on innerFinancialServiceAccount1.ISOWNEDBY = oInnerPerson.PERSONID
    where oInnerSecuritiesTransaction.HASTYPE = '2'
      and oInnerPerson.HASPERSONNAME = 'Koji Lucas'
      and oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
      and oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
  )
```

REPORT:
```json
{
  "model": "Claude (Anthropic), model version not self-reported",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes keep the input's uppercase names and namespace Fiben; properties are public virtual, with nullable reference types and Nullable value types as in the input.",
    "One mapping document Fiben.hbm.xml covers all four entities. It uses namespace=\"Fiben\" so the class names resolve, schema=\"{{schema}}\" on each class, and no assembly attribute.",
    "Identifiers use the 'assigned' generator, because the input states no generation strategy and the tables declare no identity.",
    "Foreign-key columns (ISOWNEDBY, ISMANAGEDBY, ISFACILITATEDBY, REFERSTO) are mapped as plain long properties, not as many-to-one associations, because the entity classes hold them as scalar values and the source query joins on them explicitly.",
    "Column types: BIGINT to long, INT to int, FLOAT to double, DATETIME2 to DateTime, NVARCHAR to string with length 1024. These types are used for reading; the translation writes no rows.",
    "The query is written in HQL with ad-hoc entity joins (inner join ... on ...), which NHibernate 5.7 supports. The join and subquery structure follows the source SQL one-to-one.",
    "The date and string literals stay as literals in the HQL text, as in the source SQL, so that SQL Server performs the same implicit conversions and collation comparisons. The source query has no parameters, so the method has only the session parameter.",
    "The projection lists the six fields without HQL 'as' aliases, because column aliases are not reliably supported in NHibernate HQL select clauses. Rows come back as object[] in the source order.",
    "The C# class holding the method is named Fiben117Query, because a class and a method cannot share the name Fiben117 in the same scope; the method is Fiben117 as required.",
    "The HQL text is embedded in the C# file as a raw string literal and also written as Fiben117.hql, as required by the role list.",
    "No SQL-text file is written, because the query is HQL and no native SQL is used.",
    "The DATEFORMAT, language and collation defaults named in the environment are assumed to make the date literals unambiguous (ISO yyyy-mm-dd hh:mi:ss.mmm form), so they behave as in the source."
  ]
}
```