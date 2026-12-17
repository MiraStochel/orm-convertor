using System.Reflection;
using System.Xml.Linq;
using NHibernate.Cfg;
using NHibernate.Dialect;
using NHibernate.Driver;

namespace Tests.Verification;

/// <summary>
/// Third verification level of decision 016: NHibernate itself accepts the generated
/// mapping together with the generated class. Building the session factory over a
/// configuration with nothing but a dialect makes NHibernate bind every mapping to the
/// persistent class before any connection is attempted - a mapping naming a property the
/// class does not have, a composite-id class without Equals/GetHashCode, a key part
/// without a type all fail here, which is the class of errors decision 006 named and no
/// shape assertion can catch. The fourth level runs through here as well: a test that
/// stores and loads rows takes the same factory over <see cref="UseSessionFactory"/> and
/// supplies the session its own connection.
/// </summary>
internal static class NHibernateAcceptance
{
    /// <summary>
    /// Serializes every acceptance that installs an <c>AssemblyResolve</c> handler. The
    /// event is process-global and matched by assembly name alone, so two handlers live at
    /// once would each be offered the other's resolutions; with the test collections running
    /// in parallel by default (xunit.runner.json states no otherwise), nothing but this keeps
    /// two of them apart. Held by the HQL acceptance as well, which installs the same handler.
    /// A convention that every test compiles under its own assembly name would be a rule held
    /// by hand - and a rule held by hand is exactly the scheduling-dependent outcome S2 rules
    /// out.
    /// </summary>
    internal static readonly Lock AssemblyResolveGate = new();

    /// <summary>
    /// Builds (and disposes) a session factory from the compiled generated entities and the
    /// generated mapping documents. Throws whatever NHibernate throws when it refuses them.
    /// </summary>
    public static void BuildSessionFactory(byte[] compiledEntities, IEnumerable<string> mappingXmls)
        => UseSessionFactory(compiledEntities, mappingXmls, (_, _) => { });

    /// <summary>
    /// Builds the session factory the same way and hands it to the caller together with the
    /// loaded entity assembly, for the fourth verification level: opening a session and
    /// storing rows needs the factory alive, and creating key instances needs the entity
    /// types. The callback runs under the same resolve handler and gate as the build - the
    /// factory resolves nothing new at runtime, but a second acceptance starting meanwhile
    /// would install a second handler, and the gate exists to rule exactly that out.
    /// </summary>
    public static void UseSessionFactory(
        byte[] compiledEntities,
        IEnumerable<string> mappingXmls,
        Action<global::NHibernate.ISessionFactory, Assembly> use)
    {
        var entities = Assembly.Load(compiledEntities);

        using var gate = AssemblyResolveGate.EnterScope();
        using var resolve = new GeneratedEntitiesResolver(entities);
        using var sessionFactory = Configure(mappingXmls, entities).BuildSessionFactory();

        use(sessionFactory, entities);
    }

    /// <summary>
    /// Builds the session factory the same way and hands it out for as long as the caller
    /// keeps it, for a run that executes one generated query many times over (decision 117).
    /// The resolve handler and the gate are held while the factory is built, when NHibernate
    /// resolves the classes the mapping names; a query the factory compiles later resolves
    /// names again, so whoever compiles or runs one holds them through
    /// <see cref="WithEntities{T}"/>. The caller disposes the factory.
    /// </summary>
    public static (global::NHibernate.ISessionFactory Factory, Assembly Entities) OpenSessionFactory(
        byte[] compiledEntities,
        IEnumerable<string> mappingXmls)
    {
        var entities = Assembly.Load(compiledEntities);

        using var gate = AssemblyResolveGate.EnterScope();
        using var resolve = new GeneratedEntitiesResolver(entities);

        return (Configure(mappingXmls, entities).BuildSessionFactory(), entities);
    }

    /// <summary>
    /// Runs the callback with the generated entities resolvable by name, as they are in a
    /// consumer's application, whose assembly the runtime loads by name. NHibernate 5.7.0
    /// resolves the class behind an entity name again when it compiles an HQL query: where the
    /// class does not load, the root of a subquery whose entity is spelled like an alias of an
    /// outer query is read as that alias, and the subquery comes out uncorrelated
    /// (<c>NHibernate/NHibernateHqlProviderTest</c>). So a query of a factory from
    /// <see cref="OpenSessionFactory"/> is compiled and run inside this, under the same gate.
    /// </summary>
    public static T WithEntities<T>(Assembly entities, Func<T> use)
    {
        using var gate = AssemblyResolveGate.EnterScope();
        using var resolve = new GeneratedEntitiesResolver(entities);

        return use();
    }

    /// <summary>
    /// Builds the session factory the same way and hands the caller the configuration it was
    /// built from - by then every mapping is bound to its class, so the configuration answers
    /// what NHibernate made of the mapping (the unique keys of a table, the multiplicity of an
    /// association) rather than only whether it accepts it.
    /// </summary>
    public static void UseConfiguration(byte[] compiledEntities, IEnumerable<string> mappingXmls, Action<Configuration> use)
    {
        var entities = Assembly.Load(compiledEntities);

        using var gate = AssemblyResolveGate.EnterScope();
        using var resolve = new GeneratedEntitiesResolver(entities);

        var configuration = Configure(mappingXmls, entities);
        using var sessionFactory = configuration.BuildSessionFactory();

        use(configuration);
    }

    private static Configuration Configure(IEnumerable<string> mappingXmls, Assembly entities)
    {
        var configuration = new Configuration();
        configuration.SetProperty(global::NHibernate.Cfg.Environment.Dialect, typeof(MsSql2012Dialect).AssemblyQualifiedName);

        // The dialect's default driver reflects over System.Data.SqlClient, which this
        // solution deliberately does not carry; the driver of Microsoft.Data.SqlClient
        // is stated instead. No connection is configured - none is attempted.
        configuration.SetProperty(global::NHibernate.Cfg.Environment.ConnectionDriver, typeof(MicrosoftDataSqlClientDriver).AssemblyQualifiedName);

        // By default the factory build would open a connection just to read the
        // dialect's reserved words; that is the only step of it needing a database,
        // so it is switched off rather than supplied with one.
        configuration.SetProperty(global::NHibernate.Cfg.Environment.Hbm2ddlKeyWords, "none");

        foreach (var mappingXml in mappingXmls)
        {
            configuration.AddXmlString(QualifyAssembly(mappingXml, entities.GetName().Name!));
        }

        return configuration;
    }

    /// <summary>
    /// NHibernate resolves class names through Assembly.Load, which cannot see an assembly
    /// loaded from a byte image; the handler hands it ours and nothing else. The event is
    /// process-global and matched by name alone, so two handlers live at once could answer
    /// each other's resolutions with the wrong assembly - the gate, held by every caller
    /// around this, not a naming convention, is what keeps only one of them installed.
    /// </summary>
    private sealed class GeneratedEntitiesResolver : IDisposable
    {
        private readonly ResolveEventHandler handler;

        public GeneratedEntitiesResolver(Assembly entities)
        {
            var assemblyName = entities.GetName().Name!;
            handler = (_, args) => new AssemblyName(args.Name).Name == assemblyName ? entities : null;
            AppDomain.CurrentDomain.AssemblyResolve += handler;
        }

        public void Dispose() => AppDomain.CurrentDomain.AssemblyResolve -= handler;
    }

    /// <summary>
    /// Which assembly the entity ends up in is a fact of the consumer project, not of the
    /// conversion, so the artifact cannot carry it and the consumer supplies it - in a real
    /// project by the assembly attribute matching the project name, here by naming the
    /// assembly the sources were compiled into.
    ///
    /// This used to add the attribute only when the mapping did not already qualify the
    /// class itself, which sounded like deference and was in fact a workaround: the builder
    /// invented an assembly name from the namespace, and the verification tests confirmed
    /// the invention by compiling under exactly that name. Since decision 028 the builder
    /// qualifies nothing, so this always applies and the level is judging the artifact
    /// rather than itself. A name the document carries is replaced too (decision 207): the
    /// assembly name is the consumer's, and a mapping that names another assembly names one
    /// no consumer has - the row of a foreign artifact says when that happened.
    /// </summary>
    internal static string QualifyAssembly(string mappingXml, string assemblyName)
    {
        var document = XDocument.Parse(mappingXml);
        document.Root!.SetAttributeValue("assembly", assemblyName);
        return document.ToString();
    }

    /// <summary>Whether the root of the mapping document names an assembly, which <see cref="QualifyAssembly"/> replaces; false for a document that is not XML, which the first level refuses.</summary>
    internal static bool NamesAnAssembly(string mappingXml)
    {
        try
        {
            return XDocument.Parse(mappingXml).Root?.Attribute("assembly") is not null;
        }
        catch (System.Xml.XmlException)
        {
            return false;
        }
    }
}
