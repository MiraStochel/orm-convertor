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

FILE: ELEMENTOFFINANCIALSTATEMENT.cs | CSharpEntity
```csharp
namespace Fiben;

public class ELEMENTOFFINANCIALSTATEMENT
{
    public virtual long ELEMENTOFFINANCIALSTATEMENTID { get; set; }

    public virtual long? HASMETRICYEARCALENDAR { get; set; }

    public virtual DateOnly? HASMETRICSTARTDATE { get; set; }

    public virtual string? HASDOCUMENTTYPE { get; set; }

    public virtual string? HASMETRICENDQUARTER { get; set; }

    public virtual string? HASUNIT { get; set; }

    public virtual string? APPLICABLEPERIOD { get; set; }

    public virtual string? HASUNIQUEIDENTIFIER { get; set; }

    public virtual DateOnly? HASMETRICENDDATE { get; set; }

    public virtual string? ISCOMPUTED { get; set; }

    public virtual double? HASMETRICVALUE { get; set; }

    public virtual long? HASMETRICYEARFISCAL { get; set; }

    public virtual string? HASURL { get; set; }

    public virtual string? HASMETRICCONTEXTDIMENSIONS { get; set; }

    public virtual string? HASMETRICSTARTQUARTER { get; set; }
}
```

FILE: ELEMENTSOFFINANCIALREPORT.cs | CSharpEntity
```csharp
namespace Fiben;

public class ELEMENTSOFFINANCIALREPORT
{
    public virtual long ELEMENTSOFFINANCIALREPORTID { get; set; }

    public virtual long? ISMEMBEROF { get; set; }
}
```

FILE: EXPENSE.cs | CSharpEntity
```csharp
namespace Fiben;

public class EXPENSE
{
    public virtual long EXPENSEID { get; set; }

    public virtual string? HASNAME { get; set; }
}
```

FILE: FINANCIALREPORT.cs | CSharpEntity
```csharp
namespace Fiben;

public class FINANCIALREPORT
{
    public virtual long FINANCIALREPORTID { get; set; }

    public virtual long? ISPROVIDEDBY { get; set; }

    public virtual string? HASUNIQUEIDENTIFIER { get; set; }
}
```

FILE: Fiben.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Fiben.CORPORATION" table="CORPORATION" schema="{{schema}}">
    <id name="CORPORATIONID" column="CORPORATIONID" type="long">
      <generator class="assigned" />
    </id>
    <property name="ISCLASSIFIEDBY" column="ISCLASSIFIEDBY" type="long" />
    <property name="ISDOMICILEDIN" column="ISDOMICILEDIN" type="long" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="string" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="string" length="1024" />
  </class>

  <class name="Fiben.ELEMENTOFFINANCIALSTATEMENT" table="ELEMENTOFFINANCIALSTATEMENT" schema="{{schema}}">
    <id name="ELEMENTOFFINANCIALSTATEMENTID" column="ELEMENTOFFINANCIALSTATEMENTID" type="long">
      <generator class="assigned" />
    </id>
    <property name="HASMETRICYEARCALENDAR" column="HASMETRICYEARCALENDAR" type="long" />
    <property name="HASMETRICSTARTDATE" column="HASMETRICSTARTDATE" type="DateOnly" />
    <property name="HASDOCUMENTTYPE" column="HASDOCUMENTTYPE" type="string" length="1024" />
    <property name="HASMETRICENDQUARTER" column="HASMETRICENDQUARTER" type="string" length="1024" />
    <property name="HASUNIT" column="HASUNIT" type="string" length="1024" />
    <property name="APPLICABLEPERIOD" column="APPLICABLEPERIOD" type="string" length="1024" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" type="string" length="1024" />
    <property name="HASMETRICENDDATE" column="HASMETRICENDDATE" type="DateOnly" />
    <property name="ISCOMPUTED" column="ISCOMPUTED" type="string" length="5" />
    <property name="HASMETRICVALUE" column="HASMETRICVALUE" type="double" />
    <property name="HASMETRICYEARFISCAL" column="HASMETRICYEARFISCAL" type="long" />
    <property name="HASURL" column="HASURL" type="string" length="1024" />
    <property name="HASMETRICCONTEXTDIMENSIONS" column="HASMETRICCONTEXTDIMENSIONS" type="string" length="1024" />
    <property name="HASMETRICSTARTQUARTER" column="HASMETRICSTARTQUARTER" type="string" length="1024" />
  </class>

  <class name="Fiben.ELEMENTSOFFINANCIALREPORT" table="ELEMENTSOFFINANCIALREPORT" schema="{{schema}}">
    <id name="ELEMENTSOFFINANCIALREPORTID" column="ELEMENTSOFFINANCIALREPORTID" type="long">
      <generator class="assigned" />
    </id>
    <property name="ISMEMBEROF" column="ISMEMBEROF" type="long" />
  </class>

  <class name="Fiben.EXPENSE" table="EXPENSE" schema="{{schema}}">
    <id name="EXPENSEID" column="EXPENSEID" type="long">
      <generator class="assigned" />
    </id>
    <property name="HASNAME" column="HASNAME" type="string" length="1024" />
  </class>

  <class name="Fiben.FINANCIALREPORT" table="FINANCIALREPORT" schema="{{schema}}">
    <id name="FINANCIALREPORTID" column="FINANCIALREPORTID" type="long">
      <generator class="assigned" />
    </id>
    <property name="ISPROVIDEDBY" column="ISPROVIDEDBY" type="long" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" type="string" length="1024" />
  </class>
</hibernate-mapping>
```

FILE: Fiben137.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben137Queries
{
    public static IQuery Fiben137(ISession session)
    {
        const string hql = """
            select count(c.HASLEGALNAME)
            from CORPORATION c
            where c.HASLEGALNAME in (
                select oc.HASLEGALNAME
                from EXPENSE e, ELEMENTOFFINANCIALSTATEMENT efs, ELEMENTSOFFINANCIALREPORT efr, FINANCIALREPORT fr, CORPORATION oc
                where e.EXPENSEID = efs.ELEMENTOFFINANCIALSTATEMENTID
                  and efs.ELEMENTOFFINANCIALSTATEMENTID = efr.ELEMENTSOFFINANCIALREPORTID
                  and efr.ISMEMBEROF = fr.FINANCIALREPORTID
                  and fr.ISPROVIDEDBY = oc.CORPORATIONID
                  and efs.APPLICABLEPERIOD = 'yearly'
                  and efs.HASMETRICYEARFISCAL >= 2015
                  and efs.HASMETRICYEARFISCAL <= 2015
                group by oc.HASLEGALNAME
                having avg(efs.HASMETRICVALUE) > 100000
            )
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: Fiben137.hql | HqlQuery
```hql
select count(c.HASLEGALNAME)
from CORPORATION c
where c.HASLEGALNAME in (
    select oc.HASLEGALNAME
    from EXPENSE e, ELEMENTOFFINANCIALSTATEMENT efs, ELEMENTSOFFINANCIALREPORT efr, FINANCIALREPORT fr, CORPORATION oc
    where e.EXPENSEID = efs.ELEMENTOFFINANCIALSTATEMENTID
      and efs.ELEMENTOFFINANCIALSTATEMENTID = efr.ELEMENTSOFFINANCIALREPORTID
      and efr.ISMEMBEROF = fr.FINANCIALREPORTID
      and fr.ISPROVIDEDBY = oc.CORPORATIONID
      and efs.APPLICABLEPERIOD = 'yearly'
      and efs.HASMETRICYEARFISCAL >= 2015
      and efs.HASMETRICYEARFISCAL <= 2015
    group by oc.HASLEGALNAME
    having avg(efs.HASMETRICVALUE) > 100000
)
```

REPORT:

```json
{
  "model": "Claude, a model made by Anthropic; the exact version is not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each input class is mapped to its own table with only scalar properties and no associations or inheritance; the FK relations are not mapped, because the source query joins on key equality, which is expressed in HQL as theta joins in the where clause.",
    "Fiben137 is translated to HQL, not to native SQL, so no SqlQuery file is written. The SQL statement is reproduced as HQL in the .hql file and, verbatim, in a C# raw string constant of the query method.",
    "The C# query class is named Fiben137Queries because a member cannot carry the name of its enclosing class; the public static method is Fiben137(ISession session) as required.",
    "The query has no SELECT alias; the single column is read by position, which is the form the rows of an HQL projection take.",
    "COUNT returns BIGINT in the HQL/NHibernate result (Int64), while SQL Server's COUNT returns INT; the values are equal, and the caller is assumed to compare them numerically.",
    "The SQL literal 1.0E5 is written as 100000 in HQL; the value is the same and the comparison against the FLOAT average is unchanged.",
    "The string literal 'yearly' is compared with the BIN2 column as in the source; the column collation determines the comparison in both versions.",
    "The schema is set by the schema attribute of each class element in the mapping; the HQL text carries no schema name.",
    "The root element has no assembly attribute, so the class names are written as Fiben.<ClassName> and the short names are used in HQL through NHibernate's default auto-import.",
    "The DATE columns are mapped with type DateOnly, which is assumed to be a type name registered in NHibernate 5.7 for System.DateOnly; this was not verified.",
    "Identifiers use the assigned generator, since the database provides no identity and the caller inserts no rows.",
    "CHAR(5) column ISCOMPUTED is mapped as string with length 5; it is not used by the query.",
    "Nullable value-type columns are mapped with their base type (long, double); NHibernate maps the nullable property form from the entity class.",
    "The translation was not compiled or run; the mapping and HQL were checked by reading only."
  ]
}
```