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
    public string MaintenanceState { get; set; } = string.Empty;
    public long OriginalTimestamp { get; set; }
    public string? LatestText { get; set; }
    public long Occurrences { get; set; }
    public string Firmness { get; set; } = string.Empty;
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
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_group", Schema = "{{schema}}")]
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
    public long TargetId { get; set; }
    public long HistoryId { get; set; }
    public string NotifyState { get; set; } = string.Empty;
    public string Uuid { get; set; } = string.Empty;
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
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAll
{
    public static List<AlertCurrentEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM [{{schema}}].alert_current AS ac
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
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM [{{schema}}].alert_current AS ac
            INNER JOIN [{{schema}}].alert_history AS ah ON ah.alert_id = ac.history_id
            WHERE ah.cluster_id = @clusterId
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
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM [{{schema}}].alert_current AS ac
            INNER JOIN [{{schema}}].alert_definition AS ad ON ad.definition_id = ac.definition_id
            WHERE ad.definition_id = @definitionId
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
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM [{{schema}}].alert_current AS ac
            INNER JOIN [{{schema}}].alert_history AS ah ON ah.alert_id = ac.history_id
            INNER JOIN [{{schema}}].alert_definition AS ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId AND ah.service_name = @serviceName AND ad.scope IN @inlist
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
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM [{{schema}}].alert_current AS ac
            INNER JOIN [{{schema}}].alert_history AS ah ON ah.alert_id = ac.history_id
            INNER JOIN [{{schema}}].alert_definition AS ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId AND ad.definition_name = @definitionName AND ah.host_name = @hostName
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
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM [{{schema}}].alert_current AS ac
            INNER JOIN [{{schema}}].alert_history AS ah ON ah.alert_id = ac.history_id
            INNER JOIN [{{schema}}].alert_definition AS ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId AND ad.definition_name = @definitionName AND ah.host_name IS NULL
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
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM [{{schema}}].alert_current AS ac
            INNER JOIN [{{schema}}].alert_history AS ah ON ah.alert_id = ac.history_id
            WHERE ah.service_name = @serviceName AND ah.component_name = @componentName AND ah.host_name = @hostName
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
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM [{{schema}}].alert_current AS ac
            INNER JOIN [{{schema}}].alert_history AS ah ON ah.alert_id = ac.history_id
            WHERE ah.host_name = @hostName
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
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM [{{schema}}].alert_current AS ac
            INNER JOIN [{{schema}}].alert_history AS ah ON ah.alert_id = ac.history_id
            WHERE ah.service_name = @serviceName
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
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM [{{schema}}].alert_current AS ac
            INNER JOIN [{{schema}}].alert_definition AS ad ON ad.definition_id = ac.definition_id
            WHERE ad.enabled = 0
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
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName, ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.enabled AS Enabled, ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType, ad.alert_source AS Source, ad.hash AS Hash, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS ad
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
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName, ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.enabled AS Enabled, ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType, ad.alert_source AS Source, ad.hash AS Hash, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS ad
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
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName, ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.enabled AS Enabled, ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType, ad.alert_source AS Source, ad.hash AS Hash, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS ad
            WHERE ad.cluster_id = @clusterId AND ad.enabled = 1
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
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName, ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.enabled AS Enabled, ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType, ad.alert_source AS Source, ad.hash AS Hash, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS ad
            WHERE ad.definition_name = @definitionName AND ad.cluster_id = @clusterId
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
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName, ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.enabled AS Enabled, ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType, ad.alert_source AS Source, ad.hash AS Hash, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS ad
            WHERE ad.service_name = @serviceName AND ad.cluster_id = @clusterId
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
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName, ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.enabled AS Enabled, ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType, ad.alert_source AS Source, ad.hash AS Hash, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS ad
            WHERE ad.service_name = @serviceName AND ad.component_name = @componentName AND ad.cluster_id = @clusterId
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
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName, ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.enabled AS Enabled, ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType, ad.alert_source AS Source, ad.hash AS Hash, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS ad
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
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName, ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.enabled AS Enabled, ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType, ad.alert_source AS Source, ad.hash AS Hash, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS ad
            WHERE ad.cluster_id = @clusterId AND ad.source_type = @sourceType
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
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName, ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM [{{schema}}].alert_group AS ag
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
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName, ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM [{{schema}}].alert_group AS ag
            WHERE ag.cluster_id = @clusterId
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
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName, ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM [{{schema}}].alert_group AS ag
            WHERE ag.group_name = @groupName AND ag.cluster_id = @clusterId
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
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName, ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM [{{schema}}].alert_group AS ag
            WHERE ag.cluster_id = @clusterId AND ag.service_name = @serviceName AND ag.is_default = 1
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
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName, ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM [{{schema}}].alert_group AS ag
            WHERE ag.group_id IN @groupIds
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
            SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel, ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp, ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName, ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history AS ah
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
            SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel, ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp, ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName, ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history AS ah
            WHERE ah.cluster_id = @clusterId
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
            SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel, ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp, ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName, ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history AS ah
            WHERE ah.cluster_id = @clusterId AND ah.alert_state IN @alertStates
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
            SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel, ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp, ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName, ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history AS ah
            WHERE ah.cluster_id = @clusterId AND ah.alert_timestamp BETWEEN @startDate AND @endDate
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
            SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel, ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp, ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName, ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history AS ah
            WHERE ah.cluster_id = @clusterId AND ah.alert_timestamp <= @beforeDate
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
            SELECT ah.alert_id AS AlertId
            FROM [{{schema}}].alert_history AS ah
            WHERE ah.cluster_id = @clusterId AND ah.alert_timestamp <= @beforeDate
            """;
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
        const string sql = """
            SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel, ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp, ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName, ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
            FROM [{{schema}}].alert_history AS ah
            WHERE ah.cluster_id = @clusterId AND ah.alert_timestamp >= @afterDate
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
            SELECT ah.alert_id AS AlertId
            FROM [{{schema}}].alert_history AS ah
            WHERE ah.alert_definition_id = @definitionId
            ORDER BY ah.alert_id
            """;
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
        const string sql = """
            SELECT an.notification_id AS NotificationId, an.target_id AS TargetId, an.history_id AS HistoryId, an.notify_state AS NotifyState, an.uuid AS Uuid
            FROM [{{schema}}].alert_notice AS an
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
            SELECT an.notification_id AS NotificationId, an.target_id AS TargetId, an.history_id AS HistoryId, an.notify_state AS NotifyState, an.uuid AS Uuid
            FROM [{{schema}}].alert_notice AS an
            WHERE an.notify_state = @notifyState
            ORDER BY an.notification_id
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
            SELECT an.notification_id AS NotificationId, an.target_id AS TargetId, an.history_id AS HistoryId, an.notify_state AS NotifyState, an.uuid AS Uuid
            FROM [{{schema}}].alert_notice AS an
            WHERE an.uuid = @uuid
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
            SELECT an.notification_id AS NotificationId, an.target_id AS TargetId, an.history_id AS HistoryId, an.notify_state AS NotifyState, an.uuid AS Uuid
            FROM [{{schema}}].alert_notice AS an
            WHERE an.history_id IN @historyIds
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
            SELECT tg.target_id AS TargetId, tg.target_name AS TargetName, tg.notification_type AS NotificationType, tg.properties AS Properties, tg.description AS Description, tg.is_global AS IsGlobal, tg.is_enabled AS IsEnabled
            FROM [{{schema}}].alert_target AS tg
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
            SELECT tg.target_id AS TargetId, tg.target_name AS TargetName, tg.notification_type AS NotificationType, tg.properties AS Properties, tg.description AS Description, tg.is_global AS IsGlobal, tg.is_enabled AS IsEnabled
            FROM [{{schema}}].alert_target AS tg
            WHERE tg.is_global = 1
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
            SELECT tg.target_id AS TargetId, tg.target_name AS TargetName, tg.notification_type AS NotificationType, tg.properties AS Properties, tg.description AS Description, tg.is_global AS IsGlobal, tg.is_enabled AS IsEnabled
            FROM [{{schema}}].alert_target AS tg
            WHERE tg.target_name = @targetName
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
            SELECT tg.target_id AS TargetId, tg.target_name AS TargetName, tg.notification_type AS NotificationType, tg.properties AS Properties, tg.description AS Description, tg.is_global AS IsGlobal, tg.is_enabled AS IsEnabled
            FROM [{{schema}}].alert_target AS tg
            WHERE tg.target_id IN @targetIds
            """;
        return connection.Query<AlertTargetEntity>(sql, new { targetIds }).ToList();
    }
}
```
REPORT:
```json
{
  "model": "Claude, a model by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper does not read EclipseLink or JPA annotations, and by default it matches column names to property names case-insensitively without underscore folding (MatchNamesWithUnderscores is false). Every SQL select list therefore aliases each column to the C# property name (for example alert_source AS Source, help_url AS HelpURL).",
    "Each Java entity becomes one C# class in namespace org.apache.ambari.server.orm.entities, the Java package carried over as the C# namespace. The C# classes carry a TableAttribute with Schema = \"{{schema}}\" for documentation; Dapper ignores it.",
    "Java navigation properties (alertHistory, alertDefinition, alertTarget, alertGroups, alertTargets, alertDefinitions, alertNotices) are not mapped as properties. Their relationships are written as INNER JOIN clauses on the foreign-key columns, which is how the JPQL path expressions are evaluated.",
    "Join tables alert_grouping, alert_group_target and alert_target_states, the generator table ambari_sequences and the TableGenerator definitions have no classes and no queries; none of the 39 queries uses them directly.",
    "AlertNoticeEntity has no targetId property in the input, but the table has target_id and the ManyToOne relationship is mapped through it. A TargetId property was added so that the full row of alert_notice is mapped.",
    "Column types follow the SQL DDL, not the Java wrapper types: BIGINT is long, INTEGER is int, SMALLINT is short, VARCHAR and TEXT are string. NOT NULL columns are non-nullable C# types, nullable columns are nullable reference types or nullable value types. Non-nullable strings are initialised to string.Empty.",
    "Java property names are kept (for example Source for alert_source, HelpURL for help_url, IsDefault for is_default, IsGlobal and IsEnabled for is_global and is_enabled). Java getters and setters with logic (getEnabled, isHostIgnored, setAlertHistory and similar), equals, hashCode, toString, lifecycle callbacks (preRemove) and the Java field-level defaults are not translated, because they are behaviour and not mapping.",
    "Query hints (eclipselink.query-results-cache and its options) are not translated: Dapper has no second-level cache, so each call reads the table.",
    "Each named query is one file with one public static class named EntityName_queryName and one public static method named queryName, which keeps the query name as the input has it. The dot of the query name cannot appear in a C# identifier, so the underscore replaces it.",
    "Queries that return the entity rely on SELECT lists of the entity table only; no column of a joined table is returned. Queries returning a scalar id (findAllIdsInClusterBeforeDate, findHistoryIdsByDefinitionId) return List<dynamic> with the column aliased AlertId.",
    "JPQL IN lists (inlist, alertStates, definitionIds, groupIds, historyIds, targetIds) are IEnumerable parameters that Dapper expands. An empty list is expanded by Dapper to NULL, so the IN clause matches no row.",
    "Java Long timestamps and date parameters (startDate, endDate, beforeDate, afterDate) are passed as long values in milliseconds, with no conversion; the column type stays BIGINT.",
    "Queries without ORDER BY have no ordering guarantee in either version; ORDER BY is written only where the JPQL has it (findByState, findHistoryIdsByDefinitionId).",
    "Literal comparisons (is_global = 1, enabled = 0, enabled = 1, is_default = 1) are kept as written in the JPQL.",
    "Projections with IS NULL (findByNameAndNoHost) use host_name IS NULL exactly as the JPQL does.",
    "The entity query methods take IDbConnection and parameters with the names of the source queries; the methods open and close no connection and begin no transaction, as the caller requires.",
    "The C# files use raw string literals for SQL (C# 11 and later, valid under C# 14). The {{schema}} placeholder appears inside brackets in every SQL text and in the Table attribute.",
    "The class-level dependencies are Dapper and the .NET framework only; System.ComponentModel.DataAnnotations.Schema belongs to the shared framework of .NET 10, so no package is referenced.",
    "The Java license headers, comments and the import of the commons-lang3 and Guava libraries were not carried over, because they are not needed for the mapping."
  ]
}
```