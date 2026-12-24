FILE: CONTRACT.cs | CSharpEntity
```csharp
namespace Fiben;

public class CONTRACT
{
    public virtual long CONTRACTID { get; set; }

    public virtual long? HASCONTRACTPARTY { get; set; }

    public virtual long? ISMANAGEDBY { get; set; }

    public virtual DateTime? HASEFFECTIVEDATE { get; set; }

    public virtual string? HASPOSITION { get; set; }

    public virtual DateTime? HASEXPIRATIONDATE { get; set; }

    public virtual string? HASTITLE { get; set; }

}
```

FILE: CONTRACT.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
    <class name="CONTRACT" table="CONTRACT" schema="{{schema}}">
        <id name="CONTRACTID" column="CONTRACTID" type="Int64">
            <generator class="assigned" />
        </id>
        <property name="HASCONTRACTPARTY" not-null="false" type="Int64" />
        <property name="ISMANAGEDBY" not-null="false" type="Int64" />
        <property name="HASEFFECTIVEDATE" not-null="false" type="DateTime" precision="6" />
        <property name="HASPOSITION" not-null="false" type="String" length="1024" />
        <property name="HASEXPIRATIONDATE" not-null="false" type="DateTime" precision="6" />
        <property name="HASTITLE" not-null="false" type="String" length="1024" />
    </class>
</hibernate-mapping>
```

FILE: CONTRACTPARTY.cs | CSharpEntity
```csharp
namespace Fiben;

public class CONTRACTPARTY
{
    public virtual long CONTRACTPARTYID { get; set; }

}
```

FILE: CONTRACTPARTY.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
    <class name="CONTRACTPARTY" table="CONTRACTPARTY" schema="{{schema}}">
        <id name="CONTRACTPARTYID" column="CONTRACTPARTYID" type="Int64">
            <generator class="assigned" />
        </id>
    </class>
</hibernate-mapping>
```

FILE: CORPORATION.cs | CSharpEntity
```csharp
namespace Fiben;

public class CORPORATION
{
    public virtual long CORPORATIONID { get; set; }

    public virtual long? ISCLASSIFIEDBY { get; set; }

    public virtual long? ISDOMICILEDIN { get; set; }

    public virtual string? HASTICKERSYMBOL { get; set; }

    public virtual string? HASLEGALNAME { get; set; }

}
```

FILE: CORPORATION.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
    <class name="CORPORATION" table="CORPORATION" schema="{{schema}}">
        <id name="CORPORATIONID" column="CORPORATIONID" type="Int64">
            <generator class="assigned" />
        </id>
        <property name="ISCLASSIFIEDBY" not-null="false" type="Int64" />
        <property name="ISDOMICILEDIN" not-null="false" type="Int64" />
        <property name="HASTICKERSYMBOL" not-null="false" type="String" length="1024" />
        <property name="HASLEGALNAME" not-null="false" type="String" length="1024" />
    </class>
</hibernate-mapping>
```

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

FILE: HOLDING.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
    <class name="HOLDING" table="HOLDING" schema="{{schema}}">
        <id name="HOLDINGID" column="HOLDINGID" type="Int64">
            <generator class="assigned" />
        </id>
        <property name="ISHELDBY" not-null="false" type="Int64" />
        <property name="REFERSTO" not-null="false" type="Int64" />
        <property name="HASDESCRIPTION" not-null="false" type="String" length="1024" />
        <property name="HASCOUNT" not-null="false" type="Double" />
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

FILE: SECURITY.cs | CSharpEntity
```csharp
namespace Fiben;

public class SECURITY
{
    public virtual long SECURITYID { get; set; }

    public virtual long? ISTRADEDON { get; set; }

    public virtual long? ISPROVIDEDBY { get; set; }

}
```

FILE: SECURITY.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
    <class name="SECURITY" table="SECURITY" schema="{{schema}}">
        <id name="SECURITYID" column="SECURITYID" type="Int64">
            <generator class="assigned" />
        </id>
        <property name="ISTRADEDON" not-null="false" type="Int64" />
        <property name="ISPROVIDEDBY" not-null="false" type="Int64" />
    </class>
</hibernate-mapping>
```

FILE: Fiben201Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Fiben;

public static class Fiben201Query
{
public static IQuery Fiben201(ISession session)
{
    return session.CreateQuery(
        """
        select oPerson.HASPERSONNAME as oPerson_hasPersonName, oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName, oHolding.HASCOUNT as oHolding_hasCount, oHolding.HASDESCRIPTION as oHolding_hasDescription
        from HOLDING oHolding
            inner join FINANCIALSERVICEACCOUNT FinancialServiceAccount1 with oHolding.ISHELDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
            inner join PERSON oPerson with FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
            inner join LISTEDSECURITY oListedSecurity with oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID
            inner join SECURITY Security1 with oListedSecurity.LISTEDSECURITYID = Security1.SECURITYID
            inner join CORPORATION oCorporation with Security1.ISPROVIDEDBY = oCorporation.CORPORATIONID and not (oCorporation.HASLEGALNAME in (select oInnerCorporation.HASLEGALNAME as oInnerCorporation_HASLEGALNAME from CONTRACT oInnerContract inner join CONTRACTPARTY oInnerContractParty with oInnerContract.HASCONTRACTPARTY = oInnerContractParty.CONTRACTPARTYID inner join CORPORATION oInnerCorporation with oInnerContract.ISMANAGEDBY = oInnerCorporation.CORPORATIONID inner join PERSON innerPerson1 with oInnerContractParty.CONTRACTPARTYID = innerPerson1.PERSONID where innerPerson1.HASPERSONNAME = oPerson.HASPERSONNAME))
        """);
}
}
```

FILE: HqlQuery.hql | HqlQuery
```hql
select oPerson.HASPERSONNAME as oPerson_hasPersonName, oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName, oHolding.HASCOUNT as oHolding_hasCount, oHolding.HASDESCRIPTION as oHolding_hasDescription
from HOLDING oHolding
    inner join FINANCIALSERVICEACCOUNT FinancialServiceAccount1 with oHolding.ISHELDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
    inner join PERSON oPerson with FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
    inner join LISTEDSECURITY oListedSecurity with oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID
    inner join SECURITY Security1 with oListedSecurity.LISTEDSECURITYID = Security1.SECURITYID
    inner join CORPORATION oCorporation with Security1.ISPROVIDEDBY = oCorporation.CORPORATIONID and not (oCorporation.HASLEGALNAME in (select oInnerCorporation.HASLEGALNAME as oInnerCorporation_HASLEGALNAME from CONTRACT oInnerContract inner join CONTRACTPARTY oInnerContractParty with oInnerContract.HASCONTRACTPARTY = oInnerContractParty.CONTRACTPARTYID inner join CORPORATION oInnerCorporation with oInnerContract.ISMANAGEDBY = oInnerCorporation.CORPORATIONID inner join PERSON innerPerson1 with oInnerContractParty.CONTRACTPARTYID = innerPerson1.PERSONID where innerPerson1.HASPERSONNAME = oPerson.HASPERSONNAME))
```

FILE: Fiben201LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Fiben;

public static class Fiben201LinqQuery
{
public static IQueryable Fiben201(ISession session)
{
    return session.Query<HOLDING>()
        .Join(session.Query<FINANCIALSERVICEACCOUNT>(), oHolding => oHolding.ISHELDBY, FinancialServiceAccount1 => FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID, (oHolding, FinancialServiceAccount1) => new { oHolding, FinancialServiceAccount1 })
        .Join(session.Query<PERSON>(), t => t.FinancialServiceAccount1.ISOWNEDBY, oPerson => oPerson.PERSONID, (t, oPerson) => new { t.oHolding, t.FinancialServiceAccount1, oPerson })
        .Join(session.Query<LISTEDSECURITY>(), t => t.oHolding.REFERSTO, oListedSecurity => oListedSecurity.LISTEDSECURITYID, (t, oListedSecurity) => new { t.oHolding, t.FinancialServiceAccount1, t.oPerson, oListedSecurity })
        .Join(session.Query<SECURITY>(), t => t.oListedSecurity.LISTEDSECURITYID, Security1 => Security1.SECURITYID, (t, Security1) => new { t.oHolding, t.FinancialServiceAccount1, t.oPerson, t.oListedSecurity, Security1 })
        .SelectMany(t => session.Query<CORPORATION>().Where(oCorporation => t.Security1.ISPROVIDEDBY == oCorporation.CORPORATIONID && oCorporation.HASLEGALNAME != null && session.Query<CONTRACT>().Join(session.Query<CONTRACTPARTY>(), oInnerContract => oInnerContract.HASCONTRACTPARTY, oInnerContractParty => oInnerContractParty.CONTRACTPARTYID, (oInnerContract, oInnerContractParty) => new { oInnerContract, oInnerContractParty }).Join(session.Query<CORPORATION>(), row => row.oInnerContract.ISMANAGEDBY, oInnerCorporation => oInnerCorporation.CORPORATIONID, (row, oInnerCorporation) => new { row.oInnerContract, row.oInnerContractParty, oInnerCorporation }).Join(session.Query<PERSON>(), row => row.oInnerContractParty.CONTRACTPARTYID, innerPerson1 => innerPerson1.PERSONID, (row, innerPerson1) => new { row.oInnerContract, row.oInnerContractParty, row.oInnerCorporation, innerPerson1 }).Where(row => row.innerPerson1.HASPERSONNAME == t.oPerson.HASPERSONNAME && row.innerPerson1.HASPERSONNAME != null).Select(row => row.oInnerCorporation.HASLEGALNAME).All(v => v != null && v != oCorporation.HASLEGALNAME)), (t, oCorporation) => new { t.oHolding, t.FinancialServiceAccount1, t.oPerson, t.oListedSecurity, t.Security1, oCorporation })
        .Select(t => new { oPerson_hasPersonName = t.oPerson.HASPERSONNAME, oListedSecurity_hasTickerSymbol = t.oListedSecurity.HASTICKERSYMBOL, oListedSecurity_hasLegalName = t.oListedSecurity.HASLEGALNAME, oHolding_hasCount = t.oHolding.HASCOUNT, oHolding_hasDescription = t.oHolding.HASDESCRIPTION });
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
    "Supplied (CONTRACT): Table name 'CONTRACT' supplied by the database catalog.",
    "Supplied (CONTRACT): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (CONTRACT.CONTRACTID): Database type BigInt supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.CONTRACTID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASCONTRACTPARTY): Database type BigInt supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASCONTRACTPARTY): Nullability (NULL) supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.ISMANAGEDBY): Database type BigInt supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.ISMANAGEDBY): Nullability (NULL) supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASEFFECTIVEDATE): Database type Timestamp supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASEFFECTIVEDATE): Precision and scale (6, ) supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASEFFECTIVEDATE): Nullability (NULL) supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASPOSITION): Database type VarChar supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASPOSITION): Length 1024 supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASPOSITION): Nullability (NULL) supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASEXPIRATIONDATE): Database type Timestamp supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASEXPIRATIONDATE): Precision and scale (6, ) supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASEXPIRATIONDATE): Nullability (NULL) supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASTITLE): Database type VarChar supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASTITLE): Length 1024 supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASTITLE): Nullability (NULL) supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT): Primary key (CONTRACTID) supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACTPARTY): Table name 'CONTRACTPARTY' supplied by the database catalog.",
    "Supplied (CONTRACTPARTY): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (CONTRACTPARTY.CONTRACTPARTYID): Database type BigInt supplied by the database catalog from '{{schema}}.CONTRACTPARTY'.",
    "Supplied (CONTRACTPARTY.CONTRACTPARTYID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CONTRACTPARTY'.",
    "Supplied (CONTRACTPARTY): Primary key (CONTRACTPARTYID) supplied by the database catalog from '{{schema}}.CONTRACTPARTY'.",
    "Supplied (CORPORATION): Table name 'CORPORATION' supplied by the database catalog.",
    "Supplied (CORPORATION): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (CORPORATION.CORPORATIONID): Database type BigInt supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.CORPORATIONID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.ISCLASSIFIEDBY): Database type BigInt supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.ISCLASSIFIEDBY): Nullability (NULL) supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.ISDOMICILEDIN): Database type BigInt supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.ISDOMICILEDIN): Nullability (NULL) supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.HASTICKERSYMBOL): Database type VarChar supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.HASTICKERSYMBOL): Length 1024 supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.HASTICKERSYMBOL): Nullability (NULL) supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.HASLEGALNAME): Database type VarChar supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.HASLEGALNAME): Length 1024 supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.HASLEGALNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION): Primary key (CORPORATIONID) supplied by the database catalog from '{{schema}}.CORPORATION'.",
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
    "Supplied (HOLDING): Table name 'HOLDING' supplied by the database catalog.",
    "Supplied (HOLDING): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (HOLDING.HOLDINGID): Database type BigInt supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING.HOLDINGID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING.ISHELDBY): Database type BigInt supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING.ISHELDBY): Nullability (NULL) supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING.REFERSTO): Database type BigInt supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING.REFERSTO): Nullability (NULL) supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING.HASDESCRIPTION): Database type VarChar supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING.HASDESCRIPTION): Length 1024 supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING.HASDESCRIPTION): Nullability (NULL) supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING.HASCOUNT): Database type DoublePrecision supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING.HASCOUNT): Nullability (NULL) supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING): Primary key (HOLDINGID) supplied by the database catalog from '{{schema}}.HOLDING'.",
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
    "Supplied (SECURITY): Table name 'SECURITY' supplied by the database catalog.",
    "Supplied (SECURITY): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (SECURITY.SECURITYID): Database type BigInt supplied by the database catalog from '{{schema}}.SECURITY'.",
    "Supplied (SECURITY.SECURITYID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.SECURITY'.",
    "Supplied (SECURITY.ISTRADEDON): Database type BigInt supplied by the database catalog from '{{schema}}.SECURITY'.",
    "Supplied (SECURITY.ISTRADEDON): Nullability (NULL) supplied by the database catalog from '{{schema}}.SECURITY'.",
    "Supplied (SECURITY.ISPROVIDEDBY): Database type BigInt supplied by the database catalog from '{{schema}}.SECURITY'.",
    "Supplied (SECURITY.ISPROVIDEDBY): Nullability (NULL) supplied by the database catalog from '{{schema}}.SECURITY'.",
    "Supplied (SECURITY): Primary key (SECURITYID) supplied by the database catalog from '{{schema}}.SECURITY'.",
    "Incompleteness (CONTRACT): The catalog states the foreign key FK_CONTRACT_HASCONTRACTPARTY_CONTRACTPARTY towards 'CONTRACTPARTY', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (CONTRACT): The catalog states the foreign key FK_CONTRACT_ISMANAGEDBY_CORPORATION towards 'CORPORATION', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (CONTRACTPARTY): The catalog states the foreign key FK_PERSON_CONTRACTPARTY towards 'PERSON', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (FINANCIALSERVICEACCOUNT): The catalog states the foreign key FK_FINANCIALSERVICEACCOUNT_ISMANAGEDBY_PERSON towards 'PERSON', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (FINANCIALSERVICEACCOUNT): The catalog states the foreign key FK_FINANCIALSERVICEACCOUNT_ISOWNEDBY_PERSON towards 'PERSON', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (HOLDING): The catalog states the foreign key FK_HOLDING_ISHELDBY_FINANCIALSERVICEACCOUNT towards 'FINANCIALSERVICEACCOUNT', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (HOLDING): The catalog states the foreign key FK_HOLDING_REFERSTO_LISTEDSECURITY towards 'LISTEDSECURITY', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (LISTEDSECURITY): The catalog states the foreign key FK_SECURITY_LISTEDSECURITY towards 'SECURITY', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (SECURITY): The catalog states the foreign key FK_SECURITY_ISPROVIDEDBY_CORPORATION towards 'CORPORATION', but the entity has no navigation property of that type; the relation is not generated."
  ]
}
```
