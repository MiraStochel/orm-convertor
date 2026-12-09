package experiments.judge;

import java.util.List;
import java.util.Locale;

/** A file of the artifact as the judge works with it: the schema substituted, the kind decided. */
record ArtifactFile(String name, String role, String content, ArtifactFile.Kind kind) {

    /** How the judge uses a file of a reply. */
    enum Kind {
        /** Java source: compiled. */
        SOURCE,
        /** A mapper document of MyBatis: handed to the configuration. */
        MAPPING,
        /** A query text beside its method, or a file the target has no use for: written out and not read. */
        TEXT,
        /** A file whose name does not carry the extension of its role: written out and left out. */
        LEFT_OUT,
    }

    static ArtifactFile of(String name, String role, String content, String target) {
        return new ArtifactFile(name, role, content, kindOf(name, role, target));
    }

    /** The same file under another name or with another content; the kind is decided again. */
    ArtifactFile with(String newName, String newContent, String target) {
        return of(newName, role, newContent, target);
    }

    boolean isQuery() {
        return role.equals("JavaQuery");
    }

    /** The roles of the reply format, per Java target. */
    static List<String> rolesOf(String target) {
        return switch (target) {
            case "Hibernate", "EclipseLink" -> List.of("JavaEntity", "JavaQuery", "JpqlQuery", "SqlQuery");
            case "MyBatis" -> List.of("JavaEntity", "XML", "JavaQuery");
            default -> List.of();
        };
    }

    /** The extension the role of a file implies, or null where the role implies none. */
    static String extensionOf(String role) {
        return switch (role) {
            case "JavaEntity", "JavaQuery" -> ".java";
            case "XML" -> ".xml";
            case "JpqlQuery" -> ".jpql";
            case "SqlQuery" -> ".sql";
            default -> null;
        };
    }

    /** Whether the name carries the extension of the role. */
    static boolean fits(String name, String role) {
        String extension = extensionOf(role);
        return extension == null || name.toLowerCase(Locale.ROOT).endsWith(extension);
    }

    /**
     * The kind of a file. A role of the target decides, and the name has to carry its extension.
     * A file that states no role, or a role the target does not have, is taken by its extension.
     */
    static Kind kindOf(String name, String role, String target) {
        if (rolesOf(target).contains(role)) {
            if (!fits(name, role)) {
                return Kind.LEFT_OUT;
            }
            return role.startsWith("Java") ? Kind.SOURCE : role.equals("XML") ? Kind.MAPPING : Kind.TEXT;
        }
        String lower = name.toLowerCase(Locale.ROOT);
        if (lower.endsWith(".java")) {
            return Kind.SOURCE;
        }
        return target.equals("MyBatis") && lower.endsWith(".xml") ? Kind.MAPPING : Kind.TEXT;
    }

    /** What the verdict notes about the kind of the file, or null where its role and name agree. */
    String note(String target) {
        if (rolesOf(target).contains(role)) {
            return kind == Kind.LEFT_OUT
                    ? name + " has the role " + role + " and not the extension " + extensionOf(role) + ": the file is left out"
                    : null;
        }
        String use = switch (kind) {
            case SOURCE -> "compiled as Java by its extension";
            case MAPPING -> "read as a mapper document by its extension";
            default -> "not read";
        };
        return role.isEmpty()
                ? name + " states no role: " + use
                : name + " states the role " + role + ", which " + target + " does not have: " + use;
    }
}
