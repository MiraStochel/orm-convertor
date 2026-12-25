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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">

  <class name="FINANCIALSERVICEACCOUNT" table="FINANCIALSERVICEACCOUNT" schema="{{schema}}">
    <id name="FINANCIALSERVICEACCOUNTID" column="FINANCIALSERVICEACCOUNTID">
      <generator class="assigned" />
    </id>
    <property name="ISOWNEDBY" column="ISOWNEDBY" />
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" />
    <property name="HASACCOUNTNUMBER" column="HASACCOUNTNUMBER" />
    <property name="HASSTARTDATE" column="HASSTARTDATE" />
  </class>

  <class name="LISTEDSECURITY" table="LISTEDSECURITY" schema="{{schema}}">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID">
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" />
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" length="1024" />
  </class>

  <class name="PERSON" table="PERSON" schema="{{schema}}">
    <id name="PERSONID" column="PERSONID">
      <generator class="assigned" />
    </id>
    <property name="HASPLACEOFBIRTH" column="HASPLACEOFBIRTH" />
    <property name="HASCITIZENSHIP" column="HASCITIZENSHIP" />
    <property name="HASGENDER" column="HASGENDER" length="1024" />
    <property name="HASDATEOFBIRTH" column="HASDATEOFBIRTH" />
    <property name="HASPERSONNAME" column="HASPERSONNAME" length="1024" />
    <property name="HASLASTNAME" column="HASLASTNAME" length="1024" />
    <property name="HASFIRSTNAME" column="HASFIRSTNAME" length="1024" />
    <property name="HASMIDDLENAMEORINITIAL" column="HASMIDDLENAMEORINITIAL" length="1024" />
  </class>

  <class name="SECURITIESTRANSACTION" table="SECURITIESTRANSACTION" schema="{{schema}}">
    <id name="SECURITIESTRANSACTIONID" column="SECURITIESTRANSACTIONID">
      <generator class="assigned" />
    </id>
    <property name="ISFACILITATEDBY" column="ISFACILITATEDBY" />
    <property name="HASPRICE" column="HASPRICE" />
    <property name="REFERSTO" column="REFERSTO" />
    <property name="HASTYPE" column="HASTYPE" length="1024" />
    <property name="HASSETTLEMENTDATE" column="HASSETTLEMENTDATE" />
    <property name="HASCOUNT" column="HASCOUNT" />
  </class>

</hibernate-mapping>
```

FILE: Fiben117.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben117Query
{
    private const string Hql = """
        select oPerson.HASPERSONNAME as oPerson_hasPersonName,
               oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol,
               oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName,
               oSecuritiesTransaction.HASTYPE as oSecuritiesTransaction_hasType,
               oSecuritiesTransaction.HASSETTLEMENTDATE as oSecuritiesTransaction_hasSettlementDate,
               oSecuritiesTransaction.HASCOUNT as oSecuritiesTransaction_hasCount
        from SECURITIESTRANSACTION oSecuritiesTransaction,
             LISTEDSECURITY oListedSecurity,
             FINANCIALSERVICEACCOUNT financialServiceAccount1,
             PERSON oPerson
        where oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
          and oSecuritiesTransaction.ISFACILITATEDBY = financialServiceAccount1.FINANCIALSERVICEACCOUNTID
          and financialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
          and oSecuritiesTransaction.HASTYPE = '2'
          and oSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
          and oSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
          and oListedSecurity.HASLEGALNAME in (
            select oInnerListedSecurity.HASLEGALNAME
            from SECURITIESTRANSACTION oInnerSecuritiesTransaction,
                 LISTEDSECURITY oInnerListedSecurity,
                 FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1,
                 PERSON oInnerPerson
            where oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
              and oInnerSecuritiesTransaction.ISFACILITATEDBY = innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
              and innerFinancialServiceAccount1.ISOWNEDBY = oInnerPerson.PERSONID
              and oInnerSecuritiesTransaction.HASTYPE = '2'
              and oInnerPerson.HASPERSONNAME = 'Koji Lucas'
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
```sql
select oPerson.HASPERSONNAME as oPerson_hasPersonName,
       oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol,
       oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName,
       oSecuritiesTransaction.HASTYPE as oSecuritiesTransaction_hasType,
       oSecuritiesTransaction.HASSETTLEMENTDATE as oSecuritiesTransaction_hasSettlementDate,
       oSecuritiesTransaction.HASCOUNT as oSecuritiesTransaction_hasCount
from SECURITIESTRANSACTION oSecuritiesTransaction,
     LISTEDSECURITY oListedSecurity,
     FINANCIALSERVICEACCOUNT financialServiceAccount1,
     PERSON oPerson
where oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
  and oSecuritiesTransaction.ISFACILITATEDBY = financialServiceAccount1.FINANCIALSERVICEACCOUNTID
  and financialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
  and oSecuritiesTransaction.HASTYPE = '2'
  and oSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
  and oSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
  and oListedSecurity.HASLEGALNAME in (
    select oInnerListedSecurity.HASLEGALNAME
    from SECURITIESTRANSACTION oInnerSecuritiesTransaction,
         LISTEDSECURITY oInnerListedSecurity,
         FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1,
         PERSON oInnerPerson
    where oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
      and oInnerSecuritiesTransaction.ISFACILITATEDBY = innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
      and innerFinancialServiceAccount1.ISOWNEDBY = oInnerPerson.PERSONID
      and oInnerSecuritiesTransaction.HASTYPE = '2'
      and oInnerPerson.HASPERSONNAME = 'Koji Lucas'
      and oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
      and oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
  )
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "Claude Code context block with the user's email address (supplied automatically; not used in the translation)",
    "System prompt of the agent interface, with a note on writing speed and time estimates (not used in the translation)",
    "Environment information from the interface: working directory, platform, shell, OS version, model name, current date (used only to name the model in this report)"
  ],
  "assumptions": [
    "The foreign key columns stay scalar long? properties, as in the input classes, instead of becoming many-to-one associations, so that the property names and types are kept.",
    "Because no associations are mapped, the inner joins are written in HQL as a comma-separated from clause with the join conditions in the where clause; this is equivalent to the inner joins of the source.",
    "The primary keys are mapped with the generator 'assigned', because the tables have no identity column or sequence.",
    "The string and date constants stay literals in the HQL, as in the source; SQL Server converts the date literals implicitly to datetime2 in both versions.",
    "The static class is named Fiben117Query, because a C# member cannot have the same name as its enclosing type; the method keeps the name Fiben117.",
    "The mapping document names the classes through the namespace attribute 'Fiben' and leaves out the assembly attribute, which the caller's build supplies.",
    "The column alias inside the IN subquery is omitted, because it has no effect on the result.",
    "The translation was neither compiled nor run."
  ]
}
```