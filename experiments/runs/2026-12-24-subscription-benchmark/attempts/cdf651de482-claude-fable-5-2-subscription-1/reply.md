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
    [Column("ADDRESSID", TypeName = "bigint")]
    public long ADDRESSID { get; set; }

    [Column("ISINDEXTO", TypeName = "bigint")]
    public long? ISINDEXTO { get; set; }

    [Column("POSTALADDRESS", TypeName = "bigint")]
    public long? POSTALADDRESS { get; set; }

    [Column("VIRTUALADDRESS", TypeName = "bigint")]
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
    [Column("AUTONOMOUSAGENTID", TypeName = "bigint")]
    public long AUTONOMOUSAGENTID { get; set; }
}
```

FILE: CONTRACT.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("CONTRACT", Schema = "{{schema}}")]
public class CONTRACT
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CONTRACTID", TypeName = "bigint")]
    public long CONTRACTID { get; set; }

    [Column("HASCONTRACTPARTY", TypeName = "bigint")]
    public long? HASCONTRACTPARTY { get; set; }

    [Column("ISMANAGEDBY", TypeName = "bigint")]
    public long? ISMANAGEDBY { get; set; }

    [Column("HASEFFECTIVEDATE", TypeName = "datetime2(6)")]
    public DateTime? HASEFFECTIVEDATE { get; set; }

    [Column("HASPOSITION", TypeName = "nvarchar(1024)")]
    [MaxLength(1024)]
    public string? HASPOSITION { get; set; }

    [Column("HASEXPIRATIONDATE", TypeName = "datetime2(6)")]
    public DateTime? HASEXPIRATIONDATE { get; set; }

    [Column("HASTITLE", TypeName = "nvarchar(1024)")]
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
    [Column("CONTRACTPARTYID", TypeName = "bigint")]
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
    [Column("CORPORATIONID", TypeName = "bigint")]
    public long CORPORATIONID { get; set; }

    [Column("ISCLASSIFIEDBY", TypeName = "bigint")]
    public long? ISCLASSIFIEDBY { get; set; }

    [Column("ISDOMICILEDIN", TypeName = "bigint")]
    public long? ISDOMICILEDIN { get; set; }

    [Column("HASTICKERSYMBOL", TypeName = "nvarchar(1024)")]
    [MaxLength(1024)]
    public string? HASTICKERSYMBOL { get; set; }

    [Column("HASLEGALNAME", TypeName = "nvarchar(1024)")]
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
    [Column("COUNTRYID", TypeName = "bigint")]
    public long COUNTRYID { get; set; }

    [Column("HASNAME", TypeName = "nvarchar(1024)")]
    [MaxLength(1024)]
    public string? HASNAME { get; set; }

    [Column("HASNUMERICCOUNTRYCODE", TypeName = "nvarchar(1024)")]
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
    [Column("EMAILADDRESSID", TypeName = "bigint")]
    public long EMAILADDRESSID { get; set; }

    [Column("HASVALUE", TypeName = "nvarchar(1024)")]
    [MaxLength(1024)]
    public string? HASVALUE { get; set; }
}
```

FILE: FINANCIALSERVICEACCOUNT.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("FINANCIALSERVICEACCOUNT", Schema = "{{schema}}")]
public class FINANCIALSERVICEACCOUNT
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("FINANCIALSERVICEACCOUNTID", TypeName = "bigint")]
    public long FINANCIALSERVICEACCOUNTID { get; set; }

    [Column("ISOWNEDBY", TypeName = "bigint")]
    public long? ISOWNEDBY { get; set; }

    [Column("ISMANAGEDBY", TypeName = "bigint")]
    public long? ISMANAGEDBY { get; set; }

    [Column("HASACCOUNTNUMBER", TypeName = "int")]
    public int? HASACCOUNTNUMBER { get; set; }

    [Column("HASSTARTDATE", TypeName = "datetime2(6)")]
    public DateTime? HASSTARTDATE { get; set; }
}
```

FILE: PERSON.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("PERSON", Schema = "{{schema}}")]
public class PERSON
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("PERSONID", TypeName = "bigint")]
    public long PERSONID { get; set; }

    [Column("HASPLACEOFBIRTH", TypeName = "bigint")]
    public long? HASPLACEOFBIRTH { get; set; }

    [Column("HASCITIZENSHIP", TypeName = "bigint")]
    public long? HASCITIZENSHIP { get; set; }

    [Column("HASGENDER", TypeName = "nvarchar(1024)")]
    [MaxLength(1024)]
    public string? HASGENDER { get; set; }

    [Column("HASDATEOFBIRTH", TypeName = "datetime2(6)")]
    public DateTime? HASDATEOFBIRTH { get; set; }

    [Column("HASPERSONNAME", TypeName = "nvarchar(1024)")]
    [MaxLength(1024)]
    public string? HASPERSONNAME { get; set; }

    [Column("HASLASTNAME", TypeName = "nvarchar(1024)")]
    [MaxLength(1024)]
    public string? HASLASTNAME { get; set; }

    [Column("HASFIRSTNAME", TypeName = "nvarchar(1024)")]
    [MaxLength(1024)]
    public string? HASFIRSTNAME { get; set; }

    [Column("HASMIDDLENAMEORINITIAL", TypeName = "nvarchar(1024)")]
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
    [Column("POSTALADDRESSID", TypeName = "bigint")]
    public long POSTALADDRESSID { get; set; }

    [Column("HASCOUNTRY", TypeName = "bigint")]
    public long? HASCOUNTRY { get; set; }

    [Column("HASADDRESSLINE1", TypeName = "nvarchar(1024)")]
    [MaxLength(1024)]
    public string? HASADDRESSLINE1 { get; set; }

    [Column("HASADDRESSLINE2", TypeName = "nvarchar(1024)")]
    [MaxLength(1024)]
    public string? HASADDRESSLINE2 { get; set; }

    [Column("HASCITY", TypeName = "nvarchar(1024)")]
    [MaxLength(1024)]
    public string? HASCITY { get; set; }

    [Column("HASPOSTALCODE", TypeName = "nvarchar(1024)")]
    [MaxLength(1024)]
    public string? HASPOSTALCODE { get; set; }

    [Column("HASSTATE", TypeName = "nvarchar(1024)")]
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
    [Column("VIRTUALADDRESSID", TypeName = "bigint")]
    public long VIRTUALADDRESSID { get; set; }
}
```

FILE: Fiben130.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben130Query
{
    public static IQueryable Fiben130(DbContext ctx)
    {
        IQueryable<string?> outer =
            from oPostalAddress in ctx.Set<POSTALADDRESS>()
            join Country1 in ctx.Set<COUNTRY>()
                on oPostalAddress.HASCOUNTRY equals (long?)Country1.COUNTRYID
            join oPerson in ctx.Set<PERSON>()
                on (long?)Country1.COUNTRYID equals oPerson.HASPLACEOFBIRTH
            join AutonomousAgent1 in ctx.Set<AUTONOMOUSAGENT>()
                on oPerson.PERSONID equals AutonomousAgent1.AUTONOMOUSAGENTID
            join Address1 in ctx.Set<ADDRESS>()
                on (long?)AutonomousAgent1.AUTONOMOUSAGENTID equals Address1.ISINDEXTO
            join VirtualAddress1 in ctx.Set<VIRTUALADDRESS>()
                on Address1.VIRTUALADDRESS equals (long?)VirtualAddress1.VIRTUALADDRESSID
            join oEmailAddress in ctx.Set<EMAILADDRESS>()
                on VirtualAddress1.VIRTUALADDRESSID equals oEmailAddress.EMAILADDRESSID
            join oFinancialServiceAccount in ctx.Set<FINANCIALSERVICEACCOUNT>()
                on (long?)oPerson.PERSONID equals oFinancialServiceAccount.ISOWNEDBY
            where oPostalAddress.HASSTATE == "Texas"
            select oEmailAddress.HASVALUE;

        IQueryable<string?> inner =
            from oInnerEmailAddress in ctx.Set<EMAILADDRESS>()
            join innerVirtualAddress1 in ctx.Set<VIRTUALADDRESS>()
                on oInnerEmailAddress.EMAILADDRESSID equals innerVirtualAddress1.VIRTUALADDRESSID
            join innerAddress1 in ctx.Set<ADDRESS>()
                on (long?)innerVirtualAddress1.VIRTUALADDRESSID equals innerAddress1.VIRTUALADDRESS
            join innerAutonomousAgent1 in ctx.Set<AUTONOMOUSAGENT>()
                on innerAddress1.ISINDEXTO equals (long?)innerAutonomousAgent1.AUTONOMOUSAGENTID
            join oInnerCorporation in ctx.Set<CORPORATION>()
                on innerAutonomousAgent1.AUTONOMOUSAGENTID equals oInnerCorporation.CORPORATIONID
            join oInnerContract in ctx.Set<CONTRACT>()
                on (long?)oInnerCorporation.CORPORATIONID equals oInnerContract.ISMANAGEDBY
            join oInnerContractParty in ctx.Set<CONTRACTPARTY>()
                on oInnerContract.HASCONTRACTPARTY equals (long?)oInnerContractParty.CONTRACTPARTYID
            join innerPerson1 in ctx.Set<PERSON>()
                on oInnerContractParty.CONTRACTPARTYID equals innerPerson1.PERSONID
            where oInnerCorporation.HASLEGALNAME == "Alphabet Inc."
                && oInnerContract.HASEFFECTIVEDATE >= new DateTime(2011, 1, 1, 0, 0, 0)
                && oInnerContract.HASEFFECTIVEDATE <= new DateTime(2100, 12, 31, 0, 0, 0)
            select oInnerEmailAddress.HASVALUE;

        return outer
            .Union(inner)
            .Select(v => new { oEmailAddress_hasValue = v });
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface carrying the user's email address; ignored and not used in the translation.",
    "Environment information supplied by the interface (working directory, platform, shell, OS version, current date, model name); ignored except for the model name reported here."
  ],
  "assumptions": [
    "The query method is named Fiben130 and sits in a static class named Fiben130Query, because C# forbids a member with the same name as its enclosing type.",
    "The query is written in LINQ, so there is no SqlQuery file. The method returns the non-generic IQueryable over an anonymous type with the single member oEmailAddress_hasValue, taken from the column alias of the first branch of the UNION.",
    "The SQL UNION is translated with Queryable.Union, which EF Core renders as UNION, so duplicates are removed and NULL values collapse into one row, as in the source.",
    "All joins of the source are kept, including those whose tables contribute no column, because inner joins filter rows; EF Core does not remove them.",
    "The date literals '2011-01-01 00:00:00.000' and '2100-12-31 00:00:00.000' are written as DateTime values compared with the datetime2(6) column; this matches the implicit conversion of the string literals to datetime2 in the source.",
    "The string literals are sent as nvarchar (N'Texas', N'Alphabet Inc.'); the comparison uses the Latin1_General_100_BIN2 collation of the column, as in the source, so the result is the same.",
    "The column collation is not mapped, because no data annotation exists for it and the tables already exist; the database applies the collation of the column.",
    "Primary keys are marked DatabaseGeneratedOption.None, because the tables declare no IDENTITY.",
    "No navigation properties or relationships are declared; the foreign keys of the database are mapped as plain scalar columns, as in the Dapper classes.",
    "The entity files keep the file names of the input, and the query file is named Fiben130.cs.",
    "Redundant using directives for System and System.Linq are included in some files; they duplicate the caller's implicit usings and are harmless."
  ]
}
```