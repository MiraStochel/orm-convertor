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

FILE: LISTEDSECURITY.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("LISTEDSECURITY", Schema = "{{schema}}")]
public class LISTEDSECURITY
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long LISTEDSECURITYID { get; set; }

    public long? HASLASTTRADEDVALUE { get; set; }

    [Column(TypeName = "datetime2(6)")]
    public DateTime? HASLISTINGDATE { get; set; }

    [MaxLength(1024)]
    public string? HASTICKERSYMBOL { get; set; }

    [MaxLength(1024)]
    public string? HASLEGALNAME { get; set; }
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

FILE: SECURITIESTRANSACTION.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("SECURITIESTRANSACTION", Schema = "{{schema}}")]
public class SECURITIESTRANSACTION
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long SECURITIESTRANSACTIONID { get; set; }

    public long? ISFACILITATEDBY { get; set; }

    public long? HASPRICE { get; set; }

    public long? REFERSTO { get; set; }

    [MaxLength(1024)]
    public string? HASTYPE { get; set; }

    [Column(TypeName = "datetime2(6)")]
    public DateTime? HASSETTLEMENTDATE { get; set; }

    public double? HASCOUNT { get; set; }
}
```

FILE: Fiben117.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben117Queries
{
    public sealed class Fiben117Row
    {
        public string? oPerson_hasPersonName { get; set; }

        public string? oListedSecurity_hasTickerSymbol { get; set; }

        public string? oListedSecurity_hasLegalName { get; set; }

        public string? oSecuritiesTransaction_hasType { get; set; }

        public DateTime? oSecuritiesTransaction_hasSettlementDate { get; set; }

        public double? oSecuritiesTransaction_hasCount { get; set; }
    }

    public static IQueryable<Fiben117Row> Fiben117(DbContext ctx)
    {
        var lowerBound = new DateTime(2016, 1, 1, 0, 0, 0);
        var upperBound = new DateTime(2016, 12, 31, 23, 59, 0);

        var innerLegalNames =
            from innerSecuritiesTransaction in ctx.Set<SECURITIESTRANSACTION>()
            join innerListedSecurity in ctx.Set<LISTEDSECURITY>()
                on innerSecuritiesTransaction.REFERSTO equals innerListedSecurity.LISTEDSECURITYID
            join innerFinancialServiceAccount in ctx.Set<FINANCIALSERVICEACCOUNT>()
                on innerSecuritiesTransaction.ISFACILITATEDBY equals innerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
            join innerPerson in ctx.Set<PERSON>()
                on innerFinancialServiceAccount.ISOWNEDBY equals innerPerson.PERSONID
            where innerSecuritiesTransaction.HASTYPE == "2"
                && innerPerson.HASPERSONNAME == "Koji Lucas"
                && innerSecuritiesTransaction.HASSETTLEMENTDATE >= lowerBound
                && innerSecuritiesTransaction.HASSETTLEMENTDATE <= upperBound
            select innerListedSecurity.HASLEGALNAME;

        return
            from secTx in ctx.Set<SECURITIESTRANSACTION>()
            join listedSecurity in ctx.Set<LISTEDSECURITY>()
                on secTx.REFERSTO equals listedSecurity.LISTEDSECURITYID
            join financialServiceAccount1 in ctx.Set<FINANCIALSERVICEACCOUNT>()
                on secTx.ISFACILITATEDBY equals financialServiceAccount1.FINANCIALSERVICEACCOUNTID
            join oPerson in ctx.Set<PERSON>()
                on financialServiceAccount1.ISOWNEDBY equals oPerson.PERSONID
            where secTx.HASTYPE == "2"
                && secTx.HASSETTLEMENTDATE >= lowerBound
                && secTx.HASSETTLEMENTDATE <= upperBound
                && innerLegalNames.Contains(listedSecurity.HASLEGALNAME)
            select new Fiben117Row
            {
                oPerson_hasPersonName = oPerson.HASPERSONNAME,
                oListedSecurity_hasTickerSymbol = listedSecurity.HASTICKERSYMBOL,
                oListedSecurity_hasLegalName = listedSecurity.HASLEGALNAME,
                oSecuritiesTransaction_hasType = secTx.HASTYPE,
                oSecuritiesTransaction_hasSettlementDate = secTx.HASSETTLEMENTDATE,
                oSecuritiesTransaction_hasCount = secTx.HASCOUNT
            };
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model made by Anthropic (exact version not stated by the model itself)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written as the schema of every table in the Table attributes; no SQL text is written, so no SqlQuery file is needed.",
    "Fiben117 is translated as LINQ, not as FromSqlRaw, so no .sql file is emitted.",
    "The projection class Fiben117Row is a nested public sealed class inside the query class Fiben117Queries, so it is not a top-level public class of an entity file and is not registered as an entity type. The query class is named Fiben117Queries because a C# member may not share the name of its enclosing type, and the method keeps the name Fiben117.",
    "The method returns IQueryable<Fiben117Row>, which is the typed form of the projection the caller reads by its six field names.",
    "Primary keys are marked DatabaseGenerated None, because the input schema has no identity on the key columns.",
    "Nvarchar(1024) columns are mapped with MaxLength(1024); the DATETIME2(6) columns carry TypeName datetime2(6). FLOAT maps to double by default.",
    "No navigation properties or foreign keys are declared; the four joins are written explicitly in LINQ over the primary keys, which are non-null, so the nullable foreign-key columns join exactly as the SQL inner joins do.",
    "The literal date bounds 2016-01-01 00:00:00.000 and 2016-12-31 23:59:00.000 are written as DateTime values with the same instants, so the comparisons match the SQL.",
    "The string comparisons against '2' and 'Koji Lucas' are left to the column collation Latin1_General_100_BIN2, as in the SQL source; no collation is specified in the code.",
    "The IN subquery is translated with Queryable.Contains over an IQueryable of the inner legal names, which EF Core renders as an IN subquery with the same NULL behaviour as the source.",
    "The entity classes are registered by the caller as entity types; none is marked NotMapped, Owned or ComplexType, and no DbContext is provided."
  ]
}
```