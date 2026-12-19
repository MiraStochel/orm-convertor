FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_current", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_definition", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_group", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_history", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_notice", Schema = "{{schema}}")]
public class AlertNoticeEntity
{
    public long notificationId { get; set; }
    public string notifyState { get; set; } = string.Empty;
    public string uuid { get; set; } = string.Empty;
    public long historyId { get; set; }
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_target", Schema = "{{schema}}")]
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
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM [{{schema}}].alert_current AS ac
            """;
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
        const string sql = """
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM [{{schema}}].alert_current AS ac
            INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = ac.history_id
            WHERE h.cluster_id = @clusterId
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
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM [{{schema}}].alert_current AS ac
            INNER JOIN [{{schema}}].alert_definition AS d ON d.definition_id = ac.definition_id
            WHERE d.definition_id = @definitionId
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertCurrentEntity_findByService.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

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
            FROM [{{schema}}].alert_current AS ac
            INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = ac.history_id
            INNER JOIN [{{schema}}].alert_definition AS hd ON hd.definition_id = h.alert_definition_id
            WHERE h.cluster_id = @clusterId
              AND h.service_name = @serviceName
              AND hd.scope IN @inlist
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
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM [{{schema}}].alert_current AS ac
            INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = ac.history_id
            INNER JOIN [{{schema}}].alert_definition AS hd ON hd.definition_id = h.alert_definition_id
            WHERE h.cluster_id = @clusterId
              AND hd.definition_name = @definitionName
              AND h.host_name = @hostName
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
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM [{{schema}}].alert_current AS ac
            INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = ac.history_id
            INNER JOIN [{{schema}}].alert_definition AS hd ON hd.definition_id = h.alert_definition_id
            WHERE h.cluster_id = @clusterId
              AND hd.definition_name = @definitionName
              AND h.host_name IS NULL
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
    public static List<AlertCurrentEntity> findByHostComponent(IDbConnection connection, string serviceName, string componentName, string? hostName)
    {
        const string sql = """
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM [{{schema}}].alert_current AS ac
            INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = ac.history_id
            WHERE h.service_name = @serviceName
              AND h.component_name = @componentName
              AND h.host_name = @hostName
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
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM [{{schema}}].alert_current AS ac
            INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = ac.history_id
            WHERE h.host_name = @hostName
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
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM [{{schema}}].alert_current AS ac
            INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = ac.history_id
            WHERE h.service_name = @serviceName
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
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM [{{schema}}].alert_current AS ac
            INNER JOIN [{{schema}}].alert_definition AS d ON d.definition_id = ac.definition_id
            WHERE d.enabled = 0
            """;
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
        const string sql = """
            SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
                   ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
                   ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
                   ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
                   ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
                   ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS ad
            """;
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
        const string sql = """
            SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
                   ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
                   ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
                   ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
                   ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
                   ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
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
            SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
                   ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
                   ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
                   ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
                   ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
                   ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS ad
            WHERE ad.cluster_id = @clusterId
              AND ad.enabled = 1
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
            SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
                   ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
                   ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
                   ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
                   ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
                   ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS ad
            WHERE ad.definition_name = @definitionName
              AND ad.cluster_id = @clusterId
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
            SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
                   ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
                   ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
                   ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
                   ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
                   ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS ad
            WHERE ad.service_name = @serviceName
              AND ad.cluster_id = @clusterId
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
            SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
                   ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
                   ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
                   ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
                   ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
                   ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS ad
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
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIds
{
    public static List<AlertDefinitionEntity> findByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        const string sql = """
            SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
                   ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
                   ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
                   ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
                   ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
                   ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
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
            SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
                   ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
                   ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
                   ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
                   ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
                   ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS ad
            WHERE ad.cluster_id = @clusterId
              AND ad.source_type = @sourceType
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
            SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
                   ag.is_default AS isDefault, ag.service_name AS serviceName
            FROM [{{schema}}].alert_group AS ag
            """;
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
        const string sql = """
            SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
                   ag.is_default AS isDefault, ag.service_name AS serviceName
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
            SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
                   ag.is_default AS isDefault, ag.service_name AS serviceName
            FROM [{{schema}}].alert_group AS ag
            WHERE ag.group_name = @groupName
              AND ag.cluster_id = @clusterId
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
            SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
                   ag.is_default AS isDefault, ag.service_name AS serviceName
            FROM [{{schema}}].alert_group AS ag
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
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIds
{
    public static List<AlertGroupEntity> findByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        const string sql = """
            SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
                   ag.is_default AS isDefault, ag.service_name AS serviceName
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
            SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
                   ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
                   ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
                   ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
            FROM [{{schema}}].alert_history AS ah
            """;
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
        const string sql = """
            SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
                   ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
                   ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
                   ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
            FROM [{{schema}}].alert_history AS ah
            WHERE ah.cluster_id = @clusterId
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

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
            FROM [{{schema}}].alert_history AS ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_state IN @alertStates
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
            SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
                   ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
                   ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
                   ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
            FROM [{{schema}}].alert_history AS ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp BETWEEN @startDate AND @endDate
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
            SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
                   ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
                   ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
                   ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
            FROM [{{schema}}].alert_history AS ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp <= @beforeDate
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
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp <= @beforeDate
            """;
        return connection.Query(sql, new { clusterId, beforeDate }).ToList();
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
            SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
                   ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
                   ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
                   ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
            FROM [{{schema}}].alert_history AS ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp >= @afterDate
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
        return connection.Query(sql, new { definitionId }).ToList();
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
            SELECT an.notification_id AS notificationId, an.notify_state AS notifyState,
                   an.uuid AS uuid, an.history_id AS historyId
            FROM [{{schema}}].alert_notice AS an
            """;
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
        const string sql = """
            SELECT an.notification_id AS notificationId, an.notify_state AS notifyState,
                   an.uuid AS uuid, an.history_id AS historyId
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
            SELECT an.notification_id AS notificationId, an.notify_state AS notifyState,
                   an.uuid AS uuid, an.history_id AS historyId
            FROM [{{schema}}].alert_notice AS an
            WHERE an.uuid = @uuid
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { uuid }).ToList();
    }
}
```

FILE: AlertNoticeEntity_findByHistoryIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIds
{
    public static List<AlertNoticeEntity> findByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        const string sql = """
            SELECT an.notification_id AS notificationId, an.notify_state AS notifyState,
                   an.uuid AS uuid, an.history_id AS historyId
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
            SELECT tg.target_id AS targetId, tg.description AS description,
                   tg.notification_type AS notificationType, tg.properties AS properties,
                   tg.target_name AS targetName, tg.is_global AS isGlobal, tg.is_enabled AS isEnabled
            FROM [{{schema}}].alert_target AS tg
            """;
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
        const string sql = """
            SELECT tg.target_id AS targetId, tg.description AS description,
                   tg.notification_type AS notificationType, tg.properties AS properties,
                   tg.target_name AS targetName, tg.is_global AS isGlobal, tg.is_enabled AS isEnabled
            FROM [{{schema}}].alert_target AS tg
            WHERE tg.is_global = 1
            """;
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
        const string sql = """
            SELECT tg.target_id AS targetId, tg.description AS description,
                   tg.notification_type AS notificationType, tg.properties AS properties,
                   tg.target_name AS targetName, tg.is_global AS isGlobal, tg.is_enabled AS isEnabled
            FROM [{{schema}}].alert_target AS tg
            WHERE tg.target_name = @targetName
            """;
        return connection.Query<AlertTargetEntity>(sql, new { targetName }).ToList();
    }
}
```

FILE: AlertTargetEntity_findByIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIds
{
    public static List<AlertTargetEntity> findByIds(IDbConnection connection, IEnumerable<long> targetIds)
    {
        const string sql = """
            SELECT tg.target_id AS targetId, tg.description AS description,
                   tg.notification_type AS notificationType, tg.properties AS properties,
                   tg.target_name AS targetName, tg.is_global AS isGlobal, tg.is_enabled AS isEnabled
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
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the Java package org.apache.ambari.server.orm.entities is used verbatim as the file-scoped C# namespace, since the input has one.",
    "Entity classes hold only the scalar columns of their own table. The Java associations (alertHistory, alertDefinition, alertGroups, alertTargets, alertTarget, alertNotices, clusterEntity) are not mapped and are not populated, so rows returned by the queries carry the entity's own columns only.",
    "Property names follow the Java field names as the input spells them (for example source for alert_source, helpURL for help_url, isDefault for is_default). Each SQL select aliases the column to that property name, because Dapper matches by name and the columns are snake_case.",
    "Entity properties are typed from the columns: BIGINT to long, INTEGER to int, SMALLINT to short, TEXT and VARCHAR to string, nullable columns to nullable reference types; NOT NULL columns without a nullable marker are non-nullable strings initialised to string.Empty.",
    "The Java enum-typed columns (maintenance_state, firmness, alert_state, notify_state, scope, source_type) are read as strings holding the constant names, as the excerpt rewrote them.",
    "The table attribute System.ComponentModel.DataAnnotations.Schema.TableAttribute carries the table name and the {{schema}} schema; it is part of the .NET base class library and needs no package. Dapper does not read it.",
    "Dapper maps rows to properties by name, case-insensitively, through the aliases above; no DefaultTypeMap or global configuration is needed.",
    "Each query file is a static class named <Entity>_<query> with a method named <query>; the file name is <Entity>_<query>.cs, with an underscore in place of the dot of the JPQL query name.",
    "Entity-returning queries use Query<TEntity>. Projection queries (findAllIdsInClusterBeforeDate, findHistoryIdsByDefinitionId) use the non-generic Query and return List<dynamic>.",
    "JPQL path expressions in WHERE that cross an association are translated to INNER JOIN on the foreign key (alert_current.history_id to alert_history.alert_id, alert_current.definition_id to alert_definition.definition_id, alert_history.alert_definition_id to alert_definition.definition_id). The foreign keys are NOT NULL, so the inner join does not drop rows that the JPQL would keep.",
    "Collection parameters (inlist, alertStates, definitionIds, groupIds, historyIds, targetIds) are IEnumerable and are used with IN @name, which Dapper expands. An empty collection gives IN (NULL), which returns no rows; JPQL would reject an empty IN list, so no valid input is affected.",
    "Nullable parameters (hostName, componentName) are declared as nullable; SQL equality with NULL matches nothing, as in JPQL.",
    "EclipseLink query-results-cache hints on findByName are dropped: they affect caching, not the rows returned.",
    "Queries left out by the excerpt are not translated: the bulk deletes removeByHistoryId, removeByHistoryIds, removeByDefinitionId, removeInClusterBeforeDate, and removeByHistoryIds of AlertNoticeEntity; the query findByServiceMaster (enum constant by Java path); and findByAssociatedDefinition (MEMBER OF with an entity parameter). The excerpt's note says these are not read.",
    "The element collection alertStates of AlertTargetEntity and the table alert_target_states are not mapped, as the excerpt leaves them out.",
    "ORDER BY clauses are kept only where the JPQL has them (findByState, findHistoryIdsByDefinitionId). Queries without ORDER BY have no defined row order, as in JPQL.",
    "The SQL uses the [{{schema}}] bracketed qualifier on every table, and the Table attribute carries the schema placeholder unquoted in a string literal, to be replaced before compilation.",
    "Method parameter names and types follow the JPQL parameter names: clusterId, definitionId, serviceName, componentName, hostName, definitionName, sourceType, definitionIds, groupName, groupIds, notifyState, uuid, historyIds, alertStates, startDate, endDate, beforeDate, afterDate, targetName, targetIds, inlist, with long for the BIGINT-typed ones and string for the VARCHAR-typed ones.",
    "Raw string literals (C# 11 and later) hold the SQL text as constants; the files use only System.Data, Dapper and the implicit usings System.Collections.Generic and System.Linq, plus System.ComponentModel.DataAnnotations.Schema in the entity files and System.Collections.Generic where an IEnumerable parameter is declared."
  ]
}
```