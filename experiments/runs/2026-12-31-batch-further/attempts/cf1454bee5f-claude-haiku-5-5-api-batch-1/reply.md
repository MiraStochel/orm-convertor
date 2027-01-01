FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity
{
    public long alertId { get; set; }
    public long historyId { get; set; }
    public long definitionId { get; set; }
    public long latestTimestamp { get; set; }
    public string maintenanceState { get; set; } = string.Empty;
    public long originalTimestamp { get; set; }
    public string? latestText { get; set; }
    public long occurrences { get; set; }
    public string firmness { get; set; } = string.Empty;
}
```
FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertDefinitionEntity
{
    public long definitionId { get; set; }
    public long clusterId { get; set; }
    public string definitionName { get; set; } = string.Empty;
    public string serviceName { get; set; } = string.Empty;
    public string? componentName { get; set; }
    public string scope { get; set; } = string.Empty;
    public string? label { get; set; }
    public string? helpUrl { get; set; }
    public string? description { get; set; }
    public short enabled { get; set; }
    public int scheduleInterval { get; set; }
    public string sourceType { get; set; } = string.Empty;
    public string alertSource { get; set; } = string.Empty;
    public string hash { get; set; } = string.Empty;
    public short ignoreHost { get; set; }
    public int repeatTolerance { get; set; }
    public short repeatToleranceEnabled { get; set; }
}
```
FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertGroupEntity
{
    public long groupId { get; set; }
    public long clusterId { get; set; }
    public string groupName { get; set; } = string.Empty;
    public short isDefault { get; set; }
    public string? serviceName { get; set; }
}
```
FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertHistoryEntity
{
    public long alertId { get; set; }
    public string? alertInstance { get; set; }
    public string? alertLabel { get; set; }
    public string alertState { get; set; } = string.Empty;
    public string? alertText { get; set; }
    public long alertTimestamp { get; set; }
    public long clusterId { get; set; }
    public string? componentName { get; set; }
    public string? hostName { get; set; }
    public string serviceName { get; set; } = string.Empty;
    public long alertDefinitionId { get; set; }
}
```
FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertNoticeEntity
{
    public long notificationId { get; set; }
    public long targetId { get; set; }
    public long historyId { get; set; }
    public string notifyState { get; set; } = string.Empty;
    public string uuid { get; set; } = string.Empty;
}
```
FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertTargetEntity
{
    public long targetId { get; set; }
    public string targetName { get; set; } = string.Empty;
    public string notificationType { get; set; } = string.Empty;
    public string? properties { get; set; }
    public string? description { get; set; }
    public short isGlobal { get; set; }
    public short isEnabled { get; set; }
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
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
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
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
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
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM [{{schema}}].alert_current AS ac
            WHERE ac.definition_id = @definitionId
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
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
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
    public static List<AlertCurrentEntity> findByHostAndName(IDbConnection connection, long clusterId, string definitionName, string? hostName)
    {
        const string sql = """
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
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
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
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
    public static List<AlertCurrentEntity> findByHostComponent(IDbConnection connection, string serviceName, string? componentName, string? hostName)
    {
        const string sql = """
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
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
    public static List<AlertCurrentEntity> findByHost(IDbConnection connection, string? hostName)
    {
        const string sql = """
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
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
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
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
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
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
            SELECT ad.definition_id AS definitionId, ad.cluster_id AS clusterId, ad.definition_name AS definitionName, ad.service_name AS serviceName, ad.component_name AS componentName, ad.scope AS scope, ad.label AS label, ad.help_url AS helpUrl, ad.description AS description, ad.enabled AS enabled, ad.schedule_interval AS scheduleInterval, ad.source_type AS sourceType, ad.alert_source AS alertSource, ad.hash AS hash, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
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
            SELECT ad.definition_id AS definitionId, ad.cluster_id AS clusterId, ad.definition_name AS definitionName, ad.service_name AS serviceName, ad.component_name AS componentName, ad.scope AS scope, ad.label AS label, ad.help_url AS helpUrl, ad.description AS description, ad.enabled AS enabled, ad.schedule_interval AS scheduleInterval, ad.source_type AS sourceType, ad.alert_source AS alertSource, ad.hash AS hash, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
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
            SELECT ad.definition_id AS definitionId, ad.cluster_id AS clusterId, ad.definition_name AS definitionName, ad.service_name AS serviceName, ad.component_name AS componentName, ad.scope AS scope, ad.label AS label, ad.help_url AS helpUrl, ad.description AS description, ad.enabled AS enabled, ad.schedule_interval AS scheduleInterval, ad.source_type AS sourceType, ad.alert_source AS alertSource, ad.hash AS hash, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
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
            SELECT ad.definition_id AS definitionId, ad.cluster_id AS clusterId, ad.definition_name AS definitionName, ad.service_name AS serviceName, ad.component_name AS componentName, ad.scope AS scope, ad.label AS label, ad.help_url AS helpUrl, ad.description AS description, ad.enabled AS enabled, ad.schedule_interval AS scheduleInterval, ad.source_type AS sourceType, ad.alert_source AS alertSource, ad.hash AS hash, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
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
            SELECT ad.definition_id AS definitionId, ad.cluster_id AS clusterId, ad.definition_name AS definitionName, ad.service_name AS serviceName, ad.component_name AS componentName, ad.scope AS scope, ad.label AS label, ad.help_url AS helpUrl, ad.description AS description, ad.enabled AS enabled, ad.schedule_interval AS scheduleInterval, ad.source_type AS sourceType, ad.alert_source AS alertSource, ad.hash AS hash, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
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
    public static List<AlertDefinitionEntity> findByServiceAndComponent(IDbConnection connection, string serviceName, string? componentName, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS definitionId, ad.cluster_id AS clusterId, ad.definition_name AS definitionName, ad.service_name AS serviceName, ad.component_name AS componentName, ad.scope AS scope, ad.label AS label, ad.help_url AS helpUrl, ad.description AS description, ad.enabled AS enabled, ad.schedule_interval AS scheduleInterval, ad.source_type AS sourceType, ad.alert_source AS alertSource, ad.hash AS hash, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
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
            SELECT ad.definition_id AS definitionId, ad.cluster_id AS clusterId, ad.definition_name AS definitionName, ad.service_name AS serviceName, ad.component_name AS componentName, ad.scope AS scope, ad.label AS label, ad.help_url AS helpUrl, ad.description AS description, ad.enabled AS enabled, ad.schedule_interval AS scheduleInterval, ad.source_type AS sourceType, ad.alert_source AS alertSource, ad.hash AS hash, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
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
            SELECT ad.definition_id AS definitionId, ad.cluster_id AS clusterId, ad.definition_name AS definitionName, ad.service_name AS serviceName, ad.component_name AS componentName, ad.scope AS scope, ad.label AS label, ad.help_url AS helpUrl, ad.description AS description, ad.enabled AS enabled, ad.schedule_interval AS scheduleInterval, ad.source_type AS sourceType, ad.alert_source AS alertSource, ad.hash AS hash, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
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
            SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName, ag.is_default AS isDefault, ag.service_name AS serviceName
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
            SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName, ag.is_default AS isDefault, ag.service_name AS serviceName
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
            SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName, ag.is_default AS isDefault, ag.service_name AS serviceName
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
            SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName, ag.is_default AS isDefault, ag.service_name AS serviceName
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
            SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName, ag.is_default AS isDefault, ag.service_name AS serviceName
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
            SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel, ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp, ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName, ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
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
            SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel, ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp, ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName, ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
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
            SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel, ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp, ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName, ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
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
            SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel, ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp, ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName, ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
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
            SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel, ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp, ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName, ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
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
            SELECT ah.alert_id AS alertId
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
            SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel, ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp, ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName, ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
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
            SELECT ah.alert_id AS alertId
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
            SELECT an.notification_id AS notificationId, an.target_id AS targetId, an.history_id AS historyId, an.notify_state AS notifyState, an.uuid AS uuid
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
            SELECT an.notification_id AS notificationId, an.target_id AS targetId, an.history_id AS historyId, an.notify_state AS notifyState, an.uuid AS uuid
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
            SELECT an.notification_id AS notificationId, an.target_id AS targetId, an.history_id AS historyId, an.notify_state AS notifyState, an.uuid AS uuid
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
            SELECT an.notification_id AS notificationId, an.target_id AS targetId, an.history_id AS historyId, an.notify_state AS notifyState, an.uuid AS uuid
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
            SELECT atg.target_id AS targetId, atg.target_name AS targetName, atg.notification_type AS notificationType, atg.properties AS properties, atg.description AS description, atg.is_global AS isGlobal, atg.is_enabled AS isEnabled
            FROM [{{schema}}].alert_target AS atg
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
            SELECT atg.target_id AS targetId, atg.target_name AS targetName, atg.notification_type AS notificationType, atg.properties AS properties, atg.description AS description, atg.is_global AS isGlobal, atg.is_enabled AS isEnabled
            FROM [{{schema}}].alert_target AS atg
            WHERE atg.is_global = 1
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
            SELECT atg.target_id AS targetId, atg.target_name AS targetName, atg.notification_type AS notificationType, atg.properties AS properties, atg.description AS description, atg.is_global AS isGlobal, atg.is_enabled AS isEnabled
            FROM [{{schema}}].alert_target AS atg
            WHERE atg.target_name = @targetName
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
            SELECT atg.target_id AS targetId, atg.target_name AS targetName, atg.notification_type AS notificationType, atg.properties AS properties, atg.description AS description, atg.is_global AS isGlobal, atg.is_enabled AS isEnabled
            FROM [{{schema}}].alert_target AS atg
            WHERE atg.target_id IN @targetIds
            """;
        return connection.Query<AlertTargetEntity>(sql, new { targetIds }).ToList();
    }
}
```
REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity properties, query methods, query parameters and query classes keep the input spelling in camelCase; the Java property source is named alertSource and helpURL is named helpUrl after their columns.",
    "The namespace of the entity and query files is the Java package org.apache.ambari.server.orm.entities written in dotted form.",
    "Each named query is one query file; the static class is named <Entity>_<query>.",
    "Entity classes carry only the columns of their table; the JPA relationships are not properties, and the paths in the JPQL are translated to INNER JOINs on the foreign-key columns.",
    "Column types follow the database: BIGINT to long, INTEGER to int, SMALLINT to short, VARCHAR and TEXT to string; nullable columns are nullable reference types.",
    "findByDefinitionId compares alert_current.definition_id directly instead of joining alert_definition; the foreign key is NOT NULL, so the rows are the same.",
    "Queries with an IN parameter pass the sequence to Dapper, which expands it; an empty sequence is assumed to yield no rows.",
    "The EclipseLink query-results-cache hints of findByName are not translated; the caller runs each query in a new connection, so no cache applies.",
    "No ORDER BY is added where the JPQL has none; ORDER BY is kept where the JPQL has it.",
    "Projection queries return List<dynamic> with the selected key aliased as alertId.",
    "The TableGenerator of the entities is not a query and is not translated; EAGER fetches are not translated because they do not change the rows returned.",
    "The SQL uses the table aliases ac, ah, ad, ag, an and atg and the schema {{schema}} in every table reference."
  ]
}
```