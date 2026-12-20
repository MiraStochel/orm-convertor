FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Row of [{{schema}}].alert_current.
/// </summary>
public class AlertCurrentEntity
{
    /// <summary>alert_id BIGINT NOT NULL (primary key)</summary>
    public long alertId { get; set; }

    /// <summary>history_id BIGINT NOT NULL</summary>
    public long historyId { get; set; }

    /// <summary>definition_id BIGINT NOT NULL</summary>
    public long definitionId { get; set; }

    /// <summary>latest_timestamp BIGINT NOT NULL</summary>
    public long latestTimestamp { get; set; }

    /// <summary>maintenance_state VARCHAR(255) NOT NULL</summary>
    public string maintenanceState { get; set; } = "OFF";

    /// <summary>original_timestamp BIGINT NOT NULL</summary>
    public long originalTimestamp { get; set; }

    /// <summary>latest_text TEXT NULL</summary>
    public string? latestText { get; set; }

    /// <summary>occurrences BIGINT NOT NULL</summary>
    public long occurrences { get; set; } = 1;

    /// <summary>firmness VARCHAR(255) NOT NULL</summary>
    public string firmness { get; set; } = "HARD";
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Row of [{{schema}}].alert_definition.
/// </summary>
public class AlertDefinitionEntity
{
    /// <summary>definition_id BIGINT NOT NULL (primary key)</summary>
    public long definitionId { get; set; }

    /// <summary>alert_source TEXT NOT NULL</summary>
    public string source { get; set; } = string.Empty;

    /// <summary>cluster_id BIGINT NOT NULL</summary>
    public long clusterId { get; set; }

    /// <summary>component_name VARCHAR(255) NULL</summary>
    public string? componentName { get; set; }

    /// <summary>definition_name VARCHAR(255) NOT NULL</summary>
    public string definitionName { get; set; } = string.Empty;

    /// <summary>label VARCHAR(255) NULL</summary>
    public string? label { get; set; }

    /// <summary>help_url VARCHAR(512) NULL</summary>
    public string? helpURL { get; set; }

    /// <summary>description TEXT NULL</summary>
    public string? description { get; set; }

    /// <summary>scope VARCHAR(255) NOT NULL</summary>
    public string scope { get; set; } = string.Empty;

    /// <summary>enabled SMALLINT NOT NULL</summary>
    public short enabled { get; set; } = 1;

    /// <summary>hash VARCHAR(64) NOT NULL</summary>
    public string hash { get; set; } = string.Empty;

    /// <summary>schedule_interval INTEGER NOT NULL</summary>
    public int scheduleInterval { get; set; }

    /// <summary>service_name VARCHAR(255) NOT NULL</summary>
    public string serviceName { get; set; } = string.Empty;

    /// <summary>source_type VARCHAR(255) NOT NULL</summary>
    public string sourceType { get; set; } = string.Empty;

    /// <summary>ignore_host SMALLINT NOT NULL</summary>
    public short ignoreHost { get; set; } = 0;

    /// <summary>repeat_tolerance INTEGER NOT NULL</summary>
    public int repeatTolerance { get; set; } = 1;

    /// <summary>repeat_tolerance_enabled SMALLINT NOT NULL</summary>
    public short repeatToleranceEnabled { get; set; } = 0;
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Row of [{{schema}}].alert_group.
/// </summary>
public class AlertGroupEntity
{
    /// <summary>group_id BIGINT NOT NULL (primary key)</summary>
    public long groupId { get; set; }

    /// <summary>cluster_id BIGINT NOT NULL</summary>
    public long clusterId { get; set; }

    /// <summary>group_name VARCHAR(255) NOT NULL</summary>
    public string groupName { get; set; } = string.Empty;

    /// <summary>is_default SMALLINT NOT NULL</summary>
    public short isDefault { get; set; } = 0;

    /// <summary>service_name VARCHAR(255) NULL</summary>
    public string? serviceName { get; set; }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Row of [{{schema}}].alert_history.
/// </summary>
public class AlertHistoryEntity
{
    /// <summary>alert_id BIGINT NOT NULL (primary key)</summary>
    public long alertId { get; set; }

    /// <summary>alert_instance VARCHAR(255) NULL</summary>
    public string? alertInstance { get; set; }

    /// <summary>alert_label VARCHAR(1024) NULL</summary>
    public string? alertLabel { get; set; }

    /// <summary>alert_state VARCHAR(255) NOT NULL</summary>
    public string alertState { get; set; } = string.Empty;

    /// <summary>alert_text TEXT NULL</summary>
    public string? alertText { get; set; }

    /// <summary>alert_timestamp BIGINT NOT NULL</summary>
    public long alertTimestamp { get; set; }

    /// <summary>cluster_id BIGINT NOT NULL</summary>
    public long clusterId { get; set; }

    /// <summary>component_name VARCHAR(255) NULL</summary>
    public string? componentName { get; set; }

    /// <summary>host_name VARCHAR(255) NULL</summary>
    public string? hostName { get; set; }

    /// <summary>service_name VARCHAR(255) NOT NULL</summary>
    public string serviceName { get; set; } = string.Empty;

    /// <summary>alert_definition_id BIGINT NOT NULL</summary>
    public long alertDefinitionId { get; set; }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Row of [{{schema}}].alert_notice.
/// </summary>
public class AlertNoticeEntity
{
    /// <summary>notification_id BIGINT NOT NULL (primary key)</summary>
    public long notificationId { get; set; }

    /// <summary>notify_state VARCHAR(255) NOT NULL</summary>
    public string notifyState { get; set; } = string.Empty;

    /// <summary>uuid VARCHAR(64) NOT NULL</summary>
    public string uuid { get; set; } = string.Empty;

    /// <summary>history_id BIGINT NOT NULL</summary>
    public long historyId { get; set; }
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Row of [{{schema}}].alert_target.
/// </summary>
public class AlertTargetEntity
{
    /// <summary>target_id BIGINT NOT NULL (primary key)</summary>
    public long targetId { get; set; }

    /// <summary>description VARCHAR(1024) NULL</summary>
    public string? description { get; set; }

    /// <summary>notification_type VARCHAR(64) NOT NULL</summary>
    public string notificationType { get; set; } = string.Empty;

    /// <summary>properties TEXT NULL</summary>
    public string? properties { get; set; }

    /// <summary>target_name VARCHAR(255) NOT NULL</summary>
    public string targetName { get; set; } = string.Empty;

    /// <summary>is_global SMALLINT NOT NULL</summary>
    public short isGlobal { get; set; } = 0;

    /// <summary>is_enabled SMALLINT NOT NULL</summary>
    public short isEnabled { get; set; } = 1;
}
```

FILE: AlertCurrentEntity.findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAll
{
    public static List<AlertCurrentEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT a.alert_id AS [alertId], a.history_id AS [historyId], a.definition_id AS [definitionId],
                   a.latest_timestamp AS [latestTimestamp], a.maintenance_state AS [maintenanceState],
                   a.original_timestamp AS [originalTimestamp], a.latest_text AS [latestText],
                   a.occurrences AS [occurrences], a.firmness AS [firmness]
            FROM [{{schema}}].alert_current a
            """;
        return connection.Query<AlertCurrentEntity>(sql).AsList();
    }
}
```

FILE: AlertCurrentEntity.findByCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByCluster
{
    public static List<AlertCurrentEntity> findByCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT a.alert_id AS [alertId], a.history_id AS [historyId], a.definition_id AS [definitionId],
                   a.latest_timestamp AS [latestTimestamp], a.maintenance_state AS [maintenanceState],
                   a.original_timestamp AS [originalTimestamp], a.latest_text AS [latestText],
                   a.occurrences AS [occurrences], a.firmness AS [firmness]
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
            WHERE h.cluster_id = @clusterId
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId }).AsList();
    }
}
```

FILE: AlertCurrentEntity.findByDefinitionId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionId
{
    public static List<AlertCurrentEntity> findByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT a.alert_id AS [alertId], a.history_id AS [historyId], a.definition_id AS [definitionId],
                   a.latest_timestamp AS [latestTimestamp], a.maintenance_state AS [maintenanceState],
                   a.original_timestamp AS [originalTimestamp], a.latest_text AS [latestText],
                   a.occurrences AS [occurrences], a.firmness AS [firmness]
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = a.definition_id
            WHERE d.definition_id = @definitionId
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { definitionId }).AsList();
    }
}
```

FILE: AlertCurrentEntity.findByService.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByService
{
    public static List<AlertCurrentEntity> findByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string sql = """
            SELECT a.alert_id AS [alertId], a.history_id AS [historyId], a.definition_id AS [definitionId],
                   a.latest_timestamp AS [latestTimestamp], a.maintenance_state AS [maintenanceState],
                   a.original_timestamp AS [originalTimestamp], a.latest_text AS [latestText],
                   a.occurrences AS [occurrences], a.firmness AS [firmness]
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
            INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = h.alert_definition_id
            WHERE h.cluster_id = @clusterId
              AND h.service_name = @serviceName
              AND d.scope IN @inlist
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, serviceName, inlist }).AsList();
    }
}
```

FILE: AlertCurrentEntity.findByHostAndName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndName
{
    public static List<AlertCurrentEntity> findByHostAndName(IDbConnection connection, long clusterId, string definitionName, string hostName)
    {
        const string sql = """
            SELECT a.alert_id AS [alertId], a.history_id AS [historyId], a.definition_id AS [definitionId],
                   a.latest_timestamp AS [latestTimestamp], a.maintenance_state AS [maintenanceState],
                   a.original_timestamp AS [originalTimestamp], a.latest_text AS [latestText],
                   a.occurrences AS [occurrences], a.firmness AS [firmness]
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
            INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = h.alert_definition_id
            WHERE h.cluster_id = @clusterId
              AND d.definition_name = @definitionName
              AND h.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName, hostName }).AsList();
    }
}
```

FILE: AlertCurrentEntity.findByNameAndNoHost.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHost
{
    public static List<AlertCurrentEntity> findByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        const string sql = """
            SELECT a.alert_id AS [alertId], a.history_id AS [historyId], a.definition_id AS [definitionId],
                   a.latest_timestamp AS [latestTimestamp], a.maintenance_state AS [maintenanceState],
                   a.original_timestamp AS [originalTimestamp], a.latest_text AS [latestText],
                   a.occurrences AS [occurrences], a.firmness AS [firmness]
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
            INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = h.alert_definition_id
            WHERE h.cluster_id = @clusterId
              AND d.definition_name = @definitionName
              AND h.host_name IS NULL
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName }).AsList();
    }
}
```

FILE: AlertCurrentEntity.findByHostComponent.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponent
{
    public static List<AlertCurrentEntity> findByHostComponent(IDbConnection connection, string serviceName, string componentName, string hostName)
    {
        const string sql = """
            SELECT a.alert_id AS [alertId], a.history_id AS [historyId], a.definition_id AS [definitionId],
                   a.latest_timestamp AS [latestTimestamp], a.maintenance_state AS [maintenanceState],
                   a.original_timestamp AS [originalTimestamp], a.latest_text AS [latestText],
                   a.occurrences AS [occurrences], a.firmness AS [firmness]
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
            WHERE h.service_name = @serviceName
              AND h.component_name = @componentName
              AND h.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { serviceName, componentName, hostName }).AsList();
    }
}
```

FILE: AlertCurrentEntity.findByHost.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHost
{
    public static List<AlertCurrentEntity> findByHost(IDbConnection connection, string hostName)
    {
        const string sql = """
            SELECT a.alert_id AS [alertId], a.history_id AS [historyId], a.definition_id AS [definitionId],
                   a.latest_timestamp AS [latestTimestamp], a.maintenance_state AS [maintenanceState],
                   a.original_timestamp AS [originalTimestamp], a.latest_text AS [latestText],
                   a.occurrences AS [occurrences], a.firmness AS [firmness]
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
            WHERE h.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { hostName }).AsList();
    }
}
```

FILE: AlertCurrentEntity.findByServiceName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceName
{
    public static List<AlertCurrentEntity> findByServiceName(IDbConnection connection, string serviceName)
    {
        const string sql = """
            SELECT a.alert_id AS [alertId], a.history_id AS [historyId], a.definition_id AS [definitionId],
                   a.latest_timestamp AS [latestTimestamp], a.maintenance_state AS [maintenanceState],
                   a.original_timestamp AS [originalTimestamp], a.latest_text AS [latestText],
                   a.occurrences AS [occurrences], a.firmness AS [firmness]
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
            WHERE h.service_name = @serviceName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { serviceName }).AsList();
    }
}
```

FILE: AlertCurrentEntity.findDisabled.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabled
{
    public static List<AlertCurrentEntity> findDisabled(IDbConnection connection)
    {
        const string sql = """
            SELECT a.alert_id AS [alertId], a.history_id AS [historyId], a.definition_id AS [definitionId],
                   a.latest_timestamp AS [latestTimestamp], a.maintenance_state AS [maintenanceState],
                   a.original_timestamp AS [originalTimestamp], a.latest_text AS [latestText],
                   a.occurrences AS [occurrences], a.firmness AS [firmness]
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = a.definition_id
            WHERE d.enabled = 0
            """;
        return connection.Query<AlertCurrentEntity>(sql).AsList();
    }
}
```

FILE: AlertDefinitionEntity.findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAll
{
    public static List<AlertDefinitionEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ad.definition_id AS [definitionId], ad.alert_source AS [source], ad.cluster_id AS [clusterId],
                   ad.component_name AS [componentName], ad.definition_name AS [definitionName], ad.label AS [label],
                   ad.help_url AS [helpURL], ad.description AS [description], ad.scope AS [scope],
                   ad.enabled AS [enabled], ad.hash AS [hash], ad.schedule_interval AS [scheduleInterval],
                   ad.service_name AS [serviceName], ad.source_type AS [sourceType], ad.ignore_host AS [ignoreHost],
                   ad.repeat_tolerance AS [repeatTolerance], ad.repeat_tolerance_enabled AS [repeatToleranceEnabled]
            FROM [{{schema}}].alert_definition ad
            """;
        return connection.Query<AlertDefinitionEntity>(sql).AsList();
    }
}
```

FILE: AlertDefinitionEntity.findAllInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInCluster
{
    public static List<AlertDefinitionEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS [definitionId], ad.alert_source AS [source], ad.cluster_id AS [clusterId],
                   ad.component_name AS [componentName], ad.definition_name AS [definitionName], ad.label AS [label],
                   ad.help_url AS [helpURL], ad.description AS [description], ad.scope AS [scope],
                   ad.enabled AS [enabled], ad.hash AS [hash], ad.schedule_interval AS [scheduleInterval],
                   ad.service_name AS [serviceName], ad.source_type AS [sourceType], ad.ignore_host AS [ignoreHost],
                   ad.repeat_tolerance AS [repeatTolerance], ad.repeat_tolerance_enabled AS [repeatToleranceEnabled]
            FROM [{{schema}}].alert_definition ad
            WHERE ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).AsList();
    }
}
```

FILE: AlertDefinitionEntity.findAllEnabledInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInCluster
{
    public static List<AlertDefinitionEntity> findAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS [definitionId], ad.alert_source AS [source], ad.cluster_id AS [clusterId],
                   ad.component_name AS [componentName], ad.definition_name AS [definitionName], ad.label AS [label],
                   ad.help_url AS [helpURL], ad.description AS [description], ad.scope AS [scope],
                   ad.enabled AS [enabled], ad.hash AS [hash], ad.schedule_interval AS [scheduleInterval],
                   ad.service_name AS [serviceName], ad.source_type AS [sourceType], ad.ignore_host AS [ignoreHost],
                   ad.repeat_tolerance AS [repeatTolerance], ad.repeat_tolerance_enabled AS [repeatToleranceEnabled]
            FROM [{{schema}}].alert_definition ad
            WHERE ad.cluster_id = @clusterId
              AND ad.enabled = 1
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).AsList();
    }
}
```

FILE: AlertDefinitionEntity.findByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByName
{
    public static List<AlertDefinitionEntity> findByName(IDbConnection connection, string definitionName, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS [definitionId], ad.alert_source AS [source], ad.cluster_id AS [clusterId],
                   ad.component_name AS [componentName], ad.definition_name AS [definitionName], ad.label AS [label],
                   ad.help_url AS [helpURL], ad.description AS [description], ad.scope AS [scope],
                   ad.enabled AS [enabled], ad.hash AS [hash], ad.schedule_interval AS [scheduleInterval],
                   ad.service_name AS [serviceName], ad.source_type AS [sourceType], ad.ignore_host AS [ignoreHost],
                   ad.repeat_tolerance AS [repeatTolerance], ad.repeat_tolerance_enabled AS [repeatToleranceEnabled]
            FROM [{{schema}}].alert_definition ad
            WHERE ad.definition_name = @definitionName
              AND ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { definitionName, clusterId }).AsList();
    }
}
```

FILE: AlertDefinitionEntity.findByService.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByService
{
    public static List<AlertDefinitionEntity> findByService(IDbConnection connection, string serviceName, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS [definitionId], ad.alert_source AS [source], ad.cluster_id AS [clusterId],
                   ad.component_name AS [componentName], ad.definition_name AS [definitionName], ad.label AS [label],
                   ad.help_url AS [helpURL], ad.description AS [description], ad.scope AS [scope],
                   ad.enabled AS [enabled], ad.hash AS [hash], ad.schedule_interval AS [scheduleInterval],
                   ad.service_name AS [serviceName], ad.source_type AS [sourceType], ad.ignore_host AS [ignoreHost],
                   ad.repeat_tolerance AS [repeatTolerance], ad.repeat_tolerance_enabled AS [repeatToleranceEnabled]
            FROM [{{schema}}].alert_definition ad
            WHERE ad.service_name = @serviceName
              AND ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, clusterId }).AsList();
    }
}
```

FILE: AlertDefinitionEntity.findByServiceAndComponent.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponent
{
    public static List<AlertDefinitionEntity> findByServiceAndComponent(IDbConnection connection, string serviceName, string componentName, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS [definitionId], ad.alert_source AS [source], ad.cluster_id AS [clusterId],
                   ad.component_name AS [componentName], ad.definition_name AS [definitionName], ad.label AS [label],
                   ad.help_url AS [helpURL], ad.description AS [description], ad.scope AS [scope],
                   ad.enabled AS [enabled], ad.hash AS [hash], ad.schedule_interval AS [scheduleInterval],
                   ad.service_name AS [serviceName], ad.source_type AS [sourceType], ad.ignore_host AS [ignoreHost],
                   ad.repeat_tolerance AS [repeatTolerance], ad.repeat_tolerance_enabled AS [repeatToleranceEnabled]
            FROM [{{schema}}].alert_definition ad
            WHERE ad.service_name = @serviceName
              AND ad.component_name = @componentName
              AND ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, componentName, clusterId }).AsList();
    }
}
```

FILE: AlertDefinitionEntity.findByIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIds
{
    public static List<AlertDefinitionEntity> findByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        const string sql = """
            SELECT ad.definition_id AS [definitionId], ad.alert_source AS [source], ad.cluster_id AS [clusterId],
                   ad.component_name AS [componentName], ad.definition_name AS [definitionName], ad.label AS [label],
                   ad.help_url AS [helpURL], ad.description AS [description], ad.scope AS [scope],
                   ad.enabled AS [enabled], ad.hash AS [hash], ad.schedule_interval AS [scheduleInterval],
                   ad.service_name AS [serviceName], ad.source_type AS [sourceType], ad.ignore_host AS [ignoreHost],
                   ad.repeat_tolerance AS [repeatTolerance], ad.repeat_tolerance_enabled AS [repeatToleranceEnabled]
            FROM [{{schema}}].alert_definition ad
            WHERE ad.definition_id IN @definitionIds
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { definitionIds }).AsList();
    }
}
```

FILE: AlertDefinitionEntity.findBySourceType.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceType
{
    public static List<AlertDefinitionEntity> findBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        const string sql = """
            SELECT ad.definition_id AS [definitionId], ad.alert_source AS [source], ad.cluster_id AS [clusterId],
                   ad.component_name AS [componentName], ad.definition_name AS [definitionName], ad.label AS [label],
                   ad.help_url AS [helpURL], ad.description AS [description], ad.scope AS [scope],
                   ad.enabled AS [enabled], ad.hash AS [hash], ad.schedule_interval AS [scheduleInterval],
                   ad.service_name AS [serviceName], ad.source_type AS [sourceType], ad.ignore_host AS [ignoreHost],
                   ad.repeat_tolerance AS [repeatTolerance], ad.repeat_tolerance_enabled AS [repeatToleranceEnabled]
            FROM [{{schema}}].alert_definition ad
            WHERE ad.cluster_id = @clusterId
              AND ad.source_type = @sourceType
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId, sourceType }).AsList();
    }
}
```

FILE: AlertGroupEntity.findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAll
{
    public static List<AlertGroupEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT g.group_id AS [groupId], g.cluster_id AS [clusterId], g.group_name AS [groupName],
                   g.is_default AS [isDefault], g.service_name AS [serviceName]
            FROM [{{schema}}].alert_group g
            """;
        return connection.Query<AlertGroupEntity>(sql).AsList();
    }
}
```

FILE: AlertGroupEntity.findAllInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInCluster
{
    public static List<AlertGroupEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT g.group_id AS [groupId], g.cluster_id AS [clusterId], g.group_name AS [groupName],
                   g.is_default AS [isDefault], g.service_name AS [serviceName]
            FROM [{{schema}}].alert_group g
            WHERE g.cluster_id = @clusterId
            """;
        return connection.Query<AlertGroupEntity>(sql, new { clusterId }).AsList();
    }
}
```

FILE: AlertGroupEntity.findByNameInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInCluster
{
    public static List<AlertGroupEntity> findByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        const string sql = """
            SELECT g.group_id AS [groupId], g.cluster_id AS [clusterId], g.group_name AS [groupName],
                   g.is_default AS [isDefault], g.service_name AS [serviceName]
            FROM [{{schema}}].alert_group g
            WHERE g.group_name = @groupName
              AND g.cluster_id = @clusterId
            """;
        return connection.Query<AlertGroupEntity>(sql, new { groupName, clusterId }).AsList();
    }
}
```

FILE: AlertGroupEntity.findServiceDefaultGroup.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroup
{
    public static List<AlertGroupEntity> findServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
    {
        const string sql = """
            SELECT g.group_id AS [groupId], g.cluster_id AS [clusterId], g.group_name AS [groupName],
                   g.is_default AS [isDefault], g.service_name AS [serviceName]
            FROM [{{schema}}].alert_group g
            WHERE g.cluster_id = @clusterId
              AND g.service_name = @serviceName
              AND g.is_default = 1
            """;
        return connection.Query<AlertGroupEntity>(sql, new { clusterId, serviceName }).AsList();
    }
}
```

FILE: AlertGroupEntity.findByIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIds
{
    public static List<AlertGroupEntity> findByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        const string sql = """
            SELECT g.group_id AS [groupId], g.cluster_id AS [clusterId], g.group_name AS [groupName],
                   g.is_default AS [isDefault], g.service_name AS [serviceName]
            FROM [{{schema}}].alert_group g
            WHERE g.group_id IN @groupIds
            """;
        return connection.Query<AlertGroupEntity>(sql, new { groupIds }).AsList();
    }
}
```

FILE: AlertHistoryEntity.findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAll
{
    public static List<AlertHistoryEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT h.alert_id AS [alertId], h.alert_instance AS [alertInstance], h.alert_label AS [alertLabel],
                   h.alert_state AS [alertState], h.alert_text AS [alertText], h.alert_timestamp AS [alertTimestamp],
                   h.cluster_id AS [clusterId], h.component_name AS [componentName], h.host_name AS [hostName],
                   h.service_name AS [serviceName], h.alert_definition_id AS [alertDefinitionId]
            FROM [{{schema}}].alert_history h
            """;
        return connection.Query<AlertHistoryEntity>(sql).AsList();
    }
}
```

FILE: AlertHistoryEntity.findAllInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInCluster
{
    public static List<AlertHistoryEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT h.alert_id AS [alertId], h.alert_instance AS [alertInstance], h.alert_label AS [alertLabel],
                   h.alert_state AS [alertState], h.alert_text AS [alertText], h.alert_timestamp AS [alertTimestamp],
                   h.cluster_id AS [clusterId], h.component_name AS [componentName], h.host_name AS [hostName],
                   h.service_name AS [serviceName], h.alert_definition_id AS [alertDefinitionId]
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId }).AsList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterWithState.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithState
{
    public static List<AlertHistoryEntity> findAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        const string sql = """
            SELECT h.alert_id AS [alertId], h.alert_instance AS [alertInstance], h.alert_label AS [alertLabel],
                   h.alert_state AS [alertState], h.alert_text AS [alertText], h.alert_timestamp AS [alertTimestamp],
                   h.cluster_id AS [clusterId], h.component_name AS [componentName], h.host_name AS [hostName],
                   h.service_name AS [serviceName], h.alert_definition_id AS [alertDefinitionId]
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId
              AND h.alert_state IN @alertStates
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, alertStates }).AsList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDates
{
    public static List<AlertHistoryEntity> findAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        const string sql = """
            SELECT h.alert_id AS [alertId], h.alert_instance AS [alertInstance], h.alert_label AS [alertLabel],
                   h.alert_state AS [alertState], h.alert_text AS [alertText], h.alert_timestamp AS [alertTimestamp],
                   h.cluster_id AS [clusterId], h.component_name AS [componentName], h.host_name AS [hostName],
                   h.service_name AS [serviceName], h.alert_definition_id AS [alertDefinitionId]
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId
              AND h.alert_timestamp BETWEEN @startDate AND @endDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, startDate, endDate }).AsList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDate
{
    public static List<AlertHistoryEntity> findAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = """
            SELECT h.alert_id AS [alertId], h.alert_instance AS [alertInstance], h.alert_label AS [alertLabel],
                   h.alert_state AS [alertState], h.alert_text AS [alertText], h.alert_timestamp AS [alertTimestamp],
                   h.cluster_id AS [clusterId], h.component_name AS [componentName], h.host_name AS [hostName],
                   h.service_name AS [serviceName], h.alert_definition_id AS [alertDefinitionId]
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId
              AND h.alert_timestamp <= @beforeDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, beforeDate }).AsList();
    }
}
```

FILE: AlertHistoryEntity.findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDate
{
    public static List<dynamic> findAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = """
            SELECT h.alert_id AS [alertId]
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId
              AND h.alert_timestamp <= @beforeDate
            """;
        return connection.Query(sql, new { clusterId, beforeDate }).AsList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDate
{
    public static List<AlertHistoryEntity> findAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        const string sql = """
            SELECT h.alert_id AS [alertId], h.alert_instance AS [alertInstance], h.alert_label AS [alertLabel],
                   h.alert_state AS [alertState], h.alert_text AS [alertText], h.alert_timestamp AS [alertTimestamp],
                   h.cluster_id AS [clusterId], h.component_name AS [componentName], h.host_name AS [hostName],
                   h.service_name AS [serviceName], h.alert_definition_id AS [alertDefinitionId]
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId
              AND h.alert_timestamp >= @afterDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, afterDate }).AsList();
    }
}
```

FILE: AlertHistoryEntity.findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionId
{
    public static List<dynamic> findHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT h.alert_id AS [alertId]
            FROM [{{schema}}].alert_history h
            WHERE h.alert_definition_id = @definitionId
            ORDER BY h.alert_id
            """;
        return connection.Query(sql, new { definitionId }).AsList();
    }
}
```

FILE: AlertNoticeEntity.findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAll
{
    public static List<AlertNoticeEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT n.notification_id AS [notificationId], n.notify_state AS [notifyState],
                   n.uuid AS [uuid], n.history_id AS [historyId]
            FROM [{{schema}}].alert_notice n
            """;
        return connection.Query<AlertNoticeEntity>(sql).AsList();
    }
}
```

FILE: AlertNoticeEntity.findByState.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByState
{
    public static List<AlertNoticeEntity> findByState(IDbConnection connection, string notifyState)
    {
        const string sql = """
            SELECT n.notification_id AS [notificationId], n.notify_state AS [notifyState],
                   n.uuid AS [uuid], n.history_id AS [historyId]
            FROM [{{schema}}].alert_notice n
            WHERE n.notify_state = @notifyState
            ORDER BY n.notification_id
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { notifyState }).AsList();
    }
}
```

FILE: AlertNoticeEntity.findByUuid.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuid
{
    public static List<AlertNoticeEntity> findByUuid(IDbConnection connection, string uuid)
    {
        const string sql = """
            SELECT n.notification_id AS [notificationId], n.notify_state AS [notifyState],
                   n.uuid AS [uuid], n.history_id AS [historyId]
            FROM [{{schema}}].alert_notice n
            WHERE n.uuid = @uuid
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { uuid }).AsList();
    }
}
```

FILE: AlertNoticeEntity.findByHistoryIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIds
{
    public static List<AlertNoticeEntity> findByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        const string sql = """
            SELECT n.notification_id AS [notificationId], n.notify_state AS [notifyState],
                   n.uuid AS [uuid], n.history_id AS [historyId]
            FROM [{{schema}}].alert_notice n
            WHERE n.history_id IN @historyIds
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { historyIds }).AsList();
    }
}
```

FILE: AlertTargetEntity.findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAll
{
    public static List<AlertTargetEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT t.target_id AS [targetId], t.description AS [description], t.notification_type AS [notificationType],
                   t.properties AS [properties], t.target_name AS [targetName], t.is_global AS [isGlobal],
                   t.is_enabled AS [isEnabled]
            FROM [{{schema}}].alert_target t
            """;
        return connection.Query<AlertTargetEntity>(sql).AsList();
    }
}
```

FILE: AlertTargetEntity.findAllGlobal.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobal
{
    public static List<AlertTargetEntity> findAllGlobal(IDbConnection connection)
    {
        const string sql = """
            SELECT t.target_id AS [targetId], t.description AS [description], t.notification_type AS [notificationType],
                   t.properties AS [properties], t.target_name AS [targetName], t.is_global AS [isGlobal],
                   t.is_enabled AS [isEnabled]
            FROM [{{schema}}].alert_target t
            WHERE t.is_global = 1
            """;
        return connection.Query<AlertTargetEntity>(sql).AsList();
    }
}
```

FILE: AlertTargetEntity.findByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByName
{
    public static List<AlertTargetEntity> findByName(IDbConnection connection, string targetName)
    {
        const string sql = """
            SELECT t.target_id AS [targetId], t.description AS [description], t.notification_type AS [notificationType],
                   t.properties AS [properties], t.target_name AS [targetName], t.is_global AS [isGlobal],
                   t.is_enabled AS [isEnabled]
            FROM [{{schema}}].alert_target t
            WHERE t.target_name = @targetName
            """;
        return connection.Query<AlertTargetEntity>(sql, new { targetName }).AsList();
    }
}
```

FILE: AlertTargetEntity.findByIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIds
{
    public static List<AlertTargetEntity> findByIds(IDbConnection connection, IEnumerable<long> targetIds)
    {
        const string sql = """
            SELECT t.target_id AS [targetId], t.description AS [description], t.notification_type AS [notificationType],
                   t.properties AS [properties], t.target_name AS [targetName], t.is_global AS [isGlobal],
                   t.is_enabled AS [isEnabled]
            FROM [{{schema}}].alert_target t
            WHERE t.target_id IN @targetIds
            """;
        return connection.Query<AlertTargetEntity>(sql, new { targetIds }).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a 'userEmail' context (the user's email address) and an environment description (working directory, platform, date). Neither was used for the translation; the address is not repeated here."
  ],
  "assumptions": [
    "The namespace is the Java package of the input, written as a C# file-scoped namespace: org.apache.ambari.server.orm.entities.",
    "Property names keep the exact spelling of the Java fields (camelCase, e.g. alertId, helpURL, isDefault). Dapper matches columns to properties case-insensitively, and every SELECT aliases each column to its property name, so no global Dapper setting (MatchNamesWithUnderscores, custom type maps) is needed.",
    "Property types follow the database columns: BIGINT -> long, INTEGER -> int, SMALLINT -> short (enabled, ignore_host, repeat_tolerance_enabled, is_default, is_global, is_enabled), VARCHAR/TEXT -> string. Columns that allow NULL use string?; NOT NULL strings get an initializer so the nullable build has no CS8618 warnings. Java field defaults (maintenanceState 'OFF', firmness 'HARD', occurrences 1, enabled 1, repeatTolerance 1, isEnabled 1) are kept as initializers.",
    "Associations and collections (alertHistory, alertDefinition, alertGroups, alertDefinitions, alertTargets, alertNotices, alertTarget) are not mapped, because Dapper has no relationship mapping. Each query returns only the columns of its own entity's table, which are the rows the JPQL query returns. The column alert_notice.target_id is read only through the alertTarget association in the input, so AlertNoticeEntity has no property for it.",
    "Paths through to-one associations (alert.alertHistory.x, alert.alertHistory.alertDefinition.x, alert.alertDefinition.x) are written as INNER JOINs on the foreign-key columns, as EclipseLink does for implicit joins. Because every one of these foreign keys is NOT NULL and points at a unique key, the joins add or remove no rows.",
    "Collection-valued IN parameters (inlist, definitionIds, groupIds, alertStates, historyIds, targetIds) are IEnumerable<string> or IEnumerable<long> and use Dapper's list expansion ('IN @param'). Like EclipseLink with a bound list, a very large list can hit SQL Server's limit of 2100 parameters.",
    "Enum-valued parameters (scope values, sourceType, alertState values, notifyState) are passed as strings holding the enum constant name, matching the input's String rewrite of those columns.",
    "String parameters are sent as Dapper's default nvarchar. This matches the SQL Server JDBC driver's default (sendStringParametersAsUnicode=true) and returns the same rows.",
    "The two scalar projection queries (findAllIdsInClusterBeforeDate, findHistoryIdsByDefinitionId) return List<dynamic> with one column aliased alertId. Only findHistoryIdsByDefinitionId and AlertNoticeEntity.findByState carry an ORDER BY, as in the source; the other queries leave row order unspecified, as JPQL does.",
    "The eclipselink.query-results-cache hints on AlertDefinitionEntity.findByName are dropped; they do not change which rows are returned.",
    "Each query is one file named '<Entity>.<query>.cs' holding a static class '<Entity>_<query>' (the entity prefix keeps the several 'findAll' and 'findByIds' classes unique in one namespace) with a method named after the query (e.g. findAll), taking the connection and then the query's parameters under their JPQL names.",
    "Table generators (ambari_sequences) are not translated: the translation only reads, so no IDs are generated. The queries that the excerpt itself leaves out (bulk deletes, findByServiceMaster, findByAssociatedDefinition) and the alert_target_states element collection are not translated."
  ]
}
```