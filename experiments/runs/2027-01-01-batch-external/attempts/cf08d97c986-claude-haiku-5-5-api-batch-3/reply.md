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

  public AlertCurrentEntity() {
  }

  public Long getAlertId() {
    return alertId;
  }

  public void setAlertId(Long alertId) {
    this.alertId = alertId;
  }

  public Long getHistoryId() {
    return historyId;
  }

  public void setHistoryId(Long historyId) {
    this.historyId = historyId;
  }

  public Long getDefinitionId() {
    return definitionId;
  }

  public void setDefinitionId(Long definitionId) {
    this.definitionId = definitionId;
  }

  public Long getLatestTimestamp() {
    return latestTimestamp;
  }

  public void setLatestTimestamp(Long latestTimestamp) {
    this.latestTimestamp = latestTimestamp;
  }

  public String getMaintenanceState() {
    return maintenanceState;
  }

  public void setMaintenanceState(String maintenanceState) {
    this.maintenanceState = maintenanceState;
  }

  public Long getOriginalTimestamp() {
    return originalTimestamp;
  }

  public void setOriginalTimestamp(Long originalTimestamp) {
    this.originalTimestamp = originalTimestamp;
  }

  public String getLatestText() {
    return latestText;
  }

  public void setLatestText(String text) {
    latestText = text;
  }

  public Long getOccurrences() {
    return occurrences;
  }

  public void setOccurrences(long occurrences) {
    this.occurrences = occurrences;
  }

  public String getFirmness() {
    return firmness;
  }

  public void setFirmness(String firmness) {
    this.firmness = firmness;
  }

  public AlertHistoryEntity getAlertHistory() {
    return alertHistory;
  }

  public void setAlertHistory(AlertHistoryEntity alertHistory) {
    this.alertHistory = alertHistory;
    historyId = alertHistory.getAlertId();
    alertDefinition = alertHistory.getAlertDefinition();
    definitionId = alertHistory.getAlertDefinitionId();
    latestText = alertHistory.getAlertText();
  }

  public AlertDefinitionEntity getAlertDefinition() {
    return alertDefinition;
  }

  public void setAlertDefinition(AlertDefinitionEntity alertDefinition) {
    this.alertDefinition = alertDefinition;
  }

  @Override
  public boolean equals(Object object) {
    if (this == object) {
      return true;
    }

    if (object == null || getClass() != object.getClass()) {
      return false;
    }

    AlertCurrentEntity that = (AlertCurrentEntity) object;
    return Objects.equals(alertId, that.alertId)
        && Objects.equals(alertHistory, that.alertHistory);
  }

  @Override
  public int hashCode() {
    return Objects.hash(alertId, alertHistory);
  }

  @Override
  public String toString() {
    StringBuilder buffer = new StringBuilder("AlertCurrentEntity{");
    buffer.append("alertId=").append(alertId);
    if (null != alertDefinition) {
      buffer.append(", name=").append(alertDefinition.getDefinitionName());
    }

    if (null != alertHistory) {
      buffer.append(", state=").append(alertHistory.getAlertState());
    }

    buffer.append(", latestTimestamp=").append(latestTimestamp);
    buffer.append("}");
    return buffer.toString();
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
@Table(name = "alert_definition", schema = "{{schema}}", uniqueConstraints = @UniqueConstraint(columnNames = {
  "cluster_id", "definition_name" }))
@TableGenerator(name = "alert_definition_id_generator", schema = "{{schema}}", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_definition_id_seq", initialValue = 0)
public class AlertDefinitionEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_definition_id_generator")
  @Column(name = "definition_id", nullable = false, updatable = false)
  private Long definitionId;

  @Lob
  @Basic
  @Column(name = "alert_source", nullable = false, length = 32672)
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
  @Column(name = "description", nullable = true, length = 32672)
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

  @ManyToMany(mappedBy = "alertDefinitions", cascade = { CascadeType.PERSIST,
    CascadeType.MERGE, CascadeType.REFRESH })
  private Set<AlertGroupEntity> alertGroups;

  public AlertDefinitionEntity() {
  }

  public Long getDefinitionId() {
    return definitionId;
  }

  public void setDefinitionId(Long definitionId) {
    this.definitionId = definitionId;
  }

  public String getSource() {
    return source;
  }

  public void setSource(String alertSource) {
    source = alertSource;
  }

  public Long getClusterId() {
    return clusterId;
  }

  public void setClusterId(Long clusterId) {
    this.clusterId = clusterId;
  }

  public String getComponentName() {
    return componentName;
  }

  public void setComponentName(String componentName) {
    this.componentName = componentName;
  }

  public String getScope() {
    return scope;
  }

  public void setScope(String scope) {
    this.scope = scope;
  }

  public String getDefinitionName() {
    return definitionName;
  }

  public void setDefinitionName(String definitionName) {
    this.definitionName = definitionName;
  }

  public boolean getEnabled() {
    return !Objects.equals(enabled, 0);
  }

  public void setEnabled(boolean enabled) {
    this.enabled = enabled ? Integer.valueOf(1) : Integer.valueOf(0);
  }

  public Integer getEnabledValue() {
    return enabled;
  }

  public void setEnabledValue(Integer enabled) {
    this.enabled = enabled;
  }

  public boolean isHostIgnored() {
    return !Objects.equals(ignoreHost, 0);
  }

  public void setHostIgnored(boolean ignoreHost) {
    this.ignoreHost = ignoreHost ? Integer.valueOf(1) : Integer.valueOf(0);
  }

  public Integer getIgnoreHostValue() {
    return ignoreHost;
  }

  public void setIgnoreHostValue(Integer ignoreHost) {
    this.ignoreHost = ignoreHost;
  }

  public String getHash() {
    return hash;
  }

  public void setHash(String hash) {
    this.hash = hash;
  }

  public Integer getScheduleInterval() {
    return scheduleInterval;
  }

  public void setScheduleInterval(Integer scheduleInterval) {
    this.scheduleInterval = scheduleInterval;
  }

  public String getServiceName() {
    return serviceName;
  }

  public void setServiceName(String serviceName) {
    this.serviceName = serviceName;
  }

  public String getSourceType() {
    return sourceType;
  }

  public void setSourceType(String sourceType) {
    this.sourceType = sourceType;
  }

  public Set<AlertGroupEntity> getAlertGroups() {
    return Collections.unmodifiableSet(alertGroups);
  }

  public void setAlertGroups(Set<AlertGroupEntity> alertGroups) {
    this.alertGroups = alertGroups;
  }

  public void setLabel(String label) {
    this.label = label;
  }

  public String getLabel() {
    return label;
  }

  public String getHelpURL() {
    return helpURL;
  }

  public void setHelpURL(String helpURL) {
    this.helpURL = helpURL;
  }

  public String getDescription() {
    return description;
  }

  public void setDescription(String description) {
    this.description = description;
  }

  public int getRepeatTolerance() {
    return repeatTolerance;
  }

  public void setRepeatTolerance(int repeatTolerance) {
    this.repeatTolerance = repeatTolerance;
  }

  public boolean isRepeatToleranceEnabled() {
    return !Objects.equals(repeatToleranceEnabled, Short.valueOf((short) 0));
  }

  public void setRepeatToleranceEnabled(boolean enabled) {
    repeatToleranceEnabled = enabled ? Short.valueOf((short) 1) : Short.valueOf((short) 0);
  }

  public Short getRepeatToleranceEnabledValue() {
    return repeatToleranceEnabled;
  }

  public void setRepeatToleranceEnabledValue(Short repeatToleranceEnabled) {
    this.repeatToleranceEnabled = repeatToleranceEnabled;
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

    return Objects.equals(definitionId, that.definitionId)
        && Objects.equals(clusterId, that.clusterId)
        && Objects.equals(definitionName, that.definitionName);
  }

  @Override
  public int hashCode() {
    if (null != definitionId) {
      return definitionId.hashCode();
    }

    return Objects.hash(definitionId, clusterId, definitionName);
  }

  @Override
  public String toString() {
    StringBuilder buffer = new StringBuilder();
    buffer.append(getClass().getSimpleName());
    buffer.append("{");
    buffer.append("id=").append(definitionId);
    buffer.append(", name=").append(definitionName);
    buffer.append(", serviceName=").append(serviceName);
    buffer.append(", componentName=").append(componentName);
    buffer.append(", enabled=").append(enabled);
    buffer.append(", hash=").append(hash);
    buffer.append("}");
    return buffer.toString();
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
@Table(name = "alert_group", schema = "{{schema}}",
    uniqueConstraints = @UniqueConstraint(columnNames = { "cluster_id", "group_name" }))
@TableGenerator(
    name = "alert_group_id_generator",
    schema = "{{schema}}",
    table = "ambari_sequences",
    pkColumnName = "sequence_name",
    valueColumnName = "sequence_value",
    pkColumnValue = "alert_group_id_seq",
    initialValue = 0)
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

  public Long getGroupId() {
    return groupId;
  }

  public void setGroupId(Long groupId) {
    this.groupId = groupId;
  }

  public Long getClusterId() {
    return clusterId;
  }

  public void setClusterId(Long clusterId) {
    this.clusterId = clusterId;
  }

  public String getGroupName() {
    return groupName;
  }

  public void setGroupName(String groupName) {
    this.groupName = groupName;
  }

  public boolean isDefault() {
    return !Objects.equals(isDefault, 0);
  }

  public void setDefault(boolean isDefault) {
    this.isDefault = isDefault ? Integer.valueOf(1) : Integer.valueOf(0);
  }

  public Integer getIsDefaultValue() {
    return isDefault;
  }

  public void setIsDefaultValue(Integer isDefault) {
    this.isDefault = isDefault;
  }

  public String getServiceName() {
    return serviceName;
  }

  public void setServiceName(String serviceName) {
    this.serviceName = serviceName;
  }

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

    return Objects.equals(groupId, that.groupId)
        && Objects.equals(clusterId, that.clusterId)
        && Objects.equals(groupName, that.groupName)
        && Objects.equals(serviceName, that.serviceName);
  }

  @Override
  public int hashCode() {
    if (null != groupId) {
      return groupId.hashCode();
    }

    return Objects.hash(groupId, clusterId, groupName, serviceName);
  }

  @Override
  public String toString() {
    StringBuilder buffer = new StringBuilder();
    buffer.append(getClass().getSimpleName());
    buffer.append("{");
    buffer.append("id=").append(groupId);
    buffer.append(", name=").append(groupName);
    buffer.append(", default=").append(isDefault);
    buffer.append("}");
    return buffer.toString();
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

  public AlertHistoryEntity() {
  }

  public Long getAlertId() {
    return alertId;
  }

  public void setAlertId(Long alertId) {
    this.alertId = alertId;
  }

  public String getAlertInstance() {
    return alertInstance;
  }

  public void setAlertInstance(String alertInstance) {
    this.alertInstance = alertInstance;
  }

  public String getAlertLabel() {
    return alertLabel;
  }

  public void setAlertLabel(String alertLabel) {
    this.alertLabel = alertLabel;
  }

  public String getAlertState() {
    return alertState;
  }

  public void setAlertState(String alertState) {
    this.alertState = alertState;
  }

  public String getAlertText() {
    return alertText;
  }

  public void setAlertText(String alertText) {
    this.alertText = alertText;
  }

  public Long getAlertTimestamp() {
    return alertTimestamp;
  }

  public void setAlertTimestamp(Long alertTimestamp) {
    this.alertTimestamp = alertTimestamp;
  }

  public Long getClusterId() {
    return clusterId;
  }

  public void setClusterId(Long clusterId) {
    this.clusterId = clusterId;
  }

  public String getComponentName() {
    return componentName;
  }

  public void setComponentName(String componentName) {
    this.componentName = componentName;
  }

  public String getHostName() {
    return hostName;
  }

  public void setHostName(String hostName) {
    this.hostName = hostName;
  }

  public String getServiceName() {
    return serviceName;
  }

  public void setServiceName(String serviceName) {
    this.serviceName = serviceName;
  }

  public AlertDefinitionEntity getAlertDefinition() {
    return alertDefinition;
  }

  public void setAlertDefinition(AlertDefinitionEntity alertDefinition) {
    this.alertDefinition = alertDefinition;
    alertDefinitionId = alertDefinition.getDefinitionId();
  }

  public Long getAlertDefinitionId() {
    return alertDefinitionId;
  }

  public void setAlertDefinitionId(Long alertDefinitionId) {
    this.alertDefinitionId = alertDefinitionId;
  }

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

    return Objects.equals(alertId, that.alertId)
        && Objects.equals(clusterId, that.clusterId)
        && Objects.equals(alertInstance, that.alertInstance)
        && Objects.equals(alertLabel, that.alertLabel)
        && Objects.equals(alertState, that.alertState)
        && Objects.equals(alertText, that.alertText)
        && Objects.equals(alertTimestamp, that.alertTimestamp)
        && Objects.equals(serviceName, that.serviceName)
        && Objects.equals(componentName, that.componentName)
        && Objects.equals(hostName, that.hostName)
        && Objects.equals(alertDefinition, that.alertDefinition);
  }

  @Override
  public int hashCode() {
    if (null != alertId) {
      return alertId.hashCode();
    }

    return Objects.hash(alertId, clusterId, alertInstance, alertLabel, alertState, alertText,
        alertTimestamp, serviceName, componentName, hostName, alertDefinition);
  }

  @Override
  public String toString() {
    StringBuilder buffer = new StringBuilder();
    buffer.append(getClass().getSimpleName());
    buffer.append("{");
    buffer.append("id=").append(alertId);
    buffer.append(", serviceName=").append(serviceName);
    buffer.append(", componentName=").append(componentName);
    buffer.append(", state=").append(alertState);
    buffer.append(", label=").append(alertLabel);
    buffer.append("}");
    return buffer.toString();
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
  @Column(nullable = false, length = 64, unique = true)
  private String uuid;

  @ManyToOne
  @JoinColumn(name = "history_id", nullable = false)
  private AlertHistoryEntity alertHistory;

  @Column(name = "history_id", nullable = false, insertable = false, updatable = false)
  private Long historyId;

  @ManyToOne(cascade = { CascadeType.MERGE, CascadeType.REFRESH })
  @JoinColumn(name = "target_id", nullable = false)
  private AlertTargetEntity alertTarget;

  public AlertNoticeEntity() {
  }

  public Long getNotificationId() {
    return notificationId;
  }

  public void setNotificationId(Long notificationId) {
    this.notificationId = notificationId;
  }

  public String getNotifyState() {
    return notifyState;
  }

  public void setNotifyState(String notifyState) {
    this.notifyState = notifyState;
  }

  public String getUuid() {
    return uuid;
  }

  public void setUuid(String uuid) {
    this.uuid = uuid;
  }

  public AlertHistoryEntity getAlertHistory() {
    return alertHistory;
  }

  public void setAlertHistory(AlertHistoryEntity alertHistory) {
    this.alertHistory = alertHistory;
    historyId = alertHistory.getAlertId();
  }

  public Long getHistoryId() {
    return historyId;
  }

  public void setHistoryId(Long historyId) {
    this.historyId = historyId;
  }

  public AlertTargetEntity getAlertTarget() {
    return alertTarget;
  }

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

import java.util.ArrayList;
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
@TableGenerator(
    name = "alert_target_id_generator",
    schema = "{{schema}}",
    table = "ambari_sequences",
    pkColumnName = "sequence_name",
    valueColumnName = "sequence_value",
    pkColumnValue = "alert_target_id_seq",
    initialValue = 0)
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
  @Column(name = "properties", length = 32672)
  private String properties;

  @Column(name = "target_name", unique = true, nullable = false, length = 255)
  private String targetName;

  @Column(name = "is_global", nullable = false)
  private Short isGlobal = Short.valueOf((short) 0);

  @Column(name = "is_enabled", nullable = false)
  private Short isEnabled = Short.valueOf((short) 1);

  @ManyToMany(
      fetch = FetchType.EAGER,
      mappedBy = "alertTargets",
      cascade = { CascadeType.MERGE, CascadeType.REFRESH })
  private Set<AlertGroupEntity> alertGroups;

  @OneToMany(cascade = CascadeType.REMOVE, mappedBy = "alertTarget")
  private List<AlertNoticeEntity> alertNotices;

  public Long getTargetId() {
    return targetId;
  }

  public void setTargetId(Long targetId) {
    this.targetId = targetId;
  }

  public String getDescription() {
    return description;
  }

  public void setDescription(String description) {
    this.description = description;
  }

  public String getNotificationType() {
    return notificationType;
  }

  public void setNotificationType(String notificationType) {
    this.notificationType = notificationType;
  }

  public String getProperties() {
    return properties;
  }

  public void setProperties(String properties) {
    this.properties = properties;
  }

  public String getTargetName() {
    return targetName;
  }

  public boolean isGlobal() {
    return !Objects.equals(isGlobal, Short.valueOf((short) 0));
  }

  public void setGlobal(boolean isGlobal) {
    this.isGlobal = isGlobal ? Short.valueOf((short) 1) : Short.valueOf((short) 0);
  }

  public Short getIsGlobalValue() {
    return isGlobal;
  }

  public void setIsGlobalValue(Short isGlobal) {
    this.isGlobal = isGlobal;
  }

  public boolean isEnabled() {
    return !Objects.equals(isEnabled, Short.valueOf((short) 0));
  }

  public void setEnabled(boolean isEnabled) {
    this.isEnabled = isEnabled ? Short.valueOf((short) 1) : Short.valueOf((short) 0);
  }

  public Short getIsEnabledValue() {
    return isEnabled;
  }

  public void setIsEnabledValue(Short isEnabled) {
    this.isEnabled = isEnabled;
  }

  public void setTargetName(String targetName) {
    this.targetName = targetName;
  }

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
      alertNotices = new ArrayList<>();
    }

    alertNotices.add(notice);
  }

  public List<AlertNoticeEntity> getAlertNotices() {
    return alertNotices;
  }

  public void setAlertNotices(List<AlertNoticeEntity> alertNotices) {
    this.alertNotices = alertNotices;
  }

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

    return Objects.equals(targetId, that.targetId)
        && Objects.equals(targetName, that.targetName)
        && Objects.equals(notificationType, that.notificationType)
        && Objects.equals(isEnabled, that.isEnabled)
        && Objects.equals(description, that.description)
        && Objects.equals(isGlobal, that.isGlobal);
  }

  @Override
  public int hashCode() {
    if (null != targetId) {
      return targetId.hashCode();
    }

    return Objects.hash(targetId, targetName, notificationType, isEnabled, description, isGlobal);
  }

  @Override
  public String toString() {
    StringBuilder buffer = new StringBuilder();
    buffer.append(getClass().getSimpleName());
    buffer.append("{");
    buffer.append("id=").append(targetId);
    buffer.append(", name=").append(targetName);
    buffer.append("}");
    return buffer.toString();
  }
}
```

FILE: AlertCurrentEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findAll {

  public static TypedQuery<AlertCurrentEntity> alertCurrentEntity_findAll(EntityManager em) {
    return em.createQuery("SELECT alert FROM AlertCurrentEntity alert", AlertCurrentEntity.class);
  }
}
```

FILE: alertCurrentEntity_findAll.jpql | JpqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert
```

FILE: AlertCurrentEntity_findByCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findByCluster {

  public static TypedQuery<AlertCurrentEntity> alertCurrentEntity_findByCluster(EntityManager em, Long clusterId) {
    return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId", AlertCurrentEntity.class)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: alertCurrentEntity_findByCluster.jpql | JpqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId
```

FILE: AlertCurrentEntity_findByDefinitionId.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findByDefinitionId {

  public static TypedQuery<AlertCurrentEntity> alertCurrentEntity_findByDefinitionId(EntityManager em, Long definitionId) {
    return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId", AlertCurrentEntity.class)
        .setParameter("definitionId", definitionId);
  }
}
```

FILE: alertCurrentEntity_findByDefinitionId.jpql | JpqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId
```

FILE: AlertCurrentEntity_findByService.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findByService {

  public static TypedQuery<AlertCurrentEntity> alertCurrentEntity_findByService(EntityManager em, Long clusterId, String serviceName, Collection<String> inlist) {
    return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist", AlertCurrentEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("serviceName", serviceName)
        .setParameter("inlist", inlist);
  }
}
```

FILE: alertCurrentEntity_findByService.jpql | JpqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist
```

FILE: AlertCurrentEntity_findByHostAndName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findByHostAndName {

  public static TypedQuery<AlertCurrentEntity> alertCurrentEntity_findByHostAndName(EntityManager em, Long clusterId, String definitionName, String hostName) {
    return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName", AlertCurrentEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("definitionName", definitionName)
        .setParameter("hostName", hostName);
  }
}
```

FILE: alertCurrentEntity_findByHostAndName.jpql | JpqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByNameAndNoHost.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findByNameAndNoHost {

  public static TypedQuery<AlertCurrentEntity> alertCurrentEntity_findByNameAndNoHost(EntityManager em, Long clusterId, String definitionName) {
    return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL", AlertCurrentEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("definitionName", definitionName);
  }
}
```

FILE: alertCurrentEntity_findByNameAndNoHost.jpql | JpqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL
```

FILE: AlertCurrentEntity_findByHostComponent.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findByHostComponent {

  public static TypedQuery<AlertCurrentEntity> alertCurrentEntity_findByHostComponent(EntityManager em, String serviceName, String componentName, String hostName) {
    return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName", AlertCurrentEntity.class)
        .setParameter("serviceName", serviceName)
        .setParameter("componentName", componentName)
        .setParameter("hostName", hostName);
  }
}
```

FILE: alertCurrentEntity_findByHostComponent.jpql | JpqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByHost.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findByHost {

  public static TypedQuery<AlertCurrentEntity> alertCurrentEntity_findByHost(EntityManager em, String hostName) {
    return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName", AlertCurrentEntity.class)
        .setParameter("hostName", hostName);
  }
}
```

FILE: alertCurrentEntity_findByHost.jpql | JpqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByServiceName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findByServiceName {

  public static TypedQuery<AlertCurrentEntity> alertCurrentEntity_findByServiceName(EntityManager em, String serviceName) {
    return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName", AlertCurrentEntity.class)
        .setParameter("serviceName", serviceName);
  }
}
```

FILE: alertCurrentEntity_findByServiceName.jpql | JpqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName
```

FILE: AlertCurrentEntity_findDisabled.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findDisabled {

  public static TypedQuery<AlertCurrentEntity> alertCurrentEntity_findDisabled(EntityManager em) {
    return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0", AlertCurrentEntity.class);
  }
}
```

FILE: alertCurrentEntity_findDisabled.jpql | JpqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0
```

FILE: AlertDefinitionEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntity_findAll {

  public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntity_findAll(EntityManager em) {
    return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad", AlertDefinitionEntity.class);
  }
}
```

FILE: alertDefinitionEntity_findAll.jpql | JpqlQuery
```text
SELECT ad FROM AlertDefinitionEntity ad
```

FILE: AlertDefinitionEntity_findAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntity_findAllInCluster {

  public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntity_findAllInCluster(EntityManager em, Long clusterId) {
    return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId", AlertDefinitionEntity.class)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: alertDefinitionEntity_findAllInCluster.jpql | JpqlQuery
```text
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntity_findAllEnabledInCluster {

  public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntity_findAllEnabledInCluster(EntityManager em, Long clusterId) {
    return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1", AlertDefinitionEntity.class)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: alertDefinitionEntity_findAllEnabledInCluster.jpql | JpqlQuery
```text
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1
```

FILE: AlertDefinitionEntity_findByName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntity_findByName {

  public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntity_findByName(EntityManager em, String definitionName, Long clusterId) {
    return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId", AlertDefinitionEntity.class)
        .setParameter("definitionName", definitionName)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: alertDefinitionEntity_findByName.jpql | JpqlQuery
```text
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByService.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntity_findByService {

  public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntity_findByService(EntityManager em, String serviceName, Long clusterId) {
    return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId", AlertDefinitionEntity.class)
        .setParameter("serviceName", serviceName)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: alertDefinitionEntity_findByService.jpql | JpqlQuery
```text
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntity_findByServiceAndComponent {

  public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntity_findByServiceAndComponent(EntityManager em, String serviceName, String componentName, Long clusterId) {
    return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId", AlertDefinitionEntity.class)
        .setParameter("serviceName", serviceName)
        .setParameter("componentName", componentName)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: alertDefinitionEntity_findByServiceAndComponent.jpql | JpqlQuery
```text
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntity_findByIds {

  public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntity_findByIds(EntityManager em, Collection<Long> definitionIds) {
    return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds", AlertDefinitionEntity.class)
        .setParameter("definitionIds", definitionIds);
  }
}
```

FILE: alertDefinitionEntity_findByIds.jpql | JpqlQuery
```text
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds
```

FILE: AlertDefinitionEntity_findBySourceType.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntity_findBySourceType {

  public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntity_findBySourceType(EntityManager em, Long clusterId, String sourceType) {
    return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType", AlertDefinitionEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("sourceType", sourceType);
  }
}
```

FILE: alertDefinitionEntity_findBySourceType.jpql | JpqlQuery
```text
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType
```

FILE: AlertGroupEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntity_findAll {

  public static TypedQuery<AlertGroupEntity> alertGroupEntity_findAll(EntityManager em) {
    return em.createQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup", AlertGroupEntity.class);
  }
}
```

FILE: alertGroupEntity_findAll.jpql | JpqlQuery
```text
SELECT alertGroup FROM AlertGroupEntity alertGroup
```

FILE: AlertGroupEntity_findAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntity_findAllInCluster {

  public static TypedQuery<AlertGroupEntity> alertGroupEntity_findAllInCluster(EntityManager em, Long clusterId) {
    return em.createQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId", AlertGroupEntity.class)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: alertGroupEntity_findAllInCluster.jpql | JpqlQuery
```text
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntity_findByNameInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntity_findByNameInCluster {

  public static TypedQuery<AlertGroupEntity> alertGroupEntity_findByNameInCluster(EntityManager em, String groupName, Long clusterId) {
    return em.createQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId", AlertGroupEntity.class)
        .setParameter("groupName", groupName)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: alertGroupEntity_findByNameInCluster.jpql | JpqlQuery
```text
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntity_findServiceDefaultGroup.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntity_findServiceDefaultGroup {

  public static TypedQuery<AlertGroupEntity> alertGroupEntity_findServiceDefaultGroup(EntityManager em, Long clusterId, String serviceName) {
    return em.createQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1", AlertGroupEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("serviceName", serviceName);
  }
}
```

FILE: alertGroupEntity_findServiceDefaultGroup.jpql | JpqlQuery
```text
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1
```

FILE: AlertGroupEntity_findByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntity_findByIds {

  public static TypedQuery<AlertGroupEntity> alertGroupEntity_findByIds(EntityManager em, Collection<Long> groupIds) {
    return em.createQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds", AlertGroupEntity.class)
        .setParameter("groupIds", groupIds);
  }
}
```

FILE: alertGroupEntity_findByIds.jpql | JpqlQuery
```text
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds
```

FILE: AlertHistoryEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntity_findAll {

  public static TypedQuery<AlertHistoryEntity> alertHistoryEntity_findAll(EntityManager em) {
    return em.createQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory", AlertHistoryEntity.class);
  }
}
```

FILE: alertHistoryEntity_findAll.jpql | JpqlQuery
```text
SELECT alertHistory FROM AlertHistoryEntity alertHistory
```

FILE: AlertHistoryEntity_findAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntity_findAllInCluster {

  public static TypedQuery<AlertHistoryEntity> alertHistoryEntity_findAllInCluster(EntityManager em, Long clusterId) {
    return em.createQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId", AlertHistoryEntity.class)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: alertHistoryEntity_findAllInCluster.jpql | JpqlQuery
```text
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId
```

FILE: AlertHistoryEntity_findAllInClusterWithState.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntity_findAllInClusterWithState {

  public static TypedQuery<AlertHistoryEntity> alertHistoryEntity_findAllInClusterWithState(EntityManager em, Long clusterId, Collection<String> alertStates) {
    return em.createQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates", AlertHistoryEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("alertStates", alertStates);
  }
}
```

FILE: alertHistoryEntity_findAllInClusterWithState.jpql | JpqlQuery
```text
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntity_findAllInClusterBetweenDates {

  public static TypedQuery<AlertHistoryEntity> alertHistoryEntity_findAllInClusterBetweenDates(EntityManager em, Long clusterId, Long startDate, Long endDate) {
    return em.createQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate", AlertHistoryEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("startDate", startDate)
        .setParameter("endDate", endDate);
  }
}
```

FILE: alertHistoryEntity_findAllInClusterBetweenDates.jpql | JpqlQuery
```text
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntity_findAllInClusterBeforeDate {

  public static TypedQuery<AlertHistoryEntity> alertHistoryEntity_findAllInClusterBeforeDate(EntityManager em, Long clusterId, Long beforeDate) {
    return em.createQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate", AlertHistoryEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("beforeDate", beforeDate);
  }
}
```

FILE: alertHistoryEntity_findAllInClusterBeforeDate.jpql | JpqlQuery
```text
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class AlertHistoryEntity_findAllIdsInClusterBeforeDate {

  public static Query alertHistoryEntity_findAllIdsInClusterBeforeDate(EntityManager em, Long clusterId, Long beforeDate) {
    return em.createQuery("SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate")
        .setParameter("clusterId", clusterId)
        .setParameter("beforeDate", beforeDate);
  }
}
```

FILE: alertHistoryEntity_findAllIdsInClusterBeforeDate.jpql | JpqlQuery
```text
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntity_findAllInClusterAfterDate {

  public static TypedQuery<AlertHistoryEntity> alertHistoryEntity_findAllInClusterAfterDate(EntityManager em, Long clusterId, Long afterDate) {
    return em.createQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate", AlertHistoryEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("afterDate", afterDate);
  }
}
```

FILE: alertHistoryEntity_findAllInClusterAfterDate.jpql | JpqlQuery
```text
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class AlertHistoryEntity_findHistoryIdsByDefinitionId {

  public static Query alertHistoryEntity_findHistoryIdsByDefinitionId(EntityManager em, Long definitionId) {
    return em.createQuery("SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId")
        .setParameter("definitionId", definitionId);
  }
}
```

FILE: alertHistoryEntity_findHistoryIdsByDefinitionId.jpql | JpqlQuery
```text
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId
```

FILE: AlertNoticeEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntity_findAll {

  public static TypedQuery<AlertNoticeEntity> alertNoticeEntity_findAll(EntityManager em) {
    return em.createQuery("SELECT notice FROM AlertNoticeEntity notice", AlertNoticeEntity.class);
  }
}
```

FILE: alertNoticeEntity_findAll.jpql | JpqlQuery
```text
SELECT notice FROM AlertNoticeEntity notice
```

FILE: AlertNoticeEntity_findByState.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntity_findByState {

  public static TypedQuery<AlertNoticeEntity> alertNoticeEntity_findByState(EntityManager em, String notifyState) {
    return em.createQuery("SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState  ORDER BY  notice.notificationId", AlertNoticeEntity.class)
        .setParameter("notifyState", notifyState);
  }
}
```

FILE: alertNoticeEntity_findByState.jpql | JpqlQuery
```text
SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState  ORDER BY  notice.notificationId
```

FILE: AlertNoticeEntity_findByUuid.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntity_findByUuid {

  public static TypedQuery<AlertNoticeEntity> alertNoticeEntity_findByUuid(EntityManager em, String uuid) {
    return em.createQuery("SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid", AlertNoticeEntity.class)
        .setParameter("uuid", uuid);
  }
}
```

FILE: alertNoticeEntity_findByUuid.jpql | JpqlQuery
```text
SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid
```

FILE: AlertNoticeEntity_findByHistoryIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntity_findByHistoryIds {

  public static TypedQuery<AlertNoticeEntity> alertNoticeEntity_findByHistoryIds(EntityManager em, Collection<Long> historyIds) {
    return em.createQuery("SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds", AlertNoticeEntity.class)
        .setParameter("historyIds", historyIds);
  }
}
```

FILE: alertNoticeEntity_findByHistoryIds.jpql | JpqlQuery
```text
SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds
```

FILE: AlertTargetEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntity_findAll {

  public static TypedQuery<AlertTargetEntity> alertTargetEntity_findAll(EntityManager em) {
    return em.createQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget", AlertTargetEntity.class);
  }
}
```

FILE: alertTargetEntity_findAll.jpql | JpqlQuery
```text
SELECT alertTarget FROM AlertTargetEntity alertTarget
```

FILE: AlertTargetEntity_findAllGlobal.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntity_findAllGlobal {

  public static TypedQuery<AlertTargetEntity> alertTargetEntity_findAllGlobal(EntityManager em) {
    return em.createQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1", AlertTargetEntity.class);
  }
}
```

FILE: alertTargetEntity_findAllGlobal.jpql | JpqlQuery
```text
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1
```

FILE: AlertTargetEntity_findByName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntity_findByName {

  public static TypedQuery<AlertTargetEntity> alertTargetEntity_findByName(EntityManager em, String targetName) {
    return em.createQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName", AlertTargetEntity.class)
        .setParameter("targetName", targetName);
  }
}
```

FILE: alertTargetEntity_findByName.jpql | JpqlQuery
```text
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName
```

FILE: AlertTargetEntity_findByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntity_findByIds {

  public static TypedQuery<AlertTargetEntity> alertTargetEntity_findByIds(EntityManager em, Collection<Long> targetIds) {
    return em.createQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds", AlertTargetEntity.class)
        .setParameter("targetIds", targetIds);
  }
}
```

FILE: alertTargetEntity_findByIds.jpql | JpqlQuery
```text
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds
```

REPORT:
```json
{
  "model": "Claude, large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package org.apache.ambari.server.orm.entities kept from the input namespace; all entity and query classes are in it.",
    "Every table reference uses schema {{schema}}: in @Table, in @TableGenerator (schema attribute) and in @JoinTable (schema attribute).",
    "The 39 EclipseLink @NamedQuery definitions were removed from the entity classes and translated one per query into a JavaQuery class plus a JpqlQuery file; no query is native, so there are no SqlQuery files.",
    "Query method and class names are the EclipseLink query name with the dot replaced by an underscore (for example AlertCurrentEntity.findAll becomes class AlertCurrentEntity_findAll and method alertCurrentEntity_findAll), so that names stay unique across files; the JPQL file carries the method name.",
    "Query parameter Java types were chosen by me: Long for ids, cluster ids and timestamps; String for names, states, scopes and uuids; Collection of Long or String for IN parameters. Queries returning a projection (alertId) return jakarta.persistence.Query, the others TypedQuery of the entity.",
    "The EclipseLink query-results-cache hints on findByName were dropped; Hibernate has no equivalent here and no query cache is configured, so the rows returned are the same.",
    "The JPQL text is identical to the input, including the double spaces in findByState; the JPQL is inlined in each Java query file as well as kept in its own JpqlQuery file.",
    "TableGenerator definitions keep the input names, pkColumnValue, valueColumnName and initialValue 0; the allocation size is not set, so the JPA default 50 applies, which I assumed matches EclipseLink's default.",
    "@Lob String fields were kept as @Lob to read and write the TEXT columns the same way; length attributes kept on string columns only, length attributes on numeric columns were removed because they have no meaning.",
    "Entity field access is used (annotations on fields), so the bean-style accessors with a different type do not affect the mapping.",
    "Boolean-style facade accessors (getEnabled, isHostIgnored, isRepeatToleranceEnabled, setDefault, isGlobal, isEnabled) were kept; for the raw Integer or Short mapped fields enabled, ignoreHost, repeatToleranceEnabled, isDefault, isGlobal and isEnabled, additional accessors named get/set with suffix Value were added so that every mapped field has a getter and a setter.",
    "AlertCurrentEntity gained getAlertDefinition and setAlertDefinition, which the input lacked, so that every mapped field has accessors.",
    "Classes from outside the class path (Ambari state enums, Apache commons-lang3 EqualsBuilder, Guava ImmutableSet and the Javadoc-only imports) were replaced or removed; ImmutableSet.copyOf became Collections.unmodifiableSet over a copy, EqualsBuilder became Objects.equals.",
    "License headers, Javadoc and comments were dropped; the behaviour of equals, hashCode, toString and the helper methods was kept.",
    "The @OneToOne mappings from AlertCurrentEntity to the definition and history tables were kept as in the input, although the definition_id column is not unique in the database; reads are unaffected.",
    "Columns mapped twice (history_id and definition_id in AlertCurrentEntity, alert_definition_id in AlertHistoryEntity, history_id in AlertNoticeEntity) keep one read-only basic mapping with insertable and updatable false next to the association, as in the input.",
    "The EclipseLink @Column unique and @UniqueConstraint declarations were kept; in Hibernate they only affect DDL, which is not generated here.",
    "The sequence table ambari_sequences is used as the table of the table generators; the rows for the pkColumnValue keys are assumed to exist or to be created by the generator, since no schema generation is configured.",
    "The Hibernate table generator and the EclipseLink one are assumed to behave the same for the pooled allocation with initial value 0; this is not verified."
  ]
}
```