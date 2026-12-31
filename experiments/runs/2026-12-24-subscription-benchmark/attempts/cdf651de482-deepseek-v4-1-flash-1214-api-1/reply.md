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
    [Column("ADDRESSID")]
    public long ADDRESSID { get; set; }

    [Column("ISINDEXTO")]
    public long? ISINDEXTO { get; set; }

    [Column("POSTALADDRESS")]
    public long? POSTALADDRESS { get; set; }

    [Column("VIRTUALADDRESS")]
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
    [Column("AUTONOMOUSAGENTID")]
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
    [Column("CONTRACTID")]
    public long CONTRACTID { get; set; }

    [Column("HASCONTRACTPARTY")]
    public long? HASCONTRACTPARTY { get; set; }

    [Column("ISMANAGEDBY")]
    public long? ISMANAGEDBY { get; set; }

    [Column("HASEFFECTIVEDATE", TypeName = "datetime2(6)")]
    public DateTime? HASEFFECTIVEDATE { get; set; }

    [Column("HASPOSITION")]
    [MaxLength(1024)]
    public string? HASPOSITION { get; set; }

    [Column("HASEXPIRATIONDATE", TypeName = "datetime2(6)")]
    public DateTime? HASEXPIRATIONDATE { get; set; }

    [Column("HASTITLE")]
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
    [Column("CONTRACTPARTYID")]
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
    [Column("CORPORATIONID")]
    public long CORPORATIONID { get; set; }

    [Column("ISCLASSIFIEDBY")]
    public long? ISCLASSIFIEDBY { get; set; }

    [Column("ISDOMICILEDIN")]
    public long? ISDOMICILEDIN { get; set; }

    [Column("HASTICKERSYMBOL")]
    [MaxLength(1024)]
    public string? HASTICKERSYMBOL { get; set; }

    [Column("HASLEGALNAME")]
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
    [Column("COUNTRYID")]
    public long COUNTRYID { get; set; }

    [Column("HASNAME")]
    [MaxLength(1024)]
    public string? HASNAME { get; set; }

    [Column("HASNUMERICCOUNTRYCODE")]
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
    [Column("EMAILADDRESSID")]
    public long EMAILADDRESSID { get; set; }

    [Column("HASVALUE")]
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
    [Column("FINANCIALSERVICEACCOUNTID")]
    public long FINANCIALSERVICEACCOUNTID { get; set; }

    [Column("ISOWNEDBY")]
    public long? ISOWNEDBY { get; set; }

    [Column("ISMANAGEDBY")]
    public long? ISMANAGEDBY { get; set; }

    [Column("HASACCOUNTNUMBER")]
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
    [Column("PERSONID")]
    public long PERSONID { get; set; }

    [Column("HASPLACEOFBIRTH")]
    public long? HASPLACEOFBIRTH { get; set; }

    [Column("HASCITIZENSHIP")]
    public long? HASCITIZENSHIP { get; set; }

    [Column("HASGENDER")]
    [MaxLength(1024)]
    public string? HASGENDER { get; set; }

    [Column("HASDATEOFBIRTH", TypeName = "datetime2(6)")]
    public DateTime? HASDATEOFBIRTH { get; set; }

    [Column("HASPERSONNAME")]
    [MaxLength(1024)]
    public string? HASPERSONNAME { get; set; }

    [Column("HASLASTNAME")]
    [MaxLength(1024)]
    public string? HASLASTNAME { get; set; }

    [Column("HASFIRSTNAME")]
    [MaxLength(1024)]
    public string? HASFIRSTNAME { get; set; }

    [Column("HASMIDDLENAMEORINITIAL")]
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
    [Column("POSTALADDRESSID")]
    public long POSTALADDRESSID { get; set; }

    [Column("HASCOUNTRY")]
    public long? HASCOUNTRY { get; set; }

    [Column("HASADDRESSLINE1")]
    [MaxLength(1024)]
    public string? HASADDRESSLINE1 { get; set; }

    [Column("HASADDRESSLINE2")]
    [MaxLength(1024)]
    public string? HASADDRESSLINE2 { get; set; }

    [Column("HASCITY")]
    [MaxLength(1024)]
    public string? HASCITY { get; set; }

    [Column("HASPOSTALCODE")]
    [MaxLength(1024)]
    public string? HASPOSTALCODE { get; set; }

    [Column("HASSTATE")]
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
    [Column("VIRTUALADDRESSID")]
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
        var first =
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
            select new
            {
                oEmailAddress_hasValue = oEmailAddress.HASVALUE
            };

        var second =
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
                && oInnerContract.HASEFFECTIVEDATE >= new DateTime(2011, 1, 1)
                && oInnerContract.HASEFFECTIVEDATE <= new DateTime(2100, 12, 31)
            select new
            {
                oEmailAddress_hasValue = oInnerEmailAddress.HASVALUE
            };

        return first.Union(second);
    }
}
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (exact version not provided)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace Fiben is preserved.",
    "SQL UNION is translated with LINQ Union so duplicate projected values are removed, as in SQL UNION rather than UNION ALL.",
    "The UNION result column name comes from the first SELECT, so both anonymous projections use the member name oEmailAddress_hasValue.",
    "The SQL date-time literals represent midnight on 2011-01-01 and 2100-12-31.",
    "Primary keys are marked non-generated because the existing tables define no identity columns.",
    "String columns are mapped with maximum length 1024 and date-time columns with datetime2(6); column collation is left to the existing database columns because it is not configured by the permitted attributes.",
    "The static query class is named Fiben130Query because a member cannot have the same name as its enclosing class; the query method retains the name Fiben130.",
    "The non-generic IQueryable return type is used because the query returns an anonymous projection.",
    "The exact model build was not exposed by the interface, so the model field uses a generic name."
  ]
}
```