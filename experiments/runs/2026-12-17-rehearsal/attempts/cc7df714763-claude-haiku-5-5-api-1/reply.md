FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity
{
    public long alertId { get; set; }
    public long historyId { get; set; }
    public long definitionId { get; set; }
    public long latestTimestamp { get; set; }
    public string? maintenanceState { get; set; } = "OFF";
    public long originalTimestamp { get; set; }
    public string? latestText { get; set; }
    public long occurrences { get; set; } = 1;
    public string firmness { get; set; } = "HARD";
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
    public string? scope { get; set; }
    public int enabled { get; set; } = 1;
    public string hash { get; set; } = string.Empty;
    public int scheduleInterval { get; set; }
    public string serviceName { get; set; } = string.Empty;
    public string sourceType { get; set; } = string.Empty;
    public int ignoreHost { get; set; } = 0;
    public int repeatTolerance { get; set; } = 1;
    public short repeatToleranceEnabled { get; set; } = 0;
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
    public int isDefault { get; set; } = 0;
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
    public string notifyState { get; set; } = string.Empty;
    public string uuid { get; set; } = string.Empty;
    public long historyId { get; set; }
    public long targetId { get; set; }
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
    public short isGlobal { get; set; } = 0;
    public short isEnabled { get; set; } = 1;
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
            SELECT alert.alert_id AS alertId, alert.history_id AS historyId, alert.definition_id AS definitionId,
                   alert.latest_timestamp AS latestTimestamp, alert.maintenance_state AS maintenanceState,
                   alert.original_timestamp AS originalTimestamp, alert.latest_text AS latestText,
                   alert.occurrences AS occurrences, alert.firmness AS firmness
            FROM {{schema}}.alert_current alert
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { }).ToList();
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
            SELECT alert.alert_id AS alertId, alert.history_id AS historyId, alert.definition_id AS definitionId,
                   alert.latest_timestamp AS latestTimestamp, alert.maintenance_state AS maintenanceState,
                   alert.original_timestamp AS originalTimestamp, alert.latest_text AS latestText,
                   alert.occurrences AS occurrences, alert.firmness AS firmness
            FROM {{schema}}.alert_current alert
            INNER JOIN {{schema}}.alert_history h ON h.alert_id = alert.history_id
            WHERE h.cluster_id = @clusterId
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
            SELECT alert.alert_id AS alertId, alert.history_id AS historyId, alert.definition_id AS definitionId,
                   alert.latest_timestamp AS latestTimestamp, alert.maintenance_state AS maintenanceState,
                   alert.original_timestamp AS originalTimestamp, alert.latest_text AS latestText,
                   alert.occurrences AS occurrences, alert.firmness AS firmness
            FROM {{schema}}.alert_current alert
            WHERE alert.definition_id = @definitionId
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
            SELECT alert.alert_id AS alertId, alert.history_id AS historyId, alert.definition_id AS definitionId,
                   alert.latest_timestamp AS latestTimestamp, alert.maintenance_state AS maintenanceState,
                   alert.original_timestamp AS originalTimestamp, alert.latest_text AS latestText,
                   alert.occurrences AS occurrences, alert.firmness AS firmness
            FROM {{schema}}.alert_current alert
            INNER JOIN {{schema}}.alert_history h ON h.alert_id = alert.history_id
            INNER JOIN {{schema}}.alert_definition hd ON hd.definition_id = h.alert_definition_id
            WHERE h.cluster_id = @clusterId
              AND h.service_name = @serviceName
              AND hd.scope IN @inlist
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
    public static List<AlertCurrentEntity> findByHostAndName(IDbConnection connection, long clusterId, string definitionName, string hostName)
    {
        const string sql = """
            SELECT alert.alert_id AS alertId, alert.history_id AS historyId, alert.definition_id AS definitionId,
                   alert.latest_timestamp AS latestTimestamp, alert.maintenance_state AS maintenanceState,
                   alert.original_timestamp AS originalTimestamp, alert.latest_text AS latestText,
                   alert.occurrences AS occurrences, alert.firmness AS firmness
            FROM {{schema}}.alert_current alert
            INNER JOIN {{schema}}.alert_history h ON h.alert_id = alert.history_id
            INNER JOIN {{schema}}.alert_definition hd ON hd.definition_id = h.alert_definition_id
            WHERE h.cluster_id = @clusterId
              AND hd.definition_name = @definitionName
              AND h.host_name = @hostName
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
            SELECT alert.alert_id AS alertId, alert.history_id AS historyId, alert.definition_id AS definitionId,
                   alert.latest_timestamp AS latestTimestamp, alert.maintenance_state AS maintenanceState,
                   alert.original_timestamp AS originalTimestamp, alert.latest_text AS latestText,
                   alert.occurrences AS occurrences, alert.firmness AS firmness
            FROM {{schema}}.alert_current alert
            INNER JOIN {{schema}}.alert_history h ON h.alert_id = alert.history_id
            INNER JOIN {{schema}}.alert_definition hd ON hd.definition_id = h.alert_definition_id
            WHERE h.cluster_id = @clusterId
              AND hd.definition_name = @definitionName
              AND h.host_name IS NULL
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
    public static List<AlertCurrentEntity> findByHostComponent(IDbConnection connection, string serviceName, string componentName, string hostName)
    {
        const string sql = """
            SELECT alert.alert_id AS alertId, alert.history_id AS historyId, alert.definition_id AS definitionId,
                   alert.latest_timestamp AS latestTimestamp, alert.maintenance_state AS maintenanceState,
                   alert.original_timestamp AS originalTimestamp, alert.latest_text AS latestText,
                   alert.occurrences AS occurrences, alert.firmness AS firmness
            FROM {{schema}}.alert_current alert
            INNER JOIN {{schema}}.alert_history h ON h.alert_id = alert.history_id
            WHERE h.service_name = @serviceName
              AND h.component_name = @componentName
              AND h.host_name = @hostName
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
    public static List<AlertCurrentEntity> findByHost(IDbConnection connection, string hostName)
    {
        const string sql = """
            SELECT alert.alert_id AS alertId, alert.history_id AS historyId, alert.definition_id AS definitionId,
                   alert.latest_timestamp AS latestTimestamp, alert.maintenance_state AS maintenanceState,
                   alert.original_timestamp AS originalTimestamp, alert.latest_text AS latestText,
                   alert.occurrences AS occurrences, alert.firmness AS firmness
            FROM {{schema}}.alert_current alert
            INNER JOIN {{schema}}.alert_history h ON h.alert_id = alert.history_id
            WHERE h.host_name = @hostName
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
            SELECT alert.alert_id AS alertId, alert.history_id AS historyId, alert.definition_id AS definitionId,
                   alert.latest_timestamp AS latestTimestamp, alert.maintenance_state AS maintenanceState,
                   alert.original_timestamp AS originalTimestamp, alert.latest_text AS latestText,
                   alert.occurrences AS occurrences, alert.firmness AS firmness
            FROM {{schema}}.alert_current alert
            INNER JOIN {{schema}}.alert_history h ON h.alert_id = alert.history_id
            WHERE h.service_name = @serviceName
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
            SELECT alert.alert_id AS alertId, alert.history_id AS historyId, alert.definition_id AS definitionId,
                   alert.latest_timestamp AS latestTimestamp, alert.maintenance_state AS maintenanceState,
                   alert.original_timestamp AS originalTimestamp, alert.latest_text AS latestText,
                   alert.occurrences AS occurrences, alert.firmness AS firmness
            FROM {{schema}}.alert_current alert
            INNER JOIN {{schema}}.alert_definition d ON d.definition_id = alert.definition_id
            WHERE d.enabled = 0
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { }).ToList();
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
            FROM {{schema}}.alert_definition ad
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { }).ToList();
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
            FROM {{schema}}.alert_definition ad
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
            FROM {{schema}}.alert_definition ad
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
            FROM {{schema}}.alert_definition ad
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
            FROM {{schema}}.alert_definition ad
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
    public static List<AlertDefinitionEntity> findByServiceAndComponent(IDbConnection connection, string serviceName, string componentName, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
                   ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
                   ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled,
                   ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName,
                   ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance,
                   ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM {{schema}}.alert_definition ad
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
            FROM {{schema}}.alert_definition ad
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
            FROM {{schema}}.alert_definition ad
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
            FROM {{schema}}.alert_group ag
            """;
        return connection.Query<AlertGroupEntity>(sql, new { }).ToList();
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
            FROM {{schema}}.alert_group ag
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
            FROM {{schema}}.alert_group ag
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
            FROM {{schema}}.alert_group ag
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
            FROM {{schema}}.alert_group ag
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
            FROM {{schema}}.alert_history ah
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { }).ToList();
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
            FROM {{schema}}.alert_history ah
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
            FROM {{schema}}.alert_history ah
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
            FROM {{schema}}.alert_history ah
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
            FROM {{schema}}.alert_history ah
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
            FROM {{schema}}.alert_history ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp <= @beforeDate
            """;
        return connection.Query(sql, new { clusterId, beforeDate }).ToList();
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
            FROM {{schema}}.alert_history ah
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
            FROM {{schema}}.alert_history ah
            WHERE ah.alert_definition_id = @definitionId
            ORDER BY ah.alert_id
            """;
        return connection.Query(sql, new { definitionId }).ToList();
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
            SELECT notice.notification_id AS notificationId, notice.notify_state AS notifyState, notice.uuid AS uuid,
                   notice.history_id AS historyId, notice.target_id AS targetId
            FROM {{schema}}.alert_notice notice
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { }).ToList();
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
            SELECT notice.notification_id AS notificationId, notice.notify_state AS notifyState, notice.uuid AS uuid,
                   notice.history_id AS historyId, notice.target_id AS targetId
            FROM {{schema}}.alert_notice notice
            WHERE notice.notify_state = @notifyState
            ORDER BY notice.notification_id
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
            SELECT notice.notification_id AS notificationId, notice.notify_state AS notifyState, notice.uuid AS uuid,
                   notice.history_id AS historyId, notice.target_id AS targetId
            FROM {{schema}}.alert_notice notice
            WHERE notice.uuid = @uuid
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
            SELECT notice.notification_id AS notificationId, notice.notify_state AS notifyState, notice.uuid AS uuid,
                   notice.history_id AS historyId, notice.target_id AS targetId
            FROM {{schema}}.alert_notice notice
            WHERE notice.history_id IN @historyIds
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
            SELECT alertTarget.target_id AS targetId, alertTarget.description AS description,
                   alertTarget.notification_type AS notificationType, alertTarget.properties AS properties,
                   alertTarget.target_name AS targetName, alertTarget.is_global AS isGlobal,
                   alertTarget.is_enabled AS isEnabled
            FROM {{schema}}.alert_target alertTarget
            """;
        return connection.Query<AlertTargetEntity>(sql, new { }).ToList();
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
            SELECT alertTarget.target_id AS targetId, alertTarget.description AS description,
                   alertTarget.notification_type AS notificationType, alertTarget.properties AS properties,
                   alertTarget.target_name AS targetName, alertTarget.is_global AS isGlobal,
                   alertTarget.is_enabled AS isEnabled
            FROM {{schema}}.alert_target alertTarget
            WHERE alertTarget.is_global = 1
            """;
        return connection.Query<AlertTargetEntity>(sql, new { }).ToList();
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
            SELECT alertTarget.target_id AS targetId, alertTarget.description AS description,
                   alertTarget.notification_type AS notificationType, alertTarget.properties AS properties,
                   alertTarget.target_name AS targetName, alertTarget.is_global AS isGlobal,
                   alertTarget.is_enabled AS isEnabled
            FROM {{schema}}.alert_target alertTarget
            WHERE alertTarget.target_name = @targetName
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
            SELECT alertTarget.target_id AS targetId, alertTarget.description AS description,
                   alertTarget.notification_type AS notificationType, alertTarget.properties AS properties,
                   alertTarget.target_name AS targetName, alertTarget.is_global AS isGlobal,
                   alertTarget.is_enabled AS isEnabled
            FROM {{schema}}.alert_target alertTarget
            WHERE alertTarget.target_id IN @targetIds
            """;
        return connection.Query<AlertTargetEntity>(sql, new { targetIds }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity namespace is the Java package org.apache.ambari.server.orm.entities, kept as a C# namespace; query classes sit in the same namespace.",
    "Names are kept as the input has them: entity classes and their camelCase Java field names as properties, query names as method names (e.g. findAll), each query class named <Entity>_<query> so the query name stays whole.",
    "Entity classes carry only column-backed properties. Navigation associations (alertHistory, alertDefinition, alertTarget, alertGroups, alertDefinitions, alertTargets, alertNotices) are not properties; AlertNoticeEntity gets targetId for the target_id column that its alertTarget association maps.",
    "Java types map to C#: Long to long, Integer to int, Short to short, String to string, Lob text to string. Columns with nullable=false (or not nullable by JPA default for primitives) are non-nullable; columns without nullable=false are nullable (string?, or left as value type where the input is a primitive wrapper with nullable=false).",
    "Enum-typed columns (maintenance_state, firmness, alert_state, notify_state, scope, source_type) are strings, as the input itself rewrote them.",
    "Column types in SQL Server 2022 are assumed compatible with these C# types (bigint, int, smallint, varchar/nvarchar, text/varchar(max)); the column types were not given and were not verified.",
    "Every SQL column is aliased to the property name, so the mapping does not depend on Dapper's default column-name matching.",
    "JPQL path expressions in WHERE clauses are translated to INNER JOIN, the usual EclipseLink semantics; joins use short aliases h, hd, d, ad, ag, ah, notice and alertTarget.",
    "Bulk delete (write) queries are left out as the input notes say: AlertCurrentEntity.removeByHistoryId, removeByHistoryIds, removeByDefinitionId; AlertHistoryEntity.removeByDefinitionId, removeInClusterBeforeDate; AlertNoticeEntity.removeByHistoryIds.",
    "Also left out, as the input notes say: AlertDefinitionEntity.findByServiceMaster (enum by Java path), AlertGroupEntity.findByAssociatedDefinition (MEMBER OF with an entity), and the element collection alertStates of AlertTargetEntity.",
    "EclipseLink query-results-cache hints on AlertDefinitionEntity.findByName have no Dapper equivalent and are dropped; no caching is translated.",
    "Named parameters :name are written as @name; the method parameters carry the same names, and the anonymous objects pass them by name. Parameter C# types follow the mapped attribute types (Long to long, String to string, collections of them to IEnumerable).",
    "IN parameters (inlist, definitionIds, groupIds, alertStates, historyIds, targetIds) use Dapper list expansion with 'IN @name' without parentheses.",
    "Projection queries (findAllIdsInClusterBeforeDate, findHistoryIdsByDefinitionId) return List<dynamic> through the non-generic Query, with the single column alertId.",
    "The ORDER BY clauses of the input (findByState, findHistoryIdsByDefinitionId) are kept.",
    "Parameterless queries are called with an empty anonymous object, new { }.",
    "Null semantics are kept as in JPQL: comparisons like h.host_name = @hostName never match NULL; IS NULL is used where the JPQL has IS NULL.",
    "The Java default field values are kept as C# initializers (maintenanceState 'OFF', occurrences 1, firmness 'HARD', enabled 1, ignoreHost 0, repeatTolerance 1, repeatToleranceEnabled 0, isDefault 0, isGlobal 0, isEnabled 1); non-null strings without a Java default are initialised to string.Empty to satisfy nullable analysis. Dapper overwrites them with the row values.",
    "Entity equals, hashCode, toString, lifecycle callbacks (@PreRemove), cascades, the generators (TableGenerator) and the uniqueness constraints are not translated; the task covers data access only.",
    "Every table is written as {{schema}}.<table>, and no table is created, altered or dropped.",
    "Dapper, not a database driver, is the only package; the connection is the IDbConnection that the caller supplies."
  ]
}
```