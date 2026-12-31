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

  <class name="Fiben.FINANCIALSERVICEACCOUNT" table="{{schema}}.FINANCIALSERVICEACCOUNT">
    <id name="FINANCIALSERVICEACCOUNTID" column="FINANCIALSERVICEACCOUNTID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISOWNEDBY" column="ISOWNEDBY" type="Int64" />
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" type="Int64" />
    <property name="HASACCOUNTNUMBER" column="HASACCOUNTNUMBER" type="Int32" />
    <property name="HASSTARTDATE" column="HASSTARTDATE" type="DateTime" />
  </class>

  <class name="Fiben.LISTEDSECURITY" table="{{schema}}.LISTEDSECURITY">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" type="Int64" />
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" type="DateTime" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" length="1024" />
  </class>

  <class name="Fiben.PERSON" table="{{schema}}.PERSON">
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

  <class name="Fiben.SECURITIESTRANSACTION" table="{{schema}}.SECURITIESTRANSACTION">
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

FILE: Fiben117Query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben117Query
{
    public static IQuery Fiben117(ISession session)
    {
        const string hql = """
            select
                oPerson.HASPERSONNAME as oPerson_hasPersonName,
                oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol,
                oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName,
                oSecuritiesTransaction.HASTYPE as oSecuritiesTransaction_hasType,
                oSecuritiesTransaction.HASSETTLEMENTDATE as oSecuritiesTransaction_hasSettlementDate,
                oSecuritiesTransaction.HASCOUNT as oSecuritiesTransaction_hasCount
            from Fiben.SECURITIESTRANSACTION oSecuritiesTransaction,
                 Fiben.LISTEDSECURITY oListedSecurity,
                 Fiben.FINANCIALSERVICEACCOUNT FinancialServiceAccount1,
                 Fiben.PERSON oPerson
            where oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
              and oSecuritiesTransaction.ISFACILITATEDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
              and FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
              and oSecuritiesTransaction.HASTYPE = :transactionType
              and oSecuritiesTransaction.HASSETTLEMENTDATE >= :startDate
              and oSecuritiesTransaction.HASSETTLEMENTDATE <= :endDate
              and oListedSecurity.HASLEGALNAME in (
                  select oInnerListedSecurity.HASLEGALNAME
                  from Fiben.SECURITIESTRANSACTION oInnerSecuritiesTransaction,
                       Fiben.LISTEDSECURITY oInnerListedSecurity,
                       Fiben.FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1,
                       Fiben.PERSON oInnerPerson
                  where oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
                    and oInnerSecuritiesTransaction.ISFACILITATEDBY = innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
                    and innerFinancialServiceAccount1.ISOWNEDBY = oInnerPerson.PERSONID
                    and oInnerSecuritiesTransaction.HASTYPE = :transactionType
                    and oInnerPerson.HASPERSONNAME = :personName
                    and oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= :startDate
                    and oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= :endDate
              )
            """;

        return session.CreateQuery(hql)
            .SetParameter("transactionType", "2")
            .SetParameter("personName", "Koji Lucas")
            .SetParameter("startDate", new DateTime(2016, 1, 1, 0, 0, 0))
            .SetParameter("endDate", new DateTime(2016, 12, 31, 23, 59, 0));
    }
}
```

FILE: Fiben117.hql | HqlQuery
```hql
select
    oPerson.HASPERSONNAME as oPerson_hasPersonName,
    oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol,
    oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName,
    oSecuritiesTransaction.HASTYPE as oSecuritiesTransaction_hasType,
    oSecuritiesTransaction.HASSETTLEMENTDATE as oSecuritiesTransaction_hasSettlementDate,
    oSecuritiesTransaction.HASCOUNT as oSecuritiesTransaction_hasCount
from Fiben.SECURITIESTRANSACTION oSecuritiesTransaction,
     Fiben.LISTEDSECURITY oListedSecurity,
     Fiben.FINANCIALSERVICEACCOUNT FinancialServiceAccount1,
     Fiben.PERSON oPerson
where oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
  and oSecuritiesTransaction.ISFACILITATEDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
  and FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
  and oSecuritiesTransaction.HASTYPE = :transactionType
  and oSecuritiesTransaction.HASSETTLEMENTDATE >= :startDate
  and oSecuritiesTransaction.HASSETTLEMENTDATE <= :endDate
  and oListedSecurity.HASLEGALNAME in (
      select oInnerListedSecurity.HASLEGALNAME
      from Fiben.SECURITIESTRANSACTION oInnerSecuritiesTransaction,
           Fiben.LISTEDSECURITY oInnerListedSecurity,
           Fiben.FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1,
           Fiben.PERSON oInnerPerson
      where oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
        and oInnerSecuritiesTransaction.ISFACILITATEDBY = innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
        and innerFinancialServiceAccount1.ISOWNEDBY = oInnerPerson.PERSONID
        and oInnerSecuritiesTransaction.HASTYPE = :transactionType
        and oInnerPerson.HASPERSONNAME = :personName
        and oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= :startDate
        and oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= :endDate
  )
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All four entities are mapped in one combined hbm.xml document, with foreign-key columns mapped as scalar properties and assigned ID generators.",
    "The schema placeholder is retained literally as {{schema}} in every table mapping.",
    "INNER JOINs are expressed as HQL comma joins with equivalent equality predicates, preserving inner-join and NULL-exclusion semantics.",
    "The IN subquery is retained as an HQL IN subquery so duplicate and NULL semantics remain equivalent to the source SQL.",
    "SQL literals are bound as named HQL parameters with invariant string and exact DateTime values; the date bounds are 2016-01-01 00:00:00 and 2016-12-31 23:59:00.",
    "The static query class is named Fiben117Query so that the required method can be named Fiben117 without conflicting with its enclosing type."
  ]
}
```