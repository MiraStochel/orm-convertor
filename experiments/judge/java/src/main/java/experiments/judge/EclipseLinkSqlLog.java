package experiments.judge;

import org.eclipse.persistence.logging.AbstractSessionLog;
import org.eclipse.persistence.logging.SessionLog;
import org.eclipse.persistence.logging.SessionLogEntry;

/** EclipseLink's log: the entries of the category sql go to the verdict's SQL, warnings and worse to stderr. */
public final class EclipseLinkSqlLog extends AbstractSessionLog {

    public EclipseLinkSqlLog() {
    }

    @Override
    public void log(SessionLogEntry entry) {
        if (!shouldLog(entry.getLevel(), entry.getNameSpace())) {
            return;
        }
        String message = formatMessage(entry);
        if (message == null || message.isBlank()) {
            return;
        }
        if (SessionLog.SQL.equals(entry.getNameSpace())) {
            Host.Captured.add(message);
        } else if (entry.getLevel() >= SessionLog.WARNING) {
            System.err.println("[EclipseLink " + entry.getNameSpace() + "] " + message);
        }
    }
}
