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
    public long ClusterId { get; set; }
    public string DefinitionName { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public string? ComponentName { get; set; }
    public string Scope { get; set; } = string.Empty;
    public string? Label { get; set; }
    public string? HelpUrl { get; set; }
    public string? Description { get; set; }
    public short Enabled { get; set; }
    public int ScheduleInterval { get; set; }
    public string SourceType { get; set; } = string.Empty;
    public string AlertSource { get; set; } = string.Empty;
    public string Hash { get; set; } = string.Empty;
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
    public long ClusterId { get; set; }
    public long AlertDefinitionId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string? ComponentName { get; set; }
    public string? HostName { get; set; }
    public string? AlertInstance { get; set; }
    public long AlertTimestamp { get; set; }
    public string? AlertLabel { get; set; }
    public string AlertState { get; set; } = string.Empty;
    public string? AlertText { get; set; }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertNoticeEntity
{
    public long NotificationId { get; set; }
    public long TargetId { get; set; }
    public long HistoryId { get; set; }
    public string NotifyState { get; set; } = string.Empty;
    public string Uuid { get; set; } = string.Empty;
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertTargetEntity
{
    public long TargetId { get; set; }
    public string TargetName { get; set; } = string.Empty;
    public string NotificationType { get; set; } = string.Empty;
    public string? Properties { get; set; }
    public string? Description { get; set; }
    public short IsGlobal { get; set; }
    public short IsEnabled { get; set; }
}
```

FILE: AlertCurrentEntity_findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAll
{
    public static List<AlertCurrentEntity> findAll(IDbConnection connection)
    {
        const string sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
       a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
       a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
       a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current a";

        return connection.Query<AlertCurrentEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByCluster
{
    public static List<AlertCurrentEntity> findByCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
       a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
       a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
       a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current a
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
WHERE h.cluster_id = @clusterId";

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByDefinitionId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionId
{
    public static List<AlertCurrentEntity> findByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
       a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
       a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
       a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current a
WHERE a.definition_id = @definitionId";

        return connection.Query<AlertCurrentEntity>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByService.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByService
{
    public static List<AlertCurrentEntity> findByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
       a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
       a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
       a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current a
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = h.alert_definition_id
WHERE h.cluster_id = @clusterId
  AND h.service_name = @serviceName
  AND d.scope IN @inlist";

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, serviceName, inlist }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByHostAndName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndName
{
    public static List<AlertCurrentEntity> findByHostAndName(IDbConnection connection, long clusterId, string definitionName, string? hostName)
    {
        const string sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
       a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
       a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
       a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current a
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = h.alert_definition_id
WHERE h.cluster_id = @clusterId
  AND d.definition_name = @definitionName
  AND h.host_name = @hostName";

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHost
{
    public static List<AlertCurrentEntity> findByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        const string sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
       a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
       a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
       a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current a
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = h.alert_definition_id
WHERE h.cluster_id = @clusterId
  AND d.definition_name = @definitionName
  AND h.host_name IS NULL";

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByHostComponent.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponent
{
    public static List<AlertCurrentEntity> findByHostComponent(IDbConnection connection, string serviceName, string? componentName, string? hostName)
    {
        const string sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
       a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
       a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
       a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current a
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
WHERE h.service_name = @serviceName
  AND h.component_name = @componentName
  AND h.host_name = @hostName";

        return connection.Query<AlertCurrentEntity>(sql, new { serviceName, componentName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByHost.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHost
{
    public static List<AlertCurrentEntity> findByHost(IDbConnection connection, string? hostName)
    {
        const string sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
       a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
       a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
       a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current a
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
WHERE h.host_name = @hostName";

        return connection.Query<AlertCurrentEntity>(sql, new { hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByServiceName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceName
{
    public static List<AlertCurrentEntity> findByServiceName(IDbConnection connection, string serviceName)
    {
        const string sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
       a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
       a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
       a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current a
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
WHERE h.service_name = @serviceName";

        return connection.Query<AlertCurrentEntity>(sql, new { serviceName }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findDisabled.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabled
{
    public static List<AlertCurrentEntity> findDisabled(IDbConnection connection)
    {
        const string sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId,
       a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState,
       a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText,
       a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current a
INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = a.definition_id
WHERE d.enabled = 0";

        return connection.Query<AlertCurrentEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAll
{
    public static List<AlertDefinitionEntity> findAll(IDbConnection connection)
    {
        const string sql = @"
SELECT definition_id AS DefinitionId, cluster_id AS ClusterId, definition_name AS DefinitionName,
       service_name AS ServiceName, component_name AS ComponentName, scope AS Scope,
       label AS Label, help_url AS HelpUrl, description AS Description, enabled AS Enabled,
       schedule_interval AS ScheduleInterval, source_type AS SourceType, alert_source AS AlertSource,
       hash AS Hash, ignore_host AS IgnoreHost, repeat_tolerance AS RepeatTolerance,
       repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition";

        return connection.Query<AlertDefinitionEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInCluster
{
    public static List<AlertDefinitionEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
SELECT definition_id AS DefinitionId, cluster_id AS ClusterId, definition_name AS DefinitionName,
       service_name AS ServiceName, component_name AS ComponentName, scope AS Scope,
       label AS Label, help_url AS HelpUrl, description AS Description, enabled AS Enabled,
       schedule_interval AS ScheduleInterval, source_type AS SourceType, alert_source AS AlertSource,
       hash AS Hash, ignore_host AS IgnoreHost, repeat_tolerance AS RepeatTolerance,
       repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition
WHERE cluster_id = @clusterId";

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInCluster
{
    public static List<AlertDefinitionEntity> findAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
SELECT definition_id AS DefinitionId, cluster_id AS ClusterId, definition_name AS DefinitionName,
       service_name AS ServiceName, component_name AS ComponentName, scope AS Scope,
       label AS Label, help_url AS HelpUrl, description AS Description, enabled AS Enabled,
       schedule_interval AS ScheduleInterval, source_type AS SourceType, alert_source AS AlertSource,
       hash AS Hash, ignore_host AS IgnoreHost, repeat_tolerance AS RepeatTolerance,
       repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition
WHERE cluster_id = @clusterId
  AND enabled = 1";

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByName
{
    public static List<AlertDefinitionEntity> findByName(IDbConnection connection, string definitionName, long clusterId)
    {
        const string sql = @"
SELECT definition_id AS DefinitionId, cluster_id AS ClusterId, definition_name AS DefinitionName,
       service_name AS ServiceName, component_name AS ComponentName, scope AS Scope,
       label AS Label, help_url AS HelpUrl, description AS Description, enabled AS Enabled,
       schedule_interval AS ScheduleInterval, source_type AS SourceType, alert_source AS AlertSource,
       hash AS Hash, ignore_host AS IgnoreHost, repeat_tolerance AS RepeatTolerance,
       repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition
WHERE definition_name = @definitionName
  AND cluster_id = @clusterId";

        return connection.Query<AlertDefinitionEntity>(sql, new { definitionName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByService.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByService
{
    public static List<AlertDefinitionEntity> findByService(IDbConnection connection, string serviceName, long clusterId)
    {
        const string sql = @"
SELECT definition_id AS DefinitionId, cluster_id AS ClusterId, definition_name AS DefinitionName,
       service_name AS ServiceName, component_name AS ComponentName, scope AS Scope,
       label AS Label, help_url AS HelpUrl, description AS Description, enabled AS Enabled,
       schedule_interval AS ScheduleInterval, source_type AS SourceType, alert_source AS AlertSource,
       hash AS Hash, ignore_host AS IgnoreHost, repeat_tolerance AS RepeatTolerance,
       repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition
WHERE service_name = @serviceName
  AND cluster_id = @clusterId";

        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponent
{
    public static List<AlertDefinitionEntity> findByServiceAndComponent(IDbConnection connection, string serviceName, string? componentName, long clusterId)
    {
        const string sql = @"
SELECT definition_id AS DefinitionId, cluster_id AS ClusterId, definition_name AS DefinitionName,
       service_name AS ServiceName, component_name AS ComponentName, scope AS Scope,
       label AS Label, help_url AS HelpUrl, description AS Description, enabled AS Enabled,
       schedule_interval AS ScheduleInterval, source_type AS SourceType, alert_source AS AlertSource,
       hash AS Hash, ignore_host AS IgnoreHost, repeat_tolerance AS RepeatTolerance,
       repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition
WHERE service_name = @serviceName
  AND component_name = @componentName
  AND cluster_id = @clusterId";

        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, componentName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findByIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIds
{
    public static List<AlertDefinitionEntity> findByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        const string sql = @"
SELECT definition_id AS DefinitionId, cluster_id AS ClusterId, definition_name AS DefinitionName,
       service_name AS ServiceName, component_name AS ComponentName, scope AS Scope,
       label AS Label, help_url AS HelpUrl, description AS Description, enabled AS Enabled,
       schedule_interval AS ScheduleInterval, source_type AS SourceType, alert_source AS AlertSource,
       hash AS Hash, ignore_host AS IgnoreHost, repeat_tolerance AS RepeatTolerance,
       repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition
WHERE definition_id IN @definitionIds";

        return connection.Query<AlertDefinitionEntity>(sql, new { definitionIds }).ToList();
    }
}
```

FILE: AlertDefinitionEntity_findBySourceType.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceType
{
    public static List<AlertDefinitionEntity> findBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        const string sql = @"
SELECT definition_id AS DefinitionId, cluster_id AS ClusterId, definition_name AS DefinitionName,
       service_name AS ServiceName, component_name AS ComponentName, scope AS Scope,
       label AS Label, help_url AS HelpUrl, description AS Description, enabled AS Enabled,
       schedule_interval AS ScheduleInterval, source_type AS SourceType, alert_source AS AlertSource,
       hash AS Hash, ignore_host AS IgnoreHost, repeat_tolerance AS RepeatTolerance,
       repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition
WHERE cluster_id = @clusterId
  AND source_type = @sourceType";

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId, sourceType }).ToList();
    }
}
```

FILE: AlertGroupEntity_findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAll
{
    public static List<AlertGroupEntity> findAll(IDbConnection connection)
    {
        const string sql = @"
SELECT group_id AS GroupId, cluster_id AS ClusterId, group_name AS GroupName,
       is_default AS IsDefault, service_name AS ServiceName
FROM [{{schema}}].alert_group";

        return connection.Query<AlertGroupEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertGroupEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInCluster
{
    public static List<AlertGroupEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
SELECT group_id AS GroupId, cluster_id AS ClusterId, group_name AS GroupName,
       is_default AS IsDefault, service_name AS ServiceName
FROM [{{schema}}].alert_group
WHERE cluster_id = @clusterId";

        return connection.Query<AlertGroupEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntity_findByNameInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInCluster
{
    public static List<AlertGroupEntity> findByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        const string sql = @"
SELECT group_id AS GroupId, cluster_id AS ClusterId, group_name AS GroupName,
       is_default AS IsDefault, service_name AS ServiceName
FROM [{{schema}}].alert_group
WHERE group_name = @groupName
  AND cluster_id = @clusterId";

        return connection.Query<AlertGroupEntity>(sql, new { groupName, clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroup
{
    public static List<AlertGroupEntity> findServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
    {
        const string sql = @"
SELECT group_id AS GroupId, cluster_id AS ClusterId, group_name AS GroupName,
       is_default AS IsDefault, service_name AS ServiceName
FROM [{{schema}}].alert_group
WHERE cluster_id = @clusterId
  AND service_name = @serviceName
  AND is_default = 1";

        return connection.Query<AlertGroupEntity>(sql, new { clusterId, serviceName }).ToList();
    }
}
```

FILE: AlertGroupEntity_findByIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIds
{
    public static List<AlertGroupEntity> findByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        const string sql = @"
SELECT group_id AS GroupId, cluster_id AS ClusterId, group_name AS GroupName,
       is_default AS IsDefault, service_name AS ServiceName
FROM [{{schema}}].alert_group
WHERE group_id IN @groupIds";

        return connection.Query<AlertGroupEntity>(sql, new { groupIds }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAll
{
    public static List<AlertHistoryEntity> findAll(IDbConnection connection)
    {
        const string sql = @"
SELECT alert_id AS AlertId, cluster_id AS ClusterId, alert_definition_id AS AlertDefinitionId,
       service_name AS ServiceName, component_name AS ComponentName, host_name AS HostName,
       alert_instance AS AlertInstance, alert_timestamp AS AlertTimestamp, alert_label AS AlertLabel,
       alert_state AS AlertState, alert_text AS AlertText
FROM [{{schema}}].alert_history";

        return connection.Query<AlertHistoryEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInCluster
{
    public static List<AlertHistoryEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
SELECT alert_id AS AlertId, cluster_id AS ClusterId, alert_definition_id AS AlertDefinitionId,
       service_name AS ServiceName, component_name AS ComponentName, host_name AS HostName,
       alert_instance AS AlertInstance, alert_timestamp AS AlertTimestamp, alert_label AS AlertLabel,
       alert_state AS AlertState, alert_text AS AlertText
FROM [{{schema}}].alert_history
WHERE cluster_id = @clusterId";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithState
{
    public static List<AlertHistoryEntity> findAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        const string sql = @"
SELECT alert_id AS AlertId, cluster_id AS ClusterId, alert_definition_id AS AlertDefinitionId,
       service_name AS ServiceName, component_name AS ComponentName, host_name AS HostName,
       alert_instance AS AlertInstance, alert_timestamp AS AlertTimestamp, alert_label AS AlertLabel,
       alert_state AS AlertState, alert_text AS AlertText
FROM [{{schema}}].alert_history
WHERE cluster_id = @clusterId
  AND alert_state IN @alertStates";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, alertStates }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDates
{
    public static List<AlertHistoryEntity> findAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        const string sql = @"
SELECT alert_id AS AlertId, cluster_id AS ClusterId, alert_definition_id AS AlertDefinitionId,
       service_name AS ServiceName, component_name AS ComponentName, host_name AS HostName,
       alert_instance AS AlertInstance, alert_timestamp AS AlertTimestamp, alert_label AS AlertLabel,
       alert_state AS AlertState, alert_text AS AlertText
FROM [{{schema}}].alert_history
WHERE cluster_id = @clusterId
  AND alert_timestamp BETWEEN @startDate AND @endDate";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, startDate, endDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDate
{
    public static List<AlertHistoryEntity> findAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = @"
SELECT alert_id AS AlertId, cluster_id AS ClusterId, alert_definition_id AS AlertDefinitionId,
       service_name AS ServiceName, component_name AS ComponentName, host_name AS HostName,
       alert_instance AS AlertInstance, alert_timestamp AS AlertTimestamp, alert_label AS AlertLabel,
       alert_state AS AlertState, alert_text AS AlertText
FROM [{{schema}}].alert_history
WHERE cluster_id = @clusterId
  AND alert_timestamp <= @beforeDate";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDate
{
    public static List<dynamic> findAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = @"
SELECT alert_id AS AlertId
FROM [{{schema}}].alert_history
WHERE cluster_id = @clusterId
  AND alert_timestamp <= @beforeDate";

        return connection.Query<dynamic>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDate
{
    public static List<AlertHistoryEntity> findAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        const string sql = @"
SELECT alert_id AS AlertId, cluster_id AS ClusterId, alert_definition_id AS AlertDefinitionId,
       service_name AS ServiceName, component_name AS ComponentName, host_name AS HostName,
       alert_instance AS AlertInstance, alert_timestamp AS AlertTimestamp, alert_label AS AlertLabel,
       alert_state AS AlertState, alert_text AS AlertText
FROM [{{schema}}].alert_history
WHERE cluster_id = @clusterId
  AND alert_timestamp >= @afterDate";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, afterDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionId
{
    public static List<dynamic> findHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = @"
SELECT alert_id AS AlertId
FROM [{{schema}}].alert_history
WHERE alert_definition_id = @definitionId
ORDER BY alert_id";

        return connection.Query<dynamic>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertNoticeEntity_findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAll
{
    public static List<AlertNoticeEntity> findAll(IDbConnection connection)
    {
        const string sql = @"
SELECT notification_id AS NotificationId, target_id AS TargetId, history_id AS HistoryId,
       notify_state AS NotifyState, uuid AS Uuid
FROM [{{schema}}].alert_notice";

        return connection.Query<AlertNoticeEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertNoticeEntity_findByState.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByState
{
    public static List<AlertNoticeEntity> findByState(IDbConnection connection, string notifyState)
    {
        const string sql = @"
SELECT notification_id AS NotificationId, target_id AS TargetId, history_id AS HistoryId,
       notify_state AS NotifyState, uuid AS Uuid
FROM [{{schema}}].alert_notice
WHERE notify_state = @notifyState
ORDER BY notification_id";

        return connection.Query<AlertNoticeEntity>(sql, new { notifyState }).ToList();
    }
}
```

FILE: AlertNoticeEntity_findByUuid.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuid
{
    public static List<AlertNoticeEntity> findByUuid(IDbConnection connection, string uuid)
    {
        const string sql = @"
SELECT notification_id AS NotificationId, target_id AS TargetId, history_id AS HistoryId,
       notify_state AS NotifyState, uuid AS Uuid
FROM [{{schema}}].alert_notice
WHERE uuid = @uuid";

        return connection.Query<AlertNoticeEntity>(sql, new { uuid }).ToList();
    }
}
```

FILE: AlertNoticeEntity_findByHistoryIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIds
{
    public static List<AlertNoticeEntity> findByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        const string sql = @"
SELECT notification_id AS NotificationId, target_id AS TargetId, history_id AS HistoryId,
       notify_state AS NotifyState, uuid AS Uuid
FROM [{{schema}}].alert_notice
WHERE history_id IN @historyIds";

        return connection.Query<AlertNoticeEntity>(sql, new { historyIds }).ToList();
    }
}
```

FILE: AlertTargetEntity_findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAll
{
    public static List<AlertTargetEntity> findAll(IDbConnection connection)
    {
        const string sql = @"
SELECT target_id AS TargetId, target_name AS TargetName, notification_type AS NotificationType,
       properties AS Properties, description AS Description, is_global AS IsGlobal,
       is_enabled AS IsEnabled
FROM [{{schema}}].alert_target";

        return connection.Query<AlertTargetEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertTargetEntity_findAllGlobal.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobal
{
    public static List<AlertTargetEntity> findAllGlobal(IDbConnection connection)
    {
        const string sql = @"
SELECT target_id AS TargetId, target_name AS TargetName, notification_type AS NotificationType,
       properties AS Properties, description AS Description, is_global AS IsGlobal,
       is_enabled AS IsEnabled
FROM [{{schema}}].alert_target
WHERE is_global = 1";

        return connection.Query<AlertTargetEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertTargetEntity_findByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByName
{
    public static List<AlertTargetEntity> findByName(IDbConnection connection, string targetName)
    {
        const string sql = @"
SELECT target_id AS TargetId, target_name AS TargetName, notification_type AS NotificationType,
       properties AS Properties, description AS Description, is_global AS IsGlobal,
       is_enabled AS IsEnabled
FROM [{{schema}}].alert_target
WHERE target_name = @targetName";

        return connection.Query<AlertTargetEntity>(sql, new { targetName }).ToList();
    }
}
```

FILE: AlertTargetEntity_findByIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIds
{
    public static List<AlertTargetEntity> findByIds(IDbConnection connection, IEnumerable<long> targetIds)
    {
        const string sql = @"
SELECT target_id AS TargetId, target_name AS TargetName, notification_type AS NotificationType,
       properties AS Properties, description AS Description, is_global AS IsGlobal,
       is_enabled AS IsEnabled
FROM [{{schema}}].alert_target
WHERE target_id IN @targetIds";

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
    "Each Java entity class becomes a C# class with the same name, in the input's package used as the namespace (org.apache.ambari.server.orm.entities). Only column-backed properties are carried; relationship mappings (OneToOne, ManyToOne, ManyToMany, OneToMany) are not properties, and their joins are written in the SQL.",
    "Property names are the PascalCase of the column names (for example alert_source -> AlertSource, help_url -> HelpUrl). Dapper's default matching does not map underscores, so every SELECT column is aliased to the property name.",
    "Column types: BIGINT -> long, INTEGER -> int, SMALLINT -> short, VARCHAR and TEXT -> string. Nullable columns are nullable reference or value types; NOT NULL string properties are initialised to string.Empty to avoid nullable warnings.",
    "Each named query becomes one file with one public static class named <Entity>_<query> and one method named as the query (for example findAll), keeping the query's name and its parameter names from the input.",
    "Queries returning a single projected column (findAllIdsInClusterBeforeDate, findHistoryIdsByDefinitionId) return List<dynamic> with the column aliased AlertId.",
    "JPQL navigation to a related entity is translated to an INNER JOIN on the foreign-key columns. All such foreign keys are NOT NULL and reference existing rows, so the inner join matches what EclipseLink generates. findByDefinitionId compares alert_current.definition_id directly, which is equivalent because of the NOT NULL foreign key to alert_definition.",
    "The EclipseLink query-results-cache hints on AlertDefinitionEntity.findByName (and the cache size hint) are dropped: Dapper has no cache, so the query always reads current rows from the database.",
    "The JPQL IN parameters (inlist, alertStates, definitionIds, groupIds, historyIds, targetIds) are IEnumerable parameters expanded by Dapper's list expansion; an empty list yields no rows, as with JPQL.",
    "Parameters that the Java code may pass as null (hostName, componentName) are typed string? and bound as NULL; comparisons with = NULL yield no rows, as in the source, and IS NULL is used where the source uses IS NULL.",
    "String parameters are sent by Dapper as nvarchar, the same as the Microsoft JDBC driver's default for Java strings.",
    "The ORDER BY clauses in the source (findByState, findHistoryIdsByDefinitionId) are kept; the other queries have no ordering in the source and none is added.",
    "The TEXT columns are only selected, never compared, ordered or grouped, so the T-SQL restrictions on TEXT do not apply.",
    "The TableGenerator mappings (ambari_sequences) and the insert, update and remove behaviour are not translated, because the input's named queries only read. The join tables alert_grouping, alert_group_target and alert_target_states are not used by any named query and have no translation.",
    "Java default field values (for example maintenanceState = \"OFF\", occurrences = 1) are not applied: Dapper only fills the properties from the rows read.",
    "All tables are referenced as [{{schema}}].<table> with the placeholder left unchanged, as the task requires.",
    "The query methods use an open IDbConnection; no transaction, timeout or session setting is added, so the caller's environment applies.",
    "The static class names follow <Entity>_<query> so that each file name, which ends in .cs, matches its class name."
  ]
}
```