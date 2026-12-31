FILE: CORPORATION.cs | CSharpEntity
```cs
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
```cs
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
```cs
namespace Fiben;

public class ELEMENTSOFFINANCIALREPORT
{
    public virtual long ELEMENTSOFFINANCIALREPORTID { get; set; }

    public virtual long? ISMEMBEROF { get; set; }
}
```

FILE: EXPENSE.cs | CSharpEntity
```cs
namespace Fiben;

public class EXPENSE
{
    public virtual long EXPENSEID { get; set; }

    public virtual string? HASNAME { get; set; }
}
```

FILE: FINANCIALREPORT.cs | CSharpEntity
```cs
namespace Fiben;

public class FINANCIALREPORT
{
    public virtual long FINANCIALREPORTID { get; set; }

    public virtual long? ISPROVIDEDBY { get; set; }

    public virtual string? HASUNIQUEIDENTIFIER { get; set; }
}
```

FILE: CORPORATION.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Fiben.CORPORATION" table="CORPORATION" schema="{{schema}}">
    <id name="CORPORATIONID" column="CORPORATIONID">
      <generator class="assigned" />
    </id>
    <property name="ISCLASSIFIEDBY" column="ISCLASSIFIEDBY" />
    <property name="ISDOMICILEDIN" column="ISDOMICILEDIN" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" />
  </class>
</hibernate-mapping>
```

FILE: ELEMENTOFFINANCIALSTATEMENT.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Fiben.ELEMENTOFFINANCIALSTATEMENT" table="ELEMENTOFFINANCIALSTATEMENT" schema="{{schema}}">
    <id name="ELEMENTOFFINANCIALSTATEMENTID" column="ELEMENTOFFINANCIALSTATEMENTID">
      <generator class="assigned" />
    </id>
    <property name="HASMETRICYEARCALENDAR" column="HASMETRICYEARCALENDAR" />
    <property name="HASMETRICSTARTDATE" column="HASMETRICSTARTDATE" />
    <property name="HASDOCUMENTTYPE" column="HASDOCUMENTTYPE" />
    <property name="HASMETRICENDQUARTER" column="HASMETRICENDQUARTER" />
    <property name="HASUNIT" column="HASUNIT" />
    <property name="APPLICABLEPERIOD" column="APPLICABLEPERIOD" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" />
    <property name="HASMETRICENDDATE" column="HASMETRICENDDATE" />
    <property name="ISCOMPUTED" column="ISCOMPUTED" />
    <property name="HASMETRICVALUE" column="HASMETRICVALUE" />
    <property name="HASMETRICYEARFISCAL" column="HASMETRICYEARFISCAL" />
    <property name="HASURL" column="HASURL" />
    <property name="HASMETRICCONTEXTDIMENSIONS" column="HASMETRICCONTEXTDIMENSIONS" />
    <property name="HASMETRICSTARTQUARTER" column="HASMETRICSTARTQUARTER" />
  </class>
</hibernate-mapping>
```

FILE: ELEMENTSOFFINANCIALREPORT.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Fiben.ELEMENTSOFFINANCIALREPORT" table="ELEMENTSOFFINANCIALREPORT" schema="{{schema}}">
    <id name="ELEMENTSOFFINANCIALREPORTID" column="ELEMENTSOFFINANCIALREPORTID">
      <generator class="assigned" />
    </id>
    <property name="ISMEMBEROF" column="ISMEMBEROF" />
  </class>
</hibernate-mapping>
```

FILE: EXPENSE.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Fiben.EXPENSE" table="EXPENSE" schema="{{schema}}">
    <id name="EXPENSEID" column="EXPENSEID">
      <generator class="assigned" />
    </id>
    <property name="HASNAME" column="HASNAME" />
  </class>
</hibernate-mapping>
```

FILE: FINANCIALREPORT.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Fiben.FINANCIALREPORT" table="FINANCIALREPORT" schema="{{schema}}">
    <id name="FINANCIALREPORTID" column="FINANCIALREPORTID">
      <generator class="assigned" />
    </id>
    <property name="ISPROVIDEDBY" column="ISPROVIDEDBY" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" />
  </class>
</hibernate-mapping>
```

FILE: Fiben137.cs | CSharpQuery
```cs
using NHibernate;

namespace Fiben;

public static class Fiben137Query
{
    public static IQuery Fiben137(ISession session)
    {
        return session.CreateQuery("""
            select count(oOuterCorporation.HASLEGALNAME) as AggResult1
            from CORPORATION oOuterCorporation
            where oOuterCorporation.HASLEGALNAME in (
                select oCorporation.HASLEGALNAME
                from EXPENSE oExpense,
                     ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1,
                     ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1,
                     FINANCIALREPORT FinancialReport1,
                     CORPORATION oCorporation
                where oExpense.EXPENSEID = ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
                  and ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
                  and ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
                  and FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
                  and ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
                  and ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2015
                  and ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2015
                group by oCorporation.HASLEGALNAME
                having avg(ElementOfFinancialStatement1.HASMETRICVALUE) > 100000.0
            )
            """);
    }
}
```

FILE: Fiben137.hql | HqlQuery
```hql
select count(oOuterCorporation.HASLEGALNAME) as AggResult1
from CORPORATION oOuterCorporation
where oOuterCorporation.HASLEGALNAME in (
    select oCorporation.HASLEGALNAME
    from EXPENSE oExpense,
         ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1,
         ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1,
         FINANCIALREPORT FinancialReport1,
         CORPORATION oCorporation
    where oExpense.EXPENSEID = ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
      and ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
      and ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
      and FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
      and ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      and ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2015
      and ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2015
    group by oCorporation.HASLEGALNAME
    having avg(ElementOfFinancialStatement1.HASMETRICVALUE) > 100000.0
)
```

REPORT:
```json
{
  "model": "OpenAI GPT-based assistant (exact model version not supplied in the conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace Fiben is retained for the translated entities and query method.",
    "Foreign-key columns are mapped as ordinary scalar properties; no navigation associations were added, because none existed in the input classes.",
    "NHibernate 5.7.0 infers suitable built-in types for the mapped properties, including DateOnly and nullable value types, without explicit type names in the mappings.",
    "The schema placeholder is written literally as {{schema}} in the HBM schema attributes, to be replaced by the caller.",
    "The HQL numeric literal 100000.0 is equivalent to the source SQL literal 1.0E5.",
    "The HQL comma-separated entity list with equality predicates is equivalent to the source inner joins."
  ]
}
```