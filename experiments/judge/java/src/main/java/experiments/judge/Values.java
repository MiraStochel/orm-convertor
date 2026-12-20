package experiments.judge;

import java.lang.reflect.Array;
import java.lang.reflect.Field;
import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import java.lang.reflect.ParameterizedType;
import java.lang.reflect.RecordComponent;
import java.lang.reflect.Type;
import java.lang.reflect.WildcardType;
import java.math.BigDecimal;
import java.math.BigInteger;
import java.math.MathContext;
import java.time.Duration;
import java.time.Instant;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.time.OffsetDateTime;
import java.time.ZoneOffset;
import java.time.ZonedDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Collection;
import java.util.HashSet;
import java.util.HexFormat;
import java.util.Iterator;
import java.util.LinkedHashSet;
import java.util.List;
import java.util.Map;
import java.util.Set;
import java.util.UUID;

/** The arguments of an item bound to the parameters of a query method, and the values of its rows. */
final class Values {

    private Values() {
    }

    // ---- arguments --------------------------------------------------------------------------

    private static final java.util.regex.Pattern MOMENT_FORM =
            java.util.regex.Pattern.compile("\\d{4}-\\d{2}-\\d{2}T\\d{2}:\\d{2}:\\d{2}(\\.\\d{1,9})?");
    private static final java.util.regex.Pattern GUID_FORM =
            java.util.regex.Pattern.compile("[0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12}");

    /**
     * The value of a JSON argument as it stands: a whole number as Integer (Long where it does
     * not fit), another number as BigDecimal, a flag, null, an array as a List, a string of the
     * form 2024-01-31T00:00:00 as a LocalDateTime, a string of the form of a GUID as a UUID,
     * any other string as it is.
     */
    static Object natural(Object json) {
        if (json instanceof String text) {
            if (MOMENT_FORM.matcher(text).matches()) {
                return LocalDateTime.parse(text);
            }
            if (GUID_FORM.matcher(text).matches()) {
                return UUID.fromString(text);
            }
            return text;
        }
        if (json instanceof BigDecimal number) {
            if (number.scale() <= 0) {
                try {
                    return number.intValueExact();
                } catch (ArithmeticException e) {
                    try {
                        return number.longValueExact();
                    } catch (ArithmeticException f) {
                        return number;
                    }
                }
            }
            return number;
        }
        if (json instanceof List<?> list) {
            List<Object> items = new ArrayList<>();
            for (Object item : list) {
                items.add(natural(item));
            }
            return items;
        }
        if (json instanceof Map<?, ?>) {
            return Json.compact(json);
        }
        return json;
    }

    static Class<?> raw(Type type) {
        if (type instanceof Class<?> c) {
            return c;
        }
        if (type instanceof ParameterizedType p) {
            return raw(p.getRawType());
        }
        if (type instanceof WildcardType w) {
            return raw(w.getUpperBounds()[0]);
        }
        return Object.class;
    }

    private static Type element(Type type) {
        if (type instanceof ParameterizedType p && p.getActualTypeArguments().length == 1) {
            return p.getActualTypeArguments()[0];
        }
        Class<?> c = raw(type);
        if (c.isArray()) {
            return c.getComponentType();
        }
        return Object.class;
    }

    /** The JSON value as the parameter's type wants it; throws with the reason where it cannot be. */
    static Object bind(Object json, Type type) {
        Class<?> t = raw(type);

        if (json == null) {
            if (t.isPrimitive()) {
                throw new IllegalArgumentException("null cannot be bound to " + t.getSimpleName());
            }
            return null;
        }

        if (t == Object.class || t == Number.class && json instanceof BigDecimal || t == Comparable.class || t == java.io.Serializable.class) {
            return natural(json);
        }

        if (t == String.class || t == CharSequence.class) {
            return json instanceof String s ? s : Json.compact(json);
        }

        if (json instanceof List<?> list) {
            return bindCollection(list, type);
        }

        if (t.isEnum()) {
            Object[] constants = t.getEnumConstants();
            if (json instanceof String s) {
                for (Object constant : constants) {
                    if (((Enum<?>) constant).name().equalsIgnoreCase(s)) {
                        return constant;
                    }
                }
                throw new IllegalArgumentException(s + " is no constant of " + t.getSimpleName());
            }
            return constants[((BigDecimal) json).intValueExact()];
        }

        if (t == boolean.class || t == Boolean.class) {
            if (json instanceof Boolean b) {
                return b;
            }
            if (json instanceof String s) {
                return Boolean.parseBoolean(s);
            }
            return ((BigDecimal) json).signum() != 0;
        }

        if (isNumeric(t)) {
            BigDecimal number;
            if (json instanceof BigDecimal d) {
                number = d;
            } else if (json instanceof String s) {
                number = new BigDecimal(s.trim());
            } else if (json instanceof Boolean b) {
                number = b ? BigDecimal.ONE : BigDecimal.ZERO;
            } else {
                throw new IllegalArgumentException("the JSON value " + Json.compact(json) + " cannot be bound to " + t.getSimpleName());
            }
            if (t == double.class || t == Double.class) {
                return number.doubleValue();
            }
            if (t == float.class || t == Float.class) {
                return number.floatValue();
            }
            if (t == BigDecimal.class) {
                return number;
            }
            if (number.stripTrailingZeros().scale() > 0) {
                throw new IllegalArgumentException(number + " is no whole number and the parameter is " + t.getSimpleName());
            }
            if (t == BigInteger.class) {
                return number.toBigIntegerExact();
            }
            if (t == long.class || t == Long.class) {
                return number.longValueExact();
            }
            if (t == int.class || t == Integer.class) {
                return number.intValueExact();
            }
            if (t == short.class || t == Short.class) {
                return number.shortValueExact();
            }
            if (t == byte.class || t == Byte.class) {
                return number.byteValueExact();
            }
        }

        String text = json instanceof String s ? s : Json.compact(json);
        if (t == LocalDateTime.class) {
            return LocalDateTime.parse(text.length() == 10 ? text + "T00:00:00" : text);
        }
        if (t == LocalDate.class) {
            return LocalDate.parse(text.length() > 10 ? text.substring(0, 10) : text);
        }
        if (t == LocalTime.class) {
            return LocalTime.parse(text);
        }
        if (t == OffsetDateTime.class) {
            return OffsetDateTime.parse(text);
        }
        if (t == Instant.class) {
            return Instant.parse(text.endsWith("Z") || text.contains("+") ? text : text + "Z");
        }
        if (t == java.sql.Timestamp.class) {
            return java.sql.Timestamp.valueOf(LocalDateTime.parse(text.length() == 10 ? text + "T00:00:00" : text));
        }
        if (t == java.sql.Date.class) {
            return java.sql.Date.valueOf(LocalDate.parse(text.substring(0, 10)));
        }
        if (t == java.util.Date.class) {
            LocalDateTime moment = LocalDateTime.parse(text.length() == 10 ? text + "T00:00:00" : text);
            return java.util.Date.from(moment.atZone(java.time.ZoneId.systemDefault()).toInstant());
        }
        if (t == Duration.class) {
            return Duration.between(LocalTime.MIN, LocalTime.parse(text));
        }
        if (t == UUID.class) {
            return UUID.fromString(text);
        }
        if ((t == char.class || t == Character.class) && text.length() == 1) {
            return text.charAt(0);
        }

        throw new IllegalArgumentException("the JSON value " + Json.compact(json) + " cannot be bound to " + t.getSimpleName());
    }

    private static Object bindCollection(List<?> list, Type type) {
        Class<?> t = raw(type);
        if (t == Object.class) {
            return natural(list);
        }
        Type element = element(type);
        if (!t.isArray() && !Iterable.class.isAssignableFrom(t)) {
            throw new IllegalArgumentException("the JSON array cannot be bound to " + t.getSimpleName());
        }

        List<Object> items = new ArrayList<>();
        for (Object item : list) {
            items.add(bind(item, element));
        }

        if (t.isArray()) {
            Object array = Array.newInstance(t.getComponentType(), items.size());
            for (int i = 0; i < items.size(); i++) {
                Array.set(array, i, items.get(i));
            }
            return array;
        }
        if (t.isAssignableFrom(ArrayList.class)) {
            return items;
        }
        if (t.isAssignableFrom(LinkedHashSet.class)) {
            return new LinkedHashSet<>(items);
        }
        if (!t.isInterface() && !Modifier.isAbstract(t.getModifiers())) {
            try {
                @SuppressWarnings("unchecked")
                Collection<Object> collection = (Collection<Object>) t.getDeclaredConstructor().newInstance();
                collection.addAll(items);
                return collection;
            } catch (ReflectiveOperationException | ClassCastException e) {
                throw new IllegalArgumentException("the JSON array cannot be bound to " + t.getSimpleName(), e);
            }
        }
        throw new IllegalArgumentException("the JSON array cannot be bound to " + t.getSimpleName());
    }

    private static boolean isNumeric(Class<?> t) {
        return t == int.class || t == Integer.class || t == long.class || t == Long.class || t == short.class || t == Short.class
                || t == byte.class || t == Byte.class || t == double.class || t == Double.class || t == float.class || t == Float.class
                || t == BigDecimal.class || t == BigInteger.class;
    }

    // ---- rows -------------------------------------------------------------------------------

    record Rows(List<Object[]> rows, int count, String problem, List<String> notes) {
    }

    static boolean isScalar(Object value) {
        return value instanceof Number || value instanceof String || value instanceof Boolean || value instanceof Character
                || value instanceof java.util.Date || value instanceof java.time.temporal.Temporal || value instanceof Duration
                || value instanceof UUID || value instanceof byte[] || value instanceof Enum<?> || value instanceof char[]
                || value.getClass().getName().equals("microsoft.sql.DateTimeOffset");
    }

    /** The rows of a result, each the values of the fields in their order, or the reason a row cannot be read so. */
    static Rows readRows(Iterable<?> source, List<String> fields) {
        List<Object> items = new ArrayList<>();
        source.forEach(items::add);

        // MyBatis leaves a column whose value is NULL out of a map row (callSettersOnNulls is off
        // by default), so a key absent from one row but present in another is read as NULL.
        Set<String> mapKeys = new HashSet<>();
        for (Object item : items) {
            if (item instanceof Map<?, ?> map) {
                for (Object key : map.keySet()) {
                    mapKeys.add(String.valueOf(key).toLowerCase(java.util.Locale.ROOT));
                }
            }
        }

        List<Object[]> rows = new ArrayList<>();
        Set<String> notes = new LinkedHashSet<>();
        int count = 0;
        String problem = null;
        for (Object item : items) {
            count++;
            if (problem != null) {
                continue;
            }
            Object[] row = new Object[fields.size()];
            String reason = readRow(item, fields, row, notes, mapKeys);
            if (reason != null) {
                problem = reason;
            } else {
                rows.add(row);
            }
        }
        return new Rows(rows, count, problem, new ArrayList<>(notes));
    }

    private static String readRow(Object item, List<String> fields, Object[] row, Set<String> notes, Set<String> mapKeys) {
        if (item == null) {
            if (fields.size() == 1) {
                row[0] = null;
                return null;
            }
            return "a row is null and the item states " + fields.size() + " fields";
        }

        if (item instanceof Map<?, ?> map) {
            for (int index = 0; index < fields.size(); index++) {
                Object key = null;
                for (Object candidate : map.keySet()) {
                    if (String.valueOf(candidate).equals(fields.get(index))) {
                        key = candidate;
                        break;
                    }
                }
                if (key == null) {
                    for (Object candidate : map.keySet()) {
                        if (String.valueOf(candidate).equalsIgnoreCase(fields.get(index))) {
                            key = candidate;
                            break;
                        }
                    }
                }
                if (key == null && mapKeys.contains(fields.get(index).toLowerCase(java.util.Locale.ROOT))) {
                    notes.add("the key " + fields.get(index) + " is absent from a map row and present in another; read as NULL (MyBatis leaves a NULL column out of a map)");
                    row[index] = null;
                    continue;
                }
                if (key == null) {
                    return "the row has no key \"" + fields.get(index) + "\"; it has " + String.join(", ", map.keySet().stream().map(String::valueOf).toList());
                }
                row[index] = map.get(key);
            }
            return null;
        }

        if (item instanceof Object[] values) {
            if (values.length != fields.size()) {
                return "a row came back with " + values.length + " values and the item states " + fields.size() + " fields";
            }
            System.arraycopy(values, 0, row, 0, values.length);
            return null;
        }

        if (item instanceof jakarta.persistence.Tuple tuple) {
            Object[] values = tuple.toArray();
            if (values.length != fields.size()) {
                return "a row came back as a tuple of " + values.length + " values and the item states " + fields.size() + " fields";
            }
            System.arraycopy(values, 0, row, 0, values.length);
            return null;
        }

        if (isScalar(item)) {
            if (fields.size() == 1) {
                row[0] = item;
                return null;
            }
            return "a row is a single value of type " + item.getClass().getSimpleName() + " and the item states " + fields.size() + " fields";
        }

        Class<?> type = item.getClass();
        if (type.isRecord()) {
            RecordComponent[] components = type.getRecordComponents();
            for (int index = 0; index < fields.size(); index++) {
                RecordComponent found = null;
                for (RecordComponent component : components) {
                    if (component.getName().equals(fields.get(index))) {
                        found = component;
                    }
                }
                if (found == null) {
                    for (RecordComponent component : components) {
                        if (component.getName().equalsIgnoreCase(fields.get(index))) {
                            found = component;
                        }
                    }
                }
                if (found == null) {
                    return "the row type " + type.getName() + " has no component \"" + fields.get(index) + "\"";
                }
                try {
                    Method accessor = found.getAccessor();
                    accessor.setAccessible(true);
                    row[index] = accessor.invoke(item);
                } catch (ReflectiveOperationException e) {
                    return "reading " + fields.get(index) + " of " + type.getName() + ": " + e;
                }
            }
            return null;
        }

        for (int index = 0; index < fields.size(); index++) {
            String name = fields.get(index);
            Object[] value = new Object[1];
            String how = member(item, type, name, value);
            if (how == null && KEYWORDS.contains(name.toLowerCase(java.util.Locale.ROOT))) {
                String renamed = renamedKeyword(type, name);
                if (renamed != null) {
                    how = member(item, type, renamed, value);
                    if (how != null) {
                        notes.add("the field " + name + " is a Java keyword and cannot be a bean property as it is; read from " + how
                                + ", the one member whose name contains it");
                    }
                }
            }
            if (how == null) {
                return "the row type " + type.getName() + " has no getter or field \"" + name + "\"; it has " + String.join(", ", members(type));
            }
            if (how.startsWith("!")) {
                return how.substring(1);
            }
            row[index] = value[0];
        }
        return null;
    }

    /** Reads the member by getter (getX, isX) or field (x, X), case-insensitively; returns how it was read, null when there is none, "!reason" on failure. */
    private static String member(Object item, Class<?> type, String name, Object[] value) {
        Method getter = null;
        for (Method method : type.getMethods()) {
            if (method.getParameterCount() != 0 || method.getDeclaringClass() == Object.class || Modifier.isStatic(method.getModifiers())) {
                continue;
            }
            String methodName = method.getName();
            if (methodName.equalsIgnoreCase("get" + name) || (methodName.equalsIgnoreCase("is" + name)
                    && (method.getReturnType() == boolean.class || method.getReturnType() == Boolean.class))) {
                if (getter == null || methodName.equals("get" + capitalize(name)) || methodName.equals("is" + capitalize(name))) {
                    getter = method;
                }
            }
        }
        if (getter != null) {
            try {
                getter.setAccessible(true);
                value[0] = getter.invoke(item);
                return getter.getName() + "()";
            } catch (ReflectiveOperationException | RuntimeException e) {
                return "!reading " + name + " through " + getter.getName() + "(): " + Main.describe(e);
            }
        }
        for (Class<?> c = type; c != null && c != Object.class; c = c.getSuperclass()) {
            Field field = null;
            for (Field candidate : c.getDeclaredFields()) {
                if (Modifier.isStatic(candidate.getModifiers())) {
                    continue;
                }
                if (candidate.getName().equals(name)) {
                    field = candidate;
                    break;
                }
                if (field == null && candidate.getName().equalsIgnoreCase(name)) {
                    field = candidate;
                }
            }
            if (field != null) {
                try {
                    field.setAccessible(true);
                    value[0] = field.get(item);
                    return "field " + field.getName();
                } catch (ReflectiveOperationException | RuntimeException e) {
                    return "!reading the field " + field.getName() + ": " + Main.describe(e);
                }
            }
        }
        return null;
    }

    /** Java's reserved words: a field so named in an item (Class, Default, ...) has to be spelled otherwise in Java. */
    private static final Set<String> KEYWORDS = Set.of(
            "abstract", "assert", "boolean", "break", "byte", "case", "catch", "char", "class", "const", "continue", "default", "do",
            "double", "else", "enum", "extends", "final", "finally", "float", "for", "goto", "if", "implements", "import",
            "instanceof", "int", "interface", "long", "native", "new", "package", "private", "protected", "public", "return",
            "short", "static", "strictfp", "super", "switch", "synchronized", "this", "throw", "throws", "transient", "try",
            "void", "volatile", "while", "true", "false", "null");

    /** The property name of the one getter or field whose name contains the keyword (Class_, badgeClass, classValue), or null. */
    private static String renamedKeyword(Class<?> type, String keyword) {
        String lower = keyword.toLowerCase(java.util.Locale.ROOT);
        Set<String> properties = new LinkedHashSet<>();
        for (Method method : type.getMethods()) {
            if (method.getParameterCount() != 0 || method.getDeclaringClass() == Object.class || Modifier.isStatic(method.getModifiers())) {
                continue;
            }
            String name = method.getName();
            String property = name.startsWith("get") ? name.substring(3) : name.startsWith("is") ? name.substring(2) : null;
            if (property != null && !property.isEmpty() && property.toLowerCase(java.util.Locale.ROOT).contains(lower)) {
                properties.add(property.toLowerCase(java.util.Locale.ROOT));
            }
        }
        for (Class<?> c = type; c != null && c != Object.class; c = c.getSuperclass()) {
            for (Field field : c.getDeclaredFields()) {
                if (!Modifier.isStatic(field.getModifiers()) && field.getName().toLowerCase(java.util.Locale.ROOT).contains(lower)) {
                    properties.add(field.getName().toLowerCase(java.util.Locale.ROOT));
                }
            }
        }
        return properties.size() == 1 ? properties.iterator().next() : null;
    }

    private static String capitalize(String name) {
        return name.isEmpty() ? name : Character.toUpperCase(name.charAt(0)) + name.substring(1);
    }

    private static List<String> members(Class<?> type) {
        Set<String> names = new LinkedHashSet<>();
        for (Method method : type.getMethods()) {
            if (method.getParameterCount() == 0 && method.getDeclaringClass() != Object.class && !Modifier.isStatic(method.getModifiers())
                    && (method.getName().startsWith("get") || method.getName().startsWith("is"))) {
                names.add(method.getName() + "()");
            }
        }
        for (Class<?> c = type; c != null && c != Object.class; c = c.getSuperclass()) {
            for (Field field : c.getDeclaredFields()) {
                if (!Modifier.isStatic(field.getModifiers())) {
                    names.add(field.getName());
                }
            }
        }
        return new ArrayList<>(names);
    }

    /** A result as rows: a list or any iterable as it is, an array element by element, a stream collected, anything else one row. */
    static Iterable<?> asIterable(Object result, List<String> notes) {
        if (result instanceof Iterable<?> iterable) {
            return iterable;
        }
        if (result instanceof java.util.stream.Stream<?> stream) {
            return stream.toList();
        }
        if (result instanceof Iterator<?> iterator) {
            List<Object> list = new ArrayList<>();
            iterator.forEachRemaining(list::add);
            return list;
        }
        if (result != null && result.getClass().isArray() && !(result instanceof byte[])) {
            List<Object> list = new ArrayList<>();
            for (int i = 0; i < Array.getLength(result); i++) {
                list.add(Array.get(result, i));
            }
            return list;
        }
        if (result instanceof java.util.Optional<?> optional) {
            notes.add("the method returns an Optional; read as zero or one row");
            return optional.map(List::of).orElse(List.of());
        }
        notes.add("the method returns a single " + (result == null ? "null" : result.getClass().getSimpleName()) + "; read as one row");
        List<Object> one = new ArrayList<>();
        one.add(result);
        return one;
    }

    // ---- normalization and comparison -------------------------------------------------------

    enum Kind { NULL, FLAG, NUMBER, TEXT, MOMENT, ENUM, OTHER }

    /** A value normalized: family null, bool, integer, decimal, floating, string, moment, time, guid, bytes, enum or other; java the Java type it came as. */
    record Norm(Kind kind, BigDecimal decimal, Double dbl, String text, String family, String java, Integer ordinal) {
    }

    private static final DateTimeFormatter MOMENT = DateTimeFormatter.ofPattern("yyyy-MM-dd'T'HH:mm:ss.SSS");
    private static final DateTimeFormatter OFFSET = DateTimeFormatter.ofPattern("yyyy-MM-dd'T'HH:mm:ss.SSSxxx");

    static Norm normalize(Object value) {
        if (value == null) {
            return new Norm(Kind.NULL, null, null, null, "null", "null", null);
        }
        String jt = value.getClass().getSimpleName();
        if (value instanceof Boolean b) {
            return new Norm(Kind.FLAG, null, null, b ? "true" : "false", "bool", jt, null);
        }
        if (value instanceof String s) {
            return new Norm(Kind.TEXT, null, null, s, "string", jt, null);
        }
        if (value instanceof Character c) {
            return new Norm(Kind.TEXT, null, null, c.toString(), "string", jt, null);
        }
        if (value instanceof char[] chars) {
            return new Norm(Kind.TEXT, null, null, new String(chars), "string", "char[]", null);
        }
        if (value instanceof Byte || value instanceof Short || value instanceof Integer || value instanceof Long
                || value instanceof BigInteger || value instanceof java.util.concurrent.atomic.AtomicInteger
                || value instanceof java.util.concurrent.atomic.AtomicLong) {
            return new Norm(Kind.NUMBER, new BigDecimal(value.toString()), null, null, "integer", jt, null);
        }
        if (value instanceof BigDecimal d) {
            return new Norm(Kind.NUMBER, d, null, null, "decimal", jt, null);
        }
        if (value instanceof Float || value instanceof Double) {
            double d = ((Number) value).doubleValue();
            if (Double.isNaN(d) || Double.isInfinite(d)) {
                return new Norm(Kind.TEXT, null, null, Double.toString(d), "floating", jt, null);
            }
            // A float widened exactly would carry its binary error into the comparison; its
            // decimal text is what the value means.
            BigDecimal exact = value instanceof Float f ? new BigDecimal(Float.toString(f)) : new BigDecimal(d, MathContext.DECIMAL64);
            return Math.abs(d) < 7.9e28
                    ? new Norm(Kind.NUMBER, exact, d, null, "floating", jt, null)
                    : new Norm(Kind.NUMBER, null, d, null, "floating", jt, null);
        }
        if (value instanceof Number n) {
            return new Norm(Kind.NUMBER, new BigDecimal(n.toString()), null, null, "decimal", jt, null);
        }
        if (value instanceof Enum<?> e) {
            return new Norm(Kind.ENUM, BigDecimal.valueOf(e.ordinal()), null, e.name(), "enum", jt, e.ordinal());
        }
        if (value instanceof LocalDateTime moment) {
            return new Norm(Kind.MOMENT, null, null, MOMENT.format(moment), "moment", jt, null);
        }
        if (value instanceof java.sql.Timestamp moment) {
            return new Norm(Kind.MOMENT, null, null, MOMENT.format(moment.toLocalDateTime()), "moment", jt, null);
        }
        if (value instanceof java.sql.Date day) {
            return new Norm(Kind.MOMENT, null, null, MOMENT.format(day.toLocalDate().atStartOfDay()), "moment", jt, null);
        }
        if (value instanceof java.sql.Time time) {
            return new Norm(Kind.MOMENT, null, null, span(Duration.ofNanos(time.toLocalTime().toNanoOfDay())), "time", jt, null);
        }
        if (value instanceof java.util.Date date) {
            return new Norm(Kind.MOMENT, null, null, MOMENT.format(LocalDateTime.ofInstant(date.toInstant(), java.time.ZoneId.systemDefault())), "moment", jt, null);
        }
        if (value instanceof LocalDate day) {
            return new Norm(Kind.MOMENT, null, null, MOMENT.format(day.atStartOfDay()), "moment", jt, null);
        }
        if (value instanceof OffsetDateTime offset) {
            return new Norm(Kind.MOMENT, null, null, OFFSET.format(offset), "moment", jt, null);
        }
        if (value instanceof ZonedDateTime zoned) {
            return new Norm(Kind.MOMENT, null, null, OFFSET.format(zoned.toOffsetDateTime()), "moment", jt, null);
        }
        if (value instanceof Instant instant) {
            return new Norm(Kind.MOMENT, null, null, MOMENT.format(LocalDateTime.ofInstant(instant, ZoneOffset.UTC)), "moment", jt, null);
        }
        if (value.getClass().getName().equals("microsoft.sql.DateTimeOffset")) {
            try {
                OffsetDateTime offset = (OffsetDateTime) value.getClass().getMethod("getOffsetDateTime").invoke(value);
                return new Norm(Kind.MOMENT, null, null, OFFSET.format(offset), "moment", jt, null);
            } catch (ReflectiveOperationException e) {
                return new Norm(Kind.OTHER, null, null, jt + ": " + value, "other", jt, null);
            }
        }
        if (value instanceof LocalTime time) {
            return new Norm(Kind.MOMENT, null, null, span(Duration.ofNanos(time.toNanoOfDay())), "time", jt, null);
        }
        if (value instanceof Duration duration) {
            return new Norm(Kind.MOMENT, null, null, span(duration), "time", jt, null);
        }
        if (value instanceof UUID guid) {
            return new Norm(Kind.TEXT, null, null, guid.toString().toLowerCase(), "guid", jt, null);
        }
        if (value instanceof byte[] bytes) {
            return new Norm(Kind.TEXT, null, null, "0x" + HexFormat.of().formatHex(bytes), "bytes", "byte[]", null);
        }
        return new Norm(Kind.OTHER, null, null, jt + ": " + value, "other", value.getClass().getName(), null);
    }

    /** hh:mm:ss.fff, with days in front as d. where there are any - the form the .NET judge gives a TimeSpan. */
    private static String span(Duration duration) {
        long days = duration.toDays();
        Duration rest = duration.minusDays(days);
        String text = String.format("%02d:%02d:%02d.%03d", rest.toHours(), rest.toMinutesPart(), rest.toSecondsPart(), rest.toMillisPart());
        return days != 0 ? days + "." + text : text;
    }

    private static final BigDecimal EPSILON = new BigDecimal("1e-9");

    /**
     * Whether two values are equal by the rule both judges share (../values-parity.tsv): NULL
     * equals NULL alone; an enumeration equals a text by its name and a number by its ordinal
     * (the number JPA stores by default), another enumeration by its name; integers and decimals
     * compare exactly; a tolerance of 1e-9 relative (at least 1e-9 absolute) applies only where a
     * side is floating point, a Float taken as its shortest decimal text; a flag equals a flag
     * alone; text, moments, UUIDs and bytes compare by their text.
     */
    static boolean same(Norm left, Norm right) {
        if (left.kind() == Kind.ENUM || right.kind() == Kind.ENUM) {
            Norm e = left.kind() == Kind.ENUM ? left : right;
            Norm o = left.kind() == Kind.ENUM ? right : left;
            return switch (o.kind()) {
                case ENUM -> e.text().equals(o.text());
                case NUMBER -> o.decimal() != null && o.decimal().compareTo(BigDecimal.valueOf(e.ordinal())) == 0;
                case TEXT -> e.text().equals(o.text());
                default -> false;
            };
        }

        if (left.kind() != right.kind()) {
            return false;
        }

        if (left.kind() != Kind.NUMBER) {
            return java.util.Objects.equals(left.text(), right.text());
        }

        if (!left.family().equals("floating") && !right.family().equals("floating")) {
            // Integers and decimals: exactly, 5 equals 5.0 and 3000000001 differs from 3000000000.
            return left.decimal().compareTo(right.decimal()) == 0;
        }

        if (left.decimal() != null && right.decimal() != null) {
            BigDecimal a = left.decimal();
            BigDecimal b = right.decimal();
            BigDecimal scale = BigDecimal.ONE.max(a.abs().max(b.abs()));
            return a.subtract(b).abs().compareTo(EPSILON.multiply(scale)) <= 0;
        }

        double x = left.dbl() != null ? left.dbl() : left.decimal().doubleValue();
        double y = right.dbl() != null ? right.dbl() : right.decimal().doubleValue();
        return Math.abs(x - y) <= 1e-9 * Math.max(1, Math.max(Math.abs(x), Math.abs(y)));
    }

    static boolean sameRow(Norm[] left, Norm[] right) {
        if (left.length != right.length) {
            return false;
        }
        for (int i = 0; i < left.length; i++) {
            if (!same(left[i], right[i])) {
                return false;
            }
        }
        return true;
    }

    static Object json(Norm value) {
        return switch (value.kind()) {
            case NULL -> null;
            case FLAG -> value.text().equals("true");
            case NUMBER -> value.family().equals("floating") ? (Object) (value.dbl() != null ? value.dbl() : value.decimal().doubleValue()) : value.decimal();
            default -> value.text();
        };
    }

    static List<Object> jsonRow(Norm[] row) {
        List<Object> list = new ArrayList<>();
        for (Norm value : row) {
            list.add(json(value));
        }
        return list;
    }

    static Norm[] normalizeRow(Object[] row) {
        Norm[] norms = new Norm[row.length];
        for (int i = 0; i < row.length; i++) {
            norms[i] = normalize(row[i]);
        }
        return norms;
    }
}
