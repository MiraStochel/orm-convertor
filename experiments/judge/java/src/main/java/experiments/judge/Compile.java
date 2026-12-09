package experiments.judge;

import com.sun.source.util.JavacTask;
import java.io.IOException;
import java.net.URI;
import java.net.URISyntaxException;
import java.net.URLClassLoader;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.LinkedHashSet;
import java.util.List;
import java.util.Locale;
import java.util.Map;
import java.util.Set;
import java.util.regex.Matcher;
import java.util.regex.Pattern;
import java.util.stream.Stream;
import javax.tools.Diagnostic;
import javax.tools.DiagnosticCollector;
import javax.tools.FileObject;
import javax.tools.ForwardingJavaFileManager;
import javax.tools.JavaCompiler;
import javax.tools.JavaFileManager;
import javax.tools.JavaFileObject;
import javax.tools.SimpleJavaFileObject;
import javax.tools.StandardJavaFileManager;
import javax.tools.StandardLocation;
import javax.tools.ToolProvider;

/**
 * The Java files of a reply compiled in-process with javax.tools into one directory, against
 * the class path of the target alone, with {@code -parameters} so that the class files keep
 * the names of the parameters.
 */
final class Compile {

    /**
     * The outcome: the errors, the loader over the classes, for each class the reply file it
     * came from, for each file the simple names the compiler could not resolve as a class, and
     * the names of the files an error lies in.
     */
    record Compiled(boolean success, List<String> errors, Path classes, URLClassLoader loader,
                    Map<String, String> sourceOfClass, Map<String, Set<String>> unresolved, Set<String> filesWithErrors) {
    }

    /** The symbol line of javac's "cannot find symbol": a class, or a name in the place of a qualifier. */
    private static final Pattern SYMBOL = Pattern.compile("symbol:\\s+(?:class|variable)\\s+([A-Za-z_$][A-Za-z0-9_$]*)(?=\\s|$)");

    private Compile() {
    }

    private static JavaCompiler compiler() {
        JavaCompiler compiler = ToolProvider.getSystemJavaCompiler();
        if (compiler == null) {
            throw new JudgeException("no Java compiler in this runtime; a JDK is needed");
        }
        return compiler;
    }

    /** The syntax errors of a Java file: what keeps it from being read as Java at all. */
    static List<String> syntaxErrors(ArtifactFile file) throws IOException {
        JavaCompiler compiler = compiler();
        DiagnosticCollector<JavaFileObject> diagnostics = new DiagnosticCollector<>();
        List<JavaFileObject> units = new ArrayList<>();
        units.add(new Source(file));
        try (StandardJavaFileManager manager = compiler.getStandardFileManager(diagnostics, null, StandardCharsets.UTF_8)) {
            JavacTask task = (JavacTask) compiler.getTask(null, manager, diagnostics, List.of("-proc:none", "-nowarn", "-Xlint:none"), null, units);
            task.parse();
        }
        return errors(diagnostics);
    }

    static Compiled compile(List<ArtifactFile> sources, List<Path> classpath, Path classes) throws IOException {
        JavaCompiler compiler = compiler();

        Files.createDirectories(classes);
        DiagnosticCollector<JavaFileObject> diagnostics = new DiagnosticCollector<>();
        Map<String, String> sourceOfClass = new LinkedHashMap<>();
        List<JavaFileObject> units = new ArrayList<>();
        for (ArtifactFile file : sources) {
            units.add(new Source(file));
        }

        boolean success = true;
        if (!units.isEmpty()) {
            try (StandardJavaFileManager standard = compiler.getStandardFileManager(diagnostics, null, StandardCharsets.UTF_8)) {
                standard.setLocationFromPaths(StandardLocation.CLASS_OUTPUT, List.of(classes));
                standard.setLocationFromPaths(StandardLocation.CLASS_PATH, classpath);
                JavaFileManager manager = new ForwardingJavaFileManager<>(standard) {
                    @Override
                    public JavaFileObject getJavaFileForOutput(Location location, String className, JavaFileObject.Kind kind, FileObject sibling) throws IOException {
                        if (sibling instanceof Source source) {
                            sourceOfClass.put(className, source.file.name());
                        }
                        return super.getJavaFileForOutput(location, className, kind, sibling);
                    }
                };
                List<String> options = List.of("-encoding", "UTF-8", "-parameters", "-proc:none", "-nowarn", "-Xlint:none");
                success = compiler.getTask(null, manager, diagnostics, options, null, units).call();
            }
        }

        List<String> errors = errors(diagnostics);
        Map<String, Set<String>> unresolved = new LinkedHashMap<>();
        Set<String> filesWithErrors = new LinkedHashSet<>();
        for (Diagnostic<? extends JavaFileObject> diagnostic : diagnostics.getDiagnostics()) {
            if (diagnostic.getKind() == Diagnostic.Kind.ERROR && diagnostic.getSource() instanceof Source erroneous) {
                filesWithErrors.add(erroneous.file.name());
            }
            String code = diagnostic.getCode();
            if (diagnostic.getKind() == Diagnostic.Kind.ERROR && code != null && code.startsWith("compiler.err.cant.resolve")
                    && diagnostic.getSource() instanceof Source source) {
                Matcher symbol = SYMBOL.matcher(diagnostic.getMessage(Locale.ENGLISH).replace("\r\n", "\n"));
                if (symbol.find()) {
                    unresolved.computeIfAbsent(source.file.name(), name -> new LinkedHashSet<>()).add(symbol.group(1));
                }
            }
        }

        boolean compiled = success && errors.isEmpty();
        URLClassLoader loader = compiled
                ? new URLClassLoader("reply", new java.net.URL[] {classes.toUri().toURL()}, Compile.class.getClassLoader())
                : null;
        return new Compiled(compiled, errors, classes, loader, sourceOfClass, unresolved, filesWithErrors);
    }

    private static List<String> errors(DiagnosticCollector<JavaFileObject> diagnostics) {
        List<String> errors = new ArrayList<>();
        for (Diagnostic<? extends JavaFileObject> diagnostic : diagnostics.getDiagnostics()) {
            if (diagnostic.getKind() == Diagnostic.Kind.ERROR) {
                String where = diagnostic.getSource() instanceof Source source ? source.file.name() : "?";
                String error = where + "(" + diagnostic.getLineNumber() + "," + diagnostic.getColumnNumber() + "): error: "
                        + diagnostic.getMessage(Locale.ENGLISH).replace("\r\n", "\n").replace('\n', ' ');
                if (!errors.contains(error)) {
                    errors.add(error);
                }
            }
        }
        return errors;
    }

    /** Closes the loader of a compilation that is not used further. */
    static void close(Compiled compiled) {
        if (compiled != null && compiled.loader() != null) {
            try {
                compiled.loader().close();
            } catch (IOException e) {
                // Nothing depends on it.
            }
        }
    }

    /** The class names under a directory of class files. */
    static List<String> classNames(Path classes) throws IOException {
        List<String> names = new ArrayList<>();
        try (Stream<Path> walk = Files.walk(classes)) {
            walk.filter(path -> path.toString().endsWith(".class")).sorted().forEach(path -> {
                String relative = classes.relativize(path).toString().replace('\\', '/');
                names.add(relative.substring(0, relative.length() - ".class".length()).replace('/', '.'));
            });
        }
        return names;
    }

    /** The jars of a lib directory. */
    static List<Path> jars(Path directory) {
        List<Path> jars = new ArrayList<>();
        try (Stream<Path> list = Files.list(directory)) {
            list.filter(path -> path.toString().endsWith(".jar")).sorted().forEach(jars::add);
        } catch (IOException e) {
            throw new JudgeException("the class path of the target is not at " + directory + ": " + e, e);
        }
        if (jars.isEmpty()) {
            throw new JudgeException("the class path of the target at " + directory + " holds no jar");
        }
        return jars;
    }

    /** A file of the reply as a compilation unit; the compiler sees the file under its own name. */
    private static final class Source extends SimpleJavaFileObject {
        final ArtifactFile file;

        Source(ArtifactFile file) {
            super(uri(file.name()), JavaFileObject.Kind.SOURCE);
            this.file = file;
        }

        private static URI uri(String name) {
            String base = name.substring(name.lastIndexOf('/') + 1);
            try {
                return new URI("string", null, "/" + base, null);
            } catch (URISyntaxException e) {
                throw new IllegalArgumentException(e);
            }
        }

        @Override
        public CharSequence getCharContent(boolean ignoreEncodingErrors) {
            return file.content();
        }
    }
}
