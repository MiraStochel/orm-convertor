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

FILE: Fiben215Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Fiben;

public static class Fiben215Query
{
public static IQuery Fiben215(ISession session)
{
    return session.CreateQuery(
        """
        select sum(oHolding.HASCOUNT) as AggResult1, oPerson.HASPERSONNAME as oPerson_hasPersonName
        from HOLDING oHolding
            inner join LISTEDSECURITY oListedSecurity with oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID
            inner join FINANCIALSERVICEACCOUNT FinancialServiceAccount1 with oHolding.ISHELDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
            inner join PERSON oPerson with FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
        where oListedSecurity.HASLEGALNAME = 'Alphabet Inc.'
        group by oPerson.HASPERSONNAME
        having sum(oHolding.HASCOUNT) < (select sum(oInnerHolding.HASCOUNT) from HOLDING oInnerHolding inner join LISTEDSECURITY oInnerListedSecurity with oInnerHolding.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID inner join FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1 with oInnerHolding.ISHELDBY = innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID inner join PERSON oInnerPerson with innerFinancialServiceAccount1.ISOWNEDBY = oInnerPerson.PERSONID where oInnerListedSecurity.HASTICKERSYMBOL = 'MSFT' and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME)
        """);
}
}
```

FILE: HqlQuery.hql | HqlQuery
```hql
select sum(oHolding.HASCOUNT) as AggResult1, oPerson.HASPERSONNAME as oPerson_hasPersonName
from HOLDING oHolding
    inner join LISTEDSECURITY oListedSecurity with oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID
    inner join FINANCIALSERVICEACCOUNT FinancialServiceAccount1 with oHolding.ISHELDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
    inner join PERSON oPerson with FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
where oListedSecurity.HASLEGALNAME = 'Alphabet Inc.'
group by oPerson.HASPERSONNAME
having sum(oHolding.HASCOUNT) < (select sum(oInnerHolding.HASCOUNT) from HOLDING oInnerHolding inner join LISTEDSECURITY oInnerListedSecurity with oInnerHolding.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID inner join FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1 with oInnerHolding.ISHELDBY = innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID inner join PERSON oInnerPerson with innerFinancialServiceAccount1.ISOWNEDBY = oInnerPerson.PERSONID where oInnerListedSecurity.HASTICKERSYMBOL = 'MSFT' and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME)
```

FILE: Fiben215LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Fiben;

public static class Fiben215LinqQuery
{
public static IQueryable Fiben215(ISession session)
{
    return session.Query<HOLDING>()
        .Join(session.Query<LISTEDSECURITY>(), oHolding => oHolding.REFERSTO, oListedSecurity => oListedSecurity.LISTEDSECURITYID, (oHolding, oListedSecurity) => new { oHolding, oListedSecurity })
        .Join(session.Query<FINANCIALSERVICEACCOUNT>(), t => t.oHolding.ISHELDBY, FinancialServiceAccount1 => FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID, (t, FinancialServiceAccount1) => new { t.oHolding, t.oListedSecurity, FinancialServiceAccount1 })
        .Join(session.Query<PERSON>(), t => t.FinancialServiceAccount1.ISOWNEDBY, oPerson => oPerson.PERSONID, (t, oPerson) => new { t.oHolding, t.oListedSecurity, t.FinancialServiceAccount1, oPerson })
        .Where(t => t.oListedSecurity.HASLEGALNAME == "Alphabet Inc.")
        .GroupBy(t => t.oPerson.HASPERSONNAME)
        .Where(g => g.Sum(t => t.oHolding.HASCOUNT) < session.Query<HOLDING>().Join(session.Query<LISTEDSECURITY>(), oInnerHolding => oInnerHolding.REFERSTO, oInnerListedSecurity => oInnerListedSecurity.LISTEDSECURITYID, (oInnerHolding, oInnerListedSecurity) => new { oInnerHolding, oInnerListedSecurity }).Join(session.Query<FINANCIALSERVICEACCOUNT>(), row => row.oInnerHolding.ISHELDBY, innerFinancialServiceAccount1 => innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID, (row, innerFinancialServiceAccount1) => new { row.oInnerHolding, row.oInnerListedSecurity, innerFinancialServiceAccount1 }).Join(session.Query<PERSON>(), row => row.innerFinancialServiceAccount1.ISOWNEDBY, oInnerPerson => oInnerPerson.PERSONID, (row, oInnerPerson) => new { row.oInnerHolding, row.oInnerListedSecurity, row.innerFinancialServiceAccount1, oInnerPerson }).Where(row => row.oInnerListedSecurity.HASTICKERSYMBOL == "MSFT" && g.Key == row.oInnerPerson.HASPERSONNAME && g.Key != null).Sum(row => row.oInnerHolding.HASCOUNT))
        .Select(g => new { AggResult1 = g.Sum(t => t.oHolding.HASCOUNT), oPerson_hasPersonName = g.Key });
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
    "Incompleteness (FINANCIALSERVICEACCOUNT): The catalog states the foreign key FK_FINANCIALSERVICEACCOUNT_ISMANAGEDBY_PERSON towards 'PERSON', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (FINANCIALSERVICEACCOUNT): The catalog states the foreign key FK_FINANCIALSERVICEACCOUNT_ISOWNEDBY_PERSON towards 'PERSON', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (HOLDING): The catalog states the foreign key FK_HOLDING_ISHELDBY_FINANCIALSERVICEACCOUNT towards 'FINANCIALSERVICEACCOUNT', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (HOLDING): The catalog states the foreign key FK_HOLDING_REFERSTO_LISTEDSECURITY towards 'LISTEDSECURITY', but the entity has no navigation property of that type; the relation is not generated."
  ]
}
```
