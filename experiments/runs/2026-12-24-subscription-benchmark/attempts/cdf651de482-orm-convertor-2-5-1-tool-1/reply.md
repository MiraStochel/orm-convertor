FILE: ADDRESS.cs | CSharpEntity
```csharp
namespace Fiben;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ADDRESS", Schema = "{{schema}}")]
public class ADDRESS
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long ADDRESSID { get; set; }

    [Column(TypeName="bigint")]
    public long? ISINDEXTO { get; set; }

    [Column(TypeName="bigint")]
    public long? POSTALADDRESS { get; set; }

    [Column(TypeName="bigint")]
    public long? VIRTUALADDRESS { get; set; }

}
```

FILE: AUTONOMOUSAGENT.cs | CSharpEntity
```csharp
namespace Fiben;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("AUTONOMOUSAGENT", Schema = "{{schema}}")]
public class AUTONOMOUSAGENT
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long AUTONOMOUSAGENTID { get; set; }

}
```

FILE: CONTRACT.cs | CSharpEntity
```csharp
namespace Fiben;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("CONTRACT", Schema = "{{schema}}")]
public class CONTRACT
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long CONTRACTID { get; set; }

    [Column(TypeName="bigint")]
    public long? HASCONTRACTPARTY { get; set; }

    [Column(TypeName="bigint")]
    public long? ISMANAGEDBY { get; set; }

    [Column(TypeName="datetime2")]
    [Precision(6)]
    public DateTime? HASEFFECTIVEDATE { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASPOSITION { get; set; }

    [Column(TypeName="datetime2")]
    [Precision(6)]
    public DateTime? HASEXPIRATIONDATE { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASTITLE { get; set; }

}
```

FILE: CONTRACTPARTY.cs | CSharpEntity
```csharp
namespace Fiben;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("CONTRACTPARTY", Schema = "{{schema}}")]
public class CONTRACTPARTY
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long CONTRACTPARTYID { get; set; }

}
```

FILE: CORPORATION.cs | CSharpEntity
```csharp
namespace Fiben;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("CORPORATION", Schema = "{{schema}}")]
public class CORPORATION
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long CORPORATIONID { get; set; }

    [Column(TypeName="bigint")]
    public long? ISCLASSIFIEDBY { get; set; }

    [Column(TypeName="bigint")]
    public long? ISDOMICILEDIN { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASTICKERSYMBOL { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASLEGALNAME { get; set; }

}
```

FILE: COUNTRY.cs | CSharpEntity
```csharp
namespace Fiben;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("COUNTRY", Schema = "{{schema}}")]
public class COUNTRY
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long COUNTRYID { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASNAME { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASNUMERICCOUNTRYCODE { get; set; }

}
```

FILE: EMAILADDRESS.cs | CSharpEntity
```csharp
namespace Fiben;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("EMAILADDRESS", Schema = "{{schema}}")]
public class EMAILADDRESS
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long EMAILADDRESSID { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASVALUE { get; set; }

}
```

FILE: FINANCIALSERVICEACCOUNT.cs | CSharpEntity
```csharp
namespace Fiben;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("FINANCIALSERVICEACCOUNT", Schema = "{{schema}}")]
public class FINANCIALSERVICEACCOUNT
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long FINANCIALSERVICEACCOUNTID { get; set; }

    [Column(TypeName="bigint")]
    public long? ISOWNEDBY { get; set; }

    [Column(TypeName="bigint")]
    public long? ISMANAGEDBY { get; set; }

    [Column(TypeName="int")]
    public int? HASACCOUNTNUMBER { get; set; }

    [Column(TypeName="datetime2")]
    [Precision(6)]
    public DateTime? HASSTARTDATE { get; set; }

}
```

FILE: PERSON.cs | CSharpEntity
```csharp
namespace Fiben;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("PERSON", Schema = "{{schema}}")]
public class PERSON
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long PERSONID { get; set; }

    [Column(TypeName="bigint")]
    public long? HASPLACEOFBIRTH { get; set; }

    [Column(TypeName="bigint")]
    public long? HASCITIZENSHIP { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASGENDER { get; set; }

    [Column(TypeName="datetime2")]
    [Precision(6)]
    public DateTime? HASDATEOFBIRTH { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASPERSONNAME { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASLASTNAME { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASFIRSTNAME { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASMIDDLENAMEORINITIAL { get; set; }

}
```

FILE: POSTALADDRESS.cs | CSharpEntity
```csharp
namespace Fiben;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("POSTALADDRESS", Schema = "{{schema}}")]
public class POSTALADDRESS
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long POSTALADDRESSID { get; set; }

    [Column(TypeName="bigint")]
    public long? HASCOUNTRY { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASADDRESSLINE1 { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASADDRESSLINE2 { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASCITY { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASPOSTALCODE { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASSTATE { get; set; }

}
```

FILE: VIRTUALADDRESS.cs | CSharpEntity
```csharp
namespace Fiben;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("VIRTUALADDRESS", Schema = "{{schema}}")]
public class VIRTUALADDRESS
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long VIRTUALADDRESSID { get; set; }

}
```

FILE: Fiben130Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben130Query
{
public static IQueryable Fiben130(DbContext ctx)
{
    return ctx.Set<POSTALADDRESS>()
        .Join(ctx.Set<COUNTRY>(), oPostalAddress => oPostalAddress.HASCOUNTRY, Country1 => Country1.COUNTRYID, (oPostalAddress, Country1) => new { oPostalAddress, Country1 })
        .Join(ctx.Set<PERSON>(), t => t.Country1.COUNTRYID, oPerson => oPerson.HASPLACEOFBIRTH, (t, oPerson) => new { t.oPostalAddress, t.Country1, oPerson })
        .Join(ctx.Set<AUTONOMOUSAGENT>(), t => t.oPerson.PERSONID, AutonomousAgent1 => AutonomousAgent1.AUTONOMOUSAGENTID, (t, AutonomousAgent1) => new { t.oPostalAddress, t.Country1, t.oPerson, AutonomousAgent1 })
        .Join(ctx.Set<ADDRESS>(), t => t.AutonomousAgent1.AUTONOMOUSAGENTID, Address1 => Address1.ISINDEXTO, (t, Address1) => new { t.oPostalAddress, t.Country1, t.oPerson, t.AutonomousAgent1, Address1 })
        .Join(ctx.Set<VIRTUALADDRESS>(), t => t.Address1.VIRTUALADDRESS, VirtualAddress1 => VirtualAddress1.VIRTUALADDRESSID, (t, VirtualAddress1) => new { t.oPostalAddress, t.Country1, t.oPerson, t.AutonomousAgent1, t.Address1, VirtualAddress1 })
        .Join(ctx.Set<EMAILADDRESS>(), t => t.VirtualAddress1.VIRTUALADDRESSID, oEmailAddress => oEmailAddress.EMAILADDRESSID, (t, oEmailAddress) => new { t.oPostalAddress, t.Country1, t.oPerson, t.AutonomousAgent1, t.Address1, t.VirtualAddress1, oEmailAddress })
        .Join(ctx.Set<FINANCIALSERVICEACCOUNT>(), t => t.oPerson.PERSONID, oFinancialServiceAccount => oFinancialServiceAccount.ISOWNEDBY, (t, oFinancialServiceAccount) => new { t.oPostalAddress, t.Country1, t.oPerson, t.AutonomousAgent1, t.Address1, t.VirtualAddress1, t.oEmailAddress, oFinancialServiceAccount })
        .Where(t => t.oPostalAddress.HASSTATE == "Texas")
        .Select(t => new { oEmailAddress_hasValue = t.oEmailAddress.HASVALUE })
        .Union(ctx.Set<EMAILADDRESS>()
        .Join(ctx.Set<VIRTUALADDRESS>(), oInnerEmailAddress => oInnerEmailAddress.EMAILADDRESSID, innerVirtualAddress1 => innerVirtualAddress1.VIRTUALADDRESSID, (oInnerEmailAddress, innerVirtualAddress1) => new { oInnerEmailAddress, innerVirtualAddress1 })
        .Join(ctx.Set<ADDRESS>(), t => t.innerVirtualAddress1.VIRTUALADDRESSID, innerAddress1 => innerAddress1.VIRTUALADDRESS, (t, innerAddress1) => new { t.oInnerEmailAddress, t.innerVirtualAddress1, innerAddress1 })
        .Join(ctx.Set<AUTONOMOUSAGENT>(), t => t.innerAddress1.ISINDEXTO, innerAutonomousAgent1 => innerAutonomousAgent1.AUTONOMOUSAGENTID, (t, innerAutonomousAgent1) => new { t.oInnerEmailAddress, t.innerVirtualAddress1, t.innerAddress1, innerAutonomousAgent1 })
        .Join(ctx.Set<CORPORATION>(), t => t.innerAutonomousAgent1.AUTONOMOUSAGENTID, oInnerCorporation => oInnerCorporation.CORPORATIONID, (t, oInnerCorporation) => new { t.oInnerEmailAddress, t.innerVirtualAddress1, t.innerAddress1, t.innerAutonomousAgent1, oInnerCorporation })
        .Join(ctx.Set<CONTRACT>(), t => t.oInnerCorporation.CORPORATIONID, oInnerContract => oInnerContract.ISMANAGEDBY, (t, oInnerContract) => new { t.oInnerEmailAddress, t.innerVirtualAddress1, t.innerAddress1, t.innerAutonomousAgent1, t.oInnerCorporation, oInnerContract })
        .Join(ctx.Set<CONTRACTPARTY>(), t => t.oInnerContract.HASCONTRACTPARTY, oInnerContractParty => oInnerContractParty.CONTRACTPARTYID, (t, oInnerContractParty) => new { t.oInnerEmailAddress, t.innerVirtualAddress1, t.innerAddress1, t.innerAutonomousAgent1, t.oInnerCorporation, t.oInnerContract, oInnerContractParty })
        .Join(ctx.Set<PERSON>(), t => t.oInnerContractParty.CONTRACTPARTYID, innerPerson1 => innerPerson1.PERSONID, (t, innerPerson1) => new { t.oInnerEmailAddress, t.innerVirtualAddress1, t.innerAddress1, t.innerAutonomousAgent1, t.oInnerCorporation, t.oInnerContract, t.oInnerContractParty, innerPerson1 })
        .Where(t => t.oInnerCorporation.HASLEGALNAME == "Alphabet Inc." && t.oInnerContract.HASEFFECTIVEDATE >= DateTime.Parse("2011-01-01 00:00:00") && t.oInnerContract.HASEFFECTIVEDATE <= DateTime.Parse("2100-12-31 00:00:00"))
        .Select(t => new { oEmailAddress_hasValue = t.oInnerEmailAddress.HASVALUE }));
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
    "Supplied (ADDRESS): Table name 'ADDRESS' supplied by the database catalog.",
    "Supplied (ADDRESS): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ADDRESS.ADDRESSID): Database type BigInt supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS.ADDRESSID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS.ISINDEXTO): Database type BigInt supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS.ISINDEXTO): Nullability (NULL) supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS.POSTALADDRESS): Database type BigInt supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS.POSTALADDRESS): Nullability (NULL) supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS.VIRTUALADDRESS): Database type BigInt supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS.VIRTUALADDRESS): Nullability (NULL) supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS): Primary key (ADDRESSID) supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (AUTONOMOUSAGENT): Table name 'AUTONOMOUSAGENT' supplied by the database catalog.",
    "Supplied (AUTONOMOUSAGENT): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (AUTONOMOUSAGENT.AUTONOMOUSAGENTID): Database type BigInt supplied by the database catalog from '{{schema}}.AUTONOMOUSAGENT'.",
    "Supplied (AUTONOMOUSAGENT.AUTONOMOUSAGENTID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.AUTONOMOUSAGENT'.",
    "Supplied (AUTONOMOUSAGENT): Primary key (AUTONOMOUSAGENTID) supplied by the database catalog from '{{schema}}.AUTONOMOUSAGENT'.",
    "Supplied (CONTRACT): Table name 'CONTRACT' supplied by the database catalog.",
    "Supplied (CONTRACT): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (CONTRACT.CONTRACTID): Database type BigInt supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.CONTRACTID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASCONTRACTPARTY): Database type BigInt supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASCONTRACTPARTY): Nullability (NULL) supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.ISMANAGEDBY): Database type BigInt supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.ISMANAGEDBY): Nullability (NULL) supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASEFFECTIVEDATE): Database type Timestamp supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASEFFECTIVEDATE): Precision and scale (6, ) supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASEFFECTIVEDATE): Nullability (NULL) supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASPOSITION): Database type VarChar supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASPOSITION): Length 1024 supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASPOSITION): Nullability (NULL) supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASEXPIRATIONDATE): Database type Timestamp supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASEXPIRATIONDATE): Precision and scale (6, ) supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASEXPIRATIONDATE): Nullability (NULL) supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASTITLE): Database type VarChar supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASTITLE): Length 1024 supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT.HASTITLE): Nullability (NULL) supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACT): Primary key (CONTRACTID) supplied by the database catalog from '{{schema}}.CONTRACT'.",
    "Supplied (CONTRACTPARTY): Table name 'CONTRACTPARTY' supplied by the database catalog.",
    "Supplied (CONTRACTPARTY): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (CONTRACTPARTY.CONTRACTPARTYID): Database type BigInt supplied by the database catalog from '{{schema}}.CONTRACTPARTY'.",
    "Supplied (CONTRACTPARTY.CONTRACTPARTYID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CONTRACTPARTY'.",
    "Supplied (CONTRACTPARTY): Primary key (CONTRACTPARTYID) supplied by the database catalog from '{{schema}}.CONTRACTPARTY'.",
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
    "Supplied (COUNTRY): Table name 'COUNTRY' supplied by the database catalog.",
    "Supplied (COUNTRY): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (COUNTRY.COUNTRYID): Database type BigInt supplied by the database catalog from '{{schema}}.COUNTRY'.",
    "Supplied (COUNTRY.COUNTRYID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.COUNTRY'.",
    "Supplied (COUNTRY.HASNAME): Database type VarChar supplied by the database catalog from '{{schema}}.COUNTRY'.",
    "Supplied (COUNTRY.HASNAME): Length 1024 supplied by the database catalog from '{{schema}}.COUNTRY'.",
    "Supplied (COUNTRY.HASNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.COUNTRY'.",
    "Supplied (COUNTRY.HASNUMERICCOUNTRYCODE): Database type VarChar supplied by the database catalog from '{{schema}}.COUNTRY'.",
    "Supplied (COUNTRY.HASNUMERICCOUNTRYCODE): Length 1024 supplied by the database catalog from '{{schema}}.COUNTRY'.",
    "Supplied (COUNTRY.HASNUMERICCOUNTRYCODE): Nullability (NULL) supplied by the database catalog from '{{schema}}.COUNTRY'.",
    "Supplied (COUNTRY): Primary key (COUNTRYID) supplied by the database catalog from '{{schema}}.COUNTRY'.",
    "Supplied (EMAILADDRESS): Table name 'EMAILADDRESS' supplied by the database catalog.",
    "Supplied (EMAILADDRESS): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (EMAILADDRESS.EMAILADDRESSID): Database type BigInt supplied by the database catalog from '{{schema}}.EMAILADDRESS'.",
    "Supplied (EMAILADDRESS.EMAILADDRESSID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.EMAILADDRESS'.",
    "Supplied (EMAILADDRESS.HASVALUE): Database type VarChar supplied by the database catalog from '{{schema}}.EMAILADDRESS'.",
    "Supplied (EMAILADDRESS.HASVALUE): Length 1024 supplied by the database catalog from '{{schema}}.EMAILADDRESS'.",
    "Supplied (EMAILADDRESS.HASVALUE): Nullability (NULL) supplied by the database catalog from '{{schema}}.EMAILADDRESS'.",
    "Supplied (EMAILADDRESS): Primary key (EMAILADDRESSID) supplied by the database catalog from '{{schema}}.EMAILADDRESS'.",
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
    "Supplied (POSTALADDRESS): Table name 'POSTALADDRESS' supplied by the database catalog.",
    "Supplied (POSTALADDRESS): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (POSTALADDRESS.POSTALADDRESSID): Database type BigInt supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.POSTALADDRESSID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASCOUNTRY): Database type BigInt supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASCOUNTRY): Nullability (NULL) supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASADDRESSLINE1): Database type VarChar supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASADDRESSLINE1): Length 1024 supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASADDRESSLINE1): Nullability (NULL) supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASADDRESSLINE2): Database type VarChar supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASADDRESSLINE2): Length 1024 supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASADDRESSLINE2): Nullability (NULL) supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASCITY): Database type VarChar supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASCITY): Length 1024 supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASCITY): Nullability (NULL) supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASPOSTALCODE): Database type VarChar supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASPOSTALCODE): Length 1024 supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASPOSTALCODE): Nullability (NULL) supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASSTATE): Database type VarChar supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASSTATE): Length 1024 supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASSTATE): Nullability (NULL) supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS): Primary key (POSTALADDRESSID) supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (VIRTUALADDRESS): Table name 'VIRTUALADDRESS' supplied by the database catalog.",
    "Supplied (VIRTUALADDRESS): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (VIRTUALADDRESS.VIRTUALADDRESSID): Database type BigInt supplied by the database catalog from '{{schema}}.VIRTUALADDRESS'.",
    "Supplied (VIRTUALADDRESS.VIRTUALADDRESSID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.VIRTUALADDRESS'.",
    "Supplied (VIRTUALADDRESS): Primary key (VIRTUALADDRESSID) supplied by the database catalog from '{{schema}}.VIRTUALADDRESS'.",
    "Incompleteness (ADDRESS): The catalog states the foreign key FK_ADDRESS_ISINDEXTO_AUTONOMOUSAGENT towards 'AUTONOMOUSAGENT', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ADDRESS): The catalog states the foreign key FK_ADDRESS_POSTALADDRESS towards 'POSTALADDRESS', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ADDRESS): The catalog states the foreign key FK_ADDRESS_VIRTUALADDRESS towards 'VIRTUALADDRESS', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (CONTRACT): The catalog states the foreign key FK_CONTRACT_HASCONTRACTPARTY_CONTRACTPARTY towards 'CONTRACTPARTY', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (CONTRACT): The catalog states the foreign key FK_CONTRACT_ISMANAGEDBY_CORPORATION towards 'CORPORATION', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (CONTRACTPARTY): The catalog states the foreign key FK_PERSON_CONTRACTPARTY towards 'PERSON', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (CORPORATION): The catalog states the foreign key FK_AUTONOMOUSAGENT_CORPORATION towards 'AUTONOMOUSAGENT', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (CORPORATION): The catalog states the foreign key FK_CORPORATION_ISDOMICILEDIN_COUNTRY towards 'COUNTRY', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (EMAILADDRESS): The catalog states the foreign key FK_VIRTUALADDRESS_EMAILADDRESS towards 'VIRTUALADDRESS', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (FINANCIALSERVICEACCOUNT): The catalog states the foreign key FK_FINANCIALSERVICEACCOUNT_ISMANAGEDBY_PERSON towards 'PERSON', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (FINANCIALSERVICEACCOUNT): The catalog states the foreign key FK_FINANCIALSERVICEACCOUNT_ISOWNEDBY_PERSON towards 'PERSON', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (PERSON): The catalog states the foreign key FK_AUTONOMOUSAGENT_PERSON towards 'AUTONOMOUSAGENT', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (PERSON): The catalog states the foreign key FK_PERSON_HASCITIZENSHIP_COUNTRY towards 'COUNTRY', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (PERSON): The catalog states the foreign key FK_PERSON_HASPLACEOFBIRTH_COUNTRY towards 'COUNTRY', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (POSTALADDRESS): The catalog states the foreign key FK_POSTALADDRESS_HASCOUNTRY_COUNTRY towards 'COUNTRY', but the entity has no navigation property of that type; the relation is not generated."
  ]
}
```
