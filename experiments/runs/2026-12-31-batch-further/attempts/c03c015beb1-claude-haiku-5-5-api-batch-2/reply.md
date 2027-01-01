FILE: AlertCurrentEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.Objects;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.Lob;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

@Entity
@Table(name = "alert_current", schema = "{{schema}}")
@TableGenerator(name = "alert_current_id_generator", schema = "{{schema}}", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_current_id_seq", initialValue = 0)
public class AlertCurrentEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_current_id_generator")
  @Column(name = "alert_id", nullable = false, updatable = false)
  private Long alertId;

  @Column(name = "history_id", nullable = false, insertable = false, updatable = false)
  private Long historyId;

  @Column(name = "definition_id", nullable = false, insertable = false, updatable = false)
  private Long definitionId;

  @Column(name = "latest_timestamp", nullable = false)
  private Long latestTimestamp;

  @Column(name = "maintenance_state", length = 255)
  private String maintenanceState = "OFF";

  @Column(name = "original_timestamp", nullable = false)
  private Long originalTimestamp;

  @Lob
  @Column(name = "latest_text")
  private String latestText = null;

  @Column(name = "occurrences", nullable = false)
  private Long occurrences = Long.valueOf(1);

  @Column(name = "firmness", nullable = false)
  private String firmness = "HARD";

  @OneToOne(cascade = { CascadeType.PERSIST, CascadeType.REFRESH })
  @JoinColumn(name = "history_id", unique = true, nullable = false)
  private AlertHistoryEntity alertHistory;

  @OneToOne
  @JoinColumn(name = "definition_id", unique = false, nullable = false)
  private AlertDefinitionEntity alertDefinition;

  public Long getAlertId() { return alertId; }

  public void setAlertId(Long alertId) { this.alertId = alertId; }

  public Long getHistoryId() { return historyId; }

  public void setHistoryId(Long historyId) { this.historyId = historyId; }

  public Long getDefinitionId() { return definitionId; }

  public void setDefinitionId(Long definitionId) { this.definitionId = definitionId; }

  public Long getLatestTimestamp() { return latestTimestamp; }

  public void setLatestTimestamp(Long latestTimestamp) { this.latestTimestamp = latestTimestamp; }

  public String getMaintenanceState() { return maintenanceState; }

  public void setMaintenanceState(String maintenanceState) { this.maintenanceState = maintenanceState; }

  public Long getOriginalTimestamp() { return originalTimestamp; }

  public void setOriginalTimestamp(Long originalTimestamp) { this.originalTimestamp = originalTimestamp; }

  public String getLatestText() { return latestText; }

  public void setLatestText(String text) { latestText = text; }

  public Long getOccurrences() { return occurrences; }

  public void setOccurrences(long occurrences) { this.occurrences = occurrences; }

  public String getFirmness() { return firmness; }

  public void setFirmness(String firmness) { this.firmness = firmness; }

  public AlertHistoryEntity getAlertHistory() { return alertHistory; }

  public void setAlertHistory(AlertHistoryEntity alertHistory) {
    this.alertHistory = alertHistory;
    historyId = alertHistory.getAlertId();
    alertDefinition = alertHistory.getAlertDefinition();
    definitionId = alertHistory.getAlertDefinitionId();
    latestText = alertHistory.getAlertText();
  }

  public AlertDefinitionEntity getAlertDefinition() { return alertDefinition; }

  public void setAlertDefinition(AlertDefinitionEntity alertDefinition) { this.alertDefinition = alertDefinition; }

  @Override
  public boolean equals(Object object) {
    if (this == object) {
      return true;
    }
    if (object == null || getClass() != object.getClass()) {
      return false;
    }
    AlertCurrentEntity that = (AlertCurrentEntity) object;
    return Objects.equals(alertId, that.alertId) && Objects.equals(alertHistory, that.alertHistory);
  }

  @Override
  public int hashCode() {
    return Objects.hash(alertId, alertHistory);
  }
}
```

FILE: AlertDefinitionEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collections;
import java.util.HashSet;
import java.util.Iterator;
import java.util.Objects;
import java.util.Set;

import jakarta.persistence.Basic;
import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Lob;
import jakarta.persistence.ManyToMany;
import jakarta.persistence.PreRemove;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;
import jakarta.persistence.UniqueConstraint;

@Entity
@Table(name = "alert_definition", schema = "{{schema}}", uniqueConstraints = @UniqueConstraint(columnNames = { "cluster_id", "definition_name" }))
@TableGenerator(name = "alert_definition_id_generator", schema = "{{schema}}", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_definition_id_seq", initialValue = 0)
public class AlertDefinitionEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_definition_id_generator")
  @Column(name = "definition_id", nullable = false, updatable = false)
  private Long definitionId;

  @Lob
  @Basic
  @Column(name = "alert_source", nullable = false)
  private String source;

  @Column(name = "cluster_id", nullable = false)
  private Long clusterId;

  @Column(name = "component_name", length = 255)
  private String componentName;

  @Column(name = "definition_name", nullable = false, length = 255)
  private String definitionName;

  @Column(name = "label", nullable = true, length = 255)
  private String label;

  @Column(name = "help_url", nullable = true, length = 512)
  private String helpURL;

  @Lob
  @Basic
  @Column(name = "description", nullable = true)
  private String description;

  @Column(name = "scope", length = 255)
  private String scope;

  @Column(name = "enabled", nullable = false)
  private Integer enabled = Integer.valueOf(1);

  @Column(name = "hash", nullable = false, length = 64)
  private String hash;

  @Column(name = "schedule_interval", nullable = false)
  private Integer scheduleInterval;

  @Column(name = "service_name", nullable = false, length = 255)
  private String serviceName;

  @Column(name = "source_type", nullable = false, length = 255)
  private String sourceType;

  @Column(name = "ignore_host", nullable = false)
  private Integer ignoreHost = Integer.valueOf(0);

  @Column(name = "repeat_tolerance", nullable = false)
  private Integer repeatTolerance = Integer.valueOf(1);

  @Column(name = "repeat_tolerance_enabled", nullable = false)
  private Short repeatToleranceEnabled = Short.valueOf((short) 0);

  @ManyToMany(mappedBy = "alertDefinitions", cascade = { CascadeType.PERSIST, CascadeType.MERGE, CascadeType.REFRESH })
  private Set<AlertGroupEntity> alertGroups;

  public Long getDefinitionId() { return definitionId; }

  public void setDefinitionId(Long definitionId) { this.definitionId = definitionId; }

  public String getSource() { return source; }

  public void setSource(String alertSource) { source = alertSource; }

  public Long getClusterId() { return clusterId; }

  public void setClusterId(Long clusterId) { this.clusterId = clusterId; }

  public String getComponentName() { return componentName; }

  public void setComponentName(String componentName) { this.componentName = componentName; }

  public String getScope() { return scope; }

  public void setScope(String scope) { this.scope = scope; }

  public String getDefinitionName() { return definitionName; }

  public void setDefinitionName(String definitionName) { this.definitionName = definitionName; }

  public boolean getEnabled() { return !Objects.equals(enabled, 0); }

  public void setEnabled(boolean enabled) { this.enabled = enabled ? Integer.valueOf(1) : Integer.valueOf(0); }

  public boolean isHostIgnored() { return !Objects.equals(ignoreHost, 0); }

  public void setHostIgnored(boolean ignoreHost) { this.ignoreHost = ignoreHost ? Integer.valueOf(1) : Integer.valueOf(0); }

  public String getHash() { return hash; }

  public void setHash(String hash) { this.hash = hash; }

  public Integer getScheduleInterval() { return scheduleInterval; }

  public void setScheduleInterval(Integer scheduleInterval) { this.scheduleInterval = scheduleInterval; }

  public String getServiceName() { return serviceName; }

  public void setServiceName(String serviceName) { this.serviceName = serviceName; }

  public String getSourceType() { return sourceType; }

  public void setSourceType(String sourceType) { this.sourceType = sourceType; }

  public Set<AlertGroupEntity> getAlertGroups() { return Collections.unmodifiableSet(alertGroups); }

  public void setAlertGroups(Set<AlertGroupEntity> alertGroups) { this.alertGroups = alertGroups; }

  public void setLabel(String label) { this.label = label; }

  public String getLabel() { return label; }

  public String getHelpURL() { return helpURL; }

  public void setHelpURL(String helpURL) { this.helpURL = helpURL; }

  public String getDescription() { return description; }

  public void setDescription(String description) { this.description = description; }

  public int getRepeatTolerance() { return repeatTolerance; }

  public void setRepeatTolerance(int repeatTolerance) { this.repeatTolerance = repeatTolerance; }

  public boolean isRepeatToleranceEnabled() { return !Objects.equals(repeatToleranceEnabled, (short) 0); }

  public void setRepeatToleranceEnabled(boolean enabled) {
    repeatToleranceEnabled = enabled ? Short.valueOf((short) 1) : Short.valueOf((short) 0);
  }

  protected void addAlertGroup(AlertGroupEntity alertGroup) {
    if (null == alertGroups) {
      alertGroups = new HashSet<>();
    }
    alertGroups.add(alertGroup);
  }

  protected void removeAlertGroup(AlertGroupEntity alertGroup) {
    if (null != alertGroups && alertGroups.contains(alertGroup)) {
      alertGroups.remove(alertGroup);
    }
  }

  @PreRemove
  public void preRemove() {
    if (null == alertGroups || alertGroups.size() == 0) {
      return;
    }
    Iterator<AlertGroupEntity> iterator = alertGroups.iterator();
    while (iterator.hasNext()) {
      AlertGroupEntity group = iterator.next();
      iterator.remove();
      group.removeAlertDefinition(this);
    }
  }

  @Override
  public boolean equals(Object object) {
    if (this == object) {
      return true;
    }
    if (object == null || getClass() != object.getClass()) {
      return false;
    }
    AlertDefinitionEntity that = (AlertDefinitionEntity) object;
    if (null != definitionId) {
      return Objects.equals(definitionId, that.definitionId);
    }
    return Objects.equals(definitionId, that.definitionId) &&
        Objects.equals(clusterId, that.clusterId) &&
        Objects.equals(definitionName, that.definitionName);
  }

  @Override
  public int hashCode() {
    if (null != definitionId) {
      return definitionId.hashCode();
    }
    return Objects.hash(definitionId, clusterId, definitionName);
  }
}
```

FILE: AlertGroupEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collections;
import java.util.HashSet;
import java.util.Objects;
import java.util.Set;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.JoinTable;
import jakarta.persistence.ManyToMany;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;
import jakarta.persistence.UniqueConstraint;

@Entity
@Table(name = "alert_group", schema = "{{schema}}", uniqueConstraints = @UniqueConstraint(columnNames = { "cluster_id", "group_name" }))
@TableGenerator(name = "alert_group_id_generator", schema = "{{schema}}", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_group_id_seq", initialValue = 0)
public class AlertGroupEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_group_id_generator")
  @Column(name = "group_id", nullable = false, updatable = false)
  private Long groupId;

  @Column(name = "cluster_id", nullable = false)
  private Long clusterId;

  @Column(name = "group_name", nullable = false, length = 255)
  private String groupName;

  @Column(name = "is_default", nullable = false)
  private Integer isDefault = Integer.valueOf(0);

  @Column(name = "service_name", nullable = true, length = 255)
  private String serviceName;

  @ManyToMany(cascade = CascadeType.MERGE)
  @JoinTable(
      name = "alert_grouping",
      schema = "{{schema}}",
      joinColumns = { @JoinColumn(name = "group_id", nullable = false) },
      inverseJoinColumns = { @JoinColumn(name = "definition_id", nullable = false) })
  private Set<AlertDefinitionEntity> alertDefinitions;

  @ManyToMany(fetch = FetchType.EAGER, cascade = { CascadeType.MERGE, CascadeType.REFRESH })
  @JoinTable(
      name = "alert_group_target",
      schema = "{{schema}}",
      joinColumns = { @JoinColumn(name = "group_id", nullable = false) },
      inverseJoinColumns = { @JoinColumn(name = "target_id", nullable = false) })
  private Set<AlertTargetEntity> alertTargets;

  public Long getGroupId() { return groupId; }

  public void setGroupId(Long groupId) { this.groupId = groupId; }

  public Long getClusterId() { return clusterId; }

  public void setClusterId(Long clusterId) { this.clusterId = clusterId; }

  public String getGroupName() { return groupName; }

  public void setGroupName(String groupName) { this.groupName = groupName; }

  public boolean isDefault() { return isDefault != 0; }

  public void setDefault(boolean isDefault) { this.isDefault = isDefault ? Integer.valueOf(1) : Integer.valueOf(0); }

  public String getServiceName() { return serviceName; }

  public void setServiceName(String serviceName) { this.serviceName = serviceName; }

  public Set<AlertDefinitionEntity> getAlertDefinitions() {
    if (null == alertDefinitions) {
      alertDefinitions = new HashSet<>();
    }
    return Collections.unmodifiableSet(alertDefinitions);
  }

  public void setAlertDefinitions(Set<AlertDefinitionEntity> alertDefinitions) {
    if (null != this.alertDefinitions) {
      for (AlertDefinitionEntity definition : this.alertDefinitions) {
        definition.removeAlertGroup(this);
      }
    }
    this.alertDefinitions = alertDefinitions;
    if (null != alertDefinitions) {
      for (AlertDefinitionEntity definition : alertDefinitions) {
        definition.addAlertGroup(this);
      }
    }
  }

  public void addAlertDefinition(AlertDefinitionEntity definition) {
    if (null == alertDefinitions) {
      alertDefinitions = new HashSet<>();
    }
    alertDefinitions.add(definition);
    definition.addAlertGroup(this);
  }

  public void removeAlertDefinition(AlertDefinitionEntity definition) {
    if (null != alertDefinitions) {
      alertDefinitions.remove(definition);
    }
    definition.removeAlertGroup(this);
  }

  public Set<AlertTargetEntity> getAlertTargets() {
    if (null == alertTargets) {
      return Collections.emptySet();
    }
    return Collections.unmodifiableSet(alertTargets);
  }

  public void addAlertTarget(AlertTargetEntity alertTarget) {
    if (null == alertTargets) {
      alertTargets = new HashSet<>();
    }
    alertTargets.add(alertTarget);
    alertTarget.addAlertGroup(this);
  }

  public void removeAlertTarget(AlertTargetEntity alertTarget) {
    if (null != alertTargets) {
      alertTargets.remove(alertTarget);
    }
    alertTarget.removeAlertGroup(this);
  }

  public void setAlertTargets(Set<AlertTargetEntity> alertTargets) {
    if (null != this.alertTargets) {
      Set<AlertTargetEntity> copyOfAssociatedTargets = new HashSet<>(this.alertTargets);
      for (AlertTargetEntity target : copyOfAssociatedTargets) {
        target.removeAlertGroup(this);
      }
    }
    if (null != alertTargets) {
      for (AlertTargetEntity target : alertTargets) {
        target.addAlertGroup(this);
      }
    }
    this.alertTargets = alertTargets;
  }

  @Override
  public boolean equals(Object object) {
    if (this == object) {
      return true;
    }
    if (object == null || getClass() != object.getClass()) {
      return false;
    }
    AlertGroupEntity that = (AlertGroupEntity) object;
    if (null != groupId) {
      return Objects.equals(groupId, that.groupId);
    }
    return Objects.equals(groupId, that.groupId) &&
        Objects.equals(clusterId, that.clusterId) &&
        Objects.equals(groupName, that.groupName) &&
        Objects.equals(serviceName, that.serviceName);
  }

  @Override
  public int hashCode() {
    if (null != groupId) {
      return groupId.hashCode();
    }
    return Objects.hash(groupId, clusterId, groupName, serviceName);
  }
}
```

FILE: AlertHistoryEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.Lob;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

@Entity
@Table(name = "alert_history", schema = "{{schema}}")
@TableGenerator(name = "alert_history_id_generator", schema = "{{schema}}", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_history_id_seq", initialValue = 0)
public class AlertHistoryEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_history_id_generator")
  @Column(name = "alert_id", nullable = false, updatable = false)
  private Long alertId;

  @Column(name = "alert_instance", length = 255)
  private String alertInstance;

  @Column(name = "alert_label", length = 1024)
  private String alertLabel;

  @Column(name = "alert_state", nullable = false, length = 255)
  private String alertState;

  @Lob
  @Column(name = "alert_text")
  private String alertText;

  @Column(name = "alert_timestamp", nullable = false)
  private Long alertTimestamp;

  @Column(name = "cluster_id", nullable = false)
  private Long clusterId;

  @Column(name = "component_name", length = 255)
  private String componentName;

  @Column(name = "host_name", length = 255)
  private String hostName;

  @Column(name = "service_name", nullable = false, length = 255)
  private String serviceName;

  @ManyToOne
  @JoinColumn(name = "alert_definition_id", nullable = false)
  private AlertDefinitionEntity alertDefinition;

  @Column(name = "alert_definition_id", nullable = false, insertable = false, updatable = false)
  private Long alertDefinitionId;

  public Long getAlertId() { return alertId; }

  public void setAlertId(Long alertId) { this.alertId = alertId; }

  public String getAlertInstance() { return alertInstance; }

  public void setAlertInstance(String alertInstance) { this.alertInstance = alertInstance; }

  public String getAlertLabel() { return alertLabel; }

  public void setAlertLabel(String alertLabel) { this.alertLabel = alertLabel; }

  public String getAlertState() { return alertState; }

  public void setAlertState(String alertState) { this.alertState = alertState; }

  public String getAlertText() { return alertText; }

  public void setAlertText(String alertText) { this.alertText = alertText; }

  public Long getAlertTimestamp() { return alertTimestamp; }

  public void setAlertTimestamp(Long alertTimestamp) { this.alertTimestamp = alertTimestamp; }

  public Long getClusterId() { return clusterId; }

  public void setClusterId(Long clusterId) { this.clusterId = clusterId; }

  public String getComponentName() { return componentName; }

  public void setComponentName(String componentName) { this.componentName = componentName; }

  public String getHostName() { return hostName; }

  public void setHostName(String hostName) { this.hostName = hostName; }

  public String getServiceName() { return serviceName; }

  public void setServiceName(String serviceName) { this.serviceName = serviceName; }

  public AlertDefinitionEntity getAlertDefinition() { return alertDefinition; }

  public void setAlertDefinition(AlertDefinitionEntity alertDefinition) {
    this.alertDefinition = alertDefinition;
    alertDefinitionId = alertDefinition.getDefinitionId();
  }

  public Long getAlertDefinitionId() { return alertDefinitionId; }

  public void setAlertDefinitionId(Long alertDefinitionId) { this.alertDefinitionId = alertDefinitionId; }

  @Override
  public boolean equals(Object object) {
    if (this == object) {
      return true;
    }
    if (object == null || getClass() != object.getClass()) {
      return false;
    }
    AlertHistoryEntity that = (AlertHistoryEntity) object;
    if (null != alertId) {
      return Objects.equals(alertId, that.alertId);
    }
    return Objects.equals(alertId, that.alertId) &&
        Objects.equals(clusterId, that.clusterId) &&
        Objects.equals(alertInstance, that.alertInstance) &&
        Objects.equals(alertLabel, that.alertLabel) &&
        Objects.equals(alertState, that.alertState) &&
        Objects.equals(alertText, that.alertText) &&
        Objects.equals(alertTimestamp, that.alertTimestamp) &&
        Objects.equals(serviceName, that.serviceName) &&
        Objects.equals(componentName, that.componentName) &&
        Objects.equals(hostName, that.hostName) &&
        Objects.equals(alertDefinition, that.alertDefinition);
  }

  @Override
  public int hashCode() {
    if (null != alertId) {
      return alertId.hashCode();
    }
    return Objects.hash(alertId, clusterId, alertInstance, alertLabel, alertState, alertText,
        alertTimestamp, serviceName, componentName, hostName, alertDefinition);
  }

  public int getAlertDefinitionHash() {
    return this.getAlertDefinition().hashCode();
  }
}
```

FILE: AlertNoticeEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.Objects;

import jakarta.persistence.Basic;
import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

@Entity
@Table(name = "alert_notice", schema = "{{schema}}")
@TableGenerator(name = "alert_notice_id_generator", schema = "{{schema}}", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_notice_id_seq", initialValue = 0)
public class AlertNoticeEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_notice_id_generator")
  @Column(name = "notification_id", nullable = false, updatable = false)
  private Long notificationId;

  @Column(name = "notify_state", nullable = false, length = 255)
  private String notifyState;

  @Basic
  @Column(name = "uuid", nullable = false, length = 64, unique = true)
  private String uuid;

  @ManyToOne
  @JoinColumn(name = "history_id", nullable = false)
  private AlertHistoryEntity alertHistory;

  @Column(name = "history_id", nullable = false, insertable = false, updatable = false)
  private Long historyId;

  @ManyToOne(cascade = { CascadeType.MERGE, CascadeType.REFRESH })
  @JoinColumn(name = "target_id", nullable = false)
  private AlertTargetEntity alertTarget;

  public Long getNotificationId() { return notificationId; }

  public void setNotificationId(Long notificationId) { this.notificationId = notificationId; }

  public String getNotifyState() { return notifyState; }

  public void setNotifyState(String notifyState) { this.notifyState = notifyState; }

  public String getUuid() { return uuid; }

  public void setUuid(String uuid) { this.uuid = uuid; }

  public AlertHistoryEntity getAlertHistory() { return alertHistory; }

  public void setAlertHistory(AlertHistoryEntity alertHistory) {
    this.alertHistory = alertHistory;
    historyId = alertHistory.getAlertId();
  }

  public Long getHistoryId() { return historyId; }

  public void setHistoryId(Long historyId) { this.historyId = historyId; }

  public AlertTargetEntity getAlertTarget() { return alertTarget; }

  public void setAlertTarget(AlertTargetEntity alertTarget) {
    this.alertTarget = alertTarget;
    alertTarget.addAlertNotice(this);
  }

  @Override
  public boolean equals(Object object) {
    if (this == object) {
      return true;
    }
    if (object == null || getClass() != object.getClass()) {
      return false;
    }
    AlertNoticeEntity that = (AlertNoticeEntity) object;
    return Objects.equals(uuid, that.uuid);
  }

  @Override
  public int hashCode() {
    return null != uuid ? uuid.hashCode() : 0;
  }
}
```

FILE: AlertTargetEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collections;
import java.util.HashSet;
import java.util.List;
import java.util.Objects;
import java.util.Set;

import jakarta.persistence.Basic;
import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Lob;
import jakarta.persistence.ManyToMany;
import jakarta.persistence.OneToMany;
import jakarta.persistence.PreRemove;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

@Entity
@Table(name = "alert_target", schema = "{{schema}}")
@TableGenerator(name = "alert_target_id_generator", schema = "{{schema}}", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_target_id_seq", initialValue = 0)
public class AlertTargetEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_target_id_generator")
  @Column(name = "target_id", nullable = false, updatable = false)
  private Long targetId;

  @Column(name = "description", length = 1024)
  private String description;

  @Column(name = "notification_type", nullable = false, length = 64)
  private String notificationType;

  @Lob
  @Basic
  @Column(name = "properties")
  private String properties;

  @Column(name = "target_name", unique = true, nullable = false, length = 255)
  private String targetName;

  @Column(name = "is_global", nullable = false)
  private Short isGlobal = Short.valueOf((short) 0);

  @Column(name = "is_enabled", nullable = false)
  private Short isEnabled = Short.valueOf((short) 1);

  @ManyToMany(fetch = FetchType.EAGER, mappedBy = "alertTargets", cascade = { CascadeType.MERGE, CascadeType.REFRESH })
  private Set<AlertGroupEntity> alertGroups;

  @OneToMany(cascade = CascadeType.REMOVE, mappedBy = "alertTarget")
  private List<AlertNoticeEntity> alertNotices;

  public Long getTargetId() { return targetId; }

  public void setTargetId(Long targetId) { this.targetId = targetId; }

  public String getDescription() { return description; }

  public void setDescription(String description) { this.description = description; }

  public String getNotificationType() { return notificationType; }

  public void setNotificationType(String notificationType) { this.notificationType = notificationType; }

  public String getProperties() { return properties; }

  public void setProperties(String properties) { this.properties = properties; }

  public String getTargetName() { return targetName; }

  public boolean isGlobal() { return isGlobal != 0; }

  public void setGlobal(boolean isGlobal) { this.isGlobal = isGlobal ? (short) 1 : (short) 0; }

  public boolean isEnabled() { return isEnabled != 0; }

  public void setEnabled(boolean isEnabled) { this.isEnabled = isEnabled ? (short) 1 : (short) 0; }

  public void setTargetName(String targetName) { this.targetName = targetName; }

  public Set<AlertGroupEntity> getAlertGroups() {
    if (null == alertGroups) {
      return Collections.emptySet();
    }
    return Collections.unmodifiableSet(new HashSet<>(alertGroups));
  }

  public void setAlertGroups(Set<AlertGroupEntity> alertGroups) {
    Set<AlertGroupEntity> groups = getAlertGroups();
    for (AlertGroupEntity group : groups) {
      group.removeAlertTarget(this);
    }
    this.alertGroups = alertGroups;
    if (null != alertGroups) {
      for (AlertGroupEntity group : alertGroups) {
        group.addAlertTarget(this);
      }
    }
  }

  protected void addAlertGroup(AlertGroupEntity alertGroup) {
    if (null == alertGroups) {
      alertGroups = new HashSet<>();
    }
    alertGroups.add(alertGroup);
  }

  protected void removeAlertGroup(AlertGroupEntity alertGroup) {
    if (null != alertGroups) {
      alertGroups.remove(alertGroup);
    }
  }

  protected void addAlertNotice(AlertNoticeEntity notice) {
    if (null == alertNotices) {
      alertNotices = new java.util.ArrayList<>();
    }
    alertNotices.add(notice);
  }

  public List<AlertNoticeEntity> getAlertNotices() { return alertNotices; }

  public void setAlertNotices(List<AlertNoticeEntity> alertNotices) { this.alertNotices = alertNotices; }

  @PreRemove
  public void preRemove() {
    Set<AlertGroupEntity> groups = getAlertGroups();
    if (!groups.isEmpty()) {
      for (AlertGroupEntity group : groups) {
        group.removeAlertTarget(this);
      }
    }
  }

  @Override
  public boolean equals(Object object) {
    if (this == object) {
      return true;
    }
    if (object == null || getClass() != object.getClass()) {
      return false;
    }
    AlertTargetEntity that = (AlertTargetEntity) object;
    if (null != targetId) {
      return Objects.equals(targetId, that.targetId);
    }
    return Objects.equals(targetId, that.targetId) &&
        Objects.equals(targetName, that.targetName) &&
        Objects.equals(notificationType, that.notificationType) &&
        Objects.equals(isEnabled, that.isEnabled) &&
        Objects.equals(description, that.description) &&
        Objects.equals(isGlobal, that.isGlobal);
  }

  @Override
  public int hashCode() {
    if (null != targetId) {
      return targetId.hashCode();
    }
    return Objects.hash(targetId, targetName, notificationType, isEnabled, description, isGlobal);
  }
}
```

FILE: AlertCurrentEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindAll {

  public static final String JPQL = "SELECT alert FROM AlertCurrentEntity alert";

  public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findAll(EntityManager em) {
    return em.createQuery(JPQL, AlertCurrentEntity.class);
  }
}
```

FILE: AlertCurrentEntity_findAll.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert
```

FILE: AlertCurrentEntityFindByCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByCluster {

  public static final String JPQL = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId";

  public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findByCluster(EntityManager em, Long clusterId) {
    return em.createQuery(JPQL, AlertCurrentEntity.class).setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertCurrentEntity_findByCluster.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId
```

FILE: AlertCurrentEntityFindByDefinitionId.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByDefinitionId {

  public static final String JPQL = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId";

  public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findByDefinitionId(EntityManager em, Long definitionId) {
    return em.createQuery(JPQL, AlertCurrentEntity.class).setParameter("definitionId", definitionId);
  }
}
```

FILE: AlertCurrentEntity_findByDefinitionId.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId
```

FILE: AlertCurrentEntityFindByService.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByService {

  public static final String JPQL = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist";

  public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findByService(EntityManager em, Long clusterId, String serviceName, List<String> inlist) {
    return em.createQuery(JPQL, AlertCurrentEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("serviceName", serviceName)
        .setParameter("inlist", inlist);
  }
}
```

FILE: AlertCurrentEntity_findByService.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist
```

FILE: AlertCurrentEntityFindByHostAndName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByHostAndName {

  public static final String JPQL = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName";

  public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findByHostAndName(EntityManager em, Long clusterId, String definitionName, String hostName) {
    return em.createQuery(JPQL, AlertCurrentEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("definitionName", definitionName)
        .setParameter("hostName", hostName);
  }
}
```

FILE: AlertCurrentEntity_findByHostAndName.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntityFindByNameAndNoHost.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByNameAndNoHost {

  public static final String JPQL = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL";

  public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findByNameAndNoHost(EntityManager em, Long clusterId, String definitionName) {
    return em.createQuery(JPQL, AlertCurrentEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("definitionName", definitionName);
  }
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL
```

FILE: AlertCurrentEntityFindByHostComponent.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByHostComponent {

  public static final String JPQL = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName";

  public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findByHostComponent(EntityManager em, String serviceName, String componentName, String hostName) {
    return em.createQuery(JPQL, AlertCurrentEntity.class)
        .setParameter("serviceName", serviceName)
        .setParameter("componentName", componentName)
        .setParameter("hostName", hostName);
  }
}
```

FILE: AlertCurrentEntity_findByHostComponent.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntityFindByHost.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByHost {

  public static final String JPQL = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName";

  public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findByHost(EntityManager em, String hostName) {
    return em.createQuery(JPQL, AlertCurrentEntity.class).setParameter("hostName", hostName);
  }
}
```

FILE: AlertCurrentEntity_findByHost.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntityFindByServiceName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByServiceName {

  public static final String JPQL = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName";

  public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findByServiceName(EntityManager em, String serviceName) {
    return em.createQuery(JPQL, AlertCurrentEntity.class).setParameter("serviceName", serviceName);
  }
}
```

FILE: AlertCurrentEntity_findByServiceName.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName
```

FILE: AlertCurrentEntityFindDisabled.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindDisabled {

  public static final String JPQL = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0";

  public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findDisabled(EntityManager em) {
    return em.createQuery(JPQL, AlertCurrentEntity.class);
  }
}
```

FILE: AlertCurrentEntity_findDisabled.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0
```

FILE: AlertDefinitionEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindAll {

  public static final String JPQL = "SELECT ad FROM AlertDefinitionEntity ad";

  public static TypedQuery<AlertDefinitionEntity> AlertDefinitionEntity_findAll(EntityManager em) {
    return em.createQuery(JPQL, AlertDefinitionEntity.class);
  }
}
```

FILE: AlertDefinitionEntity_findAll.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad
```

FILE: AlertDefinitionEntityFindAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindAllInCluster {

  public static final String JPQL = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId";

  public static TypedQuery<AlertDefinitionEntity> AlertDefinitionEntity_findAllInCluster(EntityManager em, Long clusterId) {
    return em.createQuery(JPQL, AlertDefinitionEntity.class).setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertDefinitionEntity_findAllInCluster.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindAllEnabledInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindAllEnabledInCluster {

  public static final String JPQL = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1";

  public static TypedQuery<AlertDefinitionEntity> AlertDefinitionEntity_findAllEnabledInCluster(EntityManager em, Long clusterId) {
    return em.createQuery(JPQL, AlertDefinitionEntity.class).setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1
```

FILE: AlertDefinitionEntityFindByName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindByName {

  public static final String JPQL = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId";

  public static TypedQuery<AlertDefinitionEntity> AlertDefinitionEntity_findByName(EntityManager em, String definitionName, Long clusterId) {
    return em.createQuery(JPQL, AlertDefinitionEntity.class)
        .setParameter("definitionName", definitionName)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertDefinitionEntity_findByName.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByService.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindByService {

  public static final String JPQL = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId";

  public static TypedQuery<AlertDefinitionEntity> AlertDefinitionEntity_findByService(EntityManager em, String serviceName, Long clusterId) {
    return em.createQuery(JPQL, AlertDefinitionEntity.class)
        .setParameter("serviceName", serviceName)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertDefinitionEntity_findByService.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByServiceAndComponent.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindByServiceAndComponent {

  public static final String JPQL = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId";

  public static TypedQuery<AlertDefinitionEntity> AlertDefinitionEntity_findByServiceAndComponent(EntityManager em, String serviceName, String componentName, Long clusterId) {
    return em.createQuery(JPQL, AlertDefinitionEntity.class)
        .setParameter("serviceName", serviceName)
        .setParameter("componentName", componentName)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindByIds {

  public static final String JPQL = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds";

  public static TypedQuery<AlertDefinitionEntity> AlertDefinitionEntity_findByIds(EntityManager em, List<Long> definitionIds) {
    return em.createQuery(JPQL, AlertDefinitionEntity.class).setParameter("definitionIds", definitionIds);
  }
}
```

FILE: AlertDefinitionEntity_findByIds.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds
```

FILE: AlertDefinitionEntityFindBySourceType.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindBySourceType {

  public static final String JPQL = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType";

  public static TypedQuery<AlertDefinitionEntity> AlertDefinitionEntity_findBySourceType(EntityManager em, Long clusterId, String sourceType) {
    return em.createQuery(JPQL, AlertDefinitionEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("sourceType", sourceType);
  }
}
```

FILE: AlertDefinitionEntity_findBySourceType.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType
```

FILE: AlertGroupEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntityFindAll {

  public static final String JPQL = "SELECT alertGroup FROM AlertGroupEntity alertGroup";

  public static TypedQuery<AlertGroupEntity> AlertGroupEntity_findAll(EntityManager em) {
    return em.createQuery(JPQL, AlertGroupEntity.class);
  }
}
```

FILE: AlertGroupEntity_findAll.jpql | JpqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup
```

FILE: AlertGroupEntityFindAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntityFindAllInCluster {

  public static final String JPQL = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId";

  public static TypedQuery<AlertGroupEntity> AlertGroupEntity_findAllInCluster(EntityManager em, Long clusterId) {
    return em.createQuery(JPQL, AlertGroupEntity.class).setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertGroupEntity_findAllInCluster.jpql | JpqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntityFindByNameInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntityFindByNameInCluster {

  public static final String JPQL = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId";

  public static TypedQuery<AlertGroupEntity> AlertGroupEntity_findByNameInCluster(EntityManager em, String groupName, Long clusterId) {
    return em.createQuery(JPQL, AlertGroupEntity.class)
        .setParameter("groupName", groupName)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertGroupEntity_findByNameInCluster.jpql | JpqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntityFindServiceDefaultGroup.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntityFindServiceDefaultGroup {

  public static final String JPQL = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1";

  public static TypedQuery<AlertGroupEntity> AlertGroupEntity_findServiceDefaultGroup(EntityManager em, Long clusterId, String serviceName) {
    return em.createQuery(JPQL, AlertGroupEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("serviceName", serviceName);
  }
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.jpql | JpqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1
```

FILE: AlertGroupEntityFindByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntityFindByIds {

  public static final String JPQL = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds";

  public static TypedQuery<AlertGroupEntity> AlertGroupEntity_findByIds(EntityManager em, List<Long> groupIds) {
    return em.createQuery(JPQL, AlertGroupEntity.class).setParameter("groupIds", groupIds);
  }
}
```

FILE: AlertGroupEntity_findByIds.jpql | JpqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds
```

FILE: AlertHistoryEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAll {

  public static final String JPQL = "SELECT alertHistory FROM AlertHistoryEntity alertHistory";

  public static TypedQuery<AlertHistoryEntity> AlertHistoryEntity_findAll(EntityManager em) {
    return em.createQuery(JPQL, AlertHistoryEntity.class);
  }
}
```

FILE: AlertHistoryEntity_findAll.jpql | JpqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory
```

FILE: AlertHistoryEntityFindAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAllInCluster {

  public static final String JPQL = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId";

  public static TypedQuery<AlertHistoryEntity> AlertHistoryEntity_findAllInCluster(EntityManager em, Long clusterId) {
    return em.createQuery(JPQL, AlertHistoryEntity.class).setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertHistoryEntity_findAllInCluster.jpql | JpqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId
```

FILE: AlertHistoryEntityFindAllInClusterWithState.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAllInClusterWithState {

  public static final String JPQL = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates";

  public static TypedQuery<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterWithState(EntityManager em, Long clusterId, List<String> alertStates) {
    return em.createQuery(JPQL, AlertHistoryEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("alertStates", alertStates);
  }
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.jpql | JpqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDates.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAllInClusterBetweenDates {

  public static final String JPQL = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate";

  public static TypedQuery<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterBetweenDates(EntityManager em, Long clusterId, Long startDate, Long endDate) {
    return em.createQuery(JPQL, AlertHistoryEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("startDate", startDate)
        .setParameter("endDate", endDate);
  }
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.jpql | JpqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAllInClusterBeforeDate {

  public static final String JPQL = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate";

  public static TypedQuery<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterBeforeDate(EntityManager em, Long clusterId, Long beforeDate) {
    return em.createQuery(JPQL, AlertHistoryEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("beforeDate", beforeDate);
  }
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.jpql | JpqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class AlertHistoryEntityFindAllIdsInClusterBeforeDate {

  public static final String JPQL = "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate";

  public static Query AlertHistoryEntity_findAllIdsInClusterBeforeDate(EntityManager em, Long clusterId, Long beforeDate) {
    return em.createQuery(JPQL)
        .setParameter("clusterId", clusterId)
        .setParameter("beforeDate", beforeDate);
  }
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.jpql | JpqlQuery
```
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAllInClusterAfterDate {

  public static final String JPQL = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate";

  public static TypedQuery<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterAfterDate(EntityManager em, Long clusterId, Long afterDate) {
    return em.createQuery(JPQL, AlertHistoryEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("afterDate", afterDate);
  }
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.jpql | JpqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class AlertHistoryEntityFindHistoryIdsByDefinitionId {

  public static final String JPQL = "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId";

  public static Query AlertHistoryEntity_findHistoryIdsByDefinitionId(EntityManager em, Long definitionId) {
    return em.createQuery(JPQL).setParameter("definitionId", definitionId);
  }
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.jpql | JpqlQuery
```
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId
```

FILE: AlertNoticeEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntityFindAll {

  public static final String JPQL = "SELECT notice FROM AlertNoticeEntity notice";

  public static TypedQuery<AlertNoticeEntity> AlertNoticeEntity_findAll(EntityManager em) {
    return em.createQuery(JPQL, AlertNoticeEntity.class);
  }
}
```

FILE: AlertNoticeEntity_findAll.jpql | JpqlQuery
```
SELECT notice FROM AlertNoticeEntity notice
```

FILE: AlertNoticeEntityFindByState.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntityFindByState {

  public static final String JPQL = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId";

  public static TypedQuery<AlertNoticeEntity> AlertNoticeEntity_findByState(EntityManager em, String notifyState) {
    return em.createQuery(JPQL, AlertNoticeEntity.class).setParameter("notifyState", notifyState);
  }
}
```

FILE: AlertNoticeEntity_findByState.jpql | JpqlQuery
```
SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId
```

FILE: AlertNoticeEntityFindByUuid.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntityFindByUuid {

  public static final String JPQL = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid";

  public static TypedQuery<AlertNoticeEntity> AlertNoticeEntity_findByUuid(EntityManager em, String uuid) {
    return em.createQuery(JPQL, AlertNoticeEntity.class).setParameter("uuid", uuid);
  }
}
```

FILE: AlertNoticeEntity_findByUuid.jpql | JpqlQuery
```
SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid
```

FILE: AlertNoticeEntityFindByHistoryIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntityFindByHistoryIds {

  public static final String JPQL = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds";

  public static TypedQuery<AlertNoticeEntity> AlertNoticeEntity_findByHistoryIds(EntityManager em, List<Long> historyIds) {
    return em.createQuery(JPQL, AlertNoticeEntity.class).setParameter("historyIds", historyIds);
  }
}
```

FILE: AlertNoticeEntity_findByHistoryIds.jpql | JpqlQuery
```
SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds
```

FILE: AlertTargetEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntityFindAll {

  public static final String JPQL = "SELECT alertTarget FROM AlertTargetEntity alertTarget";

  public static TypedQuery<AlertTargetEntity> AlertTargetEntity_findAll(EntityManager em) {
    return em.createQuery(JPQL, AlertTargetEntity.class);
  }
}
```

FILE: AlertTargetEntity_findAll.jpql | JpqlQuery
```
SELECT alertTarget FROM AlertTargetEntity alertTarget
```

FILE: AlertTargetEntityFindAllGlobal.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntityFindAllGlobal {

  public static final String JPQL = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1";

  public static TypedQuery<AlertTargetEntity> AlertTargetEntity_findAllGlobal(EntityManager em) {
    return em.createQuery(JPQL, AlertTargetEntity.class);
  }
}
```

FILE: AlertTargetEntity_findAllGlobal.jpql | JpqlQuery
```
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1
```

FILE: AlertTargetEntityFindByName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntityFindByName {

  public static final String JPQL = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName";

  public static TypedQuery<AlertTargetEntity> AlertTargetEntity_findByName(EntityManager em, String targetName) {
    return em.createQuery(JPQL, AlertTargetEntity.class).setParameter("targetName", targetName);
  }
}
```

FILE: AlertTargetEntity_findByName.jpql | JpqlQuery
```
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName
```

FILE: AlertTargetEntityFindByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntityFindByIds {

  public static final String JPQL = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds";

  public static TypedQuery<AlertTargetEntity> AlertTargetEntity_findByIds(EntityManager em, List<Long> targetIds) {
    return em.createQuery(JPQL, AlertTargetEntity.class).setParameter("targetIds", targetIds);
  }
}
```

FILE: AlertTargetEntity_findByIds.jpql | JpqlQuery
```
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds
```

REPORT:
```json
{
  "model": "Claude (Anthropic model; exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package org.apache.ambari.server.orm.entities is kept from the input namespace.",
    "Each named query became one query class plus one .jpql file; the method and .jpql base name is the query name with the dot replaced by an underscore (e.g. AlertCurrentEntity_findAll), because a method name cannot contain a dot and the .jpql names must be unique.",
    "Query parameter Java types were inferred from the mapped attribute types: Long for id/timestamp attributes, String for text attributes, List<String> or List<Long> for IN parameters.",
    "Named queries were removed from the entity classes and placed in the query files; EclipseLink query hints (query-results-cache) were dropped because Hibernate runs without a query cache and they do not change rows.",
    "Every table, join table and table generator carries schema {{schema}}.",
    "The table generators use the ambari_sequences table with the input's pkColumnValue and initialValue; allocationSize keeps the JPA default.",
    "Read-only duplicate columns (history_id, definition_id, alert_definition_id) are mapped with insertable=false and updatable=false next to their association.",
    "Length attributes on non-character columns were dropped; @Lob String fields are kept as LOB mappings.",
    "EclipseLink-only and Ambari-only dependencies were removed: Guava ImmutableSet was replaced by Collections.unmodifiableSet and commons-lang3 EqualsBuilder was replaced by Objects.equals, because only Hibernate and Jakarta Persistence are on the class path; Ambari enum types used only in Javadoc were dropped.",
    "Getters and setters that the input did not have were added for mapped associations (AlertCurrentEntity.alertDefinition).",
    "Javadoc comments and toString methods were not carried over; equals and hashCode were kept.",
    "Hibernate's JPA TableGenerator is used for the TABLE id strategy; no hbm2ddl or schema generation is involved."
  ]
}
```