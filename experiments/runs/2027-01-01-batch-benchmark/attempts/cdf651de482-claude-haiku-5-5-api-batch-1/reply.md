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

public static class Fiben130Queries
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
            where oPostalAddress.HASCOUNTRY == Country1.COUNTRYID
               && Country1.COUNTRYID == oPerson.HASPLACEOFBIRTH
               && oPerson.PERSONID == AutonomousAgent1.AUTONOMOUSAGENTID
               && AutonomousAgent1.AUTONOMOUSAGENTID == Address1.ISINDEXTO
               && Address1.VIRTUALADDRESS == VirtualAddress1.VIRTUALADDRESSID
               && VirtualAddress1.VIRTUALADDRESSID == oEmailAddress.EMAILADDRESSID
               && oPerson.PERSONID == oFinancialServiceAccount.ISOWNEDBY
               && oPostalAddress.HASSTATE == "Texas"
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
               && oInnerContract.HASEFFECTIVEDATE >= new DateTime(2011, 1, 1)
               && oInnerContract.HASEFFECTIVEDATE <= new DateTime(2100, 12, 31)
            select new { oEmailAddress_hasValue = oInnerEmailAddress.HASVALUE };

        return first.Union(second);
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input file Fiben130.sql was translated as LINQ in Fiben130.cs, so no SqlQuery file is present.",
    "The query class is named Fiben130Queries because a class cannot share the name of its method Fiben130; the method is public static and returns the query without running it.",
    "The method returns the non-generic IQueryable because the projection is an anonymous type, which cannot appear as a generic return type; the runtime element type is IQueryable of the anonymous type with the member oEmailAddress_hasValue.",
    "The SQL UNION maps to Queryable.Union, which EF Core translates to UNION (duplicates removed), and both sides project the same anonymous type.",
    "The SQL joins are written as cross-product from clauses with equality predicates in where, which EF Core translates to inner joins or an equivalent cross join with predicate; the result rows are identical to the inner joins in the source SQL.",
    "The date literals '2011-01-01 00:00:00.000' and '2100-12-31 00:00:00.000' are mapped to DateTime constants 2011-01-01 and 2100-12-31 at midnight, which is the same instant as the literals under DATEFORMAT mdy and datetime2 conversion.",
    "The string literals 'Texas' and 'Alphabet Inc.' are compared with the column collation Latin1_General_100_BIN2 as in the source, since column collation takes precedence over the parameter collation.",
    "Each primary key is marked with DatabaseGenerated(None) so that EF Core does not assume identity generation; this affects inserts only and is not used by the queries.",
    "No navigation properties are defined, because the queries join explicitly and the foreign key columns are mapped as plain scalar properties.",
    "Column names equal property names, so no Column attribute with a name is needed; MaxLength(1024) is applied to the NVARCHAR(1024) columns and Column(TypeName = datetime2(6)) to the DATETIME2(6) columns to match the database types.",
    "The entity classes are in namespace Fiben, as in the input, and each of the eleven tables has one entity class mapped with Table and the schema placeholder {{schema}}.",
    "The nullable long and string properties keep their nullable declarations, which mirror the nullable columns of the database."
  ]
}
```