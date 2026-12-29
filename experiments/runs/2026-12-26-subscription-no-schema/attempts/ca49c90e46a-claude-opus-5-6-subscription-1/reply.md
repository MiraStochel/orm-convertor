FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
// Licensed to the Apache Software Foundation (ASF) under the Apache License, Version 2.0
// (http://www.apache.org/licenses/LICENSE-2.0). This file is a modified translation of the original.
using System;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// The most recently received alert data for a given instance. It always has an associated
/// <see cref="AlertHistoryEntity"/> that defines the actual data of the alert.
/// </summary>
public class AlertCurrentEntity
{
    public virtual long alertId { get; set; }

    /// <summary>Read-only view of the column history_id.</summary>
    public virtual long historyId { get; set; }

    /// <summary>Read-only view of the column definition_id.</summary>
    public virtual long definitionId { get; set; }

    public virtual long latestTimestamp { get; set; }

    public virtual string? maintenanceState { get; set; } = "OFF";

    public virtual long originalTimestamp { get; set; }

    public virtual string? latestText { get; set; }

    /// <summary>The number of occurrences of this alert in its current state.</summary>
    public virtual long occurrences { get; set; } = 1;

    public virtual string firmness { get; set; } = "HARD";

    public virtual AlertHistoryEntity alertHistory { get; set; } = null!;

    public virtual AlertDefinitionEntity alertDefinition { get; set; } = null!;

    /// <summary>
    /// Sets the associated history entry and updates the fields of this current alert
    /// with those of the history entry.
    /// </summary>
    public virtual void SetAlertHistory(AlertHistoryEntity alertHistory)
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

        return obj is AlertCurrentEntity that
            && alertId == that.alertId
            && object.Equals(alertHistory, that.alertHistory);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(alertId, alertHistory);
    }

    public override string ToString()
    {
        string text = "AlertCurrentEntity{alertId=" + alertId;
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
// Licensed to the Apache Software Foundation (ASF) under the Apache License, Version 2.0
// (http://www.apache.org/licenses/LICENSE-2.0). This file is a modified translation of the original.
using System;
using System.Collections.Generic;
using System.Linq;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Models an alert that needs to run in the system. Each alert received from an agent is
/// essentially an instance of this template.
/// </summary>
public class AlertDefinitionEntity
{
    public virtual long definitionId { get; set; }

    public virtual string source { get; set; } = null!;

    public virtual long clusterId { get; set; }

    public virtual string? componentName { get; set; }

    public virtual string definitionName { get; set; } = null!;

    public virtual string? label { get; set; }

    public virtual string? helpURL { get; set; }

    public virtual string? description { get; set; }

    public virtual string? scope { get; set; }

    public virtual int enabled { get; set; } = 1;

    public virtual string hash { get; set; } = null!;

    public virtual int scheduleInterval { get; set; }

    public virtual string serviceName { get; set; } = null!;

    public virtual string sourceType { get; set; } = null!;

    public virtual int ignoreHost { get; set; } = 0;

    /// <summary>
    /// How many sequential alerts must be received for a non-OK state change to be considered correct.
    /// </summary>
    public virtual int repeatTolerance { get; set; } = 1;

    /// <summary>If 1, <see cref="repeatTolerance"/> overrides the global tolerance value.</summary>
    public virtual short repeatToleranceEnabled { get; set; } = 0;

    /// <summary>Inverse side of the many-to-many association to <see cref="AlertGroupEntity"/>.</summary>
    public virtual ISet<AlertGroupEntity> alertGroups { get; set; } = new HashSet<AlertGroupEntity>();

    public virtual bool GetEnabled()
    {
        return enabled != 0;
    }

    public virtual void SetEnabled(bool enabled)
    {
        this.enabled = enabled ? 1 : 0;
    }

    public virtual bool IsHostIgnored()
    {
        return ignoreHost != 0;
    }

    public virtual void SetHostIgnored(bool ignoreHost)
    {
        this.ignoreHost = ignoreHost ? 1 : 0;
    }

    public virtual bool IsRepeatToleranceEnabled()
    {
        return repeatToleranceEnabled != 0;
    }

    public virtual void SetRepeatToleranceEnabled(bool enabled)
    {
        repeatToleranceEnabled = enabled ? (short)1 : (short)0;
    }

    protected internal virtual void AddAlertGroup(AlertGroupEntity alertGroup)
    {
        alertGroups.Add(alertGroup);
    }

    protected internal virtual void RemoveAlertGroup(AlertGroupEntity alertGroup)
    {
        alertGroups.Remove(alertGroup);
    }

    /// <summary>
    /// Removes the relationship between this definition and its groups. To be called before
    /// the entity is deleted.
    /// </summary>
    public virtual void PreRemove()
    {
        foreach (AlertGroupEntity group in alertGroups.ToList())
        {
            alertGroups.Remove(group);
            group.RemoveAlertDefinition(this);
        }
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not AlertDefinitionEntity that)
        {
            return false;
        }

        // use the unique ID if it exists
        if (definitionId != 0)
        {
            return definitionId == that.definitionId;
        }

        return definitionId == that.definitionId
            && clusterId == that.clusterId
            && definitionName == that.definitionName;
    }

    public override int GetHashCode()
    {
        // use the unique ID if it exists
        if (definitionId != 0)
        {
            return definitionId.GetHashCode();
        }

        return HashCode.Combine(definitionId, clusterId, definitionName);
    }

    public override string ToString()
    {
        return "AlertDefinitionEntity{id=" + definitionId
            + ", name=" + definitionName
            + ", serviceName=" + serviceName
            + ", componentName=" + componentName
            + ", enabled=" + enabled
            + ", hash=" + hash
            + "}";
    }
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
// Licensed to the Apache Software Foundation (ASF) under the Apache License, Version 2.0
// (http://www.apache.org/licenses/LICENSE-2.0). This file is a modified translation of the original.
using System;
using System.Collections.Generic;
using System.Linq;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Manages the logical groupings of <see cref="AlertDefinitionEntity"/>s in order to define
/// what alerts an <see cref="AlertTargetEntity"/> should be notified on.
/// </summary>
public class AlertGroupEntity
{
    public virtual long groupId { get; set; }

    public virtual long clusterId { get; set; }

    public virtual string groupName { get; set; } = null!;

    public virtual int isDefault { get; set; } = 0;

    public virtual string? serviceName { get; set; }

    /// <summary>Owning side of the many-to-many association to <see cref="AlertDefinitionEntity"/>.</summary>
    public virtual ISet<AlertDefinitionEntity> alertDefinitions { get; set; } = new HashSet<AlertDefinitionEntity>();

    /// <summary>Owning side of the many-to-many association to <see cref="AlertTargetEntity"/>.</summary>
    public virtual ISet<AlertTargetEntity> alertTargets { get; set; } = new HashSet<AlertTargetEntity>();

    public virtual bool IsDefault()
    {
        return isDefault != 0;
    }

    public virtual void SetDefault(bool isDefault)
    {
        this.isDefault = isDefault ? 1 : 0;
    }

    /// <summary>Replaces the alert definitions and maintains both sides of the association.</summary>
    public virtual void SetAlertDefinitions(ISet<AlertDefinitionEntity>? alertDefinitions)
    {
        foreach (AlertDefinitionEntity definition in this.alertDefinitions.ToList())
        {
            definition.RemoveAlertGroup(this);
        }

        this.alertDefinitions = alertDefinitions ?? new HashSet<AlertDefinitionEntity>();

        foreach (AlertDefinitionEntity definition in this.alertDefinitions.ToList())
        {
            definition.AddAlertGroup(this);
        }
    }

    public virtual void AddAlertDefinition(AlertDefinitionEntity definition)
    {
        alertDefinitions.Add(definition);
        definition.AddAlertGroup(this);
    }

    public virtual void RemoveAlertDefinition(AlertDefinitionEntity definition)
    {
        alertDefinitions.Remove(definition);
        definition.RemoveAlertGroup(this);
    }

    public virtual void AddAlertTarget(AlertTargetEntity alertTarget)
    {
        alertTargets.Add(alertTarget);
        alertTarget.AddAlertGroup(this);
    }

    public virtual void RemoveAlertTarget(AlertTargetEntity alertTarget)
    {
        alertTargets.Remove(alertTarget);
        alertTarget.RemoveAlertGroup(this);
    }

    /// <summary>Replaces the alert targets and maintains both sides of the association.</summary>
    public virtual void SetAlertTargets(ISet<AlertTargetEntity>? alertTargets)
    {
        foreach (AlertTargetEntity target in this.alertTargets.ToList())
        {
            target.RemoveAlertGroup(this);
        }

        this.alertTargets = alertTargets ?? new HashSet<AlertTargetEntity>();

        foreach (AlertTargetEntity target in this.alertTargets.ToList())
        {
            target.AddAlertGroup(this);
        }
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not AlertGroupEntity that)
        {
            return false;
        }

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

    public override int GetHashCode()
    {
        // use the unique ID if it exists
        if (groupId != 0)
        {
            return groupId.GetHashCode();
        }

        return HashCode.Combine(groupId, clusterId, groupName, serviceName);
    }

    public override string ToString()
    {
        return "AlertGroupEntity{id=" + groupId
            + ", name=" + groupName
            + ", default=" + isDefault
            + "}";
    }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
// Licensed to the Apache Software Foundation (ASF) under the Apache License, Version 2.0
// (http://www.apache.org/licenses/LICENSE-2.0). This file is a modified translation of the original.
using System;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// An instance of an alert state change that was received. Instances are only stored in the
/// history if there is a state change event.
/// </summary>
public class AlertHistoryEntity
{
    public virtual long alertId { get; set; }

    public virtual string? alertInstance { get; set; }

    public virtual string? alertLabel { get; set; }

    public virtual string alertState { get; set; } = null!;

    public virtual string? alertText { get; set; }

    /// <summary>The time of the alert in milliseconds since the UNIX epoch, in UTC.</summary>
    public virtual long alertTimestamp { get; set; }

    public virtual long clusterId { get; set; }

    public virtual string? componentName { get; set; }

    public virtual string? hostName { get; set; }

    public virtual string serviceName { get; set; } = null!;

    public virtual AlertDefinitionEntity alertDefinition { get; set; } = null!;

    /// <summary>Read-only view of the column alert_definition_id.</summary>
    public virtual long alertDefinitionId { get; set; }

    /// <summary>Sets the associated alert definition together with its ID.</summary>
    public virtual void SetAlertDefinition(AlertDefinitionEntity alertDefinition)
    {
        this.alertDefinition = alertDefinition;
        alertDefinitionId = alertDefinition.definitionId;
    }

    public virtual int GetAlertDefinitionHash()
    {
        return alertDefinition.GetHashCode();
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not AlertHistoryEntity that)
        {
            return false;
        }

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
            && object.Equals(alertDefinition, that.alertDefinition);
    }

    public override int GetHashCode()
    {
        // use the unique ID if it exists
        if (alertId != 0)
        {
            return alertId.GetHashCode();
        }

        HashCode code = new HashCode();
        code.Add(alertId);
        code.Add(clusterId);
        code.Add(alertInstance);
        code.Add(alertLabel);
        code.Add(alertState);
        code.Add(alertText);
        code.Add(alertTimestamp);
        code.Add(serviceName);
        code.Add(componentName);
        code.Add(hostName);
        code.Add(alertDefinition);
        return code.ToHashCode();
    }

    public override string ToString()
    {
        return "AlertHistoryEntity{id=" + alertId
            + ", serviceName=" + serviceName
            + ", componentName=" + componentName
            + ", state=" + alertState
            + ", label=" + alertLabel
            + "}";
    }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
// Licensed to the Apache Software Foundation (ASF) under the Apache License, Version 2.0
// (http://www.apache.org/licenses/LICENSE-2.0). This file is a modified translation of the original.
namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Represents the need to dispatch a notification to an <see cref="AlertTargetEntity"/>.
/// Instances are persisted indefinitely for historical reference.
/// </summary>
public class AlertNoticeEntity
{
    public virtual long notificationId { get; set; }

    public virtual string notifyState { get; set; } = null!;

    public virtual string uuid { get; set; } = null!;

    public virtual AlertHistoryEntity alertHistory { get; set; } = null!;

    /// <summary>Read-only view of the column history_id.</summary>
    public virtual long historyId { get; set; }

    public virtual AlertTargetEntity alertTarget { get; set; } = null!;

    /// <summary>Sets the associated history entry together with its ID.</summary>
    public virtual void SetAlertHistory(AlertHistoryEntity alertHistory)
    {
        this.alertHistory = alertHistory;
        historyId = alertHistory.alertId;
    }

    /// <summary>Sets the recipient and adds this notice to the notices of the recipient.</summary>
    public virtual void SetAlertTarget(AlertTargetEntity alertTarget)
    {
        this.alertTarget = alertTarget;
        alertTarget.AddAlertNotice(this);
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        return obj is AlertNoticeEntity that && uuid == that.uuid;
    }

    public override int GetHashCode()
    {
        return uuid is null ? 0 : uuid.GetHashCode();
    }
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
// Licensed to the Apache Software Foundation (ASF) under the Apache License, Version 2.0
// (http://www.apache.org/licenses/LICENSE-2.0). This file is a modified translation of the original.
using System;
using System.Collections.Generic;
using System.Linq;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Represents the audience that will receive dispatches when an alert is triggered.
/// </summary>
public class AlertTargetEntity
{
    public virtual long targetId { get; set; }

    public virtual string? description { get; set; }

    public virtual string notificationType { get; set; } = null!;

    public virtual string? properties { get; set; }

    public virtual string targetName { get; set; } = null!;

    public virtual short isGlobal { get; set; } = 0;

    public virtual short isEnabled { get; set; } = 1;

    /// <summary>Inverse side of the many-to-many association to <see cref="AlertGroupEntity"/>.</summary>
    public virtual ISet<AlertGroupEntity> alertGroups { get; set; } = new HashSet<AlertGroupEntity>();

    /// <summary>Inverse side of the association from <see cref="AlertNoticeEntity"/>.</summary>
    public virtual IList<AlertNoticeEntity> alertNotices { get; set; } = new List<AlertNoticeEntity>();

    public virtual bool IsGlobal()
    {
        return isGlobal != 0;
    }

    public virtual void SetGlobal(bool isGlobal)
    {
        this.isGlobal = isGlobal ? (short)1 : (short)0;
    }

    public virtual bool IsEnabled()
    {
        return isEnabled != 0;
    }

    public virtual void SetEnabled(bool isEnabled)
    {
        this.isEnabled = isEnabled ? (short)1 : (short)0;
    }

    /// <summary>Replaces the alert groups and maintains both sides of the association.</summary>
    public virtual void SetAlertGroups(ISet<AlertGroupEntity>? alertGroups)
    {
        foreach (AlertGroupEntity group in this.alertGroups.ToList())
        {
            group.RemoveAlertTarget(this);
        }

        this.alertGroups = alertGroups ?? new HashSet<AlertGroupEntity>();

        foreach (AlertGroupEntity group in this.alertGroups.ToList())
        {
            group.AddAlertTarget(this);
        }
    }

    protected internal virtual void AddAlertGroup(AlertGroupEntity alertGroup)
    {
        alertGroups.Add(alertGroup);
    }

    protected internal virtual void RemoveAlertGroup(AlertGroupEntity alertGroup)
    {
        alertGroups.Remove(alertGroup);
    }

    protected internal virtual void AddAlertNotice(AlertNoticeEntity notice)
    {
        alertNotices.Add(notice);
    }

    /// <summary>
    /// Removes the relationship between this target and its groups. To be called before
    /// the entity is deleted.
    /// </summary>
    public virtual void PreRemove()
    {
        foreach (AlertGroupEntity group in alertGroups.ToList())
        {
            group.RemoveAlertTarget(this);
        }
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not AlertTargetEntity that)
        {
            return false;
        }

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

    public override int GetHashCode()
    {
        // use the unique ID if it exists
        if (targetId != 0)
        {
            return targetId.GetHashCode();
        }

        return HashCode.Combine(targetId, targetName, notificationType, isEnabled, description, isGlobal);
    }

    public override string ToString()
    {
        return "AlertTargetEntity{id=" + targetId + ", name=" + targetName + "}";
    }
}
```

FILE: AmbariAlerts.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.apache.ambari.server.orm.entities">

  <class name="AlertCurrentEntity" table="alert_current" schema="{{schema}}">
    <id name="alertId" column="alert_id" type="Int64">
      <generator class="enhanced-table">
        <param name="schema">{{schema}}</param>
        <param name="table_name">ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_current_id_seq</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled-lo</param>
      </generator>
    </id>
    <property name="historyId" column="history_id" type="Int64" not-null="true" insert="false" update="false" />
    <property name="definitionId" column="definition_id" type="Int64" not-null="true" insert="false" update="false" />
    <property name="latestTimestamp" column="latest_timestamp" type="Int64" not-null="true" />
    <property name="maintenanceState" column="maintenance_state" type="String" length="255" />
    <property name="originalTimestamp" column="original_timestamp" type="Int64" not-null="true" />
    <property name="latestText" column="latest_text" type="StringClob" />
    <property name="occurrences" column="occurrences" type="Int64" not-null="true" />
    <property name="firmness" column="firmness" type="String" length="255" not-null="true" />
    <many-to-one name="alertHistory" class="AlertHistoryEntity" column="history_id" not-null="true" unique="true" lazy="false" fetch="select" cascade="save-update,persist,refresh" />
    <many-to-one name="alertDefinition" class="AlertDefinitionEntity" column="definition_id" not-null="true" lazy="false" fetch="select" />
  </class>

  <class name="AlertDefinitionEntity" table="alert_definition" schema="{{schema}}">
    <id name="definitionId" column="definition_id" type="Int64">
      <generator class="enhanced-table">
        <param name="schema">{{schema}}</param>
        <param name="table_name">ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_definition_id_seq</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled-lo</param>
      </generator>
    </id>
    <property name="source" column="alert_source" type="StringClob" length="32672" not-null="true" />
    <property name="clusterId" column="cluster_id" type="Int64" not-null="true" />
    <property name="componentName" column="component_name" type="String" length="255" />
    <property name="definitionName" column="definition_name" type="String" length="255" not-null="true" />
    <property name="label" column="label" type="String" length="255" />
    <property name="helpURL" column="help_url" type="String" length="512" />
    <property name="description" column="description" type="StringClob" length="32672" />
    <property name="scope" column="scope" type="String" length="255" />
    <property name="enabled" column="enabled" type="Int32" not-null="true" />
    <property name="hash" column="hash" type="String" length="64" not-null="true" />
    <property name="scheduleInterval" column="schedule_interval" type="Int32" not-null="true" />
    <property name="serviceName" column="service_name" type="String" length="255" not-null="true" />
    <property name="sourceType" column="source_type" type="String" length="255" not-null="true" />
    <property name="ignoreHost" column="ignore_host" type="Int32" not-null="true" />
    <property name="repeatTolerance" column="repeat_tolerance" type="Int32" not-null="true" />
    <property name="repeatToleranceEnabled" column="repeat_tolerance_enabled" type="Int16" not-null="true" />
    <set name="alertGroups" table="alert_grouping" schema="{{schema}}" inverse="true" lazy="true" cascade="save-update,persist,merge,refresh">
      <key column="definition_id" />
      <many-to-many class="AlertGroupEntity" column="group_id" />
    </set>
  </class>

  <class name="AlertGroupEntity" table="alert_group" schema="{{schema}}">
    <id name="groupId" column="group_id" type="Int64">
      <generator class="enhanced-table">
        <param name="schema">{{schema}}</param>
        <param name="table_name">ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_group_id_seq</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled-lo</param>
      </generator>
    </id>
    <property name="clusterId" column="cluster_id" type="Int64" not-null="true" />
    <property name="groupName" column="group_name" type="String" length="255" not-null="true" />
    <property name="isDefault" column="is_default" type="Int32" not-null="true" />
    <property name="serviceName" column="service_name" type="String" length="255" />
    <set name="alertDefinitions" table="alert_grouping" schema="{{schema}}" lazy="true" cascade="merge">
      <key column="group_id" />
      <many-to-many class="AlertDefinitionEntity" column="definition_id" />
    </set>
    <set name="alertTargets" table="alert_group_target" schema="{{schema}}" lazy="false" fetch="select" cascade="merge,refresh">
      <key column="group_id" />
      <many-to-many class="AlertTargetEntity" column="target_id" />
    </set>
  </class>

  <class name="AlertHistoryEntity" table="alert_history" schema="{{schema}}">
    <id name="alertId" column="alert_id" type="Int64">
      <generator class="enhanced-table">
        <param name="schema">{{schema}}</param>
        <param name="table_name">ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_history_id_seq</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled-lo</param>
      </generator>
    </id>
    <property name="alertInstance" column="alert_instance" type="String" length="255" />
    <property name="alertLabel" column="alert_label" type="String" length="1024" />
    <property name="alertState" column="alert_state" type="String" length="255" not-null="true" />
    <property name="alertText" column="alert_text" type="StringClob" />
    <property name="alertTimestamp" column="alert_timestamp" type="Int64" not-null="true" />
    <property name="clusterId" column="cluster_id" type="Int64" not-null="true" />
    <property name="componentName" column="component_name" type="String" length="255" />
    <property name="hostName" column="host_name" type="String" length="255" />
    <property name="serviceName" column="service_name" type="String" length="255" not-null="true" />
    <many-to-one name="alertDefinition" class="AlertDefinitionEntity" column="alert_definition_id" not-null="true" lazy="false" fetch="select" />
    <property name="alertDefinitionId" column="alert_definition_id" type="Int64" not-null="true" insert="false" update="false" />
  </class>

  <class name="AlertNoticeEntity" table="alert_notice" schema="{{schema}}">
    <id name="notificationId" column="notification_id" type="Int64">
      <generator class="enhanced-table">
        <param name="schema">{{schema}}</param>
        <param name="table_name">ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_notice_id_seq</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled-lo</param>
      </generator>
    </id>
    <property name="notifyState" column="notify_state" type="String" length="255" not-null="true" />
    <property name="uuid" column="uuid" type="String" length="64" not-null="true" unique="true" />
    <many-to-one name="alertHistory" class="AlertHistoryEntity" column="history_id" not-null="true" lazy="false" fetch="select" />
    <property name="historyId" column="history_id" type="Int64" not-null="true" insert="false" update="false" />
    <many-to-one name="alertTarget" class="AlertTargetEntity" column="target_id" not-null="true" lazy="false" fetch="select" cascade="merge,refresh" />
  </class>

  <class name="AlertTargetEntity" table="alert_target" schema="{{schema}}">
    <id name="targetId" column="target_id" type="Int64">
      <generator class="enhanced-table">
        <param name="schema">{{schema}}</param>
        <param name="table_name">ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_target_id_seq</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled-lo</param>
      </generator>
    </id>
    <property name="description" column="description" type="String" length="1024" />
    <property name="notificationType" column="notification_type" type="String" length="64" not-null="true" />
    <property name="properties" column="properties" type="StringClob" length="32672" />
    <property name="targetName" column="target_name" type="String" length="255" not-null="true" unique="true" />
    <property name="isGlobal" column="is_global" type="Int16" not-null="true" />
    <property name="isEnabled" column="is_enabled" type="Int16" not-null="true" />
    <set name="alertGroups" table="alert_group_target" schema="{{schema}}" inverse="true" lazy="false" fetch="select" cascade="merge,refresh">
      <key column="target_id" />
      <many-to-many class="AlertGroupEntity" column="group_id" />
    </set>
    <bag name="alertNotices" inverse="true" lazy="true" cascade="delete">
      <key column="target_id" />
      <one-to-many class="AlertNoticeEntity" />
    </bag>
  </class>

</hibernate-mapping>
```

FILE: AlertCurrentEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAllQuery
{
    public static IQuery AlertCurrentEntity_findAll(ISession session)
    {
        const string hql = "select alert from AlertCurrentEntity alert";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertCurrentEntity_findAll.hql | HqlQuery
```
select alert from AlertCurrentEntity alert
```

FILE: AlertCurrentEntity_findByCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByClusterQuery
{
    public static IQuery AlertCurrentEntity_findByCluster(ISession session, long clusterId)
    {
        const string hql = "select alert from AlertCurrentEntity alert where alert.alertHistory.clusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertCurrentEntity_findByCluster.hql | HqlQuery
```
select alert from AlertCurrentEntity alert where alert.alertHistory.clusterId = :clusterId
```

FILE: AlertCurrentEntity_findByDefinitionId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionIdQuery
{
    public static IQuery AlertCurrentEntity_findByDefinitionId(ISession session, long definitionId)
    {
        const string hql = "select alert from AlertCurrentEntity alert where alert.alertDefinition.definitionId = :definitionId";
        return session.CreateQuery(hql)
            .SetInt64("definitionId", definitionId);
    }
}
```

FILE: AlertCurrentEntity_findByDefinitionId.hql | HqlQuery
```
select alert from AlertCurrentEntity alert where alert.alertDefinition.definitionId = :definitionId
```

FILE: AlertCurrentEntity_findByService.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceQuery
{
    public static IQuery AlertCurrentEntity_findByService(ISession session, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string hql = "select alert from AlertCurrentEntity alert where alert.alertHistory.clusterId = :clusterId and alert.alertHistory.serviceName = :serviceName and alert.alertHistory.alertDefinition.scope in (:inlist)";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetString("serviceName", serviceName)
            .SetParameterList("inlist", inlist, NHibernateUtil.String);
    }
}
```

FILE: AlertCurrentEntity_findByService.hql | HqlQuery
```
select alert from AlertCurrentEntity alert where alert.alertHistory.clusterId = :clusterId and alert.alertHistory.serviceName = :serviceName and alert.alertHistory.alertDefinition.scope in (:inlist)
```

FILE: AlertCurrentEntity_findByHostAndName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndNameQuery
{
    public static IQuery AlertCurrentEntity_findByHostAndName(ISession session, long clusterId, string definitionName, string hostName)
    {
        const string hql = "select alert from AlertCurrentEntity alert where alert.alertHistory.clusterId = :clusterId and alert.alertHistory.alertDefinition.definitionName = :definitionName and alert.alertHistory.hostName = :hostName";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetString("definitionName", definitionName)
            .SetString("hostName", hostName);
    }
}
```

FILE: AlertCurrentEntity_findByHostAndName.hql | HqlQuery
```
select alert from AlertCurrentEntity alert where alert.alertHistory.clusterId = :clusterId and alert.alertHistory.alertDefinition.definitionName = :definitionName and alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByNameAndNoHost.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHostQuery
{
    public static IQuery AlertCurrentEntity_findByNameAndNoHost(ISession session, long clusterId, string definitionName)
    {
        const string hql = "select alert from AlertCurrentEntity alert where alert.alertHistory.clusterId = :clusterId and alert.alertHistory.alertDefinition.definitionName = :definitionName and alert.alertHistory.hostName is null";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetString("definitionName", definitionName);
    }
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.hql | HqlQuery
```
select alert from AlertCurrentEntity alert where alert.alertHistory.clusterId = :clusterId and alert.alertHistory.alertDefinition.definitionName = :definitionName and alert.alertHistory.hostName is null
```

FILE: AlertCurrentEntity_findByHostComponent.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponentQuery
{
    public static IQuery AlertCurrentEntity_findByHostComponent(ISession session, string serviceName, string componentName, string hostName)
    {
        const string hql = "select alert from AlertCurrentEntity alert where alert.alertHistory.serviceName = :serviceName and alert.alertHistory.componentName = :componentName and alert.alertHistory.hostName = :hostName";
        return session.CreateQuery(hql)
            .SetString("serviceName", serviceName)
            .SetString("componentName", componentName)
            .SetString("hostName", hostName);
    }
}
```

FILE: AlertCurrentEntity_findByHostComponent.hql | HqlQuery
```
select alert from AlertCurrentEntity alert where alert.alertHistory.serviceName = :serviceName and alert.alertHistory.componentName = :componentName and alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByHost.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostQuery
{
    public static IQuery AlertCurrentEntity_findByHost(ISession session, string hostName)
    {
        const string hql = "select alert from AlertCurrentEntity alert where alert.alertHistory.hostName = :hostName";
        return session.CreateQuery(hql)
            .SetString("hostName", hostName);
    }
}
```

FILE: AlertCurrentEntity_findByHost.hql | HqlQuery
```
select alert from AlertCurrentEntity alert where alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByServiceName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceNameQuery
{
    public static IQuery AlertCurrentEntity_findByServiceName(ISession session, string serviceName)
    {
        const string hql = "select alert from AlertCurrentEntity alert where alert.alertHistory.serviceName = :serviceName";
        return session.CreateQuery(hql)
            .SetString("serviceName", serviceName);
    }
}
```

FILE: AlertCurrentEntity_findByServiceName.hql | HqlQuery
```
select alert from AlertCurrentEntity alert where alert.alertHistory.serviceName = :serviceName
```

FILE: AlertCurrentEntity_findDisabled.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabledQuery
{
    public static IQuery AlertCurrentEntity_findDisabled(ISession session)
    {
        const string hql = "select alert from AlertCurrentEntity alert where alert.alertDefinition.enabled = 0";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertCurrentEntity_findDisabled.hql | HqlQuery
```
select alert from AlertCurrentEntity alert where alert.alertDefinition.enabled = 0
```

FILE: AlertDefinitionEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllQuery
{
    public static IQuery AlertDefinitionEntity_findAll(ISession session)
    {
        const string hql = "select ad from AlertDefinitionEntity ad";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertDefinitionEntity_findAll.hql | HqlQuery
```
select ad from AlertDefinitionEntity ad
```

FILE: AlertDefinitionEntity_findAllInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInClusterQuery
{
    public static IQuery AlertDefinitionEntity_findAllInCluster(ISession session, long clusterId)
    {
        const string hql = "select ad from AlertDefinitionEntity ad where ad.clusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findAllInCluster.hql | HqlQuery
```
select ad from AlertDefinitionEntity ad where ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInClusterQuery
{
    public static IQuery AlertDefinitionEntity_findAllEnabledInCluster(ISession session, long clusterId)
    {
        const string hql = "select ad from AlertDefinitionEntity ad where ad.clusterId = :clusterId and ad.enabled = 1";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.hql | HqlQuery
```
select ad from AlertDefinitionEntity ad where ad.clusterId = :clusterId and ad.enabled = 1
```

FILE: AlertDefinitionEntity_findByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByNameQuery
{
    public static IQuery AlertDefinitionEntity_findByName(ISession session, string definitionName, long clusterId)
    {
        const string hql = "select ad from AlertDefinitionEntity ad where ad.definitionName = :definitionName and ad.clusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetString("definitionName", definitionName)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findByName.hql | HqlQuery
```
select ad from AlertDefinitionEntity ad where ad.definitionName = :definitionName and ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByService.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceQuery
{
    public static IQuery AlertDefinitionEntity_findByService(ISession session, string serviceName, long clusterId)
    {
        const string hql = "select ad from AlertDefinitionEntity ad where ad.serviceName = :serviceName and ad.clusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetString("serviceName", serviceName)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findByService.hql | HqlQuery
```
select ad from AlertDefinitionEntity ad where ad.serviceName = :serviceName and ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponentQuery
{
    public static IQuery AlertDefinitionEntity_findByServiceAndComponent(ISession session, string serviceName, string componentName, long clusterId)
    {
        const string hql = "select ad from AlertDefinitionEntity ad where ad.serviceName = :serviceName and ad.componentName = :componentName and ad.clusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetString("serviceName", serviceName)
            .SetString("componentName", componentName)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.hql | HqlQuery
```
select ad from AlertDefinitionEntity ad where ad.serviceName = :serviceName and ad.componentName = :componentName and ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIdsQuery
{
    public static IQuery AlertDefinitionEntity_findByIds(ISession session, IEnumerable<long> definitionIds)
    {
        const string hql = "select ad from AlertDefinitionEntity ad where ad.definitionId in (:definitionIds)";
        return session.CreateQuery(hql)
            .SetParameterList("definitionIds", definitionIds, NHibernateUtil.Int64);
    }
}
```

FILE: AlertDefinitionEntity_findByIds.hql | HqlQuery
```
select ad from AlertDefinitionEntity ad where ad.definitionId in (:definitionIds)
```

FILE: AlertDefinitionEntity_findBySourceType.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceTypeQuery
{
    public static IQuery AlertDefinitionEntity_findBySourceType(ISession session, long clusterId, string sourceType)
    {
        const string hql = "select ad from AlertDefinitionEntity ad where ad.clusterId = :clusterId and ad.sourceType = :sourceType";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetString("sourceType", sourceType);
    }
}
```

FILE: AlertDefinitionEntity_findBySourceType.hql | HqlQuery
```
select ad from AlertDefinitionEntity ad where ad.clusterId = :clusterId and ad.sourceType = :sourceType
```

FILE: AlertGroupEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllQuery
{
    public static IQuery AlertGroupEntity_findAll(ISession session)
    {
        const string hql = "select alertGroup from AlertGroupEntity alertGroup";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertGroupEntity_findAll.hql | HqlQuery
```
select alertGroup from AlertGroupEntity alertGroup
```

FILE: AlertGroupEntity_findAllInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInClusterQuery
{
    public static IQuery AlertGroupEntity_findAllInCluster(ISession session, long clusterId)
    {
        const string hql = "select alertGroup from AlertGroupEntity alertGroup where alertGroup.clusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertGroupEntity_findAllInCluster.hql | HqlQuery
```
select alertGroup from AlertGroupEntity alertGroup where alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntity_findByNameInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInClusterQuery
{
    public static IQuery AlertGroupEntity_findByNameInCluster(ISession session, string groupName, long clusterId)
    {
        const string hql = "select alertGroup from AlertGroupEntity alertGroup where alertGroup.groupName = :groupName and alertGroup.clusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetString("groupName", groupName)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertGroupEntity_findByNameInCluster.hql | HqlQuery
```
select alertGroup from AlertGroupEntity alertGroup where alertGroup.groupName = :groupName and alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntity_findServiceDefaultGroup.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroupQuery
{
    public static IQuery AlertGroupEntity_findServiceDefaultGroup(ISession session, long clusterId, string serviceName)
    {
        const string hql = "select alertGroup from AlertGroupEntity alertGroup where alertGroup.clusterId = :clusterId and alertGroup.serviceName = :serviceName and alertGroup.isDefault = 1";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetString("serviceName", serviceName);
    }
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.hql | HqlQuery
```
select alertGroup from AlertGroupEntity alertGroup where alertGroup.clusterId = :clusterId and alertGroup.serviceName = :serviceName and alertGroup.isDefault = 1
```

FILE: AlertGroupEntity_findByIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIdsQuery
{
    public static IQuery AlertGroupEntity_findByIds(ISession session, IEnumerable<long> groupIds)
    {
        const string hql = "select alertGroup from AlertGroupEntity alertGroup where alertGroup.groupId in (:groupIds)";
        return session.CreateQuery(hql)
            .SetParameterList("groupIds", groupIds, NHibernateUtil.Int64);
    }
}
```

FILE: AlertGroupEntity_findByIds.hql | HqlQuery
```
select alertGroup from AlertGroupEntity alertGroup where alertGroup.groupId in (:groupIds)
```

FILE: AlertHistoryEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllQuery
{
    public static IQuery AlertHistoryEntity_findAll(ISession session)
    {
        const string hql = "select alertHistory from AlertHistoryEntity alertHistory";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertHistoryEntity_findAll.hql | HqlQuery
```
select alertHistory from AlertHistoryEntity alertHistory
```

FILE: AlertHistoryEntity_findAllInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterQuery
{
    public static IQuery AlertHistoryEntity_findAllInCluster(ISession session, long clusterId)
    {
        const string hql = "select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertHistoryEntity_findAllInCluster.hql | HqlQuery
```
select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId
```

FILE: AlertHistoryEntity_findAllInClusterWithState.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithStateQuery
{
    public static IQuery AlertHistoryEntity_findAllInClusterWithState(ISession session, long clusterId, IEnumerable<string> alertStates)
    {
        const string hql = "select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId and alertHistory.alertState in (:alertStates)";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetParameterList("alertStates", alertStates, NHibernateUtil.String);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.hql | HqlQuery
```
select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId and alertHistory.alertState in (:alertStates)
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDatesQuery
{
    public static IQuery AlertHistoryEntity_findAllInClusterBetweenDates(ISession session, long clusterId, long startDate, long endDate)
    {
        const string hql = "select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp between :startDate and :endDate";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetInt64("startDate", startDate)
            .SetInt64("endDate", endDate);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.hql | HqlQuery
```
select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp between :startDate and :endDate
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDateQuery
{
    public static IQuery AlertHistoryEntity_findAllInClusterBeforeDate(ISession session, long clusterId, long beforeDate)
    {
        const string hql = "select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp <= :beforeDate";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetInt64("beforeDate", beforeDate);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.hql | HqlQuery
```
select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDateQuery
{
    public static IQuery AlertHistoryEntity_findAllIdsInClusterBeforeDate(ISession session, long clusterId, long beforeDate)
    {
        const string hql = "select alertHistory.alertId from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp <= :beforeDate";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetInt64("beforeDate", beforeDate);
    }
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.hql | HqlQuery
```
select alertHistory.alertId from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDateQuery
{
    public static IQuery AlertHistoryEntity_findAllInClusterAfterDate(ISession session, long clusterId, long afterDate)
    {
        const string hql = "select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp >= :afterDate";
        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetInt64("afterDate", afterDate);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.hql | HqlQuery
```
select alertHistory from AlertHistoryEntity alertHistory where alertHistory.clusterId = :clusterId and alertHistory.alertTimestamp >= :afterDate
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionIdQuery
{
    public static IQuery AlertHistoryEntity_findHistoryIdsByDefinitionId(ISession session, long definitionId)
    {
        const string hql = "select alertHistory.alertId from AlertHistoryEntity alertHistory where alertHistory.alertDefinitionId = :definitionId order by alertHistory.alertId";
        return session.CreateQuery(hql)
            .SetInt64("definitionId", definitionId);
    }
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.hql | HqlQuery
```
select alertHistory.alertId from AlertHistoryEntity alertHistory where alertHistory.alertDefinitionId = :definitionId order by alertHistory.alertId
```

FILE: AlertNoticeEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAllQuery
{
    public static IQuery AlertNoticeEntity_findAll(ISession session)
    {
        const string hql = "select notice from AlertNoticeEntity notice";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertNoticeEntity_findAll.hql | HqlQuery
```
select notice from AlertNoticeEntity notice
```

FILE: AlertNoticeEntity_findByState.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByStateQuery
{
    public static IQuery AlertNoticeEntity_findByState(ISession session, string notifyState)
    {
        const string hql = "select notice from AlertNoticeEntity notice where notice.notifyState = :notifyState order by notice.notificationId";
        return session.CreateQuery(hql)
            .SetString("notifyState", notifyState);
    }
}
```

FILE: AlertNoticeEntity_findByState.hql | HqlQuery
```
select notice from AlertNoticeEntity notice where notice.notifyState = :notifyState order by notice.notificationId
```

FILE: AlertNoticeEntity_findByUuid.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuidQuery
{
    public static IQuery AlertNoticeEntity_findByUuid(ISession session, string uuid)
    {
        const string hql = "select notice from AlertNoticeEntity notice where notice.uuid = :uuid";
        return session.CreateQuery(hql)
            .SetString("uuid", uuid);
    }
}
```

FILE: AlertNoticeEntity_findByUuid.hql | HqlQuery
```
select notice from AlertNoticeEntity notice where notice.uuid = :uuid
```

FILE: AlertNoticeEntity_findByHistoryIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIdsQuery
{
    public static IQuery AlertNoticeEntity_findByHistoryIds(ISession session, IEnumerable<long> historyIds)
    {
        const string hql = "select notice from AlertNoticeEntity notice where notice.historyId in (:historyIds)";
        return session.CreateQuery(hql)
            .SetParameterList("historyIds", historyIds, NHibernateUtil.Int64);
    }
}
```

FILE: AlertNoticeEntity_findByHistoryIds.hql | HqlQuery
```
select notice from AlertNoticeEntity notice where notice.historyId in (:historyIds)
```

FILE: AlertTargetEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllQuery
{
    public static IQuery AlertTargetEntity_findAll(ISession session)
    {
        const string hql = "select alertTarget from AlertTargetEntity alertTarget";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertTargetEntity_findAll.hql | HqlQuery
```
select alertTarget from AlertTargetEntity alertTarget
```

FILE: AlertTargetEntity_findAllGlobal.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobalQuery
{
    public static IQuery AlertTargetEntity_findAllGlobal(ISession session)
    {
        const string hql = "select alertTarget from AlertTargetEntity alertTarget where alertTarget.isGlobal = 1";
        return session.CreateQuery(hql);
    }
}
```

FILE: AlertTargetEntity_findAllGlobal.hql | HqlQuery
```
select alertTarget from AlertTargetEntity alertTarget where alertTarget.isGlobal = 1
```

FILE: AlertTargetEntity_findByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByNameQuery
{
    public static IQuery AlertTargetEntity_findByName(ISession session, string targetName)
    {
        const string hql = "select alertTarget from AlertTargetEntity alertTarget where alertTarget.targetName = :targetName";
        return session.CreateQuery(hql)
            .SetString("targetName", targetName);
    }
}
```

FILE: AlertTargetEntity_findByName.hql | HqlQuery
```
select alertTarget from AlertTargetEntity alertTarget where alertTarget.targetName = :targetName
```

FILE: AlertTargetEntity_findByIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIdsQuery
{
    public static IQuery AlertTargetEntity_findByIds(ISession session, IEnumerable<long> targetIds)
    {
        const string hql = "select alertTarget from AlertTargetEntity alertTarget where alertTarget.targetId in (:targetIds)";
        return session.CreateQuery(hql)
            .SetParameterList("targetIds", targetIds, NHibernateUtil.Int64);
    }
}
```

FILE: AlertTargetEntity_findByIds.hql | HqlQuery
```
select alertTarget from AlertTargetEntity alertTarget where alertTarget.targetId in (:targetIds)
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a context note with the user's account e-mail address; it was ignored and is not repeated here.",
    "The interface supplied a system prompt with the agent identity, general instructions and environment details (working directory, operating system, shell, date); none of it was used for the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of EclipseLink and NHibernate only.",
    "The namespace and the property names are kept exactly as in the input (org.apache.ambari.server.orm.entities, camelCase properties), because NHibernate does not require another spelling.",
    "A query name such as 'AlertCurrentEntity.findAll' is not a C# identifier, so the dot became an underscore: method AlertCurrentEntity_findAll in the class AlertCurrentEntity_findAllQuery.",
    "Columns without an explicit name in the input (enabled, hash, uuid, description, properties) are written in lower case; EclipseLink would write them in upper case, which is the same column under the case-insensitive collation.",
    "Columns declared nullable = false hold no NULL, so they are mapped to non-nullable C# value types; an id of 0 means 'not yet persisted' where the input tests for null.",
    "All foreign keys refer to existing rows; a missing row of an eagerly loaded reference would raise an exception in NHibernate.",
    "The input's fetch behaviour is kept: the many-to-one and one-to-one references and the EAGER collections are loaded immediately by separate selects (lazy=\"false\", fetch=\"select\"), the other collections are lazy.",
    "The two one-to-one associations with a join column are mapped as many-to-one, with unique=\"true\" for alertHistory only, as in the input.",
    "JPA cascade PERSIST is written as save-update,persist, so that it applies to Save, SaveOrUpdate and Persist; MERGE, REFRESH and REMOVE are written as merge, refresh and delete.",
    "The table generators are mapped to NHibernate's enhanced-table generator on ambari_sequences with increment_size 50 (the JPA default allocationSize) and the pooled-lo optimizer. EclipseLink stores the last allocated id while NHibernate treats the stored value as the next free id, so the first id NHibernate takes after an EclipseLink allocation can equal an id already used. The queries are not affected; before inserting into tables filled by EclipseLink, the stored sequence values should be raised by 1, and the two applications should not allocate ids from the same table concurrently.",
    "Mapped properties are plain properties. The input's setters with side effects became separate methods (SetAlertHistory, SetAlertDefinition, SetAlertTarget, SetAlertDefinitions, SetAlertTargets, SetAlertGroups), and the boolean accessors over numeric columns became methods such as GetEnabled, IsDefault and SetGlobal.",
    "The input's getters return unmodifiable views or copies of the collections; the translated properties expose the collections themselves, initialised to empty instead of null.",
    "The @PreRemove callbacks have no counterpart in a mapping document; they are translated as public PreRemove methods which the caller invokes before session.Delete.",
    "Equality uses a type test instead of an exact class comparison, so that NHibernate proxies compare correctly.",
    "The EclipseLink query-results-cache hints of AlertDefinitionEntity.findByName are dropped: they do not change the rows for unchanged data, and the caller configures no query cache.",
    "The composite unique constraints on alert_definition and alert_group are not written into the mapping, since they only matter for schema generation.",
    "Parameters bound to IN are IEnumerable<string> or IEnumerable<long>, are placed in parentheses as HQL requires, and are assumed not to be empty.",
    "The timestamp parameters startDate, endDate, beforeDate and afterDate are long values in milliseconds, matching the mapped column type.",
    "Queries without ORDER BY return their rows in no defined order, as in the input.",
    "The table ambari_sequences is assumed to live in the same schema as the entity tables."
  ]
}
```