package experiments.judge;

import java.util.ArrayList;
import java.util.List;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

/**
 * A reply read as the format of a reply defines it: every {@code FILE: name | role} line and the
 * fenced block below it (``` or ~~~, three or more, with or without a language tag). Text around
 * the blocks, the REPORT block and blocks under no FILE line are no files. Emphasis, a heading
 * mark, a quote mark or backticks around the FILE line are tolerated, and so is CRLF.
 */
final class Reply {

    /** One file of a reply: its name and role as the FILE line states them, and the content of the block below. */
    record File(String name, String role, String content, boolean cut) {
    }

    static final String[] KNOWN_ROLES = {
        "CSharpEntity", "CSharpQuery", "CSharpLinqQuery", "XML", "HqlQuery", "SqlQuery", "JavaEntity", "JavaQuery", "JpqlQuery",
    };

    private static final Pattern FENCE_OPEN = Pattern.compile("^\\s*(`{3,}|~{3,})");

    final List<File> files = new ArrayList<>();
    final List<String> problems = new ArrayList<>();

    static Reply parse(String text) {
        Reply reply = new Reply();
        String[] lines = text.replace("\r\n", "\n").replace('\r', '\n').split("\n", -1);

        int position = 0;
        while (position < lines.length) {
            String[] marker = marker(lines[position]);
            if (marker != null && marker[0].equals("FILE")) {
                String rest = marker[1];
                int bar = rest.indexOf('|');
                String name = (bar < 0 ? rest : rest.substring(0, bar)).trim();
                String role = bar < 0 ? "" : normalRole(rest.substring(bar + 1).trim());
                int block = position + 1;
                while (block < lines.length && lines[block].trim().isEmpty()) {
                    block++;
                }

                if (name.isEmpty()) {
                    reply.problems.add("the line \"" + lines[position].trim() + "\" states no file name");
                    position++;
                    continue;
                }

                if (block >= lines.length || !FENCE_OPEN.matcher(lines[block]).find()) {
                    reply.problems.add("the file " + name + " is not followed by a code block");
                    position++;
                    continue;
                }

                Object[] parsed = block(lines, block);
                if ((Boolean) parsed[2]) {
                    reply.problems.add("the reply ends inside the block of " + name);
                }

                reply.files.add(new File(name.replace('\\', '/'), role, (String) parsed[0], (Boolean) parsed[2]));
                position = (Integer) parsed[1];
                continue;
            }

            if (FENCE_OPEN.matcher(lines[position]).find()) {
                // A block under no FILE line (the report among them) is no file.
                position = (Integer) block(lines, position)[1];
                continue;
            }

            position++;
        }

        if (reply.files.isEmpty()) {
            reply.problems.add("the reply holds no FILE line followed by a code block");
        }

        return reply;
    }

    private static String normalRole(String role) {
        role = strip(role, "`* \t");
        for (String known : KNOWN_ROLES) {
            if (known.equalsIgnoreCase(role)) {
                return known;
            }
        }
        return role;
    }

    private static String strip(String text, String characters) {
        int start = 0;
        int end = text.length();
        while (start < end && characters.indexOf(text.charAt(start)) >= 0) {
            start++;
        }
        while (end > start && characters.indexOf(text.charAt(end - 1)) >= 0) {
            end--;
        }
        return text.substring(start, end);
    }

    /** FILE or REPORT and the text after the colon, or null. */
    private static String[] marker(String line) {
        String stripped = line.replace("*", "").replace("`", "").trim();
        int start = 0;
        while (start < stripped.length() && "#>- \t".indexOf(stripped.charAt(start)) >= 0) {
            start++;
        }
        stripped = stripped.substring(start);
        for (String marker : new String[] {"FILE", "REPORT"}) {
            if (stripped.regionMatches(true, 0, marker + ":", 0, marker.length() + 1)) {
                return new String[] {marker, stripped.substring(marker.length() + 1)};
            }
        }
        return null;
    }

    /** The content of the block opened at the line, the line after its closing fence, and whether the reply ended inside it. */
    private static Object[] block(String[] lines, int open) {
        Matcher matcher = FENCE_OPEN.matcher(lines[open]);
        matcher.find();
        String fence = matcher.group(1);
        Pattern closing = Pattern.compile("^\\s*" + Pattern.quote(fence.substring(0, 1)) + "{" + fence.length() + ",}\\s*$");

        StringBuilder content = new StringBuilder();
        for (int index = open + 1; index < lines.length; index++) {
            if (closing.matcher(lines[index]).matches()) {
                return new Object[] {content.toString(), index + 1, false};
            }
            content.append(lines[index]).append('\n');
        }
        return new Object[] {content.toString(), lines.length, true};
    }

    /** A relative path that stays under the folder it is written to: no root, no "..", no character Windows refuses. */
    static String safeName(String name) {
        List<String> parts = new ArrayList<>();
        for (String part : name.replace('\\', '/').split("/")) {
            if (part.isEmpty() || part.equals(".") || part.equals("..")) {
                continue;
            }
            parts.add(part.replaceAll("[<>:\"|?*\\x00-\\x1f]", "_"));
        }
        return parts.isEmpty() ? "unnamed" : String.join("/", parts);
    }
}
