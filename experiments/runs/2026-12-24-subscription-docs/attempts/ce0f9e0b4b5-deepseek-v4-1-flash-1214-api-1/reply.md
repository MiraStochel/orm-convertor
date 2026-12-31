FILE: AlertCurrentEntity.cs | CSharpEntity
```cs
namespace org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity
{
    public long alertId { get; set; }
    public long historyId { get; set; }
    public long definitionId { get; set; }
    public long latestTimestamp { get; set; }
    public string maintenanceState { get; set; } = null!;
    public long originalTimestamp { get; set; }
    public string? latestText { get; set; }
    public long occurrences { get; set; }
    public string firmness { get; set; } = null!;
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```cs
namespace org.apache.ambari.server.orm.entities;

public class AlertDefinitionEntity
{
    public long definitionId { get; set; }
    public long clusterId { get; set; }
    public string definitionName { get; set; } = null!;
    public string serviceName { get; set; } = null!;
    public string? componentName { get; set; }
    public string scope { get; set; } = null!;
    public string? label { get; set; }
    public string? helpURL { get; set; }
    public string? description { get; set; }
    public short enabled { get; set; }
    public int scheduleInterval { get; set; }
    public string sourceType { get; set; } = null!;
    public string source { get; set; } = null!;
    public string hash { get; set; } = null!;
    public short ignoreHost { get; set; }
    public int repeatTolerance { get; set; }
    public short repeatToleranceEnabled { get; set; }
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```cs
namespace org.apache.ambari.server.orm.entities;

public class AlertGroupEntity
{
    public long groupId { get; set; }
    public long clusterId { get; set; }
    public string groupName { get; set; } = null!;
    public short isDefault { get; set; }
    public string? serviceName { get; set; }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```cs
namespace org.apache.ambari.server.orm.entities;

public class AlertHistoryEntity
{
    public long alertId { get; set; }
    public long clusterId { get; set; }
    public long alertDefinitionId { get; set; }
    public string serviceName { get; set; } = null!;
    public string? componentName { get; set; }
    public string? hostName { get; set; }
    public string? alertInstance { get; set; }
    public long alertTimestamp { get; set; }
    public string? alertLabel { get; set; }
    public string alertState { get; set; } = null!;
    public string? alertText { get; set; }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```cs
namespace org.apache.ambari.server.orm.entities;

public class AlertNoticeEntity
{
    public long notificationId { get; set; }
    public long targetId { get; set; }
    public long historyId { get; set; }
    public string notifyState { get; set; } = null!;
    public string uuid { get; set; } = null!;
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```cs
namespace org.apache.ambari.server.orm.entities;

public class AlertTargetEntity
{
    public long targetId { get; set; }
    public string targetName { get; set; } = null!;
    public string notificationType { get; set; } = null!;
    public string? properties { get; set; }
    public string? description { get; set; }
    public short isGlobal { get; set; }
    public short isEnabled { get; set; }
}
```

FILE: AlertCurrentEntity_findAll.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAllQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT c.alert_id AS alertId,
                   c.history_id AS historyId,
                   c.definition_id AS definitionId,
                   c.latest_timestamp AS latestTimestamp,
                   c.maintenance_state AS maintenanceState,
                   c.original_timestamp AS originalTimestamp,
                   c.latest_text AS latestText,
                   c.occurrences AS occurrences,
                   c.firmness AS firmness
            FROM [{{schema}}].alert_current c
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByCluster.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByClusterQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT c.alert_id AS alertId,
                   c.history_id AS historyId,
                   c.definition_id AS definitionId,
                   c.latest_timestamp AS latestTimestamp,
                   c.maintenance_state AS maintenanceState,
                   c.original_timestamp AS originalTimestamp,
                   c.latest_text AS latestText,
                   c.occurrences AS occurrences,
                   c.firmness AS firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_history h ON c.history_id = h.alert_id
            WHERE h.cluster_id = @clusterId
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByDefinitionId.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionIdQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT c.alert_id AS alertId,
                   c.history_id AS historyId,
                   c.definition_id AS definitionId,
                   c.latest_timestamp AS latestTimestamp,
                   c.maintenance_state AS maintenanceState,
                   c.original_timestamp AS originalTimestamp,
                   c.latest_text AS latestText,
                   c.occurrences AS occurrences,
                   c.firmness AS firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_definition d ON c.definition_id = d.definition_id
            WHERE d.definition_id = @definitionId
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByService.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByService(
        IDbConnection connection,
        long clusterId,
        string serviceName,
        IEnumerable<string> inlist)
    {
        const string sql = """
            SELECT c.alert_id AS alertId,
                   c.history_id AS historyId,
                   c.definition_id AS definitionId,
                   c.latest_timestamp AS latestTimestamp,
                   c.maintenance_state AS maintenanceState,
                   c.original_timestamp AS originalTimestamp,
                   c.latest_text AS latestText,
                   c.occurrences AS occurrences,
                   c.firmness AS firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_history h ON c.history_id = h.alert_id
            INNER JOIN [{{schema}}].alert_definition d ON h.alert_definition_id = d.definition_id
            WHERE h.cluster_id = @clusterId
              AND h.service_name = @serviceName
              AND d.scope IN @inlist
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, serviceName, inlist }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByHostAndName.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndNameQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByHostAndName(
        IDbConnection connection,
        long clusterId,
        string definitionName,
        string? hostName)
    {
        const string sql = """
            SELECT c.alert_id AS alertId,
                   c.history_id AS historyId,
                   c.definition_id AS definitionId,
                   c.latest_timestamp AS latestTimestamp,
                   c.maintenance_state AS maintenanceState,
                   c.original_timestamp AS originalTimestamp,
                   c.latest_text AS latestText,
                   c.occurrences AS occurrences,
                   c.firmness AS firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_history h ON c.history_id = h.alert_id
            INNER JOIN [{{schema}}].alert_definition d ON h.alert_definition_id = d.definition_id
            WHERE h.cluster_id = @clusterId
              AND d.definition_name = @definitionName
              AND h.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHostQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByNameAndNoHost(
        IDbConnection connection,
        long clusterId,
        string definitionName)
    {
        const string sql = """
            SELECT c.alert_id AS alertId,
                   c.history_id AS historyId,
                   c.definition_id AS definitionId,
                   c.latest_timestamp AS latestTimestamp,
                   c.maintenance_state AS maintenanceState,
                   c.original_timestamp AS originalTimestamp,
                   c.latest_text AS latestText,
                   c.occurrences AS occurrences,
                   c.firmness AS firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_history h ON c.history_id = h.alert_id
            INNER JOIN [{{schema}}].alert_definition d ON h.alert_definition_id = d.definition_id
            WHERE h.cluster_id = @clusterId
              AND d.definition_name = @definitionName
              AND h.host_name IS NULL
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByHostComponent.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponentQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByHostComponent(
        IDbConnection connection,
        string serviceName,
        string? componentName,
        string? hostName)
    {
        const string sql = """
            SELECT c.alert_id AS alertId,
                   c.history_id AS historyId,
                   c.definition_id AS definitionId,
                   c.latest_timestamp AS latestTimestamp,
                   c.maintenance_state AS maintenanceState,
                   c.original_timestamp AS originalTimestamp,
                   c.latest_text AS latestText,
                   c.occurrences AS occurrences,
                   c.firmness AS firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_history h ON c.history_id = h.alert_id
            WHERE h.service_name = @serviceName
              AND h.component_name = @componentName
              AND h.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { serviceName, componentName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByHost.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByHost(IDbConnection connection, string? hostName)
    {
        const string sql = """
            SELECT c.alert_id AS alertId,
                   c.history_id AS historyId,
                   c.definition_id AS definitionId,
                   c.latest_timestamp AS latestTimestamp,
                   c.maintenance_state AS maintenanceState,
                   c.original_timestamp AS originalTimestamp,
                   c.latest_text AS latestText,
                   c.occurrences AS occurrences,
                   c.firmness AS firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_history h ON c.history_id = h.alert_id
            WHERE h.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByServiceName.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceNameQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByServiceName(
        IDbConnection connection,
        string serviceName)
    {
        const string sql = """
            SELECT c.alert_id AS alertId,
                   c.history_id AS historyId,
                   c.definition_id AS definitionId,
                   c.latest_timestamp AS latestTimestamp,
                   c.maintenance_state AS maintenanceState,
                   c.original_timestamp AS originalTimestamp,
                   c.latest_text AS latestText,
                   c.occurrences AS occurrences,
                   c.firmness AS firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_history h ON c.history_id = h.alert_id
            WHERE h.service_name = @serviceName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { serviceName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findDisabled.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabledQuery
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findDisabled(IDbConnection connection)
    {
        const string sql = """
            SELECT c.alert_id AS alertId,
                   c.history_id AS historyId,
                   c.definition_id AS definitionId,
                   c.latest_timestamp AS latestTimestamp,
                   c.maintenance_state AS maintenanceState,
                   c.original_timestamp AS originalTimestamp,
                   c.latest_text AS latestText,
                   c.occurrences AS occurrences,
                   c.firmness AS firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_definition d ON c.definition_id = d.definition_id
            WHERE d.enabled = 0
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findAll.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT d.definition_id AS definitionId,
                   d.cluster_id AS clusterId,
                   d.definition_name AS definitionName,
                   d.service_name AS serviceName,
                   d.component_name AS componentName,
                   d.scope AS scope,
                   d.label AS label,
                   d.help_url AS helpURL,
                   d.description AS description,
                   d.enabled AS enabled,
                   d.schedule_interval AS scheduleInterval,
                   d.source_type AS sourceType,
                   d.alert_source AS source,
                   d.hash AS hash,
                   d.ignore_host AS ignoreHost,
                   d.repeat_tolerance AS repeatTolerance,
                   d.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].alert_definition d
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findAllInCluster.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInClusterQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findAllInCluster(
        IDbConnection connection,
        long clusterId)
    {
        const string sql = """
            SELECT d.definition_id AS definitionId,
                   d.cluster_id AS clusterId,
                   d.definition_name AS definitionName,
                   d.service_name AS serviceName,
                   d.component_name AS componentName,
                   d.scope AS scope,
                   d.label AS label,
                   d.help_url AS helpURL,
                   d.description AS description,
                   d.enabled AS enabled,
                   d.schedule_interval AS scheduleInterval,
                   d.source_type AS sourceType,
                   d.alert_source AS source,
                   d.hash AS hash,
                   d.ignore_host AS ignoreHost,
                   d.repeat_tolerance AS repeatTolerance,
                   d.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].alert_definition d
            WHERE d.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInClusterQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findAllEnabledInCluster(
        IDbConnection connection,
        long clusterId)
    {
        const string sql = """
            SELECT d.definition_id AS definitionId,
                   d.cluster_id AS clusterId,
                   d.definition_name AS definitionName,
                   d.service_name AS serviceName,
                   d.component_name AS componentName,
                   d.scope AS scope,
                   d.label AS label,
                   d.help_url AS helpURL,
                   d.description AS description,
                   d.enabled AS enabled,
                   d.schedule_interval AS scheduleInterval,
                   d.source_type AS sourceType,
                   d.alert_source AS source,
                   d.hash AS hash,
                   d.ignore_host AS ignoreHost,
                   d.repeat_tolerance AS repeatTolerance,
                   d.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].alert_definition d
            WHERE d.cluster_id = @clusterId
              AND d.enabled = 1
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByName.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByNameQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findByName(
        IDbConnection connection,
        string definitionName,
        long clusterId)
    {
        const string sql = """
            SELECT d.definition_id AS definitionId,
                   d.cluster_id AS clusterId,
                   d.definition_name AS definitionName,
                   d.service_name AS serviceName,
                   d.component_name AS componentName,
                   d.scope AS scope,
                   d.label AS label,
                   d.help_url AS helpURL,
                   d.description AS description,
                   d.enabled AS enabled,
                   d.schedule_interval AS scheduleInterval,
                   d.source_type AS sourceType,
                   d.alert_source AS source,
                   d.hash AS hash,
                   d.ignore_host AS ignoreHost,
                   d.repeat_tolerance AS repeatTolerance,
                   d.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].alert_definition d
            WHERE d.definition_name = @definitionName
              AND d.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { definitionName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByService.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findByService(
        IDbConnection connection,
        string serviceName,
        long clusterId)
    {
        const string sql = """
            SELECT d.definition_id AS definitionId,
                   d.cluster_id AS clusterId,
                   d.definition_name AS definitionName,
                   d.service_name AS serviceName,
                   d.component_name AS componentName,
                   d.scope AS scope,
                   d.label AS label,
                   d.help_url AS helpURL,
                   d.description AS description,
                   d.enabled AS enabled,
                   d.schedule_interval AS scheduleInterval,
                   d.source_type AS sourceType,
                   d.alert_source AS source,
                   d.hash AS hash,
                   d.ignore_host AS ignoreHost,
                   d.repeat_tolerance AS repeatTolerance,
                   d.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].alert_definition d
            WHERE d.service_name = @serviceName
              AND d.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponentQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findByServiceAndComponent(
        IDbConnection connection,
        string serviceName,
        string? componentName,
        long clusterId)
    {
        const string sql = """
            SELECT d.definition_id AS definitionId,
                   d.cluster_id AS clusterId,
                   d.definition_name AS definitionName,
                   d.service_name AS serviceName,
                   d.component_name AS componentName,
                   d.scope AS scope,
                   d.label AS label,
                   d.help_url AS helpURL,
                   d.description AS description,
                   d.enabled AS enabled,
                   d.schedule_interval AS scheduleInterval,
                   d.source_type AS sourceType,
                   d.alert_source AS source,
                   d.hash AS hash,
                   d.ignore_host AS ignoreHost,
                   d.repeat_tolerance AS repeatTolerance,
                   d.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].alert_definition d
            WHERE d.service_name = @serviceName
              AND d.component_name = @componentName
              AND d.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, componentName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByIds.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIdsQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findByIds(
        IDbConnection connection,
        IEnumerable<long> definitionIds)
    {
        const string sql = """
            SELECT d.definition_id AS definitionId,
                   d.cluster_id AS clusterId,
                   d.definition_name AS definitionName,
                   d.service_name AS serviceName,
                   d.component_name AS componentName,
                   d.scope AS scope,
                   d.label AS label,
                   d.help_url AS helpURL,
                   d.description AS description,
                   d.enabled AS enabled,
                   d.schedule_interval AS scheduleInterval,
                   d.source_type AS sourceType,
                   d.alert_source AS source,
                   d.hash AS hash,
                   d.ignore_host AS ignoreHost,
                   d.repeat_tolerance AS repeatTolerance,
                   d.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].alert_definition d
            WHERE d.definition_id IN @definitionIds
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { definitionIds }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findBySourceType.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceTypeQuery
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findBySourceType(
        IDbConnection connection,
        long clusterId,
        string sourceType)
    {
        const string sql = """
            SELECT d.definition_id AS definitionId,
                   d.cluster_id AS clusterId,
                   d.definition_name AS definitionName,
                   d.service_name AS serviceName,
                   d.component_name AS componentName,
                   d.scope AS scope,
                   d.label AS label,
                   d.help_url AS helpURL,
                   d.description AS description,
                   d.enabled AS enabled,
                   d.schedule_interval AS scheduleInterval,
                   d.source_type AS sourceType,
                   d.alert_source AS source,
                   d.hash AS hash,
                   d.ignore_host AS ignoreHost,
                   d.repeat_tolerance AS repeatTolerance,
                   d.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].alert_definition d
            WHERE d.cluster_id = @clusterId
              AND d.source_type = @sourceType
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId, sourceType }).ToList();
    }
}
```

FILE: AlertGroupEntity_findAll.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllQuery
{
    public static List<AlertGroupEntity> AlertGroupEntity_findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT g.group_id AS groupId,
                   g.cluster_id AS clusterId,
                   g.group_name AS groupName,
                   g.is_default AS isDefault,
                   g.service_name AS serviceName
            FROM [{{schema}}].alert_group g
            """;
        return connection.Query<AlertGroupEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertGroupEntity_findAllInCluster.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInClusterQuery
{
    public static List<AlertGroupEntity> AlertGroupEntity_findAllInCluster(
        IDbConnection connection,
        long clusterId)
    {
        const string sql = """
            SELECT g.group_id AS groupId,
                   g.cluster_id AS clusterId,
                   g.group_name AS groupName,
                   g.is_default AS isDefault,
                   g.service_name AS serviceName
            FROM [{{schema}}].alert_group g
            WHERE g.cluster_id = @clusterId
            """;
        return connection.Query<AlertGroupEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntity_findByNameInCluster.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInClusterQuery
{
    public static List<AlertGroupEntity> AlertGroupEntity_findByNameInCluster(
        IDbConnection connection,
        string groupName,
        long clusterId)
    {
        const string sql = """
            SELECT g.group_id AS groupId,
                   g.cluster_id AS clusterId,
                   g.group_name AS groupName,
                   g.is_default AS isDefault,
                   g.service_name AS serviceName
            FROM [{{schema}}].alert_group g
            WHERE g.group_name = @groupName
              AND g.cluster_id = @clusterId
            """;
        return connection.Query<AlertGroupEntity>(sql, new { groupName, clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroupQuery
{
    public static List<AlertGroupEntity> AlertGroupEntity_findServiceDefaultGroup(
        IDbConnection connection,
        long clusterId,
        string? serviceName)
    {
        const string sql = """
            SELECT g.group_id AS groupId,
                   g.cluster_id AS clusterId,
                   g.group_name AS groupName,
                   g.is_default AS isDefault,
                   g.service_name AS serviceName
            FROM [{{schema}}].alert_group g
            WHERE g.cluster_id = @clusterId
              AND g.service_name = @serviceName
              AND g.is_default = 1
            """;
        return connection.Query<AlertGroupEntity>(sql, new { clusterId, serviceName }).ToList();
    }
}
```

FILE: AlertGroupEntity_findByIds.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIdsQuery
{
    public static List<AlertGroupEntity> AlertGroupEntity_findByIds(
        IDbConnection connection,
        IEnumerable<long> groupIds)
    {
        const string sql = """
            SELECT g.group_id AS groupId,
                   g.cluster_id AS clusterId,
                   g.group_name AS groupName,
                   g.is_default AS isDefault,
                   g.service_name AS serviceName
            FROM [{{schema}}].alert_group g
            WHERE g.group_id IN @groupIds
            """;
        return connection.Query<AlertGroupEntity>(sql, new { groupIds }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAll.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllQuery
{
    public static List<AlertHistoryEntity> AlertHistoryEntity_findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT h.alert_id AS alertId,
                   h.cluster_id AS clusterId,
                   h.alert_definition_id AS alertDefinitionId,
                   h.service_name AS serviceName,
                   h.component_name AS componentName,
                   h.host_name AS hostName,
                   h.alert_instance AS alertInstance,
                   h.alert_timestamp AS alertTimestamp,
                   h.alert_label AS alertLabel,
                   h.alert_state AS alertState,
                   h.alert_text AS alertText
            FROM [{{schema}}].alert_history h
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInCluster.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterQuery
{
    public static List<AlertHistoryEntity> AlertHistoryEntity_findAllInCluster(
        IDbConnection connection,
        long clusterId)
    {
        const string sql = """
            SELECT h.alert_id AS alertId,
                   h.cluster_id AS clusterId,
                   h.alert_definition_id AS alertDefinitionId,
                   h.service_name AS serviceName,
                   h.component_name AS componentName,
                   h.host_name AS hostName,
                   h.alert_instance AS alertInstance,
                   h.alert_timestamp AS alertTimestamp,
                   h.alert_label AS alertLabel,
                   h.alert_state AS alertState,
                   h.alert_text AS alertText
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithStateQuery
{
    public static List<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterWithState(
        IDbConnection connection,
        long clusterId,
        IEnumerable<string> alertStates)
    {
        const string sql = """
            SELECT h.alert_id AS alertId,
                   h.cluster_id AS clusterId,
                   h.alert_definition_id AS alertDefinitionId,
                   h.service_name AS serviceName,
                   h.component_name AS componentName,
                   h.host_name AS hostName,
                   h.alert_instance AS alertInstance,
                   h.alert_timestamp AS alertTimestamp,
                   h.alert_label AS alertLabel,
                   h.alert_state AS alertState,
                   h.alert_text AS alertText
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId
              AND h.alert_state IN @alertStates
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, alertStates }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDatesQuery
{
    public static List<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterBetweenDates(
        IDbConnection connection,
        long clusterId,
        long startDate,
        long endDate)
    {
        const string sql = """
            SELECT h.alert_id AS alertId,
                   h.cluster_id AS clusterId,
                   h.alert_definition_id AS alertDefinitionId,
                   h.service_name AS serviceName,
                   h.component_name AS componentName,
                   h.host_name AS hostName,
                   h.alert_instance AS alertInstance,
                   h.alert_timestamp AS alertTimestamp,
                   h.alert_label AS alertLabel,
                   h.alert_state AS alertState,
                   h.alert_text AS alertText
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId
              AND h.alert_timestamp BETWEEN @startDate AND @endDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, startDate, endDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDateQuery
{
    public static List<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterBeforeDate(
        IDbConnection connection,
        long clusterId,
        long beforeDate)
    {
        const string sql = """
            SELECT h.alert_id AS alertId,
                   h.cluster_id AS clusterId,
                   h.alert_definition_id AS alertDefinitionId,
                   h.service_name AS serviceName,
                   h.component_name AS componentName,
                   h.host_name AS hostName,
                   h.alert_instance AS alertInstance,
                   h.alert_timestamp AS alertTimestamp,
                   h.alert_label AS alertLabel,
                   h.alert_state AS alertState,
                   h.alert_text AS alertText
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId
              AND h.alert_timestamp <= @beforeDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDateQuery
{
    public static List<dynamic> AlertHistoryEntity_findAllIdsInClusterBeforeDate(
        IDbConnection connection,
        long clusterId,
        long beforeDate)
    {
        const string sql = """
            SELECT h.alert_id AS alertId
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId
              AND h.alert_timestamp <= @beforeDate
            """;
        return connection.Query<dynamic>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDateQuery
{
    public static List<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterAfterDate(
        IDbConnection connection,
        long clusterId,
        long afterDate)
    {
        const string sql = """
            SELECT h.alert_id AS alertId,
                   h.cluster_id AS clusterId,
                   h.alert_definition_id AS alertDefinitionId,
                   h.service_name AS serviceName,
                   h.component_name AS componentName,
                   h.host_name AS hostName,
                   h.alert_instance AS alertInstance,
                   h.alert_timestamp AS alertTimestamp,
                   h.alert_label AS alertLabel,
                   h.alert_state AS alertState,
                   h.alert_text AS alertText
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId
              AND h.alert_timestamp >= @afterDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, afterDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionIdQuery
{
    public static List<dynamic> AlertHistoryEntity_findHistoryIdsByDefinitionId(
        IDbConnection connection,
        long definitionId)
    {
        const string sql = """
            SELECT h.alert_id AS alertId
            FROM [{{schema}}].alert_history h
            WHERE h.alert_definition_id = @definitionId
            ORDER BY h.alert_id
            """;
        return connection.Query<dynamic>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertNoticeEntity_findAll.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAllQuery
{
    public static List<AlertNoticeEntity> AlertNoticeEntity_findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT n.notification_id AS notificationId,
                   n.target_id AS targetId,
                   n.history_id AS historyId,
                   n.notify_state AS notifyState,
                   n.uuid AS uuid
            FROM [{{schema}}].alert_notice n
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertNoticeEntity_findByState.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByStateQuery
{
    public static List<AlertNoticeEntity> AlertNoticeEntity_findByState(
        IDbConnection connection,
        string notifyState)
    {
        const string sql = """
            SELECT n.notification_id AS notificationId,
                   n.target_id AS targetId,
                   n.history_id AS historyId,
                   n.notify_state AS notifyState,
                   n.uuid AS uuid
            FROM [{{schema}}].alert_notice n
            WHERE n.notify_state = @notifyState
            ORDER BY n.notification_id
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { notifyState }).ToList();
    }
}
```

FILE: AlertNoticeEntity_findByUuid.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuidQuery
{
    public static List<AlertNoticeEntity> AlertNoticeEntity_findByUuid(
        IDbConnection connection,
        string uuid)
    {
        const string sql = """
            SELECT n.notification_id AS notificationId,
                   n.target_id AS targetId,
                   n.history_id AS historyId,
                   n.notify_state AS notifyState,
                   n.uuid AS uuid
            FROM [{{schema}}].alert_notice n
            WHERE n.uuid = @uuid
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { uuid }).ToList();
    }
}
```

FILE: AlertNoticeEntity_findByHistoryIds.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIdsQuery
{
    public static List<AlertNoticeEntity> AlertNoticeEntity_findByHistoryIds(
        IDbConnection connection,
        IEnumerable<long> historyIds)
    {
        const string sql = """
            SELECT n.notification_id AS notificationId,
                   n.target_id AS targetId,
                   n.history_id AS historyId,
                   n.notify_state AS notifyState,
                   n.uuid AS uuid
            FROM [{{schema}}].alert_notice n
            WHERE n.history_id IN @historyIds
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { historyIds }).ToList();
    }
}
```

FILE: AlertTargetEntity_findAll.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllQuery
{
    public static List<AlertTargetEntity> AlertTargetEntity_findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT t.target_id AS targetId,
                   t.target_name AS targetName,
                   t.notification_type AS notificationType,
                   t.properties AS properties,
                   t.description AS description,
                   t.is_global AS isGlobal,
                   t.is_enabled AS isEnabled
            FROM [{{schema}}].alert_target t
            """;
        return connection.Query<AlertTargetEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertTargetEntity_findAllGlobal.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobalQuery
{
    public static List<AlertTargetEntity> AlertTargetEntity_findAllGlobal(IDbConnection connection)
    {
        const string sql = """
            SELECT t.target_id AS targetId,
                   t.target_name AS targetName,
                   t.notification_type AS notificationType,
                   t.properties AS properties,
                   t.description AS description,
                   t.is_global AS isGlobal,
                   t.is_enabled AS isEnabled
            FROM [{{schema}}].alert_target t
            WHERE t.is_global = 1
            """;
        return connection.Query<AlertTargetEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertTargetEntity_findByName.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByNameQuery
{
    public static List<AlertTargetEntity> AlertTargetEntity_findByName(
        IDbConnection connection,
        string targetName)
    {
        const string sql = """
            SELECT t.target_id AS targetId,
                   t.target_name AS targetName,
                   t.notification_type AS notificationType,
                   t.properties AS properties,
                   t.description AS description,
                   t.is_global AS isGlobal,
                   t.is_enabled AS isEnabled
            FROM [{{schema}}].alert_target t
            WHERE t.target_name = @targetName
            """;
        return connection.Query<AlertTargetEntity>(sql, new { targetName }).ToList();
    }
}
```

FILE: AlertTargetEntity_findByIds.cs | CSharpQuery
```cs
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIdsQuery
{
    public static List<AlertTargetEntity> AlertTargetEntity_findByIds(
        IDbConnection connection,
        IEnumerable<long> targetIds)
    {
        const string sql = """
            SELECT t.target_id AS targetId,
                   t.target_name AS targetName,
                   t.notification_type AS notificationType,
                   t.properties AS properties,
                   t.description AS description,
                   t.is_global AS isGlobal,
                   t.is_enabled AS isEnabled
            FROM [{{schema}}].alert_target t
            WHERE t.target_id IN @targetIds
            """;
        return connection.Query<AlertTargetEntity>(sql, new { targetIds }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "OpenAI ChatGPT (exact model version not exposed in this session)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Used the input package name org.apache.ambari.server.orm.entities as the C# file-scoped namespace.",
    "JPA named-query names containing a dot were translated to C# method identifiers by replacing the dot with an underscore, and each query was placed in a uniquely named static class.",
    "JPA association and collection properties were not represented as object properties; scalar foreign-key columns were represented instead. AlertNoticeEntity has a targetId scalar property for the alert_notice.target_id join column, which the input expressed only through its alertTarget association.",
    "Column aliases use the input Java property spelling because Dapper underscore-to-PascalCase matching is disabled.",
    "SQL parameters use @name; JPQL IN parameters accept IEnumerable<T> and rely on Dapper list expansion.",
    "Database numeric types were mapped as BIGINT to long, INTEGER to int, and SMALLINT to short; nullable database string columns were typed as string?.",
    "Queries selecting only a scalar column return List<dynamic> as required for projections; entity-selecting queries return the corresponding entity type.",
    "No ordering was added where the source named query had none; source ORDER BY clauses were retained.",
    "Named association paths were translated with inner joins on the mapped foreign keys; the foreign keys involved are NOT NULL in the supplied schema.",
    "Every table reference uses the literal placeholder schema as [{{schema}}]."
  ]
}
```