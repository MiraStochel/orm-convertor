FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
namespace Shop;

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
namespace Shop;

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
    public short IgnoreHost { get; set; }
    public int RepeatTolerance { get; set; } = 1;
    public short RepeatToleranceEnabled { get; set; }
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class AlertGroupEntity
{
    public long GroupId { get; set; }
    public long ClusterId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public short IsDefault { get; set; }
    public string? ServiceName { get; set; }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
namespace Shop;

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
namespace Shop;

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
namespace Shop;

public class AlertTargetEntity
{
    public long TargetId { get; set; }
    public string? Description { get; set; }
    public string NotificationType { get; set; } = string.Empty;
    public string? Properties { get; set; }
    public string TargetName { get; set; } = string.Empty;
    public short IsGlobal { get; set; }
    public short IsEnabled { get; set; } = 1;
}
```

FILE: AlertCurrentEntityFindAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertCurrentEntityFindAll
{
    public static List<AlertCurrentEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
                   a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
                   a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
                   a.occurrences AS Occurrences, a.firmness AS Firmness
            FROM [{{schema}}].alert_current a
            """;
        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertCurrentEntityFindByCluster
{
    public static List<AlertCurrentEntity> findByCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
                   a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
                   a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
                   a.occurrences AS Occurrences, a.firmness AS Firmness
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_history h ON a.history_id = h.alert_id
            WHERE h.cluster_id = @clusterId
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByDefinitionId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertCurrentEntityFindByDefinitionId
{
    public static List<AlertCurrentEntity> findByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
                   a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
                   a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
                   a.occurrences AS Occurrences, a.firmness AS Firmness
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_definition d ON a.definition_id = d.definition_id
            WHERE d.definition_id = @definitionId
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByService.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertCurrentEntityFindByService
{
    public static List<AlertCurrentEntity> findByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string sql = """
            SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
                   a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
                   a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
                   a.occurrences AS Occurrences, a.firmness AS Firmness
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_history h ON a.history_id = h.alert_id
            INNER JOIN [{{schema}}].alert_definition d ON h.alert_definition_id = d.definition_id
            WHERE h.cluster_id = @clusterId
              AND h.service_name = @serviceName
              AND d.scope IN @inlist
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, serviceName, inlist }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHostAndName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertCurrentEntityFindByHostAndName
{
    public static List<AlertCurrentEntity> findByHostAndName(IDbConnection connection, long clusterId, string definitionName, string hostName)
    {
        const string sql = """
            SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
                   a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
                   a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
                   a.occurrences AS Occurrences, a.firmness AS Firmness
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_history h ON a.history_id = h.alert_id
            INNER JOIN [{{schema}}].alert_definition d ON h.alert_definition_id = d.definition_id
            WHERE h.cluster_id = @clusterId
              AND d.definition_name = @definitionName
              AND h.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByNameAndNoHost.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertCurrentEntityFindByNameAndNoHost
{
    public static List<AlertCurrentEntity> findByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        const string sql = """
            SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
                   a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
                   a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
                   a.occurrences AS Occurrences, a.firmness AS Firmness
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_history h ON a.history_id = h.alert_id
            INNER JOIN [{{schema}}].alert_definition d ON h.alert_definition_id = d.definition_id
            WHERE h.cluster_id = @clusterId
              AND d.definition_name = @definitionName
              AND h.host_name IS NULL
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHostComponent.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertCurrentEntityFindByHostComponent
{
    public static List<AlertCurrentEntity> findByHostComponent(IDbConnection connection, string serviceName, string componentName, string hostName)
    {
        const string sql = """
            SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
                   a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
                   a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
                   a.occurrences AS Occurrences, a.firmness AS Firmness
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_history h ON a.history_id = h.alert_id
            WHERE h.service_name = @serviceName
              AND h.component_name = @componentName
              AND h.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { serviceName, componentName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHost.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertCurrentEntityFindByHost
{
    public static List<AlertCurrentEntity> findByHost(IDbConnection connection, string hostName)
    {
        const string sql = """
            SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
                   a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
                   a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
                   a.occurrences AS Occurrences, a.firmness AS Firmness
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_history h ON a.history_id = h.alert_id
            WHERE h.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByServiceName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertCurrentEntityFindByServiceName
{
    public static List<AlertCurrentEntity> findByServiceName(IDbConnection connection, string serviceName)
    {
        const string sql = """
            SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
                   a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
                   a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
                   a.occurrences AS Occurrences, a.firmness AS Firmness
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_history h ON a.history_id = h.alert_id
            WHERE h.service_name = @serviceName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { serviceName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindDisabled.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertCurrentEntityFindDisabled
{
    public static List<AlertCurrentEntity> findDisabled(IDbConnection connection)
    {
        const string sql = """
            SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
                   a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
                   a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
                   a.occurrences AS Occurrences, a.firmness AS Firmness
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_definition d ON a.definition_id = d.definition_id
            WHERE d.enabled = 0
            """;
        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertDefinitionEntityFindAll
{
    public static List<AlertDefinitionEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            """;
        return connection.Query<AlertDefinitionEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAllInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertDefinitionEntityFindAllInCluster
{
    public static List<AlertDefinitionEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAllEnabledInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertDefinitionEntityFindAllEnabledInCluster
{
    public static List<AlertDefinitionEntity> findAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.cluster_id = @clusterId AND ad.enabled = 1
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertDefinitionEntityFindByName
{
    public static List<AlertDefinitionEntity> findByName(IDbConnection connection, string definitionName, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.definition_name = @definitionName AND ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { definitionName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByService.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertDefinitionEntityFindByService
{
    public static List<AlertDefinitionEntity> findByService(IDbConnection connection, string serviceName, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.service_name = @serviceName AND ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponent.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertDefinitionEntityFindByServiceAndComponent
{
    public static List<AlertDefinitionEntity> findByServiceAndComponent(IDbConnection connection, string serviceName, string componentName, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.service_name = @serviceName AND ad.component_name = @componentName AND ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, componentName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertDefinitionEntityFindByIds
{
    public static List<AlertDefinitionEntity> findByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.definition_id IN @definitionIds
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { definitionIds }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindBySourceType.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertDefinitionEntityFindBySourceType
{
    public static List<AlertDefinitionEntity> findBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.cluster_id = @clusterId AND ad.source_type = @sourceType
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId, sourceType }).ToList();
    }
}
```

FILE: AlertGroupEntityFindAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertGroupEntityFindAll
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

FILE: AlertGroupEntityFindAllInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertGroupEntityFindAllInCluster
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

FILE: AlertGroupEntityFindByNameInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertGroupEntityFindByNameInCluster
{
    public static List<AlertGroupEntity> findByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        const string sql = """
            SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName,
                   g.is_default AS IsDefault, g.service_name AS ServiceName
            FROM [{{schema}}].alert_group g
            WHERE g.group_name = @groupName AND g.cluster_id = @clusterId
            """;
        return connection.Query<AlertGroupEntity>(sql, new { groupName, clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntityFindServiceDefaultGroup.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertGroupEntityFindServiceDefaultGroup
{
    public static List<AlertGroupEntity> findServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
    {
        const string sql = """
            SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName,
                   g.is_default AS IsDefault, g.service_name AS ServiceName
            FROM [{{schema}}].alert_group g
            WHERE g.cluster_id = @clusterId AND g.service_name = @serviceName AND g.is_default = 1
            """;
        return connection.Query<AlertGroupEntity>(sql, new { clusterId, serviceName }).ToList();
    }
}
```

FILE: AlertGroupEntityFindByIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertGroupEntityFindByIds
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

FILE: AlertHistoryEntityFindAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertHistoryEntityFindAll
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

FILE: AlertHistoryEntityFindAllInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertHistoryEntityFindAllInCluster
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

FILE: AlertHistoryEntityFindAllInClusterWithState.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertHistoryEntityFindAllInClusterWithState
{
    public static List<AlertHistoryEntity> findAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId, h.alert_instance AS AlertInstance, h.alert_label AS AlertLabel,
                   h.alert_state AS AlertState, h.alert_text AS AlertText, h.alert_timestamp AS AlertTimestamp,
                   h.cluster_id AS ClusterId, h.component_name AS ComponentName, h.host_name AS HostName,
                   h.service_name AS ServiceName, h.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId AND h.alert_state IN @alertStates
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, alertStates }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertHistoryEntityFindAllInClusterBetweenDates
{
    public static List<AlertHistoryEntity> findAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId, h.alert_instance AS AlertInstance, h.alert_label AS AlertLabel,
                   h.alert_state AS AlertState, h.alert_text AS AlertText, h.alert_timestamp AS AlertTimestamp,
                   h.cluster_id AS ClusterId, h.component_name AS ComponentName, h.host_name AS HostName,
                   h.service_name AS ServiceName, h.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId AND h.alert_timestamp BETWEEN @startDate AND @endDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, startDate, endDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertHistoryEntityFindAllInClusterBeforeDate
{
    public static List<AlertHistoryEntity> findAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId, h.alert_instance AS AlertInstance, h.alert_label AS AlertLabel,
                   h.alert_state AS AlertState, h.alert_text AS AlertText, h.alert_timestamp AS AlertTimestamp,
                   h.cluster_id AS ClusterId, h.component_name AS ComponentName, h.host_name AS HostName,
                   h.service_name AS ServiceName, h.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId AND h.alert_timestamp <= @beforeDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertHistoryEntityFindAllIdsInClusterBeforeDate
{
    public static List<dynamic> findAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = """
            SELECT h.alert_id AS alertId
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId AND h.alert_timestamp <= @beforeDate
            """;
        return connection.Query(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertHistoryEntityFindAllInClusterAfterDate
{
    public static List<AlertHistoryEntity> findAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId, h.alert_instance AS AlertInstance, h.alert_label AS AlertLabel,
                   h.alert_state AS AlertState, h.alert_text AS AlertText, h.alert_timestamp AS AlertTimestamp,
                   h.cluster_id AS ClusterId, h.component_name AS ComponentName, h.host_name AS HostName,
                   h.service_name AS ServiceName, h.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId AND h.alert_timestamp >= @afterDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, afterDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertHistoryEntityFindHistoryIdsByDefinitionId
{
    public static List<dynamic> findHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT h.alert_id AS alertId
            FROM [{{schema}}].alert_history h
            WHERE h.alert_definition_id = @definitionId
            ORDER BY h.alert_id
            """;
        return connection.Query(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertNoticeEntityFindAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertNoticeEntityFindAll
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

FILE: AlertNoticeEntityFindByState.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertNoticeEntityFindByState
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

FILE: AlertNoticeEntityFindByUuid.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertNoticeEntityFindByUuid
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

FILE: AlertNoticeEntityFindByHistoryIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertNoticeEntityFindByHistoryIds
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

FILE: AlertTargetEntityFindAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertTargetEntityFindAll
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

FILE: AlertTargetEntityFindAllGlobal.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertTargetEntityFindAllGlobal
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

FILE: AlertTargetEntityFindByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertTargetEntityFindByName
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

FILE: AlertTargetEntityFindByIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class AlertTargetEntityFindByIds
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
  "model": "Claude (Anthropic), Claude Opus 4.5-class model; exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper does not read JPA annotations and does not map snake_case columns by default, so every SELECT aliases each column to the PascalCase property name (Java field name with the first letter capitalised, e.g. alert_source AS Source, help_url AS HelpURL).",
    "Entity properties are typed after the columns, not after the Java field types: SMALLINT columns (enabled, ignore_host, repeat_tolerance_enabled, is_default, is_global, is_enabled) are short, BIGINT is long, INTEGER is int. NOT NULL string columns are non-nullable string; nullable columns are string?.",
    "Associations and collections (alertHistory, alertDefinition, alertGroups, alertDefinitions, alertTargets, alertNotices, the join tables) are not mapped as properties. The alert_grouping and alert_group_target join tables are not read because no kept query uses them. AlertNoticeEntity has a TargetId property for the column target_id, which the Java entity mapped only through its alertTarget association.",
    "JPQL path navigation (alert.alertHistory.clusterId etc.) is translated to INNER JOINs on the foreign keys. The foreign keys are NOT NULL, so rows match the implicit inner joins of JPQL.",
    "Query method names are kept as the part of the named query after the dot (e.g. findByCluster). Each class is named after the entity and the query (e.g. AlertCurrentEntityFindByCluster), because the entity class already uses the entity name in the same namespace. Parameters keep their source names and appear in order of first use in the query text.",
    "JPQL IN-list parameters (inlist, definitionIds, groupIds, alertStates, historyIds, targetIds) are IEnumerable<string> or IEnumerable<long>, and Dapper expands them. The enum-valued parameters (scope, sourceType, notifyState, alertStates) are strings holding the enum constant names, as the input's String rewrite does.",
    "Projection queries (findAllIdsInClusterBeforeDate, findHistoryIdsByDefinitionId) return List<dynamic>. The single column is aliased alertId, since the JPQL gave it no name.",
    "String parameters are sent as Dapper's default nvarchar and compared with varchar columns, which gives the same rows. Comparison semantics are the database's default collation, as with EclipseLink.",
    "The EclipseLink hints on AlertDefinitionEntity.findByName (query results cache) and the eager fetches of alertTargets and alertGroups have no Dapper counterpart and are dropped. The omitted queries stay omitted.",
    "{{schema}} appears as [{{schema}}].table in non-interpolated raw string literals, so the braces are not C# interpolation."
  ]
}
```