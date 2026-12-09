package experiments.judge;

import java.io.IOException;
import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.UndeclaredThrowableException;
import java.nio.file.Path;
import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.IdentityHashMap;
import java.util.List;
import java.util.Map;
import java.util.Set;
import java.util.concurrent.ExecutionException;
import java.util.logging.Level;
import java.util.logging.Logger;

/**
 * The judge of the Java targets Hibernate, EclipseLink and MyBatis.
 *
 * <pre>
 *   judge &lt;input folder&gt; &lt;attempt folder&gt; --target &lt;Framework&gt; --out &lt;verdict file&gt; [--normalize] [--work &lt;folder&gt;]
 *   judge --batch &lt;file&gt;
 * </pre>
 *
 * Reads reply.md of the attempt folder and the input, compiles the Java files of the reply, runs
 * every item of the input through the target framework against the schema of the attempt in the
 * database Experiments, compares the rows with the rows of the reference SQL and writes the
 * verdict. A batch file holds one judging per line, the same arguments separated by tabs; all
 * of them run in this one JVM. Exit code 0 when every verdict was written, 1 when an input, the
 * database or the judge itself failed, 2 when the command line is wrong. See README.md.
 */
public final class Main {

    static final String USAGE = "usage: judge <input folder> <attempt folder> --target <Hibernate|EclipseLink|MyBatis> --out <verdict file> [--normalize] [--work <folder>]\n"
            + "       judge --batch <file>   one judging per line, the same arguments separated by tabs";

    /** One judging: the arguments of one command line. */
    record Job(Path input, Path attempt, String target, Path out, boolean normalize, Path work) {
    }

    /** Held so that the levels set here are not collected with the logger. */
    private static final List<Logger> LOGGERS = new ArrayList<>();

    private Main() {
    }

    public static void main(String[] args) {
        for (String name : new String[] {"", "org.hibernate", "com.microsoft.sqlserver", "org.apache.ibatis"}) {
            Logger logger = Logger.getLogger(name);
            logger.setLevel(Level.WARNING);
            LOGGERS.add(logger);
        }
        // The built-in pool and the explicitly named dialect are choices of the judge; their warnings say nothing of the reply.
        for (String name : new String[] {"org.hibernate.orm.connections.pooling", "org.hibernate.orm.deprecation"}) {
            Logger logger = Logger.getLogger(name);
            logger.setLevel(Level.SEVERE);
            LOGGERS.add(logger);
        }

        List<String[]> lines = new ArrayList<>();
        if (args.length > 0 && args[0].equals("--batch")) {
            if (args.length != 2) {
                System.err.println(USAGE);
                System.exit(2);
            }
            try {
                lines = batch(Path.of(args[1]));
            } catch (IOException | RuntimeException e) {
                System.err.println("the batch file " + args[1] + " cannot be read: " + e);
                System.exit(2);
            }
        } else {
            lines.add(args);
        }

        boolean wrong = false;
        int failed = 0;
        for (String[] line : lines) {
            Job job;
            try {
                job = parse(line);
            } catch (IllegalArgumentException e) {
                System.err.println(e.getMessage());
                System.err.println(USAGE);
                wrong = true;
                continue;
            }
            try {
                Judge.judge(job);
            } catch (JudgeException e) {
                System.err.println("no verdict for " + job.attempt() + ": " + e.getMessage());
                failed++;
            } catch (Throwable e) {
                System.err.println("no verdict for " + job.attempt() + ": the judge failed: " + describe(e));
                e.printStackTrace();
                failed++;
            }
        }

        System.out.flush();
        System.err.flush();
        // An item past its time limit may still hold a thread; the process ends here regardless.
        System.exit(wrong ? 2 : failed > 0 ? 1 : 0);
    }

    /**
     * The judgings of a batch file, each as the arguments of one command line. Empty lines and
     * lines that open with # are left out. The file has one of two forms:
     * a table with the header input, attempt, target, out, normalize, work (tab-separated,
     * normalize being yes or empty, work possibly empty), or one command line per line, its
     * arguments separated by tabs, or by spaces where the line holds no tab.
     */
    static List<String[]> batch(Path file) throws IOException {
        List<String[]> lines = new ArrayList<>();
        String[] header = null;
        boolean first = true;
        for (String raw : Input.read(file).split("\n")) {
            String line = raw.replace("\r", "");
            if (line.isBlank() || line.strip().startsWith("#")) {
                continue;
            }
            if (first) {
                first = false;
                String[] names = line.split("\t", -1);
                for (int index = 0; index < names.length; index++) {
                    names[index] = names[index].strip();
                }
                if (names.length >= 4 && names[0].equals("input") && List.of(names).contains("attempt")) {
                    header = names;
                    continue;
                }
            }
            if (header != null) {
                lines.add(row(header, line.split("\t", -1)));
                continue;
            }
            String[] parts = line.contains("\t") ? line.strip().split("\t+") : line.strip().split("\\s+");
            for (int index = 0; index < parts.length; index++) {
                parts[index] = parts[index].strip();
            }
            lines.add(parts);
        }
        return lines;
    }

    /** One row of the table form as a command line. */
    private static String[] row(String[] header, String[] fields) {
        Map<String, String> values = new HashMap<>();
        for (int index = 0; index < header.length; index++) {
            values.put(header[index], index < fields.length ? fields[index].strip() : "");
        }
        List<String> args = new ArrayList<>();
        args.add(values.getOrDefault("input", ""));
        args.add(values.getOrDefault("attempt", ""));
        if (!values.getOrDefault("target", "").isEmpty()) {
            args.add("--target");
            args.add(values.get("target"));
        }
        if (!values.getOrDefault("out", "").isEmpty()) {
            args.add("--out");
            args.add(values.get("out"));
        }
        if (values.getOrDefault("normalize", "").equalsIgnoreCase("yes")) {
            args.add("--normalize");
        }
        if (!values.getOrDefault("work", "").isEmpty()) {
            args.add("--work");
            args.add(values.get("work"));
        }
        return args.toArray(new String[0]);
    }

    static Job parse(String[] args) {
        List<String> positional = new ArrayList<>();
        String target = null;
        String out = null;
        String work = null;
        boolean normalize = false;
        for (int index = 0; index < args.length; index++) {
            String arg = args[index];
            if (arg.equals("--normalize")) {
                normalize = true;
            } else if (arg.equals("--target") || arg.equals("--out") || arg.equals("--work")) {
                if (index + 1 >= args.length) {
                    throw new IllegalArgumentException(arg + " needs a value");
                }
                String value = args[++index];
                if (arg.equals("--target")) {
                    target = value;
                } else if (arg.equals("--out")) {
                    out = value;
                } else {
                    work = value;
                }
            } else if (arg.startsWith("--")) {
                throw new IllegalArgumentException("unknown option " + arg);
            } else {
                positional.add(arg);
            }
        }

        if (positional.size() != 2 || target == null || out == null) {
            throw new IllegalArgumentException("a judging needs an input folder, an attempt folder, --target and --out; it got: " + String.join(" ", args));
        }
        if (!Judge.TARGETS.contains(target)) {
            throw new IllegalArgumentException("the Java judge has no target " + target + "; its targets are " + String.join(", ", Judge.TARGETS));
        }
        return new Job(Path.of(positional.get(0)), Path.of(positional.get(1)), target, Path.of(out), normalize, work == null ? null : Path.of(work));
    }

    /** The whole exception chain, the reflective wrappers left out. */
    static String describe(Throwable exception) {
        List<String> parts = new ArrayList<>();
        Set<Throwable> seen = Collections.newSetFromMap(new IdentityHashMap<>());
        for (Throwable current = exception; current != null && seen.add(current); current = current.getCause()) {
            if ((current instanceof InvocationTargetException || current instanceof ExecutionException || current instanceof UndeclaredThrowableException)
                    && current.getCause() != null) {
                continue;
            }
            String message = current.getMessage();
            parts.add(current.getClass().getSimpleName() + ": " + (message == null ? "" : message.strip()));
            if (current instanceof java.sql.SQLException sql && sql.getNextException() != null && sql.getNextException() != sql.getCause()) {
                parts.add("next " + sql.getNextException().getClass().getSimpleName() + ": " + sql.getNextException().getMessage());
            }
        }
        return String.join(" ---> ", parts);
    }
}
