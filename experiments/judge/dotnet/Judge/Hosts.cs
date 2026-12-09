using System.Collections;
using System.Diagnostics;
using System.Reflection;
using System.Xml.Linq;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NHibernate;
using NHibernate.Cfg;
using NHibernate.Dialect;
using NHibernate.Driver;
using NHibernate.SqlCommand;
using NHEnvironment = NHibernate.Cfg.Environment;

namespace Experiments.Judge;

/// <summary>What one call of a query method returned: the rows read by the fields, the SQL it sent, notes.</summary>
internal sealed class Executed
{
    public List<object?[]> Rows { get; init; } = [];

    public int Count { get; init; }

    public string? Problem { get; init; }

    public string? Sql { get; init; }

    public List<string> Notes { get; init; } = [];
}

/// <summary>The framework's handle around a call of a query method: a connection, a context, a session.</summary>
internal abstract class Host : IDisposable
{
    /// <summary>The type the first parameter of a query method of this target accepts.</summary>
    public abstract Type Handle { get; }

    public bool TakesHandle(MethodInfo method)
        => method.GetParameters() is [var first, ..] && first.ParameterType.IsAssignableFrom(Handle);

    public abstract Executed Execute(MethodInfo method, object?[] arguments, IReadOnlyList<string> fields);

    public virtual void Dispose()
    {
    }

    protected static object? Invoke(MethodInfo method, object handle, object?[] arguments, List<string> notes)
    {
        object? returned;
        try
        {
            returned = method.Invoke(null, [handle, .. arguments]);
        }
        catch (TargetInvocationException exception) when (exception.InnerException is not null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(exception.InnerException).Throw();
            throw;
        }

        if (returned is Task task)
        {
            notes.Add("the method is asynchronous; its task was awaited");
            task.GetAwaiter().GetResult();
            returned = task.GetType().GetProperty("Result")?.GetValue(task);
        }

        return returned;
    }

    protected static IEnumerable Sequence(object? returned, List<string> notes)
    {
        if (returned is null)
        {
            throw new InvalidOperationException("the method returned null");
        }

        if (returned is IEnumerable sequence and not string)
        {
            return sequence;
        }

        notes.Add($"the method returned a single {returned.GetType().Name}, read as one row");
        return new[] { returned };
    }

    protected static Executed Read(IEnumerable sequence, IReadOnlyList<string> fields, string? sql, List<string> notes)
    {
        var (rows, count, problem) = Values.ReadRows(sequence, fields);
        return new Executed { Rows = rows, Count = count, Problem = problem, Sql = sql, Notes = notes };
    }
}

/// <summary>Dapper: the method takes an open connection. The SQL is taken from SqlClient's diagnostic events.</summary>
internal sealed class DapperHost(string connectionString) : Host
{
    public override Type Handle => typeof(SqlConnection);

    public override Executed Execute(MethodInfo method, object?[] arguments, IReadOnlyList<string> fields)
    {
        var notes = new List<string>();
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        using var capture = SqlCapture.Begin();
        var sequence = Sequence(Invoke(method, connection, arguments, notes), notes);
        var executed = Read(sequence, fields, null, notes);
        return new Executed { Rows = executed.Rows, Count = executed.Count, Problem = executed.Problem, Notes = notes, Sql = capture.Text };
    }
}

/// <summary>
/// EF Core: a context whose model registers every public, non-abstract, non-static class of the
/// files of role CSharpEntity, over the SQL Server provider. The model is built (and validated)
/// once in the constructor; every query gets a context of its own.
/// </summary>
internal sealed class EfHost : Host
{
    private readonly DbContextOptions<RunContext> options;
    private readonly IReadOnlyList<Type> entityTypes;

    public EfHost(IReadOnlyList<Type> entityTypes, string connectionString, int timeoutSeconds)
    {
        this.entityTypes = entityTypes;
        options = new DbContextOptionsBuilder<RunContext>()
            .UseSqlServer(connectionString, sql => sql.CommandTimeout(timeoutSeconds))
            .Options;

        using var probe = new RunContext(options, entityTypes);
        _ = probe.Model;
    }

    public override Type Handle => typeof(RunContext);

    public IEnumerable<string> EntityNames => entityTypes.Select(type => type.FullName ?? type.Name);

    public override Executed Execute(MethodInfo method, object?[] arguments, IReadOnlyList<string> fields)
    {
        var notes = new List<string>();
        using var context = new RunContext(options, entityTypes);
        using var capture = SqlCapture.Begin();
        var returned = Invoke(method, context, arguments, notes);

        string? sql = null;
        if (returned is IQueryable queryable)
        {
            try
            {
                sql = queryable.ToQueryString();
            }
            catch (Exception exception)
            {
                notes.Add("ToQueryString() threw: " + exception.Message.Split('\n')[0]);
            }
        }
        else if (returned is not null)
        {
            notes.Add($"the method returned {returned.GetType().Name}, not an IQueryable");
        }

        var executed = Read(Sequence(returned, notes), fields, null, notes);
        return new Executed { Rows = executed.Rows, Count = executed.Count, Problem = executed.Problem, Notes = notes, Sql = sql ?? capture.Text };
    }

    internal sealed class RunContext(DbContextOptions<RunContext> options, IReadOnlyList<Type> types) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            foreach (var type in types)
            {
                modelBuilder.Entity(type);
            }
        }
    }
}

/// <summary>
/// NHibernate: a session factory over the hbm.xml files of the reply, the root's assembly set to
/// the compiled assembly's name (replacing any the reply wrote), MsSql2012 dialect, the driver of
/// Microsoft.Data.SqlClient. The SQL is recorded by an interceptor.
/// </summary>
internal sealed class NhHost : Host
{
    private readonly ISessionFactory factory;

    public NhHost(Assembly assembly, IReadOnlyList<(string Name, string Content)> mappings, string connectionString, int timeoutSeconds, List<string> notes)
    {
        var assemblyName = assembly.GetName().Name!;
        AppDomain.CurrentDomain.AssemblyResolve += (_, args) => new AssemblyName(args.Name).Name == assemblyName ? assembly : null;

        var configuration = new Configuration();
        configuration.SetProperty(NHEnvironment.Dialect, typeof(MsSql2012Dialect).AssemblyQualifiedName);
        configuration.SetProperty(NHEnvironment.ConnectionDriver, typeof(MicrosoftDataSqlClientDriver).AssemblyQualifiedName);
        configuration.SetProperty(NHEnvironment.ConnectionString, connectionString);
        configuration.SetProperty(NHEnvironment.Hbm2ddlKeyWords, "none");
        configuration.SetProperty(NHEnvironment.CommandTimeout, timeoutSeconds.ToString(System.Globalization.CultureInfo.InvariantCulture));

        foreach (var (name, content) in mappings)
        {
            var document = XDocument.Parse(content);
            var stated = document.Root!.Attribute("assembly")?.Value;
            if (stated is not null && stated != assemblyName)
            {
                notes.Add($"{name}: the assembly \"{stated}\" the mapping names is replaced by the compiled assembly's name");
            }

            document.Root.SetAttributeValue("assembly", assemblyName);
            configuration.AddXmlString(document.ToString());
        }

        factory = configuration.BuildSessionFactory();
    }

    public override Type Handle => typeof(ISession);

    public override Executed Execute(MethodInfo method, object?[] arguments, IReadOnlyList<string> fields)
    {
        var notes = new List<string>();
        var recorder = new SqlRecorder();
        using var session = factory.WithOptions().Interceptor(recorder).OpenSession();
        var returned = Invoke(method, session, arguments, notes);
        IEnumerable sequence = returned switch
        {
            IQuery query => query.List(),
            ICriteria criteria => criteria.List(),
            _ => Sequence(returned, notes),
        };

        var executed = Read(sequence, fields, null, notes);
        return new Executed { Rows = executed.Rows, Count = executed.Count, Problem = executed.Problem, Notes = notes, Sql = recorder.Text };
    }

    public override void Dispose() => factory.Dispose();

    private sealed class SqlRecorder : EmptyInterceptor
    {
        private readonly List<string> statements = [];

        public string? Text => statements.Count == 0 ? null : string.Join("\n;\n", statements);

        public override SqlString OnPrepareStatement(SqlString sql)
        {
            statements.Add(sql.ToString());
            return base.OnPrepareStatement(sql);
        }
    }
}

/// <summary>The command texts SqlClient reports through its DiagnosticListener while a capture is open.</summary>
internal sealed class SqlCapture : IDisposable
{
    private static readonly object Gate = new();
    private static SqlCapture? current;
    private static bool subscribed;

    private readonly List<string> statements = [];

    public string? Text
    {
        get
        {
            lock (Gate)
            {
                return statements.Count == 0 ? null : string.Join("\n;\n", statements);
            }
        }
    }

    public static SqlCapture Begin()
    {
        lock (Gate)
        {
            if (!subscribed)
            {
                DiagnosticListener.AllListeners.Subscribe(new ListenerObserver());
                subscribed = true;
            }

            current = new SqlCapture();
            return current;
        }
    }

    public void Dispose()
    {
        lock (Gate)
        {
            if (ReferenceEquals(current, this))
            {
                current = null;
            }
        }
    }

    private static void Record(string text)
    {
        lock (Gate)
        {
            current?.statements.Add(text);
        }
    }

    private sealed class ListenerObserver : IObserver<DiagnosticListener>
    {
        public void OnNext(DiagnosticListener listener)
        {
            if (listener.Name == "SqlClientDiagnosticListener")
            {
                listener.Subscribe(new EventObserver());
            }
        }

        public void OnCompleted()
        {
        }

        public void OnError(Exception error)
        {
        }
    }

    private sealed class EventObserver : IObserver<KeyValuePair<string, object?>>
    {
        public void OnNext(KeyValuePair<string, object?> value)
        {
            if (value.Key.EndsWith("WriteCommandBefore", StringComparison.Ordinal)
                && value.Value?.GetType().GetProperty("Command")?.GetValue(value.Value) is System.Data.Common.DbCommand command)
            {
                Record(command.CommandText);
            }
        }

        public void OnCompleted()
        {
        }

        public void OnError(Exception error)
        {
        }
    }
}
