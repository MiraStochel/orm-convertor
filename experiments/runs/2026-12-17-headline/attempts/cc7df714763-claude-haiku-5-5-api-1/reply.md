FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_current", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_definition", Schema = "{{schema}}")]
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
    public string? Scope { get; set; }
    public int Enabled { get; set; } = 1;
    public string Hash { get; set; } = string.Empty;
    public int ScheduleInterval { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string SourceType { get; set; } = string.Empty;
    public int IgnoreHost { get; set; } = 0;
    public int RepeatTolerance { get; set; } = 1;
    public short RepeatToleranceEnabled { get; set; } = 0;
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_group", Schema = "{{schema}}")]
public class AlertGroupEntity
{
    public long GroupId { get; set; }
    public long ClusterId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public int IsDefault { get; set; } = 0;
    public string? ServiceName { get; set; }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_history", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_notice", Schema = "{{schema}}")]
public class AlertNoticeEntity
{
    public long NotificationId { get; set; }
    public string NotifyState { get; set; } = string.Empty;
    public string Uuid { get; set; } = string.Empty;
    public long HistoryId { get; set; }
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_target", Schema = "{{schema}}")]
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
        const string sql = @"
SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
FROM {{schema}}.alert_current ac";
        return connection.Query<AlertCurrentEntity>(sql, new { }).ToList();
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
        const string sql = @"
SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
FROM {{schema}}.alert_current ac
INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
WHERE ah.cluster_id = @clusterId";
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
        const string sql = @"
SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
FROM {{schema}}.alert_current ac
INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ac.definition_id
WHERE ad.definition_id = @definitionId";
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
        const string sql = @"
SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
FROM {{schema}}.alert_current ac
INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ah.alert_definition_id
WHERE ah.cluster_id = @clusterId AND ah.service_name = @serviceName AND ad.scope IN @inlist";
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
        const string sql = @"
SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
FROM {{schema}}.alert_current ac
INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ah.alert_definition_id
WHERE ah.cluster_id = @clusterId AND ad.definition_name = @definitionName AND ah.host_name = @hostName";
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
        const string sql = @"
SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
FROM {{schema}}.alert_current ac
INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ah.alert_definition_id
WHERE ah.cluster_id = @clusterId AND ad.definition_name = @definitionName AND ah.host_name IS NULL";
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
        const string sql = @"
SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
FROM {{schema}}.alert_current ac
INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
WHERE ah.service_name = @serviceName AND ah.component_name = @componentName AND ah.host_name = @hostName";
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
        const string sql = @"
SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
FROM {{schema}}.alert_current ac
INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
WHERE ah.host_name = @hostName";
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
        const string sql = @"
SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
FROM {{schema}}.alert_current ac
INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
WHERE ah.service_name = @serviceName";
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
        const string sql = @"
SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
FROM {{schema}}.alert_current ac
INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ac.definition_id
WHERE ad.enabled = 0";
        return connection.Query<AlertCurrentEntity>(sql, new { }).ToList();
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
        const string sql = @"
SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM {{schema}}.alert_definition ad";
        return connection.Query<AlertDefinitionEntity>(sql, new { }).ToList();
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
        const string sql = @"
SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM {{schema}}.alert_definition ad
WHERE ad.cluster_id = @clusterId";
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
        const string sql = @"
SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM {{schema}}.alert_definition ad
WHERE ad.cluster_id = @clusterId AND ad.enabled = 1";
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
        const string sql = @"
SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM {{schema}}.alert_definition ad
WHERE ad.definition_name = @definitionName AND ad.cluster_id = @clusterId";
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
        const string sql = @"
SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM {{schema}}.alert_definition ad
WHERE ad.service_name = @serviceName AND ad.cluster_id = @clusterId";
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
        const string sql = @"
SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM {{schema}}.alert_definition ad
WHERE ad.service_name = @serviceName AND ad.component_name = @componentName AND ad.cluster_id = @clusterId";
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
        const string sql = @"
SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM {{schema}}.alert_definition ad
WHERE ad.definition_id IN @definitionIds";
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
        const string sql = @"
SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
FROM {{schema}}.alert_definition ad
WHERE ad.cluster_id = @clusterId AND ad.source_type = @sourceType";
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
        const string sql = @"
SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName, ag.is_default AS IsDefault, ag.service_name AS ServiceName
FROM {{schema}}.alert_group ag";
        return connection.Query<AlertGroupEntity>(sql, new { }).ToList();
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
        const string sql = @"
SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName, ag.is_default AS IsDefault, ag.service_name AS ServiceName
FROM {{schema}}.alert_group ag
WHERE ag.cluster_id = @clusterId";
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
        const string sql = @"
SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName, ag.is_default AS IsDefault, ag.service_name AS ServiceName
FROM {{schema}}.alert_group ag
WHERE ag.group_name = @groupName AND ag.cluster_id = @clusterId";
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
        const string sql = @"
SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName, ag.is_default AS IsDefault, ag.service_name AS ServiceName
FROM {{schema}}.alert_group ag
WHERE ag.cluster_id = @clusterId AND ag.service_name = @serviceName AND ag.is_default = 1";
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
        const string sql = @"
SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName, ag.is_default AS IsDefault, ag.service_name AS ServiceName
FROM {{schema}}.alert_group ag
WHERE ag.group_id IN @groupIds";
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
        const string sql = @"
SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel, ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp, ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName, ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
FROM {{schema}}.alert_history ah";
        return connection.Query<AlertHistoryEntity>(sql, new { }).ToList();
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
        const string sql = @"
SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel, ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp, ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName, ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
FROM {{schema}}.alert_history ah
WHERE ah.cluster_id = @clusterId";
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
        const string sql = @"
SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel, ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp, ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName, ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
FROM {{schema}}.alert_history ah
WHERE ah.cluster_id = @clusterId AND ah.alert_state IN @alertStates";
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
        const string sql = @"
SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel, ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp, ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName, ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
FROM {{schema}}.alert_history ah
WHERE ah.cluster_id = @clusterId AND ah.alert_timestamp BETWEEN @startDate AND @endDate";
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
        const string sql = @"
SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel, ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp, ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName, ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
FROM {{schema}}.alert_history ah
WHERE ah.cluster_id = @clusterId AND ah.alert_timestamp <= @beforeDate";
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
        const string sql = @"
SELECT ah.alert_id AS AlertId
FROM {{schema}}.alert_history ah
WHERE ah.cluster_id = @clusterId AND ah.alert_timestamp <= @beforeDate";
        return connection.Query<dynamic>(sql, new { clusterId, beforeDate }).ToList();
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
        const string sql = @"
SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel, ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp, ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName, ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
FROM {{schema}}.alert_history ah
WHERE ah.cluster_id = @clusterId AND ah.alert_timestamp >= @afterDate";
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
        const string sql = @"
SELECT ah.alert_id AS AlertId
FROM {{schema}}.alert_history ah
WHERE ah.alert_definition_id = @definitionId
ORDER BY ah.alert_id";
        return connection.Query<dynamic>(sql, new { definitionId }).ToList();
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
        const string sql = @"
SELECT nt.notification_id AS NotificationId, nt.notify_state AS NotifyState, nt.uuid AS Uuid, nt.history_id AS HistoryId
FROM {{schema}}.alert_notice nt";
        return connection.Query<AlertNoticeEntity>(sql, new { }).ToList();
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
        const string sql = @"
SELECT nt.notification_id AS NotificationId, nt.notify_state AS NotifyState, nt.uuid AS Uuid, nt.history_id AS HistoryId
FROM {{schema}}.alert_notice nt
WHERE nt.notify_state = @notifyState
ORDER BY nt.notification_id";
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
        const string sql = @"
SELECT nt.notification_id AS NotificationId, nt.notify_state AS NotifyState, nt.uuid AS Uuid, nt.history_id AS HistoryId
FROM {{schema}}.alert_notice nt
WHERE nt.uuid = @uuid";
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
        const string sql = @"
SELECT nt.notification_id AS NotificationId, nt.notify_state AS NotifyState, nt.uuid AS Uuid, nt.history_id AS HistoryId
FROM {{schema}}.alert_notice nt
WHERE nt.history_id IN @historyIds";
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
        const string sql = @"
SELECT tg.target_id AS TargetId, tg.description AS Description, tg.notification_type AS NotificationType, tg.properties AS Properties, tg.target_name AS TargetName, tg.is_global AS IsGlobal, tg.is_enabled AS IsEnabled
FROM {{schema}}.alert_target tg";
        return connection.Query<AlertTargetEntity>(sql, new { }).ToList();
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
        const string sql = @"
SELECT tg.target_id AS TargetId, tg.description AS Description, tg.notification_type AS NotificationType, tg.properties AS Properties, tg.target_name AS TargetName, tg.is_global AS IsGlobal, tg.is_enabled AS IsEnabled
FROM {{schema}}.alert_target tg
WHERE tg.is_global = 1";
        return connection.Query<AlertTargetEntity>(sql, new { }).ToList();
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
        const string sql = @"
SELECT tg.target_id AS TargetId, tg.description AS Description, tg.notification_type AS NotificationType, tg.properties AS Properties, tg.target_name AS TargetName, tg.is_global AS IsGlobal, tg.is_enabled AS IsEnabled
FROM {{schema}}.alert_target tg
WHERE tg.target_name = @targetName";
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
        const string sql = @"
SELECT tg.target_id AS TargetId, tg.description AS Description, tg.notification_type AS NotificationType, tg.properties AS Properties, tg.target_name AS TargetName, tg.is_global AS IsGlobal, tg.is_enabled AS IsEnabled
FROM {{schema}}.alert_target tg
WHERE tg.target_id IN @targetIds";
        return connection.Query<AlertTargetEntity>(sql, new { targetIds }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact model name and version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Read-only queries only: the 3 bulk deletes of AlertCurrentEntity, 2 of AlertHistoryEntity and 1 of AlertNoticeEntity are not in the input as queries (the input's own notes leave them out) and are not translated; findByServiceMaster (AlertDefinitionEntity) and findByAssociatedDefinition (AlertGroupEntity) are also left out by the input and not translated. 39 query files result.",
    "Schema: {{schema}} is written in every Table attribute and in every SQL text, as {{schema}}.table_name without brackets.",
    "Namespace: the Java package org.apache.ambari.server.orm.entities is kept literally as the C# namespace org.apache.ambari.server.orm.entities in all files.",
    "Entity classes carry only the columns the input maps as basic attributes, named after the Java properties in PascalCase; association properties (alertHistory, alertDefinition, alertGroups, alertTargets, alertNotices, alertTarget, the excerpt-omitted clusterEntity) are not mapped. AlertNoticeEntity does not expose target_id, as in the input.",
    "The Table attribute from System.ComponentModel.DataAnnotations.Schema only records the table and schema; Dapper does not read it.",
    "Column types: Java Long becomes long, Integer becomes int, Short becomes short; nullable string columns (no nullable=false in the input) become string?, other strings are string. Default initializers follow the Java field initializers. The database column types are not given; the numeric widths are assumed to be convertible by Dapper.",
    "Enum-typed columns (maintenance_state, firmness, alert_state, notify_state, scope, source_type) are String, as the input rewrites them, and the parameters that compare them (notifyState, sourceType, alertStates, inlist) are string or IEnumerable<string>.",
    "Column-to-property mapping: Dapper matches names without underscore handling, so every SELECT aliases each column to the property name (for example ac.alert_id AS AlertId).",
    "Implicit JPQL path joins are INNER JOINs on the foreign keys: alert_current.history_id to alert_history.alert_id, alert_current.definition_id or alert_history.alert_definition_id to alert_definition.definition_id. Each join is one-to-one on a primary key, so no rows are duplicated.",
    "alert.alertDefinition.definitionId is translated with a join to alert_definition, not as a direct test on alert_current.definition_id; the rows are the same because the foreign key is not null.",
    "JPQL IN with a collection parameter is written as IN @name; Dapper expands the collection. An empty collection gives IN (NULL) and no rows.",
    "Queries returning a whole entity return the entity class; the projections (alertHistory.alertId) return List<dynamic> with the column AlertId.",
    "Method names are the method part of the query name (findAll, findByCluster, ...). Class names are the entity name and the query name joined by an underscore, so that each class is unique in the namespace and does not clash with the entity class names.",
    "Parameter types: ids and dates are long; names, uuid, states and service/host/component names are string; collections of ids are IEnumerable<long>; collections of states or scopes are IEnumerable<string>. Parameter names are the JPQL names; the anonymous objects use the same names so Dapper binds them.",
    "Parameterless queries pass new { } to Dapper.",
    "Query hints (eclipselink.query-results-cache, ignore-null, size) on AlertDefinitionEntity.findByName are dropped: Dapper has no second-level cache, and the rows returned are the same.",
    "ORDER BY clauses are kept (AlertNoticeEntity.findByState, AlertHistoryEntity.findHistoryIdsByDefinitionId); the other queries have no ORDER BY, as in the input.",
    "The Java ordering of alert_definition.alert_source is mapped to the property Source; helpURL is named HelpURL.",
    "The caller supplies the Dapper package and the implicit usings; files only carry the using directives they need, plus System.ComponentModel.DataAnnotations.Schema in the entity files."
  ]
}
```