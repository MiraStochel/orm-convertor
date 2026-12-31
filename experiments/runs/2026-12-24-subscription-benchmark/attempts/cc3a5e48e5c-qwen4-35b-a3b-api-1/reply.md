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
    [Column("FINANCIALSERVICEACCOUNTID")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long FINANCIALSERVICEACCOUNTID { get; set; }

    [Column("ISOWNEDBY")]
    public long? ISOWNEDBY { get; set; }

    [Column("ISMANAGEDBY")]
    public long? ISMANAGEDBY { get; set; }

    [Column("HASACCOUNTNUMBER")]
    public int? HASACCOUNTNUMBER { get; set; }

    [Column("HASSTARTDATE")]
    public DateTime? HASSTARTDATE { get; set; }
}
```

FILE: LISTEDSECURITY.cs | CSharpEntity

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("LISTEDSECURITY", Schema = "{{schema}}")]
public class LISTEDSECURITY
{
    [Key]
    [Column("LISTEDSECURITYID")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long LISTEDSECURITYID { get; set; }

    [Column("HASLASTTRADEDVALUE")]
    public long? HASLASTTRADEDVALUE { get; set; }

    [Column("HASLISTINGDATE")]
    public DateTime? HASLISTINGDATE { get; set; }

    [Column("HASTICKERSYMBOL")]
    [MaxLength(1024)]
    public string? HASTICKERSYMBOL { get; set; }

    [Column("HASLEGALNAME")]
    [MaxLength(1024)]
    public string? HASLEGALNAME { get; set; }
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
    [Column("PERSONID")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long PERSONID { get; set; }

    [Column("HASPLACEOFBIRTH")]
    public long? HASPLACEOFBIRTH { get; set; }

    [Column("HASCITIZENSHIP")]
    public long? HASCITIZENSHIP { get; set; }

    [Column("HASGENDER")]
    [MaxLength(1024)]
    public string? HASGENDER { get; set; }

    [Column("HASDATEOFBIRTH")]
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

FILE: SECURITIESTRANSACTION.cs | CSharpEntity

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("SECURITIESTRANSACTION", Schema = "{{schema}}")]
public class SECURITIESTRANSACTION
{
    [Key]
    [Column("SECURITIESTRANSACTIONID")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long SECURITIESTRANSACTIONID { get; set; }

    [Column("ISFACILITATEDBY")]
    public long? ISFACILITATEDBY { get; set; }

    [Column("HASPRICE")]
    public long? HASPRICE { get; set; }

    [Column("REFERSTO")]
    public long? REFERSTO { get; set; }

    [Column("HASTYPE")]
    [MaxLength(1024)]
    public string? HASTYPE { get; set; }

    [Column("HASSETTLEMENTDATE")]
    public DateTime? HASSETTLEMENTDATE { get; set; }

    [Column("HASCOUNT")]
    public double? HASCOUNT { get; set; }
}
```

FILE: Fiben117.cs | CSharpQuery

```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Fiben;

/// <summary>
/// One row of the projection returned by query <see cref="Fiben117.Fiben117"/>.
/// </summary>
public class Fiben117Row
{
    public string? oPerson_hasPersonName { get; set; }

    public string? oListedSecurity_hasTickerSymbol { get; set; }

    public string? oListedSecurity_hasLegalName { get; set; }

    public string? oSecuritiesTransaction_hasType { get; set; }

    public DateTime? oSecuritiesTransaction_hasSettlementDate { get; set; }

    public double? oSecuritiesTransaction_hasCount { get; set; }
}

public static class Fiben117
{
    public static IQueryable<Fiben117Row> Fiben117(DbContext ctx)
    {
        IQueryable<SECURITIESTRANSACTION> transactions = ctx.Set<SECURITIESTRANSACTION>();
        IQueryable<LISTEDSECURITY> listedSecurities = ctx.Set<LISTEDSECURITY>();
        IQueryable<FINANCIALSERVICEACCOUNT> financialServiceAccounts = ctx.Set<FINANCIALSERVICEACCOUNT>();
        IQueryable<PERSON> persons = ctx.Set<PERSON>();

        var transactionType = "2";
        var personName = "Koji Lucas";
        var settlementDateFrom = new DateTime(2016, 1, 1, 0, 0, 0);
        var settlementDateTo = new DateTime(2016, 12, 31, 23, 59, 0);

        // Sub-query of the source: the legal names of the listed securities traded by 'Koji Lucas' in 2016.
        var innerLegalNames =
            from innerSecuritiesTransaction in transactions
            from innerListedSecurity in listedSecurities.Where(inner => inner.LISTEDSECURITYID == innerSecuritiesTransaction.REFERSTO)
            from innerFinancialServiceAccount in financialServiceAccounts.Where(inner => inner.FINANCIALSERVICEACCOUNTID == innerSecuritiesTransaction.ISFACILITATEDBY)
            from innerPerson in persons.Where(inner => inner.PERSONID == innerFinancialServiceAccount.ISOWNEDBY)
            where innerSecuritiesTransaction.HASTYPE == transactionType
                && innerSecuritiesTransaction.HASSETTLEMENTDATE >= settlementDateFrom
                && innerSecuritiesTransaction.HASSETTLEMENTDATE <= settlementDateTo
                && innerPerson.HASPERSONNAME == personName
            select innerListedSecurity.HASLEGALNAME;

        return
            from oSecuritiesTransaction in transactions
            from oListedSecurity in listedSecurities.Where(security => security.LISTEDSECURITYID == oSecuritiesTransaction.REFERSTO)
            from FinancialServiceAccount1 in financialServiceAccounts.Where(account => account.FINANCIALSERVICEACCOUNTID == oSecuritiesTransaction.ISFACILITATEDBY)
            from oPerson in persons.Where(person => person.PERSONID == FinancialServiceAccount1.ISOWNEDBY)
            where oSecuritiesTransaction.HASTYPE == transactionType
                && oSecuritiesTransaction.HASSETTLEMENTDATE >= settlementDateFrom
                && oSecuritiesTransaction.HASSETTLEMENTDATE <= settlementDateTo
                // 'IN (sub-query)' of the source: a NULL legal name never matches, so it is filtered out explicitly.
                && oListedSecurity.HASLEGALNAME != null
                && innerLegalNames.Any(legalName => legalName == oListedSecurity.HASLEGALNAME)
            select new Fiben117Row
            {
                oPerson_hasPersonName = oPerson.HASPERSONNAME,
                oListedSecurity_hasTickerSymbol = oListedSecurity.HASTICKERSYMBOL,
                oListedSecurity_hasLegalName = oListedSecurity.HASLEGALNAME,
                oSecuritiesTransaction_hasType = oSecuritiesTransaction.HASTYPE,
                oSecuritiesTransaction_hasSettlementDate = oSecuritiesTransaction.HASSETTLEMENTDATE,
                oSecuritiesTransaction_hasCount = oSecuritiesTransaction.HASCOUNT
            };
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic). The exact model version is not disclosed to me inside this conversation, so I can only name the model family.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The literal text {{schema}} is written as the schema of every [Table] attribute and will be replaced by the real schema before compilation, as the task states; nothing in the C# code depends on it being a valid identifier at authoring time.",
    "Every input property keeps its name and CLR type; the input class names, property names and the query name are unchanged. The entity files only add mapping attributes ([Table] with schema, [Key], [Column] with the exact column name, [MaxLength(1024)] for the nvarchar(1024) columns, [DatabaseGenerated(None)] because no column is an identity column).",
    "Nullable CLR types mirror the NULL-able columns, so no [Required] annotation is emitted; string columns are optional and projected as string?.",
    "The source SQL uses only INNER JOINs, so the EF LINQ expresses each join as 'from b in set.Where(cond)' (SelectMany plus filter). Whether EF Core pushes the predicate into the ON clause or leaves it in WHERE, the returned rows are the same.",
    "The 'IN (SELECT ...)' of the source is rewritten as a correlated 'Any' (EXISTS) sub-query over the inner legal names. Both forms exclude a row when there is no match, and SQL 'IN' never matches NULL, so the row sets are identical; in addition the outer predicate carries an explicit 'oListedSecurity.HASLEGALNAME != null', which is exactly equivalent to the source (NULL never matches) and makes the result independent of which null-semantics mode EF Core applies to a nullable-to-nullable comparison.",
    "The T-SQL literals '2016-01-01 00:00:00.000' and '2016-12-31 23:59:00.000' became DateTime values new DateTime(2016,1,1,0,0,0) and new DateTime(2016,12,31,23,59,0); the string literals '2' and 'Koji Lucas' are C# constants. EF Core parameterises them, which does not change the rows; the collation of the parameter follows SQL Server precedence rules, so the BIN2 columns are compared with their own collation.",
    "The projection cannot be an anonymous type because the method needs a named return type (IQueryable<T> is not assumed to be covariant), so the query file declares one public class Fiben117Row with the six members named exactly as the source aliases. Per the task, only public classes of the entity files are registered as entity types, so Fiben117Row and the static class Fiben117 are not part of the model.",
    "The query class and its method are both named Fiben117 (the source query name); the method returns the query and never enumerates it, and no ORDER BY is added because the row order is not compared.",
    "The context is used only through ctx.Set<TEntity>(); no DbContext, configuration, connection string, migration or schema creation is produced."
  ]
}
```