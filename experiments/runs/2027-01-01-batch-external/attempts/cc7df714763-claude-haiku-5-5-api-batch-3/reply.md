FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity
{
    public long AlertId { get; set; }
    public long HistoryId { get; set; }
    public long DefinitionId { get; set; }
    public long LatestTimestamp { get; set; }
    public string? MaintenanceState { get; set; }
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
    public string AlertSource { get; set; } = string.Empty;
    public long ClusterId { get; set; }
    public string? ComponentName { get; set; }
    public string DefinitionName { get; set; } = string.Empty;
    public string? Label { get; set; }
    public string? HelpUrl { get; set; }
    public string? Description { get; set; }
    public string? Scope { get; set; }
    public int Enabled { get; set; }
    public string Hash { get; set; } = string.Empty;
    public int ScheduleInterval { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string SourceType { get; set; } = string.Empty;
    public int IgnoreHost { get; set; }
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
    public int IsDefault { get; set; }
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

FILE: AlertCurrentEntity_findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAll
{
    public static List<AlertCurrentEntity> findAll(IDbConnection connection)
    {
        string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current ac
            """;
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
        string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current ac
            INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
            WHERE ah.cluster_id = @clusterId
            """;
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
        string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current ac
            WHERE ac.definition_id = @definitionId
            """;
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
        string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current ac
            INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
            INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND ah.service_name = @serviceName
              AND ad.scope IN @inlist
            """;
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
        string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current ac
            INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
            INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND ad.definition_name = @definitionName
              AND ah.host_name = @hostName
            """;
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
        string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current ac
            INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
            INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND ad.definition_name = @definitionName
              AND ah.host_name IS NULL
            """;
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
        string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current ac
            INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
            WHERE ah.service_name = @serviceName
              AND ah.component_name = @componentName
              AND ah.host_name = @hostName
            """;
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
        string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current ac
            INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
            WHERE ah.host_name = @hostName
            """;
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
        string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current ac
            INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
            WHERE ah.service_name = @serviceName
            """;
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
        string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current ac
            INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ac.definition_id
            WHERE ad.enabled = 0
            """;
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
        string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS AlertSource, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpUrl, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition ad
            """;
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
        string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS AlertSource, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpUrl, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition ad
            WHERE ad.cluster_id = @clusterId
            """;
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
        string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS AlertSource, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpUrl, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition ad
            WHERE ad.cluster_id = @clusterId
              AND ad.enabled = 1
            """;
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
        string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS AlertSource, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpUrl, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition ad
            WHERE ad.definition_name = @definitionName
              AND ad.cluster_id = @clusterId
            """;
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
        string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS AlertSource, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpUrl, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition ad
            WHERE ad.service_name = @serviceName
              AND ad.cluster_id = @clusterId
            """;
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
        string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS AlertSource, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpUrl, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition ad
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
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIds
{
    public static List<AlertDefinitionEntity> findByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS AlertSource, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpUrl, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition ad
            WHERE ad.definition_id IN @definitionIds
            """;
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
        string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS AlertSource, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpUrl, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition ad
            WHERE ad.cluster_id = @clusterId
              AND ad.source_type = @sourceType
            """;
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
        string sql = """
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName, ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM {{schema}}.alert_group ag
            """;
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
        string sql = """
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName, ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM {{schema}}.alert_group ag
            WHERE ag.cluster_id = @clusterId
            """;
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
        string sql = """
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName, ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM {{schema}}.alert_group ag
            WHERE ag.group_name = @groupName
              AND ag.cluster_id = @clusterId
            """;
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
        string sql = """
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName, ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM {{schema}}.alert_group ag
            WHERE ag.cluster_id = @clusterId
              AND ag.service_name = @serviceName
              AND ag.is_default = 1
            """;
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
        string sql = """
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName, ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM {{schema}}.alert_group ag
            WHERE ag.group_id IN @groupIds
            """;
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
        string sql = """
            SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel, ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp, ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName, ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
            FROM {{schema}}.alert_history ah
            """;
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
        string sql = """
            SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel, ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp, ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName, ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
            FROM {{schema}}.alert_history ah
            WHERE ah.cluster_id = @clusterId
            """;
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
        string sql = """
            SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel, ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp, ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName, ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
            FROM {{schema}}.alert_history ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_state IN @alertStates
            """;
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
        string sql = """
            SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel, ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp, ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName, ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
            FROM {{schema}}.alert_history ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp BETWEEN @startDate AND @endDate
            """;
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
        string sql = """
            SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel, ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp, ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName, ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
            FROM {{schema}}.alert_history ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp <= @beforeDate
            """;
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
        string sql = """
            SELECT ah.alert_id AS AlertId
            FROM {{schema}}.alert_history ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp <= @beforeDate
            """;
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
        string sql = """
            SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel, ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp, ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName, ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
            FROM {{schema}}.alert_history ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp >= @afterDate
            """;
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
        string sql = """
            SELECT ah.alert_id AS AlertId
            FROM {{schema}}.alert_history ah
            WHERE ah.alert_definition_id = @definitionId
            ORDER BY ah.alert_id
            """;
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
        string sql = """
            SELECT an.notification_id AS NotificationId, an.notify_state AS NotifyState, an.uuid AS Uuid, an.history_id AS HistoryId, an.target_id AS TargetId
            FROM {{schema}}.alert_notice an
            """;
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
        string sql = """
            SELECT an.notification_id AS NotificationId, an.notify_state AS NotifyState, an.uuid AS Uuid, an.history_id AS HistoryId, an.target_id AS TargetId
            FROM {{schema}}.alert_notice an
            WHERE an.notify_state = @notifyState
            ORDER BY an.notification_id
            """;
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
        string sql = """
            SELECT an.notification_id AS NotificationId, an.notify_state AS NotifyState, an.uuid AS Uuid, an.history_id AS HistoryId, an.target_id AS TargetId
            FROM {{schema}}.alert_notice an
            WHERE an.uuid = @uuid
            """;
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
        string sql = """
            SELECT an.notification_id AS NotificationId, an.notify_state AS NotifyState, an.uuid AS Uuid, an.history_id AS HistoryId, an.target_id AS TargetId
            FROM {{schema}}.alert_notice an
            WHERE an.history_id IN @historyIds
            """;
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
        string sql = """
            SELECT tgt.target_id AS TargetId, tgt.description AS Description, tgt.notification_type AS NotificationType, tgt.properties AS Properties, tgt.target_name AS TargetName, tgt.is_global AS IsGlobal, tgt.is_enabled AS IsEnabled
            FROM {{schema}}.alert_target tgt
            """;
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
        string sql = """
            SELECT tgt.target_id AS TargetId, tgt.description AS Description, tgt.notification_type AS NotificationType, tgt.properties AS Properties, tgt.target_name AS TargetName, tgt.is_global AS IsGlobal, tgt.is_enabled AS IsEnabled
            FROM {{schema}}.alert_target tgt
            WHERE tgt.is_global = 1
            """;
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
        string sql = """
            SELECT tgt.target_id AS TargetId, tgt.description AS Description, tgt.notification_type AS NotificationType, tgt.properties AS Properties, tgt.target_name AS TargetName, tgt.is_global AS IsGlobal, tgt.is_enabled AS IsEnabled
            FROM {{schema}}.alert_target tgt
            WHERE tgt.target_name = @targetName
            """;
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
        string sql = """
            SELECT tgt.target_id AS TargetId, tgt.description AS Description, tgt.notification_type AS NotificationType, tgt.properties AS Properties, tgt.target_name AS TargetName, tgt.is_global AS IsGlobal, tgt.is_enabled AS IsEnabled
            FROM {{schema}}.alert_target tgt
            WHERE tgt.target_id IN @targetIds
            """;
        return connection.Query<AlertTargetEntity>(sql, new { targetIds }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the Java package org.apache.ambari.server.orm.entities is used as the C# file-scoped namespace in every file.",
    "Entity properties are PascalCase renderings of the column names (alert_id -> AlertId, help_url -> HelpUrl, alert_source -> AlertSource, uuid -> Uuid), as the entity rule asks for names after the columns; Java field names such as helpURL or source are therefore not kept.",
    "Entity classes keep their Java names. Each entity holds only column-backed properties. Relationship-only columns are added where the Java entity reaches them only through a relationship: AlertNoticeEntity.TargetId (target_id, mapped by alertTarget).",
    "Query method names keep the source query names (findAll, findByCluster, ...). Query classes are named <Entity>_<query> because the source name contains a dot and a class named like the entity would clash with it in the same namespace.",
    "Query parameter names keep the source names; parameter types follow the Java types: Long -> long, Integer -> int, Short -> short, String -> string, and IN-list parameters -> IEnumerable<T>.",
    "SQL Server column types are not given. Assumed: Long -> bigint, Integer -> int, Short -> smallint, String -> nvarchar, Lob -> nvarchar(max). Column nullability follows the JPA annotations: nullable = false (or the JPA default of nullable for fields such as maintenance_state, latest_text, component_name, host_name, alert_instance, alert_label, alert_text, description, label, help_url, scope, service_name of alert_group, and the other unannotated or nullable=true fields) maps to a nullable C# type or string?. Non-null fields map to non-nullable types.",
    "Each SELECT aliases every column to the property name (for example alert_id AS AlertId), because Dapper maps by name and does not remove underscores (MatchNamesWithUnderscores is false).",
    "Schema: every table reference is written as {{schema}}.<table>, and table aliases are used (ac, ah, ad, ag, ... an, tgt).",
    "Relationship navigations in WHERE clauses are translated to INNER JOINs along the foreign keys: alert_current.history_id = alert_history.alert_id and alert_history.alert_definition_id = alert_definition.definition_id, and alert_current.definition_id = alert_definition.definition_id where the query needs alert_definition.enabled.",
    "The navigation alert.alertDefinition.definitionId (AlertCurrentEntity.findByDefinitionId) is translated to the foreign key column alert_current.definition_id without a join, assuming the foreign key is enforced. Without that assumption, rows with a dangling definition_id would differ under a JPQL inner join.",
    "Projection queries (findAllIdsInClusterBeforeDate, findHistoryIdsByDefinitionId) return List<dynamic> with the column aliased AlertId.",
    "ORDER BY is kept only where the source query has it: AlertNoticeEntity.findByState (notification_id) and AlertHistoryEntity.findHistoryIdsByDefinitionId (alert_id). Other queries have no ordering guarantee.",
    "BETWEEN in findAllInClusterBetweenDates is inclusive at both ends, as in JPQL. Date parameters are epoch milliseconds stored as bigint.",
    "EclipseLink query-results-cache hints on AlertDefinitionEntity.findByName (cache, ignore-null, size) are not reproduced: Dapper has no result cache, so each call reads the database.",
    "Dapper expands an IEnumerable parameter used with IN. An empty collection would produce IN () and a SQL error; the callers are assumed not to pass empty lists.",
    "Null parameter values in equality comparisons match no rows, both in the source JPQL and in the translated SQL.",
    "The translation covers only the named queries. TableGenerator (ambari_sequences), cascades, insert, update, relationship collections and entity lifecycle methods have no Dapper counterpart here and are not translated.",
    "Entity properties are not given default values except the non-nullable string properties, which are initialised to string.Empty to keep the nullable-reference build free of warnings.",
    "Boolean-style Java accessors (getEnabled, isDefault, isGlobal, and so on) are not translated; the raw column values are kept as integer or short properties."
  ]
}
```