package experiments.judge;

import java.io.IOException;
import java.math.BigDecimal;
import java.nio.file.Path;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.time.OffsetDateTime;
import java.util.HexFormat;
import java.util.UUID;

/**
 * {@code judge --check-values <file>}: checks the comparison of values against the parity table
 * both judges read ({@code ../values-parity.tsv}). Each row holds a left and a right value, each
 * with a type of the table's vocabulary, and whether the two are the same. The values are made as
 * the Java types a framework would hand over, normalized and compared as rows are. Exit code 0
 * when every row holds, 1 otherwise, 2 when the file cannot be read.
 */
final class ValuesParity {

    /** The enumeration of the table: Red, Green, Blue with the ordinals 0, 1, 2 (the underlying numbers of the .NET judge). */
    enum Color { Red, Green, Blue }

    private ValuesParity() {
    }

    static int check(Path file) {
        String text;
        try {
            text = Input.read(file);
        } catch (IOException e) {
            System.err.println("the parity file " + file + " cannot be read: " + e.getMessage());
            return 2;
        }

        int failures = 0;
        int rows = 0;
        String[] lines = text.split("\n", -1);
        for (int index = 1; index < lines.length; index++) {
            String line = lines[index].replace("\r", "");
            if (line.isEmpty() || line.startsWith("#")) {
                continue;
            }
            String[] parts = line.split("\t", -1);
            if (parts.length < 5) {
                System.err.println("a row of the parity file has fewer than five fields: " + line);
                return 2;
            }
            rows++;
            String result;
            try {
                boolean same = Values.same(Values.normalize(make(parts[0], parts[1])), Values.normalize(make(parts[2], parts[3])));
                boolean expected = parts[4].equals("same");
                result = same == expected ? "ok" : "FAILED: " + (same ? "same" : "differs") + ", expected " + parts[4];
            } catch (RuntimeException e) {
                result = "FAILED: " + e;
            }
            if (!result.equals("ok")) {
                failures++;
            }
            System.out.println(parts[0] + " " + parts[1] + " | " + parts[2] + " " + parts[3] + ": " + result);
        }
        System.out.println(failures == 0 ? "values parity: " + rows + " rows hold" : "values parity FAILED: " + failures + " of " + rows + " rows");
        return failures == 0 ? 0 : 1;
    }

    /** The value of a cell of the table as the Java type a framework hands over for its type. */
    private static Object make(String type, String value) {
        return switch (type) {
            case "null" -> null;
            case "bool" -> Boolean.parseBoolean(value);
            case "byte" -> Byte.parseByte(value);
            case "short" -> Short.parseShort(value);
            case "int" -> Integer.parseInt(value);
            case "long" -> Long.parseLong(value);
            case "decimal" -> new BigDecimal(value);
            case "double" -> Double.parseDouble(value);
            case "float" -> Float.parseFloat(value);
            case "string" -> value;
            case "char" -> {
                if (value.length() != 1) {
                    throw new IllegalArgumentException(value + " is no single character");
                }
                yield value.charAt(0);
            }
            case "enum" -> Color.valueOf(value);
            case "datetime" -> LocalDateTime.parse(value);
            case "date" -> LocalDate.parse(value);
            case "datetimeoffset" -> OffsetDateTime.parse(value);
            case "time" -> LocalTime.parse(value);
            case "guid" -> UUID.fromString(value);
            case "bytes" -> HexFormat.of().parseHex(value.regionMatches(true, 0, "0x", 0, 2) ? value.substring(2) : value);
            default -> throw new IllegalArgumentException("the parity file names an unknown type " + type);
        };
    }
}
