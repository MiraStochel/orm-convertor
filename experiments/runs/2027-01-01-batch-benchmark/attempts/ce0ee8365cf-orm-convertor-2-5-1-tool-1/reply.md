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

FILE: ELEMENTOFFINANCIALSTATEMENT.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
    <class name="ELEMENTOFFINANCIALSTATEMENT" table="ELEMENTOFFINANCIALSTATEMENT" schema="{{schema}}">
        <id name="ELEMENTOFFINANCIALSTATEMENTID" column="ELEMENTOFFINANCIALSTATEMENTID" type="Int64">
            <generator class="assigned" />
        </id>
        <property name="HASMETRICYEARCALENDAR" not-null="false" type="Int64" />
        <property name="HASMETRICSTARTDATE" not-null="false" type="DateOnlyAsDate" />
        <property name="HASDOCUMENTTYPE" not-null="false" type="String" length="1024" />
        <property name="HASMETRICENDQUARTER" not-null="false" type="String" length="1024" />
        <property name="HASUNIT" not-null="false" type="String" length="1024" />
        <property name="APPLICABLEPERIOD" not-null="false" type="String" length="1024" />
        <property name="HASUNIQUEIDENTIFIER" not-null="false" type="String" length="1024" />
        <property name="HASMETRICENDDATE" not-null="false" type="DateOnlyAsDate" />
        <property name="ISCOMPUTED" type="AnsiString">
            <column name="ISCOMPUTED" not-null="false" length="5" sql-type="char(5)" />
        </property>
        <property name="HASMETRICVALUE" not-null="false" type="Double" />
        <property name="HASMETRICYEARFISCAL" not-null="false" type="Int64" />
        <property name="HASURL" not-null="false" type="String" length="1024" />
        <property name="HASMETRICCONTEXTDIMENSIONS" not-null="false" type="String" length="1024" />
        <property name="HASMETRICSTARTQUARTER" not-null="false" type="String" length="1024" />
    </class>
</hibernate-mapping>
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

FILE: ELEMENTSOFFINANCIALREPORT.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
    <class name="ELEMENTSOFFINANCIALREPORT" table="ELEMENTSOFFINANCIALREPORT" schema="{{schema}}">
        <id name="ELEMENTSOFFINANCIALREPORTID" column="ELEMENTSOFFINANCIALREPORTID" type="Int64">
            <generator class="assigned" />
        </id>
        <property name="ISMEMBEROF" not-null="false" type="Int64" />
    </class>
</hibernate-mapping>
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

FILE: EXPENSE.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
    <class name="EXPENSE" table="EXPENSE" schema="{{schema}}">
        <id name="EXPENSEID" column="EXPENSEID" type="Int64">
            <generator class="assigned" />
        </id>
        <property name="HASNAME" not-null="false" type="String" length="1024" />
    </class>
</hibernate-mapping>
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

FILE: FINANCIALREPORT.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
    <class name="FINANCIALREPORT" table="FINANCIALREPORT" schema="{{schema}}">
        <id name="FINANCIALREPORTID" column="FINANCIALREPORTID" type="Int64">
            <generator class="assigned" />
        </id>
        <property name="ISPROVIDEDBY" not-null="false" type="Int64" />
        <property name="HASUNIQUEIDENTIFIER" not-null="false" type="String" length="1024" />
    </class>
</hibernate-mapping>
```

FILE: Fiben137Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Fiben;

public static class Fiben137Query
{
public static IQuery Fiben137(ISession session)
{
    return session.CreateQuery(
        """
        select count(oOuterCorporation.HASLEGALNAME) as AggResult1
        from CORPORATION oOuterCorporation
        where oOuterCorporation.HASLEGALNAME in (select oCorporation.HASLEGALNAME as oCorporation_hasLegalName from EXPENSE oExpense inner join ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1 with oExpense.EXPENSEID = ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID inner join ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 with ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID inner join FINANCIALREPORT FinancialReport1 with ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID inner join CORPORATION oCorporation with FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID where ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly' and ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2015 and ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2015 group by oCorporation.HASLEGALNAME having avg(ElementOfFinancialStatement1.HASMETRICVALUE) > cast(100000 as double))
        """);
}
}
```

FILE: HqlQuery.hql | HqlQuery
```hql
select count(oOuterCorporation.HASLEGALNAME) as AggResult1
from CORPORATION oOuterCorporation
where oOuterCorporation.HASLEGALNAME in (select oCorporation.HASLEGALNAME as oCorporation_hasLegalName from EXPENSE oExpense inner join ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1 with oExpense.EXPENSEID = ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID inner join ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 with ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID inner join FINANCIALREPORT FinancialReport1 with ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID inner join CORPORATION oCorporation with FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID where ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly' and ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2015 and ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2015 group by oCorporation.HASLEGALNAME having avg(ElementOfFinancialStatement1.HASMETRICVALUE) > cast(100000 as double))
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
    "Supplied (ELEMENTOFFINANCIALSTATEMENT): Table name 'ELEMENTOFFINANCIALSTATEMENT' supplied by the database catalog.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.ELEMENTOFFINANCIALSTATEMENTID): Database type BigInt supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.ELEMENTOFFINANCIALSTATEMENTID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICYEARCALENDAR): Database type BigInt supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICYEARCALENDAR): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICSTARTDATE): Database type Date supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICSTARTDATE): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASDOCUMENTTYPE): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASDOCUMENTTYPE): Length 1024 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASDOCUMENTTYPE): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICENDQUARTER): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICENDQUARTER): Length 1024 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICENDQUARTER): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASUNIT): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASUNIT): Length 1024 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASUNIT): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.APPLICABLEPERIOD): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.APPLICABLEPERIOD): Length 1024 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.APPLICABLEPERIOD): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASUNIQUEIDENTIFIER): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASUNIQUEIDENTIFIER): Length 1024 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASUNIQUEIDENTIFIER): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICENDDATE): Database type Date supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICENDDATE): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.ISCOMPUTED): Database type Char supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.ISCOMPUTED): Length 5 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.ISCOMPUTED): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICVALUE): Database type DoublePrecision supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICVALUE): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICYEARFISCAL): Database type BigInt supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICYEARFISCAL): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASURL): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASURL): Length 1024 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASURL): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICCONTEXTDIMENSIONS): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICCONTEXTDIMENSIONS): Length 1024 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICCONTEXTDIMENSIONS): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICSTARTQUARTER): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICSTARTQUARTER): Length 1024 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICSTARTQUARTER): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT): Primary key (ELEMENTOFFINANCIALSTATEMENTID) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTSOFFINANCIALREPORT): Table name 'ELEMENTSOFFINANCIALREPORT' supplied by the database catalog.",
    "Supplied (ELEMENTSOFFINANCIALREPORT): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ELEMENTSOFFINANCIALREPORT.ELEMENTSOFFINANCIALREPORTID): Database type BigInt supplied by the database catalog from '{{schema}}.ELEMENTSOFFINANCIALREPORT'.",
    "Supplied (ELEMENTSOFFINANCIALREPORT.ELEMENTSOFFINANCIALREPORTID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ELEMENTSOFFINANCIALREPORT'.",
    "Supplied (ELEMENTSOFFINANCIALREPORT.ISMEMBEROF): Database type BigInt supplied by the database catalog from '{{schema}}.ELEMENTSOFFINANCIALREPORT'.",
    "Supplied (ELEMENTSOFFINANCIALREPORT.ISMEMBEROF): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTSOFFINANCIALREPORT'.",
    "Supplied (ELEMENTSOFFINANCIALREPORT): Primary key (ELEMENTSOFFINANCIALREPORTID) supplied by the database catalog from '{{schema}}.ELEMENTSOFFINANCIALREPORT'.",
    "Supplied (EXPENSE): Table name 'EXPENSE' supplied by the database catalog.",
    "Supplied (EXPENSE): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (EXPENSE.EXPENSEID): Database type BigInt supplied by the database catalog from '{{schema}}.EXPENSE'.",
    "Supplied (EXPENSE.EXPENSEID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.EXPENSE'.",
    "Supplied (EXPENSE.HASNAME): Database type VarChar supplied by the database catalog from '{{schema}}.EXPENSE'.",
    "Supplied (EXPENSE.HASNAME): Length 1024 supplied by the database catalog from '{{schema}}.EXPENSE'.",
    "Supplied (EXPENSE.HASNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.EXPENSE'.",
    "Supplied (EXPENSE): Primary key (EXPENSEID) supplied by the database catalog from '{{schema}}.EXPENSE'.",
    "Supplied (FINANCIALREPORT): Table name 'FINANCIALREPORT' supplied by the database catalog.",
    "Supplied (FINANCIALREPORT): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (FINANCIALREPORT.FINANCIALREPORTID): Database type BigInt supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Supplied (FINANCIALREPORT.FINANCIALREPORTID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Supplied (FINANCIALREPORT.ISPROVIDEDBY): Database type BigInt supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Supplied (FINANCIALREPORT.ISPROVIDEDBY): Nullability (NULL) supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Supplied (FINANCIALREPORT.HASUNIQUEIDENTIFIER): Database type VarChar supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Supplied (FINANCIALREPORT.HASUNIQUEIDENTIFIER): Length 1024 supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Supplied (FINANCIALREPORT.HASUNIQUEIDENTIFIER): Nullability (NULL) supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Supplied (FINANCIALREPORT): Primary key (FINANCIALREPORTID) supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Incompleteness (ELEMENTOFFINANCIALSTATEMENT): The catalog states the foreign key FK_ELEMENTSOFFINANCIALREPORT_ELEMENTOFFINANCIALSTATEMENT towards 'ELEMENTSOFFINANCIALREPORT', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ELEMENTSOFFINANCIALREPORT): The catalog states the foreign key FK_ELEMENTSOFFINANCIALREPORT_ISMEMBEROF_FINANCIALREPORT towards 'FINANCIALREPORT', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (EXPENSE): The catalog states the foreign key FK_ELEMENTOFFINANCIALSTATEMENT_EXPENSE towards 'ELEMENTOFFINANCIALSTATEMENT', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (FINANCIALREPORT): The catalog states the foreign key FK_FINANCIALREPORT_ISPROVIDEDBY_CORPORATION towards 'CORPORATION', but the entity has no navigation property of that type; the relation is not generated.",
    "Convention (ELEMENTOFFINANCIALSTATEMENT.ISCOMPUTED, artifact XML): NHibernate 5.7.0 registers no fixed-length string type ('AnsiStringFixedLength' is not in TypeFactory), so 'AnsiString' is written and the claim changes from fixed-length to variable-length character data (decision 019). The column carries the claim instead, as sql-type=\"char(5)\" - the spelling of SqlServer2022, which the artifact thereby names and the source did not (decision 086).",
    "Omitted (query Fiben137, unit Fiben137.sql, artifact CSharpLinqQuery): COUNT is projected without a grouping, and NHibernate 5.7.0 has no chain measured to answer with the one row of such a query over no rows, so the query has no LINQ form and the HQL form stands alone."
  ]
}
```
