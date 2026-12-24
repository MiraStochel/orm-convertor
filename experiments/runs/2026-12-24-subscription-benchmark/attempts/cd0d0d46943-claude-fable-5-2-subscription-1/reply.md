FILE: FINANCIALSERVICEACCOUNT.cs | CSharpEntity
```csharp
using System;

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
using System;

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
using System;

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
using System;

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

  <class name="SECURITIESTRANSACTION" table="SECURITIESTRANSACTION" schema="{{schema}}">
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

public static class Fiben117Query
{
    private const string Hql = """
        select oPerson.HASPERSONNAME as oPerson_hasPersonName, oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName, oSecuritiesTransaction.HASTYPE as oSecuritiesTransaction_hasType, oSecuritiesTransaction.HASSETTLEMENTDATE as oSecuritiesTransaction_hasSettlementDate, oSecuritiesTransaction.HASCOUNT as oSecuritiesTransaction_hasCount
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
```hql
select oPerson.HASPERSONNAME as oPerson_hasPersonName, oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName, oSecuritiesTransaction.HASTYPE as oSecuritiesTransaction_hasType, oSecuritiesTransaction.HASSETTLEMENTDATE as oSecuritiesTransaction_hasSettlementDate, oSecuritiesTransaction.HASCOUNT as oSecuritiesTransaction_hasCount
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
      and oInnerSecuritiesTransaction.HASTYPE = '2'
      and oInnerPerson.HASPERSONNAME = 'Koji Lucas'
      and oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
      and oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
  )
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface carrying the user's e-mail address; it was ignored and not used in the translation.",
    "An environment block supplied by the interface (working directory, platform, shell, OS version, current date, model name and ID); only the model name was used, to fill in this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.7.0 only.",
    "A C# member cannot carry the name of its enclosing type, so the static class is named Fiben117Query and holds the method Fiben117(ISession session); the file is still named Fiben117.cs and the HQL file Fiben117.hql.",
    "The foreign-key columns stay scalar long? properties as in the input, with no many-to-one associations added. The INNER JOINs are therefore written as HQL theta joins (several entities in the from clause, join conditions in the where clause), which return the same rows as the source's inner joins.",
    "The constants of the source ('2', 'Koji Lucas' and the two date-time strings) are kept as string literals in the HQL, so SQL Server converts them to DATETIME2 as in the source and the query needs no parameters.",
    "The source's hasSettlementDate is written as the property HASSETTLEMENTDATE, because HQL property names are case-sensitive.",
    "The HQL select clause keeps the source's column aliases (oPerson_hasPersonName, ...) as HQL aliases; each row comes back as an object[] in the required field order.",
    "All ids are mapped with the generator 'assigned', since the BIGINT primary keys are not identity columns and the code only reads.",
    "DATETIME2(6) columns are mapped with the NHibernate type DateTime, FLOAT with Double, and NVARCHAR(1024) with String of length 1024.",
    "The schema is written unquoted as schema=\"{{schema}}\" on the root element and on every class, as the source SQL writes it; the real schema name is assumed to be a regular identifier that needs no quoting.",
    "All four classes are in one mapping document, Fiben.hbm.xml, with namespace=\"Fiben\" and no assembly attribute; the caller's build supplies the assembly name.",
    "Entity files carry 'using System;' for DateTime, although the caller's implicit usings already supply it."
  ]
}
```