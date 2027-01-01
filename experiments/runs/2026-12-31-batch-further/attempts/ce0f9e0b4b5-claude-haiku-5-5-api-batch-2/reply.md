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
SELECT alert.alert_id AS AlertId, alert.history_id AS HistoryId, alert.definition_id AS DefinitionId,
       alert.latest_timestamp AS LatestTimestamp, alert.maintenance_state AS MaintenanceState,
       alert.original_timestamp AS OriginalTimestamp, alert.latest_text AS LatestText,
       alert.occurrences AS Occurrences, alert.firmness AS Firmness
FROM [{{schema}}].alert_current AS alert";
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
SELECT alert.alert_id AS AlertId, alert.history_id AS HistoryId, alert.definition_id AS DefinitionId,
       alert.latest_timestamp AS LatestTimestamp, alert.maintenance_state AS MaintenanceState,
       alert.original_timestamp AS OriginalTimestamp, alert.latest_text AS LatestText,
       alert.occurrences AS Occurrences, alert.firmness AS Firmness
FROM [{{schema}}].alert_current AS alert
INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = alert.history_id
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
SELECT alert.alert_id AS AlertId, alert.history_id AS HistoryId, alert.definition_id AS DefinitionId,
       alert.latest_timestamp AS LatestTimestamp, alert.maintenance_state AS MaintenanceState,
       alert.original_timestamp AS OriginalTimestamp, alert.latest_text AS LatestText,
       alert.occurrences AS Occurrences, alert.firmness AS Firmness
FROM [{{schema}}].alert_current AS alert
WHERE alert.definition_id = @definitionId";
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
SELECT alert.alert_id AS AlertId, alert.history_id AS HistoryId, alert.definition_id AS DefinitionId,
       alert.latest_timestamp AS LatestTimestamp, alert.maintenance_state AS MaintenanceState,
       alert.original_timestamp AS OriginalTimestamp, alert.latest_text AS LatestText,
       alert.occurrences AS Occurrences, alert.firmness AS Firmness
FROM [{{schema}}].alert_current AS alert
INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = alert.history_id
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
SELECT alert.alert_id AS AlertId, alert.history_id AS HistoryId, alert.definition_id AS DefinitionId,
       alert.latest_timestamp AS LatestTimestamp, alert.maintenance_state AS MaintenanceState,
       alert.original_timestamp AS OriginalTimestamp, alert.latest_text AS LatestText,
       alert.occurrences AS Occurrences, alert.firmness AS Firmness
FROM [{{schema}}].alert_current AS alert
INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = alert.history_id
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
SELECT alert.alert_id AS AlertId, alert.history_id AS HistoryId, alert.definition_id AS DefinitionId,
       alert.latest_timestamp AS LatestTimestamp, alert.maintenance_state AS MaintenanceState,
       alert.original_timestamp AS OriginalTimestamp, alert.latest_text AS LatestText,
       alert.occurrences AS Occurrences, alert.firmness AS Firmness
FROM [{{schema}}].alert_current AS alert
INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = alert.history_id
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
SELECT alert.alert_id AS AlertId, alert.history_id AS HistoryId, alert.definition_id AS DefinitionId,
       alert.latest_timestamp AS LatestTimestamp, alert.maintenance_state AS MaintenanceState,
       alert.original_timestamp AS OriginalTimestamp, alert.latest_text AS LatestText,
       alert.occurrences AS Occurrences, alert.firmness AS Firmness
FROM [{{schema}}].alert_current AS alert
INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = alert.history_id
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
SELECT alert.alert_id AS AlertId, alert.history_id AS HistoryId, alert.definition_id AS DefinitionId,
       alert.latest_timestamp AS LatestTimestamp, alert.maintenance_state AS MaintenanceState,
       alert.original_timestamp AS OriginalTimestamp, alert.latest_text AS LatestText,
       alert.occurrences AS Occurrences, alert.firmness AS Firmness
FROM [{{schema}}].alert_current AS alert
INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = alert.history_id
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
SELECT alert.alert_id AS AlertId, alert.history_id AS HistoryId, alert.definition_id AS DefinitionId,
       alert.latest_timestamp AS LatestTimestamp, alert.maintenance_state AS MaintenanceState,
       alert.original_timestamp AS OriginalTimestamp, alert.latest_text AS LatestText,
       alert.occurrences AS Occurrences, alert.firmness AS Firmness
FROM [{{schema}}].alert_current AS alert
INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = alert.history_id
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
SELECT alert.alert_id AS AlertId, alert.history_id AS HistoryId, alert.definition_id AS DefinitionId,
       alert.latest_timestamp AS LatestTimestamp, alert.maintenance_state AS MaintenanceState,
       alert.original_timestamp AS OriginalTimestamp, alert.latest_text AS LatestText,
       alert.occurrences AS Occurrences, alert.firmness AS Firmness
FROM [{{schema}}].alert_current AS alert
INNER JOIN [{{schema}}].alert_definition AS d ON d.definition_id = alert.definition_id
WHERE d.enabled = 0";
        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertDefinitionEntity
{
    public long DefinitionId { get; set; }
    public string AlertSource { get; set; } = string.Empty;
    public long ClusterId { get; set; }
    public string? ComponentName { get; set; }
    public string DefinitionName { get; set; } = string.Empty;
    public string? Label { get; set; }
    public string? HelpUrl { get; set; }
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
SELECT ad.definition_id AS DefinitionId, ad.alert_source AS AlertSource, ad.cluster_id AS ClusterId,
       ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
       ad.help_url AS HelpUrl, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
       ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
       ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
       ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition AS ad";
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
SELECT ad.definition_id AS DefinitionId, ad.alert_source AS AlertSource, ad.cluster_id AS ClusterId,
       ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
       ad.help_url AS HelpUrl, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
       ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
       ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
       ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition AS ad
WHERE ad.cluster_id = @clusterId";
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
SELECT ad.definition_id AS DefinitionId, ad.alert_source AS AlertSource, ad.cluster_id AS ClusterId,
       ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
       ad.help_url AS HelpUrl, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
       ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
       ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
       ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition AS ad
WHERE ad.cluster_id = @clusterId
  AND ad.enabled = 1";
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
SELECT ad.definition_id AS DefinitionId, ad.alert_source AS AlertSource, ad.cluster_id AS ClusterId,
       ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
       ad.help_url AS HelpUrl, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
       ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
       ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
       ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition AS ad
WHERE ad.definition_name = @definitionName
  AND ad.cluster_id = @clusterId";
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
SELECT ad.definition_id AS DefinitionId, ad.alert_source AS AlertSource, ad.cluster_id AS ClusterId,
       ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
       ad.help_url AS HelpUrl, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
       ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
       ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
       ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition AS ad
WHERE ad.service_name = @serviceName
  AND ad.cluster_id = @clusterId";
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
SELECT ad.definition_id AS DefinitionId, ad.alert_source AS AlertSource, ad.cluster_id AS ClusterId,
       ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
       ad.help_url AS HelpUrl, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
       ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
       ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
       ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition AS ad
WHERE ad.service_name = @serviceName
  AND ad.component_name = @componentName
  AND ad.cluster_id = @clusterId";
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
SELECT ad.definition_id AS DefinitionId, ad.alert_source AS AlertSource, ad.cluster_id AS ClusterId,
       ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
       ad.help_url AS HelpUrl, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
       ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
       ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
       ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition AS ad
WHERE ad.definition_id IN @definitionIds";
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
SELECT ad.definition_id AS DefinitionId, ad.alert_source AS AlertSource, ad.cluster_id AS ClusterId,
       ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
       ad.help_url AS HelpUrl, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
       ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
       ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
       ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition AS ad
WHERE ad.cluster_id = @clusterId
  AND ad.source_type = @sourceType";
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId, sourceType }).ToList();
    }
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
SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName,
       ag.is_default AS IsDefault, ag.service_name AS ServiceName
FROM [{{schema}}].alert_group AS ag";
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
SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName,
       ag.is_default AS IsDefault, ag.service_name AS ServiceName
FROM [{{schema}}].alert_group AS ag
WHERE ag.cluster_id = @clusterId";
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
SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName,
       ag.is_default AS IsDefault, ag.service_name AS ServiceName
FROM [{{schema}}].alert_group AS ag
WHERE ag.group_name = @groupName
  AND ag.cluster_id = @clusterId";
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
SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName,
       ag.is_default AS IsDefault, ag.service_name AS ServiceName
FROM [{{schema}}].alert_group AS ag
WHERE ag.cluster_id = @clusterId
  AND ag.service_name = @serviceName
  AND ag.is_default = 1";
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
SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName,
       ag.is_default AS IsDefault, ag.service_name AS ServiceName
FROM [{{schema}}].alert_group AS ag
WHERE ag.group_id IN @groupIds";
        return connection.Query<AlertGroupEntity>(sql, new { groupIds }).ToList();
    }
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
SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel,
       ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp,
       ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName,
       ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
FROM [{{schema}}].alert_history AS ah";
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
SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel,
       ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp,
       ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName,
       ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
FROM [{{schema}}].alert_history AS ah
WHERE ah.cluster_id = @clusterId";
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
SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel,
       ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp,
       ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName,
       ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
FROM [{{schema}}].alert_history AS ah
WHERE ah.cluster_id = @clusterId
  AND ah.alert_state IN @alertStates";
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
SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel,
       ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp,
       ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName,
       ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
FROM [{{schema}}].alert_history AS ah
WHERE ah.cluster_id = @clusterId
  AND ah.alert_timestamp BETWEEN @startDate AND @endDate";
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
SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel,
       ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp,
       ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName,
       ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
FROM [{{schema}}].alert_history AS ah
WHERE ah.cluster_id = @clusterId
  AND ah.alert_timestamp <= @beforeDate";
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
SELECT ah.alert_id AS AlertId
FROM [{{schema}}].alert_history AS ah
WHERE ah.cluster_id = @clusterId
  AND ah.alert_timestamp <= @beforeDate";
        return connection.Query(sql, new { clusterId, beforeDate }).ToList();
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
SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel,
       ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp,
       ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName,
       ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
FROM [{{schema}}].alert_history AS ah
WHERE ah.cluster_id = @clusterId
  AND ah.alert_timestamp >= @afterDate";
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
SELECT ah.alert_id AS AlertId
FROM [{{schema}}].alert_history AS ah
WHERE ah.alert_definition_id = @definitionId
ORDER BY ah.alert_id";
        return connection.Query(sql, new { definitionId }).ToList();
    }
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
SELECT notice.notification_id AS NotificationId, notice.notify_state AS NotifyState, notice.uuid AS Uuid,
       notice.history_id AS HistoryId, notice.target_id AS TargetId
FROM [{{schema}}].alert_notice AS notice";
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
SELECT notice.notification_id AS NotificationId, notice.notify_state AS NotifyState, notice.uuid AS Uuid,
       notice.history_id AS HistoryId, notice.target_id AS TargetId
FROM [{{schema}}].alert_notice AS notice
WHERE notice.notify_state = @notifyState
ORDER BY notice.notification_id";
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
SELECT notice.notification_id AS NotificationId, notice.notify_state AS NotifyState, notice.uuid AS Uuid,
       notice.history_id AS HistoryId, notice.target_id AS TargetId
FROM [{{schema}}].alert_notice AS notice
WHERE notice.uuid = @uuid";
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
SELECT notice.notification_id AS NotificationId, notice.notify_state AS NotifyState, notice.uuid AS Uuid,
       notice.history_id AS HistoryId, notice.target_id AS TargetId
FROM [{{schema}}].alert_notice AS notice
WHERE notice.history_id IN @historyIds";
        return connection.Query<AlertNoticeEntity>(sql, new { historyIds }).ToList();
    }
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
SELECT t.target_id AS TargetId, t.target_name AS TargetName, t.notification_type AS NotificationType,
       t.properties AS Properties, t.description AS Description, t.is_global AS IsGlobal,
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
SELECT t.target_id AS TargetId, t.target_name AS TargetName, t.notification_type AS NotificationType,
       t.properties AS Properties, t.description AS Description, t.is_global AS IsGlobal,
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
SELECT t.target_id AS TargetId, t.target_name AS TargetName, t.notification_type AS NotificationType,
       t.properties AS Properties, t.description AS Description, t.is_global AS IsGlobal,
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
SELECT t.target_id AS TargetId, t.target_name AS TargetName, t.notification_type AS NotificationType,
       t.properties AS Properties, t.description AS Description, t.is_global AS IsGlobal,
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
  "model": "Claude (Anthropic); exact model version not identified by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace of the input (org.apache.ambari.server.orm.entities) is kept as the C# namespace of all entity and query files.",
    "Entity classes contain only the columns of their tables; relationship fields (alertHistory, alertDefinition, alertGroups, alertTargets, alertNotices, alertGroups) are not mapped because Dapper returns flat rows and the JPQL queries return only the root entity.",
    "Entity property names are the PascalCase column names (for example alert_source becomes AlertSource, help_url becomes HelpUrl); property types follow the SQL Server column types: BIGINT as long, INTEGER as int, SMALLINT as short, NOT NULL VARCHAR/TEXT as string with an empty default, nullable VARCHAR/TEXT as string?.",
    "Dapper does not match underscores, so every SELECT column is aliased to its property name with AS.",
    "Java boxed Long/Integer/Short fields of NOT NULL columns are translated to non-nullable value types; the Java field types are otherwise ignored.",
    "Each named query becomes one static class named after the entity and the query name joined by an underscore, with a method named after the query name, so the names of the queries are kept.",
    "Each JPQL implicit join through a single-valued association is an INNER JOIN, which is the join EclipseLink generates for path expressions in WHERE; the foreign keys are NOT NULL and declared, so the inner join never removes a row that the source query would return.",
    "Where a path ends in the foreign-key column itself (AlertCurrentEntity.findByDefinitionId, alert.alertDefinition.definitionId) the join is omitted and the FK column is compared directly; the row set is the same.",
    "The JPQL IN parameters are translated to Dapper list expansion (IN @name). An empty collection, which Dapper expands to a query that matches no row, is assumed to produce an empty result.",
    "String parameters are sent by Dapper as its default NVARCHAR, which is the same unicode behaviour as the JDBC default; DbString with IsAnsi was not used, so the comparisons against VARCHAR columns follow SQL Server's implicit conversion, which gives the same rows.",
    "Literal values of the JPQL (enabled = 1, is_default = 1, is_global = 1, d.enabled = 0) are kept as SQL literals.",
    "ORDER BY clauses of the JPQL are kept; the other queries have no ordering, as in the source.",
    "The EclipseLink query-results-cache hints of AlertDefinitionEntity.findByName are not translated; Dapper has no cache, so each call reads the database, which returns the same rows.",
    "EAGER fetches (AlertGroupEntity.alertTargets) and cascade settings do not change the rows returned by the root queries and are not translated.",
    "Queries that return a projection (findAllIdsInClusterBeforeDate, findHistoryIdsByDefinitionId) return List<dynamic> with a single column aliased AlertId.",
    "The table of the TableGenerator, ambari_sequences, is not an entity and has no query, so no class or file is produced for it; the sequence generation of the GeneratedValue annotations is not translated because no insert is in the input.",
    "Unique constraints, primary keys and foreign keys in the annotations have no effect on the queries and are not translated.",
    "The SQL uses the table alias names alert, d, h, ad, ag, ah, notice and t; none of them is a reserved word of SQL Server.",
    "The method parameters are named as the source parameters (clusterId, serviceName, inlist, alertStates, definitionIds, groupIds, historyIds, targetIds, and so on) and are passed with anonymous-type shorthand.",
    "The input's parameter inlist (AlertCurrentEntity.findByService) keeps its name; its type is IEnumerable<string> because scope is VARCHAR.",
    "Date parameters of the BETWEEN and comparison queries are typed long, because alert_timestamp is BIGINT.",
    "No repository, connection string, configuration or extra package is produced, as required."
  ]
}
```