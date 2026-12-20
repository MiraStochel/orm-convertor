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
 * verdict. A batch file holds one judging per line, the same arguments separated by tabs. This
 * JVM supervises: the judgings run one after another in a worker JVM, and a reply that ends a
 * worker alone gets a verdict at level 0. Exit code 0 when every verdict was written, 1 when an
 * input, the database or the judge's own infrastructure failed, 2 when the command line is
 * wrong. See README.md.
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

    /** The internal command line of a worker JVM: it reads {@code <id> TAB <arguments separated by tabs>} lines from its standard input. */
    static final String WORKER_FLAG = "--batch-worker";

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

        if (args.length == 1 && args[0].equals(WORKER_FLAG)) {
            work();
            return;
        }
        if (args.length == 2 && args[0].equals("--check-values")) {
            System.exit(ValuesParity.check(Path.of(args[1])));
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
        List<Line> jobs = new ArrayList<>();
        for (String[] line : lines) {
            try {
                jobs.add(new Line(jobs.size() + 1, line, parse(line)));
            } catch (IllegalArgumentException e) {
                System.err.println(e.getMessage());
                System.err.println(USAGE);
                wrong = true;
            }
        }

        // Every judging runs in a worker JVM, so that a reply that ends the JVM ends only the
        // judging it was in, and still gets its verdict.
        int failed = jobs.isEmpty() ? 0 : supervise(jobs);

        System.out.flush();
        System.err.flush();
        // An item past its time limit may still hold a thread; the process ends here regardless.
        System.exit(wrong ? 2 : failed > 0 ? 1 : 0);
    }

    /** One line of a batch: its number, its arguments and the judging they ask for. */
    record Line(int id, String[] args, Job job) {
    }

    /**
     * Judges one job in this JVM: writes its verdict and prints its lines to {@code console}. 0
     * when a verdict was written, 1 when none was. A failure of the judge's own infrastructure (a
     * defective input, the database not answering, a file that cannot be written) is no verdict.
     * Any other exception outside an item is a reply the judge ended on: a verdict at level 0.
     */
    static int judgeOne(Job job, java.io.PrintStream console) {
        try {
            Judge.judge(job, console);
            return 0;
        } catch (JudgeException e) {
            System.err.println("no verdict for " + job.attempt() + ": " + e.getMessage());
            return 1;
        } catch (IOException | java.io.UncheckedIOException e) {
            System.err.println("no verdict for " + job.attempt() + ": the judge cannot read or write a file: " + describe(e));
            return 1;
        } catch (Throwable e) {
            String down = Db.unreachable();
            if (down != null) {
                System.err.println("no verdict for " + job.attempt() + ": the judge failed (" + describe(e) + ") and the database does not answer: " + down);
                return 1;
            }
            System.err.println(job.attempt() + ": the judge ended on this reply, which gets a verdict at level 0: " + describe(e));
            e.printStackTrace();
            return crashed(job, "the judge ended on this reply: " + describe(e), Judge.lastServer, console);
        }
    }

    /** Writes the verdict at level 0 of a reply the judge ended on. 0 when it was written, 1 when not. */
    static int crashed(Job job, String reason, String server, java.io.PrintStream console) {
        try {
            Judge.crashed(job, reason, server, console);
            return 0;
        } catch (Throwable e) {
            System.err.println("no verdict for " + job.attempt() + ": " + (e instanceof JudgeException ? e.getMessage() : "the verdict of a reply the judge ended on cannot be written: " + describe(e)));
            return 1;
        }
    }

    // ---- the supervisor ---------------------------------------------------------------------

    /**
     * Runs the jobs in worker JVMs, one judging after another, and returns how many got no
     * verdict. A worker that ends while judging (a reply that calls System.exit, a crash of the
     * JVM, an exhausted heap under -XX:+ExitOnOutOfMemoryError) costs the judging it was in: that
     * one is judged again alone in a new worker, and the judgings after it go on in another. A
     * judging that ends a worker alone gets a verdict at level 0.
     */
    static int supervise(List<Line> jobs) {
        int failed = 0;
        java.util.ArrayDeque<Line> waiting = new java.util.ArrayDeque<>(jobs);
        java.util.ArrayDeque<Line> suspects = new java.util.ArrayDeque<>();
        while (!waiting.isEmpty() || !suspects.isEmpty()) {
            boolean suspect = !suspects.isEmpty();
            List<Line> batch = suspect ? List.of(suspects.poll()) : new ArrayList<>(waiting);
            if (!suspect) {
                waiting.clear();
            }
            // A worker of one judging judges it alone already, a suspect or the last line.
            boolean alone = batch.size() == 1;

            Worker worker = runWorker(batch);
            for (int code : worker.ended().values()) {
                if (code != 0) {
                    failed++;
                }
            }
            List<Line> running = new ArrayList<>();
            List<Line> notBegun = new ArrayList<>();
            for (Line line : batch) {
                if (!worker.begun().contains(line.id())) {
                    notBegun.add(line);
                } else if (!worker.ended().containsKey(line.id())) {
                    running.add(line);
                }
            }

            if (alone) {
                for (Line line : running) {
                    String reason = "the judge ended on this reply: its JVM ended (exit code " + worker.exitCode() + ") while judging it alone";
                    System.err.println(line.job().attempt() + ": " + reason + "; it gets a verdict at level 0");
                    failed += crashed(line.job(), reason, null, System.out);
                }
                // A worker that ended before it began its one judging says nothing of the reply.
                for (Line line : notBegun) {
                    System.err.println("no verdict for " + line.job().attempt() + ": the worker of the judge ended (exit code " + worker.exitCode() + ") before it began the judging");
                    failed++;
                }
                continue;
            }

            if (worker.begun().isEmpty()) {
                // A worker that began nothing ends for a reason of its own; trying again would not end.
                for (Line line : notBegun) {
                    System.err.println("no verdict for " + line.job().attempt() + ": the worker of the judge ended (exit code " + worker.exitCode() + ") before it began any judging");
                    failed++;
                }
                continue;
            }

            if (!running.isEmpty() || !notBegun.isEmpty()) {
                List<String> names = new ArrayList<>();
                for (Line line : running) {
                    names.add(line.job().attempt().toString());
                }
                System.err.println("the worker of the judge ended (exit code " + worker.exitCode() + ") while judging " + String.join(", ", names) + "; each is judged again alone");
            }
            suspects.addAll(running);
            waiting.addAll(notBegun);
        }
        return failed;
    }

    /** What one worker did: the judgings it began, those it ended with their codes, its exit code. */
    record Worker(Set<Integer> begun, Map<Integer, Integer> ended, int exitCode) {
    }

    /** One worker JVM over the given jobs, started with the options and the class path of this one. */
    private static Worker runWorker(List<Line> jobs) {
        Set<Integer> begun = new java.util.HashSet<>();
        Map<Integer, Integer> ended = new HashMap<>();
        List<String> command = new ArrayList<>();
        command.add(ProcessHandle.current().info().command().orElse("java"));
        command.addAll(java.lang.management.ManagementFactory.getRuntimeMXBean().getInputArguments());
        command.add("-cp");
        command.add(System.getProperty("java.class.path"));
        command.add(Main.class.getName());
        command.add(WORKER_FLAG);
        Process process;
        try {
            process = new ProcessBuilder(command).redirectError(ProcessBuilder.Redirect.INHERIT).start();
        } catch (IOException e) {
            System.err.println("the worker of the judge does not start: " + e.getMessage());
            return new Worker(begun, ended, -1);
        }

        Thread feeding = new Thread(() -> {
            try (java.io.Writer writer = new java.io.OutputStreamWriter(process.getOutputStream(), java.nio.charset.StandardCharsets.UTF_8)) {
                for (Line line : jobs) {
                    writer.write(line.id() + "\t" + String.join("\t", line.args()) + "\n");
                }
            } catch (IOException e) {
                // The worker ended before it read every line; what it began is read below.
            }
        }, "feeding");
        feeding.setDaemon(true);
        feeding.start();

        try (java.io.BufferedReader reader = new java.io.BufferedReader(new java.io.InputStreamReader(process.getInputStream(), java.nio.charset.StandardCharsets.UTF_8))) {
            for (String line = reader.readLine(); line != null; line = reader.readLine()) {
                String[] parts = line.split("\t", 3);
                Integer id = parts.length >= 2 ? parseId(parts[1]) : null;
                if (id != null && parts[0].equals("begin")) {
                    begun.add(id);
                    continue;
                }
                if (id != null && parts[0].equals("out") && parts.length == 3) {
                    System.out.println(parts[2]);
                    continue;
                }
                if (id != null && parts[0].equals("end") && parts.length == 3 && parseId(parts[2]) != null) {
                    ended.put(id, parseId(parts[2]));
                    continue;
                }
                // Something a reply wrote to the standard output of the worker.
                System.err.println(line);
            }
        } catch (IOException e) {
            System.err.println("the output of the worker of the judge cannot be read: " + e.getMessage());
        }
        int exitCode;
        try {
            exitCode = process.waitFor();
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
            process.destroyForcibly();
            exitCode = -1;
        }
        System.out.flush();
        return new Worker(begun, ended, exitCode);
    }

    private static Integer parseId(String text) {
        try {
            return Integer.parseInt(text.strip());
        } catch (NumberFormatException e) {
            return null;
        }
    }

    // ---- the worker -------------------------------------------------------------------------

    /**
     * The worker: reads jobs from the standard input and judges them one after another. Each job
     * is reported by begin, its output lines as out and end with 0 (a verdict) or 1 (none) on the
     * standard output. What a reply writes to System.out goes to the standard error.
     */
    private static void work() {
        java.io.PrintStream protocol = new java.io.PrintStream(new java.io.FileOutputStream(java.io.FileDescriptor.out), true, java.nio.charset.StandardCharsets.UTF_8);
        System.setOut(System.err);
        try (java.io.BufferedReader input = new java.io.BufferedReader(new java.io.InputStreamReader(System.in, java.nio.charset.StandardCharsets.UTF_8))) {
            for (String line = input.readLine(); line != null; line = input.readLine()) {
                String[] parts = line.split("\t", -1);
                Integer id = parts.length >= 2 ? parseId(parts[0]) : null;
                if (id == null) {
                    continue;
                }
                synchronized (protocol) {
                    protocol.println("begin\t" + id);
                }
                Job job;
                try {
                    job = parse(java.util.Arrays.copyOfRange(parts, 1, parts.length));
                } catch (IllegalArgumentException e) {
                    System.err.println(e.getMessage());
                    protocol.println("end\t" + id + "\t1");
                    continue;
                }
                java.io.ByteArrayOutputStream buffer = new java.io.ByteArrayOutputStream();
                int code;
                try (java.io.PrintStream console = new java.io.PrintStream(buffer, true, java.nio.charset.StandardCharsets.UTF_8)) {
                    code = judgeOne(job, console);
                }
                synchronized (protocol) {
                    for (String out : buffer.toString(java.nio.charset.StandardCharsets.UTF_8).split("\n")) {
                        if (!out.isEmpty()) {
                            protocol.println("out\t" + id + "\t" + out.replace("\r", ""));
                        }
                    }
                    protocol.println("end\t" + id + "\t" + code);
                    protocol.flush();
                }
                System.err.flush();
            }
        } catch (IOException e) {
            System.err.println("the worker of the judge cannot read its jobs: " + e.getMessage());
        }
        // An item past its time limit may still hold a thread; the worker ends here regardless.
        System.exit(0);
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
