FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("{{schema}}.alert_current")]
public class AlertCurrentEntity
{
    [Column("alert_id")]
    public long alertId { get; set; }

    [Column("history_id")]
    public long historyId { get; set; }

    [Column("definition_id")]
    public long definitionId { get; set; }

    [Column("latest_timestamp")]
    public long latestTimestamp { get; set; }

    [Column("maintenance_state")]
    public string? maintenanceState { get; set; }

    [Column("original_timestamp")]
    public long originalTimestamp { get; set; }

    [Column("latest_text")]
    public string? latestText { get; set; }

    [Column("occurrences")]
    public long occurrences { get; set; }

    [Column("firmness")]
    public string firmness { get; set; } = string.Empty;
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("{{schema}}.alert_definition")]
public class AlertDefinitionEntity
{
    [Column("definition_id")]
    public long definitionId { get; set; }

    [Column("alert_source")]
    public string source { get; set; } = string.Empty;

    [Column("cluster_id")]
    public long clusterId { get; set; }

    [Column("component_name")]
    public string? componentName { get; set; }

    [Column("definition_name")]
    public string definitionName { get; set; } = string.Empty;

    [Column("label")]
    public string? label { get; set; }

    [Column("help_url")]
    public string? helpURL { get; set; }

    [Column("description")]
    public string? description { get; set; }

    [Column("scope")]
    public string? scope { get; set; }

    [Column("enabled")]
    public int enabled { get; set; }

    [Column("hash")]
    public string hash { get; set; } = string.Empty;

    [Column("schedule_interval")]
    public int scheduleInterval { get; set; }

    [Column("service_name")]
    public string serviceName { get; set; } = string.Empty;

    [Column("source_type")]
    public string sourceType { get; set; } = string.Empty;

    [Column("ignore_host")]
    public int ignoreHost { get; set; }

    [Column("repeat_tolerance")]
    public int repeatTolerance { get; set; }

    [Column("repeat_tolerance_enabled")]
    public short repeatToleranceEnabled { get; set; }
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("{{schema}}.alert_group")]
public class AlertGroupEntity
{
    [Column("group_id")]
    public long groupId { get; set; }

    [Column("cluster_id")]
    public long clusterId { get; set; }

    [Column("group_name")]
    public string groupName { get; set; } = string.Empty;

    [Column("is_default")]
    public int isDefault { get; set; }

    [Column("service_name")]
    public string? serviceName { get; set; }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("{{schema}}.alert_history")]
public class AlertHistoryEntity
{
    [Column("alert_id")]
    public long alertId { get; set; }

    [Column("alert_instance")]
    public string? alertInstance { get; set; }

    [Column("alert_label")]
    public string? alertLabel { get; set; }

    [Column("alert_state")]
    public string alertState { get; set; } = string.Empty;

    [Column("alert_text")]
    public string? alertText { get; set; }

    [Column("alert_timestamp")]
    public long alertTimestamp { get; set; }

    [Column("cluster_id")]
    public long clusterId { get; set; }

    [Column("component_name")]
    public string? componentName { get; set; }

    [Column("host_name")]
    public string? hostName { get; set; }

    [Column("service_name")]
    public string serviceName { get; set; } = string.Empty;

    [Column("alert_definition_id")]
    public long alertDefinitionId { get; set; }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("{{schema}}.alert_notice")]
public class AlertNoticeEntity
{
    [Column("notification_id")]
    public long notificationId { get; set; }

    [Column("notify_state")]
    public string notifyState { get; set; } = string.Empty;

    [Column("uuid")]
    public string uuid { get; set; } = string.Empty;

    [Column("history_id")]
    public long historyId { get; set; }

    [Column("target_id")]
    public long targetId { get; set; }
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("{{schema}}.alert_target")]
public class AlertTargetEntity
{
    [Column("target_id")]
    public long targetId { get; set; }

    [Column("description")]
    public string? description { get; set; }

    [Column("notification_type")]
    public string notificationType { get; set; } = string.Empty;

    [Column("properties")]
    public string? properties { get; set; }

    [Column("target_name")]
    public string targetName { get; set; } = string.Empty;

    [Column("is_global")]
    public short isGlobal { get; set; }

    [Column("is_enabled")]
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
    private const string Sql = """
        SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
               ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
               ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
               ac.occurrences AS occurrences, ac.firmness AS firmness
          FROM {{schema}}.alert_current ac
        """;

    public static List<AlertCurrentEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertCurrentEntity>(Sql).ToList();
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
    private const string Sql = """
        SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
               ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
               ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
               ac.occurrences AS occurrences, ac.firmness AS firmness
          FROM {{schema}}.alert_current ac
         INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
         WHERE ah.cluster_id = @clusterId
        """;

    public static List<AlertCurrentEntity> findByCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { clusterId }).ToList();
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
    private const string Sql = """
        SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
               ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
               ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
               ac.occurrences AS occurrences, ac.firmness AS firmness
          FROM {{schema}}.alert_current ac
         INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ac.definition_id
         WHERE ad.definition_id = @definitionId
        """;

    public static List<AlertCurrentEntity> findByDefinitionId(IDbConnection connection, long definitionId)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { definitionId }).ToList();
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
    private const string Sql = """
        SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
               ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
               ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
               ac.occurrences AS occurrences, ac.firmness AS firmness
          FROM {{schema}}.alert_current ac
         INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
         INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ah.alert_definition_id
         WHERE ah.cluster_id = @clusterId
           AND ah.service_name = @serviceName
           AND ad.scope IN @inlist
        """;

    public static List<AlertCurrentEntity> findByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { clusterId, serviceName, inlist }).ToList();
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
    private const string Sql = """
        SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
               ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
               ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
               ac.occurrences AS occurrences, ac.firmness AS firmness
          FROM {{schema}}.alert_current ac
         INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
         INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ah.alert_definition_id
         WHERE ah.cluster_id = @clusterId
           AND ad.definition_name = @definitionName
           AND ah.host_name = @hostName
        """;

    public static List<AlertCurrentEntity> findByHostAndName(IDbConnection connection, long clusterId, string definitionName, string? hostName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { clusterId, definitionName, hostName }).ToList();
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
    private const string Sql = """
        SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
               ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
               ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
               ac.occurrences AS occurrences, ac.firmness AS firmness
          FROM {{schema}}.alert_current ac
         INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
         INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ah.alert_definition_id
         WHERE ah.cluster_id = @clusterId
           AND ad.definition_name = @definitionName
           AND ah.host_name IS NULL
        """;

    public static List<AlertCurrentEntity> findByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { clusterId, definitionName }).ToList();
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
    private const string Sql = """
        SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
               ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
               ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
               ac.occurrences AS occurrences, ac.firmness AS firmness
          FROM {{schema}}.alert_current ac
         INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
         WHERE ah.service_name = @serviceName
           AND ah.component_name = @componentName
           AND ah.host_name = @hostName
        """;

    public static List<AlertCurrentEntity> findByHostComponent(IDbConnection connection, string serviceName, string? componentName, string? hostName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { serviceName, componentName, hostName }).ToList();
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
    private const string Sql = """
        SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
               ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
               ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
               ac.occurrences AS occurrences, ac.firmness AS firmness
          FROM {{schema}}.alert_current ac
         INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
         WHERE ah.host_name = @hostName
        """;

    public static List<AlertCurrentEntity> findByHost(IDbConnection connection, string? hostName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { hostName }).ToList();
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
    private const string Sql = """
        SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
               ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
               ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
               ac.occurrences AS occurrences, ac.firmness AS firmness
          FROM {{schema}}.alert_current ac
         INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
         WHERE ah.service_name = @serviceName
        """;

    public static List<AlertCurrentEntity> findByServiceName(IDbConnection connection, string serviceName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { serviceName }).ToList();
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
    private const string Sql = """
        SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
               ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
               ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
               ac.occurrences AS occurrences, ac.firmness AS firmness
          FROM {{schema}}.alert_current ac
         INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ac.definition_id
         WHERE ad.enabled = 0
        """;

    public static List<AlertCurrentEntity> findDisabled(IDbConnection connection)
    {
        return connection.Query<AlertCurrentEntity>(Sql).ToList();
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
    private const string Sql = """
        SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
               ad.component_name AS componentName, ad.definition_name AS definitionName,
               ad.label AS label, ad.help_url AS helpURL, ad.description AS description,
               ad.scope AS scope, ad.enabled AS enabled, ad.hash AS hash,
               ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName,
               ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
               ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
          FROM {{schema}}.alert_definition ad
        """;

    public static List<AlertDefinitionEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertDefinitionEntity>(Sql).ToList();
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
    private const string Sql = """
        SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
               ad.component_name AS componentName, ad.definition_name AS definitionName,
               ad.label AS label, ad.help_url AS helpURL, ad.description AS description,
               ad.scope AS scope, ad.enabled AS enabled, ad.hash AS hash,
               ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName,
               ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
               ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
          FROM {{schema}}.alert_definition ad
         WHERE ad.cluster_id = @clusterId
        """;

    public static List<AlertDefinitionEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { clusterId }).ToList();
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
    private const string Sql = """
        SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
               ad.component_name AS componentName, ad.definition_name AS definitionName,
               ad.label AS label, ad.help_url AS helpURL, ad.description AS description,
               ad.scope AS scope, ad.enabled AS enabled, ad.hash AS hash,
               ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName,
               ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
               ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
          FROM {{schema}}.alert_definition ad
         WHERE ad.cluster_id = @clusterId
           AND ad.enabled = 1
        """;

    public static List<AlertDefinitionEntity> findAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { clusterId }).ToList();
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
    private const string Sql = """
        SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
               ad.component_name AS componentName, ad.definition_name AS definitionName,
               ad.label AS label, ad.help_url AS helpURL, ad.description AS description,
               ad.scope AS scope, ad.enabled AS enabled, ad.hash AS hash,
               ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName,
               ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
               ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
          FROM {{schema}}.alert_definition ad
         WHERE ad.definition_name = @definitionName
           AND ad.cluster_id = @clusterId
        """;

    public static List<AlertDefinitionEntity> findByName(IDbConnection connection, string definitionName, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { definitionName, clusterId }).ToList();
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
    private const string Sql = """
        SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
               ad.component_name AS componentName, ad.definition_name AS definitionName,
               ad.label AS label, ad.help_url AS helpURL, ad.description AS description,
               ad.scope AS scope, ad.enabled AS enabled, ad.hash AS hash,
               ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName,
               ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
               ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
          FROM {{schema}}.alert_definition ad
         WHERE ad.service_name = @serviceName
           AND ad.cluster_id = @clusterId
        """;

    public static List<AlertDefinitionEntity> findByService(IDbConnection connection, string serviceName, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { serviceName, clusterId }).ToList();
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
    private const string Sql = """
        SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
               ad.component_name AS componentName, ad.definition_name AS definitionName,
               ad.label AS label, ad.help_url AS helpURL, ad.description AS description,
               ad.scope AS scope, ad.enabled AS enabled, ad.hash AS hash,
               ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName,
               ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
               ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
          FROM {{schema}}.alert_definition ad
         WHERE ad.service_name = @serviceName
           AND ad.component_name = @componentName
           AND ad.cluster_id = @clusterId
        """;

    public static List<AlertDefinitionEntity> findByServiceAndComponent(IDbConnection connection, string serviceName, string? componentName, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { serviceName, componentName, clusterId }).ToList();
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
    private const string Sql = """
        SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
               ad.component_name AS componentName, ad.definition_name AS definitionName,
               ad.label AS label, ad.help_url AS helpURL, ad.description AS description,
               ad.scope AS scope, ad.enabled AS enabled, ad.hash AS hash,
               ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName,
               ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
               ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
          FROM {{schema}}.alert_definition ad
         WHERE ad.definition_id IN @definitionIds
        """;

    public static List<AlertDefinitionEntity> findByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { definitionIds }).ToList();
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
    private const string Sql = """
        SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
               ad.component_name AS componentName, ad.definition_name AS definitionName,
               ad.label AS label, ad.help_url AS helpURL, ad.description AS description,
               ad.scope AS scope, ad.enabled AS enabled, ad.hash AS hash,
               ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName,
               ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
               ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
          FROM {{schema}}.alert_definition ad
         WHERE ad.cluster_id = @clusterId
           AND ad.source_type = @sourceType
        """;

    public static List<AlertDefinitionEntity> findBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { clusterId, sourceType }).ToList();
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
    private const string Sql = """
        SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
               ag.is_default AS isDefault, ag.service_name AS serviceName
          FROM {{schema}}.alert_group ag
        """;

    public static List<AlertGroupEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertGroupEntity>(Sql).ToList();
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
    private const string Sql = """
        SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
               ag.is_default AS isDefault, ag.service_name AS serviceName
          FROM {{schema}}.alert_group ag
         WHERE ag.cluster_id = @clusterId
        """;

    public static List<AlertGroupEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertGroupEntity>(Sql, new { clusterId }).ToList();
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
    private const string Sql = """
        SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
               ag.is_default AS isDefault, ag.service_name AS serviceName
          FROM {{schema}}.alert_group ag
         WHERE ag.group_name = @groupName
           AND ag.cluster_id = @clusterId
        """;

    public static List<AlertGroupEntity> findByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        return connection.Query<AlertGroupEntity>(Sql, new { groupName, clusterId }).ToList();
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
    private const string Sql = """
        SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
               ag.is_default AS isDefault, ag.service_name AS serviceName
          FROM {{schema}}.alert_group ag
         WHERE ag.cluster_id = @clusterId
           AND ag.service_name = @serviceName
           AND ag.is_default = 1
        """;

    public static List<AlertGroupEntity> findServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
    {
        return connection.Query<AlertGroupEntity>(Sql, new { clusterId, serviceName }).ToList();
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
    private const string Sql = """
        SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
               ag.is_default AS isDefault, ag.service_name AS serviceName
          FROM {{schema}}.alert_group ag
         WHERE ag.group_id IN @groupIds
        """;

    public static List<AlertGroupEntity> findByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        return connection.Query<AlertGroupEntity>(Sql, new { groupIds }).ToList();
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
    private const string Sql = """
        SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
               ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
               ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
               ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
          FROM {{schema}}.alert_history ah
        """;

    public static List<AlertHistoryEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertHistoryEntity>(Sql).ToList();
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
    private const string Sql = """
        SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
               ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
               ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
               ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
          FROM {{schema}}.alert_history ah
         WHERE ah.cluster_id = @clusterId
        """;

    public static List<AlertHistoryEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId }).ToList();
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
    private const string Sql = """
        SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
               ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
               ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
               ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
          FROM {{schema}}.alert_history ah
         WHERE ah.cluster_id = @clusterId
           AND ah.alert_state IN @alertStates
        """;

    public static List<AlertHistoryEntity> findAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId, alertStates }).ToList();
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
    private const string Sql = """
        SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
               ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
               ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
               ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
          FROM {{schema}}.alert_history ah
         WHERE ah.cluster_id = @clusterId
           AND ah.alert_timestamp BETWEEN @startDate AND @endDate
        """;

    public static List<AlertHistoryEntity> findAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId, startDate, endDate }).ToList();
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
    private const string Sql = """
        SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
               ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
               ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
               ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
          FROM {{schema}}.alert_history ah
         WHERE ah.cluster_id = @clusterId
           AND ah.alert_timestamp <= @beforeDate
        """;

    public static List<AlertHistoryEntity> findAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId, beforeDate }).ToList();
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
    private const string Sql = """
        SELECT ah.alert_id AS alertId
          FROM {{schema}}.alert_history ah
         WHERE ah.cluster_id = @clusterId
           AND ah.alert_timestamp <= @beforeDate
        """;

    public static List<dynamic> findAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        return connection.Query<dynamic>(Sql, new { clusterId, beforeDate }).ToList();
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
    private const string Sql = """
        SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
               ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
               ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
               ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
          FROM {{schema}}.alert_history ah
         WHERE ah.cluster_id = @clusterId
           AND ah.alert_timestamp >= @afterDate
        """;

    public static List<AlertHistoryEntity> findAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId, afterDate }).ToList();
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
    private const string Sql = """
        SELECT ah.alert_id AS alertId
          FROM {{schema}}.alert_history ah
         WHERE ah.alert_definition_id = @definitionId
         ORDER BY ah.alert_id
        """;

    public static List<dynamic> findHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        return connection.Query<dynamic>(Sql, new { definitionId }).ToList();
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
    private const string Sql = """
        SELECT an.notification_id AS notificationId, an.notify_state AS notifyState, an.uuid AS uuid,
               an.history_id AS historyId, an.target_id AS targetId
          FROM {{schema}}.alert_notice an
        """;

    public static List<AlertNoticeEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertNoticeEntity>(Sql).ToList();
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
    private const string Sql = """
        SELECT an.notification_id AS notificationId, an.notify_state AS notifyState, an.uuid AS uuid,
               an.history_id AS historyId, an.target_id AS targetId
          FROM {{schema}}.alert_notice an
         WHERE an.notify_state = @notifyState
         ORDER BY an.notification_id
        """;

    public static List<AlertNoticeEntity> findByState(IDbConnection connection, string notifyState)
    {
        return connection.Query<AlertNoticeEntity>(Sql, new { notifyState }).ToList();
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
    private const string Sql = """
        SELECT an.notification_id AS notificationId, an.notify_state AS notifyState, an.uuid AS uuid,
               an.history_id AS historyId, an.target_id AS targetId
          FROM {{schema}}.alert_notice an
         WHERE an.uuid = @uuid
        """;

    public static List<AlertNoticeEntity> findByUuid(IDbConnection connection, string uuid)
    {
        return connection.Query<AlertNoticeEntity>(Sql, new { uuid }).ToList();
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
    private const string Sql = """
        SELECT an.notification_id AS notificationId, an.notify_state AS notifyState, an.uuid AS uuid,
               an.history_id AS historyId, an.target_id AS targetId
          FROM {{schema}}.alert_notice an
         WHERE an.history_id IN @historyIds
        """;

    public static List<AlertNoticeEntity> findByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        return connection.Query<AlertNoticeEntity>(Sql, new { historyIds }).ToList();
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
    private const string Sql = """
        SELECT tgt.target_id AS targetId, tgt.description AS description,
               tgt.notification_type AS notificationType, tgt.properties AS properties,
               tgt.target_name AS targetName, tgt.is_global AS isGlobal, tgt.is_enabled AS isEnabled
          FROM {{schema}}.alert_target tgt
        """;

    public static List<AlertTargetEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertTargetEntity>(Sql).ToList();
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
    private const string Sql = """
        SELECT tgt.target_id AS targetId, tgt.description AS description,
               tgt.notification_type AS notificationType, tgt.properties AS properties,
               tgt.target_name AS targetName, tgt.is_global AS isGlobal, tgt.is_enabled AS isEnabled
          FROM {{schema}}.alert_target tgt
         WHERE tgt.is_global = 1
        """;

    public static List<AlertTargetEntity> findAllGlobal(IDbConnection connection)
    {
        return connection.Query<AlertTargetEntity>(Sql).ToList();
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
    private const string Sql = """
        SELECT tgt.target_id AS targetId, tgt.description AS description,
               tgt.notification_type AS notificationType, tgt.properties AS properties,
               tgt.target_name AS targetName, tgt.is_global AS isGlobal, tgt.is_enabled AS isEnabled
          FROM {{schema}}.alert_target tgt
         WHERE tgt.target_name = @targetName
        """;

    public static List<AlertTargetEntity> findByName(IDbConnection connection, string targetName)
    {
        return connection.Query<AlertTargetEntity>(Sql, new { targetName }).ToList();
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
    private const string Sql = """
        SELECT tgt.target_id AS targetId, tgt.description AS description,
               tgt.notification_type AS notificationType, tgt.properties AS properties,
               tgt.target_name AS targetName, tgt.is_global AS isGlobal, tgt.is_enabled AS isEnabled
          FROM {{schema}}.alert_target tgt
         WHERE tgt.target_id IN @targetIds
        """;

    public static List<AlertTargetEntity> findByIds(IDbConnection connection, IEnumerable<long> targetIds)
    {
        return connection.Query<AlertTargetEntity>(Sql, new { targetIds }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the Java package org.apache.ambari.server.orm.entities is used unchanged as the C# file-scoped namespace, since the input has one.",
    "Names kept as in the input: entity class names, Java property names (camelCase, e.g. alertId, helpURL), query names as method names (e.g. findAll), parameter names as in the :name placeholders. Query class names are the entity and query name joined by an underscore, because a dot is not legal in a C# identifier.",
    "Dapper maps by name without underscore matching, so every SQL column is aliased to the C# property name (e.g. ac.alert_id AS alertId). The [Column] attributes document the column of each property; they do not change the mapping.",
    "Entity properties cover only the columns of each table. Navigation properties (alertHistory, alertDefinition, alertGroups, alertTargets, alertNotices, alertGroups, alertTarget) are not mapped, because they are not columns.",
    "alert_notice.target_id has no scalar property in the Java entity (it is only the join column of alertTarget); it is mapped as targetId so that the row is returned complete.",
    "Java primitive-like wrappers: Long maps to long, Integer to int, Short to short, String to string; columns without nullable=false are nullable and map to nullable C# types. Non-null strings are initialised to string.Empty; Java field defaults (e.g. 'OFF', 'HARD', 1, 0) are not carried over, because the values come from the database.",
    "Implicit joins in JPQL paths used in WHERE (alert.alertHistory.*, alert.alertDefinition.*, alertHistory.alertDefinition.*) are translated to INNER JOIN on the foreign key. Every such foreign key is NOT NULL in the input, so INNER JOIN returns the same rows as EclipseLink's join.",
    "findByService navigates alertHistory.alertDefinition.scope, i.e. through alert_history.alert_definition_id, not through alert_current.definition_id; the translation follows that path.",
    "findByDefinitionId and findDisabled join alert_definition through alert_current.definition_id, as the JPQL path alert.alertDefinition does.",
    "Queries returning a single projected column (findAllIdsInClusterBeforeDate, findHistoryIdsByDefinitionId) return List<dynamic> with the column aliased alertId.",
    "Parameters compared with nullable columns (hostName, componentName) are typed string? and passed as null when null; the comparison semantics are those of SQL (= NULL is not true), as in JPQL.",
    "Collection parameters (inlist, alertStates, definitionIds, groupIds, historyIds, targetIds) are IEnumerable and expanded by Dapper into IN lists; an empty collection yields no rows.",
    "ORDER BY is kept only where the input has it (AlertNoticeEntity.findByState, AlertHistoryEntity.findHistoryIdsByDefinitionId). Other queries have no ORDER BY, so their row order is unspecified, as in the input.",
    "EclipseLink query-results-cache hints on AlertDefinitionEntity.findByName are not replicated: the translation reads the database on every call, and does not reproduce cached results.",
    "EclipseLink's eager fetching of OneToOne and ManyToMany associations is not reproduced; it does not change the rows of the primary query.",
    "The join tables alert_grouping and alert_group_target and the sequence table ambari_sequences are not read by any query and have no mapping in the output.",
    "Table aliases (ac, ah, ad, ag, an, tgt) are chosen to avoid T-SQL reserved words; the SQL uses no hints and no other session-dependent constructs.",
    "Every table name is written as {{schema}}.<table> in the SQL texts and in the [Table] attributes of the entity classes.",
    "String comparisons are done by the database under its collation SQL_Latin1_General_CP1_CI_AS, as in the input; no comparison is done in C#.",
    "Dapper's default buffered query is used, so each method returns a materialised List.",
    "No tool, web source, file, memory or project context was used to produce this answer."
  ]
}
```