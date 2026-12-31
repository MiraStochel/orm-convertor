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

FILE: FINANCIALSERVICEACCOUNT.hbm.xml | XML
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
</hibernate-mapping>
```

FILE: LISTEDSECURITY.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Fiben.LISTEDSECURITY" table="{{schema}}.LISTEDSECURITY">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" type="Int64" />
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" type="DateTime" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" />
  </class>
</hibernate-mapping>
```

FILE: PERSON.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Fiben.PERSON" table="{{schema}}.PERSON">
    <id name="PERSONID" column="PERSONID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASPLACEOFBIRTH" column="HASPLACEOFBIRTH" type="Int64" />
    <property name="HASCITIZENSHIP" column="HASCITIZENSHIP" type="Int64" />
    <property name="HASGENDER" column="HASGENDER" type="String" />
    <property name="HASDATEOFBIRTH" column="HASDATEOFBIRTH" type="DateTime" />
    <property name="HASPERSONNAME" column="HASPERSONNAME" type="String" />
    <property name="HASLASTNAME" column="HASLASTNAME" type="String" />
    <property name="HASFIRSTNAME" column="HASFIRSTNAME" type="String" />
    <property name="HASMIDDLENAMEORINITIAL" column="HASMIDDLENAMEORINITIAL" type="String" />
  </class>
</hibernate-mapping>
```

FILE: SECURITIESTRANSACTION.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Fiben.SECURITIESTRANSACTION" table="{{schema}}.SECURITIESTRANSACTION">
    <id name="SECURITIESTRANSACTIONID" column="SECURITIESTRANSACTIONID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISFACILITATEDBY" column="ISFACILITATEDBY" type="Int64" />
    <property name="HASPRICE" column="HASPRICE" type="Int64" />
    <property name="REFERSTO" column="REFERSTO" type="Int64" />
    <property name="HASTYPE" column="HASTYPE" type="String" />
    <property name="HASSETTLEMENTDATE" column="HASSETTLEMENTDATE" type="DateTime" />
    <property name="HASCOUNT" column="HASCOUNT" type="Double" />
  </class>
</hibernate-mapping>
```

FILE: Fiben186.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben186Query
{
    public static IQuery Fiben186(ISession session)
    {
        const string hql = """
            select oSecuritiesTransaction.HASTYPE, oFinancialServiceAccount.HASACCOUNTNUMBER, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME, oPerson.HASPERSONNAME
            from Fiben.SECURITIESTRANSACTION oSecuritiesTransaction, Fiben.FINANCIALSERVICEACCOUNT oFinancialServiceAccount, Fiben.PERSON oPerson, Fiben.LISTEDSECURITY oListedSecurity
            where oSecuritiesTransaction.ISFACILITATEDBY = oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
              and oFinancialServiceAccount.ISMANAGEDBY = oPerson.PERSONID
              and oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
              and oSecuritiesTransaction.HASTYPE = '1'
              and oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
              and oFinancialServiceAccount.HASACCOUNTNUMBER not in (
                select oInnerFinancialServiceAccount.HASACCOUNTNUMBER
                from Fiben.SECURITIESTRANSACTION oInnerSecuritiesTransaction, Fiben.FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount, Fiben.PERSON oInnerPerson, Fiben.LISTEDSECURITY oInnerListedSecurity
                where oInnerSecuritiesTransaction.ISFACILITATEDBY = oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
                  and oInnerFinancialServiceAccount.ISMANAGEDBY = oInnerPerson.PERSONID
                  and oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
                  and oInnerSecuritiesTransaction.HASTYPE = '2'
                  and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
                  and oListedSecurity.HASTICKERSYMBOL = oInnerListedSecurity.HASTICKERSYMBOL
              )
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: Fiben186.hql | HqlQuery
```hql
select oSecuritiesTransaction.HASTYPE, oFinancialServiceAccount.HASACCOUNTNUMBER, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME, oPerson.HASPERSONNAME
from Fiben.SECURITIESTRANSACTION oSecuritiesTransaction, Fiben.FINANCIALSERVICEACCOUNT oFinancialServiceAccount, Fiben.PERSON oPerson, Fiben.LISTEDSECURITY oListedSecurity
where oSecuritiesTransaction.ISFACILITATEDBY = oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
  and oFinancialServiceAccount.ISMANAGEDBY = oPerson.PERSONID
  and oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
  and oSecuritiesTransaction.HASTYPE = '1'
  and oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
  and oFinancialServiceAccount.HASACCOUNTNUMBER not in (
    select oInnerFinancialServiceAccount.HASACCOUNTNUMBER
    from Fiben.SECURITIESTRANSACTION oInnerSecuritiesTransaction, Fiben.FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount, Fiben.PERSON oInnerPerson, Fiben.LISTEDSECURITY oInnerListedSecurity
    where oInnerSecuritiesTransaction.ISFACILITATEDBY = oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
      and oInnerFinancialServiceAccount.ISMANAGEDBY = oInnerPerson.PERSONID
      and oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
      and oInnerSecuritiesTransaction.HASTYPE = '2'
      and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
      and oListedSecurity.HASTICKERSYMBOL = oInnerListedSecurity.HASTICKERSYMBOL
  )
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (exact model version not exposed by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The placeholder {{schema}} is written literally in every table mapping attribute and is expected to be replaced before compilation.",
    "The foreign-key columns are mapped as ordinary scalar properties, matching the input entity classes; the required joins are expressed explicitly in HQL.",
    "The assigned identifier generator is used because the existing tables have no identity columns and the translated code does not insert rows.",
    "HQL entity names are namespace-qualified as Fiben.<ClassName> to avoid dependence on unqualified-name imports.",
    "The exact model version was not supplied in the conversation, so the model field states that limitation."
  ]
}
```