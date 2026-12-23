using NHibernate;
using NHibernate.Engine;
using NHibernate.Hql;
using Tests.Verification;

namespace Tests.NHibernate;

/// <summary>
/// What HQL of NHibernate 5.7.0 accepts in the condition of an entity join, measured by its
/// own query plan over a mapped model without a connection (the third level of decision
/// 027): a subquery after <c>with</c> - <c>in (select …)</c>, <c>not in</c>, a correlated
/// one - in an inner and in a left join. These are the facts the HQL visitor's join rests
/// on (decision 162). Beside them, what avg hands over, which the visitor's conversion of an
/// average rests on (decision 161), and what the trimming of a fixed-width value is written as
/// (decision 169): <c>trim(trailing from x)</c> is <c>rtrim(x)</c>, while <c>rtrim(x)</c>
/// written directly is refused; and that the target of a join spelled like an alias in scope is
/// read as a path off it unless qualified with its namespace (HqlNames). A fact the release
/// stops holding on an upgrade shows up here.
/// </summary>
public class NHibernateHqlProviderTest
{
    private const string Entities = """
        namespace HqlProbe;

        public class Customer
        {
            public virtual int CustomerId { get; set; }
            public virtual string CustomerName { get; set; }
        }

        public class Purchase
        {
            public virtual int OrderId { get; set; }
            public virtual int CustomerId { get; set; }
            public virtual int? Rating { get; set; }
            public virtual decimal Amount { get; set; }
        }
        """;

    private const string Mapping = """
        <?xml version="1.0" encoding="utf-8" ?>
        <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="HqlProbe">
          <class name="Customer" table="Customers" schema="Sales">
            <id name="CustomerId" column="CustomerId" type="Int32"><generator class="identity" /></id>
            <property name="CustomerName" type="String" />
          </class>
          <class name="Purchase" table="Orders" schema="Sales">
            <id name="OrderId" column="OrderId" type="Int32"><generator class="identity" /></id>
            <property name="CustomerId" type="Int32" />
            <property name="Rating" type="Int32" />
            <property name="Amount" type="Decimal" />
          </class>
        </hibernate-mapping>
        """;

    /// <summary>The HQL the builder writes and the SQL the provider makes of it: the hallmark is the subquery inside the join's ON.</summary>
    public static TheoryData<string, string, string> Translated => new()
    {
        // count over the variable of a left join counts the rows that have it, over its key,
        // so a customer without orders counts 0.
        {
            "count over the variable of a left join",
            "select c.CustomerId, count(o) from Customer c left join Purchase o with o.CustomerId = c.CustomerId group by c.CustomerId",
            "count(purchase1_.OrderId)"
        },
        // A distinct count over a variable counts its distinct keys (decision 243).
        {
            "distinct count over the variable of a left join",
            "select c.CustomerId, count(distinct o) from Customer c left join Purchase o with o.CustomerId = c.CustomerId group by c.CustomerId",
            "count(distinct purchase1_.OrderId)"
        },

        // A parameter tested for null beside the comparison it guards (decision 241).
        {
            "a parameter tested for null",
            "select c.CustomerName from Customer c where (:id is null or c.CustomerId = :id)",
            "where ? is null or customer0_.CustomerId=?"
        },
        {
            "IN over a subquery in an inner join",
            "select c.CustomerName from Customer c inner join Purchase o with o.CustomerId = c.CustomerId and c.CustomerId in (select o2.CustomerId from Purchase o2 where o2.Rating > 3)",
            "inner join Sales.Orders purchase1_ on  (purchase1_.CustomerId=customer0_.CustomerId and (customer0_.CustomerId in (select purchase2_.CustomerId from Sales.Orders purchase2_ where purchase2_.Rating>3)))"
        },
        {
            "NOT IN over a subquery in an inner join",
            "select c.CustomerName from Customer c inner join Purchase o with o.CustomerId = c.CustomerId and c.CustomerId not in (select o2.CustomerId from Purchase o2 where o2.Rating > 3)",
            "and (customer0_.CustomerId not in  (select purchase2_.CustomerId from Sales.Orders purchase2_ where purchase2_.Rating>3)))"
        },
        {
            "a correlated subquery in a left join",
            "select c.CustomerName from Customer c left join Purchase o with o.CustomerId = c.CustomerId and c.CustomerId in (select o2.CustomerId from Purchase o2 where o2.CustomerId = c.CustomerId and o2.Rating > 3)",
            "left outer join Sales.Orders purchase1_ on  (purchase1_.CustomerId=customer0_.CustomerId and (customer0_.CustomerId in (select purchase2_.CustomerId from Sales.Orders purchase2_ where purchase2_.CustomerId=customer0_.CustomerId and purchase2_.Rating>3)))"
        },
        {
            "EXISTS in an inner join",
            "select c.CustomerName from Customer c inner join Purchase o with o.CustomerId = c.CustomerId and exists (select o2.OrderId from Purchase o2 where o2.CustomerId = c.CustomerId and o2.Rating > 3)",
            "and (exists (select purchase2_.OrderId from Sales.Orders purchase2_ where purchase2_.CustomerId=customer0_.CustomerId and purchase2_.Rating>3)))"
        },

        // The cross join the representation carries (decision 196), in both spellings HQL 5.7.0
        // reads. Comma-separated range variables come out as SQL's comma join, and every range
        // variable is hoisted before every entity join whatever order the HQL wrote: an entity
        // join whose condition names the first root then stands after a comma, where SQL
        // Server cannot bind the root ("the multi-part identifier could not be bound"), so the
        // HQL writer never spells a cross join with a comma. `cross join` comes out as SQL's
        // CROSS JOIN in the one join chain, before and after an entity join alike.
        {
            "comma-separated range variables as a comma join",
            "select c.CustomerName from Customer c, Purchase p where p.CustomerId = c.CustomerId",
            "from Sales.Customers customer0_, Sales.Orders purchase1_ where purchase1_.CustomerId=customer0_.CustomerId"
        },
        {
            "comma-separated range variables inside a subquery",
            "select c.CustomerName from Customer c where c.CustomerId in (select p.CustomerId from Purchase p, Customer c2 where c2.CustomerId = p.CustomerId and c2.CustomerName = 'x')",
            "(select purchase1_.CustomerId from Sales.Orders purchase1_, Sales.Customers customer2_ where customer2_.CustomerId=purchase1_.CustomerId"
        },
        {
            "a range variable after an entity join is hoisted before it",
            "select c.CustomerName from Customer c inner join Purchase o with o.CustomerId = c.CustomerId, Customer c2 where c2.CustomerId = o.CustomerId",
            "from Sales.Customers customer0_, Sales.Customers customer2_ inner join Sales.Orders purchase1_ on  (purchase1_.CustomerId=customer0_.CustomerId)"
        },
        {
            "an entity join after a range variable",
            "select c.CustomerName from Customer c, Customer c2 inner join Purchase o with o.CustomerId = c.CustomerId where c2.CustomerId = o.CustomerId",
            "from Sales.Customers customer0_, Sales.Customers customer1_ inner join Sales.Orders purchase2_ on  (purchase2_.CustomerId=customer0_.CustomerId)"
        },
        {
            "cross join as SQL's CROSS JOIN",
            "select c.CustomerName from Customer c cross join Purchase p where p.CustomerId = c.CustomerId",
            "from Sales.Customers customer0_ cross join Sales.Orders purchase1_ where purchase1_.CustomerId=customer0_.CustomerId"
        },
        {
            "cross join inside a subquery",
            "select c.CustomerName from Customer c where c.CustomerId in (select p.CustomerId from Purchase p cross join Customer c2 where c2.CustomerId = p.CustomerId and c2.CustomerName = 'x')",
            "(select purchase1_.CustomerId from Sales.Orders purchase1_ cross join Sales.Customers customer2_ where customer2_.CustomerId=purchase1_.CustomerId"
        },
        {
            "cross join after an entity join",
            "select c.CustomerName from Customer c inner join Purchase o with o.CustomerId = c.CustomerId cross join Customer c2 where c2.CustomerId = o.CustomerId",
            "from Sales.Customers customer0_ inner join Sales.Orders purchase1_ on  (purchase1_.CustomerId=customer0_.CustomerId) cross join Sales.Customers customer2_ where customer2_.CustomerId=purchase1_.CustomerId"
        },
        {
            "entity join after a cross join",
            "select c.CustomerName from Customer c cross join Customer c2 inner join Purchase o with o.CustomerId = c.CustomerId where c2.CustomerId = o.CustomerId",
            "from Sales.Customers customer0_ cross join Sales.Customers customer1_ inner join Sales.Orders purchase2_ on  (purchase2_.CustomerId=customer0_.CustomerId) where customer1_.CustomerId=purchase2_.CustomerId"
        },

        // A subquery of HAVING may cross-join and repeat the aliases of the query around it;
        // the target of a join spelled like an alias in scope is read qualified with its
        // namespace (HqlNames, Combined/BenchmarkTrialDefectTest).
        {
            "a cross join in a subquery of HAVING under the outer query's aliases",
            "select p.CustomerId, sum(p.Amount) from Purchase p group by p.CustomerId having sum(p.Amount) > (select sum(p.Amount) * .005 from Purchase p cross join Customer c where c.CustomerId = p.CustomerId)",
            "having sum(purchase0_.Amount)>(select sum(purchase1_.Amount)*0.005 from Sales.Orders purchase1_ cross join Sales.Customers customer2_ where customer2_.CustomerId=purchase1_.CustomerId)"
        },
        {
            "a joined entity spelled like an outer alias, qualified, in a cross join",
            "select Customer.CustomerName from Customer Customer where Customer.CustomerId in (select p.CustomerId from Purchase p cross join HqlProbe.Customer c where c.CustomerId = p.CustomerId)",
            "(select purchase1_.CustomerId from Sales.Orders purchase1_ cross join Sales.Customers customer2_ where customer2_.CustomerId=purchase1_.CustomerId)"
        },
        {
            "a joined entity spelled like an outer alias, qualified, in an entity join",
            "select Customer.CustomerName from Customer Customer where Customer.CustomerId in (select p.CustomerId from Purchase p inner join HqlProbe.Customer c with c.CustomerId = p.CustomerId)",
            "inner join Sales.Customers customer2_ on  (customer2_.CustomerId=purchase1_.CustomerId)"
        },
        {
            "a joined entity spelled like an alias of its own query, qualified",
            "select Customer.CustomerId from Purchase Customer cross join HqlProbe.Customer c where c.CustomerId = Customer.CustomerId",
            "from Sales.Orders purchase0_ cross join Sales.Customers customer1_ where customer1_.CustomerId=purchase0_.CustomerId"
        },
        {
            "a joined entity spelled like its own alias",
            "select p.CustomerId from Purchase p cross join Customer Customer where Customer.CustomerId = p.CustomerId",
            "cross join Sales.Customers customer1_"
        },
        {
            "the root of a subquery spelled like an outer alias",
            "select Customer.CustomerName from Customer Customer where Customer.CustomerId in (select c.CustomerId from Customer c)",
            "in (select customer1_.CustomerId from Sales.Customers customer1_)"
        },
        // A range variable spelled like its entity, read inside a subquery over the same entity
        // (the SEDE query "users by type of first post"): correlated, with the class loadable
        // by name (TheRootOfASubqueryIsReadAsAnOuterAliasOnlyWhereTheClassDoesNotLoad).
        {
            "an outer range variable spelled like the entity of the subquery's root",
            "select Customer.CustomerName from Customer Customer where Customer.CustomerId = (select min(c.CustomerId) from Customer c where c.CustomerName = Customer.CustomerName)",
            "(select min(customer1_.CustomerId) from Sales.Customers customer1_ where customer1_.CustomerName=customer0_.CustomerName)"
        },
        {
            "a joined entity spelled like an outer alias in another case",
            "select customer.CustomerName from Customer customer where customer.CustomerId in (select p.CustomerId from Purchase p cross join Customer c where c.CustomerId = p.CustomerId)",
            "cross join Sales.Customers customer2_"
        },

        // The HQL spelling of TrimEnd (decision 169).
        { "a trailing trim as rtrim", "select trim(trailing from c.CustomerName) from Customer c", "select rtrim( customer0_.CustomerName ) as col_0_0_" },
        { "a trailing trim over a maximum", "select trim(trailing from max(c.CustomerName)) from Customer c", "select rtrim( max(customer0_.CustomerName) ) as col_0_0_" },
    };

    /// <summary>Why the HQL writer spells TrimEnd as trim(trailing from …): rtrim written directly has no type in the HQL parser (decision 169).</summary>
    [Fact]
    public void TheProviderRefusesRtrimWrittenDirectly()
    {
        Assert.ThrowsAny<Exception>(() => Sql("rtrim", "select rtrim(c.CustomerName) from Customer c"));
    }

    /// <summary>
    /// Why the HQL writer qualifies the target of a join spelled like an alias in scope
    /// (HqlNames): bare, NHibernate reads it as a path off the alias, in a cross join and in an
    /// entity join, in a subquery and in the query of the alias alike.
    /// </summary>
    public static TheoryData<string, string> ReadAsAPath => new()
    {
        { "cross join in a subquery", "select Customer.CustomerName from Customer Customer where Customer.CustomerId in (select p.CustomerId from Purchase p cross join Customer c where c.CustomerId = p.CustomerId)" },
        { "entity join in a subquery", "select Customer.CustomerName from Customer Customer where Customer.CustomerId in (select p.CustomerId from Purchase p inner join Customer c with c.CustomerId = p.CustomerId)" },
        { "cross join in the query of the alias", "select Customer.CustomerId from Purchase Customer cross join Customer c where c.CustomerId = Customer.CustomerId" },
        { "entity join in the query of the alias", "select Customer.CustomerId from Purchase Customer inner join Customer c with c.CustomerId = Customer.CustomerId" },
    };

    [Theory]
    [MemberData(nameof(ReadAsAPath))]
    public void TheProviderReadsAJoinedEntitySpelledLikeAnAliasAsAPath(string shape, string hql)
    {
        var failure = Assert.ThrowsAny<Exception>(() => Sql(shape, hql));

        Assert.Contains("Path expected for join!", failure.Message, StringComparison.Ordinal);
    }

    /// <summary>
    /// Why a query of the fourth level is compiled with the generated entities resolvable by
    /// name (NHibernateAcceptance.WithEntities), as a consumer's classes are: NHibernate 5.7.0
    /// resolves the class behind an entity name again when it compiles the query, and where the
    /// class does not load, the root of a subquery whose entity is spelled like an alias of the
    /// outer query is read as that alias - the subquery ranges over the outer row and is no
    /// longer correlated. With the class loadable it is the subquery's own range variable.
    /// </summary>
    [Theory]
    [InlineData(
        "select Customer.CustomerName from Customer Customer where Customer.CustomerId = (select min(c.CustomerId) from Customer c where c.CustomerName = Customer.CustomerName)",
        "(select min(customer0_.CustomerId) from Sales.Customers customer0_ where customer0_.CustomerName=customer0_.CustomerName)",
        "(select min(customer1_.CustomerId) from Sales.Customers customer1_ where customer1_.CustomerName=customer0_.CustomerName)")]
    [InlineData(
        "select Purchase.CustomerName from Customer Purchase where Purchase.CustomerId = (select min(p.CustomerId) from Purchase p where p.CustomerId = Purchase.CustomerId)",
        "(select min(customer0_.CustomerId) from Sales.Customers customer0_ where customer0_.CustomerId=customer0_.CustomerId)",
        "(select min(purchase1_.CustomerId) from Sales.Orders purchase1_ where purchase1_.CustomerId=customer0_.CustomerId)")]
    public void TheRootOfASubqueryIsReadAsAnOuterAliasOnlyWhereTheClassDoesNotLoad(string hql, string unloaded, string loaded)
    {
        var shape = string.Concat(hql.Where(char.IsLetter).Take(40));

        var (withoutClass, _) = NHibernateAcceptance.OpenSessionFactory(
            GeneratedEntityCompiler.CompileOrFail("NHibernateHqlUnloaded_" + shape, [Entities], GeneratedEntityCompiler.NHibernateConsumerReferences),
            [Mapping]);
        using (withoutClass)
        {
            Assert.Contains(unloaded, PlanSql(withoutClass, hql), StringComparison.Ordinal);
        }

        var (withClass, entities) = NHibernateAcceptance.OpenSessionFactory(
            GeneratedEntityCompiler.CompileOrFail("NHibernateHqlLoaded_" + shape, [Entities], GeneratedEntityCompiler.NHibernateConsumerReferences),
            [Mapping]);
        using (withClass)
        {
            Assert.Contains(loaded, NHibernateAcceptance.WithEntities(entities, () => PlanSql(withClass, hql)), StringComparison.Ordinal);
        }
    }

    private static string PlanSql(ISessionFactory factory, string hql)
        => string.Join(
            Environment.NewLine,
            ((ISessionFactoryImplementor)factory).QueryPlanCache
                .GetHQLQueryPlan(new StringQueryExpression(hql), false, new Dictionary<string, IFilter>())
                .Translators.Select(translator => translator.SQLString));

    [Theory]
    [MemberData(nameof(Translated))]
    public void TheProviderTranslates(string shape, string hql, string hallmark)
    {
        var sql = Sql(shape, hql);

        Assert.True(sql.Contains(hallmark, StringComparison.Ordinal), sql);
    }

    /// <summary>
    /// What avg hands over (decision 161): SQL's AVG, as the SQL shows - over a whole number the
    /// quotient cut off -, but as a Double whatever it averages; the conversions the HQL writer
    /// writes hand over SQL's type - cast into int and long, and into decimal, which NHibernate
    /// writes as DECIMAL(29,10).
    /// </summary>
    public static TheoryData<string, string, string, Type> Averaged => new()
    {
        { "avg over a whole number", "select avg(p.CustomerId) from Purchase p", "select avg(purchase0_.CustomerId) as col_0_0_", typeof(double) },
        { "avg over a decimal", "select avg(p.Amount) from Purchase p", "select avg(purchase0_.Amount) as col_0_0_", typeof(double) },
        { "avg cast into int", "select cast(avg(p.CustomerId) as int) from Purchase p", "select cast(avg(purchase0_.CustomerId) as INT) as col_0_0_", typeof(int) },
        { "avg cast into long", "select cast(avg(p.CustomerId) as long) from Purchase p", "select cast(avg(purchase0_.CustomerId) as BIGINT) as col_0_0_", typeof(long) },
        { "avg cast into decimal", "select cast(avg(p.Amount) as decimal) from Purchase p", "select cast(avg(purchase0_.Amount) as DECIMAL(29, 10)) as col_0_0_", typeof(decimal) },
        { "avg cast into decimal in a subquery", "select c.CustomerName from Customer c where c.CustomerId > (select cast(avg(p.Amount) as decimal) from Purchase p)", "(select cast(avg(purchase1_.Amount) as DECIMAL(29, 10)) from Sales.Orders purchase1_)", typeof(string) },
    };

    [Theory]
    [MemberData(nameof(Averaged))]
    public void AvgHandsOverItsType(string shape, string hql, string hallmark, Type handedOver)
    {
        var compiled = GeneratedEntityCompiler.CompileOrFail(
            "NHibernateHqlProvider_" + string.Concat(shape.Where(char.IsLetterOrDigit)),
            [Entities],
            GeneratedEntityCompiler.NHibernateConsumerReferences);

        Assert.Contains(hallmark, NHibernateQueryAcceptance.Sql(compiled, [Mapping], hql));
        Assert.Equal([handedOver], NHibernateQueryAcceptance.ReturnTypes(compiled, [Mapping], hql));
    }

    private const string LineEntities = """
        namespace HqlArithmetic;

        public class Line
        {
            public virtual int LineId { get; set; }
            public virtual int Quantity { get; set; }
            public virtual long Big { get; set; }
            public virtual decimal Price { get; set; }
            public virtual decimal Typed { get; set; }
            public virtual decimal Scaled { get; set; }
            public virtual decimal Plain { get; set; }
            public virtual double Ratio { get; set; }
        }
        """;

    private const string LineMapping = """
        <?xml version="1.0" encoding="utf-8" ?>
        <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="HqlArithmetic">
          <class name="Line" table="Lines">
            <id name="LineId" type="Int32"><generator class="identity" /></id>
            <property name="Quantity" type="Int32" />
            <property name="Big" type="Int64" />
            <property name="Price" type="Decimal" precision="18" scale="4" />
            <property name="Typed" type="Decimal(18,2)" />
            <property name="Scaled"><column name="Scaled" precision="18" scale="4" /></property>
            <property name="Plain" type="Decimal" />
            <property name="Ratio" type="Double" />
          </class>
        </hibernate-mapping>
        """;

    /// <summary>
    /// The type a projected arithmetic value is handed over as (decision 221): over a decimal
    /// whose mapping states a precision or a scale - by attributes, by the type's parameters or
    /// on the nested column - and a whole number the provider types the operation as the whole
    /// number, division too, and the type carries through further arithmetic with whole
    /// numbers, abs, round, coalesce, case, sum (as Int64), max and min; a decimal without
    /// them, two decimals of stated precision, a parameter or a double keep the value, avg is a
    /// Double, and the SQL is the plain operation in every case - the server computes the
    /// decimal. <see cref="TheProviderRoundsADecimalItHandsOverAsAWholeNumberHalfToEven"/> says
    /// what becomes of it on the client.
    /// </summary>
    public static TheoryData<string, Type> Arithmetic => new()
    {
        { "l.Price", typeof(decimal) },
        { "l.Quantity * l.Price", typeof(int) },
        { "l.Price * l.Quantity", typeof(int) },
        { "l.Price / 4", typeof(int) },
        { "l.Price + 1", typeof(int) },
        { "l.Quantity / l.Price", typeof(int) },
        { "l.Big * l.Price", typeof(long) },
        { "l.Typed * l.Quantity", typeof(int) },
        { "l.Scaled * l.Quantity", typeof(int) },
        { "l.Quantity * l.Price + l.Quantity", typeof(int) },
        { "abs(l.Quantity * l.Price)", typeof(int) },
        { "coalesce(l.Quantity * l.Price, 0)", typeof(int) },
        { "case when l.Quantity > 1 then l.Quantity * l.Price else 0 end", typeof(int) },
        { "sum(l.Quantity * l.Price)", typeof(long) },
        { "max(l.Quantity * l.Price)", typeof(int) },
        { "sum(l.Quantity * l.Price) / 2", typeof(long) },
        { "avg(l.Quantity * l.Price)", typeof(double) },
        { "l.Quantity * l.Plain", typeof(decimal) },
        { "l.Quantity * l.Price + l.Plain", typeof(decimal) },
        { "l.Price * l.Price", typeof(decimal) },
        { "l.Price * :p", typeof(decimal) },
        { "l.Price * 2.5", typeof(double) },
        { "l.Price * l.Ratio", typeof(double) },
        { "sum(l.Price)", typeof(decimal) },
        { "case when l.Quantity > 1 then l.Price else 0 end", typeof(decimal) },
        { "cast(l.Quantity * l.Price as decimal)", typeof(decimal) },

        // A decimal literal makes a Double of whatever it stands in, an average over it and a
        // round over it included, where SQL Server computes a decimal; converted into decimal
        // the value is handed over as one (decision 256).
        { "l.Quantity + 0.0", typeof(double) },
        { "l.Price + 1.5", typeof(double) },
        { "avg(l.Quantity + 0.0)", typeof(double) },
        { "cast(avg(l.Quantity + 0.0) as decimal)", typeof(decimal) },
        { "sum(l.Quantity) * 1.0 / count(l.LineId)", typeof(double) },
        { "cast(sum(l.Quantity) * 1.0 / count(l.LineId) as decimal)", typeof(decimal) },
        { "round(l.Quantity * 1.0 / l.LineId * 100.0, 1)", typeof(double) },
        { "cast(round(l.Quantity * 1.0 / l.LineId * 100.0, 1) as decimal)", typeof(decimal) },
        { "round(l.Price, 1)", typeof(decimal) },
        { "abs(l.Price)", typeof(decimal) },
        { "sum(l.Price * l.Plain)", typeof(decimal) },
    };

    /// <summary>
    /// HQL converts into decimal under the name of the type alone, which NHibernate 5.7.0 writes
    /// as DECIMAL(29,10) (<see cref="AvgHandsOverItsType"/>); a precision and a scale after the
    /// name are a syntax error, so no conversion states the size SQL Server computes (decision 256).
    /// </summary>
    [Theory]
    [InlineData("select cast(l.Price as Decimal(38,6)) from Line l")]
    [InlineData("select cast(l.Price as decimal(38, 6)) from Line l")]
    public void TheProviderRefusesAConversionIntoADecimalOfAStatedSize(string hql)
    {
        var compiled = GeneratedEntityCompiler.CompileOrFail(
            "NHibernateHqlArithmetic",
            [LineEntities],
            GeneratedEntityCompiler.NHibernateConsumerReferences);

        Assert.ThrowsAny<Exception>(() => NHibernateQueryAcceptance.Sql(compiled, [LineMapping], hql));
    }

    /// <summary>
    /// A parameter is bound as the type the provider gives the value it is compared with: as a
    /// whole number against arithmetic of a decimal of stated precision and a whole number, as a
    /// Double against arithmetic over a decimal literal, as a decimal against the conversion into
    /// one - why the HQL writer converts the side compared with a parameter (decision 256).
    /// </summary>
    [Theory]
    [InlineData("select l.LineId from Line l where l.Quantity * l.Price > :p", typeof(int))]
    [InlineData("select l.LineId from Line l where :p < l.Quantity * l.Price", typeof(int))]
    [InlineData("select l.LineId from Line l where l.Quantity * 1.0 > :p", typeof(double))]
    [InlineData("select l.LineId from Line l where cast(l.Quantity * l.Price as decimal) > :p", typeof(decimal))]
    [InlineData("select l.LineId from Line l where cast(l.Quantity * 1.0 as decimal) > :p", typeof(decimal))]
    public void AParameterIsBoundAsTheValueItIsComparedWith(string hql, Type bound)
    {
        var compiled = GeneratedEntityCompiler.CompileOrFail(
            "NHibernateHqlArithmetic",
            [LineEntities],
            GeneratedEntityCompiler.NHibernateConsumerReferences);

        Assert.Equal(bound, NHibernateQueryAcceptance.ParameterType(compiled, [LineMapping], hql, "p"));
    }

    [Theory]
    [MemberData(nameof(Arithmetic))]
    public void TheProviderTypesArithmetic(string select, Type handedOver)
    {
        var compiled = GeneratedEntityCompiler.CompileOrFail(
            "NHibernateHqlArithmetic",
            [LineEntities],
            GeneratedEntityCompiler.NHibernateConsumerReferences);
        var hql = $"select {select} from Line l";

        Assert.Equal([handedOver], NHibernateQueryAcceptance.ReturnTypes(compiled, [LineMapping], hql));
    }

    /// <summary>
    /// A whole number the provider hands a decimal over as is the decimal the database computed,
    /// converted on the client by rounding half to even - neither the truncation of SQL's CAST
    /// nor the rounding away from zero of SQL's ROUND (decision 221).
    /// </summary>
    [Theory]
    [InlineData(112.5, 112)]
    [InlineData(62.5, 62)]
    [InlineData(63.5, 64)]
    [InlineData(3.875, 4)]
    [InlineData(-62.5, -62)]
    public void TheProviderRoundsADecimalItHandsOverAsAWholeNumberHalfToEven(double computed, int handedOver)
    {
        using var table = new System.Data.DataTable();
        table.Columns.Add("v", typeof(decimal));
        table.Rows.Add((decimal)computed);
        using var reader = table.CreateDataReader();
        reader.Read();

        Assert.Equal(handedOver, global::NHibernate.NHibernateUtil.Int32.Get(reader, 0, null!));
        Assert.Equal((long)handedOver, global::NHibernate.NHibernateUtil.Int64.Get(reader, 0, null!));
    }

    /// <summary>
    /// size() of a collection is the count of the rows the collection holds (decision 243):
    /// the provider writes it as a correlated scalar subquery over the table of the elements,
    /// joined by the key of the collection - what the HQL reader reads it as.
    /// </summary>
    [Fact]
    public void SizeOfACollectionIsTheCorrelatedCountOfItsRows()
    {
        const string entities = """
            using System.Collections.Generic;

            namespace HqlSize;

            public class Owner
            {
                public virtual int Id { get; set; }
                public virtual IList<Item> Items { get; set; }
            }

            public class Item
            {
                public virtual int Id { get; set; }
                public virtual int OwnerId { get; set; }
            }
            """;
        const string mapping = """
            <?xml version="1.0" encoding="utf-8" ?>
            <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="HqlSize">
              <class name="Owner" table="Owners">
                <id name="Id" type="Int32"><generator class="assigned" /></id>
                <bag name="Items" inverse="true">
                  <key column="OwnerId" />
                  <one-to-many class="Item" />
                </bag>
              </class>
              <class name="Item" table="Items">
                <id name="Id" type="Int32"><generator class="assigned" /></id>
                <property name="OwnerId" type="Int32" />
              </class>
            </hibernate-mapping>
            """;
        var compiled = GeneratedEntityCompiler.CompileOrFail("NHibernateHqlSize", [entities], GeneratedEntityCompiler.NHibernateConsumerReferences);

        Assert.Contains("where (select count(items1_.OwnerId) from Items items1_ where owner0_.Id=items1_.OwnerId)<2", NHibernateQueryAcceptance.Sql(compiled, [mapping], "select o.Id from Owner o where size(o.Items) < 2"));
    }

    /// <summary>
    /// YesNo converts the value between the column and the object (decision 223): the provider
    /// compares the column with the stored character, 'Y' for true, and hands the column over as
    /// a Boolean - what a query over the property works with is neither the column's value nor
    /// what the representation would say of it.
    /// </summary>
    [Fact]
    public void YesNoComparesTheStoredCharacterAndHandsOverABoolean()
    {
        const string entities = """
            namespace HqlYesNo;

            public class Flagged
            {
                public virtual int Id { get; set; }
                public virtual bool IsActive { get; set; }
            }
            """;
        const string mapping = """
            <?xml version="1.0" encoding="utf-8" ?>
            <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="HqlYesNo">
              <class name="Flagged" table="Flags">
                <id name="Id" type="Int32"><generator class="assigned" /></id>
                <property name="IsActive" type="YesNo" />
              </class>
            </hibernate-mapping>
            """;
        var compiled = GeneratedEntityCompiler.CompileOrFail("NHibernateHqlYesNo", [entities], GeneratedEntityCompiler.NHibernateConsumerReferences);

        Assert.Contains("where flagged0_.IsActive='Y'", NHibernateQueryAcceptance.Sql(compiled, [mapping], "select f.Id from Flagged f where f.IsActive = true"));
        Assert.Equal([typeof(bool)], NHibernateQueryAcceptance.ReturnTypes(compiled, [mapping], "select f.IsActive from Flagged f"));
    }

    /// <summary>
    /// A Boolean property compared with a whole number - the form T-SQL gives the test of a BIT
    /// column, which the HQL visitor writes as the source wrote it: the provider reads it and
    /// compares the column with the number, where Hibernate refuses a Boolean beside an Integer
    /// (BooleanComparedWithANumberClaimsTest of the Java suite). The truth value is read too.
    /// </summary>
    [Fact]
    public void ABooleanComparedWithANumberIsRead()
    {
        const string entities = """
            namespace HqlBit;

            public class Flagged
            {
                public virtual int Id { get; set; }
                public virtual bool IsActive { get; set; }
            }
            """;
        const string mapping = """
            <?xml version="1.0" encoding="utf-8" ?>
            <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="HqlBit">
              <class name="Flagged" table="Flags">
                <id name="Id" type="Int32"><generator class="assigned" /></id>
                <property name="IsActive" type="Boolean" />
              </class>
            </hibernate-mapping>
            """;
        var compiled = GeneratedEntityCompiler.CompileOrFail("NHibernateHqlBit", [entities], GeneratedEntityCompiler.NHibernateConsumerReferences);

        Assert.Contains("where flagged0_.IsActive=1", NHibernateQueryAcceptance.Sql(compiled, [mapping], "select f.Id from Flagged f where f.IsActive = 1"));
        Assert.Contains("where flagged0_.IsActive=0", NHibernateQueryAcceptance.Sql(compiled, [mapping], "select f.Id from Flagged f where f.IsActive = 0"));
        Assert.Contains("where flagged0_.IsActive=1", NHibernateQueryAcceptance.Sql(compiled, [mapping], "select f.Id from Flagged f where f.IsActive = true"));
    }

    /// <summary>
    /// AnsiString and String hand a text value over as the reader returns it (decision 224): a
    /// value SQL Server pads to the width of a CHAR column stays padded, whatever variable text
    /// type the mapping binds the column as - only EclipseLink of the six trims it (decision 169).
    /// </summary>
    [Fact]
    public void AVariableTextTypeHandsThePaddingOver()
    {
        using var table = new System.Data.DataTable();
        table.Columns.Add("v", typeof(string));
        table.Rows.Add("EUR  ");
        using var reader = table.CreateDataReader();
        reader.Read();

        Assert.Equal("EUR  ", global::NHibernate.NHibernateUtil.AnsiString.Get(reader, 0, null!));
        Assert.Equal("EUR  ", global::NHibernate.NHibernateUtil.String.Get(reader, 0, null!));
    }

    /// <summary>
    /// What HQL makes of a number with a fraction (decision 265): into the SQL it goes as it
    /// stands, so the server reads a decimal; only the conversion into a double is a float
    /// there.
    /// </summary>
    [Theory]
    [InlineData("bare", "1.5", "*1.5 as")]
    [InlineData("suffixD", "1.5d", "*1.5 as")]
    [InlineData("suffixF", "1.5f", "*1.5 as")]
    [InlineData("castInto", "cast(1.5 as double)", "*cast(1.5 as FLOAT(53)) as")]
    [InlineData("castWhole", "cast(2 as double)", "*cast(2 as FLOAT(53)) as")]
    public void ANumberWithAFractionIsADecimalUnlessConverted(string shape, string number, string hallmark)
    {
        var sql = Sql("Fraction" + shape, $"select p.CustomerId * {number} from Purchase p");

        Assert.True(sql.Contains(hallmark, StringComparison.Ordinal), sql);
    }

    [Fact]
    public void TheProviderReadsNoExponent()
        => Assert.ThrowsAny<Exception>(() => Sql("Exponent", "select p.CustomerId * 1.5E0 from Purchase p"));

    private static string Sql(string shape, string hql)
    {
        var compiled = GeneratedEntityCompiler.CompileOrFail(
            "NHibernateHqlProvider_" + string.Concat(shape.Where(char.IsLetterOrDigit)),
            [Entities],
            GeneratedEntityCompiler.NHibernateConsumerReferences);

        return NHibernateQueryAcceptance.Sql(compiled, [Mapping], hql);
    }
}
