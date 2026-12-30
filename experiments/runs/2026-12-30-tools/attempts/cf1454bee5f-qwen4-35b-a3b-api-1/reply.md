FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity
{
    public long AlertId { get; set; }
    public long HistoryId { get; set; }
    public long DefinitionId { get; set; }
    public long LatestTimestamp { get; set; }
    public string MaintenanceState { get; set; } = "OFF";
    public long OriginalTimestamp { get; set; }
    public string? LatestText { get; set; }
    public long Occurrences { get; set; } = 1L;
    public string Firmness { get; set; } = "HARD";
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
    public int Enabled { get; set; } = 1;
    public string Hash { get; set; } = string.Empty;
    public int ScheduleInterval { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string SourceType { get; set; } = string.Empty;
    public int IgnoreHost { get; set; }
    public int RepeatTolerance { get; set; } = 1;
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
        const string sql = @"SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness FROM {{schema}}.alert_current ac";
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
    public static List<AlertCurrentEntity> FindByCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness FROM {{schema}}.alert_current ac INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id WHERE ah.cluster_id = @clusterId";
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
        const string sql = @"SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness FROM {{schema}}.alert_current ac WHERE ac.definition_id = @definitionId";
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
        const string sql = @"SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness FROM {{schema}}.alert_current ac INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ac.definition_id WHERE ah.cluster_id = @clusterId AND ah.service_name = @serviceName AND ad.scope IN @inlist";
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
        const string sql = @"SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness FROM {{schema}}.alert_current ac INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ac.definition_id WHERE ah.cluster_id = @clusterId AND ad.definition_name = @definitionName AND ah.host_name = @hostName";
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
        const string sql = @"SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness FROM {{schema}}.alert_current ac INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ac.definition_id WHERE ah.cluster_id = @clusterId AND ad.definition_name = @definitionName AND ah.host_name IS NULL";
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
        const string sql = @"SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness FROM {{schema}}.alert_current ac INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id WHERE ah.service_name = @serviceName AND ah.component_name = @componentName AND ah.host_name = @hostName";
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
        const string sql = @"SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness FROM {{schema}}.alert_current ac INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id WHERE ah.host_name = @hostName";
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
        const string sql = @"SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness FROM {{schema}}.alert_current ac INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id WHERE ah.service_name = @serviceName";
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
        const string sql = @"SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId, ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState, ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText, ac.occurrences AS Occurrences, ac.firmness AS Firmness FROM {{schema}}.alert_current ac INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ac.definition_id WHERE ad.enabled = 0";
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
    public static List<AlertDefinitionEntity> FindAll(IDbConnection connection)
    {
        const string sql = @"SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled FROM {{schema}}.alert_definition ad";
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
    public static List<AlertDefinitionEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled FROM {{schema}}.alert_definition ad WHERE ad.cluster_id = @clusterId";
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
        const string sql = @"SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled FROM {{schema}}.alert_definition ad WHERE ad.cluster_id = @clusterId AND ad.enabled = 1";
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
        const string sql = @"SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled FROM {{schema}}.alert_definition ad WHERE ad.definition_name = @definitionName AND ad.cluster_id = @clusterId";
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
        const string sql = @"SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled FROM {{schema}}.alert_definition ad WHERE ad.service_name = @serviceName AND ad.cluster_id = @clusterId";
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
        const string sql = @"SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled FROM {{schema}}.alert_definition ad WHERE ad.service_name = @serviceName AND ad.component_name = @componentName AND ad.cluster_id = @clusterId";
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
        const string sql = @"SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled FROM {{schema}}.alert_definition ad WHERE ad.definition_id IN @definitionIds";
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
        const string sql = @"SELECT ad.definition_id AS DefinitionId, ad.alert_source AS Source, ad.cluster_id AS ClusterId, ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label, ad.help_url AS HelpURL, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled, ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName, ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled FROM {{schema}}.alert_definition ad WHERE ad.cluster_id = @clusterId AND ad.source_type = @sourceType";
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
        const string sql = @"SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName, ag.is_default AS IsDefault, ag.service_name AS ServiceName FROM {{schema}}.alert_group ag";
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
    public static List<AlertGroupEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName, ag.is_default AS IsDefault, ag.service_name AS ServiceName FROM {{schema}}.alert_group ag WHERE ag.cluster_id = @clusterId";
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
        const string sql = @"SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName, ag.is_default AS IsDefault, ag.service_name AS ServiceName FROM {{schema}}.alert_group ag WHERE ag.group_name = @groupName AND ag.cluster_id = @clusterId";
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
        const string sql = @"SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName, ag.is_default AS IsDefault, ag.service_name AS ServiceName FROM {{schema}}.alert_group ag WHERE ag.cluster_id = @clusterId AND ag.service_name = @serviceName AND ag.is_default = 1";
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
        const string sql = @"SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName, ag.is_default AS IsDefault, ag.service_name AS ServiceName FROM {{schema}}.alert_group ag WHERE ag.group_id IN @groupIds";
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
        const string sql = @"SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel, ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp, ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName, ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId FROM {{schema}}.alert_history ah";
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
    public static List<AlertHistoryEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel, ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp, ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName, ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId FROM {{schema}}.alert_history ah WHERE ah.cluster_id = @clusterId";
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
        const string sql = @"SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel, ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp, ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName, ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId FROM {{schema}}.alert_history ah WHERE ah.cluster_id = @clusterId AND ah.alert_state IN @alertStates";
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
        const string sql = @"SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel, ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp, ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName, ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId FROM {{schema}}.alert_history ah WHERE ah.cluster_id = @clusterId AND ah.alert_timestamp BETWEEN @startDate AND @endDate";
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
        const string sql = @"SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel, ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp, ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName, ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId FROM {{schema}}.alert_history ah WHERE ah.cluster_id = @clusterId AND ah.alert_timestamp <= @beforeDate";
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
        const string sql = @"SELECT ah.alert_id FROM {{schema}}.alert_history ah WHERE ah.cluster_id = @clusterId AND ah.alert_timestamp <= @beforeDate";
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
        const string sql = @"SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel, ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp, ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName, ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId FROM {{schema}}.alert_history ah WHERE ah.cluster_id = @clusterId AND ah.alert_timestamp >= @afterDate";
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
        const string sql = @"SELECT ah.alert_id FROM {{schema}}.alert_history ah WHERE ah.alert_definition_id = @definitionId ORDER BY ah.alert_id";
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
        const string sql = @"SELECT an.notification_id AS NotificationId, an.notify_state AS NotifyState, an.uuid AS Uuid, an.history_id AS HistoryId FROM {{schema}}.alert_notice an";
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
    public static List<AlertNoticeEntity> FindByState(IDbConnection connection, string notifyState)
    {
        const string sql = @"SELECT an.notification_id AS NotificationId, an.notify_state AS NotifyState, an.uuid AS Uuid, an.history_id AS HistoryId FROM {{schema}}.alert_notice an WHERE an.notify_state = @notifyState ORDER BY an.notification_id";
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
        const string sql = @"SELECT an.notification_id AS NotificationId, an.notify_state AS NotifyState, an.uuid AS Uuid, an.history_id AS HistoryId FROM {{schema}}.alert_notice an WHERE an.uuid = @uuid";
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
        const string sql = @"SELECT an.notification_id AS NotificationId, an.notify_state AS NotifyState, an.uuid AS Uuid, an.history_id AS HistoryId FROM {{schema}}.alert_notice an WHERE an.history_id IN @historyIds";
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
        const string sql = @"SELECT t.target_id AS TargetId, t.description AS Description, t.notification_type AS NotificationType, t.properties AS Properties, t.target_name AS TargetName, t.is_global AS IsGlobal, t.is_enabled AS IsEnabled FROM {{schema}}.alert_target t";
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
    public static List<AlertTargetEntity> FindAllGlobal(IDbConnection connection)
    {
        const string sql = @"SELECT t.target_id AS TargetId, t.description AS Description, t.notification_type AS NotificationType, t.properties AS Properties, t.target_name AS TargetName, t.is_global AS IsGlobal, t.is_enabled AS IsEnabled FROM {{schema}}.alert_target t WHERE t.is_global = 1";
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
    public static List<AlertTargetEntity> FindByName(IDbConnection connection, string targetName)
    {
        const string sql = @"SELECT t.target_id AS TargetId, t.description AS Description, t.notification_type AS NotificationType, t.properties AS Properties, t.target_name AS TargetName, t.is_global AS IsGlobal, t.is_enabled AS IsEnabled FROM {{schema}}.alert_target t WHERE t.target_name = @targetName";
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
        const string sql = @"SELECT t.target_id AS TargetId, t.description AS Description, t.notification_type AS NotificationType, t.properties AS Properties, t.target_name AS TargetName, t.is_global AS IsGlobal, t.is_enabled AS IsEnabled FROM {{schema}}.alert_target t WHERE t.target_id IN @targetIds";
        return connection.Query<AlertTargetEntity>(sql, new { targetIds }).ToList();
    }
}
```
REPORT:
```json
{
  "model": "claude",
  "toolsUsed": ["check"],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Named queries were translated one by one: the dot in names like 'AlertCurrentEntity.findAll' is not a valid C# identifier, so each query became its own file, static class and file named '<Entity><Method>' (e.g. AlertCurrentEntityFindByCluster), and the method is named after the part after the dot in PascalCase (FindAll, FindByCluster, ...); parameter names are kept exactly as the source gives them (clusterId, inlist, definitionIds, alertStates, ...).",
    "Entity classes hold only the scalar column properties of the Java entities; the JPA associations (alertHistory, alertDefinition, alertGroups, alertTargets, alertNotices) are navigation, so their joins were written directly in the SQL text; the read-only scalar mirror columns (historyId, definitionId, alertDefinitionId) are kept as properties.",
    "Java numeric types map to C# as: Long -> long, Integer -> int, Short -> short; nullable String columns become string? and non-null ones string (with defaults mirroring the Java initializers).",
    "The property names follow the Java field names (source for alert_source, helpURL for help_url), so the SQL text aliases the columns (e.g. ad.alert_source AS Source, ad.help_url AS HelpURL) because Dapper's underscore matching is off.",
    "JPQL paths through associations (alert.alertHistory.clusterId, ad.scope via alertDefinition) became INNER JOINs on the foreign keys (alert_current.history_id -> alert_history.alert_id, alert_current.definition_id -> alert_definition.definition_id); since those columns are NOT NULL the join does not drop rows.",
    "IN clauses use Dapper's expansion of IEnumerable parameters (IN @inlist, IN @definitionIds, IN @groupIds, IN @alertStates, IN @historyIds, IN @targetIds).",
    "The two queries projecting only alert_id (findAllIdsInClusterBeforeDate, findHistoryIdsByDefinitionId) return List<dynamic> as the answer form requires for projections; ORDER BY alert_id is kept for findHistoryIdsByDefinitionId and the ORDER BY notification_id for findByState.",
    "The namespace of the entities and queries is the input package org.apache.ambari.server.orm.entities, used verbatim as the file-scoped namespace.",
    "findDisabled and findByNameAndNoHost keep their literal conditions (enabled = 0, host_name IS NULL) from the JPQL.",
    "The check tool was run once; it reported level 3 of 3 with no compiler or framework errors and ran no queries for this task."
  ]
}
```