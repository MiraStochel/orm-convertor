FILE: ADDRESS.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("ADDRESS", Schema = "{{schema}}")]
public class ADDRESS
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long ADDRESSID { get; set; }

    public long? ISINDEXTO { get; set; }

    public long? POSTALADDRESS { get; set; }

    public long? VIRTUALADDRESS { get; set; }
}
```

FILE: AUTONOMOUSAGENT.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("AUTONOMOUSAGENT", Schema = "{{schema}}")]
public class AUTONOMOUSAGENT
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long AUTONOMOUSAGENTID { get; set; }
}
```

FILE: CONTRACT.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("CONTRACT", Schema = "{{schema}}")]
public class CONTRACT
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long CONTRACTID { get; set; }

    public long? HASCONTRACTPARTY { get; set; }

    public long? ISMANAGEDBY { get; set; }

    [Column(TypeName = "datetime2(6)")]
    public DateTime? HASEFFECTIVEDATE { get; set; }

    [MaxLength(1024)]
    public string? HASPOSITION { get; set; }

    [Column(TypeName = "datetime2(6)")]
    public DateTime? HASEXPIRATIONDATE { get; set; }

    [MaxLength(1024)]
    public string? HASTITLE { get; set; }
}
```

FILE: CONTRACTPARTY.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("CONTRACTPARTY", Schema = "{{schema}}")]
public class CONTRACTPARTY
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long CONTRACTPARTYID { get; set; }
}
```

FILE: CORPORATION.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("CORPORATION", Schema = "{{schema}}")]
public class CORPORATION
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long CORPORATIONID { get; set; }

    public long? ISCLASSIFIEDBY { get; set; }

    public long? ISDOMICILEDIN { get; set; }

    [MaxLength(1024)]
    public string? HASTICKERSYMBOL { get; set; }

    [MaxLength(1024)]
    public string? HASLEGALNAME { get; set; }
}
```

FILE: COUNTRY.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("COUNTRY", Schema = "{{schema}}")]
public class COUNTRY
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long COUNTRYID { get; set; }

    [MaxLength(1024)]
    public string? HASNAME { get; set; }

    [MaxLength(1024)]
    public string? HASNUMERICCOUNTRYCODE { get; set; }
}
```

FILE: EMAILADDRESS.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("EMAILADDRESS", Schema = "{{schema}}")]
public class EMAILADDRESS
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long EMAILADDRESSID { get; set; }

    [MaxLength(1024)]
    public string? HASVALUE { get; set; }
}
```

FILE: FINANCIALSERVICEACCOUNT.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("FINANCIALSERVICEACCOUNT", Schema = "{{schema}}")]
public class FINANCIALSERVICEACCOUNT
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long FINANCIALSERVICEACCOUNTID { get; set; }

    public long? ISOWNEDBY { get; set; }

    public long? ISMANAGEDBY { get; set; }

    public int? HASACCOUNTNUMBER { get; set; }

    [Column(TypeName = "datetime2(6)")]
    public DateTime? HASSTARTDATE { get; set; }
}
```

FILE: PERSON.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("PERSON", Schema = "{{schema}}")]
public class PERSON
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long PERSONID { get; set; }

    public long? HASPLACEOFBIRTH { get; set; }

    public long? HASCITIZENSHIP { get; set; }

    [MaxLength(1024)]
    public string? HASGENDER { get; set; }

    [Column(TypeName = "datetime2(6)")]
    public DateTime? HASDATEOFBIRTH { get; set; }

    [MaxLength(1024)]
    public string? HASPERSONNAME { get; set; }

    [MaxLength(1024)]
    public string? HASLASTNAME { get; set; }

    [MaxLength(1024)]
    public string? HASFIRSTNAME { get; set; }

    [MaxLength(1024)]
    public string? HASMIDDLENAMEORINITIAL { get; set; }
}
```

FILE: POSTALADDRESS.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("POSTALADDRESS", Schema = "{{schema}}")]
public class POSTALADDRESS
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long POSTALADDRESSID { get; set; }

    public long? HASCOUNTRY { get; set; }

    [MaxLength(1024)]
    public string? HASADDRESSLINE1 { get; set; }

    [MaxLength(1024)]
    public string? HASADDRESSLINE2 { get; set; }

    [MaxLength(1024)]
    public string? HASCITY { get; set; }

    [MaxLength(1024)]
    public string? HASPOSTALCODE { get; set; }

    [MaxLength(1024)]
    public string? HASSTATE { get; set; }
}
```

FILE: VIRTUALADDRESS.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("VIRTUALADDRESS", Schema = "{{schema}}")]
public class VIRTUALADDRESS
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long VIRTUALADDRESSID { get; set; }
}
```

FILE: Fiben130.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben130Query
{
    public static IQueryable Fiben130(DbContext ctx)
    {
        var first =
            from oPostalAddress in ctx.Set<POSTALADDRESS>()
            from Country1 in ctx.Set<COUNTRY>()
            from oPerson in ctx.Set<PERSON>()
            from AutonomousAgent1 in ctx.Set<AUTONOMOUSAGENT>()
            from Address1 in ctx.Set<ADDRESS>()
            from VirtualAddress1 in ctx.Set<VIRTUALADDRESS>()
            from oEmailAddress in ctx.Set<EMAILADDRESS>()
            from oFinancialServiceAccount in ctx.Set<FINANCIALSERVICEACCOUNT>()
            where oPostalAddress.HASSTATE == "Texas"
               && oPostalAddress.HASCOUNTRY == Country1.COUNTRYID
               && Country1.COUNTRYID == oPerson.HASPLACEOFBIRTH
               && oPerson.PERSONID == AutonomousAgent1.AUTONOMOUSAGENTID
               && AutonomousAgent1.AUTONOMOUSAGENTID == Address1.ISINDEXTO
               && Address1.VIRTUALADDRESS == VirtualAddress1.VIRTUALADDRESSID
               && VirtualAddress1.VIRTUALADDRESSID == oEmailAddress.EMAILADDRESSID
               && oPerson.PERSONID == oFinancialServiceAccount.ISOWNEDBY
            select new { oEmailAddress_hasValue = oEmailAddress.HASVALUE };

        var second =
            from oInnerEmailAddress in ctx.Set<EMAILADDRESS>()
            from innerVirtualAddress1 in ctx.Set<VIRTUALADDRESS>()
            from innerAddress1 in ctx.Set<ADDRESS>()
            from innerAutonomousAgent1 in ctx.Set<AUTONOMOUSAGENT>()
            from oInnerCorporation in ctx.Set<CORPORATION>()
            from oInnerContract in ctx.Set<CONTRACT>()
            from oInnerContractParty in ctx.Set<CONTRACTPARTY>()
            from innerPerson1 in ctx.Set<PERSON>()
            where oInnerEmailAddress.EMAILADDRESSID == innerVirtualAddress1.VIRTUALADDRESSID
               && innerVirtualAddress1.VIRTUALADDRESSID == innerAddress1.VIRTUALADDRESS
               && innerAddress1.ISINDEXTO == innerAutonomousAgent1.AUTONOMOUSAGENTID
               && innerAutonomousAgent1.AUTONOMOUSAGENTID == oInnerCorporation.CORPORATIONID
               && oInnerCorporation.CORPORATIONID == oInnerContract.ISMANAGEDBY
               && oInnerContract.HASCONTRACTPARTY == oInnerContractParty.CONTRACTPARTYID
               && oInnerContractParty.CONTRACTPARTYID == innerPerson1.PERSONID
               && oInnerCorporation.HASLEGALNAME == "Alphabet Inc."
               && oInnerContract.HASEFFECTIVEDATE >= new DateTime(2011, 1, 1, 0, 0, 0)
               && oInnerContract.HASEFFECTIVEDATE <= new DateTime(2100, 12, 31, 0, 0, 0)
            select new { oEmailAddress_hasValue = oInnerEmailAddress.HASVALUE };

        // Queryable.Union is translated to SQL UNION (duplicates removed), as in the source.
        return first.Union(second);
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace Fiben of the input is kept (namespace Fiben;) in all entity and query files.",
    "Each of the 11 input entity classes is mapped to its table in schema {{schema}} with [Table]; no navigation properties or inheritance are added, so no relationships are formed by convention, and the foreign keys of the database are not modelled.",
    "Each primary key is [Key] with [DatabaseGenerated(DatabaseGeneratedOption.None)], because the tables have no identity columns.",
    "DATETIME2(6) columns are mapped with [Column(TypeName = \"datetime2(6)\")]; NVARCHAR(1024) columns with [MaxLength(1024)] (Unicode, so nvarchar(1024)). Column names equal property names, so no [Column] name is needed.",
    "The input Fiben130.sql is translated into the LINQ query in Fiben130.cs; no SqlQuery file is written because no query is written as SQL through EF Core.",
    "The query class is named Fiben130Query, because a class cannot hold a member with its own name; the method is Fiben130, as named in the input.",
    "The method returns the non-generic IQueryable, because the projection is an anonymous type with the member oEmailAddress_hasValue, which the caller reads by name.",
    "The SQL UNION is written as Queryable.Union of the two projected queries; both sides project the same anonymous type, so the union is legal and removes duplicates as UNION does.",
    "The SQL joins are written as multi-source from clauses with where predicates, which EF Core translates into inner joins; nullable-to-non-nullable comparisons (long? against long) are used directly, because relational null semantics are off and null keys never match in SQL either.",
    "The literal 'Texas' and 'Alphabet Inc.' are compared as strings; the BIN2 collation of the columns decides the comparison in both the source and the translation.",
    "The datetime literals '2011-01-01 00:00:00.000' and '2100-12-31 00:00:00.000' are written as DateTime constants; the ISO form is converted to datetime2 the same way in both.",
    "No DbContext, configuration or connection string is written; the query files import Microsoft.EntityFrameworkCore only for the DbContext type; the entity files import System.ComponentModel.DataAnnotations and System.ComponentModel.DataAnnotations.Schema."
  ]
}
```