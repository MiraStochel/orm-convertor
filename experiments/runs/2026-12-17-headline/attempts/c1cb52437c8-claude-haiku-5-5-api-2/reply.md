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

    [ForeignKey(nameof(HistoryId))]
    public AlertHistoryEntity AlertHistory { get; set; } = null!;

    [Column("definition_id")]
    public long DefinitionId { get; set; }

    [ForeignKey(nameof(DefinitionId))]
    public AlertDefinitionEntity AlertDefinition { get; set; } = null!;

    [Column("latest_timestamp")]
    public long LatestTimestamp { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("maintenance_state")]
    public string MaintenanceState { get; set; } = null!;

    [Column("original_timestamp")]
    public long OriginalTimestamp { get; set; }

    [Column("latest_text", TypeName = "text")]
    public string? LatestText { get; set; }

    [Column("occurrences")]
    public long Occurrences { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("firmness")]
    public string Firmness { get; set; } = null!;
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

    [MaxLength(255)]
    [Column("component_name")]
    public string? ComponentName { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("definition_name")]
    public string DefinitionName { get; set; } = null!;

    [MaxLength(255)]
    [Column("label")]
    public string? Label { get; set; }

    [MaxLength(512)]
    [Column("help_url")]
    public string? HelpURL { get; set; }

    [Column("description", TypeName = "text")]
    public string? Description { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("scope")]
    public string Scope { get; set; } = null!;

    [Column("enabled")]
    public short Enabled { get; set; }

    [Required]
    [MaxLength(64)]
    [Column("hash")]
    public string Hash { get; set; } = null!;

    [Column("schedule_interval")]
    public int ScheduleInterval { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("service_name")]
    public string ServiceName { get; set; } = null!;

    [Required]
    [MaxLength(255)]
    [Column("source_type")]
    public string SourceType { get; set; } = null!;

    [Column("ignore_host")]
    public short IgnoreHost { get; set; }

    [Column("repeat_tolerance")]
    public int RepeatTolerance { get; set; }

    [Column("repeat_tolerance_enabled")]
    public short RepeatToleranceEnabled { get; set; }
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
    [MaxLength(255)]
    [Column("group_name")]
    public string GroupName { get; set; } = null!;

    [Column("is_default")]
    public short IsDefault { get; set; }

    [MaxLength(255)]
    [Column("service_name")]
    public string? ServiceName { get; set; }
}
```

FILE: AlertGroupingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

[PrimaryKey("GroupId", "DefinitionId")]
[Table("alert_grouping", Schema = "{{schema}}")]
public class AlertGroupingEntity
{
    [Column("group_id")]
    public long GroupId { get; set; }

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

[PrimaryKey("GroupId", "TargetId")]
[Table("alert_group_target", Schema = "{{schema}}")]
public class AlertGroupTargetEntity
{
    [Column("group_id")]
    public long GroupId { get; set; }

    [Column("target_id")]
    public long TargetId { get; set; }

    [ForeignKey(nameof(GroupId))]
    public AlertGroupEntity AlertGroup { get; set; } = null!;

    [ForeignKey(nameof(TargetId))]
    public AlertTargetEntity AlertTarget { get; set; } = null!;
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

    [Column("cluster_id")]
    public long ClusterId { get; set; }

    [Column("alert_definition_id")]
    public long AlertDefinitionId { get; set; }

    [ForeignKey(nameof(AlertDefinitionId))]
    public AlertDefinitionEntity AlertDefinition { get; set; } = null!;

    [Required]
    [MaxLength(255)]
    [Column("service_name")]
    public string ServiceName { get; set; } = null!;

    [MaxLength(255)]
    [Column("component_name")]
    public string? ComponentName { get; set; }

    [MaxLength(255)]
    [Column("host_name")]
    public string? HostName { get; set; }

    [MaxLength(255)]
    [Column("alert_instance")]
    public string? AlertInstance { get; set; }

    [Column("alert_timestamp")]
    public long AlertTimestamp { get; set; }

    [MaxLength(1024)]
    [Column("alert_label")]
    public string? AlertLabel { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("alert_state")]
    public string AlertState { get; set; } = null!;

    [Column("alert_text", TypeName = "text")]
    public string? AlertText { get; set; }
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
    [MaxLength(255)]
    [Column("notify_state")]
    public string NotifyState { get; set; } = null!;

    [Required]
    [MaxLength(64)]
    [Column("uuid")]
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

    [MaxLength(1024)]
    [Column("description")]
    public string? Description { get; set; }

    [Required]
    [MaxLength(64)]
    [Column("notification_type")]
    public string NotificationType { get; set; } = null!;

    [Column("properties", TypeName = "text")]
    public string? Properties { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("target_name")]
    public string TargetName { get; set; } = null!;

    [Column("is_global")]
    public short IsGlobal { get; set; }

    [Column("is_enabled")]
    public short IsEnabled { get; set; }

    [InverseProperty("AlertTarget")]
    public List<AlertNoticeEntity> AlertNotices { get; set; } = [];
}
```

FILE: AlertCurrentEntity.findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAll
{
    public static IQueryable<AlertCurrentEntity> findAll(DbContext ctx)
        => ctx.Set<AlertCurrentEntity>();
}
```

FILE: AlertCurrentEntity.findByCluster.cs | CSharpQuery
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

FILE: AlertCurrentEntity.findByDefinitionId.cs | CSharpQuery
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

FILE: AlertCurrentEntity.findByService.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByService
{
    public static IQueryable<AlertCurrentEntity> findByService(
        DbContext ctx, long clusterId, string serviceName, IEnumerable<string> inlist)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ClusterId == clusterId
                && alert.AlertHistory.ServiceName == serviceName
                && inlist.Contains(alert.AlertHistory.AlertDefinition.Scope));
}
```

FILE: AlertCurrentEntity.findByHostAndName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndName
{
    public static IQueryable<AlertCurrentEntity> findByHostAndName(
        DbContext ctx, long clusterId, string definitionName, string hostName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ClusterId == clusterId
                && alert.AlertHistory.AlertDefinition.DefinitionName == definitionName
                && alert.AlertHistory.HostName == hostName);
}
```

FILE: AlertCurrentEntity.findByNameAndNoHost.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHost
{
    public static IQueryable<AlertCurrentEntity> findByNameAndNoHost(
        DbContext ctx, long clusterId, string definitionName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ClusterId == clusterId
                && alert.AlertHistory.AlertDefinition.DefinitionName == definitionName
                && alert.AlertHistory.HostName == null);
}
```

FILE: AlertCurrentEntity.findByHostComponent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponent
{
    public static IQueryable<AlertCurrentEntity> findByHostComponent(
        DbContext ctx, string serviceName, string componentName, string hostName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ServiceName == serviceName
                && alert.AlertHistory.ComponentName == componentName
                && alert.AlertHistory.HostName == hostName);
}
```

FILE: AlertCurrentEntity.findByHost.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHost
{
    public static IQueryable<AlertCurrentEntity> findByHost(DbContext ctx, string hostName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.HostName == hostName);
}
```

FILE: AlertCurrentEntity.findByServiceName.cs | CSharpQuery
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

FILE: AlertCurrentEntity.findDisabled.cs | CSharpQuery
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

FILE: AlertDefinitionEntity.findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAll
{
    public static IQueryable<AlertDefinitionEntity> findAll(DbContext ctx)
        => ctx.Set<AlertDefinitionEntity>();
}
```

FILE: AlertDefinitionEntity.findAllInCluster.cs | CSharpQuery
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

FILE: AlertDefinitionEntity.findAllEnabledInCluster.cs | CSharpQuery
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

FILE: AlertDefinitionEntity.findByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByName
{
    public static IQueryable<AlertDefinitionEntity> findByName(
        DbContext ctx, string definitionName, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.DefinitionName == definitionName && ad.ClusterId == clusterId);
}
```

FILE: AlertDefinitionEntity.findByService.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByService
{
    public static IQueryable<AlertDefinitionEntity> findByService(
        DbContext ctx, string serviceName, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ServiceName == serviceName && ad.ClusterId == clusterId);
}
```

FILE: AlertDefinitionEntity.findByServiceAndComponent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponent
{
    public static IQueryable<AlertDefinitionEntity> findByServiceAndComponent(
        DbContext ctx, string serviceName, string componentName, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ServiceName == serviceName
                && ad.ComponentName == componentName
                && ad.ClusterId == clusterId);
}
```

FILE: AlertDefinitionEntity.findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIds
{
    public static IQueryable<AlertDefinitionEntity> findByIds(
        DbContext ctx, IEnumerable<long> definitionIds)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => definitionIds.Contains(ad.DefinitionId));
}
```

FILE: AlertDefinitionEntity.findBySourceType.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceType
{
    public static IQueryable<AlertDefinitionEntity> findBySourceType(
        DbContext ctx, long clusterId, string sourceType)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ClusterId == clusterId && ad.SourceType == sourceType);
}
```

FILE: AlertGroupEntity.findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAll
{
    public static IQueryable<AlertGroupEntity> findAll(DbContext ctx)
        => ctx.Set<AlertGroupEntity>();
}
```

FILE: AlertGroupEntity.findAllInCluster.cs | CSharpQuery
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

FILE: AlertGroupEntity.findByNameInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInCluster
{
    public static IQueryable<AlertGroupEntity> findByNameInCluster(
        DbContext ctx, string groupName, long clusterId)
        => ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.GroupName == groupName && alertGroup.ClusterId == clusterId);
}
```

FILE: AlertGroupEntity.findServiceDefaultGroup.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroup
{
    public static IQueryable<AlertGroupEntity> findServiceDefaultGroup(
        DbContext ctx, long clusterId, string serviceName)
        => ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.ClusterId == clusterId
                && alertGroup.ServiceName == serviceName
                && alertGroup.IsDefault == 1);
}
```

FILE: AlertGroupEntity.findByIds.cs | CSharpQuery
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

FILE: AlertHistoryEntity.findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAll
{
    public static IQueryable<AlertHistoryEntity> findAll(DbContext ctx)
        => ctx.Set<AlertHistoryEntity>();
}
```

FILE: AlertHistoryEntity.findAllInCluster.cs | CSharpQuery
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

FILE: AlertHistoryEntity.findAllInClusterWithState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithState
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterWithState(
        DbContext ctx, long clusterId, IEnumerable<string> alertStates)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertStates.Contains(alertHistory.AlertState));
}
```

FILE: AlertHistoryEntity.findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDates
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterBetweenDates(
        DbContext ctx, long clusterId, long startDate, long endDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp >= startDate
                && alertHistory.AlertTimestamp <= endDate);
}
```

FILE: AlertHistoryEntity.findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDate
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterBeforeDate(
        DbContext ctx, long clusterId, long beforeDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp <= beforeDate);
}
```

FILE: AlertHistoryEntity.findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDate
{
    public static IQueryable<long> findAllIdsInClusterBeforeDate(
        DbContext ctx, long clusterId, long beforeDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp <= beforeDate)
            .Select(alertHistory => alertHistory.AlertId);
}
```

FILE: AlertHistoryEntity.findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDate
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterAfterDate(
        DbContext ctx, long clusterId, long afterDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp >= afterDate);
}
```

FILE: AlertHistoryEntity.findHistoryIdsByDefinitionId.cs | CSharpQuery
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

FILE: AlertNoticeEntity.findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAll
{
    public static IQueryable<AlertNoticeEntity> findAll(DbContext ctx)
        => ctx.Set<AlertNoticeEntity>();
}
```

FILE: AlertNoticeEntity.findByState.cs | CSharpQuery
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

FILE: AlertNoticeEntity.findByUuid.cs | CSharpQuery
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

FILE: AlertNoticeEntity.findByHistoryIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIds
{
    public static IQueryable<AlertNoticeEntity> findByHistoryIds(
        DbContext ctx, IEnumerable<long> historyIds)
        => ctx.Set<AlertNoticeEntity>()
            .Where(notice => historyIds.Contains(notice.HistoryId));
}
```

FILE: AlertTargetEntity.findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAll
{
    public static IQueryable<AlertTargetEntity> findAll(DbContext ctx)
        => ctx.Set<AlertTargetEntity>();
}
```

FILE: AlertTargetEntity.findAllGlobal.cs | CSharpQuery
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

FILE: AlertTargetEntity.findByName.cs | CSharpQuery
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

FILE: AlertTargetEntity.findByIds.cs | CSharpQuery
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
  "model": "Claude, made by Anthropic; the exact version is not stated by the interface and is not known to the model itself",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The tables are read as they exist in the schema {{schema}}; every Table attribute carries Schema = \"{{schema}}\". ambari_sequences is not mapped, because no query reads it and the translation creates no sequence generator.",
    "The translation only reads. The JPA TABLE generators are not translated; the key columns have no identity or default in the DDL, so each key is marked DatabaseGeneratedOption.None and callers must supply key values when they insert.",
    "Column types follow the DDL: BIGINT maps to long, INTEGER to int, SMALLINT to short (the Java Integer and Short fields of SMALLINT columns become short), VARCHAR and TEXT to string. NOT NULL columns map to non-nullable C# members, nullable columns to string? or the nullable value type.",
    "TEXT columns carry TypeName = \"text\" so the store type matches the DDL. The queries compare no TEXT column.",
    "The enum-typed columns (maintenance_state, firmness, scope, source_type, alert_state, notify_state) are String properties, as the input rewrote them; the stored values are the constant names.",
    "A foreign key that the input maps both as a scalar column and as an association (history_id, definition_id, alert_definition_id) is one scalar property; the association uses [ForeignKey] on that scalar. This keeps one mapping per column.",
    "AlertNoticeEntity gained a scalar TargetId property on the target_id column, because the input maps that column only through the association alertTarget and EF Core needs a property for the [ForeignKey] attribute.",
    "AlertTargetEntity.AlertNotices is mapped as the inverse of AlertNoticeEntity.AlertTarget (InverseProperty); the cascade REMOVE of the input is not translated.",
    "AlertCurrentEntity.AlertHistory is the one-to-one association of the input. The input has no inverse navigation, so it is mapped as a reference navigation without an inverse; the UNIQUE constraint of history_id stays in the database.",
    "The many-to-many associations (AlertGroupEntity.alertDefinitions and alertTargets, AlertDefinitionEntity.alertGroups, AlertTargetEntity.alertGroups) and the EAGER fetch of alertTargets are not translated as collections, because EF Core cannot name a join table with attributes alone. The join tables alert_grouping and alert_group_target are instead mapped as the explicit join entities AlertGroupingEntity and AlertGroupTargetEntity, with a composite key ([PrimaryKey]) and reference navigations. No query of the input reads these associations, so the rows returned are unaffected.",
    "The element collection alertStates of AlertTargetEntity is left out, as in the input; alert_target_states is not mapped.",
    "The association clusterEntity and the methods, equality members and side effects of the Java classes are not translated. Only the mapped members are kept; the Java getters and setters that expose the same column are represented by the C# properties.",
    "The EclipseLink query-results-cache hints of findByName are dropped; they change caching, not the rows returned.",
    "The eight queries the input leaves out (three bulk removes of AlertCurrentEntity, one of AlertDefinitionEntity, one of AlertGroupEntity, two of AlertHistoryEntity, one of AlertNoticeEntity) are not translated, as the input's notes state. findByServiceMaster and findByAssociatedDefinition are left out because they cannot be read as values.",
    "Every named query is written in LINQ, so no SQL statement file (role SqlQuery) is needed.",
    "Each query method is named after the local part of its named query and is placed in a static class named after the entity and the query with a dot replaced by an underscore, for example AlertCurrentEntity_findAll; the file name is the entity and the query name joined by a dot, with the .cs extension.",
    "Every query method takes DbContext ctx first, then the source parameters in the order of their first appearance in the JPQL text, with the source names. Parameters bound to an IN list are IEnumerable<string> (alert states, scopes) or IEnumerable<long> (ids); an empty list yields no rows, as an empty IN does not match.",
    "Parameters are non-nullable C# types. A null argument is outside the contract of these methods: JPQL equality with a null parameter matches no row, while EF Core's null semantics can match NULL columns. Callers must pass non-null values, and the IS NULL query findByNameAndNoHost is the one that tests a missing host.",
    "The BETWEEN of findAllInClusterBetweenDates is translated as the inclusive pair of comparisons >= and <=, as JPQL defines BETWEEN.",
    "The ORDER BY clauses are kept (findByState, findHistoryIdsByDefinitionId). The projections of findAllIdsInClusterBeforeDate and findHistoryIdsByDefinitionId return IQueryable<long>.",
    "The entity queries keep EF Core's default change tracking, as the JPA queries keep managed entities; no AsNoTracking is used.",
    "The unique constraints of the DDL and the Java @UniqueConstraint declarations are not expressed as attributes; no query depends on them.",
    "The namespace of every file is org.apache.ambari.server.orm.entities, the namespace of the input; every file carries only the using directives its code uses."
  ]
}
```