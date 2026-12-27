FILE: AlertCurrentEntity.java | JavaEntity
```java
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

// This file was modified from its original (translated from EclipseLink to Hibernate ORM).
package org.apache.ambari.server.orm.entities;

import java.util.Objects;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

/**
 * The most recently received alert data for a given instance. Always has an
 * associated matching {@link AlertHistoryEntity}.
 */
@Entity
@Table(name = "alert_current", schema = "{{schema}}")
@TableGenerator(name = "alert_current_id_generator", table = "ambari_sequences", schema = "{{schema}}", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_current_id_seq", initialValue = 0)
public class AlertCurrentEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_current_id_generator")
  @Column(name = "alert_id", nullable = false, updatable = false)
  private Long alertId;

  @Column(name = "history_id", nullable = false, insertable = false, updatable = false, length = 10)
  private Long historyId;

  @Column(name = "definition_id", nullable = false, insertable = false, updatable = false, length = 10)
  private Long definitionId;

  @Column(name = "latest_timestamp", nullable = false)
  private Long latestTimestamp;

  @Column(name = "maintenance_state", length = 255)
  private String maintenanceState = "OFF";

  @Column(name = "original_timestamp", nullable = false)
  private Long originalTimestamp;

  // Large text column; read and written as a plain string (see report).
  @Column(name = "latest_text")
  private String latestText = null;

  @Column(name = "occurrences", nullable = false)
  private Long occurrences = Long.valueOf(1);

  @Column(name = "firmness", nullable = false)
  private String firmness = "HARD";

  /**
   * Unidirectional one-to-one association to {@link AlertHistoryEntity}
   */
  @OneToOne(cascade = { CascadeType.PERSIST, CascadeType.REFRESH })
  @JoinColumn(name = "history_id", unique = true, nullable = false)
  private AlertHistoryEntity alertHistory;

  /**
   * Unidirectional one-to-one association to {@link AlertDefinitionEntity}
   */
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

  /**
   * Sets the associated history entry and updates the internal fields of this
   * current alert with those from the history entry.
   */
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

// This file was modified from its original (translated from EclipseLink to Hibernate ORM).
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
import jakarta.persistence.ManyToMany;
import jakarta.persistence.PreRemove;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;
import jakarta.persistence.UniqueConstraint;

/**
 * Models an alert that needs to run in the system.
 */
@Entity
@Table(name = "alert_definition", schema = "{{schema}}", uniqueConstraints = @UniqueConstraint(columnNames = {
  "cluster_id", "definition_name"}))
@TableGenerator(name = "alert_definition_id_generator", table = "ambari_sequences", schema = "{{schema}}", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_definition_id_seq", initialValue = 0)
public class AlertDefinitionEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_definition_id_generator")
  @Column(name = "definition_id", nullable = false, updatable = false)
  private Long definitionId;

  // Large text column; read and written as a plain string (see report).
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

  // Large text column; read and written as a plain string (see report).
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

  /**
   * Bi-directional many-to-many association to {@link AlertGroupEntity}
   */
  @ManyToMany(mappedBy = "alertDefinitions", cascade = {CascadeType.PERSIST,
    CascadeType.MERGE, CascadeType.REFRESH})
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

  public boolean isHostIgnored() {
    return !Objects.equals(ignoreHost, 0);
  }

  public void setHostIgnored(boolean ignoreHost) {
    this.ignoreHost = ignoreHost ? Integer.valueOf(1) : Integer.valueOf(0);
  }

  public Integer getIgnoreHost() {
    return ignoreHost;
  }

  public void setIgnoreHost(Integer ignoreHost) {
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
    return !Objects.equals(repeatToleranceEnabled, (short) 0);
  }

  public void setRepeatToleranceEnabled(boolean enabled) {
    repeatToleranceEnabled = Short.valueOf((short) (enabled ? 1 : 0));
  }

  /**
   * Adds the specified alert group to the groups that this definition is
   * associated with. Complements the bidirectional association.
   */
  protected void addAlertGroup(AlertGroupEntity alertGroup) {
    if (null == alertGroups) {
      alertGroups = new HashSet<>();
    }

    alertGroups.add(alertGroup);
  }

  /**
   * Removes the specified alert group from the groups that this definition is
   * associated with. Complements the bidirectional association.
   */
  protected void removeAlertGroup(AlertGroupEntity alertGroup) {
    if (null != alertGroups && alertGroups.contains(alertGroup)) {
      alertGroups.remove(alertGroup);
    }
  }

  /**
   * Called before removal of this entity, removes the non-owning relationship
   * between definitions and groups.
   */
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

    // use the unique ID if it exists
    if (null != definitionId) {
      return Objects.equals(definitionId, that.definitionId);
    }

    return Objects.equals(definitionId, that.definitionId) &&
        Objects.equals(clusterId, that.clusterId) &&
        Objects.equals(definitionName, that.definitionName);
  }

  @Override
  public int hashCode() {
    // use the unique ID if it exists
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

// This file was modified from its original (translated from EclipseLink to Hibernate ORM).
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

/**
 * Manages the logical groupings of {@link AlertDefinitionEntity}s.
 */
@Entity
@Table(
    name = "alert_group",
    schema = "{{schema}}",
    uniqueConstraints = @UniqueConstraint(columnNames = { "cluster_id", "group_name" }))
@TableGenerator(
    name = "alert_group_id_generator",
    table = "ambari_sequences",
    schema = "{{schema}}",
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

  /**
   * Bi-directional many-to-many association to {@link AlertDefinitionEntity}
   */
  @ManyToMany(cascade = CascadeType.MERGE)
  @JoinTable(
      name = "alert_grouping",
      schema = "{{schema}}",
      joinColumns = { @JoinColumn(name = "group_id", nullable = false) },
      inverseJoinColumns = { @JoinColumn(name = "definition_id", nullable = false) })
  private Set<AlertDefinitionEntity> alertDefinitions;

  /**
   * Many-to-many association to {@link AlertTargetEntity}
   */
  @ManyToMany(fetch = FetchType.EAGER, cascade = { CascadeType.MERGE, CascadeType.REFRESH })
  @JoinTable(
      name = "alert_group_target",
      schema = "{{schema}}",
      joinColumns = { @JoinColumn(name = "group_id", nullable = false) },
      inverseJoinColumns = { @JoinColumn(name = "target_id", nullable = false) })
  private Set<AlertTargetEntity> alertTargets;

  public AlertGroupEntity() {
  }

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
    return isDefault == 0 ? false : true;
  }

  public void setDefault(boolean isDefault) {
    this.isDefault = isDefault == false ? 0 : 1;
  }

  public Integer getIsDefault() {
    return isDefault;
  }

  public void setIsDefault(Integer isDefault) {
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
    // for any existing associations, remove "this" from those associations
    if (null != this.alertTargets) {
      // make a copy to prevent ConcurrentModificiationExceptions
      Set<AlertTargetEntity> copyOfAssociatedTargets = new HashSet<>(this.alertTargets);
      for (AlertTargetEntity target : copyOfAssociatedTargets) {
        target.removeAlertGroup(this);
      }
    }

    // update all new targets to reflect "this" as an associated group
    if (null != alertTargets) {
      for (AlertTargetEntity target : alertTargets) {
        target.addAlertGroup(this);
      }
    }

    // update reference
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

    // use the unique ID if it exists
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
    // use the unique ID if it exists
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

// This file was modified from its original (translated from EclipseLink to Hibernate ORM).
package org.apache.ambari.server.orm.entities;

import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

/**
 * An instance of an alert state change that was received.
 */
@Entity
@Table(name = "alert_history", schema = "{{schema}}")
@TableGenerator(name = "alert_history_id_generator", table = "ambari_sequences", schema = "{{schema}}", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_history_id_seq", initialValue = 0)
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

  // Large text column; read and written as a plain string (see report).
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

  /**
   * Unidirectional many-to-one association to {@link AlertDefinitionEntity}
   */
  @ManyToOne
  @JoinColumn(name = "alert_definition_id", nullable = false)
  private AlertDefinitionEntity alertDefinition;

  @Column(name = "alert_definition_id", nullable = false, insertable = false, updatable = false, length = 10)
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

    // use the unique ID if it exists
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
    // use the unique ID if it exists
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

// This file was modified from its original (translated from EclipseLink to Hibernate ORM).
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

/**
 * Represents the need to dispatch a notification to an
 * {@link AlertTargetEntity}.
 */
@Entity
@Table(name = "alert_notice", schema = "{{schema}}")
@TableGenerator(name = "alert_notice_id_generator", table = "ambari_sequences", schema = "{{schema}}", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_notice_id_seq", initialValue = 0)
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

  /**
   * Many-to-one association to {@link AlertHistoryEntity}.
   */
  @ManyToOne
  @JoinColumn(name = "history_id", nullable = false)
  private AlertHistoryEntity alertHistory;

  @Column(name = "history_id", nullable = false, insertable = false, updatable = false, length = 10)
  private Long historyId;

  /**
   * Bi-directional many-to-one association to {@link AlertTargetEntity}
   */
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
    int result = null != uuid ? uuid.hashCode() : 0;
    return result;
  }

}
```

FILE: AlertTargetEntity.java | JavaEntity
```java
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

// This file was modified from its original (translated from EclipseLink to Hibernate ORM).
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
import jakarta.persistence.ManyToMany;
import jakarta.persistence.OneToMany;
import jakarta.persistence.PreRemove;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

/**
 * Represents the audience that will receive dispatches when an alert is
 * triggered.
 */
@Entity
@Table(name = "alert_target", schema = "{{schema}}")
@TableGenerator(
    name = "alert_target_id_generator",
    table = "ambari_sequences",
    schema = "{{schema}}",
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

  // Large text column; read and written as a plain string (see report).
  @Basic
  @Column(name = "properties", length = 32672)
  private String properties;

  @Column(name = "target_name", unique = true, nullable = false, length = 255)
  private String targetName;

  @Column(name = "is_global", nullable = false, length = 1)
  private Short isGlobal = Short.valueOf((short) 0);

  @Column(name = "is_enabled", nullable = false, length = 1)
  private Short isEnabled = Short.valueOf((short) 1);

  /**
   * Bi-directional many-to-many association to {@link AlertGroupEntity}
   */
  @ManyToMany(
      fetch = FetchType.EAGER,
      mappedBy = "alertTargets",
      cascade = { CascadeType.MERGE, CascadeType.REFRESH })
  private Set<AlertGroupEntity> alertGroups;

  /**
   * Bi-directional one-to-many association to {@link AlertNoticeEntity}.
   */
  @OneToMany(cascade = CascadeType.REMOVE, mappedBy = "alertTarget")
  private List<AlertNoticeEntity> alertNotices;

  public AlertTargetEntity() {
  }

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

  public void setTargetName(String targetName) {
    this.targetName = targetName;
  }

  public boolean isGlobal() {
    return isGlobal == 0 ? false : true;
  }

  public void setGlobal(boolean isGlobal) {
    this.isGlobal = isGlobal ? (short) 1 : (short) 0;
  }

  public Short getIsGlobal() {
    return isGlobal;
  }

  public void setIsGlobal(Short isGlobal) {
    this.isGlobal = isGlobal;
  }

  public boolean isEnabled() {
    return isEnabled == 0 ? false : true;
  }

  public void setEnabled(boolean isEnabled) {
    this.isEnabled = isEnabled ? (short) 1 : (short) 0;
  }

  public Short getIsEnabled() {
    return isEnabled;
  }

  public void setIsEnabled(Short isEnabled) {
    this.isEnabled = isEnabled;
  }

  /**
   * Gets an immutable copy of the alert groups that this target is associated
   * with, or an empty set for none.
   */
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

  /**
   * Called before removal of this entity, removes the non-owning relationship
   * between targets and groups.
   */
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

    // use the unique ID if it exists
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
    // use the unique ID if it exists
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

FILE: AlertCurrentEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindAll {

  public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindAll(EntityManager em) {
    String jpql = "SELECT alert FROM AlertCurrentEntity alert";
    return em.createQuery(jpql, AlertCurrentEntity.class);
  }
}
```

FILE: AlertCurrentEntityFindAll.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert
```

FILE: AlertCurrentEntityFindByCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByCluster {

  public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindByCluster(EntityManager em, Long clusterId) {
    String jpql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId";
    return em.createQuery(jpql, AlertCurrentEntity.class)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertCurrentEntityFindByCluster.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId
```

FILE: AlertCurrentEntityFindByDefinitionId.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByDefinitionId {

  public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindByDefinitionId(EntityManager em, Long definitionId) {
    String jpql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId";
    return em.createQuery(jpql, AlertCurrentEntity.class)
        .setParameter("definitionId", definitionId);
  }
}
```

FILE: AlertCurrentEntityFindByDefinitionId.jpql | JpqlQuery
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

  public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindByService(EntityManager em, Long clusterId, String serviceName, List<String> inlist) {
    String jpql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist";
    return em.createQuery(jpql, AlertCurrentEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("serviceName", serviceName)
        .setParameter("inlist", inlist);
  }
}
```

FILE: AlertCurrentEntityFindByService.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist
```

FILE: AlertCurrentEntityFindByHostAndName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByHostAndName {

  public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindByHostAndName(EntityManager em, Long clusterId, String definitionName, String hostName) {
    String jpql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName";
    return em.createQuery(jpql, AlertCurrentEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("definitionName", definitionName)
        .setParameter("hostName", hostName);
  }
}
```

FILE: AlertCurrentEntityFindByHostAndName.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntityFindByNameAndNoHost.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByNameAndNoHost {

  public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindByNameAndNoHost(EntityManager em, Long clusterId, String definitionName) {
    String jpql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL";
    return em.createQuery(jpql, AlertCurrentEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("definitionName", definitionName);
  }
}
```

FILE: AlertCurrentEntityFindByNameAndNoHost.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL
```

FILE: AlertCurrentEntityFindByHostComponent.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByHostComponent {

  public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindByHostComponent(EntityManager em, String serviceName, String componentName, String hostName) {
    String jpql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName";
    return em.createQuery(jpql, AlertCurrentEntity.class)
        .setParameter("serviceName", serviceName)
        .setParameter("componentName", componentName)
        .setParameter("hostName", hostName);
  }
}
```

FILE: AlertCurrentEntityFindByHostComponent.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntityFindByHost.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByHost {

  public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindByHost(EntityManager em, String hostName) {
    String jpql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName";
    return em.createQuery(jpql, AlertCurrentEntity.class)
        .setParameter("hostName", hostName);
  }
}
```

FILE: AlertCurrentEntityFindByHost.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntityFindByServiceName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByServiceName {

  public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindByServiceName(EntityManager em, String serviceName) {
    String jpql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName";
    return em.createQuery(jpql, AlertCurrentEntity.class)
        .setParameter("serviceName", serviceName);
  }
}
```

FILE: AlertCurrentEntityFindByServiceName.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName
```

FILE: AlertCurrentEntityFindDisabled.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindDisabled {

  public static TypedQuery<AlertCurrentEntity> alertCurrentEntityFindDisabled(EntityManager em) {
    String jpql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0";
    return em.createQuery(jpql, AlertCurrentEntity.class);
  }
}
```

FILE: AlertCurrentEntityFindDisabled.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0
```

FILE: AlertDefinitionEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindAll {

  public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntityFindAll(EntityManager em) {
    String jpql = "SELECT ad FROM AlertDefinitionEntity ad";
    return em.createQuery(jpql, AlertDefinitionEntity.class);
  }
}
```

FILE: AlertDefinitionEntityFindAll.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad
```

FILE: AlertDefinitionEntityFindAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindAllInCluster {

  public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntityFindAllInCluster(EntityManager em, Long clusterId) {
    String jpql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId";
    return em.createQuery(jpql, AlertDefinitionEntity.class)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertDefinitionEntityFindAllInCluster.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindAllEnabledInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindAllEnabledInCluster {

  public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntityFindAllEnabledInCluster(EntityManager em, Long clusterId) {
    String jpql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1";
    return em.createQuery(jpql, AlertDefinitionEntity.class)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertDefinitionEntityFindAllEnabledInCluster.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1
```

FILE: AlertDefinitionEntityFindByName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindByName {

  public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntityFindByName(EntityManager em, String definitionName, Long clusterId) {
    String jpql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId";
    return em.createQuery(jpql, AlertDefinitionEntity.class)
        .setParameter("definitionName", definitionName)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertDefinitionEntityFindByName.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByService.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindByService {

  public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntityFindByService(EntityManager em, String serviceName, Long clusterId) {
    String jpql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId";
    return em.createQuery(jpql, AlertDefinitionEntity.class)
        .setParameter("serviceName", serviceName)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertDefinitionEntityFindByService.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByServiceAndComponent.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindByServiceAndComponent {

  public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntityFindByServiceAndComponent(EntityManager em, String serviceName, String componentName, Long clusterId) {
    String jpql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId";
    return em.createQuery(jpql, AlertDefinitionEntity.class)
        .setParameter("serviceName", serviceName)
        .setParameter("componentName", componentName)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponent.jpql | JpqlQuery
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

  public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntityFindByIds(EntityManager em, List<Long> definitionIds) {
    String jpql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds";
    return em.createQuery(jpql, AlertDefinitionEntity.class)
        .setParameter("definitionIds", definitionIds);
  }
}
```

FILE: AlertDefinitionEntityFindByIds.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds
```

FILE: AlertDefinitionEntityFindBySourceType.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindBySourceType {

  public static TypedQuery<AlertDefinitionEntity> alertDefinitionEntityFindBySourceType(EntityManager em, Long clusterId, String sourceType) {
    String jpql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType";
    return em.createQuery(jpql, AlertDefinitionEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("sourceType", sourceType);
  }
}
```

FILE: AlertDefinitionEntityFindBySourceType.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType
```

FILE: AlertGroupEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntityFindAll {

  public static TypedQuery<AlertGroupEntity> alertGroupEntityFindAll(EntityManager em) {
    String jpql = "SELECT alertGroup FROM AlertGroupEntity alertGroup";
    return em.createQuery(jpql, AlertGroupEntity.class);
  }
}
```

FILE: AlertGroupEntityFindAll.jpql | JpqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup
```

FILE: AlertGroupEntityFindAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntityFindAllInCluster {

  public static TypedQuery<AlertGroupEntity> alertGroupEntityFindAllInCluster(EntityManager em, Long clusterId) {
    String jpql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId";
    return em.createQuery(jpql, AlertGroupEntity.class)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertGroupEntityFindAllInCluster.jpql | JpqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntityFindByNameInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntityFindByNameInCluster {

  public static TypedQuery<AlertGroupEntity> alertGroupEntityFindByNameInCluster(EntityManager em, String groupName, Long clusterId) {
    String jpql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId";
    return em.createQuery(jpql, AlertGroupEntity.class)
        .setParameter("groupName", groupName)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertGroupEntityFindByNameInCluster.jpql | JpqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntityFindServiceDefaultGroup.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntityFindServiceDefaultGroup {

  public static TypedQuery<AlertGroupEntity> alertGroupEntityFindServiceDefaultGroup(EntityManager em, Long clusterId, String serviceName) {
    String jpql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1";
    return em.createQuery(jpql, AlertGroupEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("serviceName", serviceName);
  }
}
```

FILE: AlertGroupEntityFindServiceDefaultGroup.jpql | JpqlQuery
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

  public static TypedQuery<AlertGroupEntity> alertGroupEntityFindByIds(EntityManager em, List<Long> groupIds) {
    String jpql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds";
    return em.createQuery(jpql, AlertGroupEntity.class)
        .setParameter("groupIds", groupIds);
  }
}
```

FILE: AlertGroupEntityFindByIds.jpql | JpqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds
```

FILE: AlertHistoryEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAll {

  public static TypedQuery<AlertHistoryEntity> alertHistoryEntityFindAll(EntityManager em) {
    String jpql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory";
    return em.createQuery(jpql, AlertHistoryEntity.class);
  }
}
```

FILE: AlertHistoryEntityFindAll.jpql | JpqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory
```

FILE: AlertHistoryEntityFindAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAllInCluster {

  public static TypedQuery<AlertHistoryEntity> alertHistoryEntityFindAllInCluster(EntityManager em, Long clusterId) {
    String jpql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId";
    return em.createQuery(jpql, AlertHistoryEntity.class)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertHistoryEntityFindAllInCluster.jpql | JpqlQuery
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

  public static TypedQuery<AlertHistoryEntity> alertHistoryEntityFindAllInClusterWithState(EntityManager em, Long clusterId, List<String> alertStates) {
    String jpql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates";
    return em.createQuery(jpql, AlertHistoryEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("alertStates", alertStates);
  }
}
```

FILE: AlertHistoryEntityFindAllInClusterWithState.jpql | JpqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDates.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAllInClusterBetweenDates {

  public static TypedQuery<AlertHistoryEntity> alertHistoryEntityFindAllInClusterBetweenDates(EntityManager em, Long clusterId, Long startDate, Long endDate) {
    String jpql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate";
    return em.createQuery(jpql, AlertHistoryEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("startDate", startDate)
        .setParameter("endDate", endDate);
  }
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDates.jpql | JpqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAllInClusterBeforeDate {

  public static TypedQuery<AlertHistoryEntity> alertHistoryEntityFindAllInClusterBeforeDate(EntityManager em, Long clusterId, Long beforeDate) {
    String jpql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate";
    return em.createQuery(jpql, AlertHistoryEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("beforeDate", beforeDate);
  }
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.jpql | JpqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class AlertHistoryEntityFindAllIdsInClusterBeforeDate {

  public static Query alertHistoryEntityFindAllIdsInClusterBeforeDate(EntityManager em, Long clusterId, Long beforeDate) {
    String jpql = "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate";
    return em.createQuery(jpql)
        .setParameter("clusterId", clusterId)
        .setParameter("beforeDate", beforeDate);
  }
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.jpql | JpqlQuery
```
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAllInClusterAfterDate {

  public static TypedQuery<AlertHistoryEntity> alertHistoryEntityFindAllInClusterAfterDate(EntityManager em, Long clusterId, Long afterDate) {
    String jpql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate";
    return em.createQuery(jpql, AlertHistoryEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("afterDate", afterDate);
  }
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.jpql | JpqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class AlertHistoryEntityFindHistoryIdsByDefinitionId {

  public static Query alertHistoryEntityFindHistoryIdsByDefinitionId(EntityManager em, Long definitionId) {
    String jpql = "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId";
    return em.createQuery(jpql)
        .setParameter("definitionId", definitionId);
  }
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.jpql | JpqlQuery
```
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId
```

FILE: AlertNoticeEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntityFindAll {

  public static TypedQuery<AlertNoticeEntity> alertNoticeEntityFindAll(EntityManager em) {
    String jpql = "SELECT notice FROM AlertNoticeEntity notice";
    return em.createQuery(jpql, AlertNoticeEntity.class);
  }
}
```

FILE: AlertNoticeEntityFindAll.jpql | JpqlQuery
```
SELECT notice FROM AlertNoticeEntity notice
```

FILE: AlertNoticeEntityFindByState.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntityFindByState {

  public static TypedQuery<AlertNoticeEntity> alertNoticeEntityFindByState(EntityManager em, String notifyState) {
    String jpql = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId";
    return em.createQuery(jpql, AlertNoticeEntity.class)
        .setParameter("notifyState", notifyState);
  }
}
```

FILE: AlertNoticeEntityFindByState.jpql | JpqlQuery
```
SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId
```

FILE: AlertNoticeEntityFindByUuid.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntityFindByUuid {

  public static TypedQuery<AlertNoticeEntity> alertNoticeEntityFindByUuid(EntityManager em, String uuid) {
    String jpql = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid";
    return em.createQuery(jpql, AlertNoticeEntity.class)
        .setParameter("uuid", uuid);
  }
}
```

FILE: AlertNoticeEntityFindByUuid.jpql | JpqlQuery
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

  public static TypedQuery<AlertNoticeEntity> alertNoticeEntityFindByHistoryIds(EntityManager em, List<Long> historyIds) {
    String jpql = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds";
    return em.createQuery(jpql, AlertNoticeEntity.class)
        .setParameter("historyIds", historyIds);
  }
}
```

FILE: AlertNoticeEntityFindByHistoryIds.jpql | JpqlQuery
```
SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds
```

FILE: AlertTargetEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntityFindAll {

  public static TypedQuery<AlertTargetEntity> alertTargetEntityFindAll(EntityManager em) {
    String jpql = "SELECT alertTarget FROM AlertTargetEntity alertTarget";
    return em.createQuery(jpql, AlertTargetEntity.class);
  }
}
```

FILE: AlertTargetEntityFindAll.jpql | JpqlQuery
```
SELECT alertTarget FROM AlertTargetEntity alertTarget
```

FILE: AlertTargetEntityFindAllGlobal.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntityFindAllGlobal {

  public static TypedQuery<AlertTargetEntity> alertTargetEntityFindAllGlobal(EntityManager em) {
    String jpql = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1";
    return em.createQuery(jpql, AlertTargetEntity.class);
  }
}
```

FILE: AlertTargetEntityFindAllGlobal.jpql | JpqlQuery
```
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1
```

FILE: AlertTargetEntityFindByName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntityFindByName {

  public static TypedQuery<AlertTargetEntity> alertTargetEntityFindByName(EntityManager em, String targetName) {
    String jpql = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName";
    return em.createQuery(jpql, AlertTargetEntity.class)
        .setParameter("targetName", targetName);
  }
}
```

FILE: AlertTargetEntityFindByName.jpql | JpqlQuery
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

  public static TypedQuery<AlertTargetEntity> alertTargetEntityFindByIds(EntityManager em, List<Long> targetIds) {
    String jpql = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds";
    return em.createQuery(jpql, AlertTargetEntity.class)
        .setParameter("targetIds", targetIds);
  }
}
```

FILE: AlertTargetEntityFindByIds.jpql | JpqlQuery
```
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system-reminder attached by the interface that carries the user's e-mail address (userEmail). It was ignored and is not used anywhere in the translation.",
    "The system prompt of the interface: agent identity, working directory, platform, shell, OS version, current date, knowledge cutoff and model name. Only the model name was used, to fill the 'model' field; the rest was ignored."
  ],
  "assumptions": [
    "Nothing was compiled or run (rule 1); the translation rests on my knowledge of EclipseLink 5 and Hibernate ORM 7 only.",
    "Package: the form says to use the namespace of the input where it has one, so all entity and query classes are in 'org.apache.ambari.server.orm.entities' and not in 'Shop'.",
    "Query naming: the named-query names repeat across entities (findAll, findByIds, findByName, ...), and a Java class name cannot contain a dot. Each query 'Entity.queryName' therefore became the class/file 'EntityQueryName' (for example AlertCurrentEntityFindAll.java and .jpql) with one public static method of the same name in lower camel case (alertCurrentEntityFindAll).",
    "Named queries: the @NamedQueries/@NamedQuery annotations were removed from the entities and the 39 queries delivered as query files only. The JPQL texts are unchanged except that the double blanks in AlertNoticeEntity.findByState were collapsed. The EclipseLink query-results-cache hints of AlertDefinitionEntity.findByName were dropped; they do not affect the rows returned.",
    "Query parameters: one method parameter per JPQL parameter, in order of first appearance in the query text, typed like the compared attribute (Long for ids, cluster ids and the millisecond timestamps startDate/endDate/beforeDate/afterDate; String for names, states, scope, uuid). Parameters used with IN (inlist, alertStates, definitionIds, groupIds, targetIds, historyIds) are java.util.List<String> or java.util.List<Long> and are assumed to be non-empty.",
    "Projection queries (AlertHistoryEntity.findAllIdsInClusterBeforeDate, AlertHistoryEntity.findHistoryIdsByDefinitionId) return jakarta.persistence.Query via em.createQuery(jpql); all others return TypedQuery of the entity.",
    "Implicit joins: paths such as alert.alertHistory.clusterId and alert.alertHistory.alertDefinition.scope are inner joins in both EclipseLink and Hibernate. For alert.alertDefinition.definitionId = :definitionId both frameworks compare the foreign key column alert_current.definition_id without joining alert_definition, so the JPQL was kept as it is.",
    "Referential integrity is assumed: history_id, definition_id, alert_definition_id and target_id always reference existing rows. With a dangling foreign key, EclipseLink would return the row with a null reference, whereas Hibernate would fail when it loads the eager association.",
    "@Lob removed: the @Lob String attributes (latestText, source, description, alertText, properties) are mapped as plain String columns, so Hibernate reads them with getString instead of getClob. This works for TEXT, VARCHAR(MAX), NVARCHAR(MAX) and VARCHAR(n) columns alike; none of the queries filters on these columns, and no DDL is generated.",
    "Schema: '{{schema}}' was added to every @Table, to both @JoinTable mappings (alert_grouping, alert_group_target) and to the @TableGenerator table ambari_sequences.",
    "Id generation: the @TableGenerator/@GeneratedValue(TABLE) mappings are kept. Hibernate and EclipseLink interpret the stored sequence value differently (off-by-one and allocation-block semantics), so inserts through the translated code against sequence rows maintained by EclipseLink are not guaranteed to be collision-free. Only reads were in scope.",
    "Column names left implicit in the input (enabled, hash, uuid, description, properties) are written explicitly with the attribute name; under the case-insensitive collation this equals EclipseLink's upper-cased default names.",
    "Fetch types and cascades are kept as in the input (to-one associations EAGER by default, the two many-to-many sides between groups and targets EAGER, the rest LAZY). Hibernate loads eager associations of query results with additional selects, as EclipseLink does.",
    "Classes that are not on the caller's class path were removed: the unused imports of org.apache.ambari.server.state.* enums, commons-lang EqualsBuilder (replaced with java.util.Objects.equals, same semantics) and Guava ImmutableSet (replaced with an unmodifiable copy of a HashSet). Javadoc was shortened.",
    "Accessors: all accessors of the input are kept with their signatures, including the boolean-typed ones (getEnabled/setEnabled, isHostIgnored, isRepeatToleranceEnabled, isDefault, isGlobal, isEnabled). Raw-typed accessors were added where a mapped field had no accessor under its own name: getAlertDefinition/setAlertDefinition on AlertCurrentEntity, getIgnoreHost/setIgnoreHost on AlertDefinitionEntity, getIsDefault/setIsDefault on AlertGroupEntity, getIsGlobal/setIsGlobal and getIsEnabled/setIsEnabled on AlertTargetEntity. Field access is used, so Hibernate ignores the accessors.",
    "Queries without ORDER BY return the same set of rows but in no guaranteed order, in the source as in the translation.",
    "No native SQL was needed, so there is no SqlQuery file."
  ]
}
```