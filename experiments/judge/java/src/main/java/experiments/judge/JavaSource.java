package experiments.judge;

import java.util.ArrayList;
import java.util.LinkedHashSet;
import java.util.List;
import java.util.Locale;
import java.util.Set;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

/**
 * The outline of a Java source file, read without a compiler: its package statement, the end of
 * its import statements and its top-level types. Comments, string literals, text blocks and
 * character literals are blanked first, so no word inside them is taken for a declaration. The
 * normalization of the envelope works on this outline alone.
 */
final class JavaSource {

    /**
     * A top-level type: its kind (class, interface, enum, record or annotation), its name,
     * whether it is public, and the span of its declaration in the source - from the end of the
     * declaration before it (or of the imports) to its closing brace.
     */
    record Type(String kind, String name, boolean isPublic, int start, int end) {
    }

    private static final Pattern DECLARATION = Pattern.compile("\\b(class|interface|enum|record)\\s+([A-Za-z_$][A-Za-z0-9_$]*)");
    private static final Pattern PUBLIC = Pattern.compile("\\bpublic\\b");
    private static final Pattern CALLED = Pattern.compile("([A-Za-z_$][A-Za-z0-9_$]*)\\s*\\(");

    private final String mask;
    private final String packageName;
    private final int packageEnd;
    private final int headerEnd;
    private final List<Type> types;

    private JavaSource(String mask, String packageName, int packageEnd, int headerEnd, List<Type> types) {
        this.mask = mask;
        this.packageName = packageName;
        this.packageEnd = packageEnd;
        this.headerEnd = headerEnd;
        this.types = types;
    }

    /** The source with comments and literals blanked, position by position. */
    String mask() {
        return mask;
    }

    /** The package the file states, or the empty string. */
    String packageName() {
        return packageName;
    }

    /** The position after the package statement, or 0 where the file states none. */
    int packageEnd() {
        return packageEnd;
    }

    /** The position after the last of the package and import statements that open the file. */
    int headerEnd() {
        return headerEnd;
    }

    List<Type> types() {
        return types;
    }

    /** Whether the file imports the type by its full name. */
    boolean imports(String qualified) {
        return Pattern.compile("\\bimport\\s+" + Pattern.quote(qualified) + "\\s*;").matcher(mask.substring(0, headerEnd)).find();
    }

    /** The names the file declares or calls, in lower case: its top-level types and every name that stands before a parenthesis. */
    Set<String> names() {
        Set<String> names = new LinkedHashSet<>();
        for (Type type : types) {
            names.add(type.name().toLowerCase(Locale.ROOT));
        }
        Matcher called = CALLED.matcher(mask);
        while (called.find()) {
            names.add(called.group(1).toLowerCase(Locale.ROOT));
        }
        return names;
    }

    static JavaSource scan(String source) {
        String mask = blank(source);

        // The package statement and the import statements that open the file.
        int at = 0;
        int headerEnd = 0;
        int packageEnd = 0;
        String packageName = "";
        while (true) {
            int start = at;
            while (start < mask.length() && Character.isWhitespace(mask.charAt(start))) {
                start++;
            }
            boolean isPackage = word(mask, start, "package");
            if (!isPackage && !word(mask, start, "import")) {
                break;
            }
            int semicolon = mask.indexOf(';', start);
            if (semicolon < 0) {
                break;
            }
            if (isPackage) {
                packageName = mask.substring(start + "package".length(), semicolon).replaceAll("\\s+", "");
                packageEnd = semicolon + 1;
            }
            at = semicolon + 1;
            headerEnd = at;
        }

        // The depth of braces before every position.
        int[] depth = new int[mask.length() + 1];
        int level = 0;
        for (int index = 0; index < mask.length(); index++) {
            depth[index] = level;
            char c = mask.charAt(index);
            if (c == '{') {
                level++;
            } else if (c == '}' && level > 0) {
                level--;
            }
        }
        depth[mask.length()] = level;

        // The type declarations outside every brace.
        List<Type> types = new ArrayList<>();
        Matcher declaration = DECLARATION.matcher(mask);
        int segment = headerEnd;
        int from = headerEnd;
        while (from < mask.length() && declaration.find(from)) {
            if (depth[declaration.start()] != 0) {
                from = declaration.end();
                continue;
            }
            int open = mask.indexOf('{', declaration.end());
            if (open < 0) {
                break;
            }
            int close = open + 1;
            while (close < mask.length() && !(mask.charAt(close) == '}' && depth[close] == 1)) {
                close++;
            }
            int end = Math.min(mask.length(), close + 1);

            String modifiers = mask.substring(segment, declaration.start());
            String kind = declaration.group(1);
            if (kind.equals("interface") && modifiers.stripTrailing().endsWith("@")) {
                kind = "annotation";
            }
            types.add(new Type(kind, declaration.group(2), PUBLIC.matcher(modifiers).find(), segment, end));
            segment = end;
            from = end;
        }

        return new JavaSource(mask, packageName, packageEnd, headerEnd, types);
    }

    private static boolean word(String text, int at, String word) {
        return text.startsWith(word, at)
                && (at + word.length() >= text.length() || !Character.isJavaIdentifierPart(text.charAt(at + word.length())));
    }

    /** The source with every comment, string literal, text block and character literal replaced by spaces; line breaks stay. */
    private static String blank(String source) {
        char[] out = source.toCharArray();
        int length = source.length();
        int index = 0;
        while (index < length) {
            char c = source.charAt(index);
            int end;
            if (c == '/' && index + 1 < length && source.charAt(index + 1) == '/') {
                end = index;
                while (end < length && source.charAt(end) != '\n') {
                    end++;
                }
            } else if (c == '/' && index + 1 < length && source.charAt(index + 1) == '*') {
                int close = source.indexOf("*/", index + 2);
                end = close < 0 ? length : close + 2;
            } else if (source.startsWith("\"\"\"", index)) {
                end = index + 3;
                while (end < length && !source.startsWith("\"\"\"", end)) {
                    end += source.charAt(end) == '\\' ? 2 : 1;
                }
                end = Math.min(length, end + 3);
            } else if (c == '"' || c == '\'') {
                end = index + 1;
                while (end < length && source.charAt(end) != c && source.charAt(end) != '\n') {
                    end += source.charAt(end) == '\\' ? 2 : 1;
                }
                end = Math.min(length, end + 1);
            } else {
                index++;
                continue;
            }
            for (int position = index; position < end; position++) {
                if (out[position] != '\n' && out[position] != '\r') {
                    out[position] = ' ';
                }
            }
            index = end;
        }
        return new String(out);
    }
}
