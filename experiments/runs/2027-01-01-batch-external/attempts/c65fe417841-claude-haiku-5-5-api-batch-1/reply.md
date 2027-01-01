FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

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
namespace org.apache.ambari.server.orm.entities;

public class AlertDefinitionEntity
{
    public long DefinitionId { get; set; }

    public long ClusterId { get; set; }

    public string DefinitionName { get; set; } = string.Empty;

    public string ServiceName { get; set; } = string.Empty;

    public string? ComponentName { get; set; }

    public string Scope { get; set; } = string.Empty;

    public string? Label { get; set; }

    public string? HelpUrl { get; set; }

    public string? Description { get; set; }

    public short Enabled { get; set; }

    public int ScheduleInterval { get; set; }

    public string SourceType { get; set; } = string.Empty;

    public string AlertSource { get; set; } = string.Empty;

    public string Hash { get; set; } = string.Empty;

    public short IgnoreHost { get; set; }

    public int RepeatTolerance { get; set; }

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

    public short IsDefault { get; set; }

    public string? ServiceName { get; set; }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertHistoryEntity
{
    public long AlertId { get; set; }

    public long ClusterId { get; set; }

    public long AlertDefinitionId { get; set; }

    public string ServiceName { get; set; } = string.Empty;

    public string? ComponentName { get; set; }

    public string? HostName { get; set; }

    public string? AlertInstance { get; set; }

    public long AlertTimestamp { get; set; }

    public string? AlertLabel { get; set; }

    public string AlertState { get; set; } = string.Empty;

    public string? AlertText { get; set; }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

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
namespace org.apache.ambari.server.orm.entities;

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

FILE: AlertCurrentEntity.findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAll
{
    public static List<AlertCurrentEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId, c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState, c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText, c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current AS c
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

public static class AlertCurrentEntity_findByCluster
{
    public static List<AlertCurrentEntity> findByCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId, c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState, c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText, c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current AS c
            INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = c.history_id
            WHERE h.cluster_id = @clusterId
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

public static class AlertCurrentEntity_findByDefinitionId
{
    public static List<AlertCurrentEntity> findByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId, c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState, c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText, c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current AS c
            WHERE c.definition_id = @definitionId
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

public static class AlertCurrentEntity_findByService
{
    public static List<AlertCurrentEntity> findByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId, c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState, c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText, c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current AS c
            INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = c.history_id
            INNER JOIN [{{schema}}].alert_definition AS d ON d.definition_id = h.alert_definition_id
            WHERE h.cluster_id = @clusterId AND h.service_name = @serviceName AND d.scope IN @inlist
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

public static class AlertCurrentEntity_findByHostAndName
{
    public static List<AlertCurrentEntity> findByHostAndName(IDbConnection connection, long clusterId, string definitionName, string hostName)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId, c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState, c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText, c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current AS c
            INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = c.history_id
            INNER JOIN [{{schema}}].alert_definition AS d ON d.definition_id = h.alert_definition_id
            WHERE h.cluster_id = @clusterId AND d.definition_name = @definitionName AND h.host_name = @hostName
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

public static class AlertCurrentEntity_findByNameAndNoHost
{
    public static List<AlertCurrentEntity> findByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId, c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState, c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText, c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current AS c
            INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = c.history_id
            INNER JOIN [{{schema}}].alert_definition AS d ON d.definition_id = h.alert_definition_id
            WHERE h.cluster_id = @clusterId AND d.definition_name = @definitionName AND h.host_name IS NULL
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

public static class AlertCurrentEntity_findByHostComponent
{
    public static List<AlertCurrentEntity> findByHostComponent(IDbConnection connection, string serviceName, string componentName, string hostName)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId, c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState, c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText, c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current AS c
            INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = c.history_id
            WHERE h.service_name = @serviceName AND h.component_name = @componentName AND h.host_name = @hostName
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

public static class AlertCurrentEntity_findByHost
{
    public static List<AlertCurrentEntity> findByHost(IDbConnection connection, string hostName)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId, c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState, c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText, c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current AS c
            INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = c.history_id
            WHERE h.host_name = @hostName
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

public static class AlertCurrentEntity_findByServiceName
{
    public static List<AlertCurrentEntity> findByServiceName(IDbConnection connection, string serviceName)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId, c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState, c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText, c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current AS c
            INNER JOIN [{{schema}}].alert_history AS h ON h.alert_id = c.history_id
            WHERE h.service_name = @serviceName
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

public static class AlertCurrentEntity_findDisabled
{
    public static List<AlertCurrentEntity> findDisabled(IDbConnection connection)
    {
        const string sql = """
            SELECT c.alert_id AS AlertId, c.history_id AS HistoryId, c.definition_id AS DefinitionId, c.latest_timestamp AS LatestTimestamp, c.maintenance_state AS MaintenanceState, c.original_timestamp AS OriginalTimestamp, c.latest_text AS LatestText, c.occurrences AS Occurrences, c.firmness AS Firmness
            FROM [{{schema}}].alert_current AS c
            INNER JOIN [{{schema}}].alert_definition AS d ON d.definition_id = c.definition_id
            WHERE d.enabled = 0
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

public static class AlertDefinitionEntity_findAll
{
    public static List<AlertDefinitionEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT d.definition_id AS DefinitionId, d.cluster_id AS ClusterId, d.definition_name AS DefinitionName, d.service_name AS ServiceName, d.component_name AS ComponentName, d.scope AS Scope, d.label AS Label, d.help_url AS HelpUrl, d.description AS Description, d.enabled AS Enabled, d.schedule_interval AS ScheduleInterval, d.source_type AS SourceType, d.alert_source AS AlertSource, d.hash AS Hash, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance, d.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS d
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

public static class AlertDefinitionEntity_findAllInCluster
{
    public static List<AlertDefinitionEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT d.definition_id AS DefinitionId, d.cluster_id AS ClusterId, d.definition_name AS DefinitionName, d.service_name AS ServiceName, d.component_name AS ComponentName, d.scope AS Scope, d.label AS Label, d.help_url AS HelpUrl, d.description AS Description, d.enabled AS Enabled, d.schedule_interval AS ScheduleInterval, d.source_type AS SourceType, d.alert_source AS AlertSource, d.hash AS Hash, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance, d.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS d
            WHERE d.cluster_id = @clusterId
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

public static class AlertDefinitionEntity_findAllEnabledInCluster
{
    public static List<AlertDefinitionEntity> findAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT d.definition_id AS DefinitionId, d.cluster_id AS ClusterId, d.definition_name AS DefinitionName, d.service_name AS ServiceName, d.component_name AS ComponentName, d.scope AS Scope, d.label AS Label, d.help_url AS HelpUrl, d.description AS Description, d.enabled AS Enabled, d.schedule_interval AS ScheduleInterval, d.source_type AS SourceType, d.alert_source AS AlertSource, d.hash AS Hash, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance, d.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS d
            WHERE d.cluster_id = @clusterId AND d.enabled = 1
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

public static class AlertDefinitionEntity_findByName
{
    public static List<AlertDefinitionEntity> findByName(IDbConnection connection, string definitionName, long clusterId)
    {
        const string sql = """
            SELECT d.definition_id AS DefinitionId, d.cluster_id AS ClusterId, d.definition_name AS DefinitionName, d.service_name AS ServiceName, d.component_name AS ComponentName, d.scope AS Scope, d.label AS Label, d.help_url AS HelpUrl, d.description AS Description, d.enabled AS Enabled, d.schedule_interval AS ScheduleInterval, d.source_type AS SourceType, d.alert_source AS AlertSource, d.hash AS Hash, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance, d.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS d
            WHERE d.definition_name = @definitionName AND d.cluster_id = @clusterId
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

public static class AlertDefinitionEntity_findByService
{
    public static List<AlertDefinitionEntity> findByService(IDbConnection connection, string serviceName, long clusterId)
    {
        const string sql = """
            SELECT d.definition_id AS DefinitionId, d.cluster_id AS ClusterId, d.definition_name AS DefinitionName, d.service_name AS ServiceName, d.component_name AS ComponentName, d.scope AS Scope, d.label AS Label, d.help_url AS HelpUrl, d.description AS Description, d.enabled AS Enabled, d.schedule_interval AS ScheduleInterval, d.source_type AS SourceType, d.alert_source AS AlertSource, d.hash AS Hash, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance, d.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS d
            WHERE d.service_name = @serviceName AND d.cluster_id = @clusterId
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

public static class AlertDefinitionEntity_findByServiceAndComponent
{
    public static List<AlertDefinitionEntity> findByServiceAndComponent(IDbConnection connection, string serviceName, string componentName, long clusterId)
    {
        const string sql = """
            SELECT d.definition_id AS DefinitionId, d.cluster_id AS ClusterId, d.definition_name AS DefinitionName, d.service_name AS ServiceName, d.component_name AS ComponentName, d.scope AS Scope, d.label AS Label, d.help_url AS HelpUrl, d.description AS Description, d.enabled AS Enabled, d.schedule_interval AS ScheduleInterval, d.source_type AS SourceType, d.alert_source AS AlertSource, d.hash AS Hash, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance, d.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS d
            WHERE d.service_name = @serviceName AND d.component_name = @componentName AND d.cluster_id = @clusterId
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

public static class AlertDefinitionEntity_findByIds
{
    public static List<AlertDefinitionEntity> findByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        const string sql = """
            SELECT d.definition_id AS DefinitionId, d.cluster_id AS ClusterId, d.definition_name AS DefinitionName, d.service_name AS ServiceName, d.component_name AS ComponentName, d.scope AS Scope, d.label AS Label, d.help_url AS HelpUrl, d.description AS Description, d.enabled AS Enabled, d.schedule_interval AS ScheduleInterval, d.source_type AS SourceType, d.alert_source AS AlertSource, d.hash AS Hash, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance, d.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS d
            WHERE d.definition_id IN @definitionIds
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

public static class AlertDefinitionEntity_findBySourceType
{
    public static List<AlertDefinitionEntity> findBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        const string sql = """
            SELECT d.definition_id AS DefinitionId, d.cluster_id AS ClusterId, d.definition_name AS DefinitionName, d.service_name AS ServiceName, d.component_name AS ComponentName, d.scope AS Scope, d.label AS Label, d.help_url AS HelpUrl, d.description AS Description, d.enabled AS Enabled, d.schedule_interval AS ScheduleInterval, d.source_type AS SourceType, d.alert_source AS AlertSource, d.hash AS Hash, d.ignore_host AS IgnoreHost, d.repeat_tolerance AS RepeatTolerance, d.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition AS d
            WHERE d.cluster_id = @clusterId AND d.source_type = @sourceType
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

public static class AlertGroupEntity_findAll
{
    public static List<AlertGroupEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName, g.is_default AS IsDefault, g.service_name AS ServiceName
            FROM [{{schema}}].alert_group AS g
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

public static class AlertGroupEntity_findAllInCluster
{
    public static List<AlertGroupEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName, g.is_default AS IsDefault, g.service_name AS ServiceName
            FROM [{{schema}}].alert_group AS g
            WHERE g.cluster_id = @clusterId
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

public static class AlertGroupEntity_findByNameInCluster
{
    public static List<AlertGroupEntity> findByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        const string sql = """
            SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName, g.is_default AS IsDefault, g.service_name AS ServiceName
            FROM [{{schema}}].alert_group AS g
            WHERE g.group_name = @groupName AND g.cluster_id = @clusterId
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

public static class AlertGroupEntity_findServiceDefaultGroup
{
    public static List<AlertGroupEntity> findServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
    {
        const string sql = """
            SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName, g.is_default AS IsDefault, g.service_name AS ServiceName
            FROM [{{schema}}].alert_group AS g
            WHERE g.cluster_id = @clusterId AND g.service_name = @serviceName AND g.is_default = 1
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

public static class AlertGroupEntity_findByIds
{
    public static List<AlertGroupEntity> findByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        const string sql = """
            SELECT g.group_id AS GroupId, g.cluster_id AS ClusterId, g.group_name AS GroupName, g.is_default AS IsDefault, g.service_name AS ServiceName
            FROM [{{schema}}].alert_group AS g
            WHERE g.group_id IN @groupIds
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

public static class AlertHistoryEntity_findAll
{
    public static List<AlertHistoryEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId, h.cluster_id AS ClusterId, h.alert_definition_id AS AlertDefinitionId, h.service_name AS ServiceName, h.component_name AS ComponentName, h.host_name AS HostName, h.alert_instance AS AlertInstance, h.alert_timestamp AS AlertTimestamp, h.alert_label AS AlertLabel, h.alert_state AS AlertState, h.alert_text AS AlertText
            FROM [{{schema}}].alert_history AS h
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

public static class AlertHistoryEntity_findAllInCluster
{
    public static List<AlertHistoryEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId, h.cluster_id AS ClusterId, h.alert_definition_id AS AlertDefinitionId, h.service_name AS ServiceName, h.component_name AS ComponentName, h.host_name AS HostName, h.alert_instance AS AlertInstance, h.alert_timestamp AS AlertTimestamp, h.alert_label AS AlertLabel, h.alert_state AS AlertState, h.alert_text AS AlertText
            FROM [{{schema}}].alert_history AS h
            WHERE h.cluster_id = @clusterId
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

public static class AlertHistoryEntity_findAllInClusterWithState
{
    public static List<AlertHistoryEntity> findAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId, h.cluster_id AS ClusterId, h.alert_definition_id AS AlertDefinitionId, h.service_name AS ServiceName, h.component_name AS ComponentName, h.host_name AS HostName, h.alert_instance AS AlertInstance, h.alert_timestamp AS AlertTimestamp, h.alert_label AS AlertLabel, h.alert_state AS AlertState, h.alert_text AS AlertText
            FROM [{{schema}}].alert_history AS h
            WHERE h.cluster_id = @clusterId AND h.alert_state IN @alertStates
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

public static class AlertHistoryEntity_findAllInClusterBetweenDates
{
    public static List<AlertHistoryEntity> findAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId, h.cluster_id AS ClusterId, h.alert_definition_id AS AlertDefinitionId, h.service_name AS ServiceName, h.component_name AS ComponentName, h.host_name AS HostName, h.alert_instance AS AlertInstance, h.alert_timestamp AS AlertTimestamp, h.alert_label AS AlertLabel, h.alert_state AS AlertState, h.alert_text AS AlertText
            FROM [{{schema}}].alert_history AS h
            WHERE h.cluster_id = @clusterId AND h.alert_timestamp BETWEEN @startDate AND @endDate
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

public static class AlertHistoryEntity_findAllInClusterBeforeDate
{
    public static List<AlertHistoryEntity> findAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId, h.cluster_id AS ClusterId, h.alert_definition_id AS AlertDefinitionId, h.service_name AS ServiceName, h.component_name AS ComponentName, h.host_name AS HostName, h.alert_instance AS AlertInstance, h.alert_timestamp AS AlertTimestamp, h.alert_label AS AlertLabel, h.alert_state AS AlertState, h.alert_text AS AlertText
            FROM [{{schema}}].alert_history AS h
            WHERE h.cluster_id = @clusterId AND h.alert_timestamp <= @beforeDate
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

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDate
{
    public static List<dynamic> findAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId
            FROM [{{schema}}].alert_history AS h
            WHERE h.cluster_id = @clusterId AND h.alert_timestamp <= @beforeDate
            """;
        return connection.Query<dynamic>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDate
{
    public static List<AlertHistoryEntity> findAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId, h.cluster_id AS ClusterId, h.alert_definition_id AS AlertDefinitionId, h.service_name AS ServiceName, h.component_name AS ComponentName, h.host_name AS HostName, h.alert_instance AS AlertInstance, h.alert_timestamp AS AlertTimestamp, h.alert_label AS AlertLabel, h.alert_state AS AlertState, h.alert_text AS AlertText
            FROM [{{schema}}].alert_history AS h
            WHERE h.cluster_id = @clusterId AND h.alert_timestamp >= @afterDate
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

public static class AlertHistoryEntity_findHistoryIdsByDefinitionId
{
    public static List<dynamic> findHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT h.alert_id AS AlertId
            FROM [{{schema}}].alert_history AS h
            WHERE h.alert_definition_id = @definitionId
            ORDER BY h.alert_id
            """;
        return connection.Query<dynamic>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertNoticeEntity.findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAll
{
    public static List<AlertNoticeEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT n.notification_id AS NotificationId, n.target_id AS TargetId, n.history_id AS HistoryId, n.notify_state AS NotifyState, n.uuid AS Uuid
            FROM [{{schema}}].alert_notice AS n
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

public static class AlertNoticeEntity_findByState
{
    public static List<AlertNoticeEntity> findByState(IDbConnection connection, string notifyState)
    {
        const string sql = """
            SELECT n.notification_id AS NotificationId, n.target_id AS TargetId, n.history_id AS HistoryId, n.notify_state AS NotifyState, n.uuid AS Uuid
            FROM [{{schema}}].alert_notice AS n
            WHERE n.notify_state = @notifyState
            ORDER BY n.notification_id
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

public static class AlertNoticeEntity_findByUuid
{
    public static List<AlertNoticeEntity> findByUuid(IDbConnection connection, string uuid)
    {
        const string sql = """
            SELECT n.notification_id AS NotificationId, n.target_id AS TargetId, n.history_id AS HistoryId, n.notify_state AS NotifyState, n.uuid AS Uuid
            FROM [{{schema}}].alert_notice AS n
            WHERE n.uuid = @uuid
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

public static class AlertNoticeEntity_findByHistoryIds
{
    public static List<AlertNoticeEntity> findByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        const string sql = """
            SELECT n.notification_id AS NotificationId, n.target_id AS TargetId, n.history_id AS HistoryId, n.notify_state AS NotifyState, n.uuid AS Uuid
            FROM [{{schema}}].alert_notice AS n
            WHERE n.history_id IN @historyIds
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

public static class AlertTargetEntity_findAll
{
    public static List<AlertTargetEntity> findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT t.target_id AS TargetId, t.target_name AS TargetName, t.notification_type AS NotificationType, t.properties AS Properties, t.description AS Description, t.is_global AS IsGlobal, t.is_enabled AS IsEnabled
            FROM [{{schema}}].alert_target AS t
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

public static class AlertTargetEntity_findAllGlobal
{
    public static List<AlertTargetEntity> findAllGlobal(IDbConnection connection)
    {
        const string sql = """
            SELECT t.target_id AS TargetId, t.target_name AS TargetName, t.notification_type AS NotificationType, t.properties AS Properties, t.description AS Description, t.is_global AS IsGlobal, t.is_enabled AS IsEnabled
            FROM [{{schema}}].alert_target AS t
            WHERE t.is_global = 1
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

public static class AlertTargetEntity_findByName
{
    public static List<AlertTargetEntity> findByName(IDbConnection connection, string targetName)
    {
        const string sql = """
            SELECT t.target_id AS TargetId, t.target_name AS TargetName, t.notification_type AS NotificationType, t.properties AS Properties, t.description AS Description, t.is_global AS IsGlobal, t.is_enabled AS IsEnabled
            FROM [{{schema}}].alert_target AS t
            WHERE t.target_name = @targetName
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

public static class AlertTargetEntity_findByIds
{
    public static List<AlertTargetEntity> findByIds(IDbConnection connection, IEnumerable<long> targetIds)
    {
        const string sql = """
            SELECT t.target_id AS TargetId, t.target_name AS TargetName, t.notification_type AS NotificationType, t.properties AS Properties, t.description AS Description, t.is_global AS IsGlobal, t.is_enabled AS IsEnabled
            FROM [{{schema}}].alert_target AS t
            WHERE t.target_id IN @targetIds
            """;
        return connection.Query<AlertTargetEntity>(sql, new { targetIds }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the Java package org.apache.ambari.server.orm.entities is kept as the C# file-scoped namespace, spelled as in the input; all entity and query files share it.",
    "Entity classes: one per Java entity (AlertCurrentEntity, AlertDefinitionEntity, AlertGroupEntity, AlertHistoryEntity, AlertNoticeEntity, AlertTargetEntity). Only the columns of each entity's own table are mapped. JPA associations (alertHistory, alertDefinition, alertGroups, alertTargets, alertNotices, alertTarget) are not mapped, so queries return only the columns of the entity's table.",
    "Property names are the PascalCase spelling of the column names (e.g. alert_source -> AlertSource, help_url -> HelpUrl). Dapper is used with its default name matching, so every SQL column is aliased to the property name (AS AlertId, etc.).",
    "Types: BIGINT -> long, INTEGER -> int, SMALLINT -> short, VARCHAR/TEXT NOT NULL -> string initialised to string.Empty, VARCHAR/TEXT nullable -> string?. Java wrapper types and Java defaults (e.g. maintenanceState = \"OFF\", firmness = \"HARD\", enabled = 1) are not carried over, since the translation reads and never writes.",
    "Schema: every table is written as [{{schema}}].table_name, inside the SQL texts; the placeholder is not interpolated (no $ prefix on the raw string literals).",
    "Query files: one file per named query, 39 in total. Class name is <Entity>_<query name> and method name is the query name, spelled as in the input. Files are named <Entity>.<query>.cs.",
    "Parameters: one method parameter per named parameter of the JPQL, named as in the input, in the order they first appear in the JPQL. BIGINT ids, timestamps and dates are long; string parameters are string; IN-list parameters are IEnumerable<T> and are expanded by Dapper (IN @name).",
    "JPQL path expressions are translated to INNER JOINs: alert.alertHistory.* to alert_history on alert_history.alert_id = alert_current.history_id; alert.alertHistory.alertDefinition.* to alert_definition via alert_history.alert_definition_id; alert.alertDefinition.* to alert_definition via alert_current.definition_id. The foreign keys are NOT NULL and enforced, so the inner joins do not drop rows that the JPA navigation would keep.",
    "Projections (findAllIdsInClusterBeforeDate, findHistoryIdsByDefinitionId) return List<dynamic> with a column named AlertId.",
    "ORDER BY is emitted only where the JPQL has one (findByState, findHistoryIdsByDefinitionId). JPQL queries without ORDER BY give no order guarantee, and none is added.",
    "The EclipseLink query results cache hint on AlertDefinitionEntity.findByName (with ignore-null and size 5000) has no Dapper equivalent; the translation reads the database on every call, so cached (possibly stale) results are not reproduced.",
    "The TableGenerator ambari_sequences is not translated: no query reads it, and Dapper generates no ids. Insert, update and id generation are outside this translation.",
    "An empty IN list: Dapper expands it to a condition that matches no row, so the query returns an empty list.",
    "Large IN lists are subject to SQL Server's limit of 2100 parameters per command; the translation does not split them.",
    "No command timeout is set on the calls; the caller's environment supplies the 120-second timeout.",
    "Nullable reference types: the non-nullable string properties are initialised to string.Empty to avoid nullable warnings; Dapper assigns the values read from the database.",
    "No repository class, connection string or configuration was written, as required. The ambari_sequences table and the alert_target_states table have no entity and no query in the input, so no classes were produced for them."
  ]
}
```