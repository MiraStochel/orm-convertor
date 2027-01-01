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

    [Column("maintenance_state")]
    [MaxLength(255)]
    public string? MaintenanceState { get; set; } = "OFF";

    [Column("original_timestamp")]
    public long OriginalTimestamp { get; set; }

    [Column("latest_text")]
    public string? LatestText { get; set; }

    [Column("occurrences")]
    public long Occurrences { get; set; } = 1;

    [Required]
    [Column("firmness")]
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
    [Column("alert_source")]
    public string Source { get; set; } = null!;

    [Column("cluster_id")]
    public long ClusterId { get; set; }

    [Column("component_name")]
    [MaxLength(255)]
    public string? ComponentName { get; set; }

    [Required]
    [Column("definition_name")]
    [MaxLength(255)]
    public string DefinitionName { get; set; } = null!;

    [Column("label")]
    [MaxLength(255)]
    public string? Label { get; set; }

    [Column("help_url")]
    [MaxLength(512)]
    public string? HelpURL { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Column("scope")]
    [MaxLength(255)]
    public string? Scope { get; set; }

    [Column("enabled")]
    public int Enabled { get; set; } = 1;

    [Required]
    [Column("hash")]
    [MaxLength(64)]
    public string Hash { get; set; } = null!;

    [Column("schedule_interval")]
    public int ScheduleInterval { get; set; }

    [Required]
    [Column("service_name")]
    [MaxLength(255)]
    public string ServiceName { get; set; } = null!;

    [Required]
    [Column("source_type")]
    [MaxLength(255)]
    public string SourceType { get; set; } = null!;

    [Column("ignore_host")]
    public int IgnoreHost { get; set; } = 0;

    [Column("repeat_tolerance")]
    public int RepeatTolerance { get; set; } = 1;

    [Column("repeat_tolerance_enabled")]
    public short RepeatToleranceEnabled { get; set; } = 0;

    [NotMapped]
    public ISet<AlertGroupEntity> AlertGroups { get; set; } = new HashSet<AlertGroupEntity>();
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
    [Column("group_name")]
    [MaxLength(255)]
    public string GroupName { get; set; } = null!;

    [Column("is_default")]
    public int IsDefault { get; set; } = 0;

    [Column("service_name")]
    [MaxLength(255)]
    public string? ServiceName { get; set; }

    [NotMapped]
    public ISet<AlertDefinitionEntity> AlertDefinitions { get; set; } = new HashSet<AlertDefinitionEntity>();

    [NotMapped]
    public ISet<AlertTargetEntity> AlertTargets { get; set; } = new HashSet<AlertTargetEntity>();
}
```

FILE: AlertGrouping.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_grouping", Schema = "{{schema}}")]
[PrimaryKey(nameof(GroupId), nameof(DefinitionId))]
public class AlertGrouping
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

FILE: AlertGroupTarget.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_group_target", Schema = "{{schema}}")]
[PrimaryKey(nameof(GroupId), nameof(TargetId))]
public class AlertGroupTarget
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

    [Column("alert_instance")]
    [MaxLength(255)]
    public string? AlertInstance { get; set; }

    [Column("alert_label")]
    [MaxLength(1024)]
    public string? AlertLabel { get; set; }

    [Required]
    [Column("alert_state")]
    [MaxLength(255)]
    public string AlertState { get; set; } = null!;

    [Column("alert_text")]
    public string? AlertText { get; set; }

    [Column("alert_timestamp")]
    public long AlertTimestamp { get; set; }

    [Column("cluster_id")]
    public long ClusterId { get; set; }

    [Column("component_name")]
    [MaxLength(255)]
    public string? ComponentName { get; set; }

    [Column("host_name")]
    [MaxLength(255)]
    public string? HostName { get; set; }

    [Required]
    [Column("service_name")]
    [MaxLength(255)]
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
    [Column("notify_state")]
    [MaxLength(255)]
    public string NotifyState { get; set; } = null!;

    [Required]
    [Column("uuid")]
    [MaxLength(64)]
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

    [Column("description")]
    [MaxLength(1024)]
    public string? Description { get; set; }

    [Required]
    [Column("notification_type")]
    [MaxLength(64)]
    public string NotificationType { get; set; } = null!;

    [Column("properties")]
    public string? Properties { get; set; }

    [Required]
    [Column("target_name")]
    [MaxLength(255)]
    public string TargetName { get; set; } = null!;

    [Column("is_global")]
    public short IsGlobal { get; set; } = 0;

    [Column("is_enabled")]
    public short IsEnabled { get; set; } = 1;

    [NotMapped]
    public ISet<AlertGroupEntity> AlertGroups { get; set; } = new HashSet<AlertGroupEntity>();

    [InverseProperty(nameof(AlertNoticeEntity.AlertTarget))]
    public List<AlertNoticeEntity> AlertNotices { get; set; } = new();
}
```

FILE: AlertCurrentEntity.findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAll
{
    public static IQueryable<AlertCurrentEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertCurrentEntity>();
    }
}
```

FILE: AlertCurrentEntity.findByCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByCluster
{
    public static IQueryable<AlertCurrentEntity> findByCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ClusterId == clusterId);
    }
}
```

FILE: AlertCurrentEntity.findByDefinitionId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionId
{
    public static IQueryable<AlertCurrentEntity> findByDefinitionId(DbContext ctx, long definitionId)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertDefinition.DefinitionId == definitionId);
    }
}
```

FILE: AlertCurrentEntity.findByService.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByService
{
    public static IQueryable<AlertCurrentEntity> findByService(DbContext ctx, long clusterId, string serviceName, List<string?> inlist)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ClusterId == clusterId
                && alert.AlertHistory.ServiceName == serviceName
                && inlist.Contains(alert.AlertHistory.AlertDefinition.Scope));
    }
}
```

FILE: AlertCurrentEntity.findByHostAndName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndName
{
    public static IQueryable<AlertCurrentEntity> findByHostAndName(DbContext ctx, long clusterId, string definitionName, string? hostName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ClusterId == clusterId
                && alert.AlertHistory.AlertDefinition.DefinitionName == definitionName
                && alert.AlertHistory.HostName == hostName);
    }
}
```

FILE: AlertCurrentEntity.findByNameAndNoHost.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHost
{
    public static IQueryable<AlertCurrentEntity> findByNameAndNoHost(DbContext ctx, long clusterId, string definitionName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ClusterId == clusterId
                && alert.AlertHistory.AlertDefinition.DefinitionName == definitionName
                && alert.AlertHistory.HostName == null);
    }
}
```

FILE: AlertCurrentEntity.findByHostComponent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponent
{
    public static IQueryable<AlertCurrentEntity> findByHostComponent(DbContext ctx, string serviceName, string? componentName, string? hostName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ServiceName == serviceName
                && alert.AlertHistory.ComponentName == componentName
                && alert.AlertHistory.HostName == hostName);
    }
}
```

FILE: AlertCurrentEntity.findByHost.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHost
{
    public static IQueryable<AlertCurrentEntity> findByHost(DbContext ctx, string? hostName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.HostName == hostName);
    }
}
```

FILE: AlertCurrentEntity.findByServiceName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceName
{
    public static IQueryable<AlertCurrentEntity> findByServiceName(DbContext ctx, string serviceName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ServiceName == serviceName);
    }
}
```

FILE: AlertCurrentEntity.findDisabled.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabled
{
    public static IQueryable<AlertCurrentEntity> findDisabled(DbContext ctx)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertDefinition.Enabled == 0);
    }
}
```

FILE: AlertDefinitionEntity.findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAll
{
    public static IQueryable<AlertDefinitionEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertDefinitionEntity>();
    }
}
```

FILE: AlertDefinitionEntity.findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInCluster
{
    public static IQueryable<AlertDefinitionEntity> findAllInCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ClusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity.findAllEnabledInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInCluster
{
    public static IQueryable<AlertDefinitionEntity> findAllEnabledInCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ClusterId == clusterId && ad.Enabled == 1);
    }
}
```

FILE: AlertDefinitionEntity.findByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByName
{
    public static IQueryable<AlertDefinitionEntity> findByName(DbContext ctx, string definitionName, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.DefinitionName == definitionName && ad.ClusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity.findByService.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByService
{
    public static IQueryable<AlertDefinitionEntity> findByService(DbContext ctx, string serviceName, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ServiceName == serviceName && ad.ClusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity.findByServiceAndComponent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponent
{
    public static IQueryable<AlertDefinitionEntity> findByServiceAndComponent(DbContext ctx, string serviceName, string? componentName, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ServiceName == serviceName
                && ad.ComponentName == componentName
                && ad.ClusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity.findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIds
{
    public static IQueryable<AlertDefinitionEntity> findByIds(DbContext ctx, List<long> definitionIds)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => definitionIds.Contains(ad.DefinitionId));
    }
}
```

FILE: AlertDefinitionEntity.findBySourceType.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceType
{
    public static IQueryable<AlertDefinitionEntity> findBySourceType(DbContext ctx, long clusterId, string sourceType)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ClusterId == clusterId && ad.SourceType == sourceType);
    }
}
```

FILE: AlertGroupEntity.findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAll
{
    public static IQueryable<AlertGroupEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertGroupEntity>();
    }
}
```

FILE: AlertGroupEntity.findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInCluster
{
    public static IQueryable<AlertGroupEntity> findAllInCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.ClusterId == clusterId);
    }
}
```

FILE: AlertGroupEntity.findByNameInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInCluster
{
    public static IQueryable<AlertGroupEntity> findByNameInCluster(DbContext ctx, string groupName, long clusterId)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.GroupName == groupName && alertGroup.ClusterId == clusterId);
    }
}
```

FILE: AlertGroupEntity.findServiceDefaultGroup.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroup
{
    public static IQueryable<AlertGroupEntity> findServiceDefaultGroup(DbContext ctx, long clusterId, string serviceName)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.ClusterId == clusterId
                && alertGroup.ServiceName == serviceName
                && alertGroup.IsDefault == 1);
    }
}
```

FILE: AlertGroupEntity.findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIds
{
    public static IQueryable<AlertGroupEntity> findByIds(DbContext ctx, List<long> groupIds)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => groupIds.Contains(alertGroup.GroupId));
    }
}
```

FILE: AlertHistoryEntity.findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAll
{
    public static IQueryable<AlertHistoryEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertHistoryEntity>();
    }
}
```

FILE: AlertHistoryEntity.findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInCluster
{
    public static IQueryable<AlertHistoryEntity> findAllInCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId);
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterWithState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithState
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterWithState(DbContext ctx, long clusterId, List<string> alertStates)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertStates.Contains(alertHistory.AlertState));
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDates
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterBetweenDates(DbContext ctx, long clusterId, long startDate, long endDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp >= startDate
                && alertHistory.AlertTimestamp <= endDate);
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDate
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterBeforeDate(DbContext ctx, long clusterId, long beforeDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp <= beforeDate);
    }
}
```

FILE: AlertHistoryEntity.findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDate
{
    public static IQueryable<long> findAllIdsInClusterBeforeDate(DbContext ctx, long clusterId, long beforeDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp <= beforeDate)
            .Select(alertHistory => alertHistory.AlertId);
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDate
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterAfterDate(DbContext ctx, long clusterId, long afterDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp >= afterDate);
    }
}
```

FILE: AlertHistoryEntity.findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionId
{
    public static IQueryable<long> findHistoryIdsByDefinitionId(DbContext ctx, long definitionId)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.AlertDefinitionId == definitionId)
            .OrderBy(alertHistory => alertHistory.AlertId)
            .Select(alertHistory => alertHistory.AlertId);
    }
}
```

FILE: AlertNoticeEntity.findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAll
{
    public static IQueryable<AlertNoticeEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertNoticeEntity>();
    }
}
```

FILE: AlertNoticeEntity.findByState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByState
{
    public static IQueryable<AlertNoticeEntity> findByState(DbContext ctx, string notifyState)
    {
        return ctx.Set<AlertNoticeEntity>()
            .Where(notice => notice.NotifyState == notifyState)
            .OrderBy(notice => notice.NotificationId);
    }
}
```

FILE: AlertNoticeEntity.findByUuid.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuid
{
    public static IQueryable<AlertNoticeEntity> findByUuid(DbContext ctx, string uuid)
    {
        return ctx.Set<AlertNoticeEntity>()
            .Where(notice => notice.Uuid == uuid);
    }
}
```

FILE: AlertNoticeEntity.findByHistoryIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIds
{
    public static IQueryable<AlertNoticeEntity> findByHistoryIds(DbContext ctx, List<long> historyIds)
    {
        return ctx.Set<AlertNoticeEntity>()
            .Where(notice => historyIds.Contains(notice.HistoryId));
    }
}
```

FILE: AlertTargetEntity.findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAll
{
    public static IQueryable<AlertTargetEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertTargetEntity>();
    }
}
```

FILE: AlertTargetEntity.findAllGlobal.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobal
{
    public static IQueryable<AlertTargetEntity> findAllGlobal(DbContext ctx)
    {
        return ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.IsGlobal == 1);
    }
}
```

FILE: AlertTargetEntity.findByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByName
{
    public static IQueryable<AlertTargetEntity> findByName(DbContext ctx, string targetName)
    {
        return ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.TargetName == targetName);
    }
}
```

FILE: AlertTargetEntity.findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIds
{
    public static IQueryable<AlertTargetEntity> findByIds(DbContext ctx, List<long> targetIds)
    {
        return ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => targetIds.Contains(alertTarget.TargetId));
    }
}
```

REPORT:

```json
{
  "model": "Claude, developed by Anthropic (exact model version not determined)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is written as Schema = \"{{schema}}\" in the Table attribute; the join tables alert_grouping and alert_group_target are mapped as the explicit entity classes AlertGrouping and AlertGroupTarget with composite keys via [PrimaryKey].",
    "The TableGenerator sequences (table ambari_sequences) cannot be expressed with attributes and are not mapped; all primary keys use DatabaseGeneratedOption.None, so the application must supply key values on insert.",
    "The many-to-many collections (AlertGroupEntity.alertDefinitions and alertTargets, AlertDefinitionEntity.alertGroups, AlertTargetEntity.alertGroups) are [NotMapped], because attributes cannot redirect EF Core's implicit join table. No named query uses them, so the returned rows are unaffected; the EAGER fetch of alertTargets is not reproduced.",
    "The OneToMany AlertTargetEntity.alertNotices is mapped with InverseProperty to AlertNoticeEntity.AlertTarget; the ManyToOne alertTarget needs a foreign key, so AlertNoticeEntity gets an added TargetId property for column target_id.",
    "Columns declared read-only in the input (insertable = false, updatable = false) are mapped once as the foreign-key property (history_id, definition_id, alert_definition_id); EF Core has no attribute that makes them read-only, so writes are not blocked.",
    "Business methods of the Java classes (equals, hashCode, toString, accessors that only wrap fields, helper methods that maintain both sides of associations, PreRemove hooks, getAlertDefinitionHash) are not translated, because they do not affect mapping or the named queries.",
    "Unique constraints (alert_definition and alert_group unique constraints, unique columns history_id and uuid and target_name) and the unique flag of the one-to-one joins are not declared; no schema is created or validated, and the database enforces them.",
    "The EclipseLink query-results-cache hints of AlertDefinitionEntity.findByName are not translated; EF Core does not cache query results, and the returned rows are the same.",
    "Comparisons of a nullable column with a parameter (hostName, componentName) use EF Core's null-compensating translation under the configured relational null semantics off: a null argument matches rows where the column is NULL. Plain SQL '= NULL' would match none; the translation assumes the EclipseLink query behaves the same way for a null argument.",
    "The IS NULL comparison in findByNameAndNoHost is written as == null and translates to IS NULL.",
    "The BETWEEN of findAllInClusterBetweenDates is translated as an inclusive range with >= and <=, which is the meaning of BETWEEN.",
    "An IN over an empty list yields no rows in EF Core; the behaviour of EclipseLink for an empty list is assumed to match.",
    "Parameters are typed as: Java Long as long (or List<long> for IN lists), Integer as int, Short as short, String as string, and string? where the compared column is nullable. The IN lists of scope use List<string?> because the scope column is nullable.",
    "Lob columns are mapped with the EF Core default (nvarchar(max)) and without MaxLength; other String lengths become MaxLength.",
    "Query methods are named after the simple query name (for example findAll) inside a static class named Entity_query (for example AlertCurrentEntity_findAll); file names follow the pattern Entity.query.cs.",
    "The input package org.apache.ambari.server.orm.entities is kept as the C# namespace of all files.",
    "Queries that order (findByState, findHistoryIdsByDefinitionId) use OrderBy; the other queries have no ordering, as in the input.",
    "Queries that return one column (findAllIdsInClusterBeforeDate, findHistoryIdsByDefinitionId) return IQueryable<long>.",
    "Entity navigations that the input declares as inner joins (required one-to-one and many-to-one) are translated to navigation paths, which EF Core renders as inner joins, as EclipseLink does for the JPQL paths."
  ]
}
```