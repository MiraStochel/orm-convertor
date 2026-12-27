FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity
{
    public long alertId { get; set; }

    public long historyId { get; set; }

    public long definitionId { get; set; }

    public long latestTimestamp { get; set; }

    public string? maintenanceState { get; set; }

    public long originalTimestamp { get; set; }

    public string? latestText { get; set; }

    public long occurrences { get; set; }

    public string firmness { get; set; } = null!;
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

    public string? scope { get; set; }

    public int enabled { get; set; }

    public string hash { get; set; } = null!;

    public int scheduleInterval { get; set; }

    public string serviceName { get; set; } = null!;

    public string sourceType { get; set; } = null!;

    public int ignoreHost { get; set; }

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

    public string groupName { get; set; } = null!;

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

    public short isEnabled { get; set; }
}
```

FILE: AlertCurrentEntity.findAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAll_Query
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT a.[alert_id] AS [alertId],
                   a.[history_id] AS [historyId],
                   a.[definition_id] AS [definitionId],
                   a.[latest_timestamp] AS [latestTimestamp],
                   a.[maintenance_state] AS [maintenanceState],
                   a.[original_timestamp] AS [originalTimestamp],
                   a.[latest_text] AS [latestText],
                   a.[occurrences] AS [occurrences],
                   a.[firmness] AS [firmness]
            FROM {{schema}}.alert_current AS a
            """;

        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByCluster.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByCluster_Query
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByCluster(IDbConnection connection, long? clusterId)
    {
        const string sql = """
            SELECT a.[alert_id] AS [alertId],
                   a.[history_id] AS [historyId],
                   a.[definition_id] AS [definitionId],
                   a.[latest_timestamp] AS [latestTimestamp],
                   a.[maintenance_state] AS [maintenanceState],
                   a.[original_timestamp] AS [originalTimestamp],
                   a.[latest_text] AS [latestText],
                   a.[occurrences] AS [occurrences],
                   a.[firmness] AS [firmness]
            FROM {{schema}}.alert_current AS a
            INNER JOIN {{schema}}.alert_history AS h ON h.[alert_id] = a.[history_id]
            WHERE (h.[cluster_id] = @clusterId OR (@clusterId IS NULL AND h.[cluster_id] IS NULL))
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByDefinitionId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionId_Query
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByDefinitionId(IDbConnection connection, long? definitionId)
    {
        const string sql = """
            SELECT a.[alert_id] AS [alertId],
                   a.[history_id] AS [historyId],
                   a.[definition_id] AS [definitionId],
                   a.[latest_timestamp] AS [latestTimestamp],
                   a.[maintenance_state] AS [maintenanceState],
                   a.[original_timestamp] AS [originalTimestamp],
                   a.[latest_text] AS [latestText],
                   a.[occurrences] AS [occurrences],
                   a.[firmness] AS [firmness]
            FROM {{schema}}.alert_current AS a
            WHERE (a.[definition_id] = @definitionId OR (@definitionId IS NULL AND a.[definition_id] IS NULL))
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByService.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByService_Query
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByService(IDbConnection connection, long? clusterId, string? serviceName, IEnumerable<string>? inlist)
    {
        const string sql = """
            SELECT a.[alert_id] AS [alertId],
                   a.[history_id] AS [historyId],
                   a.[definition_id] AS [definitionId],
                   a.[latest_timestamp] AS [latestTimestamp],
                   a.[maintenance_state] AS [maintenanceState],
                   a.[original_timestamp] AS [originalTimestamp],
                   a.[latest_text] AS [latestText],
                   a.[occurrences] AS [occurrences],
                   a.[firmness] AS [firmness]
            FROM {{schema}}.alert_current AS a
            INNER JOIN {{schema}}.alert_history AS h ON h.[alert_id] = a.[history_id]
            INNER JOIN {{schema}}.alert_definition AS d ON d.[definition_id] = h.[alert_definition_id]
            WHERE (h.[cluster_id] = @clusterId OR (@clusterId IS NULL AND h.[cluster_id] IS NULL))
              AND (h.[service_name] = @serviceName OR (@serviceName IS NULL AND h.[service_name] IS NULL))
              AND d.[scope] IN @inlist
            """;

        List<string> inlistValues = (inlist ?? Enumerable.Empty<string>()).Where(v => v is not null).ToList();

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, serviceName, inlist = inlistValues }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByHostAndName.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndName_Query
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByHostAndName(IDbConnection connection, long? clusterId, string? definitionName, string? hostName)
    {
        const string sql = """
            SELECT a.[alert_id] AS [alertId],
                   a.[history_id] AS [historyId],
                   a.[definition_id] AS [definitionId],
                   a.[latest_timestamp] AS [latestTimestamp],
                   a.[maintenance_state] AS [maintenanceState],
                   a.[original_timestamp] AS [originalTimestamp],
                   a.[latest_text] AS [latestText],
                   a.[occurrences] AS [occurrences],
                   a.[firmness] AS [firmness]
            FROM {{schema}}.alert_current AS a
            INNER JOIN {{schema}}.alert_history AS h ON h.[alert_id] = a.[history_id]
            INNER JOIN {{schema}}.alert_definition AS d ON d.[definition_id] = h.[alert_definition_id]
            WHERE (h.[cluster_id] = @clusterId OR (@clusterId IS NULL AND h.[cluster_id] IS NULL))
              AND (d.[definition_name] = @definitionName OR (@definitionName IS NULL AND d.[definition_name] IS NULL))
              AND (h.[host_name] = @hostName OR (@hostName IS NULL AND h.[host_name] IS NULL))
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByNameAndNoHost.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHost_Query
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByNameAndNoHost(IDbConnection connection, long? clusterId, string? definitionName)
    {
        const string sql = """
            SELECT a.[alert_id] AS [alertId],
                   a.[history_id] AS [historyId],
                   a.[definition_id] AS [definitionId],
                   a.[latest_timestamp] AS [latestTimestamp],
                   a.[maintenance_state] AS [maintenanceState],
                   a.[original_timestamp] AS [originalTimestamp],
                   a.[latest_text] AS [latestText],
                   a.[occurrences] AS [occurrences],
                   a.[firmness] AS [firmness]
            FROM {{schema}}.alert_current AS a
            INNER JOIN {{schema}}.alert_history AS h ON h.[alert_id] = a.[history_id]
            INNER JOIN {{schema}}.alert_definition AS d ON d.[definition_id] = h.[alert_definition_id]
            WHERE (h.[cluster_id] = @clusterId OR (@clusterId IS NULL AND h.[cluster_id] IS NULL))
              AND (d.[definition_name] = @definitionName OR (@definitionName IS NULL AND d.[definition_name] IS NULL))
              AND h.[host_name] IS NULL
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByHostComponent.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponent_Query
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByHostComponent(IDbConnection connection, string? serviceName, string? componentName, string? hostName)
    {
        const string sql = """
            SELECT a.[alert_id] AS [alertId],
                   a.[history_id] AS [historyId],
                   a.[definition_id] AS [definitionId],
                   a.[latest_timestamp] AS [latestTimestamp],
                   a.[maintenance_state] AS [maintenanceState],
                   a.[original_timestamp] AS [originalTimestamp],
                   a.[latest_text] AS [latestText],
                   a.[occurrences] AS [occurrences],
                   a.[firmness] AS [firmness]
            FROM {{schema}}.alert_current AS a
            INNER JOIN {{schema}}.alert_history AS h ON h.[alert_id] = a.[history_id]
            WHERE (h.[service_name] = @serviceName OR (@serviceName IS NULL AND h.[service_name] IS NULL))
              AND (h.[component_name] = @componentName OR (@componentName IS NULL AND h.[component_name] IS NULL))
              AND (h.[host_name] = @hostName OR (@hostName IS NULL AND h.[host_name] IS NULL))
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { serviceName, componentName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByHost.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHost_Query
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByHost(IDbConnection connection, string? hostName)
    {
        const string sql = """
            SELECT a.[alert_id] AS [alertId],
                   a.[history_id] AS [historyId],
                   a.[definition_id] AS [definitionId],
                   a.[latest_timestamp] AS [latestTimestamp],
                   a.[maintenance_state] AS [maintenanceState],
                   a.[original_timestamp] AS [originalTimestamp],
                   a.[latest_text] AS [latestText],
                   a.[occurrences] AS [occurrences],
                   a.[firmness] AS [firmness]
            FROM {{schema}}.alert_current AS a
            INNER JOIN {{schema}}.alert_history AS h ON h.[alert_id] = a.[history_id]
            WHERE (h.[host_name] = @hostName OR (@hostName IS NULL AND h.[host_name] IS NULL))
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findByServiceName.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceName_Query
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByServiceName(IDbConnection connection, string? serviceName)
    {
        const string sql = """
            SELECT a.[alert_id] AS [alertId],
                   a.[history_id] AS [historyId],
                   a.[definition_id] AS [definitionId],
                   a.[latest_timestamp] AS [latestTimestamp],
                   a.[maintenance_state] AS [maintenanceState],
                   a.[original_timestamp] AS [originalTimestamp],
                   a.[latest_text] AS [latestText],
                   a.[occurrences] AS [occurrences],
                   a.[firmness] AS [firmness]
            FROM {{schema}}.alert_current AS a
            INNER JOIN {{schema}}.alert_history AS h ON h.[alert_id] = a.[history_id]
            WHERE (h.[service_name] = @serviceName OR (@serviceName IS NULL AND h.[service_name] IS NULL))
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { serviceName }).ToList();
    }
}
```

FILE: AlertCurrentEntity.findDisabled.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabled_Query
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findDisabled(IDbConnection connection)
    {
        const string sql = """
            SELECT a.[alert_id] AS [alertId],
                   a.[history_id] AS [historyId],
                   a.[definition_id] AS [definitionId],
                   a.[latest_timestamp] AS [latestTimestamp],
                   a.[maintenance_state] AS [maintenanceState],
                   a.[original_timestamp] AS [originalTimestamp],
                   a.[latest_text] AS [latestText],
                   a.[occurrences] AS [occurrences],
                   a.[firmness] AS [firmness]
            FROM {{schema}}.alert_current AS a
            INNER JOIN {{schema}}.alert_definition AS d ON d.[definition_id] = a.[definition_id]
            WHERE d.[enabled] = 0
            """;

        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAll_Query
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ad.[definition_id] AS [definitionId],
                   ad.[alert_source] AS [source],
                   ad.[cluster_id] AS [clusterId],
                   ad.[component_name] AS [componentName],
                   ad.[definition_name] AS [definitionName],
                   ad.[label] AS [label],
                   ad.[help_url] AS [helpURL],
                   ad.[description] AS [description],
                   ad.[scope] AS [scope],
                   ad.[enabled] AS [enabled],
                   ad.[hash] AS [hash],
                   ad.[schedule_interval] AS [scheduleInterval],
                   ad.[service_name] AS [serviceName],
                   ad.[source_type] AS [sourceType],
                   ad.[ignore_host] AS [ignoreHost],
                   ad.[repeat_tolerance] AS [repeatTolerance],
                   ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
            FROM {{schema}}.alert_definition AS ad
            """;

        return connection.Query<AlertDefinitionEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findAllInCluster.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInCluster_Query
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findAllInCluster(IDbConnection connection, long? clusterId)
    {
        const string sql = """
            SELECT ad.[definition_id] AS [definitionId],
                   ad.[alert_source] AS [source],
                   ad.[cluster_id] AS [clusterId],
                   ad.[component_name] AS [componentName],
                   ad.[definition_name] AS [definitionName],
                   ad.[label] AS [label],
                   ad.[help_url] AS [helpURL],
                   ad.[description] AS [description],
                   ad.[scope] AS [scope],
                   ad.[enabled] AS [enabled],
                   ad.[hash] AS [hash],
                   ad.[schedule_interval] AS [scheduleInterval],
                   ad.[service_name] AS [serviceName],
                   ad.[source_type] AS [sourceType],
                   ad.[ignore_host] AS [ignoreHost],
                   ad.[repeat_tolerance] AS [repeatTolerance],
                   ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
            FROM {{schema}}.alert_definition AS ad
            WHERE (ad.[cluster_id] = @clusterId OR (@clusterId IS NULL AND ad.[cluster_id] IS NULL))
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findAllEnabledInCluster.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInCluster_Query
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findAllEnabledInCluster(IDbConnection connection, long? clusterId)
    {
        const string sql = """
            SELECT ad.[definition_id] AS [definitionId],
                   ad.[alert_source] AS [source],
                   ad.[cluster_id] AS [clusterId],
                   ad.[component_name] AS [componentName],
                   ad.[definition_name] AS [definitionName],
                   ad.[label] AS [label],
                   ad.[help_url] AS [helpURL],
                   ad.[description] AS [description],
                   ad.[scope] AS [scope],
                   ad.[enabled] AS [enabled],
                   ad.[hash] AS [hash],
                   ad.[schedule_interval] AS [scheduleInterval],
                   ad.[service_name] AS [serviceName],
                   ad.[source_type] AS [sourceType],
                   ad.[ignore_host] AS [ignoreHost],
                   ad.[repeat_tolerance] AS [repeatTolerance],
                   ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
            FROM {{schema}}.alert_definition AS ad
            WHERE (ad.[cluster_id] = @clusterId OR (@clusterId IS NULL AND ad.[cluster_id] IS NULL))
              AND ad.[enabled] = 1
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findByName.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByName_Query
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findByName(IDbConnection connection, string? definitionName, long? clusterId)
    {
        const string sql = """
            SELECT ad.[definition_id] AS [definitionId],
                   ad.[alert_source] AS [source],
                   ad.[cluster_id] AS [clusterId],
                   ad.[component_name] AS [componentName],
                   ad.[definition_name] AS [definitionName],
                   ad.[label] AS [label],
                   ad.[help_url] AS [helpURL],
                   ad.[description] AS [description],
                   ad.[scope] AS [scope],
                   ad.[enabled] AS [enabled],
                   ad.[hash] AS [hash],
                   ad.[schedule_interval] AS [scheduleInterval],
                   ad.[service_name] AS [serviceName],
                   ad.[source_type] AS [sourceType],
                   ad.[ignore_host] AS [ignoreHost],
                   ad.[repeat_tolerance] AS [repeatTolerance],
                   ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
            FROM {{schema}}.alert_definition AS ad
            WHERE (ad.[definition_name] = @definitionName OR (@definitionName IS NULL AND ad.[definition_name] IS NULL))
              AND (ad.[cluster_id] = @clusterId OR (@clusterId IS NULL AND ad.[cluster_id] IS NULL))
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { definitionName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findByService.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByService_Query
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findByService(IDbConnection connection, string? serviceName, long? clusterId)
    {
        const string sql = """
            SELECT ad.[definition_id] AS [definitionId],
                   ad.[alert_source] AS [source],
                   ad.[cluster_id] AS [clusterId],
                   ad.[component_name] AS [componentName],
                   ad.[definition_name] AS [definitionName],
                   ad.[label] AS [label],
                   ad.[help_url] AS [helpURL],
                   ad.[description] AS [description],
                   ad.[scope] AS [scope],
                   ad.[enabled] AS [enabled],
                   ad.[hash] AS [hash],
                   ad.[schedule_interval] AS [scheduleInterval],
                   ad.[service_name] AS [serviceName],
                   ad.[source_type] AS [sourceType],
                   ad.[ignore_host] AS [ignoreHost],
                   ad.[repeat_tolerance] AS [repeatTolerance],
                   ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
            FROM {{schema}}.alert_definition AS ad
            WHERE (ad.[service_name] = @serviceName OR (@serviceName IS NULL AND ad.[service_name] IS NULL))
              AND (ad.[cluster_id] = @clusterId OR (@clusterId IS NULL AND ad.[cluster_id] IS NULL))
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findByServiceAndComponent.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponent_Query
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findByServiceAndComponent(IDbConnection connection, string? serviceName, string? componentName, long? clusterId)
    {
        const string sql = """
            SELECT ad.[definition_id] AS [definitionId],
                   ad.[alert_source] AS [source],
                   ad.[cluster_id] AS [clusterId],
                   ad.[component_name] AS [componentName],
                   ad.[definition_name] AS [definitionName],
                   ad.[label] AS [label],
                   ad.[help_url] AS [helpURL],
                   ad.[description] AS [description],
                   ad.[scope] AS [scope],
                   ad.[enabled] AS [enabled],
                   ad.[hash] AS [hash],
                   ad.[schedule_interval] AS [scheduleInterval],
                   ad.[service_name] AS [serviceName],
                   ad.[source_type] AS [sourceType],
                   ad.[ignore_host] AS [ignoreHost],
                   ad.[repeat_tolerance] AS [repeatTolerance],
                   ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
            FROM {{schema}}.alert_definition AS ad
            WHERE (ad.[service_name] = @serviceName OR (@serviceName IS NULL AND ad.[service_name] IS NULL))
              AND (ad.[component_name] = @componentName OR (@componentName IS NULL AND ad.[component_name] IS NULL))
              AND (ad.[cluster_id] = @clusterId OR (@clusterId IS NULL AND ad.[cluster_id] IS NULL))
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, componentName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findByIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIds_Query
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findByIds(IDbConnection connection, IEnumerable<long>? definitionIds)
    {
        const string sql = """
            SELECT ad.[definition_id] AS [definitionId],
                   ad.[alert_source] AS [source],
                   ad.[cluster_id] AS [clusterId],
                   ad.[component_name] AS [componentName],
                   ad.[definition_name] AS [definitionName],
                   ad.[label] AS [label],
                   ad.[help_url] AS [helpURL],
                   ad.[description] AS [description],
                   ad.[scope] AS [scope],
                   ad.[enabled] AS [enabled],
                   ad.[hash] AS [hash],
                   ad.[schedule_interval] AS [scheduleInterval],
                   ad.[service_name] AS [serviceName],
                   ad.[source_type] AS [sourceType],
                   ad.[ignore_host] AS [ignoreHost],
                   ad.[repeat_tolerance] AS [repeatTolerance],
                   ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.[definition_id] IN @definitionIds
            """;

        List<long> definitionIdValues = (definitionIds ?? Enumerable.Empty<long>()).ToList();

        return connection.Query<AlertDefinitionEntity>(sql, new { definitionIds = definitionIdValues }).ToList();
    }
}
```

FILE: AlertDefinitionEntity.findBySourceType.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceType_Query
{
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findBySourceType(IDbConnection connection, long? clusterId, string? sourceType)
    {
        const string sql = """
            SELECT ad.[definition_id] AS [definitionId],
                   ad.[alert_source] AS [source],
                   ad.[cluster_id] AS [clusterId],
                   ad.[component_name] AS [componentName],
                   ad.[definition_name] AS [definitionName],
                   ad.[label] AS [label],
                   ad.[help_url] AS [helpURL],
                   ad.[description] AS [description],
                   ad.[scope] AS [scope],
                   ad.[enabled] AS [enabled],
                   ad.[hash] AS [hash],
                   ad.[schedule_interval] AS [scheduleInterval],
                   ad.[service_name] AS [serviceName],
                   ad.[source_type] AS [sourceType],
                   ad.[ignore_host] AS [ignoreHost],
                   ad.[repeat_tolerance] AS [repeatTolerance],
                   ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
            FROM {{schema}}.alert_definition AS ad
            WHERE (ad.[cluster_id] = @clusterId OR (@clusterId IS NULL AND ad.[cluster_id] IS NULL))
              AND (ad.[source_type] = @sourceType OR (@sourceType IS NULL AND ad.[source_type] IS NULL))
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId, sourceType }).ToList();
    }
}
```

FILE: AlertGroupEntity.findAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAll_Query
{
    public static List<AlertGroupEntity> AlertGroupEntity_findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT g.[group_id] AS [groupId],
                   g.[cluster_id] AS [clusterId],
                   g.[group_name] AS [groupName],
                   g.[is_default] AS [isDefault],
                   g.[service_name] AS [serviceName]
            FROM {{schema}}.alert_group AS g
            """;

        return connection.Query<AlertGroupEntity>(sql).ToList();
    }
}
```

FILE: AlertGroupEntity.findAllInCluster.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInCluster_Query
{
    public static List<AlertGroupEntity> AlertGroupEntity_findAllInCluster(IDbConnection connection, long? clusterId)
    {
        const string sql = """
            SELECT g.[group_id] AS [groupId],
                   g.[cluster_id] AS [clusterId],
                   g.[group_name] AS [groupName],
                   g.[is_default] AS [isDefault],
                   g.[service_name] AS [serviceName]
            FROM {{schema}}.alert_group AS g
            WHERE (g.[cluster_id] = @clusterId OR (@clusterId IS NULL AND g.[cluster_id] IS NULL))
            """;

        return connection.Query<AlertGroupEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntity.findByNameInCluster.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInCluster_Query
{
    public static List<AlertGroupEntity> AlertGroupEntity_findByNameInCluster(IDbConnection connection, string? groupName, long? clusterId)
    {
        const string sql = """
            SELECT g.[group_id] AS [groupId],
                   g.[cluster_id] AS [clusterId],
                   g.[group_name] AS [groupName],
                   g.[is_default] AS [isDefault],
                   g.[service_name] AS [serviceName]
            FROM {{schema}}.alert_group AS g
            WHERE (g.[group_name] = @groupName OR (@groupName IS NULL AND g.[group_name] IS NULL))
              AND (g.[cluster_id] = @clusterId OR (@clusterId IS NULL AND g.[cluster_id] IS NULL))
            """;

        return connection.Query<AlertGroupEntity>(sql, new { groupName, clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntity.findServiceDefaultGroup.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroup_Query
{
    public static List<AlertGroupEntity> AlertGroupEntity_findServiceDefaultGroup(IDbConnection connection, long? clusterId, string? serviceName)
    {
        const string sql = """
            SELECT g.[group_id] AS [groupId],
                   g.[cluster_id] AS [clusterId],
                   g.[group_name] AS [groupName],
                   g.[is_default] AS [isDefault],
                   g.[service_name] AS [serviceName]
            FROM {{schema}}.alert_group AS g
            WHERE (g.[cluster_id] = @clusterId OR (@clusterId IS NULL AND g.[cluster_id] IS NULL))
              AND (g.[service_name] = @serviceName OR (@serviceName IS NULL AND g.[service_name] IS NULL))
              AND g.[is_default] = 1
            """;

        return connection.Query<AlertGroupEntity>(sql, new { clusterId, serviceName }).ToList();
    }
}
```

FILE: AlertGroupEntity.findByIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIds_Query
{
    public static List<AlertGroupEntity> AlertGroupEntity_findByIds(IDbConnection connection, IEnumerable<long>? groupIds)
    {
        const string sql = """
            SELECT g.[group_id] AS [groupId],
                   g.[cluster_id] AS [clusterId],
                   g.[group_name] AS [groupName],
                   g.[is_default] AS [isDefault],
                   g.[service_name] AS [serviceName]
            FROM {{schema}}.alert_group AS g
            WHERE g.[group_id] IN @groupIds
            """;

        List<long> groupIdValues = (groupIds ?? Enumerable.Empty<long>()).ToList();

        return connection.Query<AlertGroupEntity>(sql, new { groupIds = groupIdValues }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAll_Query
{
    public static List<AlertHistoryEntity> AlertHistoryEntity_findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT h.[alert_id] AS [alertId],
                   h.[alert_instance] AS [alertInstance],
                   h.[alert_label] AS [alertLabel],
                   h.[alert_state] AS [alertState],
                   h.[alert_text] AS [alertText],
                   h.[alert_timestamp] AS [alertTimestamp],
                   h.[cluster_id] AS [clusterId],
                   h.[component_name] AS [componentName],
                   h.[host_name] AS [hostName],
                   h.[service_name] AS [serviceName],
                   h.[alert_definition_id] AS [alertDefinitionId]
            FROM {{schema}}.alert_history AS h
            """;

        return connection.Query<AlertHistoryEntity>(sql).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInCluster.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInCluster_Query
{
    public static List<AlertHistoryEntity> AlertHistoryEntity_findAllInCluster(IDbConnection connection, long? clusterId)
    {
        const string sql = """
            SELECT h.[alert_id] AS [alertId],
                   h.[alert_instance] AS [alertInstance],
                   h.[alert_label] AS [alertLabel],
                   h.[alert_state] AS [alertState],
                   h.[alert_text] AS [alertText],
                   h.[alert_timestamp] AS [alertTimestamp],
                   h.[cluster_id] AS [clusterId],
                   h.[component_name] AS [componentName],
                   h.[host_name] AS [hostName],
                   h.[service_name] AS [serviceName],
                   h.[alert_definition_id] AS [alertDefinitionId]
            FROM {{schema}}.alert_history AS h
            WHERE (h.[cluster_id] = @clusterId OR (@clusterId IS NULL AND h.[cluster_id] IS NULL))
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterWithState.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithState_Query
{
    public static List<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterWithState(IDbConnection connection, long? clusterId, IEnumerable<string>? alertStates)
    {
        const string sql = """
            SELECT h.[alert_id] AS [alertId],
                   h.[alert_instance] AS [alertInstance],
                   h.[alert_label] AS [alertLabel],
                   h.[alert_state] AS [alertState],
                   h.[alert_text] AS [alertText],
                   h.[alert_timestamp] AS [alertTimestamp],
                   h.[cluster_id] AS [clusterId],
                   h.[component_name] AS [componentName],
                   h.[host_name] AS [hostName],
                   h.[service_name] AS [serviceName],
                   h.[alert_definition_id] AS [alertDefinitionId]
            FROM {{schema}}.alert_history AS h
            WHERE (h.[cluster_id] = @clusterId OR (@clusterId IS NULL AND h.[cluster_id] IS NULL))
              AND h.[alert_state] IN @alertStates
            """;

        List<string> alertStateValues = (alertStates ?? Enumerable.Empty<string>()).Where(v => v is not null).ToList();

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, alertStates = alertStateValues }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDates_Query
{
    public static List<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterBetweenDates(IDbConnection connection, long? clusterId, long? startDate, long? endDate)
    {
        const string sql = """
            SELECT h.[alert_id] AS [alertId],
                   h.[alert_instance] AS [alertInstance],
                   h.[alert_label] AS [alertLabel],
                   h.[alert_state] AS [alertState],
                   h.[alert_text] AS [alertText],
                   h.[alert_timestamp] AS [alertTimestamp],
                   h.[cluster_id] AS [clusterId],
                   h.[component_name] AS [componentName],
                   h.[host_name] AS [hostName],
                   h.[service_name] AS [serviceName],
                   h.[alert_definition_id] AS [alertDefinitionId]
            FROM {{schema}}.alert_history AS h
            WHERE (h.[cluster_id] = @clusterId OR (@clusterId IS NULL AND h.[cluster_id] IS NULL))
              AND h.[alert_timestamp] BETWEEN @startDate AND @endDate
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, startDate, endDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDate_Query
{
    public static List<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterBeforeDate(IDbConnection connection, long? clusterId, long? beforeDate)
    {
        const string sql = """
            SELECT h.[alert_id] AS [alertId],
                   h.[alert_instance] AS [alertInstance],
                   h.[alert_label] AS [alertLabel],
                   h.[alert_state] AS [alertState],
                   h.[alert_text] AS [alertText],
                   h.[alert_timestamp] AS [alertTimestamp],
                   h.[cluster_id] AS [clusterId],
                   h.[component_name] AS [componentName],
                   h.[host_name] AS [hostName],
                   h.[service_name] AS [serviceName],
                   h.[alert_definition_id] AS [alertDefinitionId]
            FROM {{schema}}.alert_history AS h
            WHERE (h.[cluster_id] = @clusterId OR (@clusterId IS NULL AND h.[cluster_id] IS NULL))
              AND h.[alert_timestamp] <= @beforeDate
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDate_Query
{
    public static List<dynamic> AlertHistoryEntity_findAllIdsInClusterBeforeDate(IDbConnection connection, long? clusterId, long? beforeDate)
    {
        const string sql = """
            SELECT h.[alert_id] AS [alertId]
            FROM {{schema}}.alert_history AS h
            WHERE (h.[cluster_id] = @clusterId OR (@clusterId IS NULL AND h.[cluster_id] IS NULL))
              AND h.[alert_timestamp] <= @beforeDate
            """;

        return connection.Query(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDate_Query
{
    public static List<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterAfterDate(IDbConnection connection, long? clusterId, long? afterDate)
    {
        const string sql = """
            SELECT h.[alert_id] AS [alertId],
                   h.[alert_instance] AS [alertInstance],
                   h.[alert_label] AS [alertLabel],
                   h.[alert_state] AS [alertState],
                   h.[alert_text] AS [alertText],
                   h.[alert_timestamp] AS [alertTimestamp],
                   h.[cluster_id] AS [clusterId],
                   h.[component_name] AS [componentName],
                   h.[host_name] AS [hostName],
                   h.[service_name] AS [serviceName],
                   h.[alert_definition_id] AS [alertDefinitionId]
            FROM {{schema}}.alert_history AS h
            WHERE (h.[cluster_id] = @clusterId OR (@clusterId IS NULL AND h.[cluster_id] IS NULL))
              AND h.[alert_timestamp] >= @afterDate
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, afterDate }).ToList();
    }
}
```

FILE: AlertHistoryEntity.findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionId_Query
{
    public static List<dynamic> AlertHistoryEntity_findHistoryIdsByDefinitionId(IDbConnection connection, long? definitionId)
    {
        const string sql = """
            SELECT h.[alert_id] AS [alertId]
            FROM {{schema}}.alert_history AS h
            WHERE (h.[alert_definition_id] = @definitionId OR (@definitionId IS NULL AND h.[alert_definition_id] IS NULL))
            ORDER BY h.[alert_id]
            """;

        return connection.Query(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertNoticeEntity.findAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAll_Query
{
    public static List<AlertNoticeEntity> AlertNoticeEntity_findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT n.[notification_id] AS [notificationId],
                   n.[notify_state] AS [notifyState],
                   n.[uuid] AS [uuid],
                   n.[history_id] AS [historyId],
                   n.[target_id] AS [targetId]
            FROM {{schema}}.alert_notice AS n
            """;

        return connection.Query<AlertNoticeEntity>(sql).ToList();
    }
}
```

FILE: AlertNoticeEntity.findByState.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByState_Query
{
    public static List<AlertNoticeEntity> AlertNoticeEntity_findByState(IDbConnection connection, string? notifyState)
    {
        const string sql = """
            SELECT n.[notification_id] AS [notificationId],
                   n.[notify_state] AS [notifyState],
                   n.[uuid] AS [uuid],
                   n.[history_id] AS [historyId],
                   n.[target_id] AS [targetId]
            FROM {{schema}}.alert_notice AS n
            WHERE (n.[notify_state] = @notifyState OR (@notifyState IS NULL AND n.[notify_state] IS NULL))
            ORDER BY n.[notification_id]
            """;

        return connection.Query<AlertNoticeEntity>(sql, new { notifyState }).ToList();
    }
}
```

FILE: AlertNoticeEntity.findByUuid.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuid_Query
{
    public static List<AlertNoticeEntity> AlertNoticeEntity_findByUuid(IDbConnection connection, string? uuid)
    {
        const string sql = """
            SELECT n.[notification_id] AS [notificationId],
                   n.[notify_state] AS [notifyState],
                   n.[uuid] AS [uuid],
                   n.[history_id] AS [historyId],
                   n.[target_id] AS [targetId]
            FROM {{schema}}.alert_notice AS n
            WHERE (n.[uuid] = @uuid OR (@uuid IS NULL AND n.[uuid] IS NULL))
            """;

        return connection.Query<AlertNoticeEntity>(sql, new { uuid }).ToList();
    }
}
```

FILE: AlertNoticeEntity.findByHistoryIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIds_Query
{
    public static List<AlertNoticeEntity> AlertNoticeEntity_findByHistoryIds(IDbConnection connection, IEnumerable<long>? historyIds)
    {
        const string sql = """
            SELECT n.[notification_id] AS [notificationId],
                   n.[notify_state] AS [notifyState],
                   n.[uuid] AS [uuid],
                   n.[history_id] AS [historyId],
                   n.[target_id] AS [targetId]
            FROM {{schema}}.alert_notice AS n
            WHERE n.[history_id] IN @historyIds
            """;

        List<long> historyIdValues = (historyIds ?? Enumerable.Empty<long>()).ToList();

        return connection.Query<AlertNoticeEntity>(sql, new { historyIds = historyIdValues }).ToList();
    }
}
```

FILE: AlertTargetEntity.findAll.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAll_Query
{
    public static List<AlertTargetEntity> AlertTargetEntity_findAll(IDbConnection connection)
    {
        const string sql = """
            SELECT t.[target_id] AS [targetId],
                   t.[description] AS [description],
                   t.[notification_type] AS [notificationType],
                   t.[properties] AS [properties],
                   t.[target_name] AS [targetName],
                   t.[is_global] AS [isGlobal],
                   t.[is_enabled] AS [isEnabled]
            FROM {{schema}}.alert_target AS t
            """;

        return connection.Query<AlertTargetEntity>(sql).ToList();
    }
}
```

FILE: AlertTargetEntity.findAllGlobal.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobal_Query
{
    public static List<AlertTargetEntity> AlertTargetEntity_findAllGlobal(IDbConnection connection)
    {
        const string sql = """
            SELECT t.[target_id] AS [targetId],
                   t.[description] AS [description],
                   t.[notification_type] AS [notificationType],
                   t.[properties] AS [properties],
                   t.[target_name] AS [targetName],
                   t.[is_global] AS [isGlobal],
                   t.[is_enabled] AS [isEnabled]
            FROM {{schema}}.alert_target AS t
            WHERE t.[is_global] = 1
            """;

        return connection.Query<AlertTargetEntity>(sql).ToList();
    }
}
```

FILE: AlertTargetEntity.findByName.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByName_Query
{
    public static List<AlertTargetEntity> AlertTargetEntity_findByName(IDbConnection connection, string? targetName)
    {
        const string sql = """
            SELECT t.[target_id] AS [targetId],
                   t.[description] AS [description],
                   t.[notification_type] AS [notificationType],
                   t.[properties] AS [properties],
                   t.[target_name] AS [targetName],
                   t.[is_global] AS [isGlobal],
                   t.[is_enabled] AS [isEnabled]
            FROM {{schema}}.alert_target AS t
            WHERE (t.[target_name] = @targetName OR (@targetName IS NULL AND t.[target_name] IS NULL))
            """;

        return connection.Query<AlertTargetEntity>(sql, new { targetName }).ToList();
    }
}
```

FILE: AlertTargetEntity.findByIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIds_Query
{
    public static List<AlertTargetEntity> AlertTargetEntity_findByIds(IDbConnection connection, IEnumerable<long>? targetIds)
    {
        const string sql = """
            SELECT t.[target_id] AS [targetId],
                   t.[description] AS [description],
                   t.[notification_type] AS [notificationType],
                   t.[properties] AS [properties],
                   t.[target_name] AS [targetName],
                   t.[is_global] AS [isGlobal],
                   t.[is_enabled] AS [isEnabled]
            FROM {{schema}}.alert_target AS t
            WHERE t.[target_id] IN @targetIds
            """;

        List<long> targetIdValues = (targetIds ?? Enumerable.Empty<long>()).ToList();

        return connection.Query<AlertTargetEntity>(sql, new { targetIds = targetIdValues }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface with the user's e-mail address (ignored, not used anywhere in the answer).",
    "An environment description in the system prompt (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from the input and from memory of EclipseLink, Dapper and T-SQL behaviour.",
    "The namespace of all files is the Java package of the input, org.apache.ambari.server.orm.entities, written as a file-scoped C# namespace.",
    "Property names are the Java field names of the input, unchanged (camelCase). Every SQL column is aliased to its property name, because Dapper does not match underscore column names when MatchNamesWithUnderscores is false.",
    "Property types follow the Java field type and the declared nullability of the column: Long -> long, Integer -> int, Short -> short, String -> string; columns without nullable = false become string?. Properties carry no default values (e.g. no 'OFF', 'HARD', 1), because Dapper leaves a property untouched when the column is NULL and a default would then differ from what EclipseLink reads.",
    "Association properties (alertHistory, alertDefinition, alertTarget, alertGroups, alertDefinitions, alertTargets, alertNotices) are not carried over, since Dapper reads flat rows. The join tables alert_grouping and alert_group_target are not used by any query and are not mapped.",
    "AlertNoticeEntity gets one added scalar property, targetId, for the column target_id, which the input maps only through the association alertTarget; this keeps every column of alert_notice mapped.",
    "Each query is one file named <query name>.cs (e.g. AlertCurrentEntity.findAll.cs). The method is named after the query with the dot replaced by an underscore (AlertCurrentEntity_findAll), because a C# identifier cannot contain a dot. The static class is named <method name>_Query, because a class cannot contain a member with its own name.",
    "Method parameters keep the names of the JPQL parameters and appear in the order of their first use in the JPQL text. Scalar parameters are nullable (long?, string?). The parameters startDate, endDate, beforeDate and afterDate are long, because they are compared with the Long attribute alertTimestamp. Collection parameters are IEnumerable<long> or IEnumerable<string>.",
    "EclipseLink turns '= :param' into 'IS NULL' when the bound parameter value is null. This is reproduced with (col = @p OR (@p IS NULL AND col IS NULL)). For <=, >= and BETWEEN a null parameter yields no rows in both systems.",
    "IN :list is translated to Dapper's list expansion (IN @list). A null or empty collection returns no rows (Dapper rewrites it to a subquery with no rows); EclipseLink would likely produce invalid SQL for an empty collection. Null elements are removed from string lists, since they can never match and Dapper rejects a null first element. Lists above the SQL Server limit of 2100 parameters fail, as they do with EclipseLink's bound parameters.",
    "Paths through to-one associations (alert.alertHistory.x, alert.alertHistory.alertDefinition.x, alert.alertDefinition.enabled) are translated to INNER JOINs on the join columns, as EclipseLink does.",
    "AlertCurrentEntity.findByDefinitionId compares the foreign key column alert_current.definition_id directly, without joining alert_definition, as EclipseLink is believed to do for a comparison on the target primary key. With referential integrity both forms return the same rows; they would differ only if alert_current held definition_id values with no matching alert_definition row.",
    "Columns whose @Column has no name (enabled, hash, uuid, description, properties) are assumed to have the name of the field; identifiers are case-insensitive under the given collation.",
    "String parameters are sent as Dapper's default nvarchar, which matches the default of the Microsoft JDBC driver (sendStringParametersAsUnicode=true), so comparisons follow the same collation rules as in the source.",
    "No ORDER BY was added where the source has none; the row order of those queries is undefined in both systems. The two queries with ORDER BY keep it.",
    "The two queries that select only alertHistory.alertId return List<dynamic> with one column named alertId per row.",
    "The EclipseLink query-results-cache hints of AlertDefinitionEntity.findByName and the eager loading of associations have no Dapper equivalent and do not change the rows returned; they are dropped.",
    "{{schema}} is written unbracketed in front of every table name and is assumed to be replaced by a regular identifier."
  ]
}
```