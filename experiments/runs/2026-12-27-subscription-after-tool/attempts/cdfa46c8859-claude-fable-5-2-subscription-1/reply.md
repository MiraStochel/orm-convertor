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

FILE: FINANCIALSERVICEACCOUNT.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
    <class name="FINANCIALSERVICEACCOUNT" table="FINANCIALSERVICEACCOUNT" schema="{{schema}}">
        <id name="FINANCIALSERVICEACCOUNTID" column="FINANCIALSERVICEACCOUNTID" type="Int64">
            <generator class="assigned" />
        </id>
        <property name="ISOWNEDBY" not-null="false" type="Int64" />
        <property name="ISMANAGEDBY" not-null="false" type="Int64" />
        <property name="HASACCOUNTNUMBER" not-null="false" type="Int32" />
        <property name="HASSTARTDATE" not-null="false" type="DateTime" precision="6" />
    </class>
</hibernate-mapping>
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

FILE: LISTEDSECURITY.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
    <class name="LISTEDSECURITY" table="LISTEDSECURITY" schema="{{schema}}">
        <id name="LISTEDSECURITYID" column="LISTEDSECURITYID" type="Int64">
            <generator class="assigned" />
        </id>
        <property name="HASLASTTRADEDVALUE" not-null="false" type="Int64" />
        <property name="HASLISTINGDATE" not-null="false" type="DateTime" precision="6" />
        <property name="HASTICKERSYMBOL" not-null="false" type="String" length="1024" />
        <property name="HASLEGALNAME" not-null="false" type="String" length="1024" />
    </class>
</hibernate-mapping>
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

FILE: PERSON.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
    <class name="PERSON" table="PERSON" schema="{{schema}}">
        <id name="PERSONID" column="PERSONID" type="Int64">
            <generator class="assigned" />
        </id>
        <property name="HASPLACEOFBIRTH" not-null="false" type="Int64" />
        <property name="HASCITIZENSHIP" not-null="false" type="Int64" />
        <property name="HASGENDER" not-null="false" type="String" length="1024" />
        <property name="HASDATEOFBIRTH" not-null="false" type="DateTime" precision="6" />
        <property name="HASPERSONNAME" not-null="false" type="String" length="1024" />
        <property name="HASLASTNAME" not-null="false" type="String" length="1024" />
        <property name="HASFIRSTNAME" not-null="false" type="String" length="1024" />
        <property name="HASMIDDLENAMEORINITIAL" not-null="false" type="String" length="1024" />
    </class>
</hibernate-mapping>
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

FILE: SECURITIESTRANSACTION.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
    <class name="SECURITIESTRANSACTION" table="SECURITIESTRANSACTION" schema="{{schema}}">
        <id name="SECURITIESTRANSACTIONID" column="SECURITIESTRANSACTIONID" type="Int64">
            <generator class="assigned" />
        </id>
        <property name="ISFACILITATEDBY" not-null="false" type="Int64" />
        <property name="HASPRICE" not-null="false" type="Int64" />
        <property name="REFERSTO" not-null="false" type="Int64" />
        <property name="HASTYPE" not-null="false" type="String" length="1024" />
        <property name="HASSETTLEMENTDATE" not-null="false" type="DateTime" precision="6" />
        <property name="HASCOUNT" not-null="false" type="Double" />
    </class>
</hibernate-mapping>
```

FILE: Fiben182Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Fiben;

public static class Fiben182Query
{
public static IQuery Fiben182(ISession session)
{
    return session.CreateQuery(
        """
        select oPerson.HASPERSONNAME as oPerson_hasPersonName, oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName, oSecuritiesTransaction.HASTYPE as oSecuritiesTransaction_hasType, oSecuritiesTransaction.HASSETTLEMENTDATE as oSecuritiesTransaction_hasSettlementDate
        from SECURITIESTRANSACTION oSecuritiesTransaction
            inner join LISTEDSECURITY oListedSecurity with oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
            inner join FINANCIALSERVICEACCOUNT oFinancialServiceAccount with oSecuritiesTransaction.ISFACILITATEDBY = oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
            inner join PERSON oPerson with oFinancialServiceAccount.ISMANAGEDBY = oPerson.PERSONID
        where oSecuritiesTransaction.HASTYPE = '1' and oSecuritiesTransaction.HASSETTLEMENTDATE >= '2015-01-01T00:00:00' and oSecuritiesTransaction.HASSETTLEMENTDATE <= '2018-12-31T23:59:00' and oListedSecurity.HASTICKERSYMBOL in (select oInnerListedSecurity.HASTICKERSYMBOL as oInnerListedSecurity_hasTickerSymbol from SECURITIESTRANSACTION oInnerSecuritiesTransaction inner join LISTEDSECURITY oInnerListedSecurity with oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID inner join FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount with oInnerSecuritiesTransaction.ISFACILITATEDBY = oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID inner join PERSON oInnerPerson with oInnerFinancialServiceAccount.ISMANAGEDBY = oInnerPerson.PERSONID where oInnerSecuritiesTransaction.HASTYPE = '2' and oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= '2015-01-01T00:00:00' and oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= '2018-12-31T23:59:00' and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME)
        """);
}
}
```

FILE: HqlQuery.hql | HqlQuery
```hql
select oPerson.HASPERSONNAME as oPerson_hasPersonName, oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName, oSecuritiesTransaction.HASTYPE as oSecuritiesTransaction_hasType, oSecuritiesTransaction.HASSETTLEMENTDATE as oSecuritiesTransaction_hasSettlementDate
from SECURITIESTRANSACTION oSecuritiesTransaction
    inner join LISTEDSECURITY oListedSecurity with oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
    inner join FINANCIALSERVICEACCOUNT oFinancialServiceAccount with oSecuritiesTransaction.ISFACILITATEDBY = oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
    inner join PERSON oPerson with oFinancialServiceAccount.ISMANAGEDBY = oPerson.PERSONID
where oSecuritiesTransaction.HASTYPE = '1' and oSecuritiesTransaction.HASSETTLEMENTDATE >= '2015-01-01T00:00:00' and oSecuritiesTransaction.HASSETTLEMENTDATE <= '2018-12-31T23:59:00' and oListedSecurity.HASTICKERSYMBOL in (select oInnerListedSecurity.HASTICKERSYMBOL as oInnerListedSecurity_hasTickerSymbol from SECURITIESTRANSACTION oInnerSecuritiesTransaction inner join LISTEDSECURITY oInnerListedSecurity with oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID inner join FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount with oInnerSecuritiesTransaction.ISFACILITATEDBY = oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID inner join PERSON oInnerPerson with oInnerFinancialServiceAccount.ISMANAGEDBY = oInnerPerson.PERSONID where oInnerSecuritiesTransaction.HASTYPE = '2' and oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= '2015-01-01T00:00:00' and oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= '2018-12-31T23:59:00' and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME)
```

FILE: Fiben182LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Fiben;

public static class Fiben182LinqQuery
{
public static IQueryable Fiben182(ISession session)
{
    return session.Query<SECURITIESTRANSACTION>()
        .Join(session.Query<LISTEDSECURITY>(), oSecuritiesTransaction => oSecuritiesTransaction.REFERSTO, oListedSecurity => oListedSecurity.LISTEDSECURITYID, (oSecuritiesTransaction, oListedSecurity) => new { oSecuritiesTransaction, oListedSecurity })
        .Join(session.Query<FINANCIALSERVICEACCOUNT>(), t => t.oSecuritiesTransaction.ISFACILITATEDBY, oFinancialServiceAccount => oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID, (t, oFinancialServiceAccount) => new { t.oSecuritiesTransaction, t.oListedSecurity, oFinancialServiceAccount })
        .Join(session.Query<PERSON>(), t => t.oFinancialServiceAccount.ISMANAGEDBY, oPerson => oPerson.PERSONID, (t, oPerson) => new { t.oSecuritiesTransaction, t.oListedSecurity, t.oFinancialServiceAccount, oPerson })
        .Where(t => t.oSecuritiesTransaction.HASTYPE == "1" && t.oSecuritiesTransaction.HASSETTLEMENTDATE >= DateTime.Parse("2015-01-01 00:00:00") && t.oSecuritiesTransaction.HASSETTLEMENTDATE <= DateTime.Parse("2018-12-31 23:59:00") && session.Query<SECURITIESTRANSACTION>().Join(session.Query<LISTEDSECURITY>(), oInnerSecuritiesTransaction => oInnerSecuritiesTransaction.REFERSTO, oInnerListedSecurity => oInnerListedSecurity.LISTEDSECURITYID, (oInnerSecuritiesTransaction, oInnerListedSecurity) => new { oInnerSecuritiesTransaction, oInnerListedSecurity }).Join(session.Query<FINANCIALSERVICEACCOUNT>(), row => row.oInnerSecuritiesTransaction.ISFACILITATEDBY, oInnerFinancialServiceAccount => oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID, (row, oInnerFinancialServiceAccount) => new { row.oInnerSecuritiesTransaction, row.oInnerListedSecurity, oInnerFinancialServiceAccount }).Join(session.Query<PERSON>(), row => row.oInnerFinancialServiceAccount.ISMANAGEDBY, oInnerPerson => oInnerPerson.PERSONID, (row, oInnerPerson) => new { row.oInnerSecuritiesTransaction, row.oInnerListedSecurity, row.oInnerFinancialServiceAccount, oInnerPerson }).Where(row => row.oInnerSecuritiesTransaction.HASTYPE == "2" && row.oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= DateTime.Parse("2015-01-01 00:00:00") && row.oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= DateTime.Parse("2018-12-31 23:59:00") && t.oPerson.HASPERSONNAME == row.oInnerPerson.HASPERSONNAME && t.oPerson.HASPERSONNAME != null).Select(row => row.oInnerListedSecurity.HASTICKERSYMBOL).Contains(t.oListedSecurity.HASTICKERSYMBOL) && t.oListedSecurity.HASTICKERSYMBOL != null)
        .Select(t => new { oPerson_hasPersonName = t.oPerson.HASPERSONNAME, oListedSecurity_hasTickerSymbol = t.oListedSecurity.HASTICKERSYMBOL, oListedSecurity_hasLegalName = t.oListedSecurity.HASLEGALNAME, oSecuritiesTransaction_hasType = t.oSecuritiesTransaction.HASTYPE, oSecuritiesTransaction_hasSettlementDate = t.oSecuritiesTransaction.HASSETTLEMENTDATE });
}
}
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Supplied (FINANCIALSERVICEACCOUNT): Table name 'FINANCIALSERVICEACCOUNT' supplied by the database catalog.",
    "Supplied (FINANCIALSERVICEACCOUNT): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (FINANCIALSERVICEACCOUNT.FINANCIALSERVICEACCOUNTID): Database type BigInt supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT.FINANCIALSERVICEACCOUNTID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT.ISOWNEDBY): Database type BigInt supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT.ISOWNEDBY): Nullability (NULL) supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT.ISMANAGEDBY): Database type BigInt supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT.ISMANAGEDBY): Nullability (NULL) supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT.HASACCOUNTNUMBER): Database type Integer supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT.HASACCOUNTNUMBER): Nullability (NULL) supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT.HASSTARTDATE): Database type Timestamp supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT.HASSTARTDATE): Precision and scale (6, ) supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT.HASSTARTDATE): Nullability (NULL) supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT): Primary key (FINANCIALSERVICEACCOUNTID) supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (LISTEDSECURITY): Table name 'LISTEDSECURITY' supplied by the database catalog.",
    "Supplied (LISTEDSECURITY): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (LISTEDSECURITY.LISTEDSECURITYID): Database type BigInt supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.LISTEDSECURITYID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLASTTRADEDVALUE): Database type BigInt supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLASTTRADEDVALUE): Nullability (NULL) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLISTINGDATE): Database type Timestamp supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLISTINGDATE): Precision and scale (6, ) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLISTINGDATE): Nullability (NULL) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASTICKERSYMBOL): Database type VarChar supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASTICKERSYMBOL): Length 1024 supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASTICKERSYMBOL): Nullability (NULL) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLEGALNAME): Database type VarChar supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLEGALNAME): Length 1024 supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLEGALNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY): Primary key (LISTEDSECURITYID) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (PERSON): Table name 'PERSON' supplied by the database catalog.",
    "Supplied (PERSON): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PERSON.PERSONID): Database type BigInt supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.PERSONID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASPLACEOFBIRTH): Database type BigInt supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASPLACEOFBIRTH): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASCITIZENSHIP): Database type BigInt supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASCITIZENSHIP): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASGENDER): Database type VarChar supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASGENDER): Length 1024 supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASGENDER): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASDATEOFBIRTH): Database type Timestamp supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASDATEOFBIRTH): Precision and scale (6, ) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASDATEOFBIRTH): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASPERSONNAME): Database type VarChar supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASPERSONNAME): Length 1024 supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASPERSONNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASLASTNAME): Database type VarChar supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASLASTNAME): Length 1024 supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASLASTNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASFIRSTNAME): Database type VarChar supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASFIRSTNAME): Length 1024 supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASFIRSTNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASMIDDLENAMEORINITIAL): Database type VarChar supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASMIDDLENAMEORINITIAL): Length 1024 supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASMIDDLENAMEORINITIAL): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON): Primary key (PERSONID) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (SECURITIESTRANSACTION): Table name 'SECURITIESTRANSACTION' supplied by the database catalog.",
    "Supplied (SECURITIESTRANSACTION): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (SECURITIESTRANSACTION.SECURITIESTRANSACTIONID): Database type BigInt supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.SECURITIESTRANSACTIONID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.ISFACILITATEDBY): Database type BigInt supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.ISFACILITATEDBY): Nullability (NULL) supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.HASPRICE): Database type BigInt supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.HASPRICE): Nullability (NULL) supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.REFERSTO): Database type BigInt supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.REFERSTO): Nullability (NULL) supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.HASTYPE): Database type VarChar supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.HASTYPE): Length 1024 supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.HASTYPE): Nullability (NULL) supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.HASSETTLEMENTDATE): Database type Timestamp supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.HASSETTLEMENTDATE): Precision and scale (6, ) supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.HASSETTLEMENTDATE): Nullability (NULL) supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.HASCOUNT): Database type DoublePrecision supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.HASCOUNT): Nullability (NULL) supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION): Primary key (SECURITIESTRANSACTIONID) supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Incompleteness (FINANCIALSERVICEACCOUNT): The catalog states the foreign key FK_FINANCIALSERVICEACCOUNT_ISMANAGEDBY_PERSON towards 'PERSON', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (FINANCIALSERVICEACCOUNT): The catalog states the foreign key FK_FINANCIALSERVICEACCOUNT_ISOWNEDBY_PERSON towards 'PERSON', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (SECURITIESTRANSACTION): The catalog states the foreign key FK_SECURITIESTRANSACTION_ISFACILITATEDBY_FINANCIALSERVICEACCOUNT towards 'FINANCIALSERVICEACCOUNT', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (SECURITIESTRANSACTION): The catalog states the foreign key FK_SECURITIESTRANSACTION_REFERSTO_LISTEDSECURITY towards 'LISTEDSECURITY', but the entity has no navigation property of that type; the relation is not generated."
  ]
}
```
