package experiments.judge;

import java.io.IOException;
import java.io.StringReader;
import java.lang.reflect.Method;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.sql.SQLException;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.HashMap;
import java.util.HashSet;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Locale;
import java.util.Map;
import java.util.Set;
import java.util.concurrent.ExecutionException;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;
import java.util.concurrent.Future;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.TimeoutException;
import java.util.regex.Matcher;
import java.util.regex.Pattern;
import java.util.stream.Stream;
import javax.xml.parsers.DocumentBuilder;
import javax.xml.parsers.DocumentBuilderFactory;
import javax.xml.parsers.ParserConfigurationException;
import org.xml.sax.InputSource;
import org.xml.sax.SAXException;
import org.xml.sax.helpers.DefaultHandler;

/**
 * The judging of one attempt for one target, as received or normalized: the reply is read into
 * files, the Java files are compiled against the class path of the target, the framework builds
 * its handle over them, every item of the input runs against the schema of the attempt in the
 * database Experiments, and its rows are compared with the rows of the reference SQL.
 */
final class Judge {

    static final List<String> TARGETS = List.of("Hibernate", "EclipseLink", "MyBatis");

    /** Seconds per item. */
    static final int LIMIT = limit();

    private static final Pattern CELL = Pattern.compile("^(c[0-9a-f]{10})-");

    private static ExecutorService executor = newExecutor();

    private final Input input;
    private final Path attemptFolder;
    private final String attempt;
    private final String target;
    private final boolean normalize;
    private final Path output;
    private final Path workFolder;
    private final boolean workIsTemporary;
    private final String schema;
    private final Path classesRoot;

    private final List<Object> files = new ArrayList<>();
    private final List<Object> errors = new ArrayList<>();
    private final List<Object> notes = new ArrayList<>();
    private final List<Object> repairs = new ArrayList<>();
    private final List<Object> items = new ArrayList<>();
    private final List<Compile.Compiled> compilations = new ArrayList<>();
    private int reached;
    private String verdict = "unreadable";
    private boolean schemaCreated;

    /** The product version of the SQL Server the judging ran its items on, null where it touched no database. */
    private String server;

    private Judge(Input input, Main.Job job) throws IOException {
        this.input = input;
        this.attemptFolder = job.attempt().toAbsolutePath().normalize();
        this.attempt = attemptFolder.getFileName().toString();
        this.target = job.target();
        this.normalize = job.normalize();
        this.output = job.out().toAbsolutePath().normalize();
        this.schema = Db.schemaOf(attempt, normalize);

        // The extracted files have a folder of their own per attempt and kind of verdict, so one
        // work folder serves a whole run and two judgings never write into the same place.
        String leaf = Reply.safeName(attempt) + (normalize ? ".normalized" : "");
        this.workIsTemporary = job.work() == null;
        Path work = workIsTemporary
                ? Path.of(System.getProperty("java.io.tmpdir"), "experiments-judge")
                : job.work().toAbsolutePath().normalize();
        this.workFolder = work.resolve(leaf);
        this.classesRoot = Files.createTempDirectory("experiments-judge-classes-");
    }

    private static int limit() {
        try {
            int seconds = Integer.parseInt(env("EXPERIMENTS_QUERY_TIMEOUT", "120").trim());
            return seconds > 0 ? seconds : 120;
        } catch (NumberFormatException e) {
            return 120;
        }
    }

    private static String env(String name, String fallback) {
        String value = System.getenv(name);
        return value == null || value.isEmpty() ? fallback : value;
    }

    private static ExecutorService newExecutor() {
        return Executors.newSingleThreadExecutor(runnable -> {
            Thread thread = new Thread(runnable, "item");
            thread.setDaemon(true);
            return thread;
        });
    }

    /** The product version of the server of the last judging of this JVM that touched the database. */
    static volatile String lastServer;

    /**
     * Judges one attempt, writes its verdict and prints its lines to {@code console}. Throws
     * where no verdict can be written.
     */
    static void judge(Main.Job job, java.io.PrintStream console) throws Exception {
        lastServer = null;
        Judge judge = new Judge(Input.load(job.input()), job);
        try {
            judge.run();
            judge.writeVerdict(console);
        } finally {
            judge.cleanUp();
        }
    }

    /**
     * The verdict of a reply the judge ended on - an exception outside every item, or a JVM that
     * ended while judging it alone: level 0, verdict unreadable, every item failed with the
     * reason. Throws where not even it can be written (a defective input).
     */
    static void crashed(Main.Job job, String reason, String server, java.io.PrintStream console) throws Exception {
        Judge judge = new Judge(Input.load(job.input()), job);
        try {
            judge.server = server;
            try {
                Path replyPath = judge.attemptFolder.resolve("reply.md");
                for (ArtifactFile file : judge.artifact(Reply.parse(Input.read(replyPath)))) {
                    Map<String, Object> entry = new LinkedHashMap<>();
                    entry.put("name", file.name());
                    entry.put("role", file.role());
                    judge.files.add(entry);
                }
            } catch (Exception e) {
                // The files are listed where the reply can be read; the verdict does not depend on it.
                judge.files.clear();
            }
            judge.errors.add(reason);
            judge.notes.add("the judge ended on this reply; the verdict is set to level 0 and every item to failed");
            judge.allItems("failed", reason);
            judge.writeVerdict(console);
        } finally {
            deleteQuietly(judge.classesRoot);
        }
    }

    private void run() throws Exception {
        Path replyPath = attemptFolder.resolve("reply.md");
        if (!Files.isRegularFile(replyPath)) {
            throw new JudgeException(attemptFolder + " holds no reply.md");
        }

        // ---- the files of the reply ---------------------------------------------------------
        Reply reply = Reply.parse(Input.read(replyPath));
        List<ArtifactFile> artifact = artifact(reply);
        for (ArtifactFile file : artifact) {
            Map<String, Object> entry = new LinkedHashMap<>();
            entry.put("name", file.name());
            entry.put("role", file.role());
            files.add(entry);
        }

        if (normalize) {
            artifact = Normalize.envelope(artifact, target, repairs, notes);
        }
        for (ArtifactFile file : artifact) {
            String note = file.note(target);
            if (note != null) {
                notes.add(note);
            }
        }
        write(artifact);

        if (artifact.isEmpty()) {
            errors.addAll(reply.problems);
            if (errors.isEmpty()) {
                errors.add("the reply holds no file");
            }
            allItems("failed", "the reply holds no file");
            return;
        }
        notes.addAll(reply.problems);

        // ---- level 1: every file parses in its language -------------------------------------
        List<String> unread = new ArrayList<>();
        boolean mappingUnread = false;
        for (ArtifactFile file : artifact) {
            List<String> problems = switch (file.kind()) {
                case SOURCE -> Compile.syntaxErrors(file);
                case MAPPING -> xmlErrors(file);
                default -> List.of();
            };
            if (!problems.isEmpty()) {
                errors.addAll(problems);
                unread.add(file.name());
                if (file.kind() == ArtifactFile.Kind.MAPPING) {
                    mappingUnread = true;
                }
            }
        }
        boolean read = unread.isEmpty();
        if (read) {
            reached = 1;
            verdict = "not compiled";
        }

        // ---- level 2: the Java files compile against the pinned target ----------------------
        Path home = Path.of(env("EXPERIMENTS_JUDGE_HOME", "/opt/judge"));
        List<Path> classpath = Compile.jars(home.resolve("lib-" + target.toLowerCase(Locale.ROOT)));
        Compile.Compiled compiled = compile(ofKind(artifact, ArtifactFile.Kind.SOURCE), classpath);

        if (normalize && read) {
            // The last repair of the list: a file gets the imports of the target's standard
            // list for the names the compiler could not resolve in it.
            Map<String, ArtifactFile> before = new HashMap<>();
            Map<String, List<String>> imported = new LinkedHashMap<>();
            for (int round = 0; round < 5 && !compiled.success(); round++) {
                List<ArtifactFile> repaired = Normalize.imports(artifact, compiled.unresolved(), target, imported);
                if (repaired == null) {
                    break;
                }
                for (ArtifactFile file : artifact) {
                    before.putIfAbsent(file.name(), file);
                }
                artifact = repaired;
                compiled = compile(ofKind(artifact, ArtifactFile.Kind.SOURCE), classpath);
            }

            if (!imported.isEmpty()) {
                // The repair is kept only where the file compiles without an error afterwards.
                List<ArtifactFile> kept = new ArrayList<>();
                boolean reverted = false;
                for (ArtifactFile file : artifact) {
                    if (imported.containsKey(file.name()) && compiled.filesWithErrors().contains(file.name())) {
                        kept.add(before.get(file.name()));
                        imported.remove(file.name());
                        reverted = true;
                    } else {
                        kept.add(file);
                    }
                }
                for (Map.Entry<String, List<String>> entry : imported.entrySet()) {
                    List<String> statements = new ArrayList<>();
                    for (String type : entry.getValue()) {
                        statements.add("import " + type + ";");
                    }
                    repairs.add(entry.getKey() + ": added " + String.join(", ", statements) + ".");
                }
                if (reverted) {
                    artifact = kept;
                    compiled = compile(ofKind(artifact, ArtifactFile.Kind.SOURCE), classpath);
                }
                write(artifact);
            }
        }

        boolean whole = compiled.success() && read;
        List<ArtifactFile> leftOut = new ArrayList<>();
        if (whole) {
            reached = 2;
            verdict = "not accepted";
        } else {
            for (String error : compiled.errors()) {
                if (!errors.contains(error)) {
                    errors.add(error);
                }
            }

            // A query file that does not compile is left out, and the items of the other query
            // files are judged. An entity file that does not compile fails every item.
            if (!compiled.success()) {
                compiled = salvage(ofKind(artifact, ArtifactFile.Kind.SOURCE), classpath, leftOut);
            }
            if (!compiled.success() || mappingUnread) {
                allItems("failed", read ? "the reply does not compile" : "a file of the reply is not read: " + String.join(", ", unread));
                return;
            }
            if (!leftOut.isEmpty()) {
                boolean one = leftOut.size() == 1;
                List<String> names = new ArrayList<>();
                for (ArtifactFile file : leftOut) {
                    names.add(file.name());
                }
                notes.add(String.join(", ", names) + (one ? " does" : " do") + " not compile and " + (one ? "is" : "are")
                        + " left out; the items that do not depend on " + (one ? "it" : "them") + " are judged");
            }
        }

        // ---- the database -------------------------------------------------------------------
        String fixture = input.items.isEmpty() ? null : Input.read(input.fixture);
        if (fixture == null) {
            Db.ensureDatabase();
        } else {
            Db.resetSchema(schema, fixture, 0);
            schemaCreated = true;
            server = Db.serverVersion();
            lastServer = server;
        }

        // ---- level 3: the target framework accepts the mapping ------------------------------
        Host host;
        List<String> hostNotes = new ArrayList<>();
        Host.Captured.clear();
        try {
            host = switch (target) {
                case "Hibernate" -> new HibernateHost(compiled, hostNotes);
                case "EclipseLink" -> new EclipseLinkHost(compiled, hostNotes);
                default -> new MyBatisHost(compiled, ofKind(artifact, ArtifactFile.Kind.MAPPING), hostNotes, LIMIT);
            };
        } catch (Throwable e) {
            notes.addAll(hostNotes);
            String what = target.equals("MyBatis") ? "building the session factory: " : "building the entity manager factory: ";
            // The verdict states the reason itself: an input without items has no item to carry it.
            String refusal = what + Main.describe(e);
            errors.add(refusal);
            allItems("failed", refusal);
            Host.Captured.clear();
            return;
        }
        notes.addAll(hostNotes);
        if (host instanceof JpaHost jpa) {
            List<String> simple = new ArrayList<>();
            for (String name : jpa.managedClasses()) {
                simple.add(name.substring(name.lastIndexOf('.') + 1));
            }
            notes.add("the persistence unit lists " + simple.size() + " classes: " + String.join(", ", simple));
        }

        if (whole) {
            reached = 3;
            verdict = "ran";
        }

        // ---- level 4: every item returns the reference rows ---------------------------------
        Map<String, Set<String>> declaredInLeftOut = new LinkedHashMap<>();
        for (ArtifactFile file : leftOut) {
            declaredInLeftOut.put(file.name(), JavaSource.scan(file.content()).names());
        }

        try (Host handle = host) {
            // The reference rows of every item are read first, over the fixture as it was loaded.
            List<List<Object[]>> expected = new ArrayList<>();
            for (Input.Item item : input.items) {
                expected.add(reference(item));
            }
            // The fingerprint of the tables of the schema: an item that changes them (DML in a
            // reply, a flush) is noted, and the fixture is loaded again before the next item.
            Map<String, String> baseline = schemaCreated ? Db.fingerprint(schema) : Map.of();
            for (int index = 0; index < input.items.size(); index++) {
                Map<String, Object> result = judge(input.items.get(index), expected.get(index), handle, compiled, artifact, declaredInLeftOut);
                items.add(result);
                String changed = Db.changes(baseline, Db.fingerprint(schema));
                if (changed == null) {
                    continue;
                }
                @SuppressWarnings("unchecked")
                List<Object> itemNotes = (List<Object>) result.get("notes");
                if (index + 1 == input.items.size()) {
                    itemNotes.add("the fixture changed during this item (" + changed + ")");
                    continue;
                }
                try {
                    Db.resetSchema(schema, fixture, 10);
                    itemNotes.add("the fixture changed during this item (" + changed + "); it was loaded again before the next item");
                } catch (JudgeException e) {
                    itemNotes.add("the fixture changed during this item (" + changed + ") and could not be loaded again, so the later items read it as this item left it: "
                            + e.getMessage());
                }
            }
        }
    }

    // ---- the files --------------------------------------------------------------------------

    /** The files of the reply under names that stay in the work folder and do not repeat, the schema substituted. */
    private List<ArtifactFile> artifact(Reply reply) {
        List<ArtifactFile> artifact = new ArrayList<>();
        Set<String> taken = new HashSet<>();
        for (Reply.File file : reply.files) {
            String name = Reply.safeName(file.name());
            if (!taken.add(name.toLowerCase(Locale.ROOT))) {
                int slash = name.lastIndexOf('/');
                int dot = name.lastIndexOf('.');
                String extension = dot > slash + 1 ? name.substring(dot) : "";
                String stem = name.substring(0, name.length() - extension.length());
                int number = 2;
                while (!taken.add((stem + "-" + number + extension).toLowerCase(Locale.ROOT))) {
                    number++;
                }
                name = stem + "-" + number + extension;
            }
            artifact.add(ArtifactFile.of(name, file.role(), file.content().replace("{{schema}}", schema), target));
        }
        return artifact;
    }

    private static List<ArtifactFile> ofKind(List<ArtifactFile> artifact, ArtifactFile.Kind kind) {
        List<ArtifactFile> files = new ArrayList<>();
        for (ArtifactFile file : artifact) {
            if (file.kind() == kind) {
                files.add(file);
            }
        }
        return files;
    }

    private void write(List<ArtifactFile> artifact) throws IOException {
        deleteQuietly(workFolder);
        Files.createDirectories(workFolder);
        for (ArtifactFile file : artifact) {
            Path path = workFolder.resolve(file.name());
            Files.createDirectories(path.getParent());
            Files.writeString(path, file.content(), StandardCharsets.UTF_8);
        }
    }

    /** What keeps a mapper document from being read as XML at all. The document type is not fetched. */
    private static List<String> xmlErrors(ArtifactFile file) {
        try {
            DocumentBuilderFactory factory = DocumentBuilderFactory.newInstance();
            factory.setValidating(false);
            factory.setFeature("http://apache.org/xml/features/nonvalidating/load-external-dtd", false);
            DocumentBuilder builder = factory.newDocumentBuilder();
            builder.setEntityResolver((publicId, systemId) -> new InputSource(new StringReader("")));
            builder.setErrorHandler(new DefaultHandler());
            builder.parse(new InputSource(new StringReader(file.content())));
            return List.of();
        } catch (SAXException | ParserConfigurationException | IOException e) {
            return List.of(file.name() + ": " + e.getMessage());
        }
    }

    // ---- compilation ------------------------------------------------------------------------

    /** One compilation into a directory of its own; its loader is closed when the judging ends. */
    private Compile.Compiled compile(List<ArtifactFile> sources, List<Path> classpath) throws IOException {
        Compile.Compiled compiled = Compile.compile(sources, classpath, classesRoot.resolve("c" + (compilations.size() + 1)));
        compilations.add(compiled);
        return compiled;
    }

    /**
     * What still compiles of a reply that does not compile as a whole: the files that are no
     * query files, and with them every query file that compiles beside them alone. The query
     * files left out are added to the list.
     */
    private Compile.Compiled salvage(List<ArtifactFile> sources, List<Path> classpath, List<ArtifactFile> leftOut) throws IOException {
        List<ArtifactFile> common = new ArrayList<>();
        List<ArtifactFile> queries = new ArrayList<>();
        for (ArtifactFile file : sources) {
            if (file.isQuery()) {
                queries.add(file);
            } else {
                common.add(file);
            }
        }

        Compile.Compiled base = compile(common, classpath);
        if (!base.success() || queries.isEmpty()) {
            return failed(base);
        }

        List<ArtifactFile> kept = new ArrayList<>();
        for (ArtifactFile query : queries) {
            List<ArtifactFile> trial = new ArrayList<>(common);
            trial.add(query);
            if (compile(trial, classpath).success()) {
                kept.add(query);
            }
        }
        if (kept.isEmpty() || kept.size() == queries.size()) {
            // No query file compiles, or each compiles alone and they do not compile together.
            return failed(base);
        }

        List<ArtifactFile> part = new ArrayList<>(common);
        part.addAll(kept);
        Compile.Compiled compiled = compile(part, classpath);
        if (compiled.success()) {
            for (ArtifactFile query : queries) {
                if (!kept.contains(query)) {
                    leftOut.add(query);
                }
            }
        }
        return compiled;
    }

    private static Compile.Compiled failed(Compile.Compiled compiled) {
        return new Compile.Compiled(false, compiled.errors(), compiled.classes(), null, compiled.sourceOfClass(), compiled.unresolved(), compiled.filesWithErrors());
    }

    // ---- one item ---------------------------------------------------------------------------

    /**
     * The reference rows of an item: its SQL over JDBC, the arguments as parameters, read by
     * position. A failure is a defect of the input.
     */
    private List<Object[]> reference(Input.Item item) {
        try {
            String sql = Input.read(input.directory.resolve(item.reference())).replace("{{schema}}", schema);
            return Db.reference(sql, item.args(), item.fields().size(), LIMIT);
        } catch (IOException | SQLException | RuntimeException e) {
            throw new JudgeException("the reference of the item " + item.name() + " (" + item.reference() + ") failed: " + Main.describe(e), e);
        }
    }

    private Map<String, Object> judge(Input.Item item, List<Object[]> expected, Host host, Compile.Compiled compiled,
                                      List<ArtifactFile> artifact, Map<String, Set<String>> declaredInLeftOut) {
        Map<String, Object> result = newItem(item.name());
        List<Object> itemNotes = new ArrayList<>();
        result.put("notes", itemNotes);
        long started = System.nanoTime();
        result.put("expected", expected.size());

        // The method of the reply, by name: the first letter in lower case, then as the item
        // writes it, then in any case.
        List<Method> methods = host.candidates();
        String name = item.query();
        String lower = lowerFirst(name);
        List<Method> named = named(methods, lower, false);
        if (named.isEmpty() && !lower.equals(name)) {
            named = named(methods, name, false);
            if (!named.isEmpty()) {
                itemNotes.add("the method is spelled " + name + ", its first letter in upper case");
            }
        }
        if (named.isEmpty()) {
            named = named(methods, name, true);
            if (!named.isEmpty()) {
                itemNotes.add("the method is spelled " + named.get(0).getName());
            }
        }
        if (named.isEmpty()) {
            // The class is named after the item and the method otherwise.
            for (Method candidate : methods) {
                String type = candidate.getDeclaringClass().getSimpleName();
                if (type.equalsIgnoreCase(name) || type.equalsIgnoreCase(name + "Query") || candidate.getName().equalsIgnoreCase(name + "Query")) {
                    named = List.of(candidate);
                    itemNotes.add("the method is " + type + "." + candidate.getName());
                    break;
                }
            }
        }
        if (named.isEmpty() && input.items.stream().map(Input.Item::query).distinct().count() == 1 && !methods.isEmpty()) {
            // The input has one item and the reply one query: a producer that was given no name
            // for the query (the source states none) cannot have written the item's.
            Set<String> names = new HashSet<>();
            for (Method candidate : methods) {
                names.add(candidate.getName());
            }
            if (names.size() == 1) {
                named = new ArrayList<>(methods);
                itemNotes.add("the method is " + methods.get(0).getDeclaringClass().getSimpleName() + "." + methods.get(0).getName()
                        + ", the only query of the reply for the only item of the input");
            }
        }
        if (named.isEmpty()) {
            String key = name.toLowerCase(Locale.ROOT);
            List<String> declaring = new ArrayList<>();
            for (Map.Entry<String, Set<String>> entry : declaredInLeftOut.entrySet()) {
                if (entry.getValue().contains(key) || entry.getValue().contains(key + "query")) {
                    declaring.add(entry.getKey());
                }
            }
            if (!declaring.isEmpty()) {
                result.put("status", "failed");
                result.put("error", String.join(", ", declaring) + " does not compile");
                return result;
            }

            result.put("status", "missing");
            if (methods.isEmpty()) {
                itemNotes.add(host.noCandidates());
            } else {
                List<String> listed = new ArrayList<>();
                for (Method candidate : methods) {
                    listed.add(candidate.getDeclaringClass().getSimpleName() + "." + candidate.getName());
                }
                itemNotes.add("the query methods of the reply: " + String.join(", ", listed));
            }
            return result;
        }
        Method method = named.size() == 1 ? named.get(0) : preferred(named, compiled, artifact, itemNotes);

        // The arguments, by name; parameters left over take arguments left over by position.
        Object[] arguments;
        try {
            arguments = bind(host.parameters(method), item, itemNotes);
        } catch (Throwable e) {
            result.put("status", "failed");
            result.put("error", "binding the arguments: " + Main.describe(e));
            return result;
        }

        // The call, under the time limit.
        Host.Captured.clear();
        Host.Executed executed;
        final Method called = method;
        final Object[] bound = arguments;
        Future<Host.Executed> call = executor.submit(() -> host.call(called, bound, item.fields(), LIMIT));
        try {
            executed = call.get(LIMIT, TimeUnit.SECONDS);
        } catch (TimeoutException e) {
            call.cancel(true);
            executor = newExecutor();
            result.put("status", "failed");
            result.put("error", "the item did not finish within " + LIMIT + " s");
            putSql(result);
            result.put("seconds", seconds(started));
            return result;
        } catch (ExecutionException | InterruptedException e) {
            result.put("status", "failed");
            result.put("error", Main.describe(e));
            putSql(result);
            result.put("seconds", seconds(started));
            return result;
        }

        itemNotes.addAll(executed.notes());
        result.put("actual", executed.count());
        putSql(result);
        result.put("seconds", seconds(started));

        if (executed.problem() != null) {
            result.put("status", "differs");
            itemNotes.add(executed.problem());
            return result;
        }

        compare(item, expected, executed.rows(), result, itemNotes);
        return result;
    }

    private static double seconds(long started) {
        return Math.round((System.nanoTime() - started) / 1e7) / 100.0;
    }

    private static void putSql(Map<String, Object> result) {
        String sql = Host.Captured.take();
        if (sql != null) {
            result.put("sql", sql);
        }
    }

    private static String lowerFirst(String name) {
        return name.isEmpty() ? name : Character.toLowerCase(name.charAt(0)) + name.substring(1);
    }

    private static List<Method> named(List<Method> methods, String name, boolean anyCase) {
        List<Method> named = new ArrayList<>();
        for (Method method : methods) {
            if (anyCase ? method.getName().equalsIgnoreCase(name) : method.getName().equals(name)) {
                named.add(method);
            }
        }
        return named;
    }

    private static void compare(Input.Item item, List<Object[]> expectedRaw, List<Object[]> actualRaw, Map<String, Object> result, List<Object> notes) {
        List<Values.Norm[]> expected = new ArrayList<>();
        for (Object[] row : expectedRaw) {
            expected.add(Values.normalizeRow(row));
        }
        List<Values.Norm[]> actual = new ArrayList<>();
        for (Object[] row : actualRaw) {
            actual.add(Values.normalizeRow(row));
        }

        // The Java type family of each field, where the two sides differ.
        for (int index = 0; index < item.fields().size(); index++) {
            Values.Norm left = firstValue(expected, index);
            Values.Norm right = firstValue(actual, index);
            if (left != null && right != null && !left.family().equals(right.family())) {
                notes.add(item.fields().get(index) + ": the reference gives " + left.family() + " (" + left.java() + "), the query "
                        + right.family() + " (" + right.java() + ")");
            }
        }

        // A multiset match: every expected row takes the first equal actual row not yet taken.
        boolean[] taken = new boolean[actual.size()];
        List<Values.Norm[]> missing = new ArrayList<>();
        for (Values.Norm[] row : expected) {
            int match = -1;
            for (int index = 0; index < actual.size(); index++) {
                if (!taken[index] && Values.sameRow(row, actual.get(index))) {
                    match = index;
                    break;
                }
            }
            if (match < 0) {
                missing.add(row);
            } else {
                taken[match] = true;
            }
        }
        List<Values.Norm[]> extra = new ArrayList<>();
        for (int index = 0; index < actual.size(); index++) {
            if (!taken[index]) {
                extra.add(actual.get(index));
            }
        }

        result.put("missingRows", firstTen(missing));
        result.put("extraRows", firstTen(extra));
        if (missing.size() > 10 || extra.size() > 10) {
            notes.add(missing.size() + " rows missing and " + extra.size() + " extra in all; the first ten of each are listed");
        }
        if (!missing.isEmpty() || !extra.isEmpty()) {
            result.put("status", "differs");
            return;
        }

        if (item.ordered()) {
            for (int index = 0; index < expected.size(); index++) {
                if (!Values.sameRow(expected.get(index), actual.get(index))) {
                    result.put("status", "differs");
                    notes.add("the same rows in another order; the first difference is at position " + (index + 1) + ": expected "
                            + Json.compact(Values.jsonRow(expected.get(index))) + ", got " + Json.compact(Values.jsonRow(actual.get(index))));
                    return;
                }
            }
        }

        result.put("status", "agrees");
    }

    /** The first value of the field that is not NULL, or null. */
    private static Values.Norm firstValue(List<Values.Norm[]> rows, int index) {
        for (Values.Norm[] row : rows) {
            if (index < row.length && row[index].kind() != Values.Kind.NULL) {
                return row[index];
            }
        }
        return null;
    }

    private static List<Object> firstTen(List<Values.Norm[]> rows) {
        List<Object> listed = new ArrayList<>();
        for (int index = 0; index < rows.size() && index < 10; index++) {
            listed.add(Values.jsonRow(rows.get(index)));
        }
        return listed;
    }

    private static Object[] bind(List<Host.Param> parameters, Input.Item item, List<Object> notes) {
        Object[] values = new Object[parameters.size()];
        boolean[] bound = new boolean[parameters.size()];
        Set<String> used = new HashSet<>();

        for (int index = 0; index < parameters.size(); index++) {
            String name = parameters.get(index).name();
            if (name == null) {
                continue;
            }
            String key = item.args().containsKey(name) ? name : null;
            if (key == null) {
                for (String candidate : item.args().keySet()) {
                    if (candidate.equalsIgnoreCase(name)) {
                        key = candidate;
                        break;
                    }
                }
            }
            if (key != null && !used.contains(key)) {
                values[index] = Values.bind(item.args().get(key), parameters.get(index).type());
                bound[index] = true;
                used.add(key);
            }
        }

        List<Integer> leftParameters = new ArrayList<>();
        for (int index = 0; index < parameters.size(); index++) {
            if (!bound[index]) {
                leftParameters.add(index);
            }
        }
        List<String> leftArgs = new ArrayList<>();
        for (String key : item.args().keySet()) {
            if (!used.contains(key)) {
                leftArgs.add(key);
            }
        }

        if (!leftParameters.isEmpty() && leftParameters.size() == leftArgs.size()) {
            for (int position = 0; position < leftParameters.size(); position++) {
                int index = leftParameters.get(position);
                values[index] = Values.bind(item.args().get(leftArgs.get(position)), parameters.get(index).type());
                String name = parameters.get(index).name();
                notes.add("the parameter " + (name == null ? "#" + (index + 1) : name) + " takes the argument " + leftArgs.get(position)
                        + " by position: " + (name == null ? "the class file keeps no name" : "the names differ"));
            }
            return values;
        }

        for (int index : leftParameters) {
            Host.Param parameter = parameters.get(index);
            throw new IllegalArgumentException("the method takes the parameter " + (parameter.name() == null ? "#" + (index + 1) : parameter.name())
                    + " (" + Values.raw(parameter.type()).getSimpleName() + ") and the item gives no argument for it; it gives "
                    + String.join(", ", item.args().keySet()));
        }

        for (String arg : leftArgs) {
            notes.add("the argument " + arg + " of the item is taken by no parameter of the method");
        }
        return values;
    }

    /** Of several methods with the name, the one in a file of role JavaQuery. */
    private static Method preferred(List<Method> named, Compile.Compiled compiled, List<ArtifactFile> artifact, List<Object> notes) {
        Map<String, String> roleOfFile = new HashMap<>();
        for (ArtifactFile file : artifact) {
            roleOfFile.put(file.name(), file.role());
        }
        for (Method method : named) {
            String source = compiled.sourceOfClass().get(method.getDeclaringClass().getName());
            if ("JavaQuery".equals(roleOfFile.get(source))) {
                notes.add(named.size() + " methods are named " + method.getName() + "; the one in a file of role JavaQuery ("
                        + method.getDeclaringClass().getSimpleName() + ") is run");
                return method;
            }
        }
        notes.add(named.size() + " methods are named " + named.get(0).getName() + "; the first (" + named.get(0).getDeclaringClass().getSimpleName() + ") is run");
        return named.get(0);
    }

    // ---- the verdict ------------------------------------------------------------------------

    private static Map<String, Object> newItem(String name) {
        Map<String, Object> item = new LinkedHashMap<>();
        item.put("name", name);
        item.put("status", "failed");
        item.put("expected", null);
        item.put("actual", null);
        item.put("missingRows", new ArrayList<Object>());
        item.put("extraRows", new ArrayList<Object>());
        item.put("error", null);
        item.put("sql", null);
        item.put("seconds", null);
        item.put("notes", new ArrayList<Object>());
        return item;
    }

    private void allItems(String status, String error) {
        for (Input.Item item : input.items) {
            Map<String, Object> result = newItem(item.name());
            result.put("status", status);
            result.put("error", error);
            items.add(result);
        }
    }

    /** Writes the verdict and prints its summary: one line for the verdict and one per item, tab-separated. */
    private void writeVerdict(java.io.PrintStream console) throws IOException {
        Matcher cell = CELL.matcher(attempt);
        Map<String, Object> document = new LinkedHashMap<>();
        document.put("attempt", attempt);
        document.put("cell", cell.find() ? cell.group(1) : "");
        document.put("input", input.id);
        document.put("target", target);
        document.put("normalized", normalize);
        document.put("server", server);
        document.put("files", files);
        document.put("reached", reached);
        document.put("verdict", verdict);
        document.put("errors", errors);
        document.put("notes", notes);
        document.put("repairs", repairs);
        document.put("items", items);

        if (output.getParent() != null) {
            Files.createDirectories(output.getParent());
        }
        Files.writeString(output, Json.write(document) + "\n", StandardCharsets.UTF_8);

        console.println("verdict\t" + attempt + "\t" + target + "\t" + (normalize ? "normalized" : "as received") + "\t" + reached + "\t" + verdict
                + "\t" + repairs.size());
        for (Object entry : items) {
            Map<?, ?> item = (Map<?, ?>) entry;
            String counts = item.get("expected") != null || item.get("actual") != null
                    ? "expected " + (item.get("expected") == null ? "-" : item.get("expected")) + ", actual " + (item.get("actual") == null ? "-" : item.get("actual"))
                    : "";
            String missing = item.get("missingRows") instanceof List<?> missingRows && !missingRows.isEmpty() ? ", " + missingRows.size() + " missing" : "";
            String extra = item.get("extraRows") instanceof List<?> extraRows && !extraRows.isEmpty() ? ", " + extraRows.size() + " extra" : "";
            String error = item.get("error") != null ? (counts.isEmpty() ? "" : " - ") + shorten(String.valueOf(item.get("error"))) : "";
            console.println("item\t" + item.get("name") + "\t" + item.get("status") + "\t" + counts + missing + extra + error);
        }
        console.flush();
    }

    private static String shorten(String text) {
        text = text.replace("\r\n", " ").replace('\n', ' ').replace('\t', ' ');
        return text.length() <= 200 ? text : text.substring(0, 200) + " ...";
    }

    /** Removes what the judging leaves behind: the loaders, the schema, the class files, a work folder nobody asked for. */
    private void cleanUp() {
        for (Compile.Compiled compiled : compilations) {
            Compile.close(compiled);
        }
        if (schemaCreated && !"1".equals(System.getenv("EXPERIMENTS_KEEP_SCHEMA"))) {
            try {
                Db.dropSchema(schema);
            } catch (SQLException | RuntimeException e) {
                System.err.println("the schema " + schema + " was not dropped: " + e.getMessage());
            }
        }
        deleteQuietly(classesRoot);
        if (workIsTemporary) {
            deleteQuietly(workFolder);
        }
    }

    private static void deleteQuietly(Path directory) {
        if (!Files.exists(directory)) {
            return;
        }
        try (Stream<Path> walk = Files.walk(directory)) {
            walk.sorted(Comparator.reverseOrder()).forEach(path -> {
                try {
                    Files.delete(path);
                } catch (IOException e) {
                    // left behind
                }
            });
        } catch (IOException | RuntimeException e) {
            // left behind
        }
    }
}
