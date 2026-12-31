FILE: AlertCurrentEntity.cs | CSharpEntity

```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// The AlertCurrentEntity class represents the most recently received alert data for a
/// given instance. This class always has an associated matching AlertHistoryEntity that
/// defines the actual data of the alert.
/// </summary>
[Table("alert_current", Schema = "{{schema}}")]
public class AlertCurrentEntity
{
    [Key]
    [Column("alert_id")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long AlertId { get; set; }

    [Column("history_id")]
    public long HistoryId { get; set; }

    [Column("definition_id")]
    public long DefinitionId { get; set; }

    [Column("latest_timestamp")]
    public long LatestTimestamp { get; set; }

    [Column("maintenance_state")]
    [MaxLength(255)]
    public string MaintenanceState { get; set; } = "OFF";

    [Column("original_timestamp")]
    public long OriginalTimestamp { get; set; }

    [Column("latest_text")]
    public string? LatestText { get; set; }

    /// <summary>
    /// The number of occurrences of this alert in its current state.
    /// </summary>
    [Column("occurrences")]
    public long Occurrences { get; set; } = 1L;

    [Column("firmness")]
    [Required]
    public string Firmness { get; set; } = "HARD";

    /// <summary>
    /// Unidirectional one-to-one association to AlertHistoryEntity.
    /// </summary>
    [ForeignKey(nameof(HistoryId))]
    public AlertHistoryEntity AlertHistory { get; set; } = null!;

    /// <summary>
    /// Unidirectional one-to-one association to AlertDefinitionEntity.
    /// </summary>
    [ForeignKey(nameof(DefinitionId))]
    public AlertDefinitionEntity AlertDefinition { get; set; } = null!;

    public AlertCurrentEntity()
    {
    }
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity

```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// The AlertDefinitionEntity class is used to model an alert that needs to run in the
/// system. Each received alert from an agent will essentially be an instance of this
/// template.
/// </summary>
[Table("alert_definition", Schema = "{{schema}}")]
public class AlertDefinitionEntity
{
    [Key]
    [Column("definition_id")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long DefinitionId { get; set; }

    [Required]
    [Column("alert_source")]
    [MaxLength(32672)]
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
    [MaxLength(32672)]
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
    public int IgnoreHost { get; set; }

    /// <summary>
    /// Indicates how many sequential alerts must be received for a non-OK state change
    /// to be considered correct.
    /// </summary>
    [Column("repeat_tolerance")]
    public int RepeatTolerance { get; set; } = 1;

    /// <summary>
    /// If 1, then the value of RepeatTolerance overrides the global alert tolerance value.
    /// </summary>
    [Column("repeat_tolerance_enabled")]
    public short RepeatToleranceEnabled { get; set; }

    /// <summary>
    /// Bi-directional many-to-many association to AlertGroupEntity (alert_grouping).
    /// </summary>
    public ICollection<AlertGroupEntity> AlertGroups { get; set; } = new HashSet<AlertGroupEntity>();

    public AlertDefinitionEntity()
    {
    }

    public bool GetEnabled() => Enabled != 0;

    public void SetEnabled(bool enabled) => Enabled = enabled ? 1 : 0;

    public bool IsHostIgnored() => IgnoreHost != 0;

    public void SetHostIgnored(bool ignoreHost) => IgnoreHost = ignoreHost ? 1 : 0;

    public bool IsRepeatToleranceEnabled() => RepeatToleranceEnabled != 0;

    public void SetRepeatToleranceEnabled(bool enabled) =>
        RepeatToleranceEnabled = enabled ? (short)1 : (short)0;
}
```

FILE: AlertGroupEntity.cs | CSharpEntity

```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// The AlertGroupEntity class manages the logical groupings of AlertDefinitionEntity
/// in order to easily define what alerts an AlertTargetEntity should be notified on.
/// </summary>
[Table("alert_group", Schema = "{{schema}}")]
public class AlertGroupEntity
{
    [Key]
    [Column("group_id")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long GroupId { get; set; }

    [Column("cluster_id")]
    public long ClusterId { get; set; }

    [Required]
    [Column("group_name")]
    [MaxLength(255)]
    public string GroupName { get; set; } = null!;

    [Column("is_default")]
    public int IsDefault { get; set; }

    [Column("service_name")]
    [MaxLength(255)]
    public string? ServiceName { get; set; }

    /// <summary>
    /// Bi-directional many-to-many association to AlertDefinitionEntity (alert_grouping).
    /// </summary>
    public ICollection<AlertDefinitionEntity> AlertDefinitions { get; set; } = new HashSet<AlertDefinitionEntity>();

    /// <summary>
    /// Many-to-many association to AlertTargetEntity (alert_group_target).
    /// </summary>
    public ICollection<AlertTargetEntity> AlertTargets { get; set; } = new HashSet<AlertTargetEntity>();

    public AlertGroupEntity()
    {
    }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// The AlertHistoryEntity class is an instance of an alert state change that was
/// received. Instances are only stored in the history if there is a state change event.
/// </summary>
[Table("alert_history", Schema = "{{schema}}")]
public class AlertHistoryEntity
{
    [Key]
    [Column("alert_id")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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

    /// <summary>
    /// Unidirectional many-to-one association to AlertDefinitionEntity.
    /// </summary>
    [ForeignKey(nameof(AlertDefinitionId))]
    public AlertDefinitionEntity AlertDefinition { get; set; } = null!;

    public AlertHistoryEntity()
    {
    }

    public int GetAlertDefinitionHash() => AlertDefinition.GetHashCode();
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// The AlertNoticeEntity class represents the need to dispatch a notification to an
/// AlertTargetEntity. These instances are persisted indefinitely for historical reference.
/// </summary>
[Table("alert_notice", Schema = "{{schema}}")]
public class AlertNoticeEntity
{
    [Key]
    [Column("notification_id")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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

    /// <summary>
    /// Bi-directional many-to-one association to AlertHistoryEntity.
    /// </summary>
    [ForeignKey(nameof(HistoryId))]
    public AlertHistoryEntity AlertHistory { get; set; } = null!;

    [Column("target_id")]
    public long TargetId { get; set; }

    /// <summary>
    /// Bi-directional many-to-one association to AlertTargetEntity.
    /// </summary>
    [ForeignKey(nameof(TargetId))]
    public AlertTargetEntity AlertTarget { get; set; } = null!;

    public AlertNoticeEntity()
    {
    }
}
```

FILE: AlertTargetEntity.cs | CSharpEntity

```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// The AlertTargetEntity class represents audience that will receive dispatches when an
/// alert is triggered.
/// </summary>
[Table("alert_target", Schema = "{{schema}}")]
public class AlertTargetEntity
{
    [Key]
    [Column("target_id")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long TargetId { get; set; }

    [Column("description")]
    [MaxLength(1024)]
    public string? Description { get; set; }

    [Required]
    [Column("notification_type")]
    [MaxLength(64)]
    public string NotificationType { get; set; } = null!;

    [Column("properties")]
    [MaxLength(32672)]
    public string? Properties { get; set; }

    [Required]
    [Column("target_name")]
    [MaxLength(255)]
    public string TargetName { get; set; } = null!;

    [Column("is_global")]
    public short IsGlobal { get; set; }

    [Column("is_enabled")]
    public short IsEnabled { get; set; } = 1;

    /// <summary>
    /// Bi-directional many-to-many association to AlertGroupEntity (alert_group_target).
    /// </summary>
    public ICollection<AlertGroupEntity> AlertGroups { get; set; } = new HashSet<AlertGroupEntity>();

    /// <summary>
    /// Bi-directional one-to-many association to AlertNoticeEntity.
    /// </summary>
    public ICollection<AlertNoticeEntity> AlertNotices { get; set; } = new HashSet<AlertNoticeEntity>();

    public AlertTargetEntity()
    {
    }
}
```

FILE: AlertCurrentEntityFindAll.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindAll
{
    // NamedQuery: AlertCurrentEntity.findAll
    public static IQueryable<AlertCurrentEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertCurrentEntity>();
    }
}
```

FILE: AlertCurrentEntityFindByCluster.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByCluster
{
    // NamedQuery: AlertCurrentEntity.findByCluster
    public static IQueryable<AlertCurrentEntity> findByCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ClusterId == clusterId);
    }
}
```

FILE: AlertCurrentEntityFindByDefinitionId.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByDefinitionId
{
    // NamedQuery: AlertCurrentEntity.findByDefinitionId
    public static IQueryable<AlertCurrentEntity> findByDefinitionId(DbContext ctx, long definitionId)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertDefinition.DefinitionId == definitionId);
    }
}
```

FILE: AlertCurrentEntityFindByService.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByService
{
    // NamedQuery: AlertCurrentEntity.findByService
    public static IQueryable<AlertCurrentEntity> findByService(
        DbContext ctx,
        long clusterId,
        string serviceName,
        ICollection<string> inlist)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ClusterId == clusterId
                && alert.AlertHistory.ServiceName == serviceName
                && inlist.Contains(alert.AlertHistory.AlertDefinition.Scope!));
    }
}
```

FILE: AlertCurrentEntityFindByHostAndName.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostAndName
{
    // NamedQuery: AlertCurrentEntity.findByHostAndName
    public static IQueryable<AlertCurrentEntity> findByHostAndName(
        DbContext ctx,
        long clusterId,
        string definitionName,
        string hostName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ClusterId == clusterId
                && alert.AlertHistory.AlertDefinition.DefinitionName == definitionName
                && alert.AlertHistory.HostName == hostName);
    }
}
```

FILE: AlertCurrentEntityFindByNameAndNoHost.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByNameAndNoHost
{
    // NamedQuery: AlertCurrentEntity.findByNameAndNoHost
    public static IQueryable<AlertCurrentEntity> findByNameAndNoHost(
        DbContext ctx,
        long clusterId,
        string definitionName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ClusterId == clusterId
                && alert.AlertHistory.AlertDefinition.DefinitionName == definitionName
                && alert.AlertHistory.HostName == null);
    }
}
```

FILE: AlertCurrentEntityFindByHostComponent.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostComponent
{
    // NamedQuery: AlertCurrentEntity.findByHostComponent
    public static IQueryable<AlertCurrentEntity> findByHostComponent(
        DbContext ctx,
        string serviceName,
        string componentName,
        string hostName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ServiceName == serviceName
                && alert.AlertHistory.ComponentName == componentName
                && alert.AlertHistory.HostName == hostName);
    }
}
```

FILE: AlertCurrentEntityFindByHost.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHost
{
    // NamedQuery: AlertCurrentEntity.findByHost
    public static IQueryable<AlertCurrentEntity> findByHost(DbContext ctx, string hostName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.HostName == hostName);
    }
}
```

FILE: AlertCurrentEntityFindByServiceName.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceName
{
    // NamedQuery: AlertCurrentEntity.findByServiceName
    public static IQueryable<AlertCurrentEntity> findByServiceName(DbContext ctx, string serviceName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ServiceName == serviceName);
    }
}
```

FILE: AlertCurrentEntityFindDisabled.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindDisabled
{
    // NamedQuery: AlertCurrentEntity.findDisabled
    public static IQueryable<AlertCurrentEntity> findDisabled(DbContext ctx)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertDefinition.Enabled == 0);
    }
}
```

FILE: AlertDefinitionEntityFindAll.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAll
{
    // NamedQuery: AlertDefinitionEntity.findAll
    public static IQueryable<AlertDefinitionEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertDefinitionEntity>();
    }
}
```

FILE: AlertDefinitionEntityFindAllInCluster.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllInCluster
{
    // NamedQuery: AlertDefinitionEntity.findAllInCluster
    public static IQueryable<AlertDefinitionEntity> findAllInCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ClusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntityFindAllEnabledInCluster.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllEnabledInCluster
{
    // NamedQuery: AlertDefinitionEntity.findAllEnabledInCluster
    public static IQueryable<AlertDefinitionEntity> findAllEnabledInCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ClusterId == clusterId && ad.Enabled == 1);
    }
}
```

FILE: AlertDefinitionEntityFindByName.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByName
{
    // NamedQuery: AlertDefinitionEntity.findByName
    public static IQueryable<AlertDefinitionEntity> findByName(
        DbContext ctx,
        string definitionName,
        long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.DefinitionName == definitionName && ad.ClusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntityFindByService.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByService
{
    // NamedQuery: AlertDefinitionEntity.findByService
    public static IQueryable<AlertDefinitionEntity> findByService(
        DbContext ctx,
        string serviceName,
        long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ServiceName == serviceName && ad.ClusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponent.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceAndComponent
{
    // NamedQuery: AlertDefinitionEntity.findByServiceAndComponent
    public static IQueryable<AlertDefinitionEntity> findByServiceAndComponent(
        DbContext ctx,
        string serviceName,
        string componentName,
        long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ServiceName == serviceName
                && ad.ComponentName == componentName
                && ad.ClusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntityFindByIds.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByIds
{
    // NamedQuery: AlertDefinitionEntity.findByIds
    public static IQueryable<AlertDefinitionEntity> findByIds(DbContext ctx, ICollection<long> definitionIds)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => definitionIds.Contains(ad.DefinitionId));
    }
}
```

FILE: AlertDefinitionEntityFindBySourceType.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindBySourceType
{
    // NamedQuery: AlertDefinitionEntity.findBySourceType
    public static IQueryable<AlertDefinitionEntity> findBySourceType(
        DbContext ctx,
        long clusterId,
        string sourceType)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ClusterId == clusterId && ad.SourceType == sourceType);
    }
}
```

FILE: AlertGroupEntityFindAll.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAll
{
    // NamedQuery: AlertGroupEntity.findAll
    public static IQueryable<AlertGroupEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertGroupEntity>();
    }
}
```

FILE: AlertGroupEntityFindAllInCluster.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllInCluster
{
    // NamedQuery: AlertGroupEntity.findAllInCluster
    public static IQueryable<AlertGroupEntity> findAllInCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.ClusterId == clusterId);
    }
}
```

FILE: AlertGroupEntityFindByNameInCluster.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByNameInCluster
{
    // NamedQuery: AlertGroupEntity.findByNameInCluster
    public static IQueryable<AlertGroupEntity> findByNameInCluster(
        DbContext ctx,
        string groupName,
        long clusterId)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.GroupName == groupName && alertGroup.ClusterId == clusterId);
    }
}
```

FILE: AlertGroupEntityFindServiceDefaultGroup.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindServiceDefaultGroup
{
    // NamedQuery: AlertGroupEntity.findServiceDefaultGroup
    public static IQueryable<AlertGroupEntity> findServiceDefaultGroup(
        DbContext ctx,
        long clusterId,
        string serviceName)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.ClusterId == clusterId
                && alertGroup.ServiceName == serviceName
                && alertGroup.IsDefault == 1);
    }
}
```

FILE: AlertGroupEntityFindByIds.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByIds
{
    // NamedQuery: AlertGroupEntity.findByIds
    public static IQueryable<AlertGroupEntity> findByIds(DbContext ctx, ICollection<long> groupIds)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => groupIds.Contains(alertGroup.GroupId));
    }
}
```

FILE: AlertHistoryEntityFindAll.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAll
{
    // NamedQuery: AlertHistoryEntity.findAll
    public static IQueryable<AlertHistoryEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertHistoryEntity>();
    }
}
```

FILE: AlertHistoryEntityFindAllInCluster.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInCluster
{
    // NamedQuery: AlertHistoryEntity.findAllInCluster
    public static IQueryable<AlertHistoryEntity> findAllInCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId);
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterWithState.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterWithState
{
    // NamedQuery: AlertHistoryEntity.findAllInClusterWithState
    public static IQueryable<AlertHistoryEntity> findAllInClusterWithState(
        DbContext ctx,
        long clusterId,
        ICollection<string> alertStates)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertStates.Contains(alertHistory.AlertState));
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDates.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBetweenDates
{
    // NamedQuery: AlertHistoryEntity.findAllInClusterBetweenDates
    public static IQueryable<AlertHistoryEntity> findAllInClusterBetweenDates(
        DbContext ctx,
        long clusterId,
        long startDate,
        long endDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp >= startDate
                && alertHistory.AlertTimestamp <= endDate);
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBeforeDate
{
    // NamedQuery: AlertHistoryEntity.findAllInClusterBeforeDate
    public static IQueryable<AlertHistoryEntity> findAllInClusterBeforeDate(
        DbContext ctx,
        long clusterId,
        long beforeDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp <= beforeDate);
    }
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllIdsInClusterBeforeDate
{
    // NamedQuery: AlertHistoryEntity.findAllIdsInClusterBeforeDate
    public static IQueryable<long> findAllIdsInClusterBeforeDate(
        DbContext ctx,
        long clusterId,
        long beforeDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp <= beforeDate)
            .Select(alertHistory => alertHistory.AlertId);
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterAfterDate
{
    // NamedQuery: AlertHistoryEntity.findAllInClusterAfterDate
    public static IQueryable<AlertHistoryEntity> findAllInClusterAfterDate(
        DbContext ctx,
        long clusterId,
        long afterDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp >= afterDate);
    }
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindHistoryIdsByDefinitionId
{
    // NamedQuery: AlertHistoryEntity.findHistoryIdsByDefinitionId
    public static IQueryable<long> findHistoryIdsByDefinitionId(DbContext ctx, long definitionId)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.AlertDefinitionId == definitionId)
            .OrderBy(alertHistory => alertHistory.AlertId)
            .Select(alertHistory => alertHistory.AlertId);
    }
}
```

FILE: AlertNoticeEntityFindAll.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindAll
{
    // NamedQuery: AlertNoticeEntity.findAll
    public static IQueryable<AlertNoticeEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertNoticeEntity>();
    }
}
```

FILE: AlertNoticeEntityFindByState.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByState
{
    // NamedQuery: AlertNoticeEntity.findByState
    public static IQueryable<AlertNoticeEntity> findByState(DbContext ctx, string notifyState)
    {
        return ctx.Set<AlertNoticeEntity>()
            .Where(notice => notice.NotifyState == notifyState)
            .OrderBy(notice => notice.NotificationId);
    }
}
```

FILE: AlertNoticeEntityFindByUuid.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByUuid
{
    // NamedQuery: AlertNoticeEntity.findByUuid
    public static IQueryable<AlertNoticeEntity> findByUuid(DbContext ctx, string uuid)
    {
        return ctx.Set<AlertNoticeEntity>()
            .Where(notice => notice.Uuid == uuid);
    }
}
```

FILE: AlertNoticeEntityFindByHistoryIds.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByHistoryIds
{
    // NamedQuery: AlertNoticeEntity.findByHistoryIds
    public static IQueryable<AlertNoticeEntity> findByHistoryIds(DbContext ctx, ICollection<long> historyIds)
    {
        return ctx.Set<AlertNoticeEntity>()
            .Where(notice => historyIds.Contains(notice.HistoryId));
    }
}
```

FILE: AlertTargetEntityFindAll.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAll
{
    // NamedQuery: AlertTargetEntity.findAll
    public static IQueryable<AlertTargetEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertTargetEntity>();
    }
}
```

FILE: AlertTargetEntityFindAllGlobal.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllGlobal
{
    // NamedQuery: AlertTargetEntity.findAllGlobal
    public static IQueryable<AlertTargetEntity> findAllGlobal(DbContext ctx)
    {
        return ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.IsGlobal == 1);
    }
}
```

FILE: AlertTargetEntityFindByName.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByName
{
    // NamedQuery: AlertTargetEntity.findByName
    public static IQueryable<AlertTargetEntity> findByName(DbContext ctx, string targetName)
    {
        return ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.TargetName == targetName);
    }
}
```

FILE: AlertTargetEntityFindByIds.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByIds
{
    // NamedQuery: AlertTargetEntity.findByIds
    public static IQueryable<AlertTargetEntity> findByIds(DbContext ctx, ICollection<long> targetIds)
    {
        return ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => targetIds.Contains(alertTarget.TargetId));
    }
}
```

REPORT:

```json
{
  "model": "Not stated to me in this conversation: I am the AI assistant that produced this answer, and no model name or version was supplied to me.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the input package org.apache.ambari.server.orm.entities was kept verbatim as the C# file-scoped namespace, so entity and query files see each other without extra using directives.",
    "Property names: the Java fields/bean properties were rendered as C# properties in PascalCase (alertId -> AlertId, helpURL -> HelpURL, uuid -> Uuid). Query method names (findAll, findByCluster, ...) and parameter names (clusterId, inlist, historyIds, ...) were kept exactly as the named queries and JPQL parameters give them, because rule 5 asks for the input spellings.",
    "Schema: every table is written as [Table(\"<table>\", Schema = \"{{schema}}\")]. This assumes TableAttribute has a Schema property that EF Core reads; if the referenced TableAttribute has no Schema, the equivalent spelling is [Table(\"{{schema}}.<table>\")].",
    "Column names come from [Column(...)], lengths from [MaxLength(...)] where the input declares one, and nullability from the CLR type plus [Required] where the input has nullable = false. No [Column(TypeName)] is set for the physical TEXT columns; EF Core maps string as nvarchar/nvarchar(max), which SQL Server converts implicitly to text on write and reads back as string.",
    "Keys: the JPA @TableGenerator (ambari_sequences) has no EF Core annotation equivalent, so each key is mapped with [DatabaseGenerated(DatabaseGeneratedOption.None)] - the value is supplied by the application, as with the table generator. The ambari_sequences table has no entity in the input and is not mapped.",
    "alert_target_states appears in the database script but no input file maps it, so it is not mapped; the input's commented-out alert-state element collection was likewise not mapped.",
    "The JPA pattern of an association plus a second scalar property mapped to the same column with insertable = false / updatable = false (AlertCurrentEntity.historyId/definitionId, AlertHistoryEntity.alertDefinitionId, AlertNoticeEntity.historyId) is collapsed into one scalar FK property plus a navigation with [ForeignKey(...)], because EF Core cannot map two properties to one column. Consequence: those FK columns are updatable in EF Core, whereas EclipseLink made them read-only.",
    "AlertNoticeEntity has a scalar TargetId property mapped to target_id that the input does not declare as a field: EF Core has no annotation for the column name of a shadow foreign key, and a shadow FK would have been mapped to a column that does not exist, which would break the auto-included join on AlertTarget. AlertTargetEntity.AlertNotices is the inverse of AlertNoticeEntity.AlertTarget.",
    "The many-to-many associations (alert_grouping for AlertDefinitionEntity.AlertGroups / AlertGroupEntity.AlertDefinitions, alert_group_target for AlertGroupEntity.AlertTargets / AlertTargetEntity.AlertGroups) are mapped as EF Core skip navigations, which need no annotation. EF Core names the join tables of skip navigations itself and there is no annotation for that name, so the physical tables alert_grouping and alert_group_target are not mapped under those names; no translated query touches them. Eager fetching of AlertGroupEntity.AlertTargets (FetchType.EAGER in JPA) is not reproduced, since the caller adds no lazy-loading proxies and EF Core does not eagerly load collection navigations without them.",
    "Unique constraints (uni_alert_def_name, uni_alert_group_name, unique target_name, unique uuid, unique history_id), the query-results-cache hints of AlertDefinitionEntity.findByName, and cascade/delete semantics have no data-annotation equivalent, so they are not expressed.",
    "Java wrapper types over NOT NULL columns (Long/Integer/Short) became non-nullable long/int/short; nullable columns became nullable CLR types. Flag columns mapped from smallint stay int/short as in the input; SQL Server reads and writes those without loss.",
    "Behaviour-only members were dropped because they carry no mapping or query semantics: equals, hashCode, toString, preRemove, the protected add/removeAlertGroup / addAlertDefinition / removeAlertDefinition / addAlertTarget / removeAlertTarget / addAlertNotice helpers, the collection-synchronising setters, and AlertCurrentEntity.SetAlertHistory / AlertNoticeEntity.SetAlertHistory / SetAlertTarget. The boolean accessors whose name would collide with the mapped property of the same column were dropped too (AlertGroupEntity.isDefault/isDefault, AlertTargetEntity.isGlobal/isEnabled/isEnabled, AlertTargetEntity.setEnabled); those that do not collide were kept (AlertDefinitionEntity.GetEnabled/SetEnabled/IsHostIgnored/SetHostIgnored/IsRepeatToleranceEnabled/SetRepeatToleranceEnabled, AlertHistoryEntity.GetAlertDefinitionHash).",
    "JPQL 'IN :param' parameters are typed as ICollection<T> (ICollection<string> inlist, ICollection<string> alertStates, ICollection<long> definitionIds/groupIds/targetIds/historyIds) and translated with Contains; BETWEEN was translated as an inclusive >= / <= pair on the BIGINT timestamp columns.",
    "No SqlQuery files were produced: every named query was translated to LINQ, so no raw SQL is needed. No AsNoTracking was applied, because the caller's context tracks entities."
  ]
}
```