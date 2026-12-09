package experiments.judge;

import java.lang.reflect.Method;
import java.lang.reflect.Type;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

/** The framework's handle over a compiled reply: its query methods, their parameters and the call. */
abstract class Host implements AutoCloseable {

    record Param(String name, Type type) {
    }

    record Executed(List<Object[]> rows, int count, String problem, List<String> notes) {
    }

    /** The query methods of the reply the framework can call. */
    abstract List<Method> candidates();

    /** The parameters the item binds, in order; the name is null where the class file keeps none. */
    abstract List<Param> parameters(Method method);

    /** Calls the method with the bound arguments and reads the rows. */
    abstract Executed call(Method method, Object[] arguments, List<String> fields, int timeoutSeconds) throws Exception;

    /** What a candidate list says when no method has the name. */
    abstract String noCandidates();

    @Override
    public abstract void close();

    /** The SQL the framework sent, collected by its hook (Hibernate's statement inspector, EclipseLink's log, a MyBatis plugin). */
    static final class Captured {
        private static final List<String> STATEMENTS = Collections.synchronizedList(new ArrayList<>());

        private Captured() {
        }

        static void add(String sql) {
            if (sql != null && !sql.isBlank()) {
                STATEMENTS.add(sql.strip());
            }
        }

        static void clear() {
            STATEMENTS.clear();
        }

        static String take() {
            synchronized (STATEMENTS) {
                String text = STATEMENTS.isEmpty() ? null : String.join("\n;\n", STATEMENTS);
                STATEMENTS.clear();
                return text;
            }
        }
    }
}
