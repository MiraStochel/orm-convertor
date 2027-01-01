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

FILE: Fiben.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
  <class name="FINANCIALSERVICEACCOUNT" table="FINANCIALSERVICEACCOUNT" schema="{{schema}}">
    <id name="FINANCIALSERVICEACCOUNTID" column="FINANCIALSERVICEACCOUNTID" type="long">
      <generator class="assigned" />
    </id>
    <property name="ISOWNEDBY" column="ISOWNEDBY" type="long" />
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" type="long" />
    <property name="HASACCOUNTNUMBER" column="HASACCOUNTNUMBER" type="int" />
    <property name="HASSTARTDATE" column="HASSTARTDATE" type="DateTime" />
  </class>

  <class name="HOLDING" table="HOLDING" schema="{{schema}}">
    <id name="HOLDINGID" column="HOLDINGID" type="long">
      <generator class="assigned" />
    </id>
    <property name="ISHELDBY" column="ISHELDBY" type="long" />
    <property name="REFERSTO" column="REFERSTO" type="long" />
    <property name="HASDESCRIPTION" column="HASDESCRIPTION" type="string" length="1024" />
    <property name="HASCOUNT" column="HASCOUNT" type="double" />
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
</hibernate-mapping>
```

FILE: Fiben215.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben215Query
{
    public static IQuery Fiben215(ISession session)
    {
        const string hql = """
            select sum(oHolding.HASCOUNT), oPerson.HASPERSONNAME
            from HOLDING oHolding, LISTEDSECURITY oListedSecurity, FINANCIALSERVICEACCOUNT FinancialServiceAccount1, PERSON oPerson
            where oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID
              and oHolding.ISHELDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
              and FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
              and oListedSecurity.HASLEGALNAME = 'Alphabet Inc.'
            group by oPerson.HASPERSONNAME
            having sum(oHolding.HASCOUNT) < (
                select sum(oInnerHolding.HASCOUNT)
                from HOLDING oInnerHolding, LISTEDSECURITY oInnerListedSecurity, FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1, PERSON oInnerPerson
                where oInnerHolding.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
                  and oInnerHolding.ISHELDBY = innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
                  and innerFinancialServiceAccount1.ISOWNEDBY = oInnerPerson.PERSONID
                  and oInnerListedSecurity.HASTICKERSYMBOL = 'MSFT'
                  and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
            )
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: Fiben215.hql | HqlQuery
```hql
select sum(oHolding.HASCOUNT), oPerson.HASPERSONNAME
from HOLDING oHolding, LISTEDSECURITY oListedSecurity, FINANCIALSERVICEACCOUNT FinancialServiceAccount1, PERSON oPerson
where oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID
  and oHolding.ISHELDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
  and FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
  and oListedSecurity.HASLEGALNAME = 'Alphabet Inc.'
group by oPerson.HASPERSONNAME
having sum(oHolding.HASCOUNT) < (
    select sum(oInnerHolding.HASCOUNT)
    from HOLDING oInnerHolding, LISTEDSECURITY oInnerListedSecurity, FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1, PERSON oInnerPerson
    where oInnerHolding.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
      and oInnerHolding.ISHELDBY = innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
      and innerFinancialServiceAccount1.ISOWNEDBY = oInnerPerson.PERSONID
      and oInnerListedSecurity.HASTICKERSYMBOL = 'MSFT'
      and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
)
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated in this context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes keep the input's nullable CLR types (long?, int?, DateTime?, double?, string?) so that NULL columns load without error; the non-nullable key properties stay long/string as in the input. All mapped properties are public virtual, with no attributes.",
    "The input classes have no navigation properties, so the foreign-key columns (ISOWNEDBY, ISMANAGEDBY, ISHELDBY, REFERSTO) are mapped as plain scalar properties and no associations are mapped. The join conditions live entirely in the HQL.",
    "All primary keys are mapped with the 'assigned' generator, because the DDL declares no IDENTITY on them.",
    "The mapping is one file, Fiben.hbm.xml, with namespace=\"Fiben\" on the hibernate-mapping root and no assembly attribute. Each class carries schema=\"{{schema}}\" and its table name as given in the DDL.",
    "Column types: BIGINT maps to long, INT to int, FLOAT to double, DATETIME2(6) to DateTime, and NVARCHAR(1024) to string with length 1024. The DATETIME2 precision is not declared in the mapping, which only affects DDL and not reads.",
    "The query is written as HQL, not LINQ and not native SQL, so no SqlQuery file is produced. The input SQL is not reproduced as a SQL file.",
    "The HQL uses comma-separated (theta-style) joins with conditions in the WHERE clause, rather than ad-hoc JOIN ... ON, to avoid depending on ad-hoc join support. Its semantics equal the source's INNER JOINs.",
    "The HQL select clause has no column aliases (AS AggResult1, AS oPerson_hasPersonName). The aliases are omitted because the spec only compares column order; the rows come back as object[] with the sum first and the person name second.",
    "The HAVING clause keeps the correlated scalar subquery that references oPerson.HASPERSONNAME, as in the source. Both inner and outer aliases are kept; the inner aliases are distinct from the outer ones.",
    "The C# query class is named Fiben215Query, because a class and a method cannot share the name Fiben215 inside one namespace. The method is Fiben215(ISession session), with no parameters, as the caller requires.",
    "The const string hql inside Fiben215.cs holds the same text as Fiben215.hql, and the method returns session.CreateQuery(hql).",
    "String comparisons such as HASLEGALNAME = 'Alphabet Inc.' and the join on HASPERSONNAME rely on the BIN2 column collations. They stay unchanged because the generated SQL compares the same columns.",
    "The Fiben namespace is kept for the entity classes and the query class, as the input has it."
  ]
}
```