package experiments.judge;

/** A defect of the input, of the command line or of the database: no verdict is written. */
final class JudgeException extends RuntimeException {

    private static final long serialVersionUID = 1L;

    JudgeException(String message) {
        super(message);
    }

    JudgeException(String message, Throwable cause) {
        super(message, cause);
    }
}
