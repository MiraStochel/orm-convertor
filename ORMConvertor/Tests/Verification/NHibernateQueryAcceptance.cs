using System.Reflection;
using NHibernate;
using NHibernate.Cfg;
using NHibernate.Dialect;
using NHibernate.Driver;
using NHibernate.Engine;
using NHibernate.Hql;

namespace Tests.Verification;

/// <summary>
/// Third verification level for an HQL query (decision 027): NHibernate compiles the query
/// against the mapped model. Creating a query builds its plan, which parses the HQL and
/// resolves every entity and property name against the mapping — so this is rule Q13 checked
/// by the target framework itself, and a stronger verdict than the EF Core side gives.
///
/// No connection is opened. NHibernate acquires an ADO connection lazily, and nothing here
/// executes the query.
/// </summary>
internal static class NHibernateQueryAcceptance
{
    /// <summary>
    /// Compiles the HQL against the generated mapping. Throws whatever NHibernate throws when
    /// it refuses it — a syntax error and an unmapped property both surface as
    /// <c>QuerySyntaxException</c>.
    /// </summary>
    public static void CompileQuery(byte[] compiledEntities, IEnumerable<string> mappingXmls, string hql)
        => Sql(compiledEntities, mappingXmls, hql);

    /// <summary>
    /// Compiles the HQL as <see cref="CompileQuery"/> does and returns the SQL NHibernate
    /// writes for it - still without a connection: the plan of a compiled query holds its
    /// SQL. What the target makes of a path is visible only there, a join a path costs
    /// included.
    /// </summary>
    public static string Sql(byte[] compiledEntities, IEnumerable<string> mappingXmls, string hql)
        => Plan(compiledEntities, mappingXmls, hql).Sql;

    /// <summary>
    /// The types of the values the query hands over, from the same plan and still without a
    /// connection: what a select of an average returns is NHibernate's type, not the
    /// database's (decision 161).
    /// </summary>
    public static IReadOnlyList<Type> ReturnTypes(byte[] compiledEntities, IEnumerable<string> mappingXmls, string hql)
        => Plan(compiledEntities, mappingXmls, hql).ReturnTypes;

    /// <summary>
    /// The type the provider expects a named parameter of the query in, from the same plan and
    /// still without a connection: <c>SetParameter</c> without a type binds the value as this
    /// type, which NHibernate takes from the value the parameter is compared with (decision 256).
    /// </summary>
    public static Type? ParameterType(byte[] compiledEntities, IEnumerable<string> mappingXmls, string hql, string name)
        => Plan(compiledEntities, mappingXmls, hql).ParameterTypes.GetValueOrDefault(name);

    /// <summary>
    /// Compiles every HQL text of a project as <see cref="CompileQuery"/> compiles one, against
    /// one session factory: the entities are loaded and the factory built once, not once per
    /// query. Per query, a project of n queries over n entities loaded n copies of the entities,
    /// which no load context gives back, and built n factories - memory quadratic in its size,
    /// past the 6 GiB of the suite's container at 800 entities. Throws on the first query
    /// NHibernate refuses, naming it.
    /// </summary>
    public static void CompileQueries(byte[] compiledEntities, IEnumerable<string> mappingXmls, IEnumerable<(string Name, string Hql)> queries)
        => WithSessionFactory(compiledEntities, mappingXmls, sessionFactory =>
        {
            using var session = sessionFactory.OpenSession();
            foreach (var (name, hql) in queries)
            {
                try
                {
                    session.CreateQuery(hql);
                }
                catch (Exception exception)
                {
                    var innermost = exception;
                    while (innermost is TargetInvocationException { InnerException: { } inner })
                    {
                        innermost = inner;
                    }

                    throw new InvalidOperationException($"{name}: {innermost.Message}", exception);
                }
            }

            return 0;
        });

    private static (string Sql, IReadOnlyList<Type> ReturnTypes, IReadOnlyDictionary<string, Type?> ParameterTypes) Plan(byte[] compiledEntities, IEnumerable<string> mappingXmls, string hql)
        => WithSessionFactory(compiledEntities, mappingXmls, sessionFactory =>
        {
            using var session = sessionFactory.OpenSession();

            // Creating the query is what compiles it; nothing is executed.
            session.CreateQuery(hql);

            var plan = ((ISessionFactoryImplementor)sessionFactory).QueryPlanCache
                .GetHQLQueryPlan(new StringQueryExpression(hql), false, new Dictionary<string, IFilter>());
            return (
                string.Join(System.Environment.NewLine, plan.Translators.Select(translator => translator.SQLString)),
                (IReadOnlyList<Type>)(plan.ReturnMetadata?.ReturnTypes.Select(type => type.ReturnedClass).ToList() ?? []),
                (IReadOnlyDictionary<string, Type?>)plan.ParameterMetadata.NamedParameterNames.ToDictionary(
                    name => name,
                    name => plan.ParameterMetadata.GetNamedParameterExpectedType(name)?.ReturnedClass));
        });

    /// <summary>A session factory over the generated mapping, with the generated entities resolvable while it is used.</summary>
    private static T WithSessionFactory<T>(byte[] compiledEntities, IEnumerable<string> mappingXmls, Func<ISessionFactory, T> use)
    {
        var entities = Assembly.Load(compiledEntities);
        var assemblyName = entities.GetName().Name!;

        ResolveEventHandler resolveGeneratedEntities = (_, args) =>
            new AssemblyName(args.Name).Name == assemblyName ? entities : null;

        // The same process-global handler as the entity acceptance, so the same gate.
        using var gate = NHibernateAcceptance.AssemblyResolveGate.EnterScope();

        AppDomain.CurrentDomain.AssemblyResolve += resolveGeneratedEntities;
        try
        {
            var configuration = new Configuration();
            configuration.SetProperty(global::NHibernate.Cfg.Environment.Dialect, typeof(MsSql2012Dialect).AssemblyQualifiedName);
            configuration.SetProperty(global::NHibernate.Cfg.Environment.ConnectionDriver, typeof(MicrosoftDataSqlClientDriver).AssemblyQualifiedName);
            configuration.SetProperty(global::NHibernate.Cfg.Environment.Hbm2ddlKeyWords, "none");

            foreach (var mappingXml in mappingXmls)
            {
                configuration.AddXmlString(QualifyAssembly(mappingXml, assemblyName));
            }

            using var sessionFactory = configuration.BuildSessionFactory();
            return use(sessionFactory);
        }
        finally
        {
            AppDomain.CurrentDomain.AssemblyResolve -= resolveGeneratedEntities;
        }
    }

    /// <summary>The consumer's assembly name on the root of the mapping, whatever the document carried (decisions 028, 207); the entity acceptance's rule.</summary>
    private static string QualifyAssembly(string mappingXml, string assemblyName)
        => NHibernateAcceptance.QualifyAssembly(mappingXml, assemblyName);
}
