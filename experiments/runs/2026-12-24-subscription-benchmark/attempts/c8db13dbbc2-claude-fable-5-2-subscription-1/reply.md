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

  <class name="LISTEDSECURITY" table="LISTEDSECURITY" schema="{{schema}}">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" type="Int64" not-null="false" />
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" type="DateTime" not-null="false" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" length="1024" not-null="false" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" length="1024" not-null="false" />
  </class>

  <class name="SECURITIESTRANSACTION" table="SECURITIESTRANSACTION" schema="{{schema}}">
    <id name="SECURITIESTRANSACTIONID" column="SECURITIESTRANSACTIONID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISFACILITATEDBY" column="ISFACILITATEDBY" type="Int64" not-null="false" />
    <property name="HASPRICE" column="HASPRICE" type="Int64" not-null="false" />
    <property name="REFERSTO" column="REFERSTO" type="Int64" not-null="false" />
    <property name="HASTYPE" column="HASTYPE" type="String" length="1024" not-null="false" />
    <property name="HASSETTLEMENTDATE" column="HASSETTLEMENTDATE" type="DateTime" not-null="false" />
    <property name="HASCOUNT" column="HASCOUNT" type="Double" not-null="false" />
  </class>

</hibernate-mapping>
```

FILE: Fiben52.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben52Query
{
    public static IQuery Fiben52(ISession session)
    {
        const string hql =
            "select sum(oSecuritiesTransaction.HASCOUNT) as AggResult1, " +
            "oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol, " +
            "oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName " +
            "from SECURITIESTRANSACTION oSecuritiesTransaction, LISTEDSECURITY oListedSecurity " +
            "where oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID " +
            "and oSecuritiesTransaction.HASTYPE = '1' " +
            "and oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation' " +
            "and oSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000' " +
            "and oSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000' " +
            "group by oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME";

        return session.CreateQuery(hql);
    }
}
```

FILE: Fiben52.hql | HqlQuery
```hql
select sum(oSecuritiesTransaction.HASCOUNT) as AggResult1, oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName
from SECURITIESTRANSACTION oSecuritiesTransaction, LISTEDSECURITY oListedSecurity
where oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
  and oSecuritiesTransaction.HASTYPE = '1'
  and oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
  and oSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
  and oSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
group by oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a user-account context containing the user's email address; it was ignored and is not reproduced here.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model identity); only the model identity was used, to fill in the 'model' field of this report."
  ],
  "assumptions": [
    "REFERSTO stays a scalar long? property, as in the input, rather than becoming a many-to-one association. The inner join is therefore written as an HQL theta join (two entities in the from clause plus an equality in the where clause), which returns the same rows as the source INNER JOIN.",
    "The string and date-time literals of the source are kept as inline HQL string literals, so the generated T-SQL compares the DATETIME2(6) column with the same literals as the source and SQL Server converts them implicitly in the same way.",
    "The query method is named Fiben52 and sits in a static class named Fiben52Query, because a C# member cannot have the name of its enclosing type.",
    "The select aliases (AggResult1, oListedSecurity_hasTickerSymbol, oListedSecurity_hasLegalName) are kept in the HQL for readability; each row comes back as object[] in the order AggResult1 (Double, or null), HASTICKERSYMBOL, HASLEGALNAME.",
    "Both identifiers are mapped with generator 'assigned', since the tables have no IDENTITY columns and the translation only reads data.",
    "One mapping document (Fiben.hbm.xml) covers both entities. {{schema}} is written unquoted on the root element and on each class element, matching the unquoted use in the source SQL.",
    "Table and column names are left unquoted, since none of them is a T-SQL reserved word.",
    "The NHibernate type 'DateTime' is used for the DATETIME2(6) columns; with MsSql2012Dialect it maps to datetime2.",
    "The entity files carry 'using System;' explicitly, although the caller's implicit usings would also supply it."
  ]
}
```