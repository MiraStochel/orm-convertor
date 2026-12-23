using Model;
using Model.AbstractRepresentation.Enums;

namespace JakartaPersistence;

/// <summary>
/// The profile of a Jakarta Persistence implementation (decisions 076 and 077): what the
/// version number of the descriptor cannot say, because the same annotation means
/// different things under Hibernate and under EclipseLink. Beside the descriptor rather
/// than inside it - the shared descriptor type is the .NET frameworks' too and stays
/// untouched by the Java side.
/// </summary>
/// <param name="Implementation">The framework the profile belongs to; the key to its defaults.</param>
/// <param name="SpecificationLevel">The Jakarta Persistence level the shared layer is written against.</param>
/// <param name="AutoStrategy">The mechanism the implementation resolves GenerationType.AUTO over an integer key to on the pinned dialect, as a run measured it - what the JPA parser reads a source's AUTO as (decision 187): Hibernate 7.4.5 a sequence of <paramref name="DefaultSequenceName"/>, EclipseLink 5.0.0 the counter table of <paramref name="DefaultCounterTable"/>.</param>
/// <param name="DefaultAllocationSize">The allocation size the implementation assumes when none is stated.</param>
/// <param name="DefaultSequenceName">The sequence the implementation takes for SEQUENCE - and Hibernate for AUTO - where no generator names one, <c>{0}</c> standing for the table, measured over a connection (decision 187): Hibernate 7.4.5 <c>{0}_SEQ</c>, after the table and not the entity; EclipseLink 5.0.0 <c>SEQ_GEN_SEQUENCE</c>. The parser reads a source's unnamed sequence by it, and the builder writes it for a sequence the model names none for.</param>
/// <param name="NamingStrategy">The naming the artifact is correct under, in words - a fact of the consumer's configuration (decision 040).</param>
/// <param name="NationalizedByDefault">Whether a plain String maps to national character data without an annotation.</param>
/// <param name="UppercaseImplicitNames">Whether the implementation writes implicit names in upper case (EclipseLink).</param>
/// <param name="VendorAnnotationPackage">The package of the implementation's own annotations.</param>
/// <param name="LazyReferenceNeedsWeaving">Whether fetch = LAZY on a reference is inert without bytecode weaving (EclipseLink).</param>
/// <param name="DefaultCounterTable">The counter table a TABLE generator uses when the source names none, where a run measured it.</param>
/// <param name="NativeQueryExpandsCollection">Whether a collection bound to a positional parameter of a native query is expanded into the list IN ranges over, where a run measured that it is (decision 113); otherwise the escape path refuses a collection parameter rather than hand the driver a list. Hibernate 7.4.5 expands it, EclipseLink 5.0.0 does not.</param>
/// <param name="BindsLiterals">Whether the implementation binds every literal of a JPQL query as a parameter of the SQL it writes, where a run measured that it does (decision 113): a grouping key with a literal in it then reaches SQL Server as another expression than the same value in the select list - each literal a parameter of its own -, which the database refuses. The builder answers with <paramref name="InlineLiteralsCall"/> where the implementation has one, and writes such a grouping in native SQL where it has none. EclipseLink 5.0.0 binds them, Hibernate 7.4.5 writes them inline.</param>
/// <param name="QueryImports">The types of the implementation a generated query method may name - the hints of its calls -, for the imports of a whole file (decision 267).</param>
/// <param name="InlineLiteralsCall">The call on the query object under which the implementation writes the literals of that one query inline instead of binding them, where <paramref name="BindsLiterals"/> and a run measured that the call changes it: binding is a setting of the query, not of the language. The builder appends it to a query whose grouping key carries a literal and to no other, so every other query keeps binding. Spelled as the Java a consumer project writes, the constants unqualified (EclipseLink 5.0.0: <c>.setHint(QueryHints.BIND_PARAMETERS, HintValues.FALSE)</c>, both from <c>org.eclipse.persistence.config</c>); null where the implementation has no such switch.</param>
/// <param name="RecursionLimitCall">The call on the query object under which the implementation closes the SQL it writes with the limit of recursion, <c>{0}</c> standing for the number, where a run measured that the database obeys it (decision 139): JPQL and HQL have no limit in their text, so the limit is a setting of the query object, like the slice. The builder appends it to a query whose recursive definition the source limits and to no other. Hibernate 7.4.5: <c>.unwrap(org.hibernate.query.Query.class).addQueryHint("MAXRECURSION {0}")</c>, which its SQL Server dialect writes as <c>OPTION (MAXRECURSION n)</c> at the end of the statement; null where the implementation has no such call, and a query with a limit then goes to native SQL.</param>
/// <param name="KeyThroughReferenceJoins">Whether the implementation reaches the key of a referenced entity through the reference - <c>p.customer.id</c>, the way a foreign key column no attribute maps is written - with an inner join of the referenced table, where a run measured that it does: the path then drops the rows whose foreign key is NULL, and inside the on of an outer join the implementation writes SQL the database refuses, so the builder writes such a query in native SQL (decision 113). EclipseLink 5.0.0 joins, Hibernate 7.4.5 reads the foreign key column.</param>
/// <param name="DropsJoinsInSubqueries">Whether the implementation leaves an entity join inside a subquery out of the SQL it writes, where a run measured that it does: the joined entity and its condition disappear and a column of the joined entity is read from the subquery's own entity, so the subquery answers other rows without an error. The builder then writes an inner join of a subquery in JPQL's original spelling - a further range variable of the from clause with the condition in the where clause, which the implementation writes as a cross join with the condition in WHERE, the same rows - and a subquery with an outer join, which has no such spelling, in native SQL (decision 113). EclipseLink 5.0.0 drops them, Hibernate 7.4.5 writes them.</param>
/// <param name="RefusesSetOperationsInSubqueries">Whether the implementation's JPQL parser refuses a set operation inside a subquery with a syntax error, where a run measured that it does (decision 120): the set operation it takes at the top of a query it does not take in the parentheses of IN or EXISTS, so the builder writes such a query in native SQL (decision 113). EclipseLink 5.0.0 refuses it, Hibernate 7.4.5 takes it.</param>
/// <param name="InnerJoinsFollowOuterJoins">Whether the implementation writes every inner entity join into the list of tables after the outer joins, where a run measured that it does: the condition of an outer join that names the alias of an inner join then names a table SQL Server has not met yet, which it refuses, so the builder writes such a query in native SQL (decision 113). EclipseLink 5.0.0 moves them, Hibernate 7.4.5 keeps the order of the query.</param>
/// <param name="EntityNamesRefused">The entity names the implementation's JPQL parser refuses wherever an entity is named - the words of its grammar it does not take for a name there, compared without regard to case -, where a run measured them. JPQL has no qualified or quoted spelling of an entity name, so the builder writes such a query in native SQL (decision 113).</param>
/// <param name="EntityNamesRefusedAsJoinTarget">The entity names the parser refuses as the target of an entity join only, measured the same way.</param>
/// <param name="DropsJoinsInSetOperations">Whether the implementation leaves the entity joins of a member of a set operation out of the SQL it writes, as <paramref name="DropsJoinsInSubqueries"/> says of a subquery, where a run measured that it does: the member then answers the rows of its own entity alone, without an error. A member has no range-variable spelling the builder trusts there, so a set operation with a joined member goes out in native SQL (decision 113). EclipseLink 5.0.0 drops them (measured over the FIBEN catalog, decision 149: a union of two joined members returned 49 870 rows for 189), Hibernate 7.4.5 writes them.</param>
/// <param name="ResolvesNamesAsAttributesBeforeEntities">Whether the implementation's query language resolves an unqualified name in a join against the attributes of the entities already in the from clause before it tries the entity names, where a run measured that it does: an entity join onto an entity whose name is also an attribute of a joined entity (<c>join POSTALADDRESS p</c> beside an entity with a column <c>POSTALADDRESS</c>) then joins the attribute, and a path through the alias fails. The builder names such an entity by its fully qualified class name, which the implementation resolves as the entity (measured over the FIBEN catalog, decision 149). Hibernate 7.4.5 resolves attributes first; EclipseLink 5.0.0 reads the entity name.</param>
/// <param name="NumberCasts">The type names under which the implementation converts a value into an integer, a long and a decimal of a stated precision and scale, where a run measured them. The builder converts two things with them. The average, so that it answers what SQL's AVG answers (decision 161): the language hands every average over as a Double, and Hibernate averages a whole number in floating point besides, so the builder converts the average into the integer or the decimal SQL answers in; a query with such an average goes to native SQL where the profile has none. And a decimal literal, into the decimal T-SQL types it as (decision 260): Hibernate 7.4.5 hands arithmetic over a bare decimal literal over as a Double, and EclipseLink 5.0.0 binds the literal as a float, so the server computes in floating point; converted, the server computes the source's decimal and both hand it over as a BigDecimal. Without the names the literal is written as it stands.</param>
/// <param name="RebuildsHavingOnTheRoot">Whether the implementation rebuilds the having clause on the root of the block - the first variable of its from clause - when the first operand of the clause that carries a variable, read from the left, is a path over another one, where a run measured that it does: a path, bare or under an aggregate, an operation or a call, over an entity join, a further range variable or the enclosing block; constants and parameters carry none, and a CASE or a subquery met first leaves the clause as written. Rebuilt, every path of the clause names the root's attribute of that name, so the query is refused when it runs where the root has none (an invalid query key) and answers other rows without an error where it has one. The builder writes such a query in native SQL (decision 113). EclipseLink 5.0.0 rebuilds it (measured over the FIBEN catalog, decision 149, and pinned by the Java suite), Hibernate 7.4.5 reads every path as it stands.</param>
/// <param name="RefusesBinaryVersion">Whether the implementation refuses a version attribute over a binary type at deployment, where a run measured that it does (decision 179): the specification admits a version of an integral or a timestamp type only (Jakarta Persistence 3.2 §11.1.54), and a binary version - the row version of SQL Server, EF Core's <c>[Timestamp] byte[]</c> - is a value the database produces. The builder then writes the column read-only without <c>@Version</c> and reports the loss. EclipseLink 5.0.0 refuses it (<c>EclipseLink-7168</c>, measured by the experiment run of 2026-10-24 and pinned by the Java suite's BinaryVersionClaimsTest), Hibernate 7.4.5 accepts it.</param>
/// <param name="RefusesFullJoin">Whether the implementation's query language has no full outer join, where a run measured that its parser refuses one (decision 180): the specification knows the inner and the left join only (§4.4.5), the right and the full join are extensions. The visitor then reports the join as unspoken and the query goes out in native SQL (decision 113), which has the join. EclipseLink 5.0.0 refuses it with a syntax error (measured by the experiment run of 2026-10-24 and pinned by the Java suite's FullJoinClaimsTest), HQL of Hibernate 7.4.5 reads it.</param>
/// <param name="JoinBindsToTheLastRangeVariable">Whether the implementation binds an entity join written after a comma-separated range variable to that range variable and refuses a condition that names another root, where a run measured that it does (decision 196): the comma spells the cross join the representation carries, and a join whose condition names a root the comma has left behind then has no spelling in JPQL, so the builder writes such a query in native SQL (decision 113). Hibernate 7.4.5 refuses it, EclipseLink 5.0.0 reads it.</param>
/// <param name="RefusesParenthesizedSetOperands">Whether the implementation's JPQL parser refuses a parenthesized operand of a set operation, where a run measured that it does: a chain it reads bare and left to right, whatever its operators, so a left-associated chain - the only one the readers fold a bare chain into - needs no parentheses and the builder writes none on the left; a nested right operand, A UNION (B INTERSECT C), has no other spelling of its grouping, so under this profile the operation goes out in native SQL (decision 113). EclipseLink 5.0.0 refuses one anywhere - a leading one as "The query does not start with a valid identifier", one after the operator as a missing right parenthesis (measured 2026-11-01, pinned by the Java suite's eclipselink/SetOperationChainClaimsTest); Hibernate 7.4.5 takes both (hibernate/SetOperationChainClaimsTest).</param>
/// <param name="MovesTheOuterBranchesIntoACaseInElse">Whether the implementation writes a CASE whose ELSE holds another CASE - directly or anywhere under an expression of the ELSE - with the outer WHEN branches moved into the inner CASE, where a run measured that it does: the SQL opens <c>CASE ELSE CASE WHEN … WHEN … END END</c>, the outer CASE without a branch, and the database refuses it, while the implementation accepts the JPQL (decision 201). A CASE directly in the ELSE of a searched CASE is the same value as one CASE with the inner branches appended after the outer ones, so under this profile the builder writes that one CASE; a CASE deeper under the ELSE has no such spelling and the query goes out in native SQL (decision 113). EclipseLink 5.0.0 does it in the select list, a filter and under coalesce alike, parentheses change nothing (measured 2026-11-01, pinned by the Java suite's eclipselink/NestedCaseClaimsTest); Hibernate 7.4.5 writes the nested CASE as nested (hibernate/NestedCaseClaimsTest).</param>
/// <param name="NativeSqlParameterDelimiterCall">The call on a native query under which the implementation reads another character than <c>#</c> as the mark of a named parameter in the text, <c>{0}</c> standing for that character, where a run measured that the implementation reads <c>#</c> as one wherever it stands (decision 211): inside a bracketed identifier always (<c>[#]</c>, the row number of the SEDE texts) and inside quotes as soon as the text holds another quoted <c>#</c> and a parameter, so the query fails when it runs ("The index 1 is out of range"). The builder appends it to a native query whose text holds <c>#</c> and to no other, with a control character the text does not hold, so that nothing in the text is read as a named parameter; the positional parameters are read as before. Spelled as the Java a consumer project writes, the constant unqualified. EclipseLink 5.0.0: <c>.setHint(QueryHints.PARAMETER_DELIMITER, "{0}")</c> (measured 2026-11-09, pinned by the Java suite's eclipselink/NativeSqlHashClaimsTest); null where the implementation reads no such mark.</param>
/// <param name="NativeSqlReadsInIdentifiers">The characters the implementation reads as its own inside a bracketed identifier of a native query's text, where a run measured that it does (decision 217): the shared writer delimits every name that is no regular identifier in square brackets and writes no other delimited form and no comment, so a bracketed name is the one place where the text holds a character the writer did not choose outside a literal. The builder writes <paramref name="NativeSqlIdentifierEscape"/> before each of them, and refuses the query where the implementation has no escape. Hibernate 7.4.5 does not know the brackets: a <c>?</c> is a parameter ("No argument for ordinal parameter"), <c>:name</c> a named one, a backslash is swallowed and the next character passed as text, an apostrophe or a quote opens a literal in which a later parameter is not found (hibernate/NativeSqlReadingClaimsTest). EclipseLink 5.0.0 reads a <c>?</c> there as a positional parameter, with the hint of <paramref name="NativeSqlParameterDelimiterCall"/> and without it ("The index 1 is out of range"), and the other four as text (eclipselink/NativeSqlReadingClaimsTest); its <c>#</c> is the matter of that hint and is not listed here. Empty where no run measured any.</param>
/// <param name="NativeSqlIdentifierEscape">The character that, written before a character of <paramref name="NativeSqlReadsInIdentifiers"/>, makes the implementation pass it as text, so that the name reaches the database as the source wrote it (decision 217). Hibernate 7.4.5: the backslash, measured over each of the five and beside bound positional parameters; null for EclipseLink 5.0.0, where <c>??</c> and <c>\?</c> fail as the bare <c>?</c> does and the query is refused.</param>
/// <param name="HandsAnEntityOverOncePerResult">Whether the implementation hands a result whose select clause is one entity over with each entity once, whatever repeated its row, where a run measured that it does (decisions 227 and 229): a join over a collection, an entity join and a second root alike, the entities made one after the rows are limited. The parser then reads such a query of the source as select distinct (decision 227), and the builder writes a query that selects one whole entity over a row source that may repeat its row - without DISTINCT, so the source returns the entity once for each row - in native SQL (decision 113), because a native query handed the entity class holds the entity once for each row the SQL returns. Hibernate 7.4.5 does both (hibernate/EntityResultClaimsTest); EclipseLink 5.0.0 hands the rows over as SQL returns them (eclipselink/EntityResultClaimsTest).</param>
/// <param name="ProjectedAssociationJoinsOuter">Whether the implementation returns a path that ends in a single-valued association in the select list (<c>select c.parent from Child c</c>) through an outer join - a null for a row without the associated entity - where a run measured that it does: the specification gives the path the semantics of an inner join (Jakarta Persistence 3.2 §4.4.4), which leaves such a row out, and the parser reads the path as the whole row of that implicit join. Under this profile it refuses the query naming the path, because no row of the joined entity stands for the null. EclipseLink 5.0.0 returns the null (eclipselink/ProjectedAssociationClaimsTest); Hibernate 7.4.5 leaves the row out and hands each entity over once (hibernate/ProjectedAssociationClaimsTest).</param>
/// <param name="TemporalCasts">The type names under which the implementation writes a constant of a moment, a date, a time of day and a moment with an offset as a conversion of its ISO text, <c>cast('…' as T)</c>, where a run measured that the text reaches the database as written and is converted there into a type that holds the value whole (decision 235). Neither implementation delivers the JDBC escapes of JPQL exactly: EclipseLink 5.0.0 hands <c>{ts}</c>, <c>{d}</c> and <c>{t}</c> to SQL Server unchanged, which reads each as a datetime - a fraction rounded to three hundredths, a time of day incompatible with time -, and Hibernate 7.4.5 reads them through the types of java.sql in the zone of the JVM, cuts the fraction of a moment to six digits and of a time of day off, and types a moment as datetimeoffset (eclipselink/ and hibernate/TemporalConstantClaimsTest). Null where none is measured, and the visitor writes the escapes of the specification.</param>
/// <param name="InlineLiteralsConvertValueLists">Whether, under <paramref name="InlineLiteralsCall"/>, the implementation converts each member of a value list compared with an attribute into the attribute's type and writes it in its own spelling, inside a conversion as well, where a run measured that it does (decision 235): a temporal constant then becomes the JDBC escape again, which SQL Server rounds as a datetime. A query that needs the call and carries a temporal constant in a value list goes out in native SQL (decision 113). EclipseLink 5.0.0 does it (eclipselink/TemporalConstantClaimsTest).</param>
/// <param name="InlineLiteralsWriteParametersInexactly">The scalars whose parameter the implementation, under <paramref name="InlineLiteralsCall"/>, writes into the text inexactly, where a run measured that it does: under the call it writes the value of every parameter into the text as well. A temporal one is the JDBC escape of its value converted through java.sql in a zone, which SQL Server reads as a datetime, so a time of day is incompatible with time, more than three digits of the fraction and a year before 1753 are an error, a moment is rounded to three hundredths or moved out of the hour the zone of the JVM skips, and what a date or a moment with an offset comes out as depends on the zone of the conversion. A string and a character are a literal without the N of a national one, which loses a character outside the code page of the column's collation; the platform's switch to national types changes the DDL, not the literal. A query that needs the call and has a parameter of such a scalar, a collection included, goes out in native SQL (decision 113), which binds it as it binds it without the call. EclipseLink 5.0.0 does it for the four temporal scalars, the string and the character (eclipselink/InlineParameterClaimsTest); null where none is measured.</param>
/// <param name="InlineLiteralsWithoutN">Whether, under <paramref name="InlineLiteralsCall"/>, the implementation writes a string constant, the separator of a list aggregate and the escape character of a like as '…' without the N of a national literal, where a run measured that it does (decision 239): SQL Server reads such a literal in the code page of the database, so a character outside ASCII may be lost. A query that needs the call and holds such a text goes out in native SQL (decision 113), which writes it as N'…'. EclipseLink 5.0.0 does it, while it binds the constant without the call (eclipselink/InlineParameterClaimsTest).</param>
/// <param name="TemporalParametersAsText">The temporal scalars whose parameter the implementation does not bind exactly, where a run measured that it does not (decisions 236 and 237). The builders bind the ISO text of such a value instead - java.time.format.DateTimeFormatter.ISO_LOCAL_TIME, ISO_LOCAL_DATE_TIME or ISO_OFFSET_DATE_TIME, qualified, which always write the seconds - and write the parameter as its conversion, <c>cast(:p as T)</c> with the name of <paramref name="TemporalCasts"/> in JPQL and <c>cast(?1 as time|datetime2|datetimeoffset)</c> in native SQL, which the server reads whole under every setting of the driver and every zone of the JVM. A collection of times of day has no such spelling and its query is refused; a collection of moments is bound as the implementation binds it, a stated limit. Hibernate 7.4.5 binds a LocalTime as a datetime under the driver's default (refused against time) or cut to milliseconds, a LocalDateTime through java.sql.Timestamp in the zone of the JVM (a moment in the hour a zone skips moved by that hour), and an OffsetDateTime before 1582-10-15 through the Julian calendar, whatever the mapping; hibernate.type.java_time_use_direct_jdbc mends the LocalDateTime of JPQL alone (hibernate/TimeOfDayFractionClaimsTest, hibernate/MomentClaimsTest); a LocalDate it binds exactly. EclipseLink 5.0.0 binds the first two exactly and the third as the driver does, which no spelling of JPQL avoids (eclipselink/MomentClaimsTest): empty.</param>
/// <param name="DatetimeCast">The type name under which the implementation's JPQL converts a parameter into SQL Server's datetime, where a run measured that it reaches the server as written (decision 237): the driver binds a moment as a datetime2, and SQL Server compares a datetime column with it only after converting the column, whose three hundredths of a second no decimal fraction equals. A parameter compared with a datetime column is written <c>cast(:p as datetime)</c>; where the implementation has no such name, the query goes to native SQL, where it is <c>cast(?1 as datetime)</c>. EclipseLink 5.0.0 hands <c>datetime</c> through (eclipselink/MomentClaimsTest); Hibernate 7.4.5 has no name for it and refuses <c>sql('cast(? as datetime)', :p)</c> in a comparison: null.</param>
/// <param name="CoalesceReadsTimeOfDayAtMilliseconds">Whether the implementation returns a coalesce over times of day in the select list at milliseconds, where a run measured that it does (decision 236): it takes the type the driver reports, java.sql.Time, and not the attribute's. The builder writes the query and records the loss of the fraction. EclipseLink 5.0.0 does it (eclipselink/TimeOfDayFractionClaimsTest); Hibernate 7.4.5 types the coalesce by the attribute.</param>
/// <param name="NativeSqlReadsTimeOfDayAtMilliseconds">Whether the implementation returns a time of day projected by a native query without an entity class at milliseconds, where a run measured that it does (decision 236): the value comes as the driver reports the column, through java.sql.Time, whatever the mapping and the configuration. The builder writes the query and records the loss of the fraction. Hibernate 7.4.5 and EclipseLink 5.0.0 both do it (TimeOfDayFractionClaimsTest of both packages).</param>
/// <param name="GuidAsText">Whether the implementation reads a uniqueidentifier into no java.util.UUID, where a run measured that it does not (decision 254): it takes the UUID for a byte array, fails to read the column (EclipseLink-3002) and binds a UUID that finds no row, without a word. The builders write a GUID - the property, the parameter, the constant compared with it - as the String of its text, which the driver hands over and SQL Server converts back into the uniqueidentifier it compares with, and record the property's loss of the type. EclipseLink 5.0.0 (eclipselink/ColumnTypeClaimsTest); Hibernate 7.4.5 reads and binds a UUID itself (hibernate/ColumnTypeClaimsTest).</param>
public sealed record JpaImplementationProfile(
    ORMEnum Implementation,
    string SpecificationLevel,
    PrimaryKeyStrategy AutoStrategy,
    int DefaultAllocationSize,
    string DefaultSequenceName,
    string NamingStrategy,
    bool NationalizedByDefault,
    bool UppercaseImplicitNames,
    string VendorAnnotationPackage,
    bool LazyReferenceNeedsWeaving = false,
    JpaCounterTable? DefaultCounterTable = null,
    bool NativeQueryExpandsCollection = false,
    bool BindsLiterals = false,
    IReadOnlyList<string>? QueryImports = null,
    string? InlineLiteralsCall = null,
    string? RecursionLimitCall = null,
    bool KeyThroughReferenceJoins = false,
    bool DropsJoinsInSubqueries = false,
    bool RefusesSetOperationsInSubqueries = false,
    bool InnerJoinsFollowOuterJoins = false,
    IReadOnlySet<string>? EntityNamesRefused = null,
    IReadOnlySet<string>? EntityNamesRefusedAsJoinTarget = null,
    bool DropsJoinsInSetOperations = false,
    bool ResolvesNamesAsAttributesBeforeEntities = false,
    bool RebuildsHavingOnTheRoot = false,
    JpaNumberCasts? NumberCasts = null,
    bool RefusesBinaryVersion = false,
    bool RefusesFullJoin = false,
    bool JoinBindsToTheLastRangeVariable = false,
    bool RefusesParenthesizedSetOperands = false,
    bool MovesTheOuterBranchesIntoACaseInElse = false,
    string? NativeSqlParameterDelimiterCall = null,
    string NativeSqlReadsInIdentifiers = "",
    char? NativeSqlIdentifierEscape = null,
    bool HandsAnEntityOverOncePerResult = false,
    bool ProjectedAssociationJoinsOuter = false,
    JpaTemporalCasts? TemporalCasts = null,
    bool InlineLiteralsConvertValueLists = false,
    IReadOnlySet<ScalarType>? InlineLiteralsWriteParametersInexactly = null,
    bool InlineLiteralsWithoutN = false,
    IReadOnlySet<ScalarType>? TemporalParametersAsText = null,
    string? DatetimeCast = null,
    bool CoalesceReadsTimeOfDayAtMilliseconds = false,
    bool NativeSqlReadsTimeOfDayAtMilliseconds = false,
    bool GuidAsText = false);

/// <summary>
/// The type names a Jakarta Persistence implementation converts a number into, each measured
/// against SQL Server: an integer, a long, and a decimal of a stated precision and scale, the
/// last a format with the precision as <c>{0}</c> and the scale as <c>{1}</c> - what an average
/// is converted into so that it answers what SQL's AVG answers (decision 161), and the decimal
/// a decimal literal is converted into (decision 260).
/// </summary>
/// <param name="Int">The integer: Hibernate 7.4.5 <c>Integer</c>, EclipseLink 5.0.0 <c>INTEGER</c>.</param>
/// <param name="Long">The long: Hibernate <c>Long</c>, EclipseLink <c>BIGINT</c>.</param>
/// <param name="Decimal">The decimal: Hibernate <c>BigDecimal({0},{1})</c>, EclipseLink <c>DECIMAL({0},{1})</c>.</param>
public sealed record JpaNumberCasts(string Int, string Long, string Decimal)
{
    /// <summary>The name of the decimal of the given precision and scale.</summary>
    public string DecimalOf(int precision, int scale)
        => string.Format(System.Globalization.CultureInfo.InvariantCulture, Decimal, precision, scale);
}

/// <summary>
/// The decimal T-SQL types a decimal literal as, from its spelling (decision 260, measured
/// against SQL Server): the scale is the number of digits after the point, the precision the
/// significant digits before it and the scale, at least one - <c>0.0</c> is numeric(1,1),
/// <c>1.0</c> numeric(2,1), <c>100.0</c> numeric(4,1), <c>0.05</c> numeric(2,2), <c>1.50</c>
/// numeric(3,2). A sign does not count.
/// </summary>
public static class JpaDecimalLiteral
{
    /// <summary>The largest precision of SQL Server's decimal; a literal longer than this is refused by the server.</summary>
    private const int MaximumPrecision = 38;

    /// <summary>The precision and scale of the literal, or null where the text is no plain decimal number - an exponent, a currency sign, more digits than a decimal holds.</summary>
    public static (int Precision, int Scale)? TypeOf(string text)
    {
        var digits = text.Trim();
        if (digits.Length > 0 && digits[0] is '+' or '-')
        {
            digits = digits[1..];
        }

        var point = digits.IndexOf('.');
        var whole = point < 0 ? digits : digits[..point];
        var fraction = point < 0 ? string.Empty : digits[(point + 1)..];

        if (whole.Length + fraction.Length == 0 || !whole.All(char.IsAsciiDigit) || !fraction.All(char.IsAsciiDigit))
        {
            return null;
        }

        var scale = fraction.Length;
        var precision = Math.Max(1, whole.TrimStart('0').Length + scale);
        return precision > MaximumPrecision ? null : (precision, scale);
    }
}

/// <summary>
/// The type names a Jakarta Persistence implementation converts the ISO text of a temporal
/// constant into (decision 235), each measured against SQL Server: the moment, the date, the
/// time of day and the moment with an offset.
/// </summary>
/// <param name="DateTime">The moment: Hibernate 7.4.5 <c>LocalDateTime</c> (written as datetime2(7)), EclipseLink 5.0.0 <c>datetime2</c>.</param>
/// <param name="Date">The date: Hibernate <c>LocalDate</c>, EclipseLink <c>date</c>.</param>
/// <param name="TimeOfDay">The time of day: Hibernate <c>LocalTime</c>, EclipseLink <c>time</c>.</param>
/// <param name="DateTimeOffset">The moment with an offset: Hibernate <c>OffsetDateTime</c> (written as datetimeoffset(7)), EclipseLink <c>datetimeoffset</c>.</param>
public sealed record JpaTemporalCasts(string DateTime, string Date, string TimeOfDay, string DateTimeOffset)
{
    /// <summary>The type name for a constant of the scalar, or null where the scalar is not one of the four.</summary>
    public string? For(ScalarType? scalar) => scalar switch
    {
        ScalarType.DateTime => DateTime,
        ScalarType.Date => Date,
        ScalarType.TimeOfDay => TimeOfDay,
        ScalarType.DateTimeOffset => DateTimeOffset,
        _ => null,
    };

    /// <summary>Whether the scalar is one of the four whose constant takes a type name.</summary>
    public static bool IsTemporal(ScalarType? scalar)
        => scalar is ScalarType.DateTime or ScalarType.Date or ScalarType.TimeOfDay or ScalarType.DateTimeOffset;
}

/// <summary>
/// The table behind a TABLE generator, as the implementation would create it from its own
/// defaults (decision 080). The builder writes these values out instead of leaving them to
/// the target, because silence here does not name one database object: each implementation
/// would reach for a counter table of its own, and the row of a shared one is what the
/// generated key actually counts from. Stated only where a run measured it - EclipseLink's
/// values are the DDL its 5.0.0 release emitted for @GeneratedValue without a strategy.
/// </summary>
/// <param name="Table">The counter table (EclipseLink: SEQUENCE).</param>
/// <param name="KeyColumn">The column naming the counter (pkColumnName; EclipseLink: SEQ_NAME).</param>
/// <param name="ValueColumn">The column holding the value (valueColumnName; EclipseLink: SEQ_COUNT).</param>
/// <param name="KeyValue">The row the counter lives in (pkColumnValue; EclipseLink: SEQ_GEN).</param>
public sealed record JpaCounterTable(string Table, string KeyColumn, string ValueColumn, string KeyValue);
