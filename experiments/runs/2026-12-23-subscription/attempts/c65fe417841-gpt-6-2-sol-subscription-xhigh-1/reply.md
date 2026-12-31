FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity
{
    public long alertId { get; set; }
    public long historyId { get; set; }
    public long definitionId { get; set; }
    public long latestTimestamp { get; set; }
    public string maintenanceState { get; set; } = "OFF";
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
    public string source { get; set; } = null!;
    public long clusterId { get; set; }
    public string? componentName { get; set; }
    public string definitionName { get; set; } = null!;
    public string? label { get; set; }
    public string? helpURL { get; set; }
    public string? description { get; set; }
    public string scope { get; set; } = "ANY";
    public short enabled { get; set; } = 1;
    public string hash { get; set; } = null!;
    public int scheduleInterval { get; set; }
    public string serviceName { get; set; } = null!;
    public string sourceType { get; set; } = null!;
    public short ignoreHost { get; set; }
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
    public string groupName { get; set; } = null!;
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
    public string alertState { get; set; } = null!;
    public string? alertText { get; set; }
    public long alertTimestamp { get; set; }
    public long clusterId { get; set; }
    public string? componentName { get; set; }
    public string? hostName { get; set; }
    public string serviceName { get; set; } = null!;
    public long alertDefinitionId { get; set; }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertNoticeEntity
{
    public long notificationId { get; set; }
    public string notifyState { get; set; } = null!;
    public string uuid { get; set; } = null!;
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
    public string notificationType { get; set; } = null!;
    public string? properties { get; set; }
    public string targetName { get; set; } = null!;
    public short isGlobal { get; set; }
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
            SELECT c.alert_id AS alertId,
                   c.history_id AS historyId,
                   c.definition_id AS definitionId,
                   c.latest_timestamp AS latestTimestamp,
                   c.maintenance_state AS maintenanceState,
                   c.original_timestamp AS originalTimestamp,
                   c.latest_text AS latestText,
                   c.occurrences,
                   c.firmness
            FROM [{{schema}}].[alert_current] AS c
            """;

        return connection.Query<AlertCurrentEntity>(sql, commandTimeout: 120).ToList();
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
            SELECT c.alert_id AS alertId,
                   c.history_id AS historyId,
                   c.definition_id AS definitionId,
                   c.latest_timestamp AS latestTimestamp,
                   c.maintenance_state AS maintenanceState,
                   c.original_timestamp AS originalTimestamp,
                   c.latest_text AS latestText,
                   c.occurrences,
                   c.firmness
            FROM [{{schema}}].[alert_current] AS c
            INNER JOIN [{{schema}}].[alert_history] AS h ON h.alert_id = c.history_id
            WHERE h.cluster_id = @clusterId
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId }, commandTimeout: 120).ToList();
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
            SELECT c.alert_id AS alertId,
                   c.history_id AS historyId,
                   c.definition_id AS definitionId,
                   c.latest_timestamp AS latestTimestamp,
                   c.maintenance_state AS maintenanceState,
                   c.original_timestamp AS originalTimestamp,
                   c.latest_text AS latestText,
                   c.occurrences,
                   c.firmness
            FROM [{{schema}}].[alert_current] AS c
            WHERE c.definition_id = @definitionId
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { definitionId }, commandTimeout: 120).ToList();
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
    public static List<AlertCurrentEntity> findByService(
        IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string sql = """
            SELECT c.alert_id AS alertId,
                   c.history_id AS historyId,
                   c.definition_id AS definitionId,
                   c.latest_timestamp AS latestTimestamp,
                   c.maintenance_state AS maintenanceState,
                   c.original_timestamp AS originalTimestamp,
                   c.latest_text AS latestText,
                   c.occurrences,
                   c.firmness
            FROM [{{schema}}].[alert_current] AS c
            INNER JOIN [{{schema}}].[alert_history] AS h ON h.alert_id = c.history_id
            INNER JOIN [{{schema}}].[alert_definition] AS d ON d.definition_id = h.alert_definition_id
            WHERE h.cluster_id = @clusterId
              AND h.service_name = @serviceName
              AND d.[scope] IN @inlist
            """;

        return connection.Query<AlertCurrentEntity>(
            sql, new { clusterId, serviceName, inlist }, commandTimeout: 120).ToList();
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
    public static List<AlertCurrentEntity> findByHostAndName(
        IDbConnection connection, long clusterId, string definitionName, string? hostName)
    {
        const string sql = """
            SELECT c.alert_id AS alertId,
                   c.history_id AS historyId,
                   c.definition_id AS definitionId,
                   c.latest_timestamp AS latestTimestamp,
                   c.maintenance_state AS maintenanceState,
                   c.original_timestamp AS originalTimestamp,
                   c.latest_text AS latestText,
                   c.occurrences,
                   c.firmness
            FROM [{{schema}}].[alert_current] AS c
            INNER JOIN [{{schema}}].[alert_history] AS h ON h.alert_id = c.history_id
            INNER JOIN [{{schema}}].[alert_definition] AS d ON d.definition_id = h.alert_definition_id
            WHERE h.cluster_id = @clusterId
              AND d.definition_name = @definitionName
              AND h.host_name = @hostName
            """;

        return connection.Query<AlertCurrentEntity>(
            sql, new { clusterId, definitionName, hostName }, commandTimeout: 120).ToList();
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
    public static List<AlertCurrentEntity> findByNameAndNoHost(
        IDbConnection connection, long clusterId, string definitionName)
    {
        const string sql = """
            SELECT c.alert_id AS alertId,
                   c.history_id AS historyId,
                   c.definition_id AS definitionId,
                   c.latest_timestamp AS latestTimestamp,
                   c.maintenance_state AS maintenanceState,
                   c.original_timestamp AS originalTimestamp,
                   c.latest_text AS latestText,
                   c.occurrences,
                   c.firmness
            FROM [{{schema}}].[alert_current] AS c
            INNER JOIN [{{schema}}].[alert_history] AS h ON h.alert_id = c.history_id
            INNER JOIN [{{schema}}].[alert_definition] AS d ON d.definition_id = h.alert_definition_id
            WHERE h.cluster_id = @clusterId
              AND d.definition_name = @definitionName
              AND h.host_name IS NULL
            """;

        return connection.Query<AlertCurrentEntity>(
            sql, new { clusterId, definitionName }, commandTimeout: 120).ToList();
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
    public static List<AlertCurrentEntity> findByHostComponent(
        IDbConnection connection, string serviceName, string? componentName, string? hostName)
    {
        const string sql = """
            SELECT c.alert_id AS alertId,
                   c.history_id AS historyId,
                   c.definition_id AS definitionId,
                   c.latest_timestamp AS latestTimestamp,
                   c.maintenance_state AS maintenanceState,
                   c.original_timestamp AS originalTimestamp,
                   c.latest_text AS latestText,
                   c.occurrences,
                   c.firmness
            FROM [{{schema}}].[alert_current] AS c
            INNER JOIN [{{schema}}].[alert_history] AS h ON h.alert_id = c.history_id
            WHERE h.service_name = @serviceName
              AND h.component_name = @componentName
              AND h.host_name = @hostName
            """;

        return connection.Query<AlertCurrentEntity>(
            sql, new { serviceName, componentName, hostName }, commandTimeout: 120).ToList();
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
            SELECT c.alert_id AS alertId,
                   c.history_id AS historyId,
                   c.definition_id AS definitionId,
                   c.latest_timestamp AS latestTimestamp,
                   c.maintenance_state AS maintenanceState,
                   c.original_timestamp AS originalTimestamp,
                   c.latest_text AS latestText,
                   c.occurrences,
                   c.firmness
            FROM [{{schema}}].[alert_current] AS c
            INNER JOIN [{{schema}}].[alert_history] AS h ON h.alert_id = c.history_id
            WHERE h.host_name = @hostName
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { hostName }, commandTimeout: 120).ToList();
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
            SELECT c.alert_id AS alertId,
                   c.history_id AS historyId,
                   c.definition_id AS definitionId,
                   c.latest_timestamp AS latestTimestamp,
                   c.maintenance_state AS maintenanceState,
                   c.original_timestamp AS originalTimestamp,
                   c.latest_text AS latestText,
                   c.occurrences,
                   c.firmness
            FROM [{{schema}}].[alert_current] AS c
            INNER JOIN [{{schema}}].[alert_history] AS h ON h.alert_id = c.history_id
            WHERE h.service_name = @serviceName
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { serviceName }, commandTimeout: 120).ToList();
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
            SELECT c.alert_id AS alertId,
                   c.history_id AS historyId,
                   c.definition_id AS definitionId,
                   c.latest_timestamp AS latestTimestamp,
                   c.maintenance_state AS maintenanceState,
                   c.original_timestamp AS originalTimestamp,
                   c.latest_text AS latestText,
                   c.occurrences,
                   c.firmness
            FROM [{{schema}}].[alert_current] AS c
            INNER JOIN [{{schema}}].[alert_definition] AS d ON d.definition_id = c.definition_id
            WHERE d.enabled = 0
            """;

        return connection.Query<AlertCurrentEntity>(sql, commandTimeout: 120).ToList();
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
            SELECT d.definition_id AS definitionId,
                   d.alert_source AS [source],
                   d.cluster_id AS clusterId,
                   d.component_name AS componentName,
                   d.definition_name AS definitionName,
                   d.label,
                   d.help_url AS helpURL,
                   d.description,
                   d.[scope],
                   d.enabled,
                   d.[hash],
                   d.schedule_interval AS scheduleInterval,
                   d.service_name AS serviceName,
                   d.source_type AS sourceType,
                   d.ignore_host AS ignoreHost,
                   d.repeat_tolerance AS repeatTolerance,
                   d.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].[alert_definition] AS d
            """;

        return connection.Query<AlertDefinitionEntity>(sql, commandTimeout: 120).ToList();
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
            SELECT d.definition_id AS definitionId,
                   d.alert_source AS [source],
                   d.cluster_id AS clusterId,
                   d.component_name AS componentName,
                   d.definition_name AS definitionName,
                   d.label,
                   d.help_url AS helpURL,
                   d.description,
                   d.[scope],
                   d.enabled,
                   d.[hash],
                   d.schedule_interval AS scheduleInterval,
                   d.service_name AS serviceName,
                   d.source_type AS sourceType,
                   d.ignore_host AS ignoreHost,
                   d.repeat_tolerance AS repeatTolerance,
                   d.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].[alert_definition] AS d
            WHERE d.cluster_id = @clusterId
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }, commandTimeout: 120).ToList();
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
    public static List<AlertDefinitionEntity> findAllEnabledInCluster(
        IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT d.definition_id AS definitionId,
                   d.alert_source AS [source],
                   d.cluster_id AS clusterId,
                   d.component_name AS componentName,
                   d.definition_name AS definitionName,
                   d.label,
                   d.help_url AS helpURL,
                   d.description,
                   d.[scope],
                   d.enabled,
                   d.[hash],
                   d.schedule_interval AS scheduleInterval,
                   d.service_name AS serviceName,
                   d.source_type AS sourceType,
                   d.ignore_host AS ignoreHost,
                   d.repeat_tolerance AS repeatTolerance,
                   d.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].[alert_definition] AS d
            WHERE d.cluster_id = @clusterId
              AND d.enabled = 1
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }, commandTimeout: 120).ToList();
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
    public static List<AlertDefinitionEntity> findByName(
        IDbConnection connection, string definitionName, long clusterId)
    {
        const string sql = """
            SELECT d.definition_id AS definitionId,
                   d.alert_source AS [source],
                   d.cluster_id AS clusterId,
                   d.component_name AS componentName,
                   d.definition_name AS definitionName,
                   d.label,
                   d.help_url AS helpURL,
                   d.description,
                   d.[scope],
                   d.enabled,
                   d.[hash],
                   d.schedule_interval AS scheduleInterval,
                   d.service_name AS serviceName,
                   d.source_type AS sourceType,
                   d.ignore_host AS ignoreHost,
                   d.repeat_tolerance AS repeatTolerance,
                   d.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].[alert_definition] AS d
            WHERE d.definition_name = @definitionName
              AND d.cluster_id = @clusterId
            """;

        return connection.Query<AlertDefinitionEntity>(
            sql, new { definitionName, clusterId }, commandTimeout: 120).ToList();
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
    public static List<AlertDefinitionEntity> findByService(
        IDbConnection connection, string serviceName, long clusterId)
    {
        const string sql = """
            SELECT d.definition_id AS definitionId,
                   d.alert_source AS [source],
                   d.cluster_id AS clusterId,
                   d.component_name AS componentName,
                   d.definition_name AS definitionName,
                   d.label,
                   d.help_url AS helpURL,
                   d.description,
                   d.[scope],
                   d.enabled,
                   d.[hash],
                   d.schedule_interval AS scheduleInterval,
                   d.service_name AS serviceName,
                   d.source_type AS sourceType,
                   d.ignore_host AS ignoreHost,
                   d.repeat_tolerance AS repeatTolerance,
                   d.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].[alert_definition] AS d
            WHERE d.service_name = @serviceName
              AND d.cluster_id = @clusterId
            """;

        return connection.Query<AlertDefinitionEntity>(
            sql, new { serviceName, clusterId }, commandTimeout: 120).ToList();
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
    public static List<AlertDefinitionEntity> findByServiceAndComponent(
        IDbConnection connection, string serviceName, string? componentName, long clusterId)
    {
        const string sql = """
            SELECT d.definition_id AS definitionId,
                   d.alert_source AS [source],
                   d.cluster_id AS clusterId,
                   d.component_name AS componentName,
                   d.definition_name AS definitionName,
                   d.label,
                   d.help_url AS helpURL,
                   d.description,
                   d.[scope],
                   d.enabled,
                   d.[hash],
                   d.schedule_interval AS scheduleInterval,
                   d.service_name AS serviceName,
                   d.source_type AS sourceType,
                   d.ignore_host AS ignoreHost,
                   d.repeat_tolerance AS repeatTolerance,
                   d.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].[alert_definition] AS d
            WHERE d.service_name = @serviceName
              AND d.component_name = @componentName
              AND d.cluster_id = @clusterId
            """;

        return connection.Query<AlertDefinitionEntity>(
            sql, new { serviceName, componentName, clusterId }, commandTimeout: 120).ToList();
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
    public static List<AlertDefinitionEntity> findByIds(
        IDbConnection connection, IEnumerable<long> definitionIds)
    {
        const string sql = """
            SELECT d.definition_id AS definitionId,
                   d.alert_source AS [source],
                   d.cluster_id AS clusterId,
                   d.component_name AS componentName,
                   d.definition_name AS definitionName,
                   d.label,
                   d.help_url AS helpURL,
                   d.description,
                   d.[scope],
                   d.enabled,
                   d.[hash],
                   d.schedule_interval AS scheduleInterval,
                   d.service_name AS serviceName,
                   d.source_type AS sourceType,
                   d.ignore_host AS ignoreHost,
                   d.repeat_tolerance AS repeatTolerance,
                   d.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].[alert_definition] AS d
            WHERE d.definition_id IN @definitionIds
            """;

        return connection.Query<AlertDefinitionEntity>(
            sql, new { definitionIds }, commandTimeout: 120).ToList();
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
    public static List<AlertDefinitionEntity> findBySourceType(
        IDbConnection connection, long clusterId, string sourceType)
    {
        const string sql = """
            SELECT d.definition_id AS definitionId,
                   d.alert_source AS [source],
                   d.cluster_id AS clusterId,
                   d.component_name AS componentName,
                   d.definition_name AS definitionName,
                   d.label,
                   d.help_url AS helpURL,
                   d.description,
                   d.[scope],
                   d.enabled,
                   d.[hash],
                   d.schedule_interval AS scheduleInterval,
                   d.service_name AS serviceName,
                   d.source_type AS sourceType,
                   d.ignore_host AS ignoreHost,
                   d.repeat_tolerance AS repeatTolerance,
                   d.repeat_tolerance_enabled AS repeatToleranceEnabled
            FROM [{{schema}}].[alert_definition] AS d
            WHERE d.cluster_id = @clusterId
              AND d.source_type = @sourceType
            """;

        return connection.Query<AlertDefinitionEntity>(
            sql, new { clusterId, sourceType }, commandTimeout: 120).ToList();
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
            SELECT g.group_id AS groupId,
                   g.cluster_id AS clusterId,
                   g.group_name AS groupName,
                   g.is_default AS isDefault,
                   g.service_name AS serviceName
            FROM [{{schema}}].[alert_group] AS g
            """;

        return connection.Query<AlertGroupEntity>(sql, commandTimeout: 120).ToList();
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
            SELECT g.group_id AS groupId,
                   g.cluster_id AS clusterId,
                   g.group_name AS groupName,
                   g.is_default AS isDefault,
                   g.service_name AS serviceName
            FROM [{{schema}}].[alert_group] AS g
            WHERE g.cluster_id = @clusterId
            """;

        return connection.Query<AlertGroupEntity>(sql, new { clusterId }, commandTimeout: 120).ToList();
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
    public static List<AlertGroupEntity> findByNameInCluster(
        IDbConnection connection, string groupName, long clusterId)
    {
        const string sql = """
            SELECT g.group_id AS groupId,
                   g.cluster_id AS clusterId,
                   g.group_name AS groupName,
                   g.is_default AS isDefault,
                   g.service_name AS serviceName
            FROM [{{schema}}].[alert_group] AS g
            WHERE g.group_name = @groupName
              AND g.cluster_id = @clusterId
            """;

        return connection.Query<AlertGroupEntity>(
            sql, new { groupName, clusterId }, commandTimeout: 120).ToList();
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
    public static List<AlertGroupEntity> findServiceDefaultGroup(
        IDbConnection connection, long clusterId, string? serviceName)
    {
        const string sql = """
            SELECT g.group_id AS groupId,
                   g.cluster_id AS clusterId,
                   g.group_name AS groupName,
                   g.is_default AS isDefault,
                   g.service_name AS serviceName
            FROM [{{schema}}].[alert_group] AS g
            WHERE g.cluster_id = @clusterId
              AND g.service_name = @serviceName
              AND g.is_default = 1
            """;

        return connection.Query<AlertGroupEntity>(
            sql, new { clusterId, serviceName }, commandTimeout: 120).ToList();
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
            SELECT g.group_id AS groupId,
                   g.cluster_id AS clusterId,
                   g.group_name AS groupName,
                   g.is_default AS isDefault,
                   g.service_name AS serviceName
            FROM [{{schema}}].[alert_group] AS g
            WHERE g.group_id IN @groupIds
            """;

        return connection.Query<AlertGroupEntity>(sql, new { groupIds }, commandTimeout: 120).ToList();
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
            SELECT h.alert_id AS alertId,
                   h.alert_instance AS alertInstance,
                   h.alert_label AS alertLabel,
                   h.alert_state AS alertState,
                   h.alert_text AS alertText,
                   h.alert_timestamp AS alertTimestamp,
                   h.cluster_id AS clusterId,
                   h.component_name AS componentName,
                   h.host_name AS hostName,
                   h.service_name AS serviceName,
                   h.alert_definition_id AS alertDefinitionId
            FROM [{{schema}}].[alert_history] AS h
            """;

        return connection.Query<AlertHistoryEntity>(sql, commandTimeout: 120).ToList();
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
            SELECT h.alert_id AS alertId,
                   h.alert_instance AS alertInstance,
                   h.alert_label AS alertLabel,
                   h.alert_state AS alertState,
                   h.alert_text AS alertText,
                   h.alert_timestamp AS alertTimestamp,
                   h.cluster_id AS clusterId,
                   h.component_name AS componentName,
                   h.host_name AS hostName,
                   h.service_name AS serviceName,
                   h.alert_definition_id AS alertDefinitionId
            FROM [{{schema}}].[alert_history] AS h
            WHERE h.cluster_id = @clusterId
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId }, commandTimeout: 120).ToList();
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
    public static List<AlertHistoryEntity> findAllInClusterWithState(
        IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        const string sql = """
            SELECT h.alert_id AS alertId,
                   h.alert_instance AS alertInstance,
                   h.alert_label AS alertLabel,
                   h.alert_state AS alertState,
                   h.alert_text AS alertText,
                   h.alert_timestamp AS alertTimestamp,
                   h.cluster_id AS clusterId,
                   h.component_name AS componentName,
                   h.host_name AS hostName,
                   h.service_name AS serviceName,
                   h.alert_definition_id AS alertDefinitionId
            FROM [{{schema}}].[alert_history] AS h
            WHERE h.cluster_id = @clusterId
              AND h.alert_state IN @alertStates
            """;

        return connection.Query<AlertHistoryEntity>(
            sql, new { clusterId, alertStates }, commandTimeout: 120).ToList();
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
    public static List<AlertHistoryEntity> findAllInClusterBetweenDates(
        IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        const string sql = """
            SELECT h.alert_id AS alertId,
                   h.alert_instance AS alertInstance,
                   h.alert_label AS alertLabel,
                   h.alert_state AS alertState,
                   h.alert_text AS alertText,
                   h.alert_timestamp AS alertTimestamp,
                   h.cluster_id AS clusterId,
                   h.component_name AS componentName,
                   h.host_name AS hostName,
                   h.service_name AS serviceName,
                   h.alert_definition_id AS alertDefinitionId
            FROM [{{schema}}].[alert_history] AS h
            WHERE h.cluster_id = @clusterId
              AND h.alert_timestamp BETWEEN @startDate AND @endDate
            """;

        return connection.Query<AlertHistoryEntity>(
            sql, new { clusterId, startDate, endDate }, commandTimeout: 120).ToList();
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
    public static List<AlertHistoryEntity> findAllInClusterBeforeDate(
        IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = """
            SELECT h.alert_id AS alertId,
                   h.alert_instance AS alertInstance,
                   h.alert_label AS alertLabel,
                   h.alert_state AS alertState,
                   h.alert_text AS alertText,
                   h.alert_timestamp AS alertTimestamp,
                   h.cluster_id AS clusterId,
                   h.component_name AS componentName,
                   h.host_name AS hostName,
                   h.service_name AS serviceName,
                   h.alert_definition_id AS alertDefinitionId
            FROM [{{schema}}].[alert_history] AS h
            WHERE h.cluster_id = @clusterId
              AND h.alert_timestamp <= @beforeDate
            """;

        return connection.Query<AlertHistoryEntity>(
            sql, new { clusterId, beforeDate }, commandTimeout: 120).ToList();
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
    public static List<dynamic> findAllIdsInClusterBeforeDate(
        IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = """
            SELECT h.alert_id AS alertId
            FROM [{{schema}}].[alert_history] AS h
            WHERE h.cluster_id = @clusterId
              AND h.alert_timestamp <= @beforeDate
            """;

        return connection.Query<dynamic>(
            sql, new { clusterId, beforeDate }, commandTimeout: 120).ToList();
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
    public static List<AlertHistoryEntity> findAllInClusterAfterDate(
        IDbConnection connection, long clusterId, long afterDate)
    {
        const string sql = """
            SELECT h.alert_id AS alertId,
                   h.alert_instance AS alertInstance,
                   h.alert_label AS alertLabel,
                   h.alert_state AS alertState,
                   h.alert_text AS alertText,
                   h.alert_timestamp AS alertTimestamp,
                   h.cluster_id AS clusterId,
                   h.component_name AS componentName,
                   h.host_name AS hostName,
                   h.service_name AS serviceName,
                   h.alert_definition_id AS alertDefinitionId
            FROM [{{schema}}].[alert_history] AS h
            WHERE h.cluster_id = @clusterId
              AND h.alert_timestamp >= @afterDate
            """;

        return connection.Query<AlertHistoryEntity>(
            sql, new { clusterId, afterDate }, commandTimeout: 120).ToList();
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
            SELECT h.alert_id AS alertId
            FROM [{{schema}}].[alert_history] AS h
            WHERE h.alert_definition_id = @definitionId
            ORDER BY h.alert_id ASC
            """;

        return connection.Query<dynamic>(sql, new { definitionId }, commandTimeout: 120).ToList();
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
            SELECT n.notification_id AS notificationId,
                   n.notify_state AS notifyState,
                   n.uuid,
                   n.history_id AS historyId,
                   n.target_id AS targetId
            FROM [{{schema}}].[alert_notice] AS n
            """;

        return connection.Query<AlertNoticeEntity>(sql, commandTimeout: 120).ToList();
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
            SELECT n.notification_id AS notificationId,
                   n.notify_state AS notifyState,
                   n.uuid,
                   n.history_id AS historyId,
                   n.target_id AS targetId
            FROM [{{schema}}].[alert_notice] AS n
            WHERE n.notify_state = @notifyState
            ORDER BY n.notification_id ASC
            """;

        return connection.Query<AlertNoticeEntity>(sql, new { notifyState }, commandTimeout: 120).ToList();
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
            SELECT n.notification_id AS notificationId,
                   n.notify_state AS notifyState,
                   n.uuid,
                   n.history_id AS historyId,
                   n.target_id AS targetId
            FROM [{{schema}}].[alert_notice] AS n
            WHERE n.uuid = @uuid
            """;

        return connection.Query<AlertNoticeEntity>(sql, new { uuid }, commandTimeout: 120).ToList();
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
    public static List<AlertNoticeEntity> findByHistoryIds(
        IDbConnection connection, IEnumerable<long> historyIds)
    {
        const string sql = """
            SELECT n.notification_id AS notificationId,
                   n.notify_state AS notifyState,
                   n.uuid,
                   n.history_id AS historyId,
                   n.target_id AS targetId
            FROM [{{schema}}].[alert_notice] AS n
            WHERE n.history_id IN @historyIds
            """;

        return connection.Query<AlertNoticeEntity>(sql, new { historyIds }, commandTimeout: 120).ToList();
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
            SELECT t.target_id AS targetId,
                   t.description,
                   t.notification_type AS notificationType,
                   t.properties,
                   t.target_name AS targetName,
                   t.is_global AS isGlobal,
                   t.is_enabled AS isEnabled
            FROM [{{schema}}].[alert_target] AS t
            """;

        return connection.Query<AlertTargetEntity>(sql, commandTimeout: 120).ToList();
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
            SELECT t.target_id AS targetId,
                   t.description,
                   t.notification_type AS notificationType,
                   t.properties,
                   t.target_name AS targetName,
                   t.is_global AS isGlobal,
                   t.is_enabled AS isEnabled
            FROM [{{schema}}].[alert_target] AS t
            WHERE t.is_global = 1
            """;

        return connection.Query<AlertTargetEntity>(sql, commandTimeout: 120).ToList();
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
            SELECT t.target_id AS targetId,
                   t.description,
                   t.notification_type AS notificationType,
                   t.properties,
                   t.target_name AS targetName,
                   t.is_global AS isGlobal,
                   t.is_enabled AS isEnabled
            FROM [{{schema}}].[alert_target] AS t
            WHERE t.target_name = @targetName
            """;

        return connection.Query<AlertTargetEntity>(sql, new { targetName }, commandTimeout: 120).ToList();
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
            SELECT t.target_id AS targetId,
                   t.description,
                   t.notification_type AS notificationType,
                   t.properties,
                   t.target_name AS targetName,
                   t.is_global AS isGlobal,
                   t.is_enabled AS isEnabled
            FROM [{{schema}}].[alert_target] AS t
            WHERE t.target_id IN @targetIds
            """;

        return connection.Query<AlertTargetEntity>(sql, new { targetIds }, commandTimeout: 120).ToList();
    }
}
```

REPORT:
```json
{
  "model": "GPT-6 (Codex, exact build unavailable)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied Codex operating and writing instructions, tool and skill descriptions, agent settings, sandbox permissions, approved command prefixes, and workspace metadata for [redacted], including the shell, date and time zone. I ignored these as sources for the translation."
  ],
  "assumptions": [
    "The requested result is the scalar columns of each selected entity. Foreign keys represent associations, including targetId for AlertNoticeEntity. The translation omits navigation graphs, relationship collections, lifecycle callbacks, ID generation and EclipseLink result caching. None of the 39 named queries selects a collection, join-table row or sequence value.",
    "Each query class uses the entity name and method name separated by an underscore to avoid collisions in the shared namespace. The file name preserves the full JPQL query name, and the method preserves its suffix. Parameters follow their first appearance in JPQL.",
    "The supplied SQL Server column types and nullability determine the C# property types. SMALLINT flags retain their numeric values as short. Date parameters are long values in Unix epoch milliseconds. The two ID projections return dynamic rows with an alertId field.",
    "Collection arguments are non-null sequences of IDs or strings suitable for Dapper list expansion within SQL Server's command parameter limit. Empty sequences select no rows.",
    "Equality predicates use SQL null semantics. Only findByNameAndNoHost explicitly matches a null host. Queries without ORDER BY have unspecified row order.",
    "The translation was reviewed from the supplied text only. Compilation and database execution were not performed."
  ]
}
```