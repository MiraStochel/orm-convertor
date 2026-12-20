package experiments.judge;

import jakarta.persistence.Converter;
import jakarta.persistence.Embeddable;
import jakarta.persistence.Entity;
import jakarta.persistence.EntityManager;
import jakarta.persistence.EntityManagerFactory;
import jakarta.persistence.MappedSuperclass;
import jakarta.persistence.Query;
import jakarta.persistence.SharedCacheMode;
import jakarta.persistence.ValidationMode;
import jakarta.persistence.spi.ClassTransformer;
import jakarta.persistence.spi.PersistenceUnitInfo;
import jakarta.persistence.spi.PersistenceUnitTransactionType;
import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import java.lang.reflect.Parameter;
import java.net.URL;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.Properties;
import javax.sql.DataSource;

/**
 * Hibernate and EclipseLink: an EntityManagerFactory built by the provider from a
 * PersistenceUnitInfo in code (no persistence.xml) that lists every @Entity, @Embeddable,
 * @MappedSuperclass and @Converter class of the reply; no schema generation. A query method is
 * public static and takes the EntityManager first; the Query it returns is listed.
 */
abstract class JpaHost extends Host {

    private static int units;

    protected final EntityManagerFactory factory;
    private final List<Method> methods = new ArrayList<>();
    private final List<String> classNames;

    JpaHost(Compile.Compiled compiled, List<String> notes) throws Exception {
        List<Class<?>> types = new ArrayList<>();
        for (String name : Compile.classNames(compiled.classes())) {
            try {
                types.add(Class.forName(name, false, compiled.loader()));
            } catch (Throwable e) {
                notes.add("the class " + name + " does not load: " + Main.describe(e));
            }
        }

        List<String> managed = new ArrayList<>();
        for (Class<?> type : types) {
            if (type.isAnnotationPresent(Entity.class) || type.isAnnotationPresent(Embeddable.class)
                    || type.isAnnotationPresent(MappedSuperclass.class) || type.isAnnotationPresent(Converter.class)) {
                managed.add(type.getName());
            }
            try {
                for (Method method : type.getDeclaredMethods()) {
                    if (Modifier.isPublic(method.getModifiers()) && Modifier.isStatic(method.getModifiers())
                            && method.getParameterCount() > 0 && method.getParameterTypes()[0].isAssignableFrom(EntityManager.class)) {
                        methods.add(method);
                    }
                }
            } catch (Throwable e) {
                notes.add("the methods of " + type.getName() + " cannot be read: " + Main.describe(e));
            }
        }
        methods.sort(Comparator.comparing((Method m) -> m.getDeclaringClass().getName()).thenComparing(Method::getName));
        this.classNames = managed;

        String unitName = "experiments-" + (++units);
        Unit unit = new Unit(unitName, provider(), compiled.loader(), compiled.classes().toUri().toURL(), managed);

        Map<String, Object> properties = new HashMap<>();
        properties.put("jakarta.persistence.jdbc.driver", Db.DRIVER);
        properties.put("jakarta.persistence.jdbc.url", Db.url());
        if (Db.USER != null) {
            properties.put("jakarta.persistence.jdbc.user", Db.USER);
            properties.put("jakarta.persistence.jdbc.password", Db.PASSWORD == null ? "" : Db.PASSWORD);
        }
        properties.put("jakarta.persistence.schema-generation.database.action", "none");
        configure(properties, compiled.loader());

        ClassLoader previous = Thread.currentThread().getContextClassLoader();
        Thread.currentThread().setContextClassLoader(compiled.loader());
        try {
            factory = create(unit, properties);
            // EclipseLink deploys on the first entity manager; a refused mapping throws here.
            factory.createEntityManager().close();
        } finally {
            Thread.currentThread().setContextClassLoader(previous);
        }
    }

    abstract String provider();

    abstract void configure(Map<String, Object> properties, ClassLoader loader);

    abstract EntityManagerFactory create(PersistenceUnitInfo unit, Map<String, Object> properties);

    List<String> managedClasses() {
        return classNames;
    }

    @Override
    List<Method> candidates() {
        return methods;
    }

    @Override
    String noCandidates() {
        return "the reply declares no public static method that takes the EntityManager first";
    }

    @Override
    List<Param> parameters(Method method) {
        List<Param> params = new ArrayList<>();
        Parameter[] parameters = method.getParameters();
        for (int i = 1; i < parameters.length; i++) {
            params.add(new Param(parameters[i].isNamePresent() ? parameters[i].getName() : null, parameters[i].getParameterizedType()));
        }
        return params;
    }

    @Override
    Executed call(Method method, Object[] arguments, List<String> fields, int timeoutSeconds) throws Exception {
        List<String> notes = new ArrayList<>();
        EntityManager em = factory.createEntityManager();
        try {
            Object[] all = new Object[arguments.length + 1];
            all[0] = em;
            System.arraycopy(arguments, 0, all, 1, arguments.length);
            Object result = method.invoke(null, all);

            Iterable<?> rows;
            if (result instanceof Query query) {
                try {
                    query.setHint("jakarta.persistence.query.timeout", timeoutSeconds * 1000);
                } catch (RuntimeException e) {
                    notes.add("the query timeout hint is refused: " + e.getMessage());
                }
                rows = query.getResultList();
            } else if (result != null && hasResultList(result)) {
                notes.add("the method returns " + result.getClass().getName() + "; listed by its getResultList()");
                rows = (Iterable<?>) result.getClass().getMethod("getResultList").invoke(result);
            } else {
                notes.add("the method returns " + (result == null ? "null" : result.getClass().getName()) + " rather than a query; its result is read as it is");
                rows = Values.asIterable(result, notes);
            }

            Values.Rows read = Values.readRows(rows, fields);
            notes.addAll(read.notes());
            return new Executed(read.rows(), read.count(), read.problem(), notes);
        } finally {
            em.close();
        }
    }

    private static boolean hasResultList(Object result) {
        try {
            Method method = result.getClass().getMethod("getResultList");
            return method.getParameterCount() == 0 && List.class.isAssignableFrom(method.getReturnType());
        } catch (NoSuchMethodException e) {
            return false;
        }
    }

    @Override
    public void close() {
        try {
            factory.close();
        } catch (RuntimeException e) {
            // The verdict is written; a factory that fails to close changes nothing.
        }
    }

    /** The persistence unit a persistence.xml would declare: resource-local, no data source, exactly the classes listed. */
    record Unit(String name, String provider, ClassLoader loader, URL root, List<String> classNames) implements PersistenceUnitInfo {

        @Override
        public String getPersistenceUnitName() {
            return name;
        }

        @Override
        public String getPersistenceProviderClassName() {
            return provider;
        }

        @Override
        @SuppressWarnings("removal")
        public PersistenceUnitTransactionType getTransactionType() {
            return PersistenceUnitTransactionType.RESOURCE_LOCAL;
        }

        @Override
        public DataSource getJtaDataSource() {
            return null;
        }

        @Override
        public DataSource getNonJtaDataSource() {
            return null;
        }

        @Override
        public List<String> getMappingFileNames() {
            return List.of();
        }

        @Override
        public String getScopeAnnotationName() {
            return null;
        }

        @Override
        public List<String> getQualifierAnnotationNames() {
            return List.of();
        }

        @Override
        public List<URL> getJarFileUrls() {
            return List.of();
        }

        @Override
        public URL getPersistenceUnitRootUrl() {
            return root;
        }

        @Override
        public List<String> getManagedClassNames() {
            return classNames;
        }

        @Override
        public boolean excludeUnlistedClasses() {
            return true;
        }

        @Override
        public SharedCacheMode getSharedCacheMode() {
            // No shared (second-level) cache: an item reads what the database holds, also after
            // the fixture is loaded again behind an item that changed it.
            return SharedCacheMode.NONE;
        }

        @Override
        public ValidationMode getValidationMode() {
            return ValidationMode.NONE;
        }

        @Override
        public Properties getProperties() {
            return new Properties();
        }

        @Override
        public String getPersistenceXMLSchemaVersion() {
            return "3.2";
        }

        @Override
        public ClassLoader getClassLoader() {
            return loader;
        }

        @Override
        public void addTransformer(ClassTransformer transformer) {
            // No weaving and no enhancement.
        }

        @Override
        public ClassLoader getNewTempClassLoader() {
            return loader;
        }
    }
}
