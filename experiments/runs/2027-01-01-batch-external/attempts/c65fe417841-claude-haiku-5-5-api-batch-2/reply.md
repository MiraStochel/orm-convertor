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
    public short isEnabled { get; set; }
}
```

FILE: AlertCurrentEntity.findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindAll
{
    private const string Sql = """
        SELECT a.alert_id AS alertId,
               a.history_id AS historyId,
               a.definition_id AS definitionId,
               a.latest_timestamp AS latestTimestamp,
               a.maintenance_state AS maintenanceState,
               a.original_timestamp AS originalTimestamp,
               a.latest_text AS latestText,
               a.occurrences AS occurrences,
               a.firmness AS firmness
        FROM [{{schema}}].alert_current a
        """;

    public static List<AlertCurrentEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertCurrentEntity>(Sql).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByCluster
{
    private const string Sql = """
        SELECT a.alert_id AS alertId,
               a.history_id AS historyId,
               a.definition_id AS definitionId,
               a.latest_timestamp AS latestTimestamp,
               a.maintenance_state AS maintenanceState,
               a.original_timestamp AS originalTimestamp,
               a.latest_text AS latestText,
               a.occurrences AS occurrences,
               a.firmness AS firmness
        FROM [{{schema}}].alert_current a
        INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
        WHERE h.cluster_id = @clusterId
        """;

    public static List<AlertCurrentEntity> findByCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByDefinitionId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByDefinitionId
{
    private const string Sql = """
        SELECT a.alert_id AS alertId,
               a.history_id AS historyId,
               a.definition_id AS definitionId,
               a.latest_timestamp AS latestTimestamp,
               a.maintenance_state AS maintenanceState,
               a.original_timestamp AS originalTimestamp,
               a.latest_text AS latestText,
               a.occurrences AS occurrences,
               a.firmness AS firmness
        FROM [{{schema}}].alert_current a
        INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = a.definition_id
        WHERE d.definition_id = @definitionId
        """;

    public static List<AlertCurrentEntity> findByDefinitionId(IDbConnection connection, long definitionId)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByService.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByService
{
    private const string Sql = """
        SELECT a.alert_id AS alertId,
               a.history_id AS historyId,
               a.definition_id AS definitionId,
               a.latest_timestamp AS latestTimestamp,
               a.maintenance_state AS maintenanceState,
               a.original_timestamp AS originalTimestamp,
               a.latest_text AS latestText,
               a.occurrences AS occurrences,
               a.firmness AS firmness
        FROM [{{schema}}].alert_current a
        INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
        INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = h.alert_definition_id
        WHERE h.cluster_id = @clusterId
          AND h.service_name = @serviceName
          AND d.scope IN @inlist
        """;

    public static List<AlertCurrentEntity> findByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { clusterId, serviceName, inlist }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByHostAndName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostAndName
{
    private const string Sql = """
        SELECT a.alert_id AS alertId,
               a.history_id AS historyId,
               a.definition_id AS definitionId,
               a.latest_timestamp AS latestTimestamp,
               a.maintenance_state AS maintenanceState,
               a.original_timestamp AS originalTimestamp,
               a.latest_text AS latestText,
               a.occurrences AS occurrences,
               a.firmness AS firmness
        FROM [{{schema}}].alert_current a
        INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
        INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = h.alert_definition_id
        WHERE h.cluster_id = @clusterId
          AND d.definition_name = @definitionName
          AND h.host_name = @hostName
        """;

    public static List<AlertCurrentEntity> findByHostAndName(IDbConnection connection, long clusterId, string definitionName, string? hostName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { clusterId, definitionName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByNameAndNoHost.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByNameAndNoHost
{
    private const string Sql = """
        SELECT a.alert_id AS alertId,
               a.history_id AS historyId,
               a.definition_id AS definitionId,
               a.latest_timestamp AS latestTimestamp,
               a.maintenance_state AS maintenanceState,
               a.original_timestamp AS originalTimestamp,
               a.latest_text AS latestText,
               a.occurrences AS occurrences,
               a.firmness AS firmness
        FROM [{{schema}}].alert_current a
        INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
        INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = h.alert_definition_id
        WHERE h.cluster_id = @clusterId
          AND d.definition_name = @definitionName
          AND h.host_name IS NULL
        """;

    public static List<AlertCurrentEntity> findByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { clusterId, definitionName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByHostComponent.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostComponent
{
    private const string Sql = """
        SELECT a.alert_id AS alertId,
               a.history_id AS historyId,
               a.definition_id AS definitionId,
               a.latest_timestamp AS latestTimestamp,
               a.maintenance_state AS maintenanceState,
               a.original_timestamp AS originalTimestamp,
               a.latest_text AS latestText,
               a.occurrences AS occurrences,
               a.firmness AS firmness
        FROM [{{schema}}].alert_current a
        INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
        WHERE h.service_name = @serviceName
          AND h.component_name = @componentName
          AND h.host_name = @hostName
        """;

    public static List<AlertCurrentEntity> findByHostComponent(IDbConnection connection, string serviceName, string? componentName, string? hostName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { serviceName, componentName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByHost.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHost
{
    private const string Sql = """
        SELECT a.alert_id AS alertId,
               a.history_id AS historyId,
               a.definition_id AS definitionId,
               a.latest_timestamp AS latestTimestamp,
               a.maintenance_state AS maintenanceState,
               a.original_timestamp AS originalTimestamp,
               a.latest_text AS latestText,
               a.occurrences AS occurrences,
               a.firmness AS firmness
        FROM [{{schema}}].alert_current a
        INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
        WHERE h.host_name = @hostName
        """;

    public static List<AlertCurrentEntity> findByHost(IDbConnection connection, string? hostName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByServiceName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceName
{
    private const string Sql = """
        SELECT a.alert_id AS alertId,
               a.history_id AS historyId,
               a.definition_id AS definitionId,
               a.latest_timestamp AS latestTimestamp,
               a.maintenance_state AS maintenanceState,
               a.original_timestamp AS originalTimestamp,
               a.latest_text AS latestText,
               a.occurrences AS occurrences,
               a.firmness AS firmness
        FROM [{{schema}}].alert_current a
        INNER JOIN [{{schema}}].alert_history h ON h.alert_id = a.history_id
        WHERE h.service_name = @serviceName
        """;

    public static List<AlertCurrentEntity> findByServiceName(IDbConnection connection, string serviceName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { serviceName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findDisabled.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindDisabled
{
    private const string Sql = """
        SELECT a.alert_id AS alertId,
               a.history_id AS historyId,
               a.definition_id AS definitionId,
               a.latest_timestamp AS latestTimestamp,
               a.maintenance_state AS maintenanceState,
               a.original_timestamp AS originalTimestamp,
               a.latest_text AS latestText,
               a.occurrences AS occurrences,
               a.firmness AS firmness
        FROM [{{schema}}].alert_current a
        INNER JOIN [{{schema}}].alert_definition d ON d.definition_id = a.definition_id
        WHERE d.enabled = 0
        """;

    public static List<AlertCurrentEntity> findDisabled(IDbConnection connection)
    {
        return connection.Query<AlertCurrentEntity>(Sql).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAll
{
    private const string Sql = """
        SELECT d.definition_id AS definitionId,
               d.alert_source AS source,
               d.cluster_id AS clusterId,
               d.component_name AS componentName,
               d.definition_name AS definitionName,
               d.label AS label,
               d.help_url AS helpURL,
               d.description AS description,
               d.scope AS scope,
               d.enabled AS enabled,
               d.hash AS hash,
               d.schedule_interval AS scheduleInterval,
               d.service_name AS serviceName,
               d.source_type AS sourceType,
               d.ignore_host AS ignoreHost,
               d.repeat_tolerance AS repeatTolerance,
               d.repeat_tolerance_enabled AS repeatToleranceEnabled
        FROM [{{schema}}].alert_definition d
        """;

    public static List<AlertDefinitionEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertDefinitionEntity>(Sql).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findAllInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllInCluster
{
    private const string Sql = """
        SELECT d.definition_id AS definitionId,
               d.alert_source AS source,
               d.cluster_id AS clusterId,
               d.component_name AS componentName,
               d.definition_name AS definitionName,
               d.label AS label,
               d.help_url AS helpURL,
               d.description AS description,
               d.scope AS scope,
               d.enabled AS enabled,
               d.hash AS hash,
               d.schedule_interval AS scheduleInterval,
               d.service_name AS serviceName,
               d.source_type AS sourceType,
               d.ignore_host AS ignoreHost,
               d.repeat_tolerance AS repeatTolerance,
               d.repeat_tolerance_enabled AS repeatToleranceEnabled
        FROM [{{schema}}].alert_definition d
        WHERE d.cluster_id = @clusterId
        """;

    public static List<AlertDefinitionEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findAllEnabledInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllEnabledInCluster
{
    private const string Sql = """
        SELECT d.definition_id AS definitionId,
               d.alert_source AS source,
               d.cluster_id AS clusterId,
               d.component_name AS componentName,
               d.definition_name AS definitionName,
               d.label AS label,
               d.help_url AS helpURL,
               d.description AS description,
               d.scope AS scope,
               d.enabled AS enabled,
               d.hash AS hash,
               d.schedule_interval AS scheduleInterval,
               d.service_name AS serviceName,
               d.source_type AS sourceType,
               d.ignore_host AS ignoreHost,
               d.repeat_tolerance AS repeatTolerance,
               d.repeat_tolerance_enabled AS repeatToleranceEnabled
        FROM [{{schema}}].alert_definition d
        WHERE d.cluster_id = @clusterId
          AND d.enabled = 1
        """;

    public static List<AlertDefinitionEntity> findAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByName
{
    private const string Sql = """
        SELECT d.definition_id AS definitionId,
               d.alert_source AS source,
               d.cluster_id AS clusterId,
               d.component_name AS componentName,
               d.definition_name AS definitionName,
               d.label AS label,
               d.help_url AS helpURL,
               d.description AS description,
               d.scope AS scope,
               d.enabled AS enabled,
               d.hash AS hash,
               d.schedule_interval AS scheduleInterval,
               d.service_name AS serviceName,
               d.source_type AS sourceType,
               d.ignore_host AS ignoreHost,
               d.repeat_tolerance AS repeatTolerance,
               d.repeat_tolerance_enabled AS repeatToleranceEnabled
        FROM [{{schema}}].alert_definition d
        WHERE d.definition_name = @definitionName
          AND d.cluster_id = @clusterId
        """;

    public static List<AlertDefinitionEntity> findByName(IDbConnection connection, string definitionName, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { definitionName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findByService.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByService
{
    private const string Sql = """
        SELECT d.definition_id AS definitionId,
               d.alert_source AS source,
               d.cluster_id AS clusterId,
               d.component_name AS componentName,
               d.definition_name AS definitionName,
               d.label AS label,
               d.help_url AS helpURL,
               d.description AS description,
               d.scope AS scope,
               d.enabled AS enabled,
               d.hash AS hash,
               d.schedule_interval AS scheduleInterval,
               d.service_name AS serviceName,
               d.source_type AS sourceType,
               d.ignore_host AS ignoreHost,
               d.repeat_tolerance AS repeatTolerance,
               d.repeat_tolerance_enabled AS repeatToleranceEnabled
        FROM [{{schema}}].alert_definition d
        WHERE d.service_name = @serviceName
          AND d.cluster_id = @clusterId
        """;

    public static List<AlertDefinitionEntity> findByService(IDbConnection connection, string serviceName, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { serviceName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findByServiceAndComponent.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceAndComponent
{
    private const string Sql = """
        SELECT d.definition_id AS definitionId,
               d.alert_source AS source,
               d.cluster_id AS clusterId,
               d.component_name AS componentName,
               d.definition_name AS definitionName,
               d.label AS label,
               d.help_url AS helpURL,
               d.description AS description,
               d.scope AS scope,
               d.enabled AS enabled,
               d.hash AS hash,
               d.schedule_interval AS scheduleInterval,
               d.service_name AS serviceName,
               d.source_type AS sourceType,
               d.ignore_host AS ignoreHost,
               d.repeat_tolerance AS repeatTolerance,
               d.repeat_tolerance_enabled AS repeatToleranceEnabled
        FROM [{{schema}}].alert_definition d
        WHERE d.service_name = @serviceName
          AND d.component_name = @componentName
          AND d.cluster_id = @clusterId
        """;

    public static List<AlertDefinitionEntity> findByServiceAndComponent(IDbConnection connection, string serviceName, string? componentName, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { serviceName, componentName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findByIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByIds
{
    private const string Sql = """
        SELECT d.definition_id AS definitionId,
               d.alert_source AS source,
               d.cluster_id AS clusterId,
               d.component_name AS componentName,
               d.definition_name AS definitionName,
               d.label AS label,
               d.help_url AS helpURL,
               d.description AS description,
               d.scope AS scope,
               d.enabled AS enabled,
               d.hash AS hash,
               d.schedule_interval AS scheduleInterval,
               d.service_name AS serviceName,
               d.source_type AS sourceType,
               d.ignore_host AS ignoreHost,
               d.repeat_tolerance AS repeatTolerance,
               d.repeat_tolerance_enabled AS repeatToleranceEnabled
        FROM [{{schema}}].alert_definition d
        WHERE d.definition_id IN @definitionIds
        """;

    public static List<AlertDefinitionEntity> findByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { definitionIds }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findBySourceType.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindBySourceType
{
    private const string Sql = """
        SELECT d.definition_id AS definitionId,
               d.alert_source AS source,
               d.cluster_id AS clusterId,
               d.component_name AS componentName,
               d.definition_name AS definitionName,
               d.label AS label,
               d.help_url AS helpURL,
               d.description AS description,
               d.scope AS scope,
               d.enabled AS enabled,
               d.hash AS hash,
               d.schedule_interval AS scheduleInterval,
               d.service_name AS serviceName,
               d.source_type AS sourceType,
               d.ignore_host AS ignoreHost,
               d.repeat_tolerance AS repeatTolerance,
               d.repeat_tolerance_enabled AS repeatToleranceEnabled
        FROM [{{schema}}].alert_definition d
        WHERE d.cluster_id = @clusterId
          AND d.source_type = @sourceType
        """;

    public static List<AlertDefinitionEntity> findBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { clusterId, sourceType }).ToList();
    }
}
```

FILE: AlertGroupEntity.findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAll
{
    private const string Sql = """
        SELECT g.group_id AS groupId,
               g.cluster_id AS clusterId,
               g.group_name AS groupName,
               g.is_default AS isDefault,
               g.service_name AS serviceName
        FROM [{{schema}}].alert_group g
        """;

    public static List<AlertGroupEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertGroupEntity>(Sql).ToList();
    }
}
```

FILE: AlertGroupEntity.findAllInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllInCluster
{
    private const string Sql = """
        SELECT g.group_id AS groupId,
               g.cluster_id AS clusterId,
               g.group_name AS groupName,
               g.is_default AS isDefault,
               g.service_name AS serviceName
        FROM [{{schema}}].alert_group g
        WHERE g.cluster_id = @clusterId
        """;

    public static List<AlertGroupEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertGroupEntity>(Sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntity.findByNameInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByNameInCluster
{
    private const string Sql = """
        SELECT g.group_id AS groupId,
               g.cluster_id AS clusterId,
               g.group_name AS groupName,
               g.is_default AS isDefault,
               g.service_name AS serviceName
        FROM [{{schema}}].alert_group g
        WHERE g.group_name = @groupName
          AND g.cluster_id = @clusterId
        """;

    public static List<AlertGroupEntity> findByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        return connection.Query<AlertGroupEntity>(Sql, new { groupName, clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntity.findServiceDefaultGroup.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindServiceDefaultGroup
{
    private const string Sql = """
        SELECT g.group_id AS groupId,
               g.cluster_id AS clusterId,
               g.group_name AS groupName,
               g.is_default AS isDefault,
               g.service_name AS serviceName
        FROM [{{schema}}].alert_group g
        WHERE g.cluster_id = @clusterId
          AND g.service_name = @serviceName
          AND g.is_default = 1
        """;

    public static List<AlertGroupEntity> findServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
    {
        return connection.Query<AlertGroupEntity>(Sql, new { clusterId, serviceName }).ToList();
    }
}
```

FILE: AlertGroupEntity.findByIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByIds
{
    private const string Sql = """
        SELECT g.group_id AS groupId,
               g.cluster_id AS clusterId,
               g.group_name AS groupName,
               g.is_default AS isDefault,
               g.service_name AS serviceName
        FROM [{{schema}}].alert_group g
        WHERE g.group_id IN @groupIds
        """;

    public static List<AlertGroupEntity> findByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        return connection.Query<AlertGroupEntity>(Sql, new { groupIds }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAll
{
    private const string Sql = """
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
        FROM [{{schema}}].alert_history h
        """;

    public static List<AlertHistoryEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertHistoryEntity>(Sql).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInCluster
{
    private const string Sql = """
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
        FROM [{{schema}}].alert_history h
        WHERE h.cluster_id = @clusterId
        """;

    public static List<AlertHistoryEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterWithState.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterWithState
{
    private const string Sql = """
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
        FROM [{{schema}}].alert_history h
        WHERE h.cluster_id = @clusterId
          AND h.alert_state IN @alertStates
        """;

    public static List<AlertHistoryEntity> findAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId, alertStates }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBetweenDates
{
    private const string Sql = """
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
        FROM [{{schema}}].alert_history h
        WHERE h.cluster_id = @clusterId
          AND h.alert_timestamp BETWEEN @startDate AND @endDate
        """;

    public static List<AlertHistoryEntity> findAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId, startDate, endDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBeforeDate
{
    private const string Sql = """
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
        FROM [{{schema}}].alert_history h
        WHERE h.cluster_id = @clusterId
          AND h.alert_timestamp <= @beforeDate
        """;

    public static List<AlertHistoryEntity> findAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllIdsInClusterBeforeDate
{
    private const string Sql = """
        SELECT h.alert_id AS alertId
        FROM [{{schema}}].alert_history h
        WHERE h.cluster_id = @clusterId
          AND h.alert_timestamp <= @beforeDate
        """;

    public static List<dynamic> findAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        return connection.Query<dynamic>(Sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterAfterDate
{
    private const string Sql = """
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
        FROM [{{schema}}].alert_history h
        WHERE h.cluster_id = @clusterId
          AND h.alert_timestamp >= @afterDate
        """;

    public static List<AlertHistoryEntity> findAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId, afterDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindHistoryIdsByDefinitionId
{
    private const string Sql = """
        SELECT h.alert_id AS alertId
        FROM [{{schema}}].alert_history h
        WHERE h.alert_definition_id = @definitionId
        ORDER BY h.alert_id
        """;

    public static List<dynamic> findHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        return connection.Query<dynamic>(Sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertNoticeEntity.findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindAll
{
    private const string Sql = """
        SELECT n.notification_id AS notificationId,
               n.notify_state AS notifyState,
               n.uuid AS uuid,
               n.history_id AS historyId,
               n.target_id AS targetId
        FROM [{{schema}}].alert_notice n
        """;

    public static List<AlertNoticeEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertNoticeEntity>(Sql).ToList();
    }
}
```

FILE: AlertNoticeEntity.findByState.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByState
{
    private const string Sql = """
        SELECT n.notification_id AS notificationId,
               n.notify_state AS notifyState,
               n.uuid AS uuid,
               n.history_id AS historyId,
               n.target_id AS targetId
        FROM [{{schema}}].alert_notice n
        WHERE n.notify_state = @notifyState
        ORDER BY n.notification_id
        """;

    public static List<AlertNoticeEntity> findByState(IDbConnection connection, string notifyState)
    {
        return connection.Query<AlertNoticeEntity>(Sql, new { notifyState }).ToList();
    }
}
```

FILE: AlertNoticeEntity.findByUuid.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByUuid
{
    private const string Sql = """
        SELECT n.notification_id AS notificationId,
               n.notify_state AS notifyState,
               n.uuid AS uuid,
               n.history_id AS historyId,
               n.target_id AS targetId
        FROM [{{schema}}].alert_notice n
        WHERE n.uuid = @uuid
        """;

    public static List<AlertNoticeEntity> findByUuid(IDbConnection connection, string uuid)
    {
        return connection.Query<AlertNoticeEntity>(Sql, new { uuid }).ToList();
    }
}
```

FILE: AlertNoticeEntity.findByHistoryIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByHistoryIds
{
    private const string Sql = """
        SELECT n.notification_id AS notificationId,
               n.notify_state AS notifyState,
               n.uuid AS uuid,
               n.history_id AS historyId,
               n.target_id AS targetId
        FROM [{{schema}}].alert_notice n
        WHERE n.history_id IN @historyIds
        """;

    public static List<AlertNoticeEntity> findByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        return connection.Query<AlertNoticeEntity>(Sql, new { historyIds }).ToList();
    }
}
```

FILE: AlertTargetEntity.findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAll
{
    private const string Sql = """
        SELECT t.target_id AS targetId,
               t.description AS description,
               t.notification_type AS notificationType,
               t.properties AS properties,
               t.target_name AS targetName,
               t.is_global AS isGlobal,
               t.is_enabled AS isEnabled
        FROM [{{schema}}].alert_target t
        """;

    public static List<AlertTargetEntity> findAll(IDbConnection connection)
    {
        return connection.Query<AlertTargetEntity>(Sql).ToList();
    }
}
```

FILE: AlertTargetEntity.findAllGlobal.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllGlobal
{
    private const string Sql = """
        SELECT t.target_id AS targetId,
               t.description AS description,
               t.notification_type AS notificationType,
               t.properties AS properties,
               t.target_name AS targetName,
               t.is_global AS isGlobal,
               t.is_enabled AS isEnabled
        FROM [{{schema}}].alert_target t
        WHERE t.is_global = 1
        """;

    public static List<AlertTargetEntity> findAllGlobal(IDbConnection connection)
    {
        return connection.Query<AlertTargetEntity>(Sql).ToList();
    }
}
```

FILE: AlertTargetEntity.findByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByName
{
    private const string Sql = """
        SELECT t.target_id AS targetId,
               t.description AS description,
               t.notification_type AS notificationType,
               t.properties AS properties,
               t.target_name AS targetName,
               t.is_global AS isGlobal,
               t.is_enabled AS isEnabled
        FROM [{{schema}}].alert_target t
        WHERE t.target_name = @targetName
        """;

    public static List<AlertTargetEntity> findByName(IDbConnection connection, string targetName)
    {
        return connection.Query<AlertTargetEntity>(Sql, new { targetName }).ToList();
    }
}
```

FILE: AlertTargetEntity.findByIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByIds
{
    private const string Sql = """
        SELECT t.target_id AS targetId,
               t.description AS description,
               t.notification_type AS notificationType,
               t.properties AS properties,
               t.target_name AS targetName,
               t.is_global AS isGlobal,
               t.is_enabled AS isEnabled
        FROM [{{schema}}].alert_target t
        WHERE t.target_id IN @targetIds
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
  "model": "Claude, a large language model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are mapped only to the columns of their own table. Navigation associations (alertHistory, alertDefinition, alertTarget, alertGroups, alertTargets, alertDefinitions, alertNotices) are not mapped as properties; the foreign-key columns they use are kept as scalar properties (historyId and definitionId in AlertCurrentEntity, alertDefinitionId in AlertHistoryEntity, historyId and targetId in AlertNoticeEntity).",
    "Dapper does not match underscores to camel case in this environment, so every SQL column is aliased to the camelCase Java property name, and the C# properties keep the Java property names (for example alertId, source for alert_source, helpURL for help_url).",
    "Java property names are kept as C# property names and query names are kept as method names (findAll, findByCluster, ...). The static class of each query file is the entity name followed by the query name in PascalCase, so that the class names are unique in the namespace.",
    "The namespace is the Java package org.apache.ambari.server.orm.entities, written unchanged as org.apache.ambari.server.orm.entities.",
    "C# types follow the columns: BIGINT to long, INTEGER to int, SMALLINT to short, VARCHAR and TEXT to string; a string column is nullable (string?) only where the column allows NULL. Columns defined NOT NULL, including the Java fields that are nullable in Java only, are non-nullable.",
    "JPQL implicit joins are translated to INNER JOIN, because EclipseLink uses inner joins for traversed to-one paths. The join follows the path written in the query: alert.alertHistory uses alert_current.history_id, alert.alertHistory.alertDefinition uses alert_history.alert_definition_id, and alert.alertDefinition uses alert_current.definition_id. Every column is qualified with its table alias, so joins produce no ambiguous names.",
    "Parameters are passed with Dapper's anonymous object under the JPQL parameter names. Integer parameters are long, string parameters are string (string? where the value may be null and the query compares it with =, IS NULL or stores it). A null parameter compared with = yields no rows, as in EclipseLink.",
    "IN :param lists are translated to IN @param, which Dapper expands; an empty list yields no rows, as in EclipseLink.",
    "Queries with a projection (findAllIdsInClusterBeforeDate and findHistoryIdsByDefinitionId of AlertHistoryEntity) return List<dynamic> with a single column aliased alertId.",
    "ORDER BY is translated only where the JPQL has it (findByState, findHistoryIdsByDefinitionId). Other queries have no ORDER BY, as in the source.",
    "The EclipseLink query-results-cache hints of findByName in AlertDefinitionEntity are not translated: Dapper has no result cache, so each call reads the current rows from the database.",
    "The TEXT columns (description, alert_source, alert_text, latest_text, properties) are read as strings and are used in no predicate, join or ORDER BY, because SQL Server does not allow those on text types.",
    "Dapper sends .NET strings as NVARCHAR parameters, so comparisons with the VARCHAR columns are converted implicitly. Under the collation SQL_Latin1_General_CP1_CI_AS this gives the same rows; it may affect index use only.",
    "The table annotations, mapping attributes and SQL texts of the input are translated into SQL texts that use [{{schema}}] as the schema of every table; the C# entity classes carry no table annotation.",
    "The TableGenerator table ambari_sequences and the join tables alert_grouping and alert_group_target are not mapped, because no query reads them and they are not entities in the translation.",
    "No command timeout, transaction, connection string or Dapper setting is set in the code; the environment of the caller applies.",
    "The Java license headers, comments and equals/hashCode/toString methods are not translated, because they do not affect the rows returned by the queries."
  ]
}
```