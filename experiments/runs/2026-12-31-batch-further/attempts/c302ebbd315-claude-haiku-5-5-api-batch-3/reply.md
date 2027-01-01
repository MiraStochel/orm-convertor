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
    public string? HelpURL { get; set; }
    public string? Description { get; set; }
    public short Enabled { get; set; }
    public int ScheduleInterval { get; set; }
    public string SourceType { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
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
    public string? Description { get; set; }
    public string NotificationType { get; set; } = string.Empty;
    public string? Properties { get; set; }
    public string TargetName { get; set; } = string.Empty;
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
SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
       c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
       c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
       c.occurrences AS Occurrences, c.firmness AS Firmness
FROM [{{schema}}].alert_current AS c";

        return connection.Query<AlertCurrentEntity>(sql).ToList();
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
SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
       c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
       c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
       c.occurrences AS Occurrences, c.firmness AS Firmness
FROM [{{schema}}].alert_current AS c
INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = c.history_id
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
SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
       c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
       c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
       c.occurrences AS Occurrences, c.firmness AS Firmness
FROM [{{schema}}].alert_current AS c
INNER JOIN [{{schema}}].alert_definition AS d ON d.definition_id = c.definition_id
WHERE d.definition_id = @definitionId";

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
SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
       c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
       c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
       c.occurrences AS Occurrences, c.firmness AS Firmness
FROM [{{schema}}].alert_current AS c
INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = c.history_id
INNER JOIN [{{schema}}].alert_definition AS d ON d.definition_id = h.alert_definition_id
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
    public static List<AlertCurrentEntity> findByHostAndName(IDbConnection connection, long clusterId, string definitionName, string hostName)
    {
        const string sql = @"
SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
       c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
       c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
       c.occurrences AS Occurrences, c.firmness AS Firmness
FROM [{{schema}}].alert_current AS c
INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = c.history_id
INNER JOIN [{{schema}}].alert_definition AS d ON d.definition_id = h.alert_definition_id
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
SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
       c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
       c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
       c.occurrences AS Occurrences, c.firmness AS Firmness
FROM [{{schema}}].alert_current AS c
INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = c.history_id
INNER JOIN [{{schema}}].alert_definition AS d ON d.definition_id = h.alert_definition_id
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
    public static List<AlertCurrentEntity> findByHostComponent(IDbConnection connection, string serviceName, string componentName, string hostName)
    {
        const string sql = @"
SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
       c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
       c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
       c.occurrences AS Occurrences, c.firmness AS Firmness
FROM [{{schema}}].alert_current AS c
INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = c.history_id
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
    public static List<AlertCurrentEntity> findByHost(IDbConnection connection, string hostName)
    {
        const string sql = @"
SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
       c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
       c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
       c.occurrences AS Occurrences, c.firmness AS Firmness
FROM [{{schema}}].alert_current AS c
INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = c.history_id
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
SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
       c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
       c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
       c.occurrences AS Occurrences, c.firmness AS Firmness
FROM [{{schema}}].alert_current AS c
INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = c.history_id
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
SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId,
       c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState,
       c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText,
       c.occurrences AS Occurrences, c.firmness AS Firmness
FROM [{{schema}}].alert_current AS c
INNER JOIN [{{schema}}].alert_definition AS d ON d.definition_id = c.definition_id
WHERE d.enabled = 0";

        return connection.Query<AlertCurrentEntity>(sql).ToList();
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
SELECT d.definition_id AS DefinitionId, d.cluster_id AS ClusterId, d.definition_name AS DefinitionName,
       d.service_name AS ServiceName, d.component_name AS ComponentName, d.scope AS Scope,
       d.label AS Label, d.help_url AS HelpURL, d.description AS Description, d.enabled AS Enabled,
       d.schedule_interval AS ScheduleInterval, d.source_type AS SourceType, d.alert_source AS Source,
       d.hash AS Hash, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance,
       d.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition AS d";

        return connection.Query<AlertDefinitionEntity>(sql).ToList();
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
SELECT d.definition_id AS DefinitionId, d.cluster_id AS ClusterId, d.definition_name AS DefinitionName,
       d.service_name AS ServiceName, d.component_name AS ComponentName, d.scope AS Scope,
       d.label AS Label, d.help_url AS HelpURL, d.description AS Description, d.enabled AS Enabled,
       d.schedule_interval AS ScheduleInterval, d.source_type AS SourceType, d.alert_source AS Source,
       d.hash AS Hash, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance,
       d.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition AS d
WHERE d.cluster_id = @clusterId";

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
SELECT d.definition_id AS DefinitionId, d.cluster_id AS ClusterId, d.definition_name AS DefinitionName,
       d.service_name AS ServiceName, d.component_name AS ComponentName, d.scope AS Scope,
       d.label AS Label, d.help_url AS HelpURL, d.description AS Description, d.enabled AS Enabled,
       d.schedule_interval AS ScheduleInterval, d.source_type AS SourceType, d.alert_source AS Source,
       d.hash AS Hash, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance,
       d.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition AS d
WHERE d.cluster_id = @clusterId
  AND d.enabled = 1";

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
SELECT d.definition_id AS DefinitionId, d.cluster_id AS ClusterId, d.definition_name AS DefinitionName,
       d.service_name AS ServiceName, d.component_name AS ComponentName, d.scope AS Scope,
       d.label AS Label, d.help_url AS HelpURL, d.description AS Description, d.enabled AS Enabled,
       d.schedule_interval AS ScheduleInterval, d.source_type AS SourceType, d.alert_source AS Source,
       d.hash AS Hash, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance,
       d.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition AS d
WHERE d.definition_name = @definitionName
  AND d.cluster_id = @clusterId";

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
SELECT d.definition_id AS DefinitionId, d.cluster_id AS ClusterId, d.definition_name AS DefinitionName,
       d.service_name AS ServiceName, d.component_name AS ComponentName, d.scope AS Scope,
       d.label AS Label, d.help_url AS HelpURL, d.description AS Description, d.enabled AS Enabled,
       d.schedule_interval AS ScheduleInterval, d.source_type AS SourceType, d.alert_source AS Source,
       d.hash AS Hash, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance,
       d.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition AS d
WHERE d.service_name = @serviceName
  AND d.cluster_id = @clusterId";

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
    public static List<AlertDefinitionEntity> findByServiceAndComponent(IDbConnection connection, string serviceName, string componentName, long clusterId)
    {
        const string sql = @"
SELECT d.definition_id AS DefinitionId, d.cluster_id AS ClusterId, d.definition_name AS DefinitionName,
       d.service_name AS ServiceName, d.component_name AS ComponentName, d.scope AS Scope,
       d.label AS Label, d.help_url AS HelpURL, d.description AS Description, d.enabled AS Enabled,
       d.schedule_interval AS ScheduleInterval, d.source_type AS SourceType, d.alert_source AS Source,
       d.hash AS Hash, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance,
       d.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition AS d
WHERE d.service_name = @serviceName
  AND d.component_name = @componentName
  AND d.cluster_id = @clusterId";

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
SELECT d.definition_id AS DefinitionId, d.cluster_id AS ClusterId, d.definition_name AS DefinitionName,
       d.service_name AS ServiceName, d.component_name AS ComponentName, d.scope AS Scope,
       d.label AS Label, d.help_url AS HelpURL, d.description AS Description, d.enabled AS Enabled,
       d.schedule_interval AS ScheduleInterval, d.source_type AS SourceType, d.alert_source AS Source,
       d.hash AS Hash, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance,
       d.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition AS d
WHERE d.definition_id IN @definitionIds";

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
SELECT d.definition_id AS DefinitionId, d.cluster_id AS ClusterId, d.definition_name AS DefinitionName,
       d.service_name AS ServiceName, d.component_name AS ComponentName, d.scope AS Scope,
       d.label AS Label, d.help_url AS HelpURL, d.description AS Description, d.enabled AS Enabled,
       d.schedule_interval AS ScheduleInterval, d.source_type AS SourceType, d.alert_source AS Source,
       d.hash AS Hash, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance,
       d.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition AS d
WHERE d.cluster_id = @clusterId
  AND d.source_type = @sourceType";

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
SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName,
       g.is_default AS IsDefault, g.service_name AS ServiceName
FROM [{{schema}}].alert_group AS g";

        return connection.Query<AlertGroupEntity>(sql).ToList();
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
SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName,
       g.is_default AS IsDefault, g.service_name AS ServiceName
FROM [{{schema}}].alert_group AS g
WHERE g.cluster_id = @clusterId";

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
SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName,
       g.is_default AS IsDefault, g.service_name AS ServiceName
FROM [{{schema}}].alert_group AS g
WHERE g.group_name = @groupName
  AND g.cluster_id = @clusterId";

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
SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName,
       g.is_default AS IsDefault, g.service_name AS ServiceName
FROM [{{schema}}].alert_group AS g
WHERE g.cluster_id = @clusterId
  AND g.service_name = @serviceName
  AND g.is_default = 1";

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
SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName,
       g.is_default AS IsDefault, g.service_name AS ServiceName
FROM [{{schema}}].alert_group AS g
WHERE g.group_id IN @groupIds";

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
SELECT h.alert_id AS AlertId, h.cluster_id AS ClusterId, h.alert_definition_id AS AlertDefinitionId,
       h.service_name AS ServiceName, h.component_name AS ComponentName, h.host_name AS HostName,
       h.alert_instance AS AlertInstance, h.alert_timestamp AS AlertTimestamp, h.alert_label AS AlertLabel,
       h.alert_state AS AlertState, h.alert_text AS AlertText
FROM [{{schema}}].alert_history AS h";

        return connection.Query<AlertHistoryEntity>(sql).ToList();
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
SELECT h.alert_id AS AlertId, h.cluster_id AS ClusterId, h.alert_definition_id AS AlertDefinitionId,
       h.service_name AS ServiceName, h.component_name AS ComponentName, h.host_name AS HostName,
       h.alert_instance AS AlertInstance, h.alert_timestamp AS AlertTimestamp, h.alert_label AS AlertLabel,
       h.alert_state AS AlertState, h.alert_text AS AlertText
FROM [{{schema}}].alert_history AS h
WHERE h.cluster_id = @clusterId";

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
SELECT h.alert_id AS AlertId, h.cluster_id AS ClusterId, h.alert_definition_id AS AlertDefinitionId,
       h.service_name AS ServiceName, h.component_name AS ComponentName, h.host_name AS HostName,
       h.alert_instance AS AlertInstance, h.alert_timestamp AS AlertTimestamp, h.alert_label AS AlertLabel,
       h.alert_state AS AlertState, h.alert_text AS AlertText
FROM [{{schema}}].alert_history AS h
WHERE h.cluster_id = @clusterId
  AND h.alert_state IN @alertStates";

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
SELECT h.alert_id AS AlertId, h.cluster_id AS ClusterId, h.alert_definition_id AS AlertDefinitionId,
       h.service_name AS ServiceName, h.component_name AS ComponentName, h.host_name AS HostName,
       h.alert_instance AS AlertInstance, h.alert_timestamp AS AlertTimestamp, h.alert_label AS AlertLabel,
       h.alert_state AS AlertState, h.alert_text AS AlertText
FROM [{{schema}}].alert_history AS h
WHERE h.cluster_id = @clusterId
  AND h.alert_timestamp BETWEEN @startDate AND @endDate";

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
SELECT h.alert_id AS AlertId, h.cluster_id AS ClusterId, h.alert_definition_id AS AlertDefinitionId,
       h.service_name AS ServiceName, h.component_name AS ComponentName, h.host_name AS HostName,
       h.alert_instance AS AlertInstance, h.alert_timestamp AS AlertTimestamp, h.alert_label AS AlertLabel,
       h.alert_state AS AlertState, h.alert_text AS AlertText
FROM [{{schema}}].alert_history AS h
WHERE h.cluster_id = @clusterId
  AND h.alert_timestamp <= @beforeDate";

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
SELECT h.alert_id AS AlertId
FROM [{{schema}}].alert_history AS h
WHERE h.cluster_id = @clusterId
  AND h.alert_timestamp <= @beforeDate";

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
SELECT h.alert_id AS AlertId, h.cluster_id AS ClusterId, h.alert_definition_id AS AlertDefinitionId,
       h.service_name AS ServiceName, h.component_name AS ComponentName, h.host_name AS HostName,
       h.alert_instance AS AlertInstance, h.alert_timestamp AS AlertTimestamp, h.alert_label AS AlertLabel,
       h.alert_state AS AlertState, h.alert_text AS AlertText
FROM [{{schema}}].alert_history AS h
WHERE h.cluster_id = @clusterId
  AND h.alert_timestamp >= @afterDate";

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
SELECT h.alert_id AS AlertId
FROM [{{schema}}].alert_history AS h
WHERE h.alert_definition_id = @definitionId
ORDER BY h.alert_id";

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
SELECT n.notification_id AS NotificationId, n.target_id AS TargetId, n.history_id AS HistoryId,
       n.notify_state AS NotifyState, n.uuid AS Uuid
FROM [{{schema}}].alert_notice AS n";

        return connection.Query<AlertNoticeEntity>(sql).ToList();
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
SELECT n.notification_id AS NotificationId, n.target_id AS TargetId, n.history_id AS HistoryId,
       n.notify_state AS NotifyState, n.uuid AS Uuid
FROM [{{schema}}].alert_notice AS n
WHERE n.notify_state = @notifyState
ORDER BY n.notification_id";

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
SELECT n.notification_id AS NotificationId, n.target_id AS TargetId, n.history_id AS HistoryId,
       n.notify_state AS NotifyState, n.uuid AS Uuid
FROM [{{schema}}].alert_notice AS n
WHERE n.uuid = @uuid";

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
SELECT n.notification_id AS NotificationId, n.target_id AS TargetId, n.history_id AS HistoryId,
       n.notify_state AS NotifyState, n.uuid AS Uuid
FROM [{{schema}}].alert_notice AS n
WHERE n.history_id IN @historyIds";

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
SELECT t.target_id AS TargetId, t.description AS Description, t.notification_type AS NotificationType,
       t.properties AS Properties, t.target_name AS TargetName, t.is_global AS IsGlobal,
       t.is_enabled AS IsEnabled
FROM [{{schema}}].alert_target AS t";

        return connection.Query<AlertTargetEntity>(sql).ToList();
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
SELECT t.target_id AS TargetId, t.description AS Description, t.notification_type AS NotificationType,
       t.properties AS Properties, t.target_name AS TargetName, t.is_global AS IsGlobal,
       t.is_enabled AS IsEnabled
FROM [{{schema}}].alert_target AS t
WHERE t.is_global = 1";

        return connection.Query<AlertTargetEntity>(sql).ToList();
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
SELECT t.target_id AS TargetId, t.description AS Description, t.notification_type AS NotificationType,
       t.properties AS Properties, t.target_name AS TargetName, t.is_global AS IsGlobal,
       t.is_enabled AS IsEnabled
FROM [{{schema}}].alert_target AS t
WHERE t.target_name = @targetName";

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
SELECT t.target_id AS TargetId, t.description AS Description, t.notification_type AS NotificationType,
       t.properties AS Properties, t.target_name AS TargetName, t.is_global AS IsGlobal,
       t.is_enabled AS IsEnabled
FROM [{{schema}}].alert_target AS t
WHERE t.target_id IN @targetIds";

        return connection.Query<AlertTargetEntity>(sql, new { targetIds }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every named query of the six Java entities is translated: 39 queries in total, one query file each, named <Entity>_<query>.cs with a static class of the same name and a method named after the query.",
    "The C# namespace is the Java package org.apache.ambari.server.orm.entities, kept as written, since the input has a namespace.",
    "Entity properties are the PascalCase names of the Java fields (AlertId, HistoryId, HelpURL, Source, Uuid and so on). Dapper's default matching ignores underscores, so every column is aliased in the SQL to its property name.",
    "Each entity holds the scalar columns of its table only. Navigation relationships (alertHistory, alertDefinition, alertGroups, alertTargets, alertNotices, alertDefinitions, alertTarget) are not mapped, because they are not columns. AlertNoticeEntity has the target_id column as TargetId, although the Java source maps it only through the alertTarget relationship.",
    "Column types follow the DDL: BIGINT to long, INTEGER to int, SMALLINT to short, VARCHAR and TEXT to string. A nullable column becomes a nullable reference type; a NOT NULL column does not.",
    "Path expressions in the JPQL (alertHistory.clusterId, alertHistory.alertDefinition.scope and so on) become INNER JOINs on the foreign key to the primary key of the target table. The joins are the same as EclipseLink's implicit joins and return the same rows: the foreign keys are NOT NULL and enforced, and the joins match on primary keys, so no row is duplicated.",
    "The redundant join in findByDefinitionId is kept, to stay close to the JPQL path alert.alertDefinition.definitionId.",
    "Literal comparisons (= 1, = 0, IS NULL) keep their form. ORDER BY is kept where the JPQL has it (findByState, findHistoryIdsByDefinitionId); the other queries have no ORDER BY, as in the source.",
    "IN parameters are IEnumerable<long> or IEnumerable<string>, and the SQL writes them as IN @name without parentheses, as Dapper expects. An empty collection makes Dapper emit a condition that matches no rows; EclipseLink's behaviour for an empty IN list is not stated in the input, so this is an assumption.",
    "The two single-column projections (findAllIdsInClusterBeforeDate and findHistoryIdsByDefinitionId) return List<dynamic> as the rule requires; each element is a Dapper row with the property AlertId.",
    "Parameter types follow the Java types: Long to long, Integer to int, Short to short, String to string, and collections to IEnumerable. The parameter names are the JPQL parameter names.",
    "The query-results-cache hints of findByName are not translated. Each query runs in a connection of its own and reads its rows from the database; a shared EclipseLink cache could return other rows.",
    "No TableGenerator or GeneratedValue is translated, since the translation creates no rows and performs no inserts. ambari_sequences is not used by any query.",
    "Dapper sends string parameters as nvarchar and the columns are varchar. The comparison converts the column implicitly; with the database collation (case-insensitive, accent-sensitive) the rows are the same as for EclipseLink.",
    "The SQL uses [{{schema}}].<table> AS <alias> for every table, and no other table name is written.",
    "The parameters of a query are declared non-null as in the JPQL; a null string passed to = compares to NULL and matches no rows, as in EclipseLink."
  ]
}
```