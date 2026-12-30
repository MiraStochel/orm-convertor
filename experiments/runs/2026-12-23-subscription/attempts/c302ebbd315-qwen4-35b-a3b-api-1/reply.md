FILE: AlertCurrentEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.alert_current
namespace org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity
{
    public long? AlertId { get; set; }

    public long? HistoryId { get; set; }

    public long? DefinitionId { get; set; }

    public long? LatestTimestamp { get; set; }

    public string? MaintenanceState { get; set; }

    public long? OriginalTimestamp { get; set; }

    public string? LatestText { get; set; }

    public long? Occurrences { get; set; }

    public string? Firmness { get; set; }
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.alert_definition
namespace org.apache.ambari.server.orm.entities;

public class AlertDefinitionEntity
{
    public long? DefinitionId { get; set; }

    public string? Source { get; set; }

    public long? ClusterId { get; set; }

    public string? ComponentName { get; set; }

    public string? DefinitionName { get; set; }

    public string? Label { get; set; }

    public string? HelpURL { get; set; }

    public string? Description { get; set; }

    public string? Scope { get; set; }

    public short? Enabled { get; set; }

    public string? Hash { get; set; }

    public int? ScheduleInterval { get; set; }

    public string? ServiceName { get; set; }

    public string? SourceType { get; set; }

    public short? IgnoreHost { get; set; }

    public int? RepeatTolerance { get; set; }

    public short? RepeatToleranceEnabled { get; set; }
}
```

FILE: AlertGroupEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.alert_group
namespace org.apache.ambari.server.orm.entities;

public class AlertGroupEntity
{
    public long? GroupId { get; set; }

    public long? ClusterId { get; set; }

    public string? GroupName { get; set; }

    public short? IsDefault { get; set; }

    public string? ServiceName { get; set; }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.alert_history
namespace org.apache.ambari.server.orm.entities;

public class AlertHistoryEntity
{
    public long? AlertId { get; set; }

    public string? AlertInstance { get; set; }

    public string? AlertLabel { get; set; }

    public string? AlertState { get; set; }

    public string? AlertText { get; set; }

    public long? AlertTimestamp { get; set; }

    public long? ClusterId { get; set; }

    public string? ComponentName { get; set; }

    public string? HostName { get; set; }

    public string? ServiceName { get; set; }

    public long? AlertDefinitionId { get; set; }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.alert_notice
namespace org.apache.ambari.server.orm.entities;

public class AlertNoticeEntity
{
    public long? NotificationId { get; set; }

    public string? NotifyState { get; set; }

    public string? Uuid { get; set; }

    public long? HistoryId { get; set; }

    public long? TargetId { get; set; }
}
```

FILE: AlertTargetEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.alert_target
namespace org.apache.ambari.server.orm.entities;

public class AlertTargetEntity
{
    public long? TargetId { get; set; }

    public string? Description { get; set; }

    public string? NotificationType { get; set; }

    public string? Properties { get; set; }

    public string? TargetName { get; set; }

    public short? IsGlobal { get; set; }

    public short? IsEnabled { get; set; }
}
```

FILE: AlertCurrentEntityFindAll.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindAll
{
    public static List<AlertCurrentEntity> findAll(IDbConnection connection)
    {
        const string sql = "SELECT alert.alert_id AS AlertId, alert.history_id AS HistoryId, alert.definition_id AS DefinitionId, alert.latest_timestamp AS LatestTimestamp, alert.maintenance_state AS MaintenanceState, alert.original_timestamp AS OriginalTimestamp, alert.latest_text AS LatestText, alert.occurrences AS Occurrences, alert.firmness AS Firmness FROM {{schema}}.alert_current alert";
        return connection.Query<AlertCurrentEntity>(sql, new { }).ToList();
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
    public static List<AlertCurrentEntity> findByCluster(IDbConnection connection, long clusterId)
    {
        const string sql = "SELECT alert.alert_id AS AlertId, alert.history_id AS HistoryId, alert.definition_id AS DefinitionId, alert.latest_timestamp AS LatestTimestamp, alert.maintenance_state AS MaintenanceState, alert.original_timestamp AS OriginalTimestamp, alert.latest_text AS LatestText, alert.occurrences AS Occurrences, alert.firmness AS Firmness FROM {{schema}}.alert_current alert INNER JOIN {{schema}}.alert_history alertHistory ON alertHistory.alert_id = alert.history_id WHERE alertHistory.cluster_id = @clusterId";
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
    public static List<AlertCurrentEntity> findByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = "SELECT alert.alert_id AS AlertId, alert.history_id AS HistoryId, alert.definition_id AS DefinitionId, alert.latest_timestamp AS LatestTimestamp, alert.maintenance_state AS MaintenanceState, alert.original_timestamp AS OriginalTimestamp, alert.latest_text AS LatestText, alert.occurrences AS Occurrences, alert.firmness AS Firmness FROM {{schema}}.alert_current alert WHERE alert.definition_id = @definitionId";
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
    public static List<AlertCurrentEntity> findByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string sql = "SELECT alert.alert_id AS AlertId, alert.history_id AS HistoryId, alert.definition_id AS DefinitionId, alert.latest_timestamp AS LatestTimestamp, alert.maintenance_state AS MaintenanceState, alert.original_timestamp AS OriginalTimestamp, alert.latest_text AS LatestText, alert.occurrences AS Occurrences, alert.firmness AS Firmness FROM {{schema}}.alert_current alert INNER JOIN {{schema}}.alert_history alertHistory ON alertHistory.alert_id = alert.history_id INNER JOIN {{schema}}.alert_definition alertDefinition ON alertDefinition.definition_id = alert.definition_id WHERE alertHistory.cluster_id = @clusterId AND alertHistory.service_name = @serviceName AND alertDefinition.scope IN @inlist";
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
    public static List<AlertCurrentEntity> findByHostAndName(IDbConnection connection, long clusterId, string definitionName, string hostName)
    {
        const string sql = "SELECT alert.alert_id AS AlertId, alert.history_id AS HistoryId, alert.definition_id AS DefinitionId, alert.latest_timestamp AS LatestTimestamp, alert.maintenance_state AS MaintenanceState, alert.original_timestamp AS OriginalTimestamp, alert.latest_text AS LatestText, alert.occurrences AS Occurrences, alert.firmness AS Firmness FROM {{schema}}.alert_current alert INNER JOIN {{schema}}.alert_history alertHistory ON alertHistory.alert_id = alert.history_id INNER JOIN {{schema}}.alert_definition alertDefinition ON alertDefinition.definition_id = alert.definition_id WHERE alertHistory.cluster_id = @clusterId AND alertDefinition.definition_name = @definitionName AND alertHistory.host_name = @hostName";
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
    public static List<AlertCurrentEntity> findByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        const string sql = "SELECT alert.alert_id AS AlertId, alert.history_id AS HistoryId, alert.definition_id AS DefinitionId, alert.latest_timestamp AS LatestTimestamp, alert.maintenance_state AS MaintenanceState, alert.original_timestamp AS OriginalTimestamp, alert.latest_text AS LatestText, alert.occurrences AS Occurrences, alert.firmness AS Firmness FROM {{schema}}.alert_current alert INNER JOIN {{schema}}.alert_history alertHistory ON alertHistory.alert_id = alert.history_id INNER JOIN {{schema}}.alert_definition alertDefinition ON alertDefinition.definition_id = alert.definition_id WHERE alertHistory.cluster_id = @clusterId AND alertDefinition.definition_name = @definitionName AND alertHistory.host_name IS NULL";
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
    public static List<AlertCurrentEntity> findByHostComponent(IDbConnection connection, string serviceName, string componentName, string hostName)
    {
        const string sql = "SELECT alert.alert_id AS AlertId, alert.history_id AS HistoryId, alert.definition_id AS DefinitionId, alert.latest_timestamp AS LatestTimestamp, alert.maintenance_state AS MaintenanceState, alert.original_timestamp AS OriginalTimestamp, alert.latest_text AS LatestText, alert.occurrences AS Occurrences, alert.firmness AS Firmness FROM {{schema}}.alert_current alert INNER JOIN {{schema}}.alert_history alertHistory ON alertHistory.alert_id = alert.history_id WHERE alertHistory.service_name = @serviceName AND alertHistory.component_name = @componentName AND alertHistory.host_name = @hostName";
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
    public static List<AlertCurrentEntity> findByHost(IDbConnection connection, string hostName)
    {
        const string sql = "SELECT alert.alert_id AS AlertId, alert.history_id AS HistoryId, alert.definition_id AS DefinitionId, alert.latest_timestamp AS LatestTimestamp, alert.maintenance_state AS MaintenanceState, alert.original_timestamp AS OriginalTimestamp, alert.latest_text AS LatestText, alert.occurrences AS Occurrences, alert.firmness AS Firmness FROM {{schema}}.alert_current alert INNER JOIN {{schema}}.alert_history alertHistory ON alertHistory.alert_id = alert.history_id WHERE alertHistory.host_name = @hostName";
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
    public static List<AlertCurrentEntity> findByServiceName(IDbConnection connection, string serviceName)
    {
        const string sql = "SELECT alert.alert_id AS AlertId, alert.history_id AS HistoryId, alert.definition_id AS DefinitionId, alert.latest_timestamp AS LatestTimestamp, alert.maintenance_state AS MaintenanceState, alert.original_timestamp AS OriginalTimestamp, alert.latest_text AS LatestText, alert.occurrences AS Occurrences, alert.firmness AS Firmness FROM {{schema}}.alert_current alert INNER JOIN {{schema}}.alert_history alertHistory ON alertHistory.alert_id = alert.history_id WHERE alertHistory.service_name = @serviceName";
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
    public static List<AlertCurrentEntity> findDisabled(IDbConnection connection)
    {
        const string sql = "SELECT alert.alert_id AS AlertId, alert.history_id AS HistoryId, alert.definition_id AS DefinitionId, alert.latest_timestamp AS LatestTimestamp, alert.maintenance_state AS MaintenanceState, alert.original_timestamp AS OriginalTimestamp, alert.latest_text AS LatestText, alert.occurrences AS Occurrences, alert.firmness AS Firmness FROM {{schema}}.alert_current alert INNER JOIN {{schema}}.alert_definition alertDefinition ON alertDefinition.definition_id = alert.definition_id WHERE alertDefinition.enabled = 0";
        return connection.Query<AlertCurrentEntity>(sql, new { }).ToList();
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
    public static List<AlertDefinitionEntity> findAll(IDbConnection connection)
    {
        const string sql = "SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled FROM {{schema}}.alert_definition ad";
        return connection.Query<AlertDefinitionEntity>(sql, new { }).ToList();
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
    public static List<AlertDefinitionEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = "SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled FROM {{schema}}.alert_definition ad WHERE ad.cluster_id = @clusterId";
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
    public static List<AlertDefinitionEntity> findAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = "SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled FROM {{schema}}.alert_definition ad WHERE ad.cluster_id = @clusterId AND ad.enabled = 1";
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
    public static List<AlertDefinitionEntity> findByName(IDbConnection connection, string definitionName, long clusterId)
    {
        const string sql = "SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled FROM {{schema}}.alert_definition ad WHERE ad.definition_name = @definitionName AND ad.cluster_id = @clusterId";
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
    public static List<AlertDefinitionEntity> findByService(IDbConnection connection, string serviceName, long clusterId)
    {
        const string sql = "SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled FROM {{schema}}.alert_definition ad WHERE ad.service_name = @serviceName AND ad.cluster_id = @clusterId";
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
    public static List<AlertDefinitionEntity> findByServiceAndComponent(IDbConnection connection, string serviceName, string componentName, long clusterId)
    {
        const string sql = "SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled FROM {{schema}}.alert_definition ad WHERE ad.service_name = @serviceName AND ad.component_name = @componentName AND ad.cluster_id = @clusterId";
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
    public static List<AlertDefinitionEntity> findByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        const string sql = "SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled FROM {{schema}}.alert_definition ad WHERE ad.definition_id IN @definitionIds";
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
    public static List<AlertDefinitionEntity> findBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        const string sql = "SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled FROM {{schema}}.alert_definition ad WHERE ad.cluster_id = @clusterId AND ad.source_type = @sourceType";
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
    public static List<AlertGroupEntity> findAll(IDbConnection connection)
    {
        const string sql = "SELECT alertGroup.group_id AS GroupId, alertGroup.cluster_id AS ClusterId, alertGroup.group_name AS GroupName, alertGroup.is_default AS IsDefault, alertGroup.service_name AS ServiceName FROM {{schema}}.alert_group alertGroup";
        return connection.Query<AlertGroupEntity>(sql, new { }).ToList();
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
    public static List<AlertGroupEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = "SELECT alertGroup.group_id AS GroupId, alertGroup.cluster_id AS ClusterId, alertGroup.group_name AS GroupName, alertGroup.is_default AS IsDefault, alertGroup.service_name AS ServiceName FROM {{schema}}.alert_group alertGroup WHERE alertGroup.cluster_id = @clusterId";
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
    public static List<AlertGroupEntity> findByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        const string sql = "SELECT alertGroup.group_id AS GroupId, alertGroup.cluster_id AS ClusterId, alertGroup.group_name AS GroupName, alertGroup.is_default AS IsDefault, alertGroup.service_name AS ServiceName FROM {{schema}}.alert_group alertGroup WHERE alertGroup.group_name = @groupName AND alertGroup.cluster_id = @clusterId";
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
    public static List<AlertGroupEntity> findServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
    {
        const string sql = "SELECT alertGroup.group_id AS GroupId, alertGroup.cluster_id AS ClusterId, alertGroup.group_name AS GroupName, alertGroup.is_default AS IsDefault, alertGroup.service_name AS ServiceName FROM {{schema}}.alert_group alertGroup WHERE alertGroup.cluster_id = @clusterId AND alertGroup.service_name = @serviceName AND alertGroup.is_default = 1";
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
    public static List<AlertGroupEntity> findByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        const string sql = "SELECT alertGroup.group_id AS GroupId, alertGroup.cluster_id AS ClusterId, alertGroup.group_name AS GroupName, alertGroup.is_default AS IsDefault, alertGroup.service_name AS ServiceName FROM {{schema}}.alert_group alertGroup WHERE alertGroup.group_id IN @groupIds";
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
    public static List<AlertHistoryEntity> findAll(IDbConnection connection)
    {
        const string sql = "SELECT alertHistory.alert_id AS AlertId, alertHistory.alert_instance AS AlertInstance, alertHistory.alert_label AS AlertLabel, alertHistory.alert_state AS AlertState, alertHistory.alert_text AS AlertText, alertHistory.alert_timestamp AS AlertTimestamp, alertHistory.cluster_id AS ClusterId, alertHistory.component_name AS ComponentName, alertHistory.host_name AS HostName, alertHistory.service_name AS ServiceName, alertHistory.alert_definition_id AS AlertDefinitionId FROM {{schema}}.alert_history alertHistory";
        return connection.Query<AlertHistoryEntity>(sql, new { }).ToList();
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
    public static List<AlertHistoryEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = "SELECT alertHistory.alert_id AS AlertId, alertHistory.alert_instance AS AlertInstance, alertHistory.alert_label AS AlertLabel, alertHistory.alert_state AS AlertState, alertHistory.alert_text AS AlertText, alertHistory.alert_timestamp AS AlertTimestamp, alertHistory.cluster_id AS ClusterId, alertHistory.component_name AS ComponentName, alertHistory.host_name AS HostName, alertHistory.service_name AS ServiceName, alertHistory.alert_definition_id AS AlertDefinitionId FROM {{schema}}.alert_history alertHistory WHERE alertHistory.cluster_id = @clusterId";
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
    public static List<AlertHistoryEntity> findAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        const string sql = "SELECT alertHistory.alert_id AS AlertId, alertHistory.alert_instance AS AlertInstance, alertHistory.alert_label AS AlertLabel, alertHistory.alert_state AS AlertState, alertHistory.alert_text AS AlertText, alertHistory.alert_timestamp AS AlertTimestamp, alertHistory.cluster_id AS ClusterId, alertHistory.component_name AS ComponentName, alertHistory.host_name AS HostName, alertHistory.service_name AS ServiceName, alertHistory.alert_definition_id AS AlertDefinitionId FROM {{schema}}.alert_history alertHistory WHERE alertHistory.cluster_id = @clusterId AND alertHistory.alert_state IN @alertStates";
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
    public static List<AlertHistoryEntity> findAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        const string sql = "SELECT alertHistory.alert_id AS AlertId, alertHistory.alert_instance AS AlertInstance, alertHistory.alert_label AS AlertLabel, alertHistory.alert_state AS AlertState, alertHistory.alert_text AS AlertText, alertHistory.alert_timestamp AS AlertTimestamp, alertHistory.cluster_id AS ClusterId, alertHistory.component_name AS ComponentName, alertHistory.host_name AS HostName, alertHistory.service_name AS ServiceName, alertHistory.alert_definition_id AS AlertDefinitionId FROM {{schema}}.alert_history alertHistory WHERE alertHistory.cluster_id = @clusterId AND alertHistory.alert_timestamp BETWEEN @startDate AND @endDate";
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
    public static List<AlertHistoryEntity> findAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = "SELECT alertHistory.alert_id AS AlertId, alertHistory.alert_instance AS AlertInstance, alertHistory.alert_label AS AlertLabel, alertHistory.alert_state AS AlertState, alertHistory.alert_text AS AlertText, alertHistory.alert_timestamp AS AlertTimestamp, alertHistory.cluster_id AS ClusterId, alertHistory.component_name AS ComponentName, alertHistory.host_name AS HostName, alertHistory.service_name AS ServiceName, alertHistory.alert_definition_id AS AlertDefinitionId FROM {{schema}}.alert_history alertHistory WHERE alertHistory.cluster_id = @clusterId AND alertHistory.alert_timestamp <= @beforeDate";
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
    public static List<dynamic> findAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = "SELECT alertHistory.alert_id AS AlertId FROM {{schema}}.alert_history alertHistory WHERE alertHistory.cluster_id = @clusterId AND alertHistory.alert_timestamp <= @beforeDate";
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
    public static List<AlertHistoryEntity> findAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        const string sql = "SELECT alertHistory.alert_id AS AlertId, alertHistory.alert_instance AS AlertInstance, alertHistory.alert_label AS AlertLabel, alertHistory.alert_state AS AlertState, alertHistory.alert_text AS AlertText, alertHistory.alert_timestamp AS AlertTimestamp, alertHistory.cluster_id AS ClusterId, alertHistory.component_name AS ComponentName, alertHistory.host_name AS HostName, alertHistory.service_name AS ServiceName, alertHistory.alert_definition_id AS AlertDefinitionId FROM {{schema}}.alert_history alertHistory WHERE alertHistory.cluster_id = @clusterId AND alertHistory.alert_timestamp >= @afterDate";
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
    public static List<dynamic> findHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = "SELECT alertHistory.alert_id AS AlertId FROM {{schema}}.alert_history alertHistory WHERE alertHistory.alert_definition_id = @definitionId ORDER BY alertHistory.alert_id";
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
    public static List<AlertNoticeEntity> findAll(IDbConnection connection)
    {
        const string sql = "SELECT notice.notification_id AS NotificationId, notice.notify_state AS NotifyState, notice.uuid AS Uuid, notice.history_id AS HistoryId, notice.target_id AS TargetId FROM {{schema}}.alert_notice notice";
        return connection.Query<AlertNoticeEntity>(sql, new { }).ToList();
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
    public static List<AlertNoticeEntity> findByState(IDbConnection connection, string notifyState)
    {
        const string sql = "SELECT notice.notification_id AS NotificationId, notice.notify_state AS NotifyState, notice.uuid AS Uuid, notice.history_id AS HistoryId, notice.target_id AS TargetId FROM {{schema}}.alert_notice notice WHERE notice.notify_state = @notifyState ORDER BY notice.notification_id";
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
    public static List<AlertNoticeEntity> findByUuid(IDbConnection connection, string uuid)
    {
        const string sql = "SELECT notice.notification_id AS NotificationId, notice.notify_state AS NotifyState, notice.uuid AS Uuid, notice.history_id AS HistoryId, notice.target_id AS TargetId FROM {{schema}}.alert_notice notice WHERE notice.uuid = @uuid";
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
    public static List<AlertNoticeEntity> findByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        const string sql = "SELECT notice.notification_id AS NotificationId, notice.notify_state AS NotifyState, notice.uuid AS Uuid, notice.history_id AS HistoryId, notice.target_id AS TargetId FROM {{schema}}.alert_notice notice WHERE notice.history_id IN @historyIds";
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
    public static List<AlertTargetEntity> findAll(IDbConnection connection)
    {
        const string sql = "SELECT alertTarget.target_id AS TargetId, alertTarget.description AS Description, alertTarget.notification_type AS NotificationType, alertTarget.properties AS Properties, alertTarget.target_name AS TargetName, alertTarget.is_global AS IsGlobal, alertTarget.is_enabled AS IsEnabled FROM {{schema}}.alert_target alertTarget";
        return connection.Query<AlertTargetEntity>(sql, new { }).ToList();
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
    public static List<AlertTargetEntity> findAllGlobal(IDbConnection connection)
    {
        const string sql = "SELECT alertTarget.target_id AS TargetId, alertTarget.description AS Description, alertTarget.notification_type AS NotificationType, alertTarget.properties AS Properties, alertTarget.target_name AS TargetName, alertTarget.is_global AS IsGlobal, alertTarget.is_enabled AS IsEnabled FROM {{schema}}.alert_target alertTarget WHERE alertTarget.is_global = 1";
        return connection.Query<AlertTargetEntity>(sql, new { }).ToList();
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
    public static List<AlertTargetEntity> findByName(IDbConnection connection, string targetName)
    {
        const string sql = "SELECT alertTarget.target_id AS TargetId, alertTarget.description AS Description, alertTarget.notification_type AS NotificationType, alertTarget.properties AS Properties, alertTarget.target_name AS TargetName, alertTarget.is_global AS IsGlobal, alertTarget.is_enabled AS IsEnabled FROM {{schema}}.alert_target alertTarget WHERE alertTarget.target_name = @targetName";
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
    public static List<AlertTargetEntity> findByIds(IDbConnection connection, IEnumerable<long> targetIds)
    {
        const string sql = "SELECT alertTarget.target_id AS TargetId, alertTarget.description AS Description, alertTarget.notification_type AS NotificationType, alertTarget.properties AS Properties, alertTarget.target_name AS TargetName, alertTarget.is_global AS IsGlobal, alertTarget.is_enabled AS IsEnabled FROM {{schema}}.alert_target alertTarget WHERE alertTarget.target_id IN @targetIds";
        return connection.Query<AlertTargetEntity>(sql, new { targetIds }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Anthropic Claude (the assistant model running this conversation; exact version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the input package org.apache.ambari.server.orm.entities was used verbatim as the file-scoped C# namespace of every entity and query file, since all files are compiled together in one assembly.",
    "Each @NamedQuery became one query file with one public static class; the class is named after the full named-query name in PascalCase (e.g. AlertCurrentEntity.findAll -> class AlertCurrentEntityFindAll) because every file is compiled into the same assembly and class names must be unique, and the method keeps the query's own name (findAll, findByCluster, findDisabled, ...).",
    "Query parameters keep the JPQL parameter names (clusterId, definitionId, serviceName, inlist, definitionName, hostName, componentName, sourceType, groupName, groupIds, alertStates, startDate, endDate, beforeDate, afterDate, definitionIds, notifyState, uuid, historyIds, targetName, targetIds) and are bound as an anonymous object, as @name in the T-SQL.",
    "Entity properties keep the Java field/getter names (Source for alert_source, HelpURL for help_url, Uuid for uuid, IsDefault for is_default, ...); every SELECT lists the columns explicitly with 'AS <Property>' aliases so Dapper maps them without needing MatchNamesWithUnderscores.",
    "Property types follow the SQL Server column types rather than the widened Java types: bigint -> long?, INTEGER -> int?, SMALLINT -> short?, VARCHAR/TEXT -> string?; all properties are nullable. Thus AlertDefinitionEntity.Enabled and IgnoreHost are short? (SMALLINT columns) even though the Java fields are Integer.",
    "Navigation and collection associations (alertHistory, alertDefinition, alertGroups, alertDefinitions, alertTargets, alertNotices) are not materialized as properties; where a JPQL query filters through an association (alert.alertHistory.*, alert.alertDefinition.*) the query joins {{schema}}.alert_history and/or {{schema}}.alert_definition and still selects only the columns of the root entity's table.",
    "AlertNoticeEntity has no Java scalar for target_id (only the alertTarget association), so a TargetId property was added for that column, and it is selected by the AlertNotice queries; AlertCurrentEntity keeps HistoryId and DefinitionId because the Java entity declares those scalars.",
    "The two scalar projections (AlertHistoryEntity.findAllIdsInClusterBeforeDate and AlertHistoryEntity.findHistoryIdsByDefinitionId) return List<dynamic> as the brief requires for projections; each row is a single-column Dapper row keyed by AlertId.",
    "IN clauses (inlist, definitionIds, groupIds, alertStates, historyIds, targetIds) use Dapper's collection expansion (IN @param) and therefore require a non-empty collection, mirroring the behaviour of the JPQL IN :param form.",
    "No ORDER BY was added where the JPQL has none; the two queries whose JPQL orders results keep their ORDER BY (notification_id, alert_id). Row order is otherwise unspecified, as in the source.",
    "{{schema}} is written unbracketed as the schema prefix of every table reference in the SQL text; no attribute-based table mapping was added because Dapper needs none and the entities must stay plain classes.",
    "Java field initializers (maintenance_state = \"OFF\", occurrences = 1, firmness = \"HARD\", enabled = 1, scope = \"ANY\" and the like) are DML defaults, not mapping information, so no default values are set on the C# properties.",
    "Tables ambari_sequences (id generator), alert_grouping and alert_group_target (many-to-many join tables) and alert_target_states are not directly mapped by any input entity, so no entity or query file was produced for them.",
    "The EclipseLink query-results-cache hints on AlertDefinitionEntity.findByName have no Dapper equivalent and were not translated."
  ]
}
```