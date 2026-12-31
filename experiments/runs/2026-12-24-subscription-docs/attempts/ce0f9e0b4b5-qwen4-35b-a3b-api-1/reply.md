FILE: AlertCurrentEntity.cs | CSharpEntity

```csharp
namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// The most recently received alert data for a given instance. There is always a
/// matching alert_history row (history_id) and alert_definition row (definition_id).
/// Mapped to {{schema}}.alert_current.
/// </summary>
public class AlertCurrentEntity
{
    /// <summary>alert_current.alert_id</summary>
    public long AlertId { get; set; }

    /// <summary>alert_current.history_id</summary>
    public long HistoryId { get; set; }

    /// <summary>alert_current.definition_id</summary>
    public long DefinitionId { get; set; }

    /// <summary>alert_current.latest_timestamp</summary>
    public long LatestTimestamp { get; set; }

    /// <summary>alert_current.maintenance_state</summary>
    public string MaintenanceState { get; set; } = "OFF";

    /// <summary>alert_current.original_timestamp</summary>
    public long OriginalTimestamp { get; set; }

    /// <summary>alert_current.latest_text</summary>
    public string? LatestText { get; set; }

    /// <summary>alert_current.occurrences</summary>
    public long Occurrences { get; set; } = 1L;

    /// <summary>alert_current.firmness</summary>
    public string Firmness { get; set; } = "HARD";
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity

```csharp
namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// An alert that needs to run in the system; every alert received from an agent is an
/// instance of this template. Mapped to {{schema}}.alert_definition.
/// </summary>
public class AlertDefinitionEntity
{
    /// <summary>alert_definition.definition_id</summary>
    public long DefinitionId { get; set; }

    /// <summary>alert_definition.alert_source (the Java field "source")</summary>
    public string Source { get; set; } = null!;

    /// <summary>alert_definition.cluster_id</summary>
    public long ClusterId { get; set; }

    /// <summary>alert_definition.component_name</summary>
    public string? ComponentName { get; set; }

    /// <summary>alert_definition.definition_name</summary>
    public string DefinitionName { get; set; } = null!;

    /// <summary>alert_definition.label</summary>
    public string? Label { get; set; }

    /// <summary>alert_definition.help_url (the Java field "helpURL")</summary>
    public string? HelpURL { get; set; }

    /// <summary>alert_definition.description</summary>
    public string? Description { get; set; }

    /// <summary>alert_definition.scope</summary>
    public string? Scope { get; set; }

    /// <summary>alert_definition.enabled</summary>
    public int Enabled { get; set; } = 1;

    /// <summary>alert_definition.hash</summary>
    public string Hash { get; set; } = null!;

    /// <summary>alert_definition.schedule_interval</summary>
    public int ScheduleInterval { get; set; }

    /// <summary>alert_definition.service_name</summary>
    public string ServiceName { get; set; } = null!;

    /// <summary>alert_definition.source_type</summary>
    public string SourceType { get; set; } = null!;

    /// <summary>alert_definition.ignore_host</summary>
    public int IgnoreHost { get; set; }

    /// <summary>alert_definition.repeat_tolerance</summary>
    public int RepeatTolerance { get; set; } = 1;

    /// <summary>alert_definition.repeat_tolerance_enabled</summary>
    public short RepeatToleranceEnabled { get; set; }
}
```

FILE: AlertGroupEntity.cs | CSharpEntity

```csharp
namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// The logical grouping of alert definitions used to define what an alert target is
/// notified on. Mapped to {{schema}}.alert_group.
/// </summary>
public class AlertGroupEntity
{
    /// <summary>alert_group.group_id</summary>
    public long GroupId { get; set; }

    /// <summary>alert_group.cluster_id</summary>
    public long ClusterId { get; set; }

    /// <summary>alert_group.group_name</summary>
    public string GroupName { get; set; } = null!;

    /// <summary>alert_group.is_default</summary>
    public int IsDefault { get; set; }

    /// <summary>alert_group.service_name</summary>
    public string? ServiceName { get; set; }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity

```csharp
namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// An alert state change that was received; only stored when the state changes.
/// Mapped to {{schema}}.alert_history.
/// </summary>
public class AlertHistoryEntity
{
    /// <summary>alert_history.alert_id</summary>
    public long AlertId { get; set; }

    /// <summary>alert_history.alert_instance</summary>
    public string? AlertInstance { get; set; }

    /// <summary>alert_history.alert_label</summary>
    public string? AlertLabel { get; set; }

    /// <summary>alert_history.alert_state</summary>
    public string AlertState { get; set; } = null!;

    /// <summary>alert_history.alert_text</summary>
    public string? AlertText { get; set; }

    /// <summary>alert_history.alert_timestamp</summary>
    public long AlertTimestamp { get; set; }

    /// <summary>alert_history.cluster_id</summary>
    public long ClusterId { get; set; }

    /// <summary>alert_history.component_name</summary>
    public string? ComponentName { get; set; }

    /// <summary>alert_history.host_name</summary>
    public string? HostName { get; set; }

    /// <summary>alert_history.service_name</summary>
    public string ServiceName { get; set; } = null!;

    /// <summary>alert_history.alert_definition_id (the join column of the association "alertDefinition")</summary>
    public long AlertDefinitionId { get; set; }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity

```csharp
namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// The need to dispatch a notification to an alert target. Mapped to {{schema}}.alert_notice.
/// </summary>
public class AlertNoticeEntity
{
    /// <summary>alert_notice.notification_id</summary>
    public long NotificationId { get; set; }

    /// <summary>alert_notice.notify_state</summary>
    public string NotifyState { get; set; } = null!;

    /// <summary>alert_notice.uuid</summary>
    public string Uuid { get; set; } = null!;

    /// <summary>alert_notice.history_id (the join column of the association "alertHistory")</summary>
    public long HistoryId { get; set; }

    /// <summary>alert_notice.target_id (the join column of the association "alertTarget")</summary>
    public long TargetId { get; set; }
}
```

FILE: AlertTargetEntity.cs | CSharpEntity

```csharp
namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// The audience that receives dispatches when an alert is triggered.
/// Mapped to {{schema}}.alert_target.
/// </summary>
public class AlertTargetEntity
{
    /// <summary>alert_target.target_id</summary>
    public long TargetId { get; set; }

    /// <summary>alert_target.description</summary>
    public string? Description { get; set; }

    /// <summary>alert_target.notification_type</summary>
    public string NotificationType { get; set; } = null!;

    /// <summary>alert_target.properties</summary>
    public string? Properties { get; set; }

    /// <summary>alert_target.target_name</summary>
    public string TargetName { get; set; } = null!;

    /// <summary>alert_target.is_global</summary>
    public short IsGlobal { get; set; }

    /// <summary>alert_target.is_enabled</summary>
    public short IsEnabled { get; set; } = 1;
}
```

FILE: AlertCurrentEntityFindAll.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertCurrentEntity.findAll":
/// SELECT alert FROM AlertCurrentEntity alert
/// </summary>
public static class AlertCurrentEntityFindAllQuery
{
    private const string Sql = @"
SELECT ac.alert_id AS AlertId,
       ac.history_id AS HistoryId,
       ac.definition_id AS DefinitionId,
       ac.maintenance_state AS MaintenanceState,
       ac.original_timestamp AS OriginalTimestamp,
       ac.latest_timestamp AS LatestTimestamp,
       ac.latest_text AS LatestText,
       ac.occurrences AS Occurrences,
       ac.firmness AS Firmness
  FROM {{schema}}.alert_current ac";

    public static List<AlertCurrentEntity> FindAll(IDbConnection connection)
    {
        return connection.Query<AlertCurrentEntity>(Sql).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByCluster.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertCurrentEntity.findByCluster":
/// SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId
/// </summary>
public static class AlertCurrentEntityFindByClusterQuery
{
    private const string Sql = @"
SELECT ac.alert_id AS AlertId,
       ac.history_id AS HistoryId,
       ac.definition_id AS DefinitionId,
       ac.maintenance_state AS MaintenanceState,
       ac.original_timestamp AS OriginalTimestamp,
       ac.latest_timestamp AS LatestTimestamp,
       ac.latest_text AS LatestText,
       ac.occurrences AS Occurrences,
       ac.firmness AS Firmness
  FROM {{schema}}.alert_current ac
 INNER JOIN {{schema}}.alert_history ah
    ON ah.alert_id = ac.history_id
 WHERE ah.cluster_id = @clusterId";

    public static List<AlertCurrentEntity> FindByCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { clusterId = clusterId }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByDefinitionId.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertCurrentEntity.findByDefinitionId":
/// SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId
/// </summary>
public static class AlertCurrentEntityFindByDefinitionIdQuery
{
    private const string Sql = @"
SELECT ac.alert_id AS AlertId,
       ac.history_id AS HistoryId,
       ac.definition_id AS DefinitionId,
       ac.maintenance_state AS MaintenanceState,
       ac.original_timestamp AS OriginalTimestamp,
       ac.latest_timestamp AS LatestTimestamp,
       ac.latest_text AS LatestText,
       ac.occurrences AS Occurrences,
       ac.firmness AS Firmness
  FROM {{schema}}.alert_current ac
 WHERE ac.definition_id = @definitionId";

    public static List<AlertCurrentEntity> FindByDefinitionId(IDbConnection connection, long definitionId)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { definitionId = definitionId }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByService.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertCurrentEntity.findByService":
/// SELECT alert FROM AlertCurrentEntity alert
///  WHERE alert.alertHistory.clusterId = :clusterId
///    AND alert.alertHistory.serviceName = :serviceName
///    AND alert.alertHistory.alertDefinition.scope IN :inlist
/// </summary>
public static class AlertCurrentEntityFindByServiceQuery
{
    private const string Sql = @"
SELECT ac.alert_id AS AlertId,
       ac.history_id AS HistoryId,
       ac.definition_id AS DefinitionId,
       ac.maintenance_state AS MaintenanceState,
       ac.original_timestamp AS OriginalTimestamp,
       ac.latest_timestamp AS LatestTimestamp,
       ac.latest_text AS LatestText,
       ac.occurrences AS Occurrences,
       ac.firmness AS Firmness
  FROM {{schema}}.alert_current ac
 INNER JOIN {{schema}}.alert_history ah
    ON ah.alert_id = ac.history_id
 INNER JOIN {{schema}}.alert_definition ad
    ON ad.definition_id = ac.definition_id
 WHERE ah.cluster_id = @clusterId
   AND ah.service_name = @serviceName
   AND ad.scope IN @inlist";

    public static List<AlertCurrentEntity> FindByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { clusterId = clusterId, serviceName = serviceName, inlist = inlist }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHostAndName.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertCurrentEntity.findByHostAndName":
/// SELECT alert FROM AlertCurrentEntity alert
///  WHERE alert.alertHistory.clusterId = :clusterId
///    AND alert.alertHistory.alertDefinition.definitionName = :definitionName
///    AND alert.alertHistory.hostName = :hostName
/// </summary>
public static class AlertCurrentEntityFindByHostAndNameQuery
{
    private const string Sql = @"
SELECT ac.alert_id AS AlertId,
       ac.history_id AS HistoryId,
       ac.definition_id AS DefinitionId,
       ac.maintenance_state AS MaintenanceState,
       ac.original_timestamp AS OriginalTimestamp,
       ac.latest_timestamp AS LatestTimestamp,
       ac.latest_text AS LatestText,
       ac.occurrences AS Occurrences,
       ac.firmness AS Firmness
  FROM {{schema}}.alert_current ac
 INNER JOIN {{schema}}.alert_history ah
    ON ah.alert_id = ac.history_id
 INNER JOIN {{schema}}.alert_definition ad
    ON ad.definition_id = ac.definition_id
 WHERE ah.cluster_id = @clusterId
   AND ad.definition_name = @definitionName
   AND ah.host_name = @hostName";

    public static List<AlertCurrentEntity> FindByHostAndName(IDbConnection connection, long clusterId, string definitionName, string hostName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { clusterId = clusterId, definitionName = definitionName, hostName = hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByNameAndNoHost.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertCurrentEntity.findByNameAndNoHost":
/// SELECT alert FROM AlertCurrentEntity alert
///  WHERE alert.alertHistory.clusterId = :clusterId
///    AND alert.alertHistory.alertDefinition.definitionName = :definitionName
///    AND alert.alertHistory.hostName IS NULL
/// </summary>
public static class AlertCurrentEntityFindByNameAndNoHostQuery
{
    private const string Sql = @"
SELECT ac.alert_id AS AlertId,
       ac.history_id AS HistoryId,
       ac.definition_id AS DefinitionId,
       ac.maintenance_state AS MaintenanceState,
       ac.original_timestamp AS OriginalTimestamp,
       ac.latest_timestamp AS LatestTimestamp,
       ac.latest_text AS LatestText,
       ac.occurrences AS Occurrences,
       ac.firmness AS Firmness
  FROM {{schema}}.alert_current ac
 INNER JOIN {{schema}}.alert_history ah
    ON ah.alert_id = ac.history_id
 INNER JOIN {{schema}}.alert_definition ad
    ON ad.definition_id = ac.definition_id
 WHERE ah.cluster_id = @clusterId
   AND ad.definition_name = @definitionName
   AND ah.host_name IS NULL";

    public static List<AlertCurrentEntity> FindByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { clusterId = clusterId, definitionName = definitionName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHostComponent.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertCurrentEntity.findByHostComponent":
/// SELECT alert FROM AlertCurrentEntity alert
///  WHERE alert.alertHistory.serviceName = :serviceName
///    AND alert.alertHistory.componentName = :componentName
///    AND alert.alertHistory.hostName = :hostName
/// </summary>
public static class AlertCurrentEntityFindByHostComponentQuery
{
    private const string Sql = @"
SELECT ac.alert_id AS AlertId,
       ac.history_id AS HistoryId,
       ac.definition_id AS DefinitionId,
       ac.maintenance_state AS MaintenanceState,
       ac.original_timestamp AS OriginalTimestamp,
       ac.latest_timestamp AS LatestTimestamp,
       ac.latest_text AS LatestText,
       ac.occurrences AS Occurrences,
       ac.firmness AS Firmness
  FROM {{schema}}.alert_current ac
 INNER JOIN {{schema}}.alert_history ah
    ON ah.alert_id = ac.history_id
 WHERE ah.service_name = @serviceName
   AND ah.component_name = @componentName
   AND ah.host_name = @hostName";

    public static List<AlertCurrentEntity> FindByHostComponent(IDbConnection connection, string serviceName, string componentName, string hostName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { serviceName = serviceName, componentName = componentName, hostName = hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHost.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertCurrentEntity.findByHost":
/// SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName
/// </summary>
public static class AlertCurrentEntityFindByHostQuery
{
    private const string Sql = @"
SELECT ac.alert_id AS AlertId,
       ac.history_id AS HistoryId,
       ac.definition_id AS DefinitionId,
       ac.maintenance_state AS MaintenanceState,
       ac.original_timestamp AS OriginalTimestamp,
       ac.latest_timestamp AS LatestTimestamp,
       ac.latest_text AS LatestText,
       ac.occurrences AS Occurrences,
       ac.firmness AS Firmness
  FROM {{schema}}.alert_current ac
 INNER JOIN {{schema}}.alert_history ah
    ON ah.alert_id = ac.history_id
 WHERE ah.host_name = @hostName";

    public static List<AlertCurrentEntity> FindByHost(IDbConnection connection, string hostName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { hostName = hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByServiceName.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertCurrentEntity.findByServiceName":
/// SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName
/// </summary>
public static class AlertCurrentEntityFindByServiceNameQuery
{
    private const string Sql = @"
SELECT ac.alert_id AS AlertId,
       ac.history_id AS HistoryId,
       ac.definition_id AS DefinitionId,
       ac.maintenance_state AS MaintenanceState,
       ac.original_timestamp AS OriginalTimestamp,
       ac.latest_timestamp AS LatestTimestamp,
       ac.latest_text AS LatestText,
       ac.occurrences AS Occurrences,
       ac.firmness AS Firmness
  FROM {{schema}}.alert_current ac
 INNER JOIN {{schema}}.alert_history ah
    ON ah.alert_id = ac.history_id
 WHERE ah.service_name = @serviceName";

    public static List<AlertCurrentEntity> FindByServiceName(IDbConnection connection, string serviceName)
    {
        return connection.Query<AlertCurrentEntity>(Sql, new { serviceName = serviceName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindDisabled.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertCurrentEntity.findDisabled":
/// SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0
/// </summary>
public static class AlertCurrentEntityFindDisabledQuery
{
    private const string Sql = @"
SELECT ac.alert_id AS AlertId,
       ac.history_id AS HistoryId,
       ac.definition_id AS DefinitionId,
       ac.maintenance_state AS MaintenanceState,
       ac.original_timestamp AS OriginalTimestamp,
       ac.latest_timestamp AS LatestTimestamp,
       ac.latest_text AS LatestText,
       ac.occurrences AS Occurrences,
       ac.firmness AS Firmness
  FROM {{schema}}.alert_current ac
 INNER JOIN {{schema}}.alert_definition ad
    ON ad.definition_id = ac.definition_id
 WHERE ad.enabled = 0";

    public static List<AlertCurrentEntity> FindDisabled(IDbConnection connection)
    {
        return connection.Query<AlertCurrentEntity>(Sql).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAll.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertDefinitionEntity.findAll":
/// SELECT ad FROM AlertDefinitionEntity ad
/// </summary>
public static class AlertDefinitionEntityFindAllQuery
{
    private const string Sql = @"
SELECT ad.definition_id AS DefinitionId,
       ad.alert_source AS Source,
       ad.cluster_id AS ClusterId,
       ad.component_name AS ComponentName,
       ad.definition_name AS DefinitionName,
       ad.label AS Label,
       ad.help_url AS HelpURL,
       ad.description AS Description,
       ad.scope AS Scope,
       ad.enabled AS Enabled,
       ad.hash AS Hash,
       ad.schedule_interval AS ScheduleInterval,
       ad.service_name AS ServiceName,
       ad.source_type AS SourceType,
       ad.ignore_host AS IgnoreHost,
       ad.repeat_tolerance AS RepeatTolerance,
       ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
  FROM {{schema}}.alert_definition ad";

    public static List<AlertDefinitionEntity> FindAll(IDbConnection connection)
    {
        return connection.Query<AlertDefinitionEntity>(Sql).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAllInCluster.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertDefinitionEntity.findAllInCluster":
/// SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId
/// </summary>
public static class AlertDefinitionEntityFindAllInClusterQuery
{
    private const string Sql = @"
SELECT ad.definition_id AS DefinitionId,
       ad.alert_source AS Source,
       ad.cluster_id AS ClusterId,
       ad.component_name AS ComponentName,
       ad.definition_name AS DefinitionName,
       ad.label AS Label,
       ad.help_url AS HelpURL,
       ad.description AS Description,
       ad.scope AS Scope,
       ad.enabled AS Enabled,
       ad.hash AS Hash,
       ad.schedule_interval AS ScheduleInterval,
       ad.service_name AS ServiceName,
       ad.source_type AS SourceType,
       ad.ignore_host AS IgnoreHost,
       ad.repeat_tolerance AS RepeatTolerance,
       ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
  FROM {{schema}}.alert_definition ad
 WHERE ad.cluster_id = @clusterId";

    public static List<AlertDefinitionEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { clusterId = clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAllEnabledInCluster.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertDefinitionEntity.findAllEnabledInCluster":
/// SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1
/// </summary>
public static class AlertDefinitionEntityFindAllEnabledInClusterQuery
{
    private const string Sql = @"
SELECT ad.definition_id AS DefinitionId,
       ad.alert_source AS Source,
       ad.cluster_id AS ClusterId,
       ad.component_name AS ComponentName,
       ad.definition_name AS DefinitionName,
       ad.label AS Label,
       ad.help_url AS HelpURL,
       ad.description AS Description,
       ad.scope AS Scope,
       ad.enabled AS Enabled,
       ad.hash AS Hash,
       ad.schedule_interval AS ScheduleInterval,
       ad.service_name AS ServiceName,
       ad.source_type AS SourceType,
       ad.ignore_host AS IgnoreHost,
       ad.repeat_tolerance AS RepeatTolerance,
       ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
  FROM {{schema}}.alert_definition ad
 WHERE ad.cluster_id = @clusterId
   AND ad.enabled = 1";

    public static List<AlertDefinitionEntity> FindAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { clusterId = clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByName.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertDefinitionEntity.findByName":
/// SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId
/// (the EclipseLink query-result-cache hints of the source query have no Dapper equivalent)
/// </summary>
public static class AlertDefinitionEntityFindByNameQuery
{
    private const string Sql = @"
SELECT ad.definition_id AS DefinitionId,
       ad.alert_source AS Source,
       ad.cluster_id AS ClusterId,
       ad.component_name AS ComponentName,
       ad.definition_name AS DefinitionName,
       ad.label AS Label,
       ad.help_url AS HelpURL,
       ad.description AS Description,
       ad.scope AS Scope,
       ad.enabled AS Enabled,
       ad.hash AS Hash,
       ad.schedule_interval AS ScheduleInterval,
       ad.service_name AS ServiceName,
       ad.source_type AS SourceType,
       ad.ignore_host AS IgnoreHost,
       ad.repeat_tolerance AS RepeatTolerance,
       ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
  FROM {{schema}}.alert_definition ad
 WHERE ad.definition_name = @definitionName
   AND ad.cluster_id = @clusterId";

    public static List<AlertDefinitionEntity> FindByName(IDbConnection connection, string definitionName, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { definitionName = definitionName, clusterId = clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByService.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertDefinitionEntity.findByService":
/// SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId
/// </summary>
public static class AlertDefinitionEntityFindByServiceQuery
{
    private const string Sql = @"
SELECT ad.definition_id AS DefinitionId,
       ad.alert_source AS Source,
       ad.cluster_id AS ClusterId,
       ad.component_name AS ComponentName,
       ad.definition_name AS DefinitionName,
       ad.label AS Label,
       ad.help_url AS HelpURL,
       ad.description AS Description,
       ad.scope AS Scope,
       ad.enabled AS Enabled,
       ad.hash AS Hash,
       ad.schedule_interval AS ScheduleInterval,
       ad.service_name AS ServiceName,
       ad.source_type AS SourceType,
       ad.ignore_host AS IgnoreHost,
       ad.repeat_tolerance AS RepeatTolerance,
       ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
  FROM {{schema}}.alert_definition ad
 WHERE ad.service_name = @serviceName
   AND ad.cluster_id = @clusterId";

    public static List<AlertDefinitionEntity> FindByService(IDbConnection connection, string serviceName, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { serviceName = serviceName, clusterId = clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponent.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertDefinitionEntity.findByServiceAndComponent":
/// SELECT ad FROM AlertDefinitionEntity ad
///  WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId
/// </summary>
public static class AlertDefinitionEntityFindByServiceAndComponentQuery
{
    private const string Sql = @"
SELECT ad.definition_id AS DefinitionId,
       ad.alert_source AS Source,
       ad.cluster_id AS ClusterId,
       ad.component_name AS ComponentName,
       ad.definition_name AS DefinitionName,
       ad.label AS Label,
       ad.help_url AS HelpURL,
       ad.description AS Description,
       ad.scope AS Scope,
       ad.enabled AS Enabled,
       ad.hash AS Hash,
       ad.schedule_interval AS ScheduleInterval,
       ad.service_name AS ServiceName,
       ad.source_type AS SourceType,
       ad.ignore_host AS IgnoreHost,
       ad.repeat_tolerance AS RepeatTolerance,
       ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
  FROM {{schema}}.alert_definition ad
 WHERE ad.service_name = @serviceName
   AND ad.component_name = @componentName
   AND ad.cluster_id = @clusterId";

    public static List<AlertDefinitionEntity> FindByServiceAndComponent(IDbConnection connection, string serviceName, string componentName, long clusterId)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { serviceName = serviceName, componentName = componentName, clusterId = clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByIds.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertDefinitionEntity.findByIds":
/// SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds
/// </summary>
public static class AlertDefinitionEntityFindByIdsQuery
{
    private const string Sql = @"
SELECT ad.definition_id AS DefinitionId,
       ad.alert_source AS Source,
       ad.cluster_id AS ClusterId,
       ad.component_name AS ComponentName,
       ad.definition_name AS DefinitionName,
       ad.label AS Label,
       ad.help_url AS HelpURL,
       ad.description AS Description,
       ad.scope AS Scope,
       ad.enabled AS Enabled,
       ad.hash AS Hash,
       ad.schedule_interval AS ScheduleInterval,
       ad.service_name AS ServiceName,
       ad.source_type AS SourceType,
       ad.ignore_host AS IgnoreHost,
       ad.repeat_tolerance AS RepeatTolerance,
       ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
  FROM {{schema}}.alert_definition ad
 WHERE ad.definition_id IN @definitionIds";

    public static List<AlertDefinitionEntity> FindByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { definitionIds = definitionIds }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindBySourceType.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertDefinitionEntity.findBySourceType":
/// SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType
/// </summary>
public static class AlertDefinitionEntityFindBySourceTypeQuery
{
    private const string Sql = @"
SELECT ad.definition_id AS DefinitionId,
       ad.alert_source AS Source,
       ad.cluster_id AS ClusterId,
       ad.component_name AS ComponentName,
       ad.definition_name AS DefinitionName,
       ad.label AS Label,
       ad.help_url AS HelpURL,
       ad.description AS Description,
       ad.scope AS Scope,
       ad.enabled AS Enabled,
       ad.hash AS Hash,
       ad.schedule_interval AS ScheduleInterval,
       ad.service_name AS ServiceName,
       ad.source_type AS SourceType,
       ad.ignore_host AS IgnoreHost,
       ad.repeat_tolerance AS RepeatTolerance,
       ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
  FROM {{schema}}.alert_definition ad
 WHERE ad.cluster_id = @clusterId
   AND ad.source_type = @sourceType";

    public static List<AlertDefinitionEntity> FindBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        return connection.Query<AlertDefinitionEntity>(Sql, new { clusterId = clusterId, sourceType = sourceType }).ToList();
    }
}
```

FILE: AlertGroupEntityFindAll.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertGroupEntity.findAll":
/// SELECT alertGroup FROM AlertGroupEntity alertGroup
/// </summary>
public static class AlertGroupEntityFindAllQuery
{
    private const string Sql = @"
SELECT ag.group_id AS GroupId,
       ag.cluster_id AS ClusterId,
       ag.group_name AS GroupName,
       ag.is_default AS IsDefault,
       ag.service_name AS ServiceName
  FROM {{schema}}.alert_group ag";

    public static List<AlertGroupEntity> FindAll(IDbConnection connection)
    {
        return connection.Query<AlertGroupEntity>(Sql).ToList();
    }
}
```

FILE: AlertGroupEntityFindAllInCluster.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertGroupEntity.findAllInCluster":
/// SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId
/// </summary>
public static class AlertGroupEntityFindAllInClusterQuery
{
    private const string Sql = @"
SELECT ag.group_id AS GroupId,
       ag.cluster_id AS ClusterId,
       ag.group_name AS GroupName,
       ag.is_default AS IsDefault,
       ag.service_name AS ServiceName
  FROM {{schema}}.alert_group ag
 WHERE ag.cluster_id = @clusterId";

    public static List<AlertGroupEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertGroupEntity>(Sql, new { clusterId = clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntityFindByNameInCluster.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertGroupEntity.findByNameInCluster":
/// SELECT alertGroup FROM AlertGroupEntity alertGroup
///  WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId
/// </summary>
public static class AlertGroupEntityFindByNameInClusterQuery
{
    private const string Sql = @"
SELECT ag.group_id AS GroupId,
       ag.cluster_id AS ClusterId,
       ag.group_name AS GroupName,
       ag.is_default AS IsDefault,
       ag.service_name AS ServiceName
  FROM {{schema}}.alert_group ag
 WHERE ag.group_name = @groupName
   AND ag.cluster_id = @clusterId";

    public static List<AlertGroupEntity> FindByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        return connection.Query<AlertGroupEntity>(Sql, new { groupName = groupName, clusterId = clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntityFindServiceDefaultGroup.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertGroupEntity.findServiceDefaultGroup":
/// SELECT alertGroup FROM AlertGroupEntity alertGroup
///  WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1
/// </summary>
public static class AlertGroupEntityFindServiceDefaultGroupQuery
{
    private const string Sql = @"
SELECT ag.group_id AS GroupId,
       ag.cluster_id AS ClusterId,
       ag.group_name AS GroupName,
       ag.is_default AS IsDefault,
       ag.service_name AS ServiceName
  FROM {{schema}}.alert_group ag
 WHERE ag.cluster_id = @clusterId
   AND ag.service_name = @serviceName
   AND ag.is_default = 1";

    public static List<AlertGroupEntity> FindServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
    {
        return connection.Query<AlertGroupEntity>(Sql, new { clusterId = clusterId, serviceName = serviceName }).ToList();
    }
}
```

FILE: AlertGroupEntityFindByIds.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertGroupEntity.findByIds":
/// SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds
/// </summary>
public static class AlertGroupEntityFindByIdsQuery
{
    private const string Sql = @"
SELECT ag.group_id AS GroupId,
       ag.cluster_id AS ClusterId,
       ag.group_name AS GroupName,
       ag.is_default AS IsDefault,
       ag.service_name AS ServiceName
  FROM {{schema}}.alert_group ag
 WHERE ag.group_id IN @groupIds";

    public static List<AlertGroupEntity> FindByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        return connection.Query<AlertGroupEntity>(Sql, new { groupIds = groupIds }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAll.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertHistoryEntity.findAll":
/// SELECT alertHistory FROM AlertHistoryEntity alertHistory
/// </summary>
public static class AlertHistoryEntityFindAllQuery
{
    private const string Sql = @"
SELECT ah.alert_id AS AlertId,
       ah.alert_instance AS AlertInstance,
       ah.alert_label AS AlertLabel,
       ah.alert_state AS AlertState,
       ah.alert_text AS AlertText,
       ah.alert_timestamp AS AlertTimestamp,
       ah.cluster_id AS ClusterId,
       ah.component_name AS ComponentName,
       ah.host_name AS HostName,
       ah.service_name AS ServiceName,
       ah.alert_definition_id AS AlertDefinitionId
  FROM {{schema}}.alert_history ah";

    public static List<AlertHistoryEntity> FindAll(IDbConnection connection)
    {
        return connection.Query<AlertHistoryEntity>(Sql).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInCluster.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertHistoryEntity.findAllInCluster":
/// SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId
/// </summary>
public static class AlertHistoryEntityFindAllInClusterQuery
{
    private const string Sql = @"
SELECT ah.alert_id AS AlertId,
       ah.alert_instance AS AlertInstance,
       ah.alert_label AS AlertLabel,
       ah.alert_state AS AlertState,
       ah.alert_text AS AlertText,
       ah.alert_timestamp AS AlertTimestamp,
       ah.cluster_id AS ClusterId,
       ah.component_name AS ComponentName,
       ah.host_name AS HostName,
       ah.service_name AS ServiceName,
       ah.alert_definition_id AS AlertDefinitionId
  FROM {{schema}}.alert_history ah
 WHERE ah.cluster_id = @clusterId";

    public static List<AlertHistoryEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId = clusterId }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterWithState.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertHistoryEntity.findAllInClusterWithState":
/// SELECT alertHistory FROM AlertHistoryEntity alertHistory
///  WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates
/// </summary>
public static class AlertHistoryEntityFindAllInClusterWithStateQuery
{
    private const string Sql = @"
SELECT ah.alert_id AS AlertId,
       ah.alert_instance AS AlertInstance,
       ah.alert_label AS AlertLabel,
       ah.alert_state AS AlertState,
       ah.alert_text AS AlertText,
       ah.alert_timestamp AS AlertTimestamp,
       ah.cluster_id AS ClusterId,
       ah.component_name AS ComponentName,
       ah.host_name AS HostName,
       ah.service_name AS ServiceName,
       ah.alert_definition_id AS AlertDefinitionId
  FROM {{schema}}.alert_history ah
 WHERE ah.cluster_id = @clusterId
   AND ah.alert_state IN @alertStates";

    public static List<AlertHistoryEntity> FindAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId = clusterId, alertStates = alertStates }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDates.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertHistoryEntity.findAllInClusterBetweenDates":
/// SELECT alertHistory FROM AlertHistoryEntity alertHistory
///  WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate
/// </summary>
public static class AlertHistoryEntityFindAllInClusterBetweenDatesQuery
{
    private const string Sql = @"
SELECT ah.alert_id AS AlertId,
       ah.alert_instance AS AlertInstance,
       ah.alert_label AS AlertLabel,
       ah.alert_state AS AlertState,
       ah.alert_text AS AlertText,
       ah.alert_timestamp AS AlertTimestamp,
       ah.cluster_id AS ClusterId,
       ah.component_name AS ComponentName,
       ah.host_name AS HostName,
       ah.service_name AS ServiceName,
       ah.alert_definition_id AS AlertDefinitionId
  FROM {{schema}}.alert_history ah
 WHERE ah.cluster_id = @clusterId
   AND ah.alert_timestamp BETWEEN @startDate AND @endDate";

    public static List<AlertHistoryEntity> FindAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId = clusterId, startDate = startDate, endDate = endDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertHistoryEntity.findAllInClusterBeforeDate":
/// SELECT alertHistory FROM AlertHistoryEntity alertHistory
///  WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp &lt;= :beforeDate
/// </summary>
public static class AlertHistoryEntityFindAllInClusterBeforeDateQuery
{
    private const string Sql = @"
SELECT ah.alert_id AS AlertId,
       ah.alert_instance AS AlertInstance,
       ah.alert_label AS AlertLabel,
       ah.alert_state AS AlertState,
       ah.alert_text AS AlertText,
       ah.alert_timestamp AS AlertTimestamp,
       ah.cluster_id AS ClusterId,
       ah.component_name AS ComponentName,
       ah.host_name AS HostName,
       ah.service_name AS ServiceName,
       ah.alert_definition_id AS AlertDefinitionId
  FROM {{schema}}.alert_history ah
 WHERE ah.cluster_id = @clusterId
   AND ah.alert_timestamp <= @beforeDate";

    public static List<AlertHistoryEntity> FindAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId = clusterId, beforeDate = beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertHistoryEntity.findAllIdsInClusterBeforeDate":
/// SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory
///  WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp &lt;= :beforeDate
/// The query projects a single column, so the rows come back as the identifiers themselves.
/// </summary>
public static class AlertHistoryEntityFindAllIdsInClusterBeforeDateQuery
{
    private const string Sql = @"
SELECT ah.alert_id
  FROM {{schema}}.alert_history ah
 WHERE ah.cluster_id = @clusterId
   AND ah.alert_timestamp <= @beforeDate";

    public static List<long> FindAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        return connection.Query<long>(Sql, new { clusterId = clusterId, beforeDate = beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertHistoryEntity.findAllInClusterAfterDate":
/// SELECT alertHistory FROM AlertHistoryEntity alertHistory
///  WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp &gt;= :afterDate
/// </summary>
public static class AlertHistoryEntityFindAllInClusterAfterDateQuery
{
    private const string Sql = @"
SELECT ah.alert_id AS AlertId,
       ah.alert_instance AS AlertInstance,
       ah.alert_label AS AlertLabel,
       ah.alert_state AS AlertState,
       ah.alert_text AS AlertText,
       ah.alert_timestamp AS AlertTimestamp,
       ah.cluster_id AS ClusterId,
       ah.component_name AS ComponentName,
       ah.host_name AS HostName,
       ah.service_name AS ServiceName,
       ah.alert_definition_id AS AlertDefinitionId
  FROM {{schema}}.alert_history ah
 WHERE ah.cluster_id = @clusterId
   AND ah.alert_timestamp >= @afterDate";

    public static List<AlertHistoryEntity> FindAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        return connection.Query<AlertHistoryEntity>(Sql, new { clusterId = clusterId, afterDate = afterDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertHistoryEntity.findHistoryIdsByDefinitionId":
/// SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory
///  WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId
/// The query projects a single column, so the rows come back as the identifiers themselves.
/// </summary>
public static class AlertHistoryEntityFindHistoryIdsByDefinitionIdQuery
{
    private const string Sql = @"
SELECT ah.alert_id
  FROM {{schema}}.alert_history ah
 WHERE ah.alert_definition_id = @definitionId
 ORDER BY ah.alert_id";

    public static List<long> FindHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        return connection.Query<long>(Sql, new { definitionId = definitionId }).ToList();
    }
}
```

FILE: AlertNoticeEntityFindAll.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertNoticeEntity.findAll":
/// SELECT notice FROM AlertNoticeEntity notice
/// </summary>
public static class AlertNoticeEntityFindAllQuery
{
    private const string Sql = @"
SELECT an.notification_id AS NotificationId,
       an.notify_state AS NotifyState,
       an.uuid AS Uuid,
       an.target_id AS TargetId,
       an.history_id AS HistoryId
  FROM {{schema}}.alert_notice an";

    public static List<AlertNoticeEntity> FindAll(IDbConnection connection)
    {
        return connection.Query<AlertNoticeEntity>(Sql).ToList();
    }
}
```

FILE: AlertNoticeEntityFindByState.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertNoticeEntity.findByState":
/// SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId
/// </summary>
public static class AlertNoticeEntityFindByStateQuery
{
    private const string Sql = @"
SELECT an.notification_id AS NotificationId,
       an.notify_state AS NotifyState,
       an.uuid AS Uuid,
       an.target_id AS TargetId,
       an.history_id AS HistoryId
  FROM {{schema}}.alert_notice an
 WHERE an.notify_state = @notifyState
 ORDER BY an.notification_id";

    public static List<AlertNoticeEntity> FindByState(IDbConnection connection, string notifyState)
    {
        return connection.Query<AlertNoticeEntity>(Sql, new { notifyState = notifyState }).ToList();
    }
}
```

FILE: AlertNoticeEntityFindByUuid.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertNoticeEntity.findByUuid":
/// SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid
/// </summary>
public static class AlertNoticeEntityFindByUuidQuery
{
    private const string Sql = @"
SELECT an.notification_id AS NotificationId,
       an.notify_state AS NotifyState,
       an.uuid AS Uuid,
       an.target_id AS TargetId,
       an.history_id AS HistoryId
  FROM {{schema}}.alert_notice an
 WHERE an.uuid = @uuid";

    public static List<AlertNoticeEntity> FindByUuid(IDbConnection connection, string uuid)
    {
        return connection.Query<AlertNoticeEntity>(Sql, new { uuid = uuid }).ToList();
    }
}
```

FILE: AlertNoticeEntityFindByHistoryIds.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertNoticeEntity.findByHistoryIds":
/// SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds
/// </summary>
public static class AlertNoticeEntityFindByHistoryIdsQuery
{
    private const string Sql = @"
SELECT an.notification_id AS NotificationId,
       an.notify_state AS NotifyState,
       an.uuid AS Uuid,
       an.target_id AS TargetId,
       an.history_id AS HistoryId
  FROM {{schema}}.alert_notice an
 WHERE an.history_id IN @historyIds";

    public static List<AlertNoticeEntity> FindByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        return connection.Query<AlertNoticeEntity>(Sql, new { historyIds = historyIds }).ToList();
    }
}
```

FILE: AlertTargetEntityFindAll.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertTargetEntity.findAll":
/// SELECT alertTarget FROM AlertTargetEntity alertTarget
/// </summary>
public static class AlertTargetEntityFindAllQuery
{
    private const string Sql = @"
SELECT at.target_id AS TargetId,
       at.description AS Description,
       at.notification_type AS NotificationType,
       at.properties AS Properties,
       at.target_name AS TargetName,
       at.is_global AS IsGlobal,
       at.is_enabled AS IsEnabled
  FROM {{schema}}.alert_target at";

    public static List<AlertTargetEntity> FindAll(IDbConnection connection)
    {
        return connection.Query<AlertTargetEntity>(Sql).ToList();
    }
}
```

FILE: AlertTargetEntityFindAllGlobal.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertTargetEntity.findAllGlobal":
/// SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1
/// </summary>
public static class AlertTargetEntityFindAllGlobalQuery
{
    private const string Sql = @"
SELECT at.target_id AS TargetId,
       at.description AS Description,
       at.notification_type AS NotificationType,
       at.properties AS Properties,
       at.target_name AS TargetName,
       at.is_global AS IsGlobal,
       at.is_enabled AS IsEnabled
  FROM {{schema}}.alert_target at
 WHERE at.is_global = 1";

    public static List<AlertTargetEntity> FindAllGlobal(IDbConnection connection)
    {
        return connection.Query<AlertTargetEntity>(Sql).ToList();
    }
}
```

FILE: AlertTargetEntityFindByName.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertTargetEntity.findByName":
/// SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName
/// </summary>
public static class AlertTargetEntityFindByNameQuery
{
    private const string Sql = @"
SELECT at.target_id AS TargetId,
       at.description AS Description,
       at.notification_type AS NotificationType,
       at.properties AS Properties,
       at.target_name AS TargetName,
       at.is_global AS IsGlobal,
       at.is_enabled AS IsEnabled
  FROM {{schema}}.alert_target at
 WHERE at.target_name = @targetName";

    public static List<AlertTargetEntity> FindByName(IDbConnection connection, string targetName)
    {
        return connection.Query<AlertTargetEntity>(Sql, new { targetName = targetName }).ToList();
    }
}
```

FILE: AlertTargetEntityFindByIds.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Named query "AlertTargetEntity.findByIds":
/// SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds
/// </summary>
public static class AlertTargetEntityFindByIdsQuery
{
    private const string Sql = @"
SELECT at.target_id AS TargetId,
       at.description AS Description,
       at.notification_type AS NotificationType,
       at.properties AS Properties,
       at.target_name AS TargetName,
       at.is_global AS IsGlobal,
       at.is_enabled AS IsEnabled
  FROM {{schema}}.alert_target at
 WHERE at.target_id IN @targetIds";

    public static List<AlertTargetEntity> FindByIds(IDbConnection connection, IEnumerable<long> targetIds)
    {
        return connection.Query<AlertTargetEntity>(Sql, new { targetIds = targetIds }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Qwen (Qwen3 series, Alibaba); the exact version identifier is not disclosed to me in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the input's Java package org.apache.ambari.server.orm.entities was used verbatim as the file-scoped C# namespace of every file, since the rules say to keep the namespace of the input where it has one.",
    "Every table is written with the schema placeholder as {{schema}}.<table> in all SQL text; no table is created, altered or dropped.",
    "Column-to-property mapping is done in SQL: because Dapper runs with MatchNamesWithUnderscores = false, every snake_case column is aliased (e.g. 'alert_id AS AlertId', 'help_url AS HelpURL', 'alert_source AS Source') so that it binds to the Java field name kept as the C# property name. No [Column]-style attribute is used, since Dapper has no mapping attributes.",
    "Property names follow the Java fields (alertId, helpURL, uuid, source, ...), rendered in PascalCase; the two Java fields that only exist as association join columns are kept as scalars: AlertCurrentEntity.HistoryId/DefinitionId (as in the Java class) and AlertHistoryEntity.AlertDefinitionId, and AlertNoticeEntity.TargetId is added because alert_notice.target_id is the join column of the alertTarget association and is a NOT NULL column of the table.",
    "JPA associations that are not columns (alertHistory, alertDefinition in AlertCurrentEntity; alertDefinition in AlertHistoryEntity; alertGroups, alertDefinitions, alertTargets, alertNotices) have no columns of their own to read and are therefore left out of the entity classes; only column-backed properties with getter and setter are declared.",
    "Java types were mapped by column type and nullability: BIGINT -> long, INTEGER -> int, SMALLINT -> short, VARCHAR/TEXT -> string; NOT NULL columns are non-nullable C# types (string with a null-forgiving initializer to keep nullable-reference analysis quiet), nullable columns are 'string?'. The Java field initializers (maintenanceState = \"OFF\", firmness = \"HARD\", occurrences = 1, enabled = 1, ignoreHost = 0, repeatTolerance = 1, isEnabled = 1, isGlobal = 0) are kept as property initializers.",
    "One query file per named query. The JPQL query name 'Entity.method' cannot be a C# identifier, so it is spelled as: file 'EntityMethod.cs', class 'EntityMethodQuery', method 'Method' (PascalCase, e.g. AlertCurrentEntity.findByCluster -> AlertCurrentEntityFindByClusterQuery.FindAll/FindByCluster). Parameter names are kept exactly as in the JPQL (clusterId, definitionName, hostName, inlist, definitionIds, groupIds, targetIds, alertStates, startDate, endDate, beforeDate, afterDate, notifyState, uuid, historyIds, sourceType, serviceName, componentName, definitionId).",
    "Path expressions through a to-one association (alert.alertHistory.clusterId, alert.alertDefinition.definitionName, notice.historyId, notice.notificationId) were translated as INNER JOIN on the foreign keys given in the input: alert_current.history_id = alert_history.alert_id and alert_current.definition_id = alert_definition.definition_id, which is what EclipseLink generates for these non-null one-to-one paths and returns the same rows.",
    "JPQL IN :list parameters are passed straight to Dapper as IEnumerable<long>/IEnumerable<string> with 'IN @list' in the SQL, relying on Dapper's list expansion; no string building is done, so the SQL text is constant.",
    "The EclipseLink query-result-cache hints on AlertDefinitionEntity.findByName have no Dapper equivalent and are dropped (they affect caching only, not the returned rows).",
    "The two history queries that project a single column (findAllIdsInClusterBeforeDate, findHistoryIdsByDefinitionId) return List<long> rather than List<dynamic>, so the values are the identifiers themselves; no other query is a projection, so all other methods return the entity list.",
    "ORDER BY was added only where the JPQL has it (AlertNoticeEntity.findByState -> ORDER BY an.notification_id, AlertHistoryEntity.findHistoryIdsByDefinitionId -> ORDER BY ah.alert_id); the other JPQL queries have no ordering and none was invented, so row order is not guaranteed as it was in the input.",
    "Each method takes the open IDbConnection first and then one parameter per source-query parameter; parameters are passed as anonymous objects to connection.Query<T>(sql, new { ... }) and the result is materialized with ToList().",
    "The literal comparisons 'enabled = 0/1', 'is_default = 1', 'is_global = 1' are kept as literals in the SQL, as in the JPQL.",
    "The ambari_sequences table generator of the input is a write-side concern (identifier generation) and no query in the input reads it, so no query file was produced for it."
  ]
}
```