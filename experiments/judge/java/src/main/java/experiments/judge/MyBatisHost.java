package experiments.judge;

import java.io.ByteArrayInputStream;
import java.io.InputStream;
import java.lang.reflect.Method;
import java.lang.reflect.Parameter;
import java.nio.charset.StandardCharsets;
import java.sql.Connection;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;
import java.util.Map;
import java.util.Properties;
import org.apache.ibatis.annotations.MapKey;
import org.apache.ibatis.builder.xml.XMLMapperBuilder;
import org.apache.ibatis.cursor.Cursor;
import org.apache.ibatis.datasource.unpooled.UnpooledDataSource;
import org.apache.ibatis.executor.statement.StatementHandler;
import org.apache.ibatis.mapping.Environment;
import org.apache.ibatis.plugin.Interceptor;
import org.apache.ibatis.plugin.Intercepts;
import org.apache.ibatis.plugin.Invocation;
import org.apache.ibatis.plugin.Signature;
import org.apache.ibatis.session.Configuration;
import org.apache.ibatis.session.SqlSession;
import org.apache.ibatis.session.SqlSessionFactory;
import org.apache.ibatis.session.SqlSessionFactoryBuilder;
import org.apache.ibatis.transaction.jdbc.JdbcTransactionFactory;

/**
 * MyBatis 3.5.19: a Configuration built in code with default settings (mapUnderscoreToCamelCase
 * off), every mapper document of the reply parsed, every interface of the reply added as a
 * mapper (as a mapper scan would), the SQL taken by a plugin on StatementHandler.prepare.
 */
final class MyBatisHost extends Host {

    private final SqlSessionFactory factory;
    private final ClassLoader loader;
    private final List<Method> methods = new ArrayList<>();

    MyBatisHost(Compile.Compiled compiled, List<ArtifactFile> documents, List<String> notes, int timeoutSeconds) throws Exception {
        this.loader = compiled.loader();
        ClassLoader previous = Thread.currentThread().getContextClassLoader();
        Thread.currentThread().setContextClassLoader(loader);
        try {
            UnpooledDataSource dataSource = new UnpooledDataSource(Db.DRIVER, Db.url(), Db.USER, Db.PASSWORD);
            Configuration configuration = new Configuration(new Environment("experiments", new JdbcTransactionFactory(), dataSource));
            configuration.setMapUnderscoreToCamelCase(false);
            configuration.setDefaultStatementTimeout(timeoutSeconds);
            configuration.addInterceptor(new SqlCapture());

            for (ArtifactFile document : documents) {
                try (InputStream stream = new ByteArrayInputStream(document.content().getBytes(StandardCharsets.UTF_8))) {
                    new XMLMapperBuilder(stream, configuration, document.name(), configuration.getSqlFragments()).parse();
                } catch (RuntimeException e) {
                    throw new IllegalStateException("the mapper document " + document.name() + ": " + Main.describe(e), e);
                }
            }

            for (String name : Compile.classNames(compiled.classes())) {
                Class<?> type;
                try {
                    type = Class.forName(name, false, loader);
                } catch (Throwable e) {
                    notes.add("the class " + name + " does not load: " + Main.describe(e));
                    continue;
                }
                if (type.isInterface() && !type.isAnnotation() && !configuration.hasMapper(type)) {
                    configuration.addMapper(type);
                }
            }

            // Every statement is built now, so that a document that points at a result map or a
            // statement nobody declares is refused here, as the first call would refuse it.
            configuration.getMappedStatementNames();
            if (!configuration.getIncompleteStatements().isEmpty() || !configuration.getIncompleteResultMaps().isEmpty()
                    || !configuration.getIncompleteCacheRefs().isEmpty() || !configuration.getIncompleteMethods().isEmpty()) {
                throw new IllegalStateException("incomplete elements remain: " + configuration.getIncompleteStatements().size() + " statements, "
                        + configuration.getIncompleteResultMaps().size() + " result maps, " + configuration.getIncompleteCacheRefs().size()
                        + " cache references, " + configuration.getIncompleteMethods().size() + " annotated methods");
            }

            for (Class<?> mapper : configuration.getMapperRegistry().getMappers()) {
                for (Method method : mapper.getDeclaredMethods()) {
                    if (!method.isSynthetic() && !java.lang.reflect.Modifier.isStatic(method.getModifiers())) {
                        methods.add(method);
                    }
                }
            }
            methods.sort(Comparator.comparing((Method m) -> m.getDeclaringClass().getName()).thenComparing(Method::getName));

            factory = new SqlSessionFactoryBuilder().build(configuration);
        } finally {
            Thread.currentThread().setContextClassLoader(previous);
        }
    }

    @Override
    List<Method> candidates() {
        return methods;
    }

    @Override
    String noCandidates() {
        return "the reply declares no mapper interface method";
    }

    @Override
    List<Param> parameters(Method method) {
        List<Param> params = new ArrayList<>();
        for (Parameter parameter : method.getParameters()) {
            org.apache.ibatis.annotations.Param annotation = parameter.getAnnotation(org.apache.ibatis.annotations.Param.class);
            String name = annotation != null ? annotation.value() : parameter.isNamePresent() ? parameter.getName() : null;
            params.add(new Host.Param(name, parameter.getParameterizedType()));
        }
        return params;
    }

    @Override
    Executed call(Method method, Object[] arguments, List<String> fields, int timeoutSeconds) throws Exception {
        List<String> notes = new ArrayList<>();
        ClassLoader previous = Thread.currentThread().getContextClassLoader();
        Thread.currentThread().setContextClassLoader(loader);
        try (SqlSession session = factory.openSession()) {
            Object mapper = session.getMapper(method.getDeclaringClass());
            Object result = method.invoke(mapper, arguments);

            Iterable<?> rows;
            if (result instanceof Cursor<?> cursor) {
                List<Object> list = new ArrayList<>();
                cursor.forEach(list::add);
                rows = list;
            } else if (result instanceof Map<?, ?> map && method.isAnnotationPresent(MapKey.class)) {
                notes.add("the method returns a map keyed by @MapKey; its values are the rows");
                rows = new ArrayList<>(map.values());
            } else if (result instanceof Map<?, ?>) {
                notes.add("the method returns one map; read as one row");
                rows = List.of(result);
            } else {
                rows = Values.asIterable(result, notes);
            }

            Values.Rows read = Values.readRows(rows, fields);
            notes.addAll(read.notes());
            return new Executed(read.rows(), read.count(), read.problem(), notes);
        } finally {
            Thread.currentThread().setContextClassLoader(previous);
        }
    }

    @Override
    public void close() {
        // The unpooled data source holds no connection between calls.
    }

    @Intercepts({@Signature(type = StatementHandler.class, method = "prepare", args = {Connection.class, Integer.class})})
    public static final class SqlCapture implements Interceptor {
        @Override
        public Object intercept(Invocation invocation) throws Throwable {
            try {
                Captured.add(((StatementHandler) invocation.getTarget()).getBoundSql().getSql());
            } catch (RuntimeException e) {
                // The SQL is a courtesy of the verdict; the call goes on without it.
            }
            return invocation.proceed();
        }

        @Override
        public void setProperties(Properties properties) {
        }
    }
}
