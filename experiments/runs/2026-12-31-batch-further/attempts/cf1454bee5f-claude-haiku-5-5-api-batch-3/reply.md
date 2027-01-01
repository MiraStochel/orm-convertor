FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity
{
    public long AlertId { get; set; }
    public long HistoryId { get; set; }
    public long DefinitionId { get; set; }
    public long LatestTimestamp { get; set; }
    public string MaintenanceState { get; set; } = string.Empty;
    public long OriginalTimestamp { get; set; }
    public string? LatestText { get; set; }
    public long Occurrences { get; set; }
    public string Firmness { get; set; } = string.Empty;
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
    public short Enabled { get; set; }
    public string Hash { get; set; } = string.Empty;
    public int ScheduleInterval { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string SourceType { get; set; } = string.Empty;
    public short IgnoreHost { get; set; }
    public int RepeatTolerance { get; set; }
    public short RepeatToleranceEnabled { get; set; }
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
    public short IsDefault { get; set; }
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
    public short IsGlobal { get; set; }
    public short IsEnabled { get; set; }
}
```

FILE: AlertCurrentEntityFindAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindAll
{
    public static List<AlertCurrentEntity> FindAll(IDbConnection connection)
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

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByCluster
{
    public static List<AlertCurrentEntity> FindByCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
                   a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
                   a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
                   a.occurrences AS Occurrences, a.firmness AS Firmness
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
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

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByDefinitionId
{
    public static List<AlertCurrentEntity> FindByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
                   a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
                   a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
                   a.occurrences AS Occurrences, a.firmness AS Firmness
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = a.definition_id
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

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByService
{
    public static List<AlertCurrentEntity> FindByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string sql = """
            SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
                   a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
                   a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
                   a.occurrences AS Occurrences, a.firmness AS Firmness
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
            INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = h.alert_definition_id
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

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostAndName
{
    public static List<AlertCurrentEntity> FindByHostAndName(IDbConnection connection, long clusterId, string definitionName, string hostName)
    {
        const string sql = """
            SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
                   a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
                   a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
                   a.occurrences AS Occurrences, a.firmness AS Firmness
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
            INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = h.alert_definition_id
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

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByNameAndNoHost
{
    public static List<AlertCurrentEntity> FindByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        const string sql = """
            SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
                   a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
                   a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
                   a.occurrences AS Occurrences, a.firmness AS Firmness
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
            INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = h.alert_definition_id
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

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostComponent
{
    public static List<AlertCurrentEntity> FindByHostComponent(IDbConnection connection, string serviceName, string componentName, string hostName)
    {
        const string sql = """
            SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
                   a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
                   a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
                   a.occurrences AS Occurrences, a.firmness AS Firmness
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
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

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHost
{
    public static List<AlertCurrentEntity> FindByHost(IDbConnection connection, string hostName)
    {
        const string sql = """
            SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
                   a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
                   a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
                   a.occurrences AS Occurrences, a.firmness AS Firmness
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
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

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceName
{
    public static List<AlertCurrentEntity> FindByServiceName(IDbConnection connection, string serviceName)
    {
        const string sql = """
            SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
                   a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
                   a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
                   a.occurrences AS Occurrences, a.firmness AS Firmness
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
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

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindDisabled
{
    public static List<AlertCurrentEntity> FindDisabled(IDbConnection connection)
    {
        const string sql = """
            SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
                   a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
                   a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
                   a.occurrences AS Occurrences, a.firmness AS Firmness
            FROM [{{schema}}].alert_current a
            INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = a.definition_id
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

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAll
{
    public static List<AlertDefinitionEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT d.definition_id AS DefinitionId, d.alert_source AS Source, d.cluster_id AS ClusterId,
                   d.component_name AS ComponentName, d.definition_name AS DefinitionName, d.label AS Label,
                   d.help_url AS HelpURL, d.description AS Description, d.scope AS Scope, d.enabled AS Enabled,
                   d.hash AS Hash, d.schedule_interval AS ScheduleInterval, d.service_name AS ServiceName,
                   d.source_type AS SourceType, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance,
                   d.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition d
            """;
        return connection.Query<AlertDefinitionEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAllInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllInCluster
{
    public static List<AlertDefinitionEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT d.definition_id AS DefinitionId, d.alert_source AS Source, d.cluster_id AS ClusterId,
                   d.component_name AS ComponentName, d.definition_name AS DefinitionName, d.label AS Label,
                   d.help_url AS HelpURL, d.description AS Description, d.scope AS Scope, d.enabled AS Enabled,
                   d.hash AS Hash, d.schedule_interval AS ScheduleInterval, d.service_name AS ServiceName,
                   d.source_type AS SourceType, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance,
                   d.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition d
            WHERE d.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAllEnabledInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllEnabledInCluster
{
    public static List<AlertDefinitionEntity> FindAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT d.definition_id AS DefinitionId, d.alert_source AS Source, d.cluster_id AS ClusterId,
                   d.component_name AS ComponentName, d.definition_name AS DefinitionName, d.label AS Label,
                   d.help_url AS HelpURL, d.description AS Description, d.scope AS Scope, d.enabled AS Enabled,
                   d.hash AS Hash, d.schedule_interval AS ScheduleInterval, d.service_name AS ServiceName,
                   d.source_type AS SourceType, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance,
                   d.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition d
            WHERE d.cluster_id = @clusterId
              AND d.enabled = 1
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByName
{
    public static List<AlertDefinitionEntity> FindByName(IDbConnection connection, string definitionName, long clusterId)
    {
        const string sql = """
            SELECT d.definition_id AS DefinitionId, d.alert_source AS Source, d.cluster_id AS ClusterId,
                   d.component_name AS ComponentName, d.definition_name AS DefinitionName, d.label AS Label,
                   d.help_url AS HelpURL, d.description AS Description, d.scope AS Scope, d.enabled AS Enabled,
                   d.hash AS Hash, d.schedule_interval AS ScheduleInterval, d.service_name AS ServiceName,
                   d.source_type AS SourceType, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance,
                   d.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition d
            WHERE d.definition_name = @definitionName
              AND d.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { definitionName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByService.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByService
{
    public static List<AlertDefinitionEntity> FindByService(IDbConnection connection, string serviceName, long clusterId)
    {
        const string sql = """
            SELECT d.definition_id AS DefinitionId, d.alert_source AS Source, d.cluster_id AS ClusterId,
                   d.component_name AS ComponentName, d.definition_name AS DefinitionName, d.label AS Label,
                   d.help_url AS HelpURL, d.description AS Description, d.scope AS Scope, d.enabled AS Enabled,
                   d.hash AS Hash, d.schedule_interval AS ScheduleInterval, d.service_name AS ServiceName,
                   d.source_type AS SourceType, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance,
                   d.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition d
            WHERE d.service_name = @serviceName
              AND d.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponent.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceAndComponent
{
    public static List<AlertDefinitionEntity> FindByServiceAndComponent(IDbConnection connection, string serviceName, string componentName, long clusterId)
    {
        const string sql = """
            SELECT d.definition_id AS DefinitionId, d.alert_source AS Source, d.cluster_id AS ClusterId,
                   d.component_name AS ComponentName, d.definition_name AS DefinitionName, d.label AS Label,
                   d.help_url AS HelpURL, d.description AS Description, d.scope AS Scope, d.enabled AS Enabled,
                   d.hash AS Hash, d.schedule_interval AS ScheduleInterval, d.service_name AS ServiceName,
                   d.source_type AS SourceType, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance,
                   d.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition d
            WHERE d.service_name = @serviceName
              AND d.component_name = @componentName
              AND d.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, componentName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByIds
{
    public static List<AlertDefinitionEntity> FindByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        const string sql = """
            SELECT d.definition_id AS DefinitionId, d.alert_source AS Source, d.cluster_id AS ClusterId,
                   d.component_name AS ComponentName, d.definition_name AS DefinitionName, d.label AS Label,
                   d.help_url AS HelpURL, d.description AS Description, d.scope AS Scope, d.enabled AS Enabled,
                   d.hash AS Hash, d.schedule_interval AS ScheduleInterval, d.service_name AS ServiceName,
                   d.source_type AS SourceType, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance,
                   d.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition d
            WHERE d.definition_id IN @definitionIds
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { definitionIds }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindBySourceType.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindBySourceType
{
    public static List<AlertDefinitionEntity> FindBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        const string sql = """
            SELECT d.definition_id AS DefinitionId, d.alert_source AS Source, d.cluster_id AS ClusterId,
                   d.component_name AS ComponentName, d.definition_name AS DefinitionName, d.label AS Label,
                   d.help_url AS HelpURL, d.description AS Description, d.scope AS Scope, d.enabled AS Enabled,
                   d.hash AS Hash, d.schedule_interval AS ScheduleInterval, d.service_name AS ServiceName,
                   d.source_type AS SourceType, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance,
                   d.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition d
            WHERE d.cluster_id = @clusterId
              AND d.source_type = @sourceType
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId, sourceType }).ToList();
    }
}
```

FILE: AlertGroupEntityFindAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAll
{
    public static List<AlertGroupEntity> FindAll(IDbConnection connection)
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

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllInCluster
{
    public static List<AlertGroupEntity> FindAllInCluster(IDbConnection connection, long clusterId)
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

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByNameInCluster
{
    public static List<AlertGroupEntity> FindByNameInCluster(IDbConnection connection, string groupName, long clusterId)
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

FILE: AlertGroupEntityFindServiceDefaultGroup.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindServiceDefaultGroup
{
    public static List<AlertGroupEntity> FindServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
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

FILE: AlertGroupEntityFindByIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByIds
{
    public static List<AlertGroupEntity> FindByIds(IDbConnection connection, IEnumerable<long> groupIds)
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

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAll
{
    public static List<AlertHistoryEntity> FindAll(IDbConnection connection)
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

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInCluster
{
    public static List<AlertHistoryEntity> FindAllInCluster(IDbConnection connection, long clusterId)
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

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterWithState
{
    public static List<AlertHistoryEntity> FindAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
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

FILE: AlertHistoryEntityFindAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBetweenDates
{
    public static List<AlertHistoryEntity> FindAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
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

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBeforeDate
{
    public static List<AlertHistoryEntity> FindAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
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

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllIdsInClusterBeforeDate
{
    public static List<dynamic> FindAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId
            FROM [{{schema}}].alert_history h
            WHERE h.cluster_id = @clusterId
              AND h.alert_timestamp <= @beforeDate
            """;
        return connection.Query<dynamic>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterAfterDate
{
    public static List<AlertHistoryEntity> FindAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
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

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindHistoryIdsByDefinitionId
{
    public static List<dynamic> FindHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId
            FROM [{{schema}}].alert_history h
            WHERE h.alert_definition_id = @definitionId
            ORDER BY h.alert_id
            """;
        return connection.Query<dynamic>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertNoticeEntityFindAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindAll
{
    public static List<AlertNoticeEntity> FindAll(IDbConnection connection)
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

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByState
{
    public static List<AlertNoticeEntity> FindByState(IDbConnection connection, string notifyState)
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

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByUuid
{
    public static List<AlertNoticeEntity> FindByUuid(IDbConnection connection, string uuid)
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

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByHistoryIds
{
    public static List<AlertNoticeEntity> FindByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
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

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAll
{
    public static List<AlertTargetEntity> FindAll(IDbConnection connection)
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

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllGlobal
{
    public static List<AlertTargetEntity> FindAllGlobal(IDbConnection connection)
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

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByName
{
    public static List<AlertTargetEntity> FindByName(IDbConnection connection, string targetName)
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

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByIds
{
    public static List<AlertTargetEntity> FindByIds(IDbConnection connection, IEnumerable<long> targetIds)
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
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace of the input (Java package org.apache.ambari.server.orm.entities) is kept as the C# namespace, spelled as in the input.",
    "Property names follow the Java field names in PascalCase (AlertId, HelpURL, Source, ...). Dapper matches case-insensitively, so no other spelling is needed.",
    "Dapper does not match underscores (MatchNamesWithUnderscores is false), so every SQL column is aliased to the exact property name in every query.",
    "Column types drive the property types: BIGINT is long, INTEGER is int, SMALLINT is short, VARCHAR and TEXT are string; nullable columns are string? and NOT NULL columns are non-nullable string with a empty default.",
    "Java field types Integer/Short/Long for SMALLINT/BIGINT columns are represented by the database types (short, long), since Dapper reads the database values.",
    "AlertNoticeEntity has no Java field for target_id (it is only a join column of alertTarget); the C# entity still carries TargetId so the table's column is mapped, and no query filters on it.",
    "Navigation properties (alertHistory, alertDefinition, alertTarget, alertGroups, alertNotices, alertTargets, alertDefinitions) are not columns and are not mapped; the JPQL path expressions are translated to inner joins on the foreign keys, which match the JPQL semantics because the foreign keys are NOT NULL.",
    "Join conditions use the foreign keys of the input: alert_current.history_id to alert_history.alert_id, alert_current.definition_id to alert_definition.definition_id, alert_history.alert_definition_id to alert_definition.definition_id.",
    "Each JPQL collection parameter (IN :name) is an IEnumerable and is written as IN @name; Dapper expands it into a parameter list.",
    "Queries that return a single column projection (AlertHistoryEntity.findAllIdsInClusterBeforeDate and findHistoryIdsByDefinitionId) return List<dynamic>, with the column aliased AlertId.",
    "ORDER BY clauses are kept only where the source query has them (findByState and findHistoryIdsByDefinitionId); no ORDER BY is added elsewhere.",
    "The query-results-cache hints of AlertDefinitionEntity.findByName are not reproduced: Dapper has no query cache, and the query reads the database on every call.",
    "The TableGenerator sequence table ambari_sequences and the generator definitions are not translated, since the input only reads and Dapper creates no keys.",
    "Tables are written as [{{schema}}].table_name in every SQL text, and the table aliases are short letters (a, h, d, g, n, t).",
    "The entity files carry no Java default values (for example maintenanceState = \"OFF\"); every column is read from the database, so the defaults have no effect on the returned rows.",
    "The TEXT columns (alert_source, description, alert_text, latest_text, properties) are never used in a comparison, so the T-SQL restriction on text comparison does not apply.",
    "The method names are the query names in PascalCase, and each query class is named after its entity and query (for example AlertCurrentEntityFindAll)."
  ]
}
```