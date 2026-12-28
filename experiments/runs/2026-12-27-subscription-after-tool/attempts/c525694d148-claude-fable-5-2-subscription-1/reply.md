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

FILE: LISTEDSECURITY.cs | CSharpEntity
```csharp
namespace Fiben;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("LISTEDSECURITY", Schema = "{{schema}}")]
public class LISTEDSECURITY
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long LISTEDSECURITYID { get; set; }

    [Column(TypeName="bigint")]
    public long? HASLASTTRADEDVALUE { get; set; }

    [Column(TypeName="datetime2")]
    [Precision(6)]
    public DateTime? HASLISTINGDATE { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASTICKERSYMBOL { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASLEGALNAME { get; set; }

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

FILE: SECURITIESTRANSACTION.cs | CSharpEntity
```csharp
namespace Fiben;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("SECURITIESTRANSACTION", Schema = "{{schema}}")]
public class SECURITIESTRANSACTION
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long SECURITIESTRANSACTIONID { get; set; }

    [Column(TypeName="bigint")]
    public long? ISFACILITATEDBY { get; set; }

    [Column(TypeName="bigint")]
    public long? HASPRICE { get; set; }

    [Column(TypeName="bigint")]
    public long? REFERSTO { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASTYPE { get; set; }

    [Column(TypeName="datetime2")]
    [Precision(6)]
    public DateTime? HASSETTLEMENTDATE { get; set; }

    [Column(TypeName="float")]
    public double? HASCOUNT { get; set; }

}
```

FILE: Fiben185Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben185Query
{
public static IQueryable Fiben185(DbContext ctx)
{
    return ctx.Set<SECURITIESTRANSACTION>()
        .Join(ctx.Set<FINANCIALSERVICEACCOUNT>(), oSecuritiesTransaction => oSecuritiesTransaction.ISFACILITATEDBY, oFinancialServiceAccount => oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID, (oSecuritiesTransaction, oFinancialServiceAccount) => new { oSecuritiesTransaction, oFinancialServiceAccount })
        .Join(ctx.Set<PERSON>(), t => t.oFinancialServiceAccount.ISOWNEDBY, oPerson => oPerson.PERSONID, (t, oPerson) => new { t.oSecuritiesTransaction, t.oFinancialServiceAccount, oPerson })
        .Join(ctx.Set<LISTEDSECURITY>(), t => t.oSecuritiesTransaction.REFERSTO, oListedSecurity => oListedSecurity.LISTEDSECURITYID, (t, oListedSecurity) => new { t.oSecuritiesTransaction, t.oFinancialServiceAccount, t.oPerson, oListedSecurity })
        .Where(t => t.oSecuritiesTransaction.HASTYPE == "1" && t.oListedSecurity.HASLEGALNAME == "International Business Machines Corporation" && t.oFinancialServiceAccount.HASACCOUNTNUMBER != null && ctx.Set<SECURITIESTRANSACTION>().Join(ctx.Set<FINANCIALSERVICEACCOUNT>(), oInnerSecuritiesTransaction => oInnerSecuritiesTransaction.ISFACILITATEDBY, oInnerFinancialServiceAccount => oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID, (oInnerSecuritiesTransaction, oInnerFinancialServiceAccount) => new { oInnerSecuritiesTransaction, oInnerFinancialServiceAccount }).Join(ctx.Set<PERSON>(), row => row.oInnerFinancialServiceAccount.ISOWNEDBY, oInnerPerson => oInnerPerson.PERSONID, (row, oInnerPerson) => new { row.oInnerSecuritiesTransaction, row.oInnerFinancialServiceAccount, oInnerPerson }).Join(ctx.Set<LISTEDSECURITY>(), row => row.oInnerSecuritiesTransaction.REFERSTO, oInnerListedSecurity => oInnerListedSecurity.LISTEDSECURITYID, (row, oInnerListedSecurity) => new { row.oInnerSecuritiesTransaction, row.oInnerFinancialServiceAccount, row.oInnerPerson, oInnerListedSecurity }).Where(row => row.oInnerSecuritiesTransaction.HASTYPE == "2" && t.oPerson.HASPERSONNAME == row.oInnerPerson.HASPERSONNAME && t.oPerson.HASPERSONNAME != null && t.oListedSecurity.HASTICKERSYMBOL == row.oInnerListedSecurity.HASTICKERSYMBOL && t.oListedSecurity.HASTICKERSYMBOL != null).Select(row => t.oFinancialServiceAccount.HASACCOUNTNUMBER).All(v => v != null && v != t.oFinancialServiceAccount.HASACCOUNTNUMBER))
        .Select(t => new { oSecuritiesTransaction_hasType = t.oSecuritiesTransaction.HASTYPE, oFinancialServiceAccount_hasAccountNumber = t.oFinancialServiceAccount.HASACCOUNTNUMBER, oListedSecurity_hasTickerSymbol = t.oListedSecurity.HASTICKERSYMBOL, oListedSecurity_hasLegalName = t.oListedSecurity.HASLEGALNAME, oPerson_hasPersonName = t.oPerson.HASPERSONNAME });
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
    "Supplied (LISTEDSECURITY): Table name 'LISTEDSECURITY' supplied by the database catalog.",
    "Supplied (LISTEDSECURITY): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (LISTEDSECURITY.LISTEDSECURITYID): Database type BigInt supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.LISTEDSECURITYID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLASTTRADEDVALUE): Database type BigInt supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLASTTRADEDVALUE): Nullability (NULL) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLISTINGDATE): Database type Timestamp supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLISTINGDATE): Precision and scale (6, ) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLISTINGDATE): Nullability (NULL) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASTICKERSYMBOL): Database type VarChar supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASTICKERSYMBOL): Length 1024 supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASTICKERSYMBOL): Nullability (NULL) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLEGALNAME): Database type VarChar supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLEGALNAME): Length 1024 supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLEGALNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY): Primary key (LISTEDSECURITYID) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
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
    "Supplied (SECURITIESTRANSACTION): Table name 'SECURITIESTRANSACTION' supplied by the database catalog.",
    "Supplied (SECURITIESTRANSACTION): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (SECURITIESTRANSACTION.SECURITIESTRANSACTIONID): Database type BigInt supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.SECURITIESTRANSACTIONID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.ISFACILITATEDBY): Database type BigInt supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.ISFACILITATEDBY): Nullability (NULL) supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.HASPRICE): Database type BigInt supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.HASPRICE): Nullability (NULL) supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.REFERSTO): Database type BigInt supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.REFERSTO): Nullability (NULL) supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.HASTYPE): Database type VarChar supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.HASTYPE): Length 1024 supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.HASTYPE): Nullability (NULL) supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.HASSETTLEMENTDATE): Database type Timestamp supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.HASSETTLEMENTDATE): Precision and scale (6, ) supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.HASSETTLEMENTDATE): Nullability (NULL) supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.HASCOUNT): Database type DoublePrecision supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION.HASCOUNT): Nullability (NULL) supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Supplied (SECURITIESTRANSACTION): Primary key (SECURITIESTRANSACTIONID) supplied by the database catalog from '{{schema}}.SECURITIESTRANSACTION'.",
    "Incompleteness (FINANCIALSERVICEACCOUNT): The catalog states the foreign key FK_FINANCIALSERVICEACCOUNT_ISMANAGEDBY_PERSON towards 'PERSON', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (FINANCIALSERVICEACCOUNT): The catalog states the foreign key FK_FINANCIALSERVICEACCOUNT_ISOWNEDBY_PERSON towards 'PERSON', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (SECURITIESTRANSACTION): The catalog states the foreign key FK_SECURITIESTRANSACTION_ISFACILITATEDBY_FINANCIALSERVICEACCOUNT towards 'FINANCIALSERVICEACCOUNT', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (SECURITIESTRANSACTION): The catalog states the foreign key FK_SECURITIESTRANSACTION_REFERSTO_LISTEDSECURITY towards 'LISTEDSECURITY', but the entity has no navigation property of that type; the relation is not generated."
  ]
}
```
