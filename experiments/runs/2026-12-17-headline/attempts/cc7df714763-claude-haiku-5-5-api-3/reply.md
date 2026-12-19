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
    public int ignoreHost { get; set; }
    public int repeatTolerance { get; set; } = 1;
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
    public int isDefault { get; set; }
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
    public short isGlobal { get; set; }
    public short isEnabled { get; set; } = 1;
}
```

FILE: AlertCurrentEntity.findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindAllQuery
{
    // Source JPQL: SELECT alert FROM AlertCurrentEntity alert
    public static List<AlertCurrentEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM {{schema}}.alert_current ac
            """;
        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByClusterQuery
{
    // Source JPQL: SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId
    public static List<AlertCurrentEntity> FindByCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM {{schema}}.alert_current ac
            INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
            WHERE ah.cluster_id = @clusterId
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByDefinitionId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByDefinitionIdQuery
{
    // Source JPQL: SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId
    public static List<AlertCurrentEntity> FindByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM {{schema}}.alert_current ac
            INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ac.definition_id
            WHERE ad.definition_id = @definitionId
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByService.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceQuery
{
    // Source JPQL: SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist
    public static List<AlertCurrentEntity> FindByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string sql = """
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM {{schema}}.alert_current ac
            INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
            INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId AND ah.service_name = @serviceName AND ad.scope IN @inlist
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, serviceName, inlist }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByHostAndName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostAndNameQuery
{
    // Source JPQL: SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName
    public static List<AlertCurrentEntity> FindByHostAndName(IDbConnection connection, long clusterId, string definitionName, string hostName)
    {
        const string sql = """
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM {{schema}}.alert_current ac
            INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
            INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId AND ad.definition_name = @definitionName AND ah.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByNameAndNoHost.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByNameAndNoHostQuery
{
    // Source JPQL: SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL
    public static List<AlertCurrentEntity> FindByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        const string sql = """
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM {{schema}}.alert_current ac
            INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
            INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId AND ad.definition_name = @definitionName AND ah.host_name IS NULL
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByHostComponent.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostComponentQuery
{
    // Source JPQL: SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName
    public static List<AlertCurrentEntity> FindByHostComponent(IDbConnection connection, string serviceName, string componentName, string hostName)
    {
        const string sql = """
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM {{schema}}.alert_current ac
            INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
            WHERE ah.service_name = @serviceName AND ah.component_name = @componentName AND ah.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { serviceName, componentName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByHost.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostQuery
{
    // Source JPQL: SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName
    public static List<AlertCurrentEntity> FindByHost(IDbConnection connection, string hostName)
    {
        const string sql = """
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM {{schema}}.alert_current ac
            INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
            WHERE ah.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByServiceName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceNameQuery
{
    // Source JPQL: SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName
    public static List<AlertCurrentEntity> FindByServiceName(IDbConnection connection, string serviceName)
    {
        const string sql = """
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM {{schema}}.alert_current ac
            INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
            WHERE ah.service_name = @serviceName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { serviceName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findDisabled.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindDisabledQuery
{
    // Source JPQL: SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0
    public static List<AlertCurrentEntity> FindDisabled(IDbConnection connection)
    {
        const string sql = """
            SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
                   ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
                   ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
                   ac.occurrences AS occurrences, ac.firmness AS firmness
            FROM {{schema}}.alert_current ac
            INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ac.definition_id
            WHERE ad.enabled = 0
            """;
        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllQuery
{
    // Source JPQL: SELECT ad FROM AlertDefinitionEntity ad
    public static List<AlertDefinitionEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
                   ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
                   ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
                   ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
                   ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
                   ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM {{schema}}.alert_definition ad
            """;
        return connection.Query<AlertDefinitionEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findAllInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllInClusterQuery
{
    // Source JPQL: SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId
    public static List<AlertDefinitionEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
                   ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
                   ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
                   ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
                   ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
                   ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM {{schema}}.alert_definition ad
            WHERE ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findAllEnabledInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllEnabledInClusterQuery
{
    // Source JPQL: SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1
    public static List<AlertDefinitionEntity> FindAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
                   ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
                   ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
                   ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
                   ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
                   ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM {{schema}}.alert_definition ad
            WHERE ad.cluster_id = @clusterId AND ad.enabled = 1
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByNameQuery
{
    // Source JPQL: SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId
    // The EclipseLink query-results-cache hints of the source are not carried over: Dapper has no result cache.
    public static List<AlertDefinitionEntity> FindByName(IDbConnection connection, string definitionName, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
                   ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
                   ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
                   ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
                   ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
                   ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM {{schema}}.alert_definition ad
            WHERE ad.definition_name = @definitionName AND ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { definitionName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findByService.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceQuery
{
    // Source JPQL: SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId
    public static List<AlertDefinitionEntity> FindByService(IDbConnection connection, string serviceName, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
                   ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
                   ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
                   ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
                   ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
                   ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM {{schema}}.alert_definition ad
            WHERE ad.service_name = @serviceName AND ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findByServiceAndComponent.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceAndComponentQuery
{
    // Source JPQL: SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId
    public static List<AlertDefinitionEntity> FindByServiceAndComponent(IDbConnection connection, string serviceName, string componentName, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
                   ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
                   ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
                   ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
                   ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
                   ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM {{schema}}.alert_definition ad
            WHERE ad.service_name = @serviceName AND ad.component_name = @componentName AND ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, componentName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findByIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByIdsQuery
{
    // Source JPQL: SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds
    public static List<AlertDefinitionEntity> FindByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        const string sql = """
            SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
                   ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
                   ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
                   ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
                   ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
                   ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM {{schema}}.alert_definition ad
            WHERE ad.definition_id IN @definitionIds
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { definitionIds }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findBySourceType.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindBySourceTypeQuery
{
    // Source JPQL: SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType
    public static List<AlertDefinitionEntity> FindBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        const string sql = """
            SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
                   ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
                   ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
                   ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
                   ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
                   ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM {{schema}}.alert_definition ad
            WHERE ad.cluster_id = @clusterId AND ad.source_type = @sourceType
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId, sourceType }).ToList();
    }
}
```

FILE: AlertGroupEntity.findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllQuery
{
    // Source JPQL: SELECT alertGroup FROM AlertGroupEntity alertGroup
    public static List<AlertGroupEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
                   ag.is_default AS isDefault, ag.service_name AS serviceName
            FROM {{schema}}.alert_group ag
            """;
        return connection.Query<AlertGroupEntity>(sql).ToList();
    }
}
```

FILE: AlertGroupEntity.findAllInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllInClusterQuery
{
    // Source JPQL: SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId
    public static List<AlertGroupEntity> FindAllInCluster(IDbConnection connection, long clusterId)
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
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByNameInClusterQuery
{
    // Source JPQL: SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId
    public static List<AlertGroupEntity> FindByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        const string sql = """
            SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
                   ag.is_default AS isDefault, ag.service_name AS serviceName
            FROM {{schema}}.alert_group ag
            WHERE ag.group_name = @groupName AND ag.cluster_id = @clusterId
            """;
        return connection.Query<AlertGroupEntity>(sql, new { groupName, clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntity.findServiceDefaultGroup.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindServiceDefaultGroupQuery
{
    // Source JPQL: SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1
    public static List<AlertGroupEntity> FindServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
    {
        const string sql = """
            SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
                   ag.is_default AS isDefault, ag.service_name AS serviceName
            FROM {{schema}}.alert_group ag
            WHERE ag.cluster_id = @clusterId AND ag.service_name = @serviceName AND ag.is_default = 1
            """;
        return connection.Query<AlertGroupEntity>(sql, new { clusterId, serviceName }).ToList();
    }
}
```

FILE: AlertGroupEntity.findByIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByIdsQuery
{
    // Source JPQL: SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds
    public static List<AlertGroupEntity> FindByIds(IDbConnection connection, IEnumerable<long> groupIds)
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
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllQuery
{
    // Source JPQL: SELECT alertHistory FROM AlertHistoryEntity alertHistory
    public static List<AlertHistoryEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
                   ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
                   ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
                   ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
            FROM {{schema}}.alert_history ah
            """;
        return connection.Query<AlertHistoryEntity>(sql).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterQuery
{
    // Source JPQL: SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId
    public static List<AlertHistoryEntity> FindAllInCluster(IDbConnection connection, long clusterId)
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
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterWithStateQuery
{
    // Source JPQL: SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates
    public static List<AlertHistoryEntity> FindAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        const string sql = """
            SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
                   ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
                   ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
                   ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
            FROM {{schema}}.alert_history ah
            WHERE ah.cluster_id = @clusterId AND ah.alert_state IN @alertStates
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, alertStates }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBetweenDatesQuery
{
    // Source JPQL: SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate
    public static List<AlertHistoryEntity> FindAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        const string sql = """
            SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
                   ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
                   ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
                   ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
            FROM {{schema}}.alert_history ah
            WHERE ah.cluster_id = @clusterId AND ah.alert_timestamp BETWEEN @startDate AND @endDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, startDate, endDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBeforeDateQuery
{
    // Source JPQL: SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
    public static List<AlertHistoryEntity> FindAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = """
            SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
                   ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
                   ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
                   ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
            FROM {{schema}}.alert_history ah
            WHERE ah.cluster_id = @clusterId AND ah.alert_timestamp <= @beforeDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllIdsInClusterBeforeDateQuery
{
    // Source JPQL: SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
    public static List<dynamic> FindAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = """
            SELECT ah.alert_id AS alertId
            FROM {{schema}}.alert_history ah
            WHERE ah.cluster_id = @clusterId AND ah.alert_timestamp <= @beforeDate
            """;
        return connection.Query(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterAfterDateQuery
{
    // Source JPQL: SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate
    public static List<AlertHistoryEntity> FindAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        const string sql = """
            SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
                   ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
                   ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
                   ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
            FROM {{schema}}.alert_history ah
            WHERE ah.cluster_id = @clusterId AND ah.alert_timestamp >= @afterDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, afterDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindHistoryIdsByDefinitionIdQuery
{
    // Source JPQL: SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId
    public static List<dynamic> FindHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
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
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindAllQuery
{
    // Source JPQL: SELECT notice FROM AlertNoticeEntity notice
    public static List<AlertNoticeEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT an.notification_id AS notificationId, an.notify_state AS notifyState, an.uuid AS uuid,
                   an.history_id AS historyId, an.target_id AS targetId
            FROM {{schema}}.alert_notice an
            """;
        return connection.Query<AlertNoticeEntity>(sql).ToList();
    }
}
```

FILE: AlertNoticeEntity.findByState.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByStateQuery
{
    // Source JPQL: SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId
    public static List<AlertNoticeEntity> FindByState(IDbConnection connection, string notifyState)
    {
        const string sql = """
            SELECT an.notification_id AS notificationId, an.notify_state AS notifyState, an.uuid AS uuid,
                   an.history_id AS historyId, an.target_id AS targetId
            FROM {{schema}}.alert_notice an
            WHERE an.notify_state = @notifyState
            ORDER BY an.notification_id
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { notifyState }).ToList();
    }
}
```

FILE: AlertNoticeEntity.findByUuid.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByUuidQuery
{
    // Source JPQL: SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid
    public static List<AlertNoticeEntity> FindByUuid(IDbConnection connection, string uuid)
    {
        const string sql = """
            SELECT an.notification_id AS notificationId, an.notify_state AS notifyState, an.uuid AS uuid,
                   an.history_id AS historyId, an.target_id AS targetId
            FROM {{schema}}.alert_notice an
            WHERE an.uuid = @uuid
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { uuid }).ToList();
    }
}
```

FILE: AlertNoticeEntity.findByHistoryIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByHistoryIdsQuery
{
    // Source JPQL: SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds
    public static List<AlertNoticeEntity> FindByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        const string sql = """
            SELECT an.notification_id AS notificationId, an.notify_state AS notifyState, an.uuid AS uuid,
                   an.history_id AS historyId, an.target_id AS targetId
            FROM {{schema}}.alert_notice an
            WHERE an.history_id IN @historyIds
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { historyIds }).ToList();
    }
}
```

FILE: AlertTargetEntity.findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllQuery
{
    // Source JPQL: SELECT alertTarget FROM AlertTargetEntity alertTarget
    public static List<AlertTargetEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT tg.target_id AS targetId, tg.description AS description, tg.notification_type AS notificationType,
                   tg.properties AS properties, tg.target_name AS targetName, tg.is_global AS isGlobal,
                   tg.is_enabled AS isEnabled
            FROM {{schema}}.alert_target tg
            """;
        return connection.Query<AlertTargetEntity>(sql).ToList();
    }
}
```

FILE: AlertTargetEntity.findAllGlobal.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllGlobalQuery
{
    // Source JPQL: SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1
    public static List<AlertTargetEntity> FindAllGlobal(IDbConnection connection)
    {
        const string sql = """
            SELECT tg.target_id AS targetId, tg.description AS description, tg.notification_type AS notificationType,
                   tg.properties AS properties, tg.target_name AS targetName, tg.is_global AS isGlobal,
                   tg.is_enabled AS isEnabled
            FROM {{schema}}.alert_target tg
            WHERE tg.is_global = 1
            """;
        return connection.Query<AlertTargetEntity>(sql).ToList();
    }
}
```

FILE: AlertTargetEntity.findByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByNameQuery
{
    // Source JPQL: SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName
    public static List<AlertTargetEntity> FindByName(IDbConnection connection, string targetName)
    {
        const string sql = """
            SELECT tg.target_id AS targetId, tg.description AS description, tg.notification_type AS notificationType,
                   tg.properties AS properties, tg.target_name AS targetName, tg.is_global AS isGlobal,
                   tg.is_enabled AS isEnabled
            FROM {{schema}}.alert_target tg
            WHERE tg.target_name = @targetName
            """;
        return connection.Query<AlertTargetEntity>(sql, new { targetName }).ToList();
    }
}
```

FILE: AlertTargetEntity.findByIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByIdsQuery
{
    // Source JPQL: SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds
    public static List<AlertTargetEntity> FindByIds(IDbConnection connection, IEnumerable<long> targetIds)
    {
        const string sql = """
            SELECT tg.target_id AS targetId, tg.description AS description, tg.notification_type AS notificationType,
                   tg.properties AS properties, tg.target_name AS targetName, tg.is_global AS isGlobal,
                   tg.is_enabled AS isEnabled
            FROM {{schema}}.alert_target tg
            WHERE tg.target_id IN @targetIds
            """;
        return connection.Query<AlertTargetEntity>(sql, new { targetIds }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace kept as the Java package: org.apache.ambari.server.orm.entities, written as a file-scoped C# namespace.",
    "Only the read-only named queries are translated: AlertCurrentEntity 10, AlertDefinitionEntity 8 (findByServiceMaster not in the source's list, not translated), AlertGroupEntity 5, AlertHistoryEntity 8, AlertNoticeEntity 4, AlertTargetEntity 4; 39 query files in all. The bulk-delete queries and findByAssociatedDefinition (MEMBER OF) are left out, as the source's own notes say.",
    "Every table is written as {{schema}}.<table> in the SQL text; Dapper has no table annotation. Table names are taken from the Java @Table and @JoinTable annotations: alert_current, alert_history, alert_definition, alert_group, alert_notice, alert_target.",
    "Relationship navigation in JPQL (for example alert.alertHistory.clusterId) is translated to INNER JOINs on the join columns given by @JoinColumn (history_id, definition_id, alert_definition_id, target_id). Those are to-one joins on NOT NULL foreign keys, so they neither duplicate nor drop rows.",
    "Entity classes hold only column-backed properties, named after the Java field names (camelCase kept). Navigation properties (alertHistory, alertDefinition, alertTarget, alertGroups, alertNotices, alertDefinitions, alertTargets) are not mapped, since Dapper would need multi-mapping for them. AlertNoticeEntity has targetId, the column of its alertTarget association, added because the query reads it.",
    "Column aliases in the SELECT lists (for example ac.alert_id AS alertId) map snake_case columns onto the camelCase property names, because Dapper matches names exactly apart from case.",
    "Column types are assumed from the Java types: Long -> long (bigint), Integer -> int (int), Short -> short (smallint), String -> string (nvarchar). Nullability follows the JPA nullable attribute: an attribute without nullable=false, or with nullable=true, is nullable, so string? and long? are not used for NOT NULL columns; nullable columns of value type are not present in these entities.",
    "Enum-typed columns (maintenanceState, firmness, alertState, notifyState, scope, sourceType) are kept as string, as the source's rewritten fields do, and the enum constants are read as their names.",
    "The EclipseLink query-results-cache hints on AlertDefinitionEntity.findByName are not carried over; Dapper has no result cache.",
    "Parameters are typed from the entity columns they compare with: cluster, definition, group, target and history ids as long; names, states, hosts, types and scopes as string; IN-list parameters as IEnumerable<T>, which Dapper expands into the IN list.",
    "Projection queries (findAllIdsInClusterBeforeDate and findHistoryIdsByDefinitionId) return List<dynamic> from the non-generic Dapper Query call.",
    "Date parameters (startDate, endDate, beforeDate, afterDate) are epoch-millisecond values read from the bigint timestamp columns, so they are long.",
    "The sort order of findByState and findHistoryIdsByDefinitionId is kept with ORDER BY on the primary key column.",
    "Method names are the query names in PascalCase, and each class is named <Entity><QueryName>Query so that class names stay unique across the assembly; each query method takes IDbConnection first, then one parameter per source parameter, under the source's name.",
    "The SQL is T-SQL and uses named parameters (@name) that Dapper fills from the anonymous object; the connection is supplied by the caller and not opened or closed here.",
    "Java defaults on fields (for example maintenanceState = \"OFF\", occurrences = 1, enabled = 1) are kept as C# property initializers; they do not affect Dapper reads.",
    "The @TableGenerator and @GeneratedValue annotations are not translated; they describe ID generation for writes, which this read-only translation does not do.",
    "The join tables alert_grouping and alert_group_target are not used by any translated query and so are not referenced in the code.",
    "Nullable reference types are on; string properties that are NOT NULL in the source are initialised to string.Empty to avoid nullable warnings."
  ]
}
```