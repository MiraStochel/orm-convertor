package experiments.judge;

import java.lang.reflect.Modifier;
import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Locale;
import java.util.Map;
import java.util.Set;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

/**
 * The closed list of repairs of the file envelope that --normalize applies: the extension of a
 * role, one file per public top-level type, a wrapper type around a bare method (for MyBatis the
 * interface a mapper document of the reply names for its statements), the namespace of a MyBatis
 * mapper document, an import of the target's standard list. No repair reads or
 * writes a mapping annotation, a type or a query text.
 */
final class Normalize {

    /** The types of the Java platform a file may get an import for, whatever the target. */
    static final List<String> PLATFORM_TYPES = List.of(
            "java.io.Serializable",
            "java.math.BigDecimal", "java.math.BigInteger",
            "java.time.Duration", "java.time.Instant", "java.time.LocalDate", "java.time.LocalDateTime", "java.time.LocalTime",
            "java.time.OffsetDateTime", "java.time.ZonedDateTime",
            "java.util.ArrayList", "java.util.Collection", "java.util.Collections", "java.util.HashMap", "java.util.HashSet",
            "java.util.LinkedHashMap", "java.util.List", "java.util.Map", "java.util.Objects", "java.util.Optional", "java.util.Set",
            "java.util.UUID",
            "java.util.stream.Collectors");

    /** The packages of the target whose public types a file may get an import for, in the order they are asked. */
    static List<String> packagesOf(String target) {
        return switch (target) {
            case "Hibernate" -> List.of("jakarta.persistence", "org.hibernate.annotations");
            case "EclipseLink" -> List.of("jakarta.persistence", "org.eclipse.persistence.annotations", "org.eclipse.persistence.config");
            case "MyBatis" -> List.of("org.apache.ibatis.annotations");
            default -> List.of();
        };
    }

    private static final Pattern XML_COMMENT = Pattern.compile("<!--.*?-->", Pattern.DOTALL);
    private static final Pattern STATEMENT = Pattern.compile("<\\s*(select|insert|update|delete)\\b");
    private static final Pattern MAPPER = Pattern.compile("<mapper\\b[^>]*>");
    private static final Pattern NAMESPACE = Pattern.compile("\\bnamespace\\s*=\\s*([\"'])([^\"']*)\\1");
    private static final Pattern STATEMENT_ID = Pattern.compile("<\\s*(?:select|insert|update|delete)\\b[^>]*?\\bid\\s*=\\s*([\"'])([^\"']*)\\1");

    private Normalize() {
    }

    /** The repairs that need no compilation, in this order: extension, one file per public type, wrapper, namespace. */
    static List<ArtifactFile> envelope(List<ArtifactFile> files, String target, List<Object> repairs, List<Object> notes) {
        List<ArtifactFile> current = extensions(files, target, repairs, notes);
        current = split(current, target, repairs, notes);
        current = wrap(current, target, repairs, notes);
        if (target.equals("MyBatis")) {
            current = namespaces(current, target, repairs);
        }
        return current;
    }

    private static Set<String> namesOf(List<ArtifactFile> files) {
        Set<String> names = new HashSet<>();
        for (ArtifactFile file : files) {
            names.add(file.name().toLowerCase(Locale.ROOT));
        }
        return names;
    }

    // ---- the extension of a role ------------------------------------------------------------

    /**
     * A file of a role of the target whose name lacks the extension of the role gets it:
     * appended, or in the place of an extension no role of the target implies.
     */
    private static List<ArtifactFile> extensions(List<ArtifactFile> files, String target, List<Object> repairs, List<Object> notes) {
        Set<String> taken = namesOf(files);
        List<ArtifactFile> result = new ArrayList<>();
        for (ArtifactFile file : files) {
            String extension = ArtifactFile.extensionOf(file.role());
            if (!ArtifactFile.rolesOf(target).contains(file.role()) || extension == null || ArtifactFile.fits(file.name(), file.role())) {
                result.add(file);
                continue;
            }

            int slash = file.name().lastIndexOf('/');
            String folder = file.name().substring(0, slash + 1);
            String stem = file.name().substring(slash + 1);
            int dot = stem.lastIndexOf('.');
            if (dot > 0) {
                // The extension of another role of the target: the role or the name is wrong, and the judge does not choose.
                String present = stem.substring(dot).toLowerCase(Locale.ROOT);
                boolean ofAnotherRole = false;
                for (String role : ArtifactFile.rolesOf(target)) {
                    if (present.equals(ArtifactFile.extensionOf(role))) {
                        ofAnotherRole = true;
                    }
                }
                if (ofAnotherRole) {
                    notes.add(file.name() + " is not renamed: its extension is the extension of another role");
                    result.add(file);
                    continue;
                }
                stem = stem.substring(0, dot);
            }
            String renamed = folder + (stem.toLowerCase(Locale.ROOT).endsWith(extension) ? stem : stem + extension);

            if (taken.contains(renamed.toLowerCase(Locale.ROOT))) {
                notes.add(file.name() + " is not renamed to " + renamed + ": the reply holds a file of that name");
                result.add(file);
                continue;
            }
            taken.remove(file.name().toLowerCase(Locale.ROOT));
            taken.add(renamed.toLowerCase(Locale.ROOT));
            repairs.add(file.name() + ": renamed to " + renamed + ", the extension of the role " + file.role() + ".");
            result.add(file.with(renamed, file.content(), target));
        }
        return result;
    }

    // ---- one file per public top-level type -------------------------------------------------

    /** A Java file with two or more public top-level types becomes one file per public type, each with the package and the imports of the original. */
    private static List<ArtifactFile> split(List<ArtifactFile> files, String target, List<Object> repairs, List<Object> notes) {
        Set<String> taken = namesOf(files);
        List<ArtifactFile> result = new ArrayList<>();
        for (ArtifactFile file : files) {
            if (file.kind() != ArtifactFile.Kind.SOURCE) {
                result.add(file);
                continue;
            }
            JavaSource source = JavaSource.scan(file.content());
            List<JavaSource.Type> owners = new ArrayList<>();
            for (JavaSource.Type type : source.types()) {
                if (type.isPublic()) {
                    owners.add(type);
                }
            }
            if (owners.size() < 2) {
                result.add(file);
                continue;
            }

            String folder = file.name().substring(0, file.name().lastIndexOf('/') + 1);
            List<String> names = new ArrayList<>();
            String clash = null;
            for (JavaSource.Type owner : owners) {
                String name = folder + owner.name() + ".java";
                if (!name.equalsIgnoreCase(file.name()) && taken.contains(name.toLowerCase(Locale.ROOT))) {
                    clash = name;
                }
                names.add(name);
            }
            if (clash != null) {
                notes.add(file.name() + " is not split into one file per public type: the reply holds a file named " + clash);
                result.add(file);
                continue;
            }

            // A type that is not public stays with the public type before it, or with the first.
            String header = file.content().substring(0, source.headerEnd());
            List<StringBuilder> parts = new ArrayList<>();
            for (int index = 0; index < owners.size(); index++) {
                parts.add(new StringBuilder(header));
            }
            int owner = 0;
            int seen = -1;
            int last = source.headerEnd();
            for (JavaSource.Type type : source.types()) {
                if (type.isPublic()) {
                    seen++;
                    owner = seen;
                }
                parts.get(owner).append(file.content(), type.start(), type.end());
                last = type.end();
            }
            parts.get(owner).append(file.content().substring(last));

            taken.remove(file.name().toLowerCase(Locale.ROOT));
            for (int index = 0; index < owners.size(); index++) {
                taken.add(names.get(index).toLowerCase(Locale.ROOT));
                String content = parts.get(index).toString();
                result.add(file.with(names.get(index), content.endsWith("\n") ? content : content + "\n", target));
            }
            repairs.add(file.name() + ": split into " + String.join(", ", names) + ", one public top-level type in each.");
        }
        return result;
    }

    // ---- the wrapper of a bare method -------------------------------------------------------

    /**
     * A Java file that holds no type, only its package, its imports and methods, gets a public
     * class named after the file around the methods - for MyBatis a public interface, where no
     * method has a body. For MyBatis, where every method of the file is the `id` of a statement
     * of mapper documents of the reply that name one namespace, the interface is the one that
     * namespace names, in its package, and the file takes its name: the reply has said which
     * interface its statements belong to.
     */
    private static List<ArtifactFile> wrap(List<ArtifactFile> files, String target, List<Object> repairs, List<Object> notes) {
        Map<String, Set<String>> namespacesOfId = target.equals("MyBatis") ? statementNamespaces(files) : Map.of();
        Set<String> taken = namesOf(files);
        Set<String> declared = new HashSet<>();
        for (ArtifactFile file : files) {
            if (file.kind() == ArtifactFile.Kind.SOURCE) {
                JavaSource scanned = JavaSource.scan(file.content());
                for (JavaSource.Type type : scanned.types()) {
                    declared.add(scanned.packageName().isEmpty() ? type.name() : scanned.packageName() + "." + type.name());
                }
            }
        }

        // The package of the files that declare types, where they state exactly one: a bare method
        // without a package statement belongs beside the classes it names.
        java.util.Set<String> packages = new java.util.TreeSet<>();
        for (ArtifactFile file : files) {
            if (file.kind() == ArtifactFile.Kind.SOURCE) {
                JavaSource scannedTypes = JavaSource.scan(file.content());
                if (!scannedTypes.types().isEmpty()) {
                    packages.add(scannedTypes.packageName());
                }
            }
        }
        String typesPackage = packages.size() == 1 && !packages.iterator().next().isEmpty() ? packages.iterator().next() : null;

        List<ArtifactFile> result = new ArrayList<>();
        for (ArtifactFile file : files) {
            if (file.kind() != ArtifactFile.Kind.SOURCE) {
                result.add(file);
                continue;
            }
            JavaSource source = JavaSource.scan(file.content());
            String body = source.mask().substring(source.headerEnd());
            if (!source.types().isEmpty() || !body.contains("(")) {
                result.add(file);
                continue;
            }

            String base = file.name().substring(file.name().lastIndexOf('/') + 1);
            base = base.substring(0, base.length() - ".java".length());
            if (!isIdentifier(base)) {
                notes.add(file.name() + " holds a bare method and gets no wrapper: its name is no Java identifier");
                result.add(file);
                continue;
            }

            String kind = target.equals("MyBatis") && !body.contains("{") ? "interface" : "class";
            String header = file.content().substring(0, source.headerEnd());

            // MyBatis: the interface the namespace of the statements of these methods names.
            String named = kind.equals("interface") ? namedInterface(methodNames(body), namespacesOfId) : null;
            String folder = file.name().substring(0, file.name().lastIndexOf('/') + 1);
            if (named != null) {
                int dot = named.lastIndexOf('.');
                String namedPackage = dot < 0 ? "" : named.substring(0, dot);
                String simple = named.substring(dot + 1);
                String renamed = folder + simple + ".java";
                boolean fits = isIdentifier(simple)
                        && (source.packageName().isEmpty() || source.packageName().equals(namedPackage))
                        && !declared.contains(named)
                        && (renamed.equalsIgnoreCase(file.name()) || !taken.contains(renamed.toLowerCase(Locale.ROOT)));
                if (fits) {
                    if (source.packageName().isEmpty() && !namedPackage.isEmpty()) {
                        header = "package " + namedPackage + ";" + (header.isBlank() ? "" : "\n\n" + header.strip());
                    }
                    String content = header + (header.isEmpty() ? "" : "\n\n")
                            + "public interface " + simple + " {\n"
                            + file.content().substring(source.headerEnd()).strip() + "\n"
                            + "}\n";
                    taken.remove(file.name().toLowerCase(Locale.ROOT));
                    taken.add(renamed.toLowerCase(Locale.ROOT));
                    declared.add(named);
                    repairs.add(file.name() + ": the bare method is wrapped in the public interface " + simple
                            + (namedPackage.isEmpty() ? "" : " of the package " + namedPackage)
                            + ", which the mapper document of its statement names as its namespace"
                            + (renamed.equals(file.name()) ? "." : "; the file is named " + renamed + "."));
                    result.add(file.with(renamed, content, target));
                    continue;
                }
                notes.add(file.name() + " is not wrapped in the interface " + named + " its mapper document names: "
                        + "the name is no identifier, the file states another package, or the reply holds that type or a file of its name");
            }

            boolean placed = source.packageName().isEmpty() && typesPackage != null;
            if (placed) {
                header = "package " + typesPackage + ";" + (header.isBlank() ? "" : "\n\n" + header.strip());
            }
            String content = header + (header.isEmpty() ? "" : "\n\n")
                    + "public " + kind + " " + base + " {\n"
                    + file.content().substring(source.headerEnd()).strip() + "\n"
                    + "}\n";
            repairs.add(file.name() + ": the bare method is wrapped in the public " + kind + " " + base
                    + (placed ? " of the package " + typesPackage : "") + ".");
            result.add(file.with(file.name(), content, target));
        }
        return result;
    }

    /** The ids of the statements of the mapper documents of the reply, each with the namespaces of the documents that hold it. */
    private static Map<String, Set<String>> statementNamespaces(List<ArtifactFile> files) {
        Map<String, Set<String>> result = new java.util.HashMap<>();
        for (ArtifactFile file : files) {
            if (file.kind() != ArtifactFile.Kind.MAPPING) {
                continue;
            }
            String plain = XML_COMMENT.matcher(file.content()).replaceAll(match -> " ".repeat(match.group().length()));
            Matcher element = MAPPER.matcher(plain);
            if (!element.find()) {
                continue;
            }
            Matcher attribute = NAMESPACE.matcher(plain);
            attribute.region(element.start(), element.end());
            if (!attribute.find() || attribute.group(2).isBlank()) {
                continue;
            }
            String namespace = attribute.group(2).strip();
            Matcher statement = STATEMENT_ID.matcher(plain);
            while (statement.find()) {
                result.computeIfAbsent(statement.group(2).strip(), id -> new java.util.TreeSet<>()).add(namespace);
            }
        }
        return result;
    }

    /** The names of the methods a bare body declares: an identifier before a parenthesis at depth 0 that no `@` precedes. */
    private static List<String> methodNames(String maskedBody) {
        List<String> names = new ArrayList<>();
        int depth = 0;
        for (int index = 0; index < maskedBody.length(); index++) {
            char c = maskedBody.charAt(index);
            if (c == '(') {
                if (depth == 0) {
                    int end = index;
                    while (end > 0 && Character.isWhitespace(maskedBody.charAt(end - 1))) {
                        end--;
                    }
                    int start = end;
                    while (start > 0 && Character.isJavaIdentifierPart(maskedBody.charAt(start - 1))) {
                        start--;
                    }
                    if (start < end && (start == 0 || maskedBody.charAt(start - 1) != '@')) {
                        names.add(maskedBody.substring(start, end));
                    }
                }
                depth++;
            } else if (c == ')') {
                depth = Math.max(0, depth - 1);
            } else if (c == '{' || c == '}') {
                depth = 0;
            }
        }
        return names;
    }

    /** The one namespace the statements of every method name, or null where a method has none or they name several. */
    private static String namedInterface(List<String> methods, Map<String, Set<String>> namespacesOfId) {
        if (methods.isEmpty()) {
            return null;
        }
        Set<String> namespaces = new java.util.TreeSet<>();
        for (String method : methods) {
            Set<String> of = namespacesOfId.get(method);
            if (of == null) {
                return null;
            }
            namespaces.addAll(of);
        }
        return namespaces.size() == 1 ? namespaces.iterator().next() : null;
    }

    private static boolean isIdentifier(String name) {
        if (name.isEmpty() || !Character.isJavaIdentifierStart(name.charAt(0))) {
            return false;
        }
        for (int index = 1; index < name.length(); index++) {
            if (!Character.isJavaIdentifierPart(name.charAt(index))) {
                return false;
            }
        }
        return true;
    }

    // ---- the namespace of a mapper document -------------------------------------------------

    /**
     * MyBatis: where the reply declares exactly one interface, a mapper document that holds a
     * statement and whose namespace is not that interface gets it as its namespace.
     */
    private static List<ArtifactFile> namespaces(List<ArtifactFile> files, String target, List<Object> repairs) {
        List<String> interfaces = new ArrayList<>();
        for (ArtifactFile file : files) {
            if (file.kind() != ArtifactFile.Kind.SOURCE) {
                continue;
            }
            JavaSource source = JavaSource.scan(file.content());
            for (JavaSource.Type type : source.types()) {
                if (type.kind().equals("interface")) {
                    interfaces.add(source.packageName().isEmpty() ? type.name() : source.packageName() + "." + type.name());
                }
            }
        }
        if (interfaces.size() != 1) {
            return files;
        }
        String mapper = interfaces.get(0);

        List<ArtifactFile> result = new ArrayList<>();
        for (ArtifactFile file : files) {
            if (file.kind() != ArtifactFile.Kind.MAPPING) {
                result.add(file);
                continue;
            }
            String content = file.content();
            String plain = XML_COMMENT.matcher(content).replaceAll(match -> " ".repeat(match.group().length()));
            Matcher element = MAPPER.matcher(plain);
            if (!STATEMENT.matcher(plain).find() || !element.find()) {
                result.add(file);
                continue;
            }

            Matcher attribute = NAMESPACE.matcher(plain);
            attribute.region(element.start(), element.end());
            String repaired;
            String stated;
            if (attribute.find()) {
                stated = content.substring(attribute.start(2), attribute.end(2));
                if (stated.equals(mapper)) {
                    result.add(file);
                    continue;
                }
                repaired = content.substring(0, attribute.start(2)) + mapper + content.substring(attribute.end(2));
            } else {
                stated = "";
                int at = element.start() + "<mapper".length();
                repaired = content.substring(0, at) + " namespace=\"" + mapper + "\"" + content.substring(at);
            }
            repairs.add(file.name() + ": the namespace is set to " + mapper + ", the one mapper interface of the reply; it named "
                    + (stated.isEmpty() ? "none" : stated) + ".");
            result.add(file.with(file.name(), repaired, target));
        }
        return result;
    }

    // ---- an import of the standard list -----------------------------------------------------

    /**
     * The type of the target's standard list with the simple name, or null: a type of
     * {@link #PLATFORM_TYPES}, or a public type of one of {@link #packagesOf the target's packages}.
     */
    static String standard(String target, String simpleName) {
        for (String type : PLATFORM_TYPES) {
            if (type.endsWith("." + simpleName)) {
                return type;
            }
        }
        for (String name : packagesOf(target)) {
            try {
                Class<?> type = Class.forName(name + "." + simpleName, false, Normalize.class.getClassLoader());
                if (Modifier.isPublic(type.getModifiers())) {
                    return name + "." + simpleName;
                }
            } catch (ClassNotFoundException | LinkageError e) {
                // The package has no such type.
            }
        }
        return null;
    }

    /**
     * The files with the imports the failed compilation asks for: a file gets a single-type
     * import for every simple name the compiler could not resolve in it and the standard list
     * of the target holds. The types added are collected per file. Null where no file gets one.
     */
    static List<ArtifactFile> imports(List<ArtifactFile> files, Map<String, Set<String>> unresolved, String target,
                                      Map<String, List<String>> imported) {
        boolean changed = false;
        List<ArtifactFile> result = new ArrayList<>();
        for (ArtifactFile file : files) {
            Set<String> names = unresolved.get(file.name());
            if (names == null || file.kind() != ArtifactFile.Kind.SOURCE) {
                result.add(file);
                continue;
            }
            JavaSource source = JavaSource.scan(file.content());
            List<String> added = new ArrayList<>();
            for (String name : names) {
                String type = standard(target, name);
                if (type != null && !source.imports(type) && !added.contains(type)) {
                    added.add(type);
                }
            }
            if (added.isEmpty()) {
                result.add(file);
                continue;
            }

            StringBuilder lines = new StringBuilder();
            for (String type : added) {
                lines.append("import ").append(type).append(";\n");
            }
            int at = source.packageEnd();
            String content = at == 0
                    ? lines + file.content()
                    : file.content().substring(0, at) + "\n" + lines + file.content().substring(at);
            imported.computeIfAbsent(file.name(), name -> new ArrayList<>()).addAll(added);
            result.add(file.with(file.name(), content, target));
            changed = true;
        }
        return changed ? result : null;
    }
}
