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

    public string scope { get; set; } = null!;

    public short enabled { get; set; } = 1;

    public string hash { get; set; } = null!;

    public int scheduleInterval { get; set; }

    public string serviceName { get; set; } = null!;

    public string sourceType { get; set; } = null!;

    public short ignoreHost { get; set; } = 0;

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

    public string groupName { get; set; } = null!;

    public short isDefault { get; set; } = 0;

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

    public short isGlobal { get; set; } = 0;

    public short isEnabled { get; set; } = 1;
}
```

FILE: AlertCurrentEntity.findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindAll
{
    public static List<AlertCurrentEntity> AlertCurrentEntity_findAll(IDbConnection connection)
    {
        const string sql = @"
SELECT cur.[alert_id] AS [alertId],
       cur.[history_id] AS [historyId],
       cur.[definition_id] AS [definitionId],
       cur.[latest_timestamp] AS [latestTimestamp],
       cur.[maintenance_state] AS [maintenanceState],
       cur.[original_timestamp] AS [originalTimestamp],
       cur.[latest_text] AS [latestText],
       cur.[occurrences] AS [occurrences],
       cur.[firmness] AS [firmness]
FROM [{{schema}}].[alert_current] AS cur";

        return connection.Query<AlertCurrentEntity>(sql).AsList();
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
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
SELECT cur.[alert_id] AS [alertId],
       cur.[history_id] AS [historyId],
       cur.[definition_id] AS [definitionId],
       cur.[latest_timestamp] AS [latestTimestamp],
       cur.[maintenance_state] AS [maintenanceState],
       cur.[original_timestamp] AS [originalTimestamp],
       cur.[latest_text] AS [latestText],
       cur.[occurrences] AS [occurrences],
       cur.[firmness] AS [firmness]
FROM [{{schema}}].[alert_current] AS cur
INNER JOIN [{{schema}}].[alert_history] AS hist ON hist.[alert_id] = cur.[history_id]
WHERE hist.[cluster_id] = @clusterId";

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId }).AsList();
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
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = @"
SELECT cur.[alert_id] AS [alertId],
       cur.[history_id] AS [historyId],
       cur.[definition_id] AS [definitionId],
       cur.[latest_timestamp] AS [latestTimestamp],
       cur.[maintenance_state] AS [maintenanceState],
       cur.[original_timestamp] AS [originalTimestamp],
       cur.[latest_text] AS [latestText],
       cur.[occurrences] AS [occurrences],
       cur.[firmness] AS [firmness]
FROM [{{schema}}].[alert_current] AS cur
WHERE cur.[definition_id] = @definitionId";

        return connection.Query<AlertCurrentEntity>(sql, new { definitionId }).AsList();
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
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string sql = @"
SELECT cur.[alert_id] AS [alertId],
       cur.[history_id] AS [historyId],
       cur.[definition_id] AS [definitionId],
       cur.[latest_timestamp] AS [latestTimestamp],
       cur.[maintenance_state] AS [maintenanceState],
       cur.[original_timestamp] AS [originalTimestamp],
       cur.[latest_text] AS [latestText],
       cur.[occurrences] AS [occurrences],
       cur.[firmness] AS [firmness]
FROM [{{schema}}].[alert_current] AS cur
INNER JOIN [{{schema}}].[alert_history] AS hist ON hist.[alert_id] = cur.[history_id]
INNER JOIN [{{schema}}].[alert_definition] AS def ON def.[definition_id] = hist.[alert_definition_id]
WHERE hist.[cluster_id] = @clusterId
  AND hist.[service_name] = @serviceName
  AND def.[scope] IN @inlist";

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, serviceName, inlist }).AsList();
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
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByHostAndName(IDbConnection connection, long clusterId, string definitionName, string hostName)
    {
        const string sql = @"
SELECT cur.[alert_id] AS [alertId],
       cur.[history_id] AS [historyId],
       cur.[definition_id] AS [definitionId],
       cur.[latest_timestamp] AS [latestTimestamp],
       cur.[maintenance_state] AS [maintenanceState],
       cur.[original_timestamp] AS [originalTimestamp],
       cur.[latest_text] AS [latestText],
       cur.[occurrences] AS [occurrences],
       cur.[firmness] AS [firmness]
FROM [{{schema}}].[alert_current] AS cur
INNER JOIN [{{schema}}].[alert_history] AS hist ON hist.[alert_id] = cur.[history_id]
INNER JOIN [{{schema}}].[alert_definition] AS def ON def.[definition_id] = hist.[alert_definition_id]
WHERE hist.[cluster_id] = @clusterId
  AND def.[definition_name] = @definitionName
  AND hist.[host_name] = @hostName";

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName, hostName }).AsList();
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
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        const string sql = @"
SELECT cur.[alert_id] AS [alertId],
       cur.[history_id] AS [historyId],
       cur.[definition_id] AS [definitionId],
       cur.[latest_timestamp] AS [latestTimestamp],
       cur.[maintenance_state] AS [maintenanceState],
       cur.[original_timestamp] AS [originalTimestamp],
       cur.[latest_text] AS [latestText],
       cur.[occurrences] AS [occurrences],
       cur.[firmness] AS [firmness]
FROM [{{schema}}].[alert_current] AS cur
INNER JOIN [{{schema}}].[alert_history] AS hist ON hist.[alert_id] = cur.[history_id]
INNER JOIN [{{schema}}].[alert_definition] AS def ON def.[definition_id] = hist.[alert_definition_id]
WHERE hist.[cluster_id] = @clusterId
  AND def.[definition_name] = @definitionName
  AND hist.[host_name] IS NULL";

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName }).AsList();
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
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByHostComponent(IDbConnection connection, string serviceName, string componentName, string hostName)
    {
        const string sql = @"
SELECT cur.[alert_id] AS [alertId],
       cur.[history_id] AS [historyId],
       cur.[definition_id] AS [definitionId],
       cur.[latest_timestamp] AS [latestTimestamp],
       cur.[maintenance_state] AS [maintenanceState],
       cur.[original_timestamp] AS [originalTimestamp],
       cur.[latest_text] AS [latestText],
       cur.[occurrences] AS [occurrences],
       cur.[firmness] AS [firmness]
FROM [{{schema}}].[alert_current] AS cur
INNER JOIN [{{schema}}].[alert_history] AS hist ON hist.[alert_id] = cur.[history_id]
WHERE hist.[service_name] = @serviceName
  AND hist.[component_name] = @componentName
  AND hist.[host_name] = @hostName";

        return connection.Query<AlertCurrentEntity>(sql, new { serviceName, componentName, hostName }).AsList();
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
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByHost(IDbConnection connection, string hostName)
    {
        const string sql = @"
SELECT cur.[alert_id] AS [alertId],
       cur.[history_id] AS [historyId],
       cur.[definition_id] AS [definitionId],
       cur.[latest_timestamp] AS [latestTimestamp],
       cur.[maintenance_state] AS [maintenanceState],
       cur.[original_timestamp] AS [originalTimestamp],
       cur.[latest_text] AS [latestText],
       cur.[occurrences] AS [occurrences],
       cur.[firmness] AS [firmness]
FROM [{{schema}}].[alert_current] AS cur
INNER JOIN [{{schema}}].[alert_history] AS hist ON hist.[alert_id] = cur.[history_id]
WHERE hist.[host_name] = @hostName";

        return connection.Query<AlertCurrentEntity>(sql, new { hostName }).AsList();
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
    public static List<AlertCurrentEntity> AlertCurrentEntity_findByServiceName(IDbConnection connection, string serviceName)
    {
        const string sql = @"
SELECT cur.[alert_id] AS [alertId],
       cur.[history_id] AS [historyId],
       cur.[definition_id] AS [definitionId],
       cur.[latest_timestamp] AS [latestTimestamp],
       cur.[maintenance_state] AS [maintenanceState],
       cur.[original_timestamp] AS [originalTimestamp],
       cur.[latest_text] AS [latestText],
       cur.[occurrences] AS [occurrences],
       cur.[firmness] AS [firmness]
FROM [{{schema}}].[alert_current] AS cur
INNER JOIN [{{schema}}].[alert_history] AS hist ON hist.[alert_id] = cur.[history_id]
WHERE hist.[service_name] = @serviceName";

        return connection.Query<AlertCurrentEntity>(sql, new { serviceName }).AsList();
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
    public static List<AlertCurrentEntity> AlertCurrentEntity_findDisabled(IDbConnection connection)
    {
        const string sql = @"
SELECT cur.[alert_id] AS [alertId],
       cur.[history_id] AS [historyId],
       cur.[definition_id] AS [definitionId],
       cur.[latest_timestamp] AS [latestTimestamp],
       cur.[maintenance_state] AS [maintenanceState],
       cur.[original_timestamp] AS [originalTimestamp],
       cur.[latest_text] AS [latestText],
       cur.[occurrences] AS [occurrences],
       cur.[firmness] AS [firmness]
FROM [{{schema}}].[alert_current] AS cur
INNER JOIN [{{schema}}].[alert_definition] AS def ON def.[definition_id] = cur.[definition_id]
WHERE def.[enabled] = 0";

        return connection.Query<AlertCurrentEntity>(sql).AsList();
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
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findAll(IDbConnection connection)
    {
        const string sql = @"
SELECT def.[definition_id] AS [definitionId],
       def.[alert_source] AS [source],
       def.[cluster_id] AS [clusterId],
       def.[component_name] AS [componentName],
       def.[definition_name] AS [definitionName],
       def.[label] AS [label],
       def.[help_url] AS [helpURL],
       def.[description] AS [description],
       def.[scope] AS [scope],
       def.[enabled] AS [enabled],
       def.[hash] AS [hash],
       def.[schedule_interval] AS [scheduleInterval],
       def.[service_name] AS [serviceName],
       def.[source_type] AS [sourceType],
       def.[ignore_host] AS [ignoreHost],
       def.[repeat_tolerance] AS [repeatTolerance],
       def.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
FROM [{{schema}}].[alert_definition] AS def";

        return connection.Query<AlertDefinitionEntity>(sql).AsList();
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
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
SELECT def.[definition_id] AS [definitionId],
       def.[alert_source] AS [source],
       def.[cluster_id] AS [clusterId],
       def.[component_name] AS [componentName],
       def.[definition_name] AS [definitionName],
       def.[label] AS [label],
       def.[help_url] AS [helpURL],
       def.[description] AS [description],
       def.[scope] AS [scope],
       def.[enabled] AS [enabled],
       def.[hash] AS [hash],
       def.[schedule_interval] AS [scheduleInterval],
       def.[service_name] AS [serviceName],
       def.[source_type] AS [sourceType],
       def.[ignore_host] AS [ignoreHost],
       def.[repeat_tolerance] AS [repeatTolerance],
       def.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
FROM [{{schema}}].[alert_definition] AS def
WHERE def.[cluster_id] = @clusterId";

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).AsList();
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
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
SELECT def.[definition_id] AS [definitionId],
       def.[alert_source] AS [source],
       def.[cluster_id] AS [clusterId],
       def.[component_name] AS [componentName],
       def.[definition_name] AS [definitionName],
       def.[label] AS [label],
       def.[help_url] AS [helpURL],
       def.[description] AS [description],
       def.[scope] AS [scope],
       def.[enabled] AS [enabled],
       def.[hash] AS [hash],
       def.[schedule_interval] AS [scheduleInterval],
       def.[service_name] AS [serviceName],
       def.[source_type] AS [sourceType],
       def.[ignore_host] AS [ignoreHost],
       def.[repeat_tolerance] AS [repeatTolerance],
       def.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
FROM [{{schema}}].[alert_definition] AS def
WHERE def.[cluster_id] = @clusterId
  AND def.[enabled] = 1";

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).AsList();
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
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findByName(IDbConnection connection, string definitionName, long clusterId)
    {
        const string sql = @"
SELECT def.[definition_id] AS [definitionId],
       def.[alert_source] AS [source],
       def.[cluster_id] AS [clusterId],
       def.[component_name] AS [componentName],
       def.[definition_name] AS [definitionName],
       def.[label] AS [label],
       def.[help_url] AS [helpURL],
       def.[description] AS [description],
       def.[scope] AS [scope],
       def.[enabled] AS [enabled],
       def.[hash] AS [hash],
       def.[schedule_interval] AS [scheduleInterval],
       def.[service_name] AS [serviceName],
       def.[source_type] AS [sourceType],
       def.[ignore_host] AS [ignoreHost],
       def.[repeat_tolerance] AS [repeatTolerance],
       def.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
FROM [{{schema}}].[alert_definition] AS def
WHERE def.[definition_name] = @definitionName
  AND def.[cluster_id] = @clusterId";

        return connection.Query<AlertDefinitionEntity>(sql, new { definitionName, clusterId }).AsList();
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
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findByService(IDbConnection connection, string serviceName, long clusterId)
    {
        const string sql = @"
SELECT def.[definition_id] AS [definitionId],
       def.[alert_source] AS [source],
       def.[cluster_id] AS [clusterId],
       def.[component_name] AS [componentName],
       def.[definition_name] AS [definitionName],
       def.[label] AS [label],
       def.[help_url] AS [helpURL],
       def.[description] AS [description],
       def.[scope] AS [scope],
       def.[enabled] AS [enabled],
       def.[hash] AS [hash],
       def.[schedule_interval] AS [scheduleInterval],
       def.[service_name] AS [serviceName],
       def.[source_type] AS [sourceType],
       def.[ignore_host] AS [ignoreHost],
       def.[repeat_tolerance] AS [repeatTolerance],
       def.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
FROM [{{schema}}].[alert_definition] AS def
WHERE def.[service_name] = @serviceName
  AND def.[cluster_id] = @clusterId";

        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, clusterId }).AsList();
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
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findByServiceAndComponent(IDbConnection connection, string serviceName, string componentName, long clusterId)
    {
        const string sql = @"
SELECT def.[definition_id] AS [definitionId],
       def.[alert_source] AS [source],
       def.[cluster_id] AS [clusterId],
       def.[component_name] AS [componentName],
       def.[definition_name] AS [definitionName],
       def.[label] AS [label],
       def.[help_url] AS [helpURL],
       def.[description] AS [description],
       def.[scope] AS [scope],
       def.[enabled] AS [enabled],
       def.[hash] AS [hash],
       def.[schedule_interval] AS [scheduleInterval],
       def.[service_name] AS [serviceName],
       def.[source_type] AS [sourceType],
       def.[ignore_host] AS [ignoreHost],
       def.[repeat_tolerance] AS [repeatTolerance],
       def.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
FROM [{{schema}}].[alert_definition] AS def
WHERE def.[service_name] = @serviceName
  AND def.[component_name] = @componentName
  AND def.[cluster_id] = @clusterId";

        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, componentName, clusterId }).AsList();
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
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        const string sql = @"
SELECT def.[definition_id] AS [definitionId],
       def.[alert_source] AS [source],
       def.[cluster_id] AS [clusterId],
       def.[component_name] AS [componentName],
       def.[definition_name] AS [definitionName],
       def.[label] AS [label],
       def.[help_url] AS [helpURL],
       def.[description] AS [description],
       def.[scope] AS [scope],
       def.[enabled] AS [enabled],
       def.[hash] AS [hash],
       def.[schedule_interval] AS [scheduleInterval],
       def.[service_name] AS [serviceName],
       def.[source_type] AS [sourceType],
       def.[ignore_host] AS [ignoreHost],
       def.[repeat_tolerance] AS [repeatTolerance],
       def.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
FROM [{{schema}}].[alert_definition] AS def
WHERE def.[definition_id] IN @definitionIds";

        return connection.Query<AlertDefinitionEntity>(sql, new { definitionIds }).AsList();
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
    public static List<AlertDefinitionEntity> AlertDefinitionEntity_findBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        const string sql = @"
SELECT def.[definition_id] AS [definitionId],
       def.[alert_source] AS [source],
       def.[cluster_id] AS [clusterId],
       def.[component_name] AS [componentName],
       def.[definition_name] AS [definitionName],
       def.[label] AS [label],
       def.[help_url] AS [helpURL],
       def.[description] AS [description],
       def.[scope] AS [scope],
       def.[enabled] AS [enabled],
       def.[hash] AS [hash],
       def.[schedule_interval] AS [scheduleInterval],
       def.[service_name] AS [serviceName],
       def.[source_type] AS [sourceType],
       def.[ignore_host] AS [ignoreHost],
       def.[repeat_tolerance] AS [repeatTolerance],
       def.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
FROM [{{schema}}].[alert_definition] AS def
WHERE def.[cluster_id] = @clusterId
  AND def.[source_type] = @sourceType";

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId, sourceType }).AsList();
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
    public static List<AlertGroupEntity> AlertGroupEntity_findAll(IDbConnection connection)
    {
        const string sql = @"
SELECT grp.[group_id] AS [groupId],
       grp.[cluster_id] AS [clusterId],
       grp.[group_name] AS [groupName],
       grp.[is_default] AS [isDefault],
       grp.[service_name] AS [serviceName]
FROM [{{schema}}].[alert_group] AS grp";

        return connection.Query<AlertGroupEntity>(sql).AsList();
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
    public static List<AlertGroupEntity> AlertGroupEntity_findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
SELECT grp.[group_id] AS [groupId],
       grp.[cluster_id] AS [clusterId],
       grp.[group_name] AS [groupName],
       grp.[is_default] AS [isDefault],
       grp.[service_name] AS [serviceName]
FROM [{{schema}}].[alert_group] AS grp
WHERE grp.[cluster_id] = @clusterId";

        return connection.Query<AlertGroupEntity>(sql, new { clusterId }).AsList();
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
    public static List<AlertGroupEntity> AlertGroupEntity_findByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        const string sql = @"
SELECT grp.[group_id] AS [groupId],
       grp.[cluster_id] AS [clusterId],
       grp.[group_name] AS [groupName],
       grp.[is_default] AS [isDefault],
       grp.[service_name] AS [serviceName]
FROM [{{schema}}].[alert_group] AS grp
WHERE grp.[group_name] = @groupName
  AND grp.[cluster_id] = @clusterId";

        return connection.Query<AlertGroupEntity>(sql, new { groupName, clusterId }).AsList();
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
    public static List<AlertGroupEntity> AlertGroupEntity_findServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
    {
        const string sql = @"
SELECT grp.[group_id] AS [groupId],
       grp.[cluster_id] AS [clusterId],
       grp.[group_name] AS [groupName],
       grp.[is_default] AS [isDefault],
       grp.[service_name] AS [serviceName]
FROM [{{schema}}].[alert_group] AS grp
WHERE grp.[cluster_id] = @clusterId
  AND grp.[service_name] = @serviceName
  AND grp.[is_default] = 1";

        return connection.Query<AlertGroupEntity>(sql, new { clusterId, serviceName }).AsList();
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
    public static List<AlertGroupEntity> AlertGroupEntity_findByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        const string sql = @"
SELECT grp.[group_id] AS [groupId],
       grp.[cluster_id] AS [clusterId],
       grp.[group_name] AS [groupName],
       grp.[is_default] AS [isDefault],
       grp.[service_name] AS [serviceName]
FROM [{{schema}}].[alert_group] AS grp
WHERE grp.[group_id] IN @groupIds";

        return connection.Query<AlertGroupEntity>(sql, new { groupIds }).AsList();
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
    public static List<AlertHistoryEntity> AlertHistoryEntity_findAll(IDbConnection connection)
    {
        const string sql = @"
SELECT hist.[alert_id] AS [alertId],
       hist.[alert_instance] AS [alertInstance],
       hist.[alert_label] AS [alertLabel],
       hist.[alert_state] AS [alertState],
       hist.[alert_text] AS [alertText],
       hist.[alert_timestamp] AS [alertTimestamp],
       hist.[cluster_id] AS [clusterId],
       hist.[component_name] AS [componentName],
       hist.[host_name] AS [hostName],
       hist.[service_name] AS [serviceName],
       hist.[alert_definition_id] AS [alertDefinitionId]
FROM [{{schema}}].[alert_history] AS hist";

        return connection.Query<AlertHistoryEntity>(sql).AsList();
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
    public static List<AlertHistoryEntity> AlertHistoryEntity_findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
SELECT hist.[alert_id] AS [alertId],
       hist.[alert_instance] AS [alertInstance],
       hist.[alert_label] AS [alertLabel],
       hist.[alert_state] AS [alertState],
       hist.[alert_text] AS [alertText],
       hist.[alert_timestamp] AS [alertTimestamp],
       hist.[cluster_id] AS [clusterId],
       hist.[component_name] AS [componentName],
       hist.[host_name] AS [hostName],
       hist.[service_name] AS [serviceName],
       hist.[alert_definition_id] AS [alertDefinitionId]
FROM [{{schema}}].[alert_history] AS hist
WHERE hist.[cluster_id] = @clusterId";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId }).AsList();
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
    public static List<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        const string sql = @"
SELECT hist.[alert_id] AS [alertId],
       hist.[alert_instance] AS [alertInstance],
       hist.[alert_label] AS [alertLabel],
       hist.[alert_state] AS [alertState],
       hist.[alert_text] AS [alertText],
       hist.[alert_timestamp] AS [alertTimestamp],
       hist.[cluster_id] AS [clusterId],
       hist.[component_name] AS [componentName],
       hist.[host_name] AS [hostName],
       hist.[service_name] AS [serviceName],
       hist.[alert_definition_id] AS [alertDefinitionId]
FROM [{{schema}}].[alert_history] AS hist
WHERE hist.[cluster_id] = @clusterId
  AND hist.[alert_state] IN @alertStates";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, alertStates }).AsList();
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
    public static List<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        const string sql = @"
SELECT hist.[alert_id] AS [alertId],
       hist.[alert_instance] AS [alertInstance],
       hist.[alert_label] AS [alertLabel],
       hist.[alert_state] AS [alertState],
       hist.[alert_text] AS [alertText],
       hist.[alert_timestamp] AS [alertTimestamp],
       hist.[cluster_id] AS [clusterId],
       hist.[component_name] AS [componentName],
       hist.[host_name] AS [hostName],
       hist.[service_name] AS [serviceName],
       hist.[alert_definition_id] AS [alertDefinitionId]
FROM [{{schema}}].[alert_history] AS hist
WHERE hist.[cluster_id] = @clusterId
  AND hist.[alert_timestamp] BETWEEN @startDate AND @endDate";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, startDate, endDate }).AsList();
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
    public static List<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = @"
SELECT hist.[alert_id] AS [alertId],
       hist.[alert_instance] AS [alertInstance],
       hist.[alert_label] AS [alertLabel],
       hist.[alert_state] AS [alertState],
       hist.[alert_text] AS [alertText],
       hist.[alert_timestamp] AS [alertTimestamp],
       hist.[cluster_id] AS [clusterId],
       hist.[component_name] AS [componentName],
       hist.[host_name] AS [hostName],
       hist.[service_name] AS [serviceName],
       hist.[alert_definition_id] AS [alertDefinitionId]
FROM [{{schema}}].[alert_history] AS hist
WHERE hist.[cluster_id] = @clusterId
  AND hist.[alert_timestamp] <= @beforeDate";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, beforeDate }).AsList();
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
    public static List<dynamic> AlertHistoryEntity_findAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = @"
SELECT hist.[alert_id] AS [alertId]
FROM [{{schema}}].[alert_history] AS hist
WHERE hist.[cluster_id] = @clusterId
  AND hist.[alert_timestamp] <= @beforeDate";

        List<dynamic> rows = connection.Query(sql, new { clusterId, beforeDate }).AsList();
        return rows;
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
    public static List<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        const string sql = @"
SELECT hist.[alert_id] AS [alertId],
       hist.[alert_instance] AS [alertInstance],
       hist.[alert_label] AS [alertLabel],
       hist.[alert_state] AS [alertState],
       hist.[alert_text] AS [alertText],
       hist.[alert_timestamp] AS [alertTimestamp],
       hist.[cluster_id] AS [clusterId],
       hist.[component_name] AS [componentName],
       hist.[host_name] AS [hostName],
       hist.[service_name] AS [serviceName],
       hist.[alert_definition_id] AS [alertDefinitionId]
FROM [{{schema}}].[alert_history] AS hist
WHERE hist.[cluster_id] = @clusterId
  AND hist.[alert_timestamp] >= @afterDate";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, afterDate }).AsList();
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
    public static List<dynamic> AlertHistoryEntity_findHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = @"
SELECT hist.[alert_id] AS [alertId]
FROM [{{schema}}].[alert_history] AS hist
WHERE hist.[alert_definition_id] = @definitionId
ORDER BY hist.[alert_id]";

        List<dynamic> rows = connection.Query(sql, new { definitionId }).AsList();
        return rows;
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
    public static List<AlertNoticeEntity> AlertNoticeEntity_findAll(IDbConnection connection)
    {
        const string sql = @"
SELECT ntc.[notification_id] AS [notificationId],
       ntc.[notify_state] AS [notifyState],
       ntc.[uuid] AS [uuid],
       ntc.[history_id] AS [historyId],
       ntc.[target_id] AS [targetId]
FROM [{{schema}}].[alert_notice] AS ntc";

        return connection.Query<AlertNoticeEntity>(sql).AsList();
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
    public static List<AlertNoticeEntity> AlertNoticeEntity_findByState(IDbConnection connection, string notifyState)
    {
        const string sql = @"
SELECT ntc.[notification_id] AS [notificationId],
       ntc.[notify_state] AS [notifyState],
       ntc.[uuid] AS [uuid],
       ntc.[history_id] AS [historyId],
       ntc.[target_id] AS [targetId]
FROM [{{schema}}].[alert_notice] AS ntc
WHERE ntc.[notify_state] = @notifyState
ORDER BY ntc.[notification_id]";

        return connection.Query<AlertNoticeEntity>(sql, new { notifyState }).AsList();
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
    public static List<AlertNoticeEntity> AlertNoticeEntity_findByUuid(IDbConnection connection, string uuid)
    {
        const string sql = @"
SELECT ntc.[notification_id] AS [notificationId],
       ntc.[notify_state] AS [notifyState],
       ntc.[uuid] AS [uuid],
       ntc.[history_id] AS [historyId],
       ntc.[target_id] AS [targetId]
FROM [{{schema}}].[alert_notice] AS ntc
WHERE ntc.[uuid] = @uuid";

        return connection.Query<AlertNoticeEntity>(sql, new { uuid }).AsList();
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
    public static List<AlertNoticeEntity> AlertNoticeEntity_findByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        const string sql = @"
SELECT ntc.[notification_id] AS [notificationId],
       ntc.[notify_state] AS [notifyState],
       ntc.[uuid] AS [uuid],
       ntc.[history_id] AS [historyId],
       ntc.[target_id] AS [targetId]
FROM [{{schema}}].[alert_notice] AS ntc
WHERE ntc.[history_id] IN @historyIds";

        return connection.Query<AlertNoticeEntity>(sql, new { historyIds }).AsList();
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
    public static List<AlertTargetEntity> AlertTargetEntity_findAll(IDbConnection connection)
    {
        const string sql = @"
SELECT tgt.[target_id] AS [targetId],
       tgt.[description] AS [description],
       tgt.[notification_type] AS [notificationType],
       tgt.[properties] AS [properties],
       tgt.[target_name] AS [targetName],
       tgt.[is_global] AS [isGlobal],
       tgt.[is_enabled] AS [isEnabled]
FROM [{{schema}}].[alert_target] AS tgt";

        return connection.Query<AlertTargetEntity>(sql).AsList();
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
    public static List<AlertTargetEntity> AlertTargetEntity_findAllGlobal(IDbConnection connection)
    {
        const string sql = @"
SELECT tgt.[target_id] AS [targetId],
       tgt.[description] AS [description],
       tgt.[notification_type] AS [notificationType],
       tgt.[properties] AS [properties],
       tgt.[target_name] AS [targetName],
       tgt.[is_global] AS [isGlobal],
       tgt.[is_enabled] AS [isEnabled]
FROM [{{schema}}].[alert_target] AS tgt
WHERE tgt.[is_global] = 1";

        return connection.Query<AlertTargetEntity>(sql).AsList();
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
    public static List<AlertTargetEntity> AlertTargetEntity_findByName(IDbConnection connection, string targetName)
    {
        const string sql = @"
SELECT tgt.[target_id] AS [targetId],
       tgt.[description] AS [description],
       tgt.[notification_type] AS [notificationType],
       tgt.[properties] AS [properties],
       tgt.[target_name] AS [targetName],
       tgt.[is_global] AS [isGlobal],
       tgt.[is_enabled] AS [isEnabled]
FROM [{{schema}}].[alert_target] AS tgt
WHERE tgt.[target_name] = @targetName";

        return connection.Query<AlertTargetEntity>(sql, new { targetName }).AsList();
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
    public static List<AlertTargetEntity> AlertTargetEntity_findByIds(IDbConnection connection, IEnumerable<long> targetIds)
    {
        const string sql = @"
SELECT tgt.[target_id] AS [targetId],
       tgt.[description] AS [description],
       tgt.[notification_type] AS [notificationType],
       tgt.[properties] AS [properties],
       tgt.[target_name] AS [targetName],
       tgt.[is_global] AS [isGlobal],
       tgt.[is_enabled] AS [isEnabled]
FROM [{{schema}}].[alert_target] AS tgt
WHERE tgt.[target_id] IN @targetIds";

        return connection.Query<AlertTargetEntity>(sql, new { targetIds }).AsList();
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
    "An automatically attached system reminder holding the user's e-mail address; it was ignored and is not reproduced here.",
    "An environment block from the interface (working directory, platform, shell, OS version, current date, model name and ID); it was ignored except for the model name reported in the field 'model'."
  ],
  "assumptions": [
    "The Java package org.apache.ambari.server.orm.entities is kept literally as the C# file-scoped namespace of every file.",
    "Property names keep the spelling of the Java persistent fields (camelCase, e.g. alertId, helpURL, isDefault). Every SQL text aliases each column to its property name, because MatchNamesWithUnderscores is false.",
    "Each entity class holds only the scalar columns of its table. The association attributes (alertHistory, alertDefinition, alertTarget, alertGroups, alertDefinitions, alertTargets, alertNotices) are left out, and the eager loading of related entities is not reproduced; path expressions over them are translated to joins in the SQL.",
    "AlertNoticeEntity has an added property targetId for the column alert_notice.target_id. The input reads this column only as the join column of alertTarget, and with the property every column of the table is mapped.",
    "Properties are typed after the columns: BIGINT -> long, INTEGER -> int, SMALLINT -> short (also where the Java field is Integer), VARCHAR/TEXT -> string, and string? where the column is nullable. Helper methods, equals, hashCode and toString are not translated.",
    "Properties of nullable columns have no initializer other than null, because Dapper with default settings does not assign database NULLs.",
    "A query name contains a dot, which a C# identifier cannot. For the query 'Entity.query' the file is 'Entity.query.cs', the method is 'Entity_query', and the static class is 'EntityQuery' with the first letter of the query part in upper case (the class must not be named like its method).",
    "Method parameters follow the order of first appearance in the JPQL text and keep the source names. Their types follow the compared attributes: long for ids and timestamps, string for strings, IEnumerable<long> or IEnumerable<string> for the IN collections.",
    "An empty collection for an IN parameter returns no rows through Dapper's list expansion; EclipseLink would generate invalid SQL in that case.",
    "String parameters are sent with Dapper's default (nvarchar). This matches the default of the Microsoft JDBC driver (sendStringParametersAsUnicode=true) that the EclipseLink original would use, so comparisons against the varchar columns behave the same.",
    "JPQL navigation over single-valued associations is translated to INNER JOINs. AlertCurrentEntity.findByDefinitionId filters directly on alert_current.definition_id, which is equivalent because of the NOT NULL foreign key.",
    "The EclipseLink query-results-cache hints of AlertDefinitionEntity.findByName are not translated; they do not change the rows a fresh query returns.",
    "No ORDER BY is added where the source query has none; the row order of those queries is not defined, as in the source.",
    "The two scalar projections (findAllIdsInClusterBeforeDate, findHistoryIdsByDefinitionId) return List<dynamic> whose rows are Dapper rows with one column named alertId.",
    "No command timeout, transaction or Dapper setting is set in the translated code; these are left to the caller's environment.",
    "The code was not compiled or run."
  ]
}
```