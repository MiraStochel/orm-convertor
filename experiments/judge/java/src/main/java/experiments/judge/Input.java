package experiments.judge;

import java.io.IOException;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** An input folder: input.json, the fixture it names and the reference SQL of its items. */
final class Input {

    /** One item of input.json; the arguments in the order input.json states them. */
    record Item(String name, String query, LinkedHashMap<String, Object> args, boolean ordered, List<String> fields, String reference) {
    }

    final Path directory;

    /** The identifier the verdict carries: the set and the input, as cells.tsv writes it. */
    final String id;

    /** The full path of the fixture: DDL and rows, the schema as {{schema}}. */
    final Path fixture;

    final List<Item> items;

    private Input(Path directory, String id, Path fixture, List<Item> items) {
        this.directory = directory;
        this.id = id;
        this.fixture = fixture;
        this.items = items;
    }

    @SuppressWarnings("unchecked")
    static Input load(Path folder) {
        Path directory = folder.toAbsolutePath().normalize();
        Path manifest = directory.resolve("input.json");
        if (!Files.isRegularFile(manifest)) {
            throw new JudgeException(directory + " holds no input.json");
        }

        Map<String, Object> root;
        try {
            root = (Map<String, Object>) Json.parse(read(manifest));
        } catch (IOException | RuntimeException e) {
            throw new JudgeException(manifest + " is no JSON document: " + e.getMessage(), e);
        }

        Path set = directory.getParent() == null ? directory : directory.getParent();

        List<Item> items = new ArrayList<>();
        if (root.get("items") instanceof List<?> list) {
            for (Object entry : list) {
                if (!(entry instanceof Map<?, ?> item)) {
                    throw new JudgeException(manifest + ": an item is no object");
                }
                String name = text(item.get("name"));
                if (name == null) {
                    throw new JudgeException(manifest + ": an item states no name");
                }
                if (!(item.get("fields") instanceof List<?> stated) || stated.isEmpty()) {
                    throw new JudgeException(manifest + ": the item " + name + " states no fields");
                }
                List<String> fields = new ArrayList<>();
                for (Object field : stated) {
                    fields.add(String.valueOf(field));
                }

                String reference = text(item.get("reference"));
                if (reference == null) {
                    reference = "reference/" + name + ".sql";
                }
                Path referencePath = directory.resolve(reference).normalize();
                if (!referencePath.startsWith(directory)) {
                    throw new JudgeException(manifest + ": the reference of the item " + name + " lies outside the input folder");
                }
                if (!Files.isRegularFile(referencePath)) {
                    throw new JudgeException(manifest + ": the reference " + reference + " of the item " + name + " does not exist");
                }

                LinkedHashMap<String, Object> args = new LinkedHashMap<>();
                if (item.get("args") instanceof Map<?, ?> map) {
                    for (Map.Entry<?, ?> arg : map.entrySet()) {
                        args.put(String.valueOf(arg.getKey()), arg.getValue());
                    }
                }

                String query = text(item.get("query"));
                items.add(new Item(name, query == null ? name : query, args, Boolean.TRUE.equals(item.get("ordered")), fields, reference));
            }
        }

        // The fixture: fixture.sql of the input, or the file input.json names - of the input
        // itself or of _shared of its set. No other file stands in for it.
        String stated = text(root.get("fixture"));
        Path fixture = directory.resolve(stated == null ? "fixture.sql" : stated).normalize();
        if (!fixture.startsWith(directory) && !fixture.startsWith(set.resolve("_shared"))) {
            throw new JudgeException(manifest + ": the fixture " + fixture + " lies neither in the input folder nor in _shared of its set");
        }
        if (!items.isEmpty() && !Files.isRegularFile(fixture)) {
            throw new JudgeException(manifest + ": the fixture " + fixture + " does not exist");
        }

        String id = (set.getFileName() == null ? "" : set.getFileName() + "/") + directory.getFileName();
        return new Input(directory, id, fixture, items);
    }

    private static String text(Object value) {
        return value instanceof String text && !text.isEmpty() ? text : null;
    }

    /** A text file as UTF-8, a byte order mark left out. */
    static String read(Path path) throws IOException {
        String text = Files.readString(path, StandardCharsets.UTF_8);
        return !text.isEmpty() && text.charAt(0) == '\uFEFF' ? text.substring(1) : text;
    }
}
