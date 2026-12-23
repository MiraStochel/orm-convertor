package cz.stochel.ormconvertor.javatests.tool;

import com.fasterxml.jackson.databind.ObjectMapper;
import java.io.IOException;
import java.net.URI;
import java.net.http.HttpClient;
import java.net.http.HttpRequest;
import java.net.http.HttpResponse;
import java.net.http.HttpTimeoutException;
import java.time.Duration;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/**
 * The running instance of the tool, as this suite reaches it: over HTTP, as any other
 * client would (decision 078). The translation path emits Java from a .NET process and
 * this suite lives in a JVM, so the process boundary is crossed by the product surface
 * the tool already has - the REST contract of decision 043 - and not by a format invented
 * for the tests.
 *
 * <p>The address is configuration and its absence is a failure, the same rule the JDBC URL
 * follows: the suite runs only where someone started an instance for it, so skipping would
 * have nothing to say. On that instance the suite waits by itself, because the image the
 * compose service is built from carries no {@code curl} for a health check and the CI job
 * has no compose at all.
 */
public final class ToolApi {

    /** Base address including the deployment path {@code /orm}. */
    public static final String API_URL_VARIABLE = "ORMCONVERTOR_API_URL";

    private static final Duration READY_TIMEOUT = Duration.ofMinutes(3);
    private static final Duration READY_POLL = Duration.ofSeconds(2);
    private static final Duration REQUEST_TIMEOUT = Duration.ofMinutes(2);

    private static final ObjectMapper MAPPER = new ObjectMapper();

    private static final HttpClient CLIENT = HttpClient.newBuilder()
            .connectTimeout(Duration.ofSeconds(10))
            .build();

    private ToolApi() {
    }

    /**
     * The instance gave no answer to a conversion request: none within the time waited
     * ({@link #timedOut()}), or none at all - the connection refused or reset, which is an
     * instance that died or is restarting. An {@link IllegalStateException}, as every failure
     * of this client is, so that a caller that does not tell the two apart need not.
     */
    public static final class NoAnswer extends IllegalStateException {

        private final boolean timedOut;

        NoAnswer(String message, IOException cause, boolean timedOut) {
            super(message, cause);
            this.timedOut = timedOut;
        }

        public boolean timedOut() {
            return timedOut;
        }
    }

    public static String baseUrl() {
        String url = System.getenv(API_URL_VARIABLE);
        if (url == null || url.isBlank()) {
            throw new IllegalStateException(
                    "No instance of the tool configured. Set " + API_URL_VARIABLE + " to its base address "
                    + "including the deployment path, such as \"http://localhost:5072/orm\", or run the suite "
                    + "in its container with \"docker compose --profile test run --rm java_tests\", which "
                    + "starts the instance as the service test_app.");
        }
        return url.endsWith("/") ? url.substring(0, url.length() - 1) : url;
    }

    /**
     * Waits until the instance answers. {@code /required-content} is the cheapest endpoint
     * that proves the whole pipeline is up - it is a reading endpoint with no body and no
     * database behind it - and 200 from it is the condition the compose ordering cannot
     * express on its own.
     */
    public static void awaitReady() {
        awaitReady(baseUrl());
    }

    /**
     * The same, for an instance at another address - the one whose catalog is LdbcSnb, which
     * the judge of the LDBC catalog translates against (decision 117).
     */
    public static void awaitReady(String base) {
        String url = base + "/required-content";
        long deadline = System.nanoTime() + READY_TIMEOUT.toNanos();
        String lastFailure = "no attempt was made";

        while (System.nanoTime() < deadline) {
            try {
                HttpResponse<String> response = CLIENT.send(
                        HttpRequest.newBuilder(URI.create(url)).GET().timeout(REQUEST_TIMEOUT).build(),
                        HttpResponse.BodyHandlers.ofString());

                if (response.statusCode() == 200) {
                    return;
                }
                lastFailure = "it answered " + response.statusCode();
            } catch (IOException e) {
                lastFailure = e.getClass().getSimpleName() + ": " + e.getMessage();
            } catch (InterruptedException e) {
                Thread.currentThread().interrupt();
                throw new IllegalStateException("Interrupted while waiting for " + url, e);
            }

            try {
                Thread.sleep(READY_POLL);
            } catch (InterruptedException e) {
                Thread.currentThread().interrupt();
                throw new IllegalStateException("Interrupted while waiting for " + url, e);
            }
        }

        throw new IllegalStateException("The instance at " + url + " did not answer within "
                + READY_TIMEOUT.toSeconds() + " s; last attempt: " + lastFailure);
    }

    /**
     * One translation: the units of the request in the order given, the answer as the
     * contract describes it. A non-200 comes back as the status code and the body rather
     * than as an exception, so the scenario can assert the code and print the reason.
     */
    public static ToolResponse convert(int sourceOrm, int targetOrm, List<InputUnit> units) {
        return convert(baseUrl(), sourceOrm, targetOrm, units);
    }

    /** The same, against the instance at the given address. */
    public static ToolResponse convert(String base, int sourceOrm, int targetOrm, List<InputUnit> units) {
        return convert(base, sourceOrm, targetOrm, units, REQUEST_TIMEOUT);
    }

    /**
     * The same, waiting for the answer at most the time given: the Java half of the limits run
     * waits the bound of S3 and a reserve, as the .NET half's child does (decisions 190 and 195),
     * because a translation that has not returned by then is {@code too slow} whenever it
     * returns. No answer within the time, or no answer at all, is a {@link NoAnswer}.
     */
    public static ToolResponse convert(String base, int sourceOrm, int targetOrm, List<InputUnit> units, Duration timeout) {
        return convert(base, sourceOrm, targetOrm, units, timeout, false);
    }

    /** The translation with every query method inside a whole source file (decision 267). */
    public static ToolResponse convertToWholeFiles(int sourceOrm, int targetOrm, List<InputUnit> units) {
        return convert(baseUrl(), sourceOrm, targetOrm, units, REQUEST_TIMEOUT, true);
    }

    private static ToolResponse convert(String base, int sourceOrm, int targetOrm, List<InputUnit> units, Duration timeout, boolean wholeFiles) {
        Map<String, Object> request = new LinkedHashMap<>();
        request.put("sourceOrm", sourceOrm);
        request.put("targetOrm", targetOrm);
        request.put("sources", units);
        if (wholeFiles) {
            request.put("wholeFiles", true);
        }

        try {
            HttpResponse<String> response = CLIENT.send(
                    HttpRequest.newBuilder(URI.create(base + "/convert"))
                            .header("Content-Type", "application/json")
                            .timeout(timeout)
                            .POST(HttpRequest.BodyPublishers.ofString(MAPPER.writeValueAsString(request)))
                            .build(),
                    HttpResponse.BodyHandlers.ofString());

            ConversionResponse conversion = response.statusCode() == 200
                    ? MAPPER.readValue(response.body(), ConversionResponse.class)
                    : null;

            return new ToolResponse(response.statusCode(), response.body(), conversion);
        } catch (HttpTimeoutException e) {
            throw new NoAnswer("The instance at " + base + " did not answer the conversion request within " + timeout.toSeconds() + " s.", e, true);
        } catch (IOException e) {
            throw new NoAnswer("The conversion request to " + base + "/convert failed: " + e.getClass().getSimpleName() + ": " + e.getMessage(), e, false);
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
            throw new IllegalStateException("Interrupted during the conversion request.", e);
        }
    }

    /**
     * A reading endpoint of the instance at the given address, as its JSON body - the LDBC
     * catalog of decision 110, whose binding to the judge this suite replays the validation
     * set by (decision 117). A status other than 200 is a failure that carries the body.
     */
    public static <T> T get(String base, String path, Class<T> type) {
        try {
            HttpResponse<String> response = CLIENT.send(
                    HttpRequest.newBuilder(URI.create(base + path)).GET().timeout(REQUEST_TIMEOUT).build(),
                    HttpResponse.BodyHandlers.ofString());

            if (response.statusCode() != 200) {
                throw new IllegalStateException("GET " + base + path + " answered " + response.statusCode() + ": " + response.body());
            }

            return MAPPER.readValue(response.body(), type);
        } catch (IOException e) {
            throw new IllegalStateException("GET " + base + path + " failed.", e);
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
            throw new IllegalStateException("Interrupted during GET " + base + path + ".", e);
        }
    }
}
