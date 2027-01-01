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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true" default-lazy="false">

  <class name="Fiben.FINANCIALSERVICEACCOUNT" table="FINANCIALSERVICEACCOUNT" schema="{{schema}}">
    <id name="FINANCIALSERVICEACCOUNTID" column="FINANCIALSERVICEACCOUNTID">
      <generator class="assigned" />
    </id>
    <property name="ISOWNEDBY" column="ISOWNEDBY" />
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" />
    <property name="HASACCOUNTNUMBER" column="HASACCOUNTNUMBER" />
    <property name="HASSTARTDATE" column="HASSTARTDATE" />
  </class>

  <class name="Fiben.LISTEDSECURITY" table="LISTEDSECURITY" schema="{{schema}}">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID">
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" />
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" />
  </class>

  <class name="Fiben.PERSON" table="PERSON" schema="{{schema}}">
    <id name="PERSONID" column="PERSONID">
      <generator class="assigned" />
    </id>
    <property name="HASPLACEOFBIRTH" column="HASPLACEOFBIRTH" />
    <property name="HASCITIZENSHIP" column="HASCITIZENSHIP" />
    <property name="HASGENDER" column="HASGENDER" />
    <property name="HASDATEOFBIRTH" column="HASDATEOFBIRTH" />
    <property name="HASPERSONNAME" column="HASPERSONNAME" />
    <property name="HASLASTNAME" column="HASLASTNAME" />
    <property name="HASFIRSTNAME" column="HASFIRSTNAME" />
    <property name="HASMIDDLENAMEORINITIAL" column="HASMIDDLENAMEORINITIAL" />
  </class>

  <class name="Fiben.SECURITIESTRANSACTION" table="SECURITIESTRANSACTION" schema="{{schema}}">
    <id name="SECURITIESTRANSACTIONID" column="SECURITIESTRANSACTIONID">
      <generator class="assigned" />
    </id>
    <property name="ISFACILITATEDBY" column="ISFACILITATEDBY" />
    <property name="HASPRICE" column="HASPRICE" />
    <property name="REFERSTO" column="REFERSTO" />
    <property name="HASTYPE" column="HASTYPE" />
    <property name="HASSETTLEMENTDATE" column="HASSETTLEMENTDATE" />
    <property name="HASCOUNT" column="HASCOUNT" />
  </class>

</hibernate-mapping>
```

FILE: Fiben182Query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben182Query
{
    public static IQuery Fiben182(ISession session)
    {
        const string hql = @"select oPerson.HASPERSONNAME, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME, oSecuritiesTransaction.HASTYPE, oSecuritiesTransaction.HASSETTLEMENTDATE
from SECURITIESTRANSACTION oSecuritiesTransaction, LISTEDSECURITY oListedSecurity, FINANCIALSERVICEACCOUNT oFinancialServiceAccount, PERSON oPerson
where oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
  and oSecuritiesTransaction.ISFACILITATEDBY = oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
  and oFinancialServiceAccount.ISMANAGEDBY = oPerson.PERSONID
  and oSecuritiesTransaction.HASTYPE = :hasType
  and oSecuritiesTransaction.HASSETTLEMENTDATE >= :fromDate
  and oSecuritiesTransaction.HASSETTLEMENTDATE <= :toDate
  and oListedSecurity.HASTICKERSYMBOL in (
    select oInnerListedSecurity.HASTICKERSYMBOL
    from SECURITIESTRANSACTION oInnerSecuritiesTransaction, LISTEDSECURITY oInnerListedSecurity, FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount, PERSON oInnerPerson
    where oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
      and oInnerSecuritiesTransaction.ISFACILITATEDBY = oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
      and oInnerFinancialServiceAccount.ISMANAGEDBY = oInnerPerson.PERSONID
      and oInnerSecuritiesTransaction.HASTYPE = :innerHasType
      and oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= :innerFromDate
      and oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= :innerToDate
      and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
  )";

        return session.CreateQuery(hql)
            .SetString("hasType", "1")
            .SetDateTime("fromDate", new DateTime(2015, 1, 1, 0, 0, 0))
            .SetDateTime("toDate", new DateTime(2018, 12, 31, 23, 59, 0))
            .SetString("innerHasType", "2")
            .SetDateTime("innerFromDate", new DateTime(2015, 1, 1, 0, 0, 0))
            .SetDateTime("innerToDate", new DateTime(2018, 12, 31, 23, 59, 0));
    }
}
```

FILE: Fiben182.hql | HqlQuery
```hql
select oPerson.HASPERSONNAME, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME, oSecuritiesTransaction.HASTYPE, oSecuritiesTransaction.HASSETTLEMENTDATE
from SECURITIESTRANSACTION oSecuritiesTransaction, LISTEDSECURITY oListedSecurity, FINANCIALSERVICEACCOUNT oFinancialServiceAccount, PERSON oPerson
where oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
  and oSecuritiesTransaction.ISFACILITATEDBY = oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
  and oFinancialServiceAccount.ISMANAGEDBY = oPerson.PERSONID
  and oSecuritiesTransaction.HASTYPE = :hasType
  and oSecuritiesTransaction.HASSETTLEMENTDATE >= :fromDate
  and oSecuritiesTransaction.HASSETTLEMENTDATE <= :toDate
  and oListedSecurity.HASTICKERSYMBOL in (
    select oInnerListedSecurity.HASTICKERSYMBOL
    from SECURITIESTRANSACTION oInnerSecuritiesTransaction, LISTEDSECURITY oInnerListedSecurity, FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount, PERSON oInnerPerson
    where oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
      and oInnerSecuritiesTransaction.ISFACILITATEDBY = oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
      and oInnerFinancialServiceAccount.ISMANAGEDBY = oInnerPerson.PERSONID
      and oInnerSecuritiesTransaction.HASTYPE = :innerHasType
      and oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= :innerFromDate
      and oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= :innerToDate
      and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
  )
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entities carry the foreign-key columns as plain scalar properties; no many-to-one or other associations are mapped, so the joins in Fiben182 are theta-style joins written in the where clause, which yield the same inner-join rows.",
    "The mapping uses the namespace Fiben from the input; entity names are the fully qualified Fiben.X names, and the short names are resolved through auto-import.",
    "Primary keys use the assigned generator, since the input gives the ids and no generation strategy.",
    "Property types are left to reflection from the entity properties (nullable .NET types map to nullable columns); no type attributes are written.",
    "The mapping file is a single file named Fiben.hbm.xml covering all four entities, and it carries no assembly attribute.",
    "The query class is named Fiben182Query because a member named Fiben182 inside a class of the same name is not allowed in C#; the method keeps the name Fiben182 and takes only ISession.",
    "The HQL text is held as a constant in the C# method and also written in Fiben182.hql, with identical content.",
    "The SQL literals are passed as typed parameters set in the method: the strings '1' and '2' as strings, and the two date-time literals as DateTime values 2015-01-01 00:00:00 and 2018-12-31 23:59:00, which equal the literal values exactly, so the comparisons against the DATETIME2(6) column select the same rows.",
    "The outer and inner subqueries receive separate parameter names (hasType/innerHasType and so on) to avoid relying on repeated named parameters.",
    "The projection omits the SQL column aliases because the contract fixes the field order, and an array of values per row is what HQL returns for this select.",
    "The correlated reference to the outer alias oPerson inside the IN subquery is assumed to be supported by NHibernate 5.7.0 HQL.",
    "The HQL-supplied IN subquery is assumed to be supported by NHibernate 5.7.0 HQL with a single-property select.",
    "The text that NHibernate sends for the string and date-time parameters is assumed to compare with the BIN2 columns and the DATETIME2 column in the same way as the original literals."
  ]
}
```