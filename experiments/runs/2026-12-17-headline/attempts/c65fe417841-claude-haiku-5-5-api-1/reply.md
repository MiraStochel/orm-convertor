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

FILE: AlertCurrentEntity.findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindAll
{
    public static List<AlertCurrentEntity> FindAll(IDbConnection connection)
    {
        const string sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId, a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState, a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText, a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current a";
        return connection.Query<AlertCurrentEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByCluster
{
    public static List<AlertCurrentEntity> FindByCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId, a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState, a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText, a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current a
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
WHERE h.cluster_id = @clusterId";
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByDefinitionId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByDefinitionId
{
    public static List<AlertCurrentEntity> FindByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId, a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState, a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText, a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current a
INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = a.definition_id
WHERE d.definition_id = @definitionId";
        return connection.Query<AlertCurrentEntity>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByService.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByService
{
    public static List<AlertCurrentEntity> FindByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId, a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState, a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText, a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current a
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = h.alert_definition_id
WHERE h.cluster_id = @clusterId AND h.service_name = @serviceName AND d.scope IN @inlist";
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, serviceName, inlist }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByHostAndName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostAndName
{
    public static List<AlertCurrentEntity> FindByHostAndName(IDbConnection connection, long clusterId, string definitionName, string hostName)
    {
        const string sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId, a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState, a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText, a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current a
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = h.alert_definition_id
WHERE h.cluster_id = @clusterId AND d.definition_name = @definitionName AND h.host_name = @hostName";
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByNameAndNoHost.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByNameAndNoHost
{
    public static List<AlertCurrentEntity> FindByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        const string sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId, a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState, a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText, a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current a
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = h.alert_definition_id
WHERE h.cluster_id = @clusterId AND d.definition_name = @definitionName AND h.host_name IS NULL";
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByHostComponent.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostComponent
{
    public static List<AlertCurrentEntity> FindByHostComponent(IDbConnection connection, string serviceName, string componentName, string hostName)
    {
        const string sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId, a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState, a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText, a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current a
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
WHERE h.service_name = @serviceName AND h.component_name = @componentName AND h.host_name = @hostName";
        return connection.Query<AlertCurrentEntity>(sql, new { serviceName, componentName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByHost.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHost
{
    public static List<AlertCurrentEntity> FindByHost(IDbConnection connection, string hostName)
    {
        const string sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId, a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState, a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText, a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current a
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
WHERE h.host_name = @hostName";
        return connection.Query<AlertCurrentEntity>(sql, new { hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByServiceName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceName
{
    public static List<AlertCurrentEntity> FindByServiceName(IDbConnection connection, string serviceName)
    {
        const string sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId, a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState, a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText, a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current a
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
WHERE h.service_name = @serviceName";
        return connection.Query<AlertCurrentEntity>(sql, new { serviceName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findDisabled.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindDisabled
{
    public static List<AlertCurrentEntity> FindDisabled(IDbConnection connection)
    {
        const string sql = @"
SELECT a.alert_id AS AlertId, a.history_id AS HistoryId, a.definition_id AS DefinitionId, a.latest_timestamp AS LatestTimestamp, a.maintenance_state AS MaintenanceState, a.original_timestamp AS OriginalTimestamp, a.latest_text AS LatestText, a.occurrences AS Occurrences, a.firmness AS Firmness
FROM [{{schema}}].alert_current a
INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = a.definition_id
WHERE d.enabled = 0";
        return connection.Query<AlertCurrentEntity>(sql, new { }).ToList();
    }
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

FILE: AlertDefinitionEntity.findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAll
{
    public static List<AlertDefinitionEntity> FindAll(IDbConnection connection)
    {
        const string sql = @"
SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName, ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.enabled AS Enabled, ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType, ad.alert_source AS Source, ad.hash AS Hash, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition ad";
        return connection.Query<AlertDefinitionEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findAllInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllInCluster
{
    public static List<AlertDefinitionEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName, ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.enabled AS Enabled, ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType, ad.alert_source AS Source, ad.hash AS Hash, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition ad
WHERE ad.cluster_id = @clusterId";
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findAllEnabledInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllEnabledInCluster
{
    public static List<AlertDefinitionEntity> FindAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName, ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.enabled AS Enabled, ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType, ad.alert_source AS Source, ad.hash AS Hash, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition ad
WHERE ad.cluster_id = @clusterId AND ad.enabled = 1";
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByName
{
    public static List<AlertDefinitionEntity> FindByName(IDbConnection connection, string definitionName, long clusterId)
    {
        const string sql = @"
SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName, ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.enabled AS Enabled, ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType, ad.alert_source AS Source, ad.hash AS Hash, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition ad
WHERE ad.definition_name = @definitionName AND ad.cluster_id = @clusterId";
        return connection.Query<AlertDefinitionEntity>(sql, new { definitionName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findByService.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByService
{
    public static List<AlertDefinitionEntity> FindByService(IDbConnection connection, string serviceName, long clusterId)
    {
        const string sql = @"
SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName, ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.enabled AS Enabled, ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType, ad.alert_source AS Source, ad.hash AS Hash, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition ad
WHERE ad.service_name = @serviceName AND ad.cluster_id = @clusterId";
        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findByServiceAndComponent.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceAndComponent
{
    public static List<AlertDefinitionEntity> FindByServiceAndComponent(IDbConnection connection, string serviceName, string componentName, long clusterId)
    {
        const string sql = @"
SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName, ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.enabled AS Enabled, ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType, ad.alert_source AS Source, ad.hash AS Hash, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition ad
WHERE ad.service_name = @serviceName AND ad.component_name = @componentName AND ad.cluster_id = @clusterId";
        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, componentName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findByIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByIds
{
    public static List<AlertDefinitionEntity> FindByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        const string sql = @"
SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName, ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.enabled AS Enabled, ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType, ad.alert_source AS Source, ad.hash AS Hash, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition ad
WHERE ad.definition_id IN @definitionIds";
        return connection.Query<AlertDefinitionEntity>(sql, new { definitionIds }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findBySourceType.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindBySourceType
{
    public static List<AlertDefinitionEntity> FindBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        const string sql = @"
SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName, ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.enabled AS Enabled, ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType, ad.alert_source AS Source, ad.hash AS Hash, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM [{{schema}}].alert_definition ad
WHERE ad.cluster_id = @clusterId AND ad.source_type = @sourceType";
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

FILE: AlertGroupEntity.findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAll
{
    public static List<AlertGroupEntity> FindAll(IDbConnection connection)
    {
        const string sql = @"
SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName, ag.is_default AS IsDefault, ag.service_name AS ServiceName
FROM [{{schema}}].alert_group ag";
        return connection.Query<AlertGroupEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertGroupEntity.findAllInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllInCluster
{
    public static List<AlertGroupEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName, ag.is_default AS IsDefault, ag.service_name AS ServiceName
FROM [{{schema}}].alert_group ag
WHERE ag.cluster_id = @clusterId";
        return connection.Query<AlertGroupEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntity.findByNameInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByNameInCluster
{
    public static List<AlertGroupEntity> FindByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        const string sql = @"
SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName, ag.is_default AS IsDefault, ag.service_name AS ServiceName
FROM [{{schema}}].alert_group ag
WHERE ag.group_name = @groupName AND ag.cluster_id = @clusterId";
        return connection.Query<AlertGroupEntity>(sql, new { groupName, clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntity.findServiceDefaultGroup.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindServiceDefaultGroup
{
    public static List<AlertGroupEntity> FindServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
    {
        const string sql = @"
SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName, ag.is_default AS IsDefault, ag.service_name AS ServiceName
FROM [{{schema}}].alert_group ag
WHERE ag.cluster_id = @clusterId AND ag.service_name = @serviceName AND ag.is_default = 1";
        return connection.Query<AlertGroupEntity>(sql, new { clusterId, serviceName }).ToList();
    }
}
```

FILE: AlertGroupEntity.findByIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByIds
{
    public static List<AlertGroupEntity> FindByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        const string sql = @"
SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName, ag.is_default AS IsDefault, ag.service_name AS ServiceName
FROM [{{schema}}].alert_group ag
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

FILE: AlertHistoryEntity.findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAll
{
    public static List<AlertHistoryEntity> FindAll(IDbConnection connection)
    {
        const string sql = @"
SELECT h.alert_id AS AlertId, h.cluster_id AS ClusterId, h.alert_definition_id AS AlertDefinitionId, h.service_name AS ServiceName, h.component_name AS ComponentName, h.host_name AS HostName, h.alert_instance AS AlertInstance, h.alert_timestamp AS AlertTimestamp, h.alert_label AS AlertLabel, h.alert_state AS AlertState, h.alert_text AS AlertText
FROM [{{schema}}].alert_history h";
        return connection.Query<AlertHistoryEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInCluster
{
    public static List<AlertHistoryEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
SELECT h.alert_id AS AlertId, h.cluster_id AS ClusterId, h.alert_definition_id AS AlertDefinitionId, h.service_name AS ServiceName, h.component_name AS ComponentName, h.host_name AS HostName, h.alert_instance AS AlertInstance, h.alert_timestamp AS AlertTimestamp, h.alert_label AS AlertLabel, h.alert_state AS AlertState, h.alert_text AS AlertText
FROM [{{schema}}].alert_history h
WHERE h.cluster_id = @clusterId";
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterWithState.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterWithState
{
    public static List<AlertHistoryEntity> FindAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        const string sql = @"
SELECT h.alert_id AS AlertId, h.cluster_id AS ClusterId, h.alert_definition_id AS AlertDefinitionId, h.service_name AS ServiceName, h.component_name AS ComponentName, h.host_name AS HostName, h.alert_instance AS AlertInstance, h.alert_timestamp AS AlertTimestamp, h.alert_label AS AlertLabel, h.alert_state AS AlertState, h.alert_text AS AlertText
FROM [{{schema}}].alert_history h
WHERE h.cluster_id = @clusterId AND h.alert_state IN @alertStates";
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, alertStates }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBetweenDates
{
    public static List<AlertHistoryEntity> FindAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        const string sql = @"
SELECT h.alert_id AS AlertId, h.cluster_id AS ClusterId, h.alert_definition_id AS AlertDefinitionId, h.service_name AS ServiceName, h.component_name AS ComponentName, h.host_name AS HostName, h.alert_instance AS AlertInstance, h.alert_timestamp AS AlertTimestamp, h.alert_label AS AlertLabel, h.alert_state AS AlertState, h.alert_text AS AlertText
FROM [{{schema}}].alert_history h
WHERE h.cluster_id = @clusterId AND h.alert_timestamp BETWEEN @startDate AND @endDate";
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, startDate, endDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBeforeDate
{
    public static List<AlertHistoryEntity> FindAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = @"
SELECT h.alert_id AS AlertId, h.cluster_id AS ClusterId, h.alert_definition_id AS AlertDefinitionId, h.service_name AS ServiceName, h.component_name AS ComponentName, h.host_name AS HostName, h.alert_instance AS AlertInstance, h.alert_timestamp AS AlertTimestamp, h.alert_label AS AlertLabel, h.alert_state AS AlertState, h.alert_text AS AlertText
FROM [{{schema}}].alert_history h
WHERE h.cluster_id = @clusterId AND h.alert_timestamp <= @beforeDate";
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllIdsInClusterBeforeDate
{
    public static List<dynamic> FindAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = @"
SELECT h.alert_id AS AlertId
FROM [{{schema}}].alert_history h
WHERE h.cluster_id = @clusterId AND h.alert_timestamp <= @beforeDate";
        return connection.Query<dynamic>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterAfterDate
{
    public static List<AlertHistoryEntity> FindAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        const string sql = @"
SELECT h.alert_id AS AlertId, h.cluster_id AS ClusterId, h.alert_definition_id AS AlertDefinitionId, h.service_name AS ServiceName, h.component_name AS ComponentName, h.host_name AS HostName, h.alert_instance AS AlertInstance, h.alert_timestamp AS AlertTimestamp, h.alert_label AS AlertLabel, h.alert_state AS AlertState, h.alert_text AS AlertText
FROM [{{schema}}].alert_history h
WHERE h.cluster_id = @clusterId AND h.alert_timestamp >= @afterDate";
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, afterDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindHistoryIdsByDefinitionId
{
    public static List<dynamic> FindHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = @"
SELECT h.alert_id AS AlertId
FROM [{{schema}}].alert_history h
WHERE h.alert_definition_id = @definitionId
ORDER BY h.alert_id";
        return connection.Query<dynamic>(sql, new { definitionId }).ToList();
    }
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

FILE: AlertNoticeEntity.findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindAll
{
    public static List<AlertNoticeEntity> FindAll(IDbConnection connection)
    {
        const string sql = @"
SELECT n.notification_id AS NotificationId, n.target_id AS TargetId, n.history_id AS HistoryId, n.notify_state AS NotifyState, n.uuid AS Uuid
FROM [{{schema}}].alert_notice n";
        return connection.Query<AlertNoticeEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertNoticeEntity.findByState.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByState
{
    public static List<AlertNoticeEntity> FindByState(IDbConnection connection, string notifyState)
    {
        const string sql = @"
SELECT n.notification_id AS NotificationId, n.target_id AS TargetId, n.history_id AS HistoryId, n.notify_state AS NotifyState, n.uuid AS Uuid
FROM [{{schema}}].alert_notice n
WHERE n.notify_state = @notifyState
ORDER BY n.notification_id";
        return connection.Query<AlertNoticeEntity>(sql, new { notifyState }).ToList();
    }
}
```

FILE: AlertNoticeEntity.findByUuid.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByUuid
{
    public static List<AlertNoticeEntity> FindByUuid(IDbConnection connection, string uuid)
    {
        const string sql = @"
SELECT n.notification_id AS NotificationId, n.target_id AS TargetId, n.history_id AS HistoryId, n.notify_state AS NotifyState, n.uuid AS Uuid
FROM [{{schema}}].alert_notice n
WHERE n.uuid = @uuid";
        return connection.Query<AlertNoticeEntity>(sql, new { uuid }).ToList();
    }
}
```

FILE: AlertNoticeEntity.findByHistoryIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByHistoryIds
{
    public static List<AlertNoticeEntity> FindByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        const string sql = @"
SELECT n.notification_id AS NotificationId, n.target_id AS TargetId, n.history_id AS HistoryId, n.notify_state AS NotifyState, n.uuid AS Uuid
FROM [{{schema}}].alert_notice n
WHERE n.history_id IN @historyIds";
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
    public string? Description { get; set; }
    public string NotificationType { get; set; } = string.Empty;
    public string? Properties { get; set; }
    public string TargetName { get; set; } = string.Empty;
    public short IsGlobal { get; set; }
    public short IsEnabled { get; set; }
}
```

FILE: AlertTargetEntity.findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAll
{
    public static List<AlertTargetEntity> FindAll(IDbConnection connection)
    {
        const string sql = @"
SELECT t.target_id AS TargetId, t.description AS Description, t.notification_type AS NotificationType, t.properties AS Properties, t.target_name AS TargetName, t.is_global AS IsGlobal, t.is_enabled AS IsEnabled
FROM [{{schema}}].alert_target t";
        return connection.Query<AlertTargetEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertTargetEntity.findAllGlobal.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllGlobal
{
    public static List<AlertTargetEntity> FindAllGlobal(IDbConnection connection)
    {
        const string sql = @"
SELECT t.target_id AS TargetId, t.description AS Description, t.notification_type AS NotificationType, t.properties AS Properties, t.target_name AS TargetName, t.is_global AS IsGlobal, t.is_enabled AS IsEnabled
FROM [{{schema}}].alert_target t
WHERE t.is_global = 1";
        return connection.Query<AlertTargetEntity>(sql, new { }).ToList();
    }
}
```

FILE: AlertTargetEntity.findByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByName
{
    public static List<AlertTargetEntity> FindByName(IDbConnection connection, string targetName)
    {
        const string sql = @"
SELECT t.target_id AS TargetId, t.description AS Description, t.notification_type AS NotificationType, t.properties AS Properties, t.target_name AS TargetName, t.is_global AS IsGlobal, t.is_enabled AS IsEnabled
FROM [{{schema}}].alert_target t
WHERE t.target_name = @targetName";
        return connection.Query<AlertTargetEntity>(sql, new { targetName }).ToList();
    }
}
```

FILE: AlertTargetEntity.findByIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByIds
{
    public static List<AlertTargetEntity> FindByIds(IDbConnection connection, IEnumerable<long> targetIds)
    {
        const string sql = @"
SELECT t.target_id AS TargetId, t.description AS Description, t.notification_type AS NotificationType, t.properties AS Properties, t.target_name AS TargetName, t.is_global AS IsGlobal, t.is_enabled AS IsEnabled
FROM [{{schema}}].alert_target t
WHERE t.target_id IN @targetIds";
        return connection.Query<AlertTargetEntity>(sql, new { targetIds }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The 10 read-only named queries of AlertCurrentEntity, 8 of AlertDefinitionEntity, 5 of AlertGroupEntity, 8 of AlertHistoryEntity, 4 of AlertNoticeEntity and 4 of AlertTargetEntity are translated, one query file each (39 query files).",
    "Left out, as the excerpt's own notes say: the bulk deletes AlertCurrentEntity.removeByHistoryId, removeByHistoryIds and removeByDefinitionId; AlertHistoryEntity.removeByDefinitionId and removeInClusterBeforeDate; AlertNoticeEntity.removeByHistoryIds. Also left out: AlertDefinitionEntity.findByServiceMaster (names an enum constant by its Java path) and AlertGroupEntity.findByAssociatedDefinition (MEMBER OF over an entity). The excerpt does not say these two are bulk writes, so I did not translate them, since the source text does not give a read form.",
    "Namespace: the Java package org.apache.ambari.server.orm.entities is kept as the C# namespace of every file, written as is (valid C# identifiers).",
    "Entity class names and query method names keep the input spelling; query method names are the JPQL names in PascalCase (findAll -> FindAll). Each query class is named <Entity><QueryName> with the query name in PascalCase; file names are <Entity>.<queryName>.cs.",
    "Property names keep the Java property names in PascalCase (alertId -> AlertId, helpURL -> HelpURL, source -> Source). Dapper does not map snake_case columns to these names by itself, so each SELECT aliases every column with AS to the property name; no global Dapper type-map setting is used.",
    "Property types follow the database columns of the given DDL: BIGINT -> long, INTEGER -> int, SMALLINT -> short, VARCHAR and TEXT -> string. NOT NULL columns are non-nullable strings initialised to string.Empty; nullable columns are string?.",
    "Entity properties are only the scalar columns of each entity's own table. Association properties (alertHistory, alertDefinition, alertTarget, alertGroups, alertNotices, alertDefinitions, alertTargets, clusterEntity) are not mapped, because they are not columns and Dapper does not load them. AlertNoticeEntity keeps TargetId because its JoinColumn target_id is a column the entity reads.",
    "Enum-typed columns (maintenanceState, firmness, scope, sourceType, alertState, notifyState) are strings as the input rewrote them, so they map to string properties and the SQL compares the stored constant names.",
    "Each JPQL path through an association is an INNER JOIN to the target table on the join column (alert_current.history_id = alert_history.alert_id, alert_current.definition_id = alert_definition.definition_id, alert_history.alert_definition_id = alert_definition.definition_id). The joined columns are used only in WHERE clauses, and the selected columns are always the entity's own table.",
    "Queries returning a projection (AlertHistoryEntity.findAllIdsInClusterBeforeDate and findHistoryIdsByDefinitionId) return List<dynamic> through Query<dynamic>, with the column aliased AlertId.",
    "JPQL IN parameters are written as SQL 'IN @name' and passed as IEnumerable<T>; Dapper expands the list. An empty list gives no rows, as JPQL IN does.",
    "Named parameters are written as @name, and the anonymous object uses the method parameter names, so each parameter has the name the source query gives it.",
    "EclipseLink query-results-cache hints on AlertDefinitionEntity.findByName are not translated: Dapper has no cache, and the rows returned from the database are the same.",
    "The EAGER many-to-many association alertTargets of AlertGroupEntity and the EAGER alertGroups of AlertTargetEntity are not loaded; the translated queries return only the rows of the entity's own table.",
    "ORDER BY clauses are kept where the JPQL has them (AlertNoticeEntity.findByState, AlertHistoryEntity.findHistoryIdsByDefinitionId); other queries have no ORDER BY, as in the source.",
    "The schema placeholder {{schema}} is written in every table reference, as [{{schema}}].table_name, in every query text.",
    "The table alert_group_target, alert_grouping and alert_target_states are not read by any translated query, so no file maps them.",
    "Nothing is written to the database: all translated queries are read-only SELECT statements."
  ]
}
```