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
    public string source { get; set; } = string.Empty;
    public long clusterId { get; set; }
    public string? componentName { get; set; }
    public string definitionName { get; set; } = string.Empty;
    public string? label { get; set; }
    public string? helpURL { get; set; }
    public string? description { get; set; }
    public string scope { get; set; } = string.Empty;
    public short enabled { get; set; }
    public string hash { get; set; } = string.Empty;
    public int scheduleInterval { get; set; }
    public string serviceName { get; set; } = string.Empty;
    public string sourceType { get; set; } = string.Empty;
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
    public string? description { get; set; }
    public string notificationType { get; set; } = string.Empty;
    public string? properties { get; set; }
    public string targetName { get; set; } = string.Empty;
    public short isGlobal { get; set; }
    public short isEnabled { get; set; }
}
```

FILE: AlertCurrentEntity.findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAll
{
    public static List<AlertCurrentEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM [{{schema}}].alert_current ac
            """;
        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByCluster
{
    public static List<AlertCurrentEntity> findByCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM [{{schema}}].alert_current ac
            JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
            WHERE ah.cluster_id = @clusterId
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByDefinitionId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionId
{
    public static List<AlertCurrentEntity> findByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM [{{schema}}].alert_current ac
            JOIN [{{schema}}].alert_definition ad ON ad.definition_id = ac.definition_id
            WHERE ad.definition_id = @definitionId
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByService.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByService
{
    public static List<AlertCurrentEntity> findByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string sql = """
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM [{{schema}}].alert_current ac
            JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
            JOIN [{{schema}}].alert_definition ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND ah.service_name = @serviceName
              AND ad.scope IN @inlist
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, serviceName, inlist }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByHostAndName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndName
{
    public static List<AlertCurrentEntity> findByHostAndName(IDbConnection connection, long clusterId, string definitionName, string? hostName)
    {
        const string sql = """
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM [{{schema}}].alert_current ac
            JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
            JOIN [{{schema}}].alert_definition ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND ad.definition_name = @definitionName
              AND ah.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByNameAndNoHost.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHost
{
    public static List<AlertCurrentEntity> findByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        const string sql = """
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM [{{schema}}].alert_current ac
            JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
            JOIN [{{schema}}].alert_definition ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND ad.definition_name = @definitionName
              AND ah.host_name IS NULL
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByHostComponent.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponent
{
    public static List<AlertCurrentEntity> findByHostComponent(IDbConnection connection, string serviceName, string? componentName, string? hostName)
    {
        const string sql = """
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM [{{schema}}].alert_current ac
            JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
            WHERE ah.service_name = @serviceName
              AND ah.component_name = @componentName
              AND ah.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { serviceName, componentName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByHost.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHost
{
    public static List<AlertCurrentEntity> findByHost(IDbConnection connection, string? hostName)
    {
        const string sql = """
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM [{{schema}}].alert_current ac
            JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
            WHERE ah.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByServiceName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceName
{
    public static List<AlertCurrentEntity> findByServiceName(IDbConnection connection, string serviceName)
    {
        const string sql = """
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM [{{schema}}].alert_current ac
            JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
            WHERE ah.service_name = @serviceName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { serviceName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findDisabled.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabled
{
    public static List<AlertCurrentEntity> findDisabled(IDbConnection connection)
    {
        const string sql = """
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM [{{schema}}].alert_current ac
            JOIN [{{schema}}].alert_definition ad ON ad.definition_id = ac.definition_id
            WHERE ad.enabled = 0
            """;
        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAll
{
    public static List<AlertDefinitionEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
                   ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
                   ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled,
                   ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName,
                   ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance,
                   ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            """;
        return connection.Query<AlertDefinitionEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findAllInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInCluster
{
    public static List<AlertDefinitionEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
                   ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
                   ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled,
                   ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName,
                   ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance,
                   ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findAllEnabledInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInCluster
{
    public static List<AlertDefinitionEntity> findAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
                   ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
                   ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled,
                   ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName,
                   ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance,
                   ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.cluster_id = @clusterId
              AND ad.enabled = 1
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByName
{
    public static List<AlertDefinitionEntity> findByName(IDbConnection connection, string definitionName, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
                   ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
                   ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled,
                   ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName,
                   ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance,
                   ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.definition_name = @definitionName
              AND ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { definitionName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findByService.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByService
{
    public static List<AlertDefinitionEntity> findByService(IDbConnection connection, string serviceName, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
                   ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
                   ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled,
                   ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName,
                   ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance,
                   ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.service_name = @serviceName
              AND ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findByServiceAndComponent.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponent
{
    public static List<AlertDefinitionEntity> findByServiceAndComponent(IDbConnection connection, string serviceName, string? componentName, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
                   ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
                   ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled,
                   ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName,
                   ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance,
                   ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.service_name = @serviceName
              AND ad.component_name = @componentName
              AND ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, componentName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findByIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIds
{
    public static List<AlertDefinitionEntity> findByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        const string sql = """
            SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
                   ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
                   ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled,
                   ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName,
                   ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance,
                   ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.definition_id IN @definitionIds
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { definitionIds }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findBySourceType.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceType
{
    public static List<AlertDefinitionEntity> findBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        const string sql = """
            SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
                   ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
                   ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled,
                   ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName,
                   ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance,
                   ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.cluster_id = @clusterId
              AND ad.source_type = @sourceType
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId, sourceType }).ToList();
    }
}
```

FILE: AlertGroupEntity.findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAll
{
    public static List<AlertGroupEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
                   ag.is_default AS isDefault, ag.service_name AS serviceName
            FROM [{{schema}}].alert_group ag
            """;
        return connection.Query<AlertGroupEntity>(sql).ToList();
    }
}
```

FILE: AlertGroupEntity.findAllInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInCluster
{
    public static List<AlertGroupEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
                   ag.is_default AS isDefault, ag.service_name AS serviceName
            FROM [{{schema}}].alert_group ag
            WHERE ag.cluster_id = @clusterId
            """;
        return connection.Query<AlertGroupEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntity.findByNameInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInCluster
{
    public static List<AlertGroupEntity> findByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        const string sql = """
            SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
                   ag.is_default AS isDefault, ag.service_name AS serviceName
            FROM [{{schema}}].alert_group ag
            WHERE ag.group_name = @groupName
              AND ag.cluster_id = @clusterId
            """;
        return connection.Query<AlertGroupEntity>(sql, new { groupName, clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntity.findServiceDefaultGroup.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroup
{
    public static List<AlertGroupEntity> findServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
    {
        const string sql = """
            SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
                   ag.is_default AS isDefault, ag.service_name AS serviceName
            FROM [{{schema}}].alert_group ag
            WHERE ag.cluster_id = @clusterId
              AND ag.service_name = @serviceName
              AND ag.is_default = 1
            """;
        return connection.Query<AlertGroupEntity>(sql, new { clusterId, serviceName }).ToList();
    }
}
```

FILE: AlertGroupEntity.findByIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIds
{
    public static List<AlertGroupEntity> findByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        const string sql = """
            SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
                   ag.is_default AS isDefault, ag.service_name AS serviceName
            FROM [{{schema}}].alert_group ag
            WHERE ag.group_id IN @groupIds
            """;
        return connection.Query<AlertGroupEntity>(sql, new { groupIds }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAll
{
    public static List<AlertHistoryEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
                   ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
                   ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
                   ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
            FROM [{{schema}}].alert_history ah
            """;
        return connection.Query<AlertHistoryEntity>(sql).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInCluster
{
    public static List<AlertHistoryEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
                   ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
                   ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
                   ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
            FROM [{{schema}}].alert_history ah
            WHERE ah.cluster_id = @clusterId
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterWithState.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithState
{
    public static List<AlertHistoryEntity> findAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        const string sql = """
            SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
                   ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
                   ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
                   ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
            FROM [{{schema}}].alert_history ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_state IN @alertStates
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, alertStates }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDates
{
    public static List<AlertHistoryEntity> findAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        const string sql = """
            SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
                   ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
                   ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
                   ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
            FROM [{{schema}}].alert_history ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp BETWEEN @startDate AND @endDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, startDate, endDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDate
{
    public static List<AlertHistoryEntity> findAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = """
            SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
                   ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
                   ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
                   ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
            FROM [{{schema}}].alert_history ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp <= @beforeDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDate
{
    public static List<dynamic> findAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = """
            SELECT ah.alert_id AS alertId
            FROM [{{schema}}].alert_history ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp <= @beforeDate
            """;
        return connection.Query<dynamic>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDate
{
    public static List<AlertHistoryEntity> findAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        const string sql = """
            SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
                   ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
                   ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
                   ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
            FROM [{{schema}}].alert_history ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp >= @afterDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, afterDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionId
{
    public static List<dynamic> findHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT ah.alert_id AS alertId
            FROM [{{schema}}].alert_history ah
            WHERE ah.alert_definition_id = @definitionId
            ORDER BY ah.alert_id
            """;
        return connection.Query<dynamic>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertNoticeEntity.findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAll
{
    public static List<AlertNoticeEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT nt.notification_id AS notificationId, nt.target_id AS targetId, nt.history_id AS historyId,
                   nt.notify_state AS notifyState, nt.uuid AS uuid
            FROM [{{schema}}].alert_notice nt
            """;
        return connection.Query<AlertNoticeEntity>(sql).ToList();
    }
}
```

FILE: AlertNoticeEntity.findByState.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByState
{
    public static List<AlertNoticeEntity> findByState(IDbConnection connection, string notifyState)
    {
        const string sql = """
            SELECT nt.notification_id AS notificationId, nt.target_id AS targetId, nt.history_id AS historyId,
                   nt.notify_state AS notifyState, nt.uuid AS uuid
            FROM [{{schema}}].alert_notice nt
            WHERE nt.notify_state = @notifyState
            ORDER BY nt.notification_id
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { notifyState }).ToList();
    }
}
```

FILE: AlertNoticeEntity.findByUuid.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuid
{
    public static List<AlertNoticeEntity> findByUuid(IDbConnection connection, string uuid)
    {
        const string sql = """
            SELECT nt.notification_id AS notificationId, nt.target_id AS targetId, nt.history_id AS historyId,
                   nt.notify_state AS notifyState, nt.uuid AS uuid
            FROM [{{schema}}].alert_notice nt
            WHERE nt.uuid = @uuid
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { uuid }).ToList();
    }
}
```

FILE: AlertNoticeEntity.findByHistoryIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIds
{
    public static List<AlertNoticeEntity> findByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        const string sql = """
            SELECT nt.notification_id AS notificationId, nt.target_id AS targetId, nt.history_id AS historyId,
                   nt.notify_state AS notifyState, nt.uuid AS uuid
            FROM [{{schema}}].alert_notice nt
            WHERE nt.history_id IN @historyIds
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { historyIds }).ToList();
    }
}
```

FILE: AlertTargetEntity.findAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAll
{
    public static List<AlertTargetEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT tg.target_id AS targetId, tg.description AS description, tg.notification_type AS notificationType,
                   tg.properties AS properties, tg.target_name AS targetName, tg.is_global AS isGlobal,
                   tg.is_enabled AS isEnabled
            FROM [{{schema}}].alert_target tg
            """;
        return connection.Query<AlertTargetEntity>(sql).ToList();
    }
}
```

FILE: AlertTargetEntity.findAllGlobal.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobal
{
    public static List<AlertTargetEntity> findAllGlobal(IDbConnection connection)
    {
        const string sql = """
            SELECT tg.target_id AS targetId, tg.description AS description, tg.notification_type AS notificationType,
                   tg.properties AS properties, tg.target_name AS targetName, tg.is_global AS isGlobal,
                   tg.is_enabled AS isEnabled
            FROM [{{schema}}].alert_target tg
            WHERE tg.is_global = 1
            """;
        return connection.Query<AlertTargetEntity>(sql).ToList();
    }
}
```

FILE: AlertTargetEntity.findByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByName
{
    public static List<AlertTargetEntity> findByName(IDbConnection connection, string targetName)
    {
        const string sql = """
            SELECT tg.target_id AS targetId, tg.description AS description, tg.notification_type AS notificationType,
                   tg.properties AS properties, tg.target_name AS targetName, tg.is_global AS isGlobal,
                   tg.is_enabled AS isEnabled
            FROM [{{schema}}].alert_target tg
            WHERE tg.target_name = @targetName
            """;
        return connection.Query<AlertTargetEntity>(sql, new { targetName }).ToList();
    }
}
```

FILE: AlertTargetEntity.findByIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIds
{
    public static List<AlertTargetEntity> findByIds(IDbConnection connection, IEnumerable<long> targetIds)
    {
        const string sql = """
            SELECT tg.target_id AS targetId, tg.description AS description, tg.notification_type AS notificationType,
                   tg.properties AS properties, tg.target_name AS targetName, tg.is_global AS isGlobal,
                   tg.is_enabled AS isEnabled
            FROM [{{schema}}].alert_target tg
            WHERE tg.target_id IN @targetIds
            """;
        return connection.Query<AlertTargetEntity>(sql, new { targetIds }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Eight queries are not translated, as the excerpt notes say: AlertCurrentEntity.removeByHistoryId, removeByHistoryIds and removeByDefinitionId; AlertDefinitionEntity.findByServiceMaster; AlertGroupEntity.findByAssociatedDefinition; AlertHistoryEntity.removeByDefinitionId and removeInClusterBeforeDate; AlertNoticeEntity.removeByHistoryIds. The remaining 39 queries are translated, one file each.",
    "The element collection alertStates of AlertTargetEntity and the association clusterEntity of AlertDefinitionEntity are not translated; the entity classes carry only the scalar columns of their tables.",
    "AlertNoticeEntity carries targetId, read from target_id, although the Java entity maps that column through the alertTarget association; it is kept so that the entity returns every column of alert_notice.",
    "Property names of the entity classes keep the Java field names (for example alertId, helpURL, isDefault); the Java field source maps to the column alert_source, and the query aliases map every column to its property.",
    "Entity property types follow the DDL: BIGINT as long, INTEGER as int, SMALLINT as short, VARCHAR and TEXT as string; a column that allows NULL is string?, a NOT NULL text column is string initialised to string.Empty.",
    "The Java enum-typed columns are read as strings, as the excerpt rewrote them.",
    "The JPQL paths through associations are translated as explicit inner joins on the foreign-key columns (alert_current.history_id to alert_history.alert_id, alert_current.definition_id to alert_definition.definition_id, alert_history.alert_definition_id to alert_definition.definition_id); the foreign keys of the DDL make these joins equal to the JPQL implicit joins.",
    "Parameters are typed as follows: identifiers, counts and timestamps as long (the Java types of startDate, endDate, beforeDate and afterDate are not in the input); IN lists as IEnumerable of the element type; nullable comparisons such as hostName, componentName as string?.",
    "IN @name lists rely on Dapper's expansion of enumerable parameters; an empty list produces no rows.",
    "The query methods keep the query names from the input (findAll, findByCluster, ...); each query is held by a public static class named <Entity>_<query>, since a dot cannot appear in a C# identifier. The method names are not converted to PascalCase.",
    "Projection queries (findAllIdsInClusterBeforeDate, findHistoryIdsByDefinitionId) return List<dynamic> with one column, alertId, as Dapper's dynamic rows.",
    "The EclipseLink query-results-cache hints of findByName are dropped; they affect caching, not the rows returned.",
    "The ORDER BY clauses are kept only where the JPQL has them (findByState and findHistoryIdsByDefinitionId).",
    "Table aliases are short (ac, ah, ad, ag, nt, tg) so that none collides with a reserved word of T-SQL; every table is written as [{{schema}}].<table>.",
    "The raw string literals used for the SQL require C# 11 or later; the target is C# 14 on .NET 10.",
    "The namespace org.apache.ambari.server.orm.entities of the input is kept as a file-scoped namespace in every file.",
    "No query was executed and no file was read or written; the translation is unverified against the database."
  ]
}
```