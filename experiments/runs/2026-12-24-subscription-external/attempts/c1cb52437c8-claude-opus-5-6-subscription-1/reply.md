FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements.  See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership.  The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// The most recently received alert data for a given instance. It always has an
/// associated <see cref="AlertHistoryEntity"/> that defines the actual data of the alert.
/// </summary>
[Table("alert_current", Schema = "{{schema}}")]
public class AlertCurrentEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("alert_id")]
    public long alertId { get; set; }

    [Column("history_id")]
    public long historyId { get; set; }

    [Column("definition_id")]
    public long definitionId { get; set; }

    [Column("latest_timestamp")]
    public long latestTimestamp { get; set; }

    [Column("maintenance_state", TypeName = "varchar(255)")]
    public string maintenanceState { get; set; } = "OFF";

    [Column("original_timestamp")]
    public long originalTimestamp { get; set; }

    [Column("latest_text", TypeName = "text")]
    public string? latestText { get; set; }

    /// <summary>The number of occurrences of this alert in its current state.</summary>
    [Column("occurrences")]
    public long occurrences { get; set; } = 1;

    [Column("firmness", TypeName = "varchar(255)")]
    public string firmness { get; set; } = "HARD";

    [ForeignKey(nameof(historyId))]
    public AlertHistoryEntity alertHistory { get; set; } = null!;

    [ForeignKey(nameof(definitionId))]
    public AlertDefinitionEntity alertDefinition { get; set; } = null!;

    /// <summary>
    /// Sets the associated history entry and updates the fields of this alert with those of the entry.
    /// </summary>
    public void setAlertHistory(AlertHistoryEntity alertHistory)
    {
        this.alertHistory = alertHistory;
        historyId = alertHistory.alertId;
        alertDefinition = alertHistory.alertDefinition;
        definitionId = alertHistory.alertDefinitionId;
        latestText = alertHistory.alertText;
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is null || GetType() != obj.GetType())
        {
            return false;
        }

        var that = (AlertCurrentEntity)obj;
        return alertId == that.alertId && Equals(alertHistory, that.alertHistory);
    }

    public override int GetHashCode() => HashCode.Combine(alertId, alertHistory);

    public override string ToString()
    {
        var text = "AlertCurrentEntity{alertId=" + alertId;
        if (alertDefinition is not null)
        {
            text += ", name=" + alertDefinition.definitionName;
        }

        if (alertHistory is not null)
        {
            text += ", state=" + alertHistory.alertState;
        }

        return text + ", latestTimestamp=" + latestTimestamp + "}";
    }
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements.  See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership.  The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Models an alert that needs to run in the system. Each alert received from an
/// agent is essentially an instance of this template.
/// </summary>
[Table("alert_definition", Schema = "{{schema}}")]
public class AlertDefinitionEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("definition_id")]
    public long definitionId { get; set; }

    [Column("alert_source", TypeName = "text")]
    public string source { get; set; } = null!;

    [Column("cluster_id")]
    public long clusterId { get; set; }

    [Column("component_name", TypeName = "varchar(255)")]
    public string? componentName { get; set; }

    [Column("definition_name", TypeName = "varchar(255)")]
    public string definitionName { get; set; } = null!;

    [Column("label", TypeName = "varchar(255)")]
    public string? label { get; set; }

    [Column("help_url", TypeName = "varchar(512)")]
    public string? helpURL { get; set; }

    [Column("description", TypeName = "text")]
    public string? description { get; set; }

    [Column("scope", TypeName = "varchar(255)")]
    public string scope { get; set; } = null!;

    [Column("enabled")]
    public short enabled { get; set; } = 1;

    [Column("hash", TypeName = "varchar(64)")]
    public string hash { get; set; } = null!;

    [Column("schedule_interval")]
    public int scheduleInterval { get; set; }

    [Column("service_name", TypeName = "varchar(255)")]
    public string serviceName { get; set; } = null!;

    [Column("source_type", TypeName = "varchar(255)")]
    public string sourceType { get; set; } = null!;

    [Column("ignore_host")]
    public short ignoreHost { get; set; }

    /// <summary>
    /// How many sequential alerts must be received for a non-OK state change to be considered correct.
    /// </summary>
    [Column("repeat_tolerance")]
    public int repeatTolerance { get; set; } = 1;

    /// <summary>
    /// If 1, <see cref="repeatTolerance"/> overrides the global alert tolerance value.
    /// </summary>
    [Column("repeat_tolerance_enabled")]
    public short repeatToleranceEnabled { get; set; }

    /// <summary>The rows of the join table alert_grouping that belong to this definition.</summary>
    public ICollection<AlertGroupingEntity> alertGroupings { get; set; } = new List<AlertGroupingEntity>();

    /// <summary>The groups of this definition, read through <see cref="alertGroupings"/>.</summary>
    [NotMapped]
    public IEnumerable<AlertGroupEntity> alertGroups => alertGroupings.Select(grouping => grouping.alertGroup);

    public bool getEnabled() => enabled != 0;

    public void setEnabled(bool enabled) => this.enabled = enabled ? (short)1 : (short)0;

    public bool isHostIgnored() => ignoreHost != 0;

    public void setHostIgnored(bool ignoreHost) => this.ignoreHost = ignoreHost ? (short)1 : (short)0;

    public bool isRepeatToleranceEnabled() => repeatToleranceEnabled != 0;

    public void setRepeatToleranceEnabled(bool enabled) => repeatToleranceEnabled = enabled ? (short)1 : (short)0;

    /// <summary>
    /// Removes the relationship between this definition and its groups; to be called before the entity is removed.
    /// </summary>
    public void preRemove()
    {
        foreach (var group in alertGroups.ToList())
        {
            group.removeAlertDefinition(this);
        }
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is null || GetType() != obj.GetType())
        {
            return false;
        }

        var that = (AlertDefinitionEntity)obj;

        // use the unique ID if it exists
        if (definitionId != 0)
        {
            return definitionId == that.definitionId;
        }

        return definitionId == that.definitionId
            && clusterId == that.clusterId
            && definitionName == that.definitionName;
    }

    public override int GetHashCode() =>
        definitionId != 0
            ? definitionId.GetHashCode()
            : HashCode.Combine(definitionId, clusterId, definitionName);

    public override string ToString() =>
        "AlertDefinitionEntity{id=" + definitionId
        + ", name=" + definitionName
        + ", serviceName=" + serviceName
        + ", componentName=" + componentName
        + ", enabled=" + enabled
        + ", hash=" + hash
        + "}";
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements.  See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership.  The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Manages the logical groupings of <see cref="AlertDefinitionEntity"/>s in order to
/// define what alerts an <see cref="AlertTargetEntity"/> should be notified on.
/// </summary>
[Table("alert_group", Schema = "{{schema}}")]
public class AlertGroupEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("group_id")]
    public long groupId { get; set; }

    [Column("cluster_id")]
    public long clusterId { get; set; }

    [Column("group_name", TypeName = "varchar(255)")]
    public string groupName { get; set; } = null!;

    [Column("is_default")]
    public short isDefault { get; set; }

    [Column("service_name", TypeName = "varchar(255)")]
    public string? serviceName { get; set; }

    /// <summary>The rows of the join table alert_grouping that belong to this group.</summary>
    public ICollection<AlertGroupingEntity> alertGroupings { get; set; } = new List<AlertGroupingEntity>();

    /// <summary>The rows of the join table alert_group_target that belong to this group.</summary>
    public ICollection<AlertGroupTargetEntity> alertGroupTargets { get; set; } = new List<AlertGroupTargetEntity>();

    /// <summary>The definitions of this group, read through <see cref="alertGroupings"/>.</summary>
    [NotMapped]
    public IEnumerable<AlertDefinitionEntity> alertDefinitions =>
        alertGroupings.Select(grouping => grouping.alertDefinition);

    /// <summary>The targets of this group, read through <see cref="alertGroupTargets"/>.</summary>
    [NotMapped]
    public IEnumerable<AlertTargetEntity> alertTargets =>
        alertGroupTargets.Select(groupTarget => groupTarget.alertTarget);

    public bool getDefault() => isDefault != 0;

    public void setDefault(bool isDefault) => this.isDefault = isDefault ? (short)1 : (short)0;

    public void addAlertDefinition(AlertDefinitionEntity definition)
    {
        if (alertGroupings.Any(grouping => Equals(grouping.alertDefinition, definition)))
        {
            return;
        }

        var added = new AlertGroupingEntity
        {
            groupId = groupId,
            definitionId = definition.definitionId,
            alertGroup = this,
            alertDefinition = definition
        };
        alertGroupings.Add(added);
        definition.alertGroupings.Add(added);
    }

    public void removeAlertDefinition(AlertDefinitionEntity definition)
    {
        foreach (var removed in alertGroupings.Where(grouping => Equals(grouping.alertDefinition, definition)).ToList())
        {
            alertGroupings.Remove(removed);
            definition.alertGroupings.Remove(removed);
        }
    }

    public void addAlertTarget(AlertTargetEntity alertTarget)
    {
        if (alertGroupTargets.Any(groupTarget => Equals(groupTarget.alertTarget, alertTarget)))
        {
            return;
        }

        var added = new AlertGroupTargetEntity
        {
            groupId = groupId,
            targetId = alertTarget.targetId,
            alertGroup = this,
            alertTarget = alertTarget
        };
        alertGroupTargets.Add(added);
        alertTarget.alertGroupTargets.Add(added);
    }

    public void removeAlertTarget(AlertTargetEntity alertTarget)
    {
        foreach (var removed in alertGroupTargets.Where(groupTarget => Equals(groupTarget.alertTarget, alertTarget)).ToList())
        {
            alertGroupTargets.Remove(removed);
            alertTarget.alertGroupTargets.Remove(removed);
        }
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is null || GetType() != obj.GetType())
        {
            return false;
        }

        var that = (AlertGroupEntity)obj;

        // use the unique ID if it exists
        if (groupId != 0)
        {
            return groupId == that.groupId;
        }

        return groupId == that.groupId
            && clusterId == that.clusterId
            && groupName == that.groupName
            && serviceName == that.serviceName;
    }

    public override int GetHashCode() =>
        groupId != 0
            ? groupId.GetHashCode()
            : HashCode.Combine(groupId, clusterId, groupName, serviceName);

    public override string ToString() =>
        "AlertGroupEntity{id=" + groupId + ", name=" + groupName + ", default=" + isDefault + "}";
}
```

FILE: AlertGroupingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// A row of the join table between <see cref="AlertGroupEntity"/> and <see cref="AlertDefinitionEntity"/>.
/// </summary>
[Table("alert_grouping", Schema = "{{schema}}")]
[PrimaryKey(nameof(groupId), nameof(definitionId))]
public class AlertGroupingEntity
{
    [Column("group_id")]
    public long groupId { get; set; }

    [Column("definition_id")]
    public long definitionId { get; set; }

    [ForeignKey(nameof(groupId))]
    [InverseProperty(nameof(AlertGroupEntity.alertGroupings))]
    public AlertGroupEntity alertGroup { get; set; } = null!;

    [ForeignKey(nameof(definitionId))]
    [InverseProperty(nameof(AlertDefinitionEntity.alertGroupings))]
    public AlertDefinitionEntity alertDefinition { get; set; } = null!;
}
```

FILE: AlertGroupTargetEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// A row of the join table between <see cref="AlertGroupEntity"/> and <see cref="AlertTargetEntity"/>.
/// </summary>
[Table("alert_group_target", Schema = "{{schema}}")]
[PrimaryKey(nameof(groupId), nameof(targetId))]
public class AlertGroupTargetEntity
{
    [Column("group_id")]
    public long groupId { get; set; }

    [Column("target_id")]
    public long targetId { get; set; }

    [ForeignKey(nameof(groupId))]
    [InverseProperty(nameof(AlertGroupEntity.alertGroupTargets))]
    public AlertGroupEntity alertGroup { get; set; } = null!;

    [ForeignKey(nameof(targetId))]
    [InverseProperty(nameof(AlertTargetEntity.alertGroupTargets))]
    public AlertTargetEntity alertTarget { get; set; } = null!;
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements.  See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership.  The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// An instance of an alert state change that was received. Instances are only
/// stored in the history if there is a state change event.
/// </summary>
[Table("alert_history", Schema = "{{schema}}")]
public class AlertHistoryEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("alert_id")]
    public long alertId { get; set; }

    [Column("alert_instance", TypeName = "varchar(255)")]
    public string? alertInstance { get; set; }

    [Column("alert_label", TypeName = "varchar(1024)")]
    public string? alertLabel { get; set; }

    [Column("alert_state", TypeName = "varchar(255)")]
    public string alertState { get; set; } = null!;

    [Column("alert_text", TypeName = "text")]
    public string? alertText { get; set; }

    /// <summary>The time the alert was received, in milliseconds since the UNIX epoch, in UTC.</summary>
    [Column("alert_timestamp")]
    public long alertTimestamp { get; set; }

    [Column("cluster_id")]
    public long clusterId { get; set; }

    [Column("component_name", TypeName = "varchar(255)")]
    public string? componentName { get; set; }

    [Column("host_name", TypeName = "varchar(255)")]
    public string? hostName { get; set; }

    [Column("service_name", TypeName = "varchar(255)")]
    public string serviceName { get; set; } = null!;

    [ForeignKey(nameof(alertDefinitionId))]
    public AlertDefinitionEntity alertDefinition { get; set; } = null!;

    [Column("alert_definition_id")]
    public long alertDefinitionId { get; set; }

    /// <summary>Sets the associated alert definition together with its ID.</summary>
    public void setAlertDefinition(AlertDefinitionEntity alertDefinition)
    {
        this.alertDefinition = alertDefinition;
        alertDefinitionId = alertDefinition.definitionId;
    }

    public int getAlertDefinitionHash() => alertDefinition.GetHashCode();

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is null || GetType() != obj.GetType())
        {
            return false;
        }

        var that = (AlertHistoryEntity)obj;

        // use the unique ID if it exists
        if (alertId != 0)
        {
            return alertId == that.alertId;
        }

        return alertId == that.alertId
            && clusterId == that.clusterId
            && alertInstance == that.alertInstance
            && alertLabel == that.alertLabel
            && alertState == that.alertState
            && alertText == that.alertText
            && alertTimestamp == that.alertTimestamp
            && serviceName == that.serviceName
            && componentName == that.componentName
            && hostName == that.hostName
            && Equals(alertDefinition, that.alertDefinition);
    }

    public override int GetHashCode()
    {
        // use the unique ID if it exists
        if (alertId != 0)
        {
            return alertId.GetHashCode();
        }

        var hash = new HashCode();
        hash.Add(alertId);
        hash.Add(clusterId);
        hash.Add(alertInstance);
        hash.Add(alertLabel);
        hash.Add(alertState);
        hash.Add(alertText);
        hash.Add(alertTimestamp);
        hash.Add(serviceName);
        hash.Add(componentName);
        hash.Add(hostName);
        hash.Add(alertDefinition);
        return hash.ToHashCode();
    }

    public override string ToString() =>
        "AlertHistoryEntity{id=" + alertId
        + ", serviceName=" + serviceName
        + ", componentName=" + componentName
        + ", state=" + alertState
        + ", label=" + alertLabel
        + "}";
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements.  See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership.  The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Represents the need to dispatch a notification to an <see cref="AlertTargetEntity"/>.
/// These instances are persisted indefinitely for historical reference.
/// </summary>
[Table("alert_notice", Schema = "{{schema}}")]
public class AlertNoticeEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("notification_id")]
    public long notificationId { get; set; }

    [Column("notify_state", TypeName = "varchar(255)")]
    public string notifyState { get; set; } = null!;

    [Column("uuid", TypeName = "varchar(64)")]
    public string uuid { get; set; } = null!;

    [ForeignKey(nameof(historyId))]
    public AlertHistoryEntity alertHistory { get; set; } = null!;

    [Column("history_id")]
    public long historyId { get; set; }

    /// <summary>The foreign key of <see cref="alertTarget"/>.</summary>
    [Column("target_id")]
    public long targetId { get; set; }

    [ForeignKey(nameof(targetId))]
    [InverseProperty(nameof(AlertTargetEntity.alertNotices))]
    public AlertTargetEntity alertTarget { get; set; } = null!;

    /// <summary>Sets the associated history entry together with its ID.</summary>
    public void setAlertHistory(AlertHistoryEntity alertHistory)
    {
        this.alertHistory = alertHistory;
        historyId = alertHistory.alertId;
    }

    /// <summary>Sets the intended audience and adds this notice to the notices of the target.</summary>
    public void setAlertTarget(AlertTargetEntity alertTarget)
    {
        this.alertTarget = alertTarget;
        targetId = alertTarget.targetId;
        alertTarget.alertNotices.Add(this);
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is null || GetType() != obj.GetType())
        {
            return false;
        }

        return uuid == ((AlertNoticeEntity)obj).uuid;
    }

    public override int GetHashCode() => uuid is null ? 0 : uuid.GetHashCode();
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements.  See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership.  The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Represents the audience that will receive dispatches when an alert is triggered.
/// </summary>
[Table("alert_target", Schema = "{{schema}}")]
public class AlertTargetEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("target_id")]
    public long targetId { get; set; }

    [Column("description", TypeName = "varchar(1024)")]
    public string? description { get; set; }

    [Column("notification_type", TypeName = "varchar(64)")]
    public string notificationType { get; set; } = null!;

    [Column("properties", TypeName = "text")]
    public string? properties { get; set; }

    [Column("target_name", TypeName = "varchar(255)")]
    public string targetName { get; set; } = null!;

    [Column("is_global")]
    public short isGlobal { get; set; }

    [Column("is_enabled")]
    public short isEnabled { get; set; } = 1;

    /// <summary>The rows of the join table alert_group_target that belong to this target.</summary>
    public ICollection<AlertGroupTargetEntity> alertGroupTargets { get; set; } = new List<AlertGroupTargetEntity>();

    /// <summary>The groups of this target, read through <see cref="alertGroupTargets"/>.</summary>
    [NotMapped]
    public IEnumerable<AlertGroupEntity> alertGroups =>
        alertGroupTargets.Select(groupTarget => groupTarget.alertGroup);

    public ICollection<AlertNoticeEntity> alertNotices { get; set; } = new List<AlertNoticeEntity>();

    public bool getGlobal() => isGlobal != 0;

    public void setGlobal(bool isGlobal) => this.isGlobal = isGlobal ? (short)1 : (short)0;

    public bool getEnabled() => isEnabled != 0;

    public void setEnabled(bool isEnabled) => this.isEnabled = isEnabled ? (short)1 : (short)0;

    /// <summary>
    /// Removes the relationship between this target and its groups; to be called before the entity is removed.
    /// </summary>
    public void preRemove()
    {
        foreach (var group in alertGroups.ToList())
        {
            group.removeAlertTarget(this);
        }
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is null || GetType() != obj.GetType())
        {
            return false;
        }

        var that = (AlertTargetEntity)obj;

        // use the unique ID if it exists
        if (targetId != 0)
        {
            return targetId == that.targetId;
        }

        return targetId == that.targetId
            && targetName == that.targetName
            && notificationType == that.notificationType
            && isEnabled == that.isEnabled
            && description == that.description
            && isGlobal == that.isGlobal;
    }

    public override int GetHashCode() =>
        targetId != 0
            ? targetId.GetHashCode()
            : HashCode.Combine(targetId, targetName, notificationType, isEnabled, description, isGlobal);

    public override string ToString() => "AlertTargetEntity{id=" + targetId + ", name=" + targetName + "}";
}
```

FILE: AmbariSequenceEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// A row of the table from which the source allocates its keys (its table generators
/// alert_current_id_seq, alert_definition_id_seq, alert_group_id_seq, alert_history_id_seq,
/// alert_notice_id_seq and alert_target_id_seq).
/// </summary>
[Table("ambari_sequences", Schema = "{{schema}}")]
public class AmbariSequenceEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("sequence_name", TypeName = "varchar(255)")]
    public string sequenceName { get; set; } = null!;

    [Column("sequence_value")]
    public long sequenceValue { get; set; }
}
```

FILE: AlertCurrentEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAll
{
    public static IQueryable<AlertCurrentEntity> findAll(DbContext ctx) =>
        ctx.Set<AlertCurrentEntity>();
}
```

FILE: AlertCurrentEntity_findByCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByCluster
{
    public static IQueryable<AlertCurrentEntity> findByCluster(DbContext ctx, long clusterId) =>
        ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.clusterId == clusterId);
}
```

FILE: AlertCurrentEntity_findByDefinitionId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionId
{
    public static IQueryable<AlertCurrentEntity> findByDefinitionId(DbContext ctx, long definitionId) =>
        ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertDefinition.definitionId == definitionId);
}
```

FILE: AlertCurrentEntity_findByService.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByService
{
    public static IQueryable<AlertCurrentEntity> findByService(
        DbContext ctx, long clusterId, string serviceName, IEnumerable<string> inlist) =>
        ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.clusterId == clusterId
                && alert.alertHistory.serviceName == serviceName
                && inlist.Contains(alert.alertHistory.alertDefinition.scope));
}
```

FILE: AlertCurrentEntity_findByHostAndName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndName
{
    // The null check keeps the SQL meaning of "= :hostName": a null argument matches no row.
    public static IQueryable<AlertCurrentEntity> findByHostAndName(
        DbContext ctx, long clusterId, string definitionName, string? hostName) =>
        ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.clusterId == clusterId
                && alert.alertHistory.alertDefinition.definitionName == definitionName
                && alert.alertHistory.hostName != null
                && alert.alertHistory.hostName == hostName);
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHost
{
    public static IQueryable<AlertCurrentEntity> findByNameAndNoHost(
        DbContext ctx, long clusterId, string definitionName) =>
        ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.clusterId == clusterId
                && alert.alertHistory.alertDefinition.definitionName == definitionName
                && alert.alertHistory.hostName == null);
}
```

FILE: AlertCurrentEntity_findByHostComponent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponent
{
    // The null checks keep the SQL meaning of "= :parameter": a null argument matches no row.
    public static IQueryable<AlertCurrentEntity> findByHostComponent(
        DbContext ctx, string serviceName, string? componentName, string? hostName) =>
        ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.serviceName == serviceName
                && alert.alertHistory.componentName != null
                && alert.alertHistory.componentName == componentName
                && alert.alertHistory.hostName != null
                && alert.alertHistory.hostName == hostName);
}
```

FILE: AlertCurrentEntity_findByHost.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHost
{
    // The null check keeps the SQL meaning of "= :hostName": a null argument matches no row.
    public static IQueryable<AlertCurrentEntity> findByHost(DbContext ctx, string? hostName) =>
        ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.hostName != null
                && alert.alertHistory.hostName == hostName);
}
```

FILE: AlertCurrentEntity_findByServiceName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceName
{
    public static IQueryable<AlertCurrentEntity> findByServiceName(DbContext ctx, string serviceName) =>
        ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.serviceName == serviceName);
}
```

FILE: AlertCurrentEntity_findDisabled.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabled
{
    public static IQueryable<AlertCurrentEntity> findDisabled(DbContext ctx) =>
        ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertDefinition.enabled == 0);
}
```

FILE: AlertDefinitionEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAll
{
    public static IQueryable<AlertDefinitionEntity> findAll(DbContext ctx) =>
        ctx.Set<AlertDefinitionEntity>();
}
```

FILE: AlertDefinitionEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInCluster
{
    public static IQueryable<AlertDefinitionEntity> findAllInCluster(DbContext ctx, long clusterId) =>
        ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.clusterId == clusterId);
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInCluster
{
    public static IQueryable<AlertDefinitionEntity> findAllEnabledInCluster(DbContext ctx, long clusterId) =>
        ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.clusterId == clusterId && ad.enabled == 1);
}
```

FILE: AlertDefinitionEntity_findByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByName
{
    public static IQueryable<AlertDefinitionEntity> findByName(
        DbContext ctx, string definitionName, long clusterId) =>
        ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.definitionName == definitionName && ad.clusterId == clusterId);
}
```

FILE: AlertDefinitionEntity_findByService.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByService
{
    public static IQueryable<AlertDefinitionEntity> findByService(
        DbContext ctx, string serviceName, long clusterId) =>
        ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.serviceName == serviceName && ad.clusterId == clusterId);
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponent
{
    // The null check keeps the SQL meaning of "= :componentName": a null argument matches no row.
    public static IQueryable<AlertDefinitionEntity> findByServiceAndComponent(
        DbContext ctx, string serviceName, string? componentName, long clusterId) =>
        ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.serviceName == serviceName
                && ad.componentName != null
                && ad.componentName == componentName
                && ad.clusterId == clusterId);
}
```

FILE: AlertDefinitionEntity_findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIds
{
    public static IQueryable<AlertDefinitionEntity> findByIds(DbContext ctx, IEnumerable<long> definitionIds) =>
        ctx.Set<AlertDefinitionEntity>()
            .Where(ad => definitionIds.Contains(ad.definitionId));
}
```

FILE: AlertDefinitionEntity_findBySourceType.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceType
{
    public static IQueryable<AlertDefinitionEntity> findBySourceType(
        DbContext ctx, long clusterId, string sourceType) =>
        ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.clusterId == clusterId && ad.sourceType == sourceType);
}
```

FILE: AlertGroupEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAll
{
    public static IQueryable<AlertGroupEntity> findAll(DbContext ctx) =>
        ctx.Set<AlertGroupEntity>();
}
```

FILE: AlertGroupEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInCluster
{
    public static IQueryable<AlertGroupEntity> findAllInCluster(DbContext ctx, long clusterId) =>
        ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.clusterId == clusterId);
}
```

FILE: AlertGroupEntity_findByNameInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInCluster
{
    public static IQueryable<AlertGroupEntity> findByNameInCluster(
        DbContext ctx, string groupName, long clusterId) =>
        ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.groupName == groupName && alertGroup.clusterId == clusterId);
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroup
{
    // The null check keeps the SQL meaning of "= :serviceName": a null argument matches no row.
    public static IQueryable<AlertGroupEntity> findServiceDefaultGroup(
        DbContext ctx, long clusterId, string? serviceName) =>
        ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.clusterId == clusterId
                && alertGroup.serviceName != null
                && alertGroup.serviceName == serviceName
                && alertGroup.isDefault == 1);
}
```

FILE: AlertGroupEntity_findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIds
{
    public static IQueryable<AlertGroupEntity> findByIds(DbContext ctx, IEnumerable<long> groupIds) =>
        ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => groupIds.Contains(alertGroup.groupId));
}
```

FILE: AlertHistoryEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAll
{
    public static IQueryable<AlertHistoryEntity> findAll(DbContext ctx) =>
        ctx.Set<AlertHistoryEntity>();
}
```

FILE: AlertHistoryEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInCluster
{
    public static IQueryable<AlertHistoryEntity> findAllInCluster(DbContext ctx, long clusterId) =>
        ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId);
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithState
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterWithState(
        DbContext ctx, long clusterId, IEnumerable<string> alertStates) =>
        ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertStates.Contains(alertHistory.alertState));
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDates
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterBetweenDates(
        DbContext ctx, long clusterId, long startDate, long endDate) =>
        ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertHistory.alertTimestamp >= startDate
                && alertHistory.alertTimestamp <= endDate);
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDate
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterBeforeDate(
        DbContext ctx, long clusterId, long beforeDate) =>
        ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertHistory.alertTimestamp <= beforeDate);
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDate
{
    public static IQueryable findAllIdsInClusterBeforeDate(
        DbContext ctx, long clusterId, long beforeDate) =>
        ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertHistory.alertTimestamp <= beforeDate)
            .Select(alertHistory => alertHistory.alertId);
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDate
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterAfterDate(
        DbContext ctx, long clusterId, long afterDate) =>
        ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertHistory.alertTimestamp >= afterDate);
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionId
{
    public static IQueryable findHistoryIdsByDefinitionId(DbContext ctx, long definitionId) =>
        ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.alertDefinitionId == definitionId)
            .OrderBy(alertHistory => alertHistory.alertId)
            .Select(alertHistory => alertHistory.alertId);
}
```

FILE: AlertNoticeEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAll
{
    public static IQueryable<AlertNoticeEntity> findAll(DbContext ctx) =>
        ctx.Set<AlertNoticeEntity>();
}
```

FILE: AlertNoticeEntity_findByState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByState
{
    public static IQueryable<AlertNoticeEntity> findByState(DbContext ctx, string notifyState) =>
        ctx.Set<AlertNoticeEntity>()
            .Where(notice => notice.notifyState == notifyState)
            .OrderBy(notice => notice.notificationId);
}
```

FILE: AlertNoticeEntity_findByUuid.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuid
{
    public static IQueryable<AlertNoticeEntity> findByUuid(DbContext ctx, string uuid) =>
        ctx.Set<AlertNoticeEntity>()
            .Where(notice => notice.uuid == uuid);
}
```

FILE: AlertNoticeEntity_findByHistoryIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIds
{
    public static IQueryable<AlertNoticeEntity> findByHistoryIds(DbContext ctx, IEnumerable<long> historyIds) =>
        ctx.Set<AlertNoticeEntity>()
            .Where(notice => historyIds.Contains(notice.historyId));
}
```

FILE: AlertTargetEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAll
{
    public static IQueryable<AlertTargetEntity> findAll(DbContext ctx) =>
        ctx.Set<AlertTargetEntity>();
}
```

FILE: AlertTargetEntity_findAllGlobal.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobal
{
    public static IQueryable<AlertTargetEntity> findAllGlobal(DbContext ctx) =>
        ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.isGlobal == 1);
}
```

FILE: AlertTargetEntity_findByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByName
{
    public static IQueryable<AlertTargetEntity> findByName(DbContext ctx, string targetName) =>
        ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.targetName == targetName);
}
```

FILE: AlertTargetEntity_findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIds
{
    public static IQueryable<AlertTargetEntity> findByIds(DbContext ctx, IEnumerable<long> targetIds) =>
        ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => targetIds.Contains(alertTarget.targetId));
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (Claude Agent SDK / Claude Code): general instructions about the agent, about stating times and about handling downloaded files; not used for the translation",
    "Environment details supplied by the interface: working directory, operating system, shell, model name, knowledge cutoff and current date; only the model name was used, for this report",
    "The user's e-mail address, supplied by the interface as account context; ignored"
  ],
  "assumptions": [
    "The code was neither compiled nor run; it was written from knowledge of Entity Framework Core alone.",
    "The Java package name is kept unchanged as the C# namespace, and property, query and parameter names keep their Java spelling (camelCase).",
    "A named query such as AlertCurrentEntity.findAll becomes the method findAll in the static class AlertCurrentEntity_findAll, because several entities have queries of the same name in one namespace.",
    "SMALLINT columns that the source maps as Integer (enabled, ignore_host, is_default) are mapped as short, the type the SQL Server driver returns for them.",
    "Nullability follows the DDL: NOT NULL columns are non-nullable properties, including scope and maintenance_state, which the source does not mark as non-null.",
    "String columns are mapped with their real types varchar(n) and text, so string parameters are sent as varchar. The JDBC driver sends nvarchar by default; the results could differ only for arguments with characters outside code page 1252 or with characters such as sharp s or ae ligature that the two comparison rules expand differently.",
    "A null argument compared with a nullable column (host_name, component_name, service_name of alert_group) matches no row, as '= NULL' does in the SQL of the source; an explicit null check prevents Entity Framework Core from turning the comparison into IS NULL.",
    "Collection parameters are IEnumerable<string> or IEnumerable<long>. An empty collection returns no rows; the behaviour of the source for an empty collection was not reproduced otherwise.",
    "The many-to-many join tables alert_grouping and alert_group_target cannot be named by attributes on skip navigations, so they are mapped as the additional entity classes AlertGroupingEntity and AlertGroupTargetEntity. The original properties alertDefinitions, alertTargets and alertGroups remain as [NotMapped] read-only views over the join rows and cannot be used inside a LINQ query or in Include; use alertGroupings and alertGroupTargets there.",
    "Associations that the source loads eagerly are not loaded by the queries: attributes cannot express automatic inclusion, and the rows of the queried entity are the same without it. Navigations are therefore null or empty unless related entities are already tracked; a caller that needs them can add Include to the returned IQueryable.",
    "The unidirectional one-to-one associations of AlertCurrentEntity are mapped as required references, which Entity Framework Core treats as many-to-one; the uniqueness of history_id remains enforced by the database. Unique constraints are not repeated in the model.",
    "AlertNoticeEntity has the additional property targetId, because the foreign key column target_id has no scalar property in the source.",
    "The table generators have no counterpart among the attributes. Keys are marked as not generated by the database, and the application has to assign them; ambari_sequences is mapped by the additional class AmbariSequenceEntity for that purpose.",
    "alert_target_states is not mapped, because no class of the input maps it.",
    "The query results cache hints of AlertDefinitionEntity.findByName have no counterpart in Entity Framework Core and are dropped; they do not change the rows read from the database.",
    "JPA cascade options and the PreRemove callback are not applied automatically. preRemove is kept as an ordinary method, and the delete behaviour is the Entity Framework Core convention for required relationships.",
    "Plain getters and setters became properties. Accessors with logic are kept as methods; isDefault(), isGlobal() and isEnabled() are named getDefault(), getGlobal() and getEnabled(), because C# allows no method with the name of a property of the same class. The setters that replace a whole many-to-many collection are left out in favour of the add and remove methods.",
    "Since keys are non-nullable, the value 0 stands for a key that is not set in Equals and GetHashCode."
  ]
}
```