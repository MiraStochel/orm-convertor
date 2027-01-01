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

FILE: Fiben184.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben184Query
{
    private const string Sql = @"SELECT oSecuritiesTransaction.HASTYPE AS oSecuritiesTransaction_hasType, oFinancialServiceAccount.HASACCOUNTNUMBER AS oFinancialServiceAccount_hasAccountNumber, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName, oPerson.HASPERSONNAME AS oPerson_hasPersonName
FROM {{schema}}.SECURITIESTRANSACTION oSecuritiesTransaction
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oFinancialServiceAccount ON oSecuritiesTransaction.ISFACILITATEDBY=oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oPerson ON oFinancialServiceAccount.ISOWNEDBY=oPerson.PERSONID
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oSecuritiesTransaction.REFERSTO=oListedSecurity.LISTEDSECURITYID
WHERE oSecuritiesTransaction.HASTYPE = '1'
  AND oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
  AND oFinancialServiceAccount.HASACCOUNTNUMBER NOT IN (
    SELECT oFinancialServiceAccount.HASACCOUNTNUMBER AS oFinancialServiceAccount_hasAccountNumber
    FROM {{schema}}.SECURITIESTRANSACTION oInnerSecuritiesTransaction
    INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount ON oInnerSecuritiesTransaction.ISFACILITATEDBY=oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
    INNER JOIN {{schema}}.PERSON oInnerPerson ON oInnerFinancialServiceAccount.ISOWNEDBY=oInnerPerson.PERSONID
    INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerSecuritiesTransaction.REFERSTO=oInnerListedSecurity.LISTEDSECURITYID
    WHERE oInnerSecuritiesTransaction.HASTYPE = '2'
      AND oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
      AND oListedSecurity.HASTICKERSYMBOL = oInnerListedSecurity.HASTICKERSYMBOL
)";

    public static IQueryable Fiben184(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Fiben184Result>(Sql);
    }

    public sealed class Fiben184Result
    {
        public string? oSecuritiesTransaction_hasType { get; set; }

        public int? oFinancialServiceAccount_hasAccountNumber { get; set; }

        public string? oListedSecurity_hasTickerSymbol { get; set; }

        public string? oListedSecurity_hasLegalName { get; set; }

        public string? oPerson_hasPersonName { get; set; }
    }
}
```

FILE: Fiben184.sql | SqlQuery
```sql
SELECT oSecuritiesTransaction.HASTYPE AS oSecuritiesTransaction_hasType, oFinancialServiceAccount.HASACCOUNTNUMBER AS oFinancialServiceAccount_hasAccountNumber, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName, oPerson.HASPERSONNAME AS oPerson_hasPersonName
FROM {{schema}}.SECURITIESTRANSACTION oSecuritiesTransaction
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oFinancialServiceAccount ON oSecuritiesTransaction.ISFACILITATEDBY=oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oPerson ON oFinancialServiceAccount.ISOWNEDBY=oPerson.PERSONID
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oSecuritiesTransaction.REFERSTO=oListedSecurity.LISTEDSECURITYID
WHERE oSecuritiesTransaction.HASTYPE = '1'
  AND oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
  AND oFinancialServiceAccount.HASACCOUNTNUMBER NOT IN (
    SELECT oFinancialServiceAccount.HASACCOUNTNUMBER AS oFinancialServiceAccount_hasAccountNumber
    FROM {{schema}}.SECURITIESTRANSACTION oInnerSecuritiesTransaction
    INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount ON oInnerSecuritiesTransaction.ISFACILITATEDBY=oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
    INNER JOIN {{schema}}.PERSON oInnerPerson ON oInnerFinancialServiceAccount.ISOWNEDBY=oInnerPerson.PERSONID
    INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerSecuritiesTransaction.REFERSTO=oInnerListedSecurity.LISTEDSECURITYID
    WHERE oInnerSecuritiesTransaction.HASTYPE = '2'
      AND oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
      AND oListedSecurity.HASTICKERSYMBOL = oInnerListedSecurity.HASTICKERSYMBOL
)
```

REPORT:
```json
{
  "model": "Claude (made by Anthropic); the exact model version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query Fiben184 is not written in LINQ but as the original SQL executed through ctx.Database.SqlQueryRaw<T>. With relational null semantics off, EF Core translates == on nullable operands into null-aware comparisons, and it does not reproduce the NOT IN semantics of the source (a NULL in the subquery or a NULL outer account number). Keeping the SQL verbatim guarantees the same rows.",
    "The SQL text is written twice: as the private constant Sql in Fiben184.cs and as the file Fiben184.sql. Both carry {{schema}} in place of the schema of every table, as the source writes it unqualified with that placeholder.",
    "SqlQueryRaw<Fiben184Result> maps an unmapped result class by column name; the result class Fiben184Result is a nested public class of the static query class, is not an entity type, and is therefore not registered by the caller. Its property names are the column aliases of the SQL.",
    "The method returns a non-generic IQueryable, as the rules allow for a projection; the returned object is an IQueryable<Fiben184Result> that does not run until enumerated.",
    "The source has no namespace for the entity classes beyond 'namespace Fiben;', so the translation keeps the namespace Fiben for entities and queries.",
    "Each entity maps its table by [Table(name, Schema = \"{{schema}}\")] with the table name in upper case, as in the CREATE statements; property names equal column names, so no [Column] name attribute is needed.",
    "Primary keys are [Key] with [DatabaseGenerated(DatabaseGeneratedOption.None)], since the database columns have no IDENTITY property.",
    "Strings are mapped with [MaxLength(1024)] to nvarchar(1024). The column collation Latin1_General_100_BIN2 is a database property that EF Core model attributes cannot declare; the translation leaves it to the database, so the comparison semantics are those of the column.",
    "DATETIME2(6) columns are mapped with [Column(TypeName = \"datetime2(6)\")]; the FLOAT column HASCOUNT maps to the default double mapping.",
    "Foreign keys are not mapped as navigation properties or relationships; the entities carry only the scalar columns, and the entity classes have no fluent configuration.",
    "The translation was not compiled or run against the database; the correctness argument rests on reading the SQL and on the EF Core behaviour described above."
  ]
}
```