FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity
{
    public long AlertId { get; set; }

    public long HistoryId { get; set; }

    public long DefinitionId { get; set; }

    public long LatestTimestamp { get; set; }

    public string MaintenanceState { get; set; } = "OFF";

    public long OriginalTimestamp { get; set; }

    public string? LatestText { get; set; }

    public long Occurrences { get; set; } = 1;

    public string Firmness { get; set; } = "HARD";
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertDefinitionEntity
{
    public long DefinitionId { get; set; }

    public string Source { get; set; } = string.Empty;

    public long ClusterId { get; set; }

    public string? ComponentName { get; set; }

    public string DefinitionName { get; set; } = string.Empty;

    public string? Label { get; set; }

    public string? HelpURL { get; set; }

    public string? Description { get; set; }

    public string Scope { get; set; } = string.Empty;

    public short Enabled { get; set; } = 1;

    public string Hash { get; set; } = string.Empty;

    public int ScheduleInterval { get; set; }

    public string ServiceName { get; set; } = string.Empty;

    public string SourceType { get; set; } = string.Empty;

    public short IgnoreHost { get; set; } = 0;

    public int RepeatTolerance { get; set; } = 1;

    public short RepeatToleranceEnabled { get; set; } = 0;
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertGroupEntity
{
    public long GroupId { get; set; }

    public long ClusterId { get; set; }

    public string GroupName { get; set; } = string.Empty;

    public short IsDefault { get; set; } = 0;

    public string? ServiceName { get; set; }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertHistoryEntity
{
    public long AlertId { get; set; }

    public string? AlertInstance { get; set; }

    public string? AlertLabel { get; set; }

    public string AlertState { get; set; } = string.Empty;

    public string? AlertText { get; set; }

    public long AlertTimestamp { get; set; }

    public long ClusterId { get; set; }

    public string? ComponentName { get; set; }

    public string? HostName { get; set; }

    public string ServiceName { get; set; } = string.Empty;

    public long AlertDefinitionId { get; set; }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertNoticeEntity
{
    public long NotificationId { get; set; }

    public string NotifyState { get; set; } = string.Empty;

    public string Uuid { get; set; } = string.Empty;

    public long HistoryId { get; set; }

    public long TargetId { get; set; }
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertTargetEntity
{
    public long TargetId { get; set; }

    public string? Description { get; set; }

    public string NotificationType { get; set; } = string.Empty;

    public string? Properties { get; set; }

    public string TargetName { get; set; } = string.Empty;

    public short IsGlobal { get; set; } = 0;

    public short IsEnabled { get; set; } = 1;
}
```

FILE: AlertCurrentEntity_findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAll
{
    public static List<AlertCurrentEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
                   c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current c
            """;
        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByCluster
{
    public static List<AlertCurrentEntity> findByCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
                   c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_history h ON h.alert_id = c.history_id
            WHERE h.cluster_id = @clusterId
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByDefinitionId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionId
{
    public static List<AlertCurrentEntity> findByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
                   c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = c.definition_id
            WHERE d.definition_id = @definitionId
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByService.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByService
{
    public static List<AlertCurrentEntity> findByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
                   c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_history h ON h.alert_id = c.history_id
            INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = h.alert_definition_id
            WHERE h.cluster_id = @clusterId
              AND h.service_name = @serviceName
              AND d.scope IN @inlist
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, serviceName, inlist }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByHostAndName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndName
{
    public static List<AlertCurrentEntity> findByHostAndName(IDbConnection connection, long clusterId, string definitionName, string hostName)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
                   c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_history h ON h.alert_id = c.history_id
            INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = h.alert_definition_id
            WHERE h.cluster_id = @clusterId
              AND d.definition_name = @definitionName
              AND h.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHost
{
    public static List<AlertCurrentEntity> findByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
                   c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_history h ON h.alert_id = c.history_id
            INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = h.alert_definition_id
            WHERE h.cluster_id = @clusterId
              AND d.definition_name = @definitionName
              AND h.host_name IS NULL
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByHostComponent.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponent
{
    public static List<AlertCurrentEntity> findByHostComponent(IDbConnection connection, string serviceName, string componentName, string hostName)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
                   c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_history h ON h.alert_id = c.history_id
            WHERE h.service_name = @serviceName
              AND h.component_name = @componentName
              AND h.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { serviceName, componentName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByHost.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHost
{
    public static List<AlertCurrentEntity> findByHost(IDbConnection connection, string hostName)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
                   c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_history h ON h.alert_id = c.history_id
            WHERE h.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByServiceName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceName
{
    public static List<AlertCurrentEntity> findByServiceName(IDbConnection connection, string serviceName)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
                   c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_history h ON h.alert_id = c.history_id
            WHERE h.service_name = @serviceName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { serviceName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findDisabled.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabled
{
    public static List<AlertCurrentEntity> findDisabled(IDbConnection connection)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
                   c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
                   c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
                   c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current c
            INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = c.definition_id
            WHERE d.enabled = 0
            """;
        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAll
{
    public static List<AlertDefinitionEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            """;
        return connection.Query<AlertDefinitionEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findAllInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInCluster
{
    public static List<AlertDefinitionEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInCluster
{
    public static List<AlertDefinitionEntity> findAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.cluster_id = @clusterId
              AND ad.enabled = 1
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByName
{
    public static List<AlertDefinitionEntity> findByName(IDbConnection connection, string definitionName, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.definition_name = @definitionName
              AND ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { definitionName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByService.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByService
{
    public static List<AlertDefinitionEntity> findByService(IDbConnection connection, string serviceName, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.service_name = @serviceName
              AND ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponent
{
    public static List<AlertDefinitionEntity> findByServiceAndComponent(IDbConnection connection, string serviceName, string componentName, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.service_name = @serviceName
              AND ad.component_name = @componentName
              AND ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, componentName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIds
{
    public static List<AlertDefinitionEntity> findByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.definition_id IN @definitionIds
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { definitionIds }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findBySourceType.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceType
{
    public static List<AlertDefinitionEntity> findBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.cluster_id = @clusterId
              AND ad.source_type = @sourceType
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId, sourceType }).ToList();
    }
}
```

FILE: AlertGroupEntity_findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAll
{
    public static List<AlertGroupEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName,
                   g.is_default AS IsDefault, g.service_name AS ServiceName
            FROM [{{schema}}].alert_group g
            """;
        return connection.Query<AlertGroupEntity>(sql).ToList();
    }
}
```

FILE: AlertGroupEntity_findAllInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInCluster
{
    public static List<AlertGroupEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName,
                   g.is_default AS IsDefault, g.service_name AS ServiceName
            FROM [{{schema}}].alert_group g
            WHERE g.cluster_id = @clusterId
            """;
        return connection.Query<AlertGroupEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntity_findByNameInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInCluster
{
    public static List<AlertGroupEntity> findByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        const string sql = """
            SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName,
                   g.is_default AS IsDefault, g.service_name AS ServiceName
            FROM [{{schema}}].alert_group g
            WHERE g.group_name = @groupName
              AND g.cluster_id = @clusterId
            """;
        return connection.Query<AlertGroupEntity>(sql, new { groupName, clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroup
{
    public static List<AlertGroupEntity> findServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
    {
        const string sql = """
            SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName,
                   g.is_default AS IsDefault, g.service_name AS ServiceName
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
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIds
{
    public static List<AlertGroupEntity> findByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        const string sql = """
            SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName,
                   g.is_default AS IsDefault, g.service_name AS ServiceName
            FROM [{{schema}}].alert_group g
            WHERE g.group_id IN @groupIds
            """;
        return connection.Query<AlertGroupEntity>(sql, new { groupIds }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAll
{
    public static List<AlertHistoryEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId, h.alert_instance AS AlertInstance, h.alert_label AS AlertLabel,
                   h.alert_state AS AlertState, h.alert_text AS AlertText, h.alert_timestamp AS AlertTimestamp,
                   h.cluster_id AS ClusterId, h.component_name AS ComponentName, h.host_name AS HostName,
                   h.service_name AS ServiceName, h.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history h
            """;
        return connection.Query<AlertHistoryEntity>(sql).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInCluster
{
    public static List<AlertHistoryEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId, h.alert_instance AS AlertInstance, h.alert_label AS AlertLabel,
                   h.alert_state AS AlertState, h.alert_text AS AlertText, h.alert_timestamp AS AlertTimestamp,
                   h.cluster_id AS ClusterId, h.component_name AS ComponentName, h.host_name AS HostName,
                   h.service_name AS ServiceName, h.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithState
{
    public static List<AlertHistoryEntity> findAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId, h.alert_instance AS AlertInstance, h.alert_label AS AlertLabel,
                   h.alert_state AS AlertState, h.alert_text AS AlertText, h.alert_timestamp AS AlertTimestamp,
                   h.cluster_id AS ClusterId, h.component_name AS ComponentName, h.host_name AS HostName,
                   h.service_name AS ServiceName, h.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId
              AND h.alert_state IN @alertStates
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, alertStates }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDates
{
    public static List<AlertHistoryEntity> findAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId, h.alert_instance AS AlertInstance, h.alert_label AS AlertLabel,
                   h.alert_state AS AlertState, h.alert_text AS AlertText, h.alert_timestamp AS AlertTimestamp,
                   h.cluster_id AS ClusterId, h.component_name AS ComponentName, h.host_name AS HostName,
                   h.service_name AS ServiceName, h.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId
              AND h.alert_timestamp BETWEEN @startDate AND @endDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, startDate, endDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDate
{
    public static List<AlertHistoryEntity> findAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId, h.alert_instance AS AlertInstance, h.alert_label AS AlertLabel,
                   h.alert_state AS AlertState, h.alert_text AS AlertText, h.alert_timestamp AS AlertTimestamp,
                   h.cluster_id AS ClusterId, h.component_name AS ComponentName, h.host_name AS HostName,
                   h.service_name AS ServiceName, h.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId
              AND h.alert_timestamp <= @beforeDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDate
{
    public static List<dynamic> findAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId
              AND h.alert_timestamp <= @beforeDate
            """;
        return connection.Query(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDate
{
    public static List<AlertHistoryEntity> findAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId, h.alert_instance AS AlertInstance, h.alert_label AS AlertLabel,
                   h.alert_state AS AlertState, h.alert_text AS AlertText, h.alert_timestamp AS AlertTimestamp,
                   h.cluster_id AS ClusterId, h.component_name AS ComponentName, h.host_name AS HostName,
                   h.service_name AS ServiceName, h.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId
              AND h.alert_timestamp >= @afterDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, afterDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionId
{
    public static List<dynamic> findHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId
            FROM [{{schema}}].alert_history h
            WHERE h.alert_definition_id = @definitionId
            ORDER BY h.alert_id
            """;
        return connection.Query(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertNoticeEntity_findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAll
{
    public static List<AlertNoticeEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT n.notification_id AS NotificationId, n.notify_state AS NotifyState, n.uuid AS Uuid,
                   n.history_id AS HistoryId, n.target_id AS TargetId
            FROM [{{schema}}].alert_notice n
            """;
        return connection.Query<AlertNoticeEntity>(sql).ToList();
    }
}
```

FILE: AlertNoticeEntity_findByState.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByState
{
    public static List<AlertNoticeEntity> findByState(IDbConnection connection, string notifyState)
    {
        const string sql = """
            SELECT n.notification_id AS NotificationId, n.notify_state AS NotifyState, n.uuid AS Uuid,
                   n.history_id AS HistoryId, n.target_id AS TargetId
            FROM [{{schema}}].alert_notice n
            WHERE n.notify_state = @notifyState
            ORDER BY n.notification_id
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { notifyState }).ToList();
    }
}
```

FILE: AlertNoticeEntity_findByUuid.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuid
{
    public static List<AlertNoticeEntity> findByUuid(IDbConnection connection, string uuid)
    {
        const string sql = """
            SELECT n.notification_id AS NotificationId, n.notify_state AS NotifyState, n.uuid AS Uuid,
                   n.history_id AS HistoryId, n.target_id AS TargetId
            FROM [{{schema}}].alert_notice n
            WHERE n.uuid = @uuid
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { uuid }).ToList();
    }
}
```

FILE: AlertNoticeEntity_findByHistoryIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIds
{
    public static List<AlertNoticeEntity> findByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        const string sql = """
            SELECT n.notification_id AS NotificationId, n.notify_state AS NotifyState, n.uuid AS Uuid,
                   n.history_id AS HistoryId, n.target_id AS TargetId
            FROM [{{schema}}].alert_notice n
            WHERE n.history_id IN @historyIds
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { historyIds }).ToList();
    }
}
```

FILE: AlertTargetEntity_findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAll
{
    public static List<AlertTargetEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT t.target_id AS TargetId, t.description AS Description, t.notification_type AS NotificationType,
                   t.properties AS Properties, t.target_name AS TargetName, t.is_global AS IsGlobal,
                   t.is_enabled AS IsEnabled
            FROM [{{schema}}].alert_target t
            """;
        return connection.Query<AlertTargetEntity>(sql).ToList();
    }
}
```

FILE: AlertTargetEntity_findAllGlobal.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobal
{
    public static List<AlertTargetEntity> findAllGlobal(IDbConnection connection)
    {
        const string sql = """
            SELECT t.target_id AS TargetId, t.description AS Description, t.notification_type AS NotificationType,
                   t.properties AS Properties, t.target_name AS TargetName, t.is_global AS IsGlobal,
                   t.is_enabled AS IsEnabled
            FROM [{{schema}}].alert_target t
            WHERE t.is_global = 1
            """;
        return connection.Query<AlertTargetEntity>(sql).ToList();
    }
}
```

FILE: AlertTargetEntity_findByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByName
{
    public static List<AlertTargetEntity> findByName(IDbConnection connection, string targetName)
    {
        const string sql = """
            SELECT t.target_id AS TargetId, t.description AS Description, t.notification_type AS NotificationType,
                   t.properties AS Properties, t.target_name AS TargetName, t.is_global AS IsGlobal,
                   t.is_enabled AS IsEnabled
            FROM [{{schema}}].alert_target t
            WHERE t.target_name = @targetName
            """;
        return connection.Query<AlertTargetEntity>(sql, new { targetName }).ToList();
    }
}
```

FILE: AlertTargetEntity_findByIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIds
{
    public static List<AlertTargetEntity> findByIds(IDbConnection connection, IEnumerable<long> targetIds)
    {
        const string sql = """
            SELECT t.target_id AS TargetId, t.description AS Description, t.notification_type AS NotificationType,
                   t.properties AS Properties, t.target_name AS TargetName, t.is_global AS IsGlobal,
                   t.is_enabled AS IsEnabled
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
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system-reminder containing the user's account email address (not reproduced here); it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, model name, date); it was ignored apart from naming the model in this report."
  ],
  "assumptions": [
    "The namespace is the Java package of the input, written as the file-scoped namespace org.apache.ambari.server.orm.entities.",
    "Property names are the Java field names with the first letter capitalized (C# convention, e.g. alertId -> AlertId, helpURL -> HelpURL, isDefault -> IsDefault); every SQL text aliases each column to its property name, so Dapper maps by name without relying on MatchNamesWithUnderscores.",
    "Property types follow the SQL column types: BIGINT -> long, INTEGER -> int, SMALLINT -> short (enabled, ignore_host, repeat_tolerance_enabled, is_default, is_global, is_enabled), VARCHAR/TEXT -> string; columns that allow NULL are string?, NOT NULL strings are non-nullable string initialized to string.Empty. The Java field defaults (maintenanceState \"OFF\", firmness \"HARD\", occurrences 1, enabled 1, ignoreHost 0, repeatTolerance 1, repeatToleranceEnabled 0, isDefault 0, isGlobal 0, isEnabled 1) are kept as initializers.",
    "Associations and collections (AlertCurrentEntity.alertHistory/alertDefinition, AlertHistoryEntity.alertDefinition, AlertNoticeEntity.alertHistory/alertTarget, AlertDefinitionEntity.alertGroups, AlertGroupEntity.alertDefinitions/alertTargets, AlertTargetEntity.alertGroups/alertNotices) are not mapped as object graphs, since Dapper has no relationship mapping; their join columns are read as scalar properties. The existing read-only id properties (historyId, definitionId, alertDefinitionId) cover them, and AlertNoticeEntity gets an added TargetId property for target_id, which the input maps only through the alertTarget association.",
    "Derived Java accessors (getEnabled/isHostIgnored/isDefault/isGlobal/isEnabled as booleans, equals/hashCode/toString, lifecycle callbacks) are not translated; the entities expose the raw column values.",
    "Each query is one file and one static class named <Entity>_<query> (the JPQL name with '.' replaced by '_', because a dot is not allowed in a C# identifier), whose method carries the part after the dot (e.g. AlertCurrentEntity_findAll.findAll); the file is named after the class.",
    "JPQL implicit path navigation over the single-valued, NOT NULL foreign keys is translated to INNER JOINs: alert.alertHistory -> alert_history ON alert_id = alert_current.history_id, alert.alertHistory.alertDefinition -> alert_definition ON definition_id = alert_history.alert_definition_id, alert.alertDefinition -> alert_definition ON definition_id = alert_current.definition_id. Because the foreign keys are NOT NULL and enforced, these joins neither drop nor duplicate rows.",
    "Collection-valued IN parameters (inlist, definitionIds, groupIds, alertStates, historyIds, targetIds) are IEnumerable<string>/IEnumerable<long> and use Dapper's list expansion (IN @param). For an empty list Dapper emits a predicate that matches no rows.",
    "Parameter types follow the compared columns: ids, cluster ids and timestamps are long, names and enum-backed states (scope, sourceType, alertStates, notifyState) are string holding the enum constant name, as in the excerpt's String rewrite. Strings are passed as plain strings (nvarchar), like the default JDBC binding; a null string parameter compared with '=' matches no row, as with the bound null in JPQL.",
    "The two scalar projections (AlertHistoryEntity.findAllIdsInClusterBeforeDate and findHistoryIdsByDefinitionId) return List<dynamic> whose rows have the single column AlertId, as the task asks for projections.",
    "Queries without ORDER BY in the JPQL get none in SQL, so row order is unspecified in both; findByState and findHistoryIdsByDefinitionId keep their ORDER BY.",
    "The EclipseLink query-result-cache hints on AlertDefinitionEntity.findByName affect only caching, not which rows are returned, so they are dropped.",
    "The @TableGenerator/ambari_sequences id generation applies only to inserts, and the excerpt translates only read queries, so it is not translated. Queries the excerpt left out (bulk deletes, findByServiceMaster, findByAssociatedDefinition) and the alert_target_states element collection are not translated."
  ]
}
```