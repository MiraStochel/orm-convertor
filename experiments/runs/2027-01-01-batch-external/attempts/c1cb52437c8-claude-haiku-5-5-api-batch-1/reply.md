FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_current", Schema = "{{schema}}")]
public class AlertCurrentEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("alert_id")]
    public long AlertId { get; set; }

    [Column("history_id")]
    public long HistoryId { get; set; }

    [Column("definition_id")]
    public long DefinitionId { get; set; }

    [Column("latest_timestamp")]
    public long LatestTimestamp { get; set; }

    [Required]
    [Column("maintenance_state", TypeName = "varchar(255)")]
    public string MaintenanceState { get; set; } = "OFF";

    [Column("original_timestamp")]
    public long OriginalTimestamp { get; set; }

    [Column("latest_text", TypeName = "text")]
    public string? LatestText { get; set; }

    [Column("occurrences")]
    public long Occurrences { get; set; } = 1;

    [Required]
    [Column("firmness", TypeName = "varchar(255)")]
    public string Firmness { get; set; } = "HARD";

    [ForeignKey(nameof(HistoryId))]
    public AlertHistoryEntity AlertHistory { get; set; } = null!;

    [ForeignKey(nameof(DefinitionId))]
    public AlertDefinitionEntity AlertDefinition { get; set; } = null!;
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_definition", Schema = "{{schema}}")]
public class AlertDefinitionEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("definition_id")]
    public long DefinitionId { get; set; }

    [Required]
    [Column("alert_source", TypeName = "text")]
    public string Source { get; set; } = null!;

    [Column("cluster_id")]
    public long ClusterId { get; set; }

    [Column("component_name", TypeName = "varchar(255)")]
    public string? ComponentName { get; set; }

    [Required]
    [Column("definition_name", TypeName = "varchar(255)")]
    public string DefinitionName { get; set; } = null!;

    [Column("label", TypeName = "varchar(255)")]
    public string? Label { get; set; }

    [Column("help_url", TypeName = "varchar(512)")]
    public string? HelpURL { get; set; }

    [Column("description", TypeName = "text")]
    public string? Description { get; set; }

    [Required]
    [Column("scope", TypeName = "varchar(255)")]
    public string Scope { get; set; } = null!;

    [Column("enabled", TypeName = "smallint")]
    public int Enabled { get; set; } = 1;

    [Required]
    [Column("hash", TypeName = "varchar(64)")]
    public string Hash { get; set; } = null!;

    [Column("schedule_interval")]
    public int ScheduleInterval { get; set; }

    [Required]
    [Column("service_name", TypeName = "varchar(255)")]
    public string ServiceName { get; set; } = null!;

    [Required]
    [Column("source_type", TypeName = "varchar(255)")]
    public string SourceType { get; set; } = null!;

    [Column("ignore_host", TypeName = "smallint")]
    public int IgnoreHost { get; set; } = 0;

    [Column("repeat_tolerance")]
    public int RepeatTolerance { get; set; } = 1;

    [Column("repeat_tolerance_enabled", TypeName = "smallint")]
    public short RepeatToleranceEnabled { get; set; } = 0;
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_group", Schema = "{{schema}}")]
public class AlertGroupEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("group_id")]
    public long GroupId { get; set; }

    [Column("cluster_id")]
    public long ClusterId { get; set; }

    [Required]
    [Column("group_name", TypeName = "varchar(255)")]
    public string GroupName { get; set; } = null!;

    [Column("is_default", TypeName = "smallint")]
    public int IsDefault { get; set; } = 0;

    [Column("service_name", TypeName = "varchar(255)")]
    public string? ServiceName { get; set; }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_history", Schema = "{{schema}}")]
public class AlertHistoryEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("alert_id")]
    public long AlertId { get; set; }

    [Column("alert_instance", TypeName = "varchar(255)")]
    public string? AlertInstance { get; set; }

    [Column("alert_label", TypeName = "varchar(1024)")]
    public string? AlertLabel { get; set; }

    [Required]
    [Column("alert_state", TypeName = "varchar(255)")]
    public string AlertState { get; set; } = null!;

    [Column("alert_text", TypeName = "text")]
    public string? AlertText { get; set; }

    [Column("alert_timestamp")]
    public long AlertTimestamp { get; set; }

    [Column("cluster_id")]
    public long ClusterId { get; set; }

    [Column("component_name", TypeName = "varchar(255)")]
    public string? ComponentName { get; set; }

    [Column("host_name", TypeName = "varchar(255)")]
    public string? HostName { get; set; }

    [Required]
    [Column("service_name", TypeName = "varchar(255)")]
    public string ServiceName { get; set; } = null!;

    [Column("alert_definition_id")]
    public long AlertDefinitionId { get; set; }

    [ForeignKey(nameof(AlertDefinitionId))]
    public AlertDefinitionEntity AlertDefinition { get; set; } = null!;
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_notice", Schema = "{{schema}}")]
public class AlertNoticeEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("notification_id")]
    public long NotificationId { get; set; }

    [Required]
    [Column("notify_state", TypeName = "varchar(255)")]
    public string NotifyState { get; set; } = null!;

    [Required]
    [Column("uuid", TypeName = "varchar(64)")]
    public string Uuid { get; set; } = null!;

    [Column("history_id")]
    public long HistoryId { get; set; }

    [ForeignKey(nameof(HistoryId))]
    public AlertHistoryEntity AlertHistory { get; set; } = null!;

    [Column("target_id")]
    public long TargetId { get; set; }

    [ForeignKey(nameof(TargetId))]
    public AlertTargetEntity AlertTarget { get; set; } = null!;
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_target", Schema = "{{schema}}")]
public class AlertTargetEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("target_id")]
    public long TargetId { get; set; }

    [Column("description", TypeName = "varchar(1024)")]
    public string? Description { get; set; }

    [Required]
    [Column("notification_type", TypeName = "varchar(64)")]
    public string NotificationType { get; set; } = null!;

    [Column("properties", TypeName = "text")]
    public string? Properties { get; set; }

    [Required]
    [Column("target_name", TypeName = "varchar(255)")]
    public string TargetName { get; set; } = null!;

    [Column("is_global", TypeName = "smallint")]
    public short IsGlobal { get; set; } = 0;

    [Column("is_enabled", TypeName = "smallint")]
    public short IsEnabled { get; set; } = 1;

    public List<AlertNoticeEntity> AlertNotices { get; set; } = new();
}
```

FILE: AlertGroupingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_grouping", Schema = "{{schema}}")]
[PrimaryKey(nameof(GroupId), nameof(DefinitionId))]
public class AlertGroupingEntity
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("group_id")]
    public long GroupId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("definition_id")]
    public long DefinitionId { get; set; }

    [ForeignKey(nameof(GroupId))]
    public AlertGroupEntity AlertGroup { get; set; } = null!;

    [ForeignKey(nameof(DefinitionId))]
    public AlertDefinitionEntity AlertDefinition { get; set; } = null!;
}
```

FILE: AlertGroupTargetEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_group_target", Schema = "{{schema}}")]
[PrimaryKey(nameof(GroupId), nameof(TargetId))]
public class AlertGroupTargetEntity
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("group_id")]
    public long GroupId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("target_id")]
    public long TargetId { get; set; }

    [ForeignKey(nameof(GroupId))]
    public AlertGroupEntity AlertGroup { get; set; } = null!;

    [ForeignKey(nameof(TargetId))]
    public AlertTargetEntity AlertTarget { get; set; } = null!;
}
```

FILE: AlertCurrentEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAll
{
    public static IQueryable<AlertCurrentEntity> findAll(DbContext ctx)
        => ctx.Set<AlertCurrentEntity>();
}
```

FILE: AlertCurrentEntity_findByCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByCluster
{
    public static IQueryable<AlertCurrentEntity> findByCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ClusterId == clusterId);
}
```

FILE: AlertCurrentEntity_findByDefinitionId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionId
{
    public static IQueryable<AlertCurrentEntity> findByDefinitionId(DbContext ctx, long definitionId)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertDefinition.DefinitionId == definitionId);
}
```

FILE: AlertCurrentEntity_findByService.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByService
{
    public static IQueryable<AlertCurrentEntity> findByService(DbContext ctx, long clusterId, string serviceName, IEnumerable<string> inlist)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ClusterId == clusterId
                && alert.AlertHistory.ServiceName == serviceName
                && inlist.Contains(alert.AlertHistory.AlertDefinition.Scope));
}
```

FILE: AlertCurrentEntity_findByHostAndName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndName
{
    public static IQueryable<AlertCurrentEntity> findByHostAndName(DbContext ctx, long clusterId, string definitionName, string? hostName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ClusterId == clusterId
                && alert.AlertHistory.AlertDefinition.DefinitionName == definitionName
                && alert.AlertHistory.HostName == hostName);
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHost
{
    public static IQueryable<AlertCurrentEntity> findByNameAndNoHost(DbContext ctx, long clusterId, string definitionName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ClusterId == clusterId
                && alert.AlertHistory.AlertDefinition.DefinitionName == definitionName
                && alert.AlertHistory.HostName == null);
}
```

FILE: AlertCurrentEntity_findByHostComponent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponent
{
    public static IQueryable<AlertCurrentEntity> findByHostComponent(DbContext ctx, string serviceName, string? componentName, string? hostName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ServiceName == serviceName
                && alert.AlertHistory.ComponentName == componentName
                && alert.AlertHistory.HostName == hostName);
}
```

FILE: AlertCurrentEntity_findByHost.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHost
{
    public static IQueryable<AlertCurrentEntity> findByHost(DbContext ctx, string? hostName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.HostName == hostName);
}
```

FILE: AlertCurrentEntity_findByServiceName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceName
{
    public static IQueryable<AlertCurrentEntity> findByServiceName(DbContext ctx, string serviceName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ServiceName == serviceName);
}
```

FILE: AlertCurrentEntity_findDisabled.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabled
{
    public static IQueryable<AlertCurrentEntity> findDisabled(DbContext ctx)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertDefinition.Enabled == 0);
}
```

FILE: AlertDefinitionEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAll
{
    public static IQueryable<AlertDefinitionEntity> findAll(DbContext ctx)
        => ctx.Set<AlertDefinitionEntity>();
}
```

FILE: AlertDefinitionEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInCluster
{
    public static IQueryable<AlertDefinitionEntity> findAllInCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ClusterId == clusterId);
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInCluster
{
    public static IQueryable<AlertDefinitionEntity> findAllEnabledInCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ClusterId == clusterId && ad.Enabled == 1);
}
```

FILE: AlertDefinitionEntity_findByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByName
{
    public static IQueryable<AlertDefinitionEntity> findByName(DbContext ctx, string definitionName, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.DefinitionName == definitionName && ad.ClusterId == clusterId);
}
```

FILE: AlertDefinitionEntity_findByService.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByService
{
    public static IQueryable<AlertDefinitionEntity> findByService(DbContext ctx, string serviceName, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ServiceName == serviceName && ad.ClusterId == clusterId);
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponent
{
    public static IQueryable<AlertDefinitionEntity> findByServiceAndComponent(DbContext ctx, string serviceName, string? componentName, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ServiceName == serviceName
                && ad.ComponentName == componentName
                && ad.ClusterId == clusterId);
}
```

FILE: AlertDefinitionEntity_findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIds
{
    public static IQueryable<AlertDefinitionEntity> findByIds(DbContext ctx, IEnumerable<long> definitionIds)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => definitionIds.Contains(ad.DefinitionId));
}
```

FILE: AlertDefinitionEntity_findBySourceType.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceType
{
    public static IQueryable<AlertDefinitionEntity> findBySourceType(DbContext ctx, long clusterId, string sourceType)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ClusterId == clusterId && ad.SourceType == sourceType);
}
```

FILE: AlertGroupEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAll
{
    public static IQueryable<AlertGroupEntity> findAll(DbContext ctx)
        => ctx.Set<AlertGroupEntity>();
}
```

FILE: AlertGroupEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInCluster
{
    public static IQueryable<AlertGroupEntity> findAllInCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.ClusterId == clusterId);
}
```

FILE: AlertGroupEntity_findByNameInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInCluster
{
    public static IQueryable<AlertGroupEntity> findByNameInCluster(DbContext ctx, string groupName, long clusterId)
        => ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.GroupName == groupName && alertGroup.ClusterId == clusterId);
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroup
{
    public static IQueryable<AlertGroupEntity> findServiceDefaultGroup(DbContext ctx, long clusterId, string serviceName)
        => ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.ClusterId == clusterId
                && alertGroup.ServiceName == serviceName
                && alertGroup.IsDefault == 1);
}
```

FILE: AlertGroupEntity_findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIds
{
    public static IQueryable<AlertGroupEntity> findByIds(DbContext ctx, IEnumerable<long> groupIds)
        => ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => groupIds.Contains(alertGroup.GroupId));
}
```

FILE: AlertHistoryEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAll
{
    public static IQueryable<AlertHistoryEntity> findAll(DbContext ctx)
        => ctx.Set<AlertHistoryEntity>();
}
```

FILE: AlertHistoryEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInCluster
{
    public static IQueryable<AlertHistoryEntity> findAllInCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId);
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithState
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterWithState(DbContext ctx, long clusterId, IEnumerable<string> alertStates)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertStates.Contains(alertHistory.AlertState));
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDates
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterBetweenDates(DbContext ctx, long clusterId, long startDate, long endDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp >= startDate
                && alertHistory.AlertTimestamp <= endDate);
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDate
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterBeforeDate(DbContext ctx, long clusterId, long beforeDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp <= beforeDate);
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDate
{
    public static IQueryable<long> findAllIdsInClusterBeforeDate(DbContext ctx, long clusterId, long beforeDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp <= beforeDate)
            .Select(alertHistory => alertHistory.AlertId);
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDate
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterAfterDate(DbContext ctx, long clusterId, long afterDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp >= afterDate);
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionId
{
    public static IQueryable<long> findHistoryIdsByDefinitionId(DbContext ctx, long definitionId)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.AlertDefinitionId == definitionId)
            .OrderBy(alertHistory => alertHistory.AlertId)
            .Select(alertHistory => alertHistory.AlertId);
}
```

FILE: AlertNoticeEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAll
{
    public static IQueryable<AlertNoticeEntity> findAll(DbContext ctx)
        => ctx.Set<AlertNoticeEntity>();
}
```

FILE: AlertNoticeEntity_findByState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByState
{
    public static IQueryable<AlertNoticeEntity> findByState(DbContext ctx, string notifyState)
        => ctx.Set<AlertNoticeEntity>()
            .Where(notice => notice.NotifyState == notifyState)
            .OrderBy(notice => notice.NotificationId);
}
```

FILE: AlertNoticeEntity_findByUuid.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuid
{
    public static IQueryable<AlertNoticeEntity> findByUuid(DbContext ctx, string uuid)
        => ctx.Set<AlertNoticeEntity>()
            .Where(notice => notice.Uuid == uuid);
}
```

FILE: AlertNoticeEntity_findByHistoryIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIds
{
    public static IQueryable<AlertNoticeEntity> findByHistoryIds(DbContext ctx, IEnumerable<long> historyIds)
        => ctx.Set<AlertNoticeEntity>()
            .Where(notice => historyIds.Contains(notice.HistoryId));
}
```

FILE: AlertTargetEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAll
{
    public static IQueryable<AlertTargetEntity> findAll(DbContext ctx)
        => ctx.Set<AlertTargetEntity>();
}
```

FILE: AlertTargetEntity_findAllGlobal.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobal
{
    public static IQueryable<AlertTargetEntity> findAllGlobal(DbContext ctx)
        => ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.IsGlobal == 1);
}
```

FILE: AlertTargetEntity_findByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByName
{
    public static IQueryable<AlertTargetEntity> findByName(DbContext ctx, string targetName)
        => ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.TargetName == targetName);
}
```

FILE: AlertTargetEntity_findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIds
{
    public static IQueryable<AlertTargetEntity> findByIds(DbContext ctx, IEnumerable<long> targetIds)
        => ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => targetIds.Contains(alertTarget.TargetId));
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace kept as the Java package: org.apache.ambari.server.orm.entities, written as a file-scoped C# namespace.",
    "Every table is mapped in the schema {{schema}} through Table(..., Schema = \"{{schema}}\") and the column attributes name the columns of the DDL.",
    "The TableGenerator ID generation (ambari_sequences, allocation not carried over) is not translated: every key is DatabaseGeneratedOption.None, so callers must supply IDs on insert. The ambari_sequences table is not mapped, since no entity uses it once the generator is dropped.",
    "Columns typed VARCHAR, TEXT and SMALLINT in the DDL get explicit TypeName values (varchar(n), text, smallint) so that the column type of the model matches the database; Java Integer/Short fields are kept as int/short.",
    "Java length attributes on numeric columns are dropped; they have no meaning for BIGINT/INTEGER/SMALLINT.",
    "NOT NULL columns map to non-nullable C# properties with [Required] on strings; nullable columns map to nullable C# types. alert_definition.scope is NOT NULL in the DDL, so it is required although the Java field has no nullable=false.",
    "Shared columns: the Java scalar fields with insertable=false/updatable=false (history_id, definition_id, alert_definition_id) are the foreign-key properties of the matching navigations ([ForeignKey]); one property per column.",
    "alert_notice had no scalar for target_id in Java; TargetId was added as the foreign-key property of the AlertTarget navigation.",
    "Unidirectional one-to-one and many-to-one associations are mapped as required reference navigations without inverse navigations; the UNIQUE constraint of history_id is not expressed (no attribute for it).",
    "AlertTargetEntity.AlertNotices maps the mappedBy one-to-many of AlertNoticeEntity.AlertTarget; the cascade REMOVE is not carried over.",
    "Many-to-many associations (AlertDefinitionEntity.alertGroups, AlertGroupEntity.alertDefinitions, AlertGroupEntity.alertTargets, AlertTargetEntity.alertGroups) are not mapped as skip navigations, since they would need fluent configuration. The join tables alert_grouping and alert_group_target are mapped by explicit join entity classes AlertGroupingEntity and AlertGroupTargetEntity with a composite key of [PrimaryKey]; the parent-side collection properties are not carried over. These two join entity classes are public and so are registered as entity types.",
    "The join table alert_target_states has no Java entity and is not mapped.",
    "Unique constraints (uni_alert_def_name, uni_alert_group_name, target_name, uuid) are not expressed, since they only matter for schema creation, which does not happen here.",
    "Java behaviour (equals, hashCode, toString, @PreRemove methods, helper methods, boolean accessors such as getEnabled, isDefault, isGlobal) is not translated; only the mapped state is kept.",
    "Java initializers are kept as C# initializers (MaintenanceState = \"OFF\", Firmness = \"HARD\", Occurrences = 1, Enabled = 1, IgnoreHost = 0, RepeatTolerance = 1, RepeatToleranceEnabled = 0, IsDefault = 0, IsGlobal = 0, IsEnabled = 1).",
    "Query-results-cache hints of findByName (AlertDefinitionEntity) are not translated: they are a cache setting of EclipseLink and EF Core has no equivalent in the query.",
    "Each named query becomes one static class named <Entity>_<query> with a method named <query> (the dot of the query name cannot appear in a C# identifier); file names follow the class names.",
    "All queries are written in LINQ, so no SqlQuery file is needed. Queries are tracked, not split, without no-tracking, and return the entities as EF Core tracks them.",
    "Comparisons with a nullable parameter (hostName, componentName) use plain ==. With relational null semantics off, a null parameter matches no row, as in JPQL where = NULL matches nothing; IS NULL is written only where the JPQL has IS NULL.",
    "The JPQL implicit inner joins through alertHistory and alertDefinition become navigation predicates, which EF Core translates to joins with the same rows, since the foreign keys are required.",
    "BETWEEN is written as >= and <= (inclusive on both ends, as in JPQL).",
    "IN with a collection parameter (inlist, alertStates, definitionIds, groupIds, targetIds, historyIds) is written as IEnumerable<T>.Contains; an empty collection matches no row.",
    "Projections (findAllIdsInClusterBeforeDate, findHistoryIdsByDefinitionId) return IQueryable<long>; the order of findHistoryIdsByDefinitionId and findByState is applied before the projection or the filter as in the JPQL ORDER BY.",
    "No file contains an SQL text, so no SqlQuery file is supplied."
  ]
}
```