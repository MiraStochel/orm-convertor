FILE: AlertCurrentEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity {

  private Long alertId;
  private Long historyId;
  private Long definitionId;
  private Long latestTimestamp;
  private String maintenanceState;
  private Long originalTimestamp;
  private String latestText;
  private Long occurrences;
  private String firmness;
  private AlertHistoryEntity alertHistory;
  private AlertDefinitionEntity alertDefinition;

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

  public void setLatestText(String latestText) {
    this.latestText = latestText;
  }

  public Long getOccurrences() {
    return occurrences;
  }

  public void setOccurrences(Long occurrences) {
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
  }

  public AlertDefinitionEntity getAlertDefinition() {
    return alertDefinition;
  }

  public void setAlertDefinition(AlertDefinitionEntity alertDefinition) {
    this.alertDefinition = alertDefinition;
  }
}
```

FILE: AlertDefinitionEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.Set;

public class AlertDefinitionEntity {

  private Long definitionId;
  private String source;
  private Long clusterId;
  private String componentName;
  private String definitionName;
  private String label;
  private String helpURL;
  private String description;
  private String scope;
  private Integer enabled;
  private String hash;
  private Integer scheduleInterval;
  private String serviceName;
  private String sourceType;
  private Integer ignoreHost;
  private Integer repeatTolerance;
  private Short repeatToleranceEnabled;
  private Set<AlertGroupEntity> alertGroups;

  public Long getDefinitionId() {
    return definitionId;
  }

  public void setDefinitionId(Long definitionId) {
    this.definitionId = definitionId;
  }

  public String getSource() {
    return source;
  }

  public void setSource(String source) {
    this.source = source;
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

  public String getDefinitionName() {
    return definitionName;
  }

  public void setDefinitionName(String definitionName) {
    this.definitionName = definitionName;
  }

  public String getLabel() {
    return label;
  }

  public void setLabel(String label) {
    this.label = label;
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

  public String getScope() {
    return scope;
  }

  public void setScope(String scope) {
    this.scope = scope;
  }

  public Integer getEnabled() {
    return enabled;
  }

  public void setEnabled(Integer enabled) {
    this.enabled = enabled;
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

  public Integer getIgnoreHost() {
    return ignoreHost;
  }

  public void setIgnoreHost(Integer ignoreHost) {
    this.ignoreHost = ignoreHost;
  }

  public Integer getRepeatTolerance() {
    return repeatTolerance;
  }

  public void setRepeatTolerance(Integer repeatTolerance) {
    this.repeatTolerance = repeatTolerance;
  }

  public Short getRepeatToleranceEnabled() {
    return repeatToleranceEnabled;
  }

  public void setRepeatToleranceEnabled(Short repeatToleranceEnabled) {
    this.repeatToleranceEnabled = repeatToleranceEnabled;
  }

  public Set<AlertGroupEntity> getAlertGroups() {
    return alertGroups;
  }

  public void setAlertGroups(Set<AlertGroupEntity> alertGroups) {
    this.alertGroups = alertGroups;
  }
}
```

FILE: AlertGroupEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.Set;

public class AlertGroupEntity {

  private Long groupId;
  private Long clusterId;
  private String groupName;
  private Integer isDefault;
  private String serviceName;
  private Set<AlertDefinitionEntity> alertDefinitions;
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
    return alertDefinitions;
  }

  public void setAlertDefinitions(Set<AlertDefinitionEntity> alertDefinitions) {
    this.alertDefinitions = alertDefinitions;
  }

  public Set<AlertTargetEntity> getAlertTargets() {
    return alertTargets;
  }

  public void setAlertTargets(Set<AlertTargetEntity> alertTargets) {
    this.alertTargets = alertTargets;
  }
}
```

FILE: AlertHistoryEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

public class AlertHistoryEntity {

  private Long alertId;
  private String alertInstance;
  private String alertLabel;
  private String alertState;
  private String alertText;
  private Long alertTimestamp;
  private Long clusterId;
  private String componentName;
  private String hostName;
  private String serviceName;
  private AlertDefinitionEntity alertDefinition;
  private Long alertDefinitionId;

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
  }

  public Long getAlertDefinitionId() {
    return alertDefinitionId;
  }

  public void setAlertDefinitionId(Long alertDefinitionId) {
    this.alertDefinitionId = alertDefinitionId;
  }
}
```

FILE: AlertNoticeEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

public class AlertNoticeEntity {

  private Long notificationId;
  private String notifyState;
  private String uuid;
  private AlertHistoryEntity alertHistory;
  private Long historyId;
  private AlertTargetEntity alertTarget;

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
  }
}
```

FILE: AlertTargetEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import java.util.Set;

public class AlertTargetEntity {

  private Long targetId;
  private String description;
  private String notificationType;
  private String properties;
  private String targetName;
  private Short isGlobal;
  private Short isEnabled;
  private Set<AlertGroupEntity> alertGroups;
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

  public void setTargetName(String targetName) {
    this.targetName = targetName;
  }

  public Short getIsGlobal() {
    return isGlobal;
  }

  public void setIsGlobal(Short isGlobal) {
    this.isGlobal = isGlobal;
  }

  public Short getIsEnabled() {
    return isEnabled;
  }

  public void setIsEnabled(Short isEnabled) {
    this.isEnabled = isEnabled;
  }

  public Set<AlertGroupEntity> getAlertGroups() {
    return alertGroups;
  }

  public void setAlertGroups(Set<AlertGroupEntity> alertGroups) {
    this.alertGroups = alertGroups;
  }

  public List<AlertNoticeEntity> getAlertNotices() {
    return alertNotices;
  }

  public void setAlertNotices(List<AlertNoticeEntity> alertNotices) {
    this.alertNotices = alertNotices;
  }
}
```

FILE: AlertCurrentEntityFindAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
           ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
           ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM [{{schema}}].alert_current ac
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertCurrentEntityFindAll {
  List<AlertCurrentEntity> findAll();
}
```

FILE: AlertCurrentEntityFindByCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByCluster">
  <select id="findByCluster" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
           ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
           ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM [{{schema}}].alert_current ac
    INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
    WHERE ah.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByCluster {
  List<AlertCurrentEntity> findByCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertCurrentEntityFindByDefinitionId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByDefinitionId">
  <select id="findByDefinitionId" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
           ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
           ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM [{{schema}}].alert_current ac
    INNER JOIN [{{schema}}].alert_definition ad ON ad.definition_id = ac.definition_id
    WHERE ad.definition_id = #{definitionId}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByDefinitionId.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByDefinitionId {
  List<AlertCurrentEntity> findByDefinitionId(@Param("definitionId") Long definitionId);
}
```

FILE: AlertCurrentEntityFindByService.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByService">
  <select id="findByService" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
           ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
           ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM [{{schema}}].alert_current ac
    INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
    INNER JOIN [{{schema}}].alert_definition ad ON ad.definition_id = ah.alert_definition_id
    WHERE ah.cluster_id = #{clusterId}
      AND ah.service_name = #{serviceName}
      AND ad.scope IN
      <foreach collection="inlist" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByService.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByService {
  List<AlertCurrentEntity> findByService(@Param("clusterId") Long clusterId,
      @Param("serviceName") String serviceName,
      @Param("inlist") List<String> inlist);
}
```

FILE: AlertCurrentEntityFindByHostAndName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByHostAndName">
  <select id="findByHostAndName" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
           ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
           ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM [{{schema}}].alert_current ac
    INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
    INNER JOIN [{{schema}}].alert_definition ad ON ad.definition_id = ah.alert_definition_id
    WHERE ah.cluster_id = #{clusterId}
      AND ad.definition_name = #{definitionName}
      AND ah.host_name = #{hostName}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByHostAndName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByHostAndName {
  List<AlertCurrentEntity> findByHostAndName(@Param("clusterId") Long clusterId,
      @Param("definitionName") String definitionName,
      @Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntityFindByNameAndNoHost.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByNameAndNoHost">
  <select id="findByNameAndNoHost" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
           ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
           ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM [{{schema}}].alert_current ac
    INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
    INNER JOIN [{{schema}}].alert_definition ad ON ad.definition_id = ah.alert_definition_id
    WHERE ah.cluster_id = #{clusterId}
      AND ad.definition_name = #{definitionName}
      AND ah.host_name IS NULL
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByNameAndNoHost.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByNameAndNoHost {
  List<AlertCurrentEntity> findByNameAndNoHost(@Param("clusterId") Long clusterId,
      @Param("definitionName") String definitionName);
}
```

FILE: AlertCurrentEntityFindByHostComponent.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByHostComponent">
  <select id="findByHostComponent" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
           ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
           ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM [{{schema}}].alert_current ac
    INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
    WHERE ah.service_name = #{serviceName}
      AND ah.component_name = #{componentName}
      AND ah.host_name = #{hostName}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByHostComponent.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByHostComponent {
  List<AlertCurrentEntity> findByHostComponent(@Param("serviceName") String serviceName,
      @Param("componentName") String componentName,
      @Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntityFindByHost.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByHost">
  <select id="findByHost" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
           ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
           ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM [{{schema}}].alert_current ac
    INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
    WHERE ah.host_name = #{hostName}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByHost.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByHost {
  List<AlertCurrentEntity> findByHost(@Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntityFindByServiceName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByServiceName">
  <select id="findByServiceName" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
           ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
           ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM [{{schema}}].alert_current ac
    INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
    WHERE ah.service_name = #{serviceName}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByServiceName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByServiceName {
  List<AlertCurrentEntity> findByServiceName(@Param("serviceName") String serviceName);
}
```

FILE: AlertCurrentEntityFindDisabled.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindDisabled">
  <select id="findDisabled" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId,
           ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState,
           ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText,
           ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM [{{schema}}].alert_current ac
    INNER JOIN [{{schema}}].alert_definition ad ON ad.definition_id = ac.definition_id
    WHERE ad.enabled = 0
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindDisabled.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertCurrentEntityFindDisabled {
  List<AlertCurrentEntity> findDisabled();
}
```

FILE: AlertDefinitionEntityFindAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
           ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
           ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
           ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
           ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
           ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM [{{schema}}].alert_definition ad
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertDefinitionEntityFindAll {
  List<AlertDefinitionEntity> findAll();
}
```

FILE: AlertDefinitionEntityFindAllInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindAllInCluster">
  <select id="findAllInCluster" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
           ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
           ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
           ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
           ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
           ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM [{{schema}}].alert_definition ad
    WHERE ad.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindAllInCluster {
  List<AlertDefinitionEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindAllEnabledInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindAllEnabledInCluster">
  <select id="findAllEnabledInCluster" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
           ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
           ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
           ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
           ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
           ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM [{{schema}}].alert_definition ad
    WHERE ad.cluster_id = #{clusterId}
      AND ad.enabled = 1
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindAllEnabledInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindAllEnabledInCluster {
  List<AlertDefinitionEntity> findAllEnabledInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindByName">
  <select id="findByName" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
           ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
           ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
           ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
           ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
           ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM [{{schema}}].alert_definition ad
    WHERE ad.definition_name = #{definitionName}
      AND ad.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByName {
  List<AlertDefinitionEntity> findByName(@Param("definitionName") String definitionName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByService.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindByService">
  <select id="findByService" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
           ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
           ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
           ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
           ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
           ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM [{{schema}}].alert_definition ad
    WHERE ad.service_name = #{serviceName}
      AND ad.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByService.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByService {
  List<AlertDefinitionEntity> findByService(@Param("serviceName") String serviceName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponent.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindByServiceAndComponent">
  <select id="findByServiceAndComponent" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
           ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
           ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
           ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
           ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
           ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM [{{schema}}].alert_definition ad
    WHERE ad.service_name = #{serviceName}
      AND ad.component_name = #{componentName}
      AND ad.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByServiceAndComponent.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByServiceAndComponent {
  List<AlertDefinitionEntity> findByServiceAndComponent(@Param("serviceName") String serviceName,
      @Param("componentName") String componentName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindByIds">
  <select id="findByIds" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
           ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
           ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
           ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
           ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
           ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM [{{schema}}].alert_definition ad
    WHERE ad.definition_id IN
      <foreach collection="definitionIds" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByIds {
  List<AlertDefinitionEntity> findByIds(@Param("definitionIds") List<Long> definitionIds);
}
```

FILE: AlertDefinitionEntityFindBySourceType.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindBySourceType">
  <select id="findBySourceType" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId,
           ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label,
           ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope,
           ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval,
           ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost,
           ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM [{{schema}}].alert_definition ad
    WHERE ad.cluster_id = #{clusterId}
      AND ad.source_type = #{sourceType}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindBySourceType.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindBySourceType {
  List<AlertDefinitionEntity> findBySourceType(@Param("clusterId") Long clusterId,
      @Param("sourceType") String sourceType);
}
```

FILE: AlertGroupEntityFindAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntityFindAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
           ag.is_default AS isDefault, ag.service_name AS serviceName
    FROM [{{schema}}].alert_group ag
  </select>
</mapper>
```

FILE: AlertGroupEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertGroupEntityFindAll {
  List<AlertGroupEntity> findAll();
}
```

FILE: AlertGroupEntityFindAllInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntityFindAllInCluster">
  <select id="findAllInCluster" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
           ag.is_default AS isDefault, ag.service_name AS serviceName
    FROM [{{schema}}].alert_group ag
    WHERE ag.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertGroupEntityFindAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindAllInCluster {
  List<AlertGroupEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertGroupEntityFindByNameInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntityFindByNameInCluster">
  <select id="findByNameInCluster" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
           ag.is_default AS isDefault, ag.service_name AS serviceName
    FROM [{{schema}}].alert_group ag
    WHERE ag.group_name = #{groupName}
      AND ag.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertGroupEntityFindByNameInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindByNameInCluster {
  List<AlertGroupEntity> findByNameInCluster(@Param("groupName") String groupName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertGroupEntityFindServiceDefaultGroup.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntityFindServiceDefaultGroup">
  <select id="findServiceDefaultGroup" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
           ag.is_default AS isDefault, ag.service_name AS serviceName
    FROM [{{schema}}].alert_group ag
    WHERE ag.cluster_id = #{clusterId}
      AND ag.service_name = #{serviceName}
      AND ag.is_default = 1
  </select>
</mapper>
```

FILE: AlertGroupEntityFindServiceDefaultGroup.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindServiceDefaultGroup {
  List<AlertGroupEntity> findServiceDefaultGroup(@Param("clusterId") Long clusterId,
      @Param("serviceName") String serviceName);
}
```

FILE: AlertGroupEntityFindByIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntityFindByIds">
  <select id="findByIds" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName,
           ag.is_default AS isDefault, ag.service_name AS serviceName
    FROM [{{schema}}].alert_group ag
    WHERE ag.group_id IN
      <foreach collection="groupIds" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: AlertGroupEntityFindByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindByIds {
  List<AlertGroupEntity> findByIds(@Param("groupIds") List<Long> groupIds);
}
```

FILE: AlertHistoryEntityFindAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
           ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
           ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
           ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
    FROM [{{schema}}].alert_history ah
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertHistoryEntityFindAll {
  List<AlertHistoryEntity> findAll();
}
```

FILE: AlertHistoryEntityFindAllInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllInCluster">
  <select id="findAllInCluster" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
           ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
           ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
           ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
    FROM [{{schema}}].alert_history ah
    WHERE ah.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInCluster {
  List<AlertHistoryEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertHistoryEntityFindAllInClusterWithState.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllInClusterWithState">
  <select id="findAllInClusterWithState" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
           ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
           ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
           ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
    FROM [{{schema}}].alert_history ah
    WHERE ah.cluster_id = #{clusterId}
      AND ah.alert_state IN
      <foreach collection="alertStates" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterWithState.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterWithState {
  List<AlertHistoryEntity> findAllInClusterWithState(@Param("clusterId") Long clusterId,
      @Param("alertStates") List<String> alertStates);
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDates.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllInClusterBetweenDates">
  <select id="findAllInClusterBetweenDates" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
           ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
           ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
           ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
    FROM [{{schema}}].alert_history ah
    WHERE ah.cluster_id = #{clusterId}
      AND ah.alert_timestamp BETWEEN #{startDate} AND #{endDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDates.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterBetweenDates {
  List<AlertHistoryEntity> findAllInClusterBetweenDates(@Param("clusterId") Long clusterId,
      @Param("startDate") Long startDate,
      @Param("endDate") Long endDate);
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllInClusterBeforeDate">
  <select id="findAllInClusterBeforeDate" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
           ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
           ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
           ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
    FROM [{{schema}}].alert_history ah
    WHERE ah.cluster_id = #{clusterId}
      AND ah.alert_timestamp &lt;= #{beforeDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterBeforeDate {
  List<AlertHistoryEntity> findAllInClusterBeforeDate(@Param("clusterId") Long clusterId,
      @Param("beforeDate") Long beforeDate);
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllIdsInClusterBeforeDate">
  <select id="findAllIdsInClusterBeforeDate" resultType="map">
    SELECT ah.alert_id AS alertId
    FROM [{{schema}}].alert_history ah
    WHERE ah.cluster_id = #{clusterId}
      AND ah.alert_timestamp &lt;= #{beforeDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllIdsInClusterBeforeDate {
  List<Map<String, Object>> findAllIdsInClusterBeforeDate(@Param("clusterId") Long clusterId,
      @Param("beforeDate") Long beforeDate);
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllInClusterAfterDate">
  <select id="findAllInClusterAfterDate" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel,
           ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp,
           ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName,
           ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
    FROM [{{schema}}].alert_history ah
    WHERE ah.cluster_id = #{clusterId}
      AND ah.alert_timestamp &gt;= #{afterDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterAfterDate {
  List<AlertHistoryEntity> findAllInClusterAfterDate(@Param("clusterId") Long clusterId,
      @Param("afterDate") Long afterDate);
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindHistoryIdsByDefinitionId">
  <select id="findHistoryIdsByDefinitionId" resultType="map">
    SELECT ah.alert_id AS alertId
    FROM [{{schema}}].alert_history ah
    WHERE ah.alert_definition_id = #{definitionId}
    ORDER BY ah.alert_id
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindHistoryIdsByDefinitionId {
  List<Map<String, Object>> findHistoryIdsByDefinitionId(@Param("definitionId") Long definitionId);
}
```

FILE: AlertNoticeEntityFindAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntityFindAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT an.notification_id AS notificationId, an.notify_state AS notifyState, an.uuid AS uuid,
           an.history_id AS historyId
    FROM [{{schema}}].alert_notice an
  </select>
</mapper>
```

FILE: AlertNoticeEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertNoticeEntityFindAll {
  List<AlertNoticeEntity> findAll();
}
```

FILE: AlertNoticeEntityFindByState.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntityFindByState">
  <select id="findByState" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT an.notification_id AS notificationId, an.notify_state AS notifyState, an.uuid AS uuid,
           an.history_id AS historyId
    FROM [{{schema}}].alert_notice an
    WHERE an.notify_state = #{notifyState}
    ORDER BY an.notification_id
  </select>
</mapper>
```

FILE: AlertNoticeEntityFindByState.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntityFindByState {
  List<AlertNoticeEntity> findByState(@Param("notifyState") String notifyState);
}
```

FILE: AlertNoticeEntityFindByUuid.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntityFindByUuid">
  <select id="findByUuid" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT an.notification_id AS notificationId, an.notify_state AS notifyState, an.uuid AS uuid,
           an.history_id AS historyId
    FROM [{{schema}}].alert_notice an
    WHERE an.uuid = #{uuid}
  </select>
</mapper>
```

FILE: AlertNoticeEntityFindByUuid.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntityFindByUuid {
  List<AlertNoticeEntity> findByUuid(@Param("uuid") String uuid);
}
```

FILE: AlertNoticeEntityFindByHistoryIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntityFindByHistoryIds">
  <select id="findByHistoryIds" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT an.notification_id AS notificationId, an.notify_state AS notifyState, an.uuid AS uuid,
           an.history_id AS historyId
    FROM [{{schema}}].alert_notice an
    WHERE an.history_id IN
      <foreach collection="historyIds" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: AlertNoticeEntityFindByHistoryIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntityFindByHistoryIds {
  List<AlertNoticeEntity> findByHistoryIds(@Param("historyIds") List<Long> historyIds);
}
```

FILE: AlertTargetEntityFindAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntityFindAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT atg.target_id AS targetId, atg.description AS description,
           atg.notification_type AS notificationType, atg.properties AS properties,
           atg.target_name AS targetName, atg.is_global AS isGlobal, atg.is_enabled AS isEnabled
    FROM [{{schema}}].alert_target atg
  </select>
</mapper>
```

FILE: AlertTargetEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertTargetEntityFindAll {
  List<AlertTargetEntity> findAll();
}
```

FILE: AlertTargetEntityFindAllGlobal.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntityFindAllGlobal">
  <select id="findAllGlobal" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT atg.target_id AS targetId, atg.description AS description,
           atg.notification_type AS notificationType, atg.properties AS properties,
           atg.target_name AS targetName, atg.is_global AS isGlobal, atg.is_enabled AS isEnabled
    FROM [{{schema}}].alert_target atg
    WHERE atg.is_global = 1
  </select>
</mapper>
```

FILE: AlertTargetEntityFindAllGlobal.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertTargetEntityFindAllGlobal {
  List<AlertTargetEntity> findAllGlobal();
}
```

FILE: AlertTargetEntityFindByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntityFindByName">
  <select id="findByName" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT atg.target_id AS targetId, atg.description AS description,
           atg.notification_type AS notificationType, atg.properties AS properties,
           atg.target_name AS targetName, atg.is_global AS isGlobal, atg.is_enabled AS isEnabled
    FROM [{{schema}}].alert_target atg
    WHERE atg.target_name = #{targetName}
  </select>
</mapper>
```

FILE: AlertTargetEntityFindByName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertTargetEntityFindByName {
  List<AlertTargetEntity> findByName(@Param("targetName") String targetName);
}
```

FILE: AlertTargetEntityFindByIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntityFindByIds">
  <select id="findByIds" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT atg.target_id AS targetId, atg.description AS description,
           atg.notification_type AS notificationType, atg.properties AS properties,
           atg.target_name AS targetName, atg.is_global AS isGlobal, atg.is_enabled AS isEnabled
    FROM [{{schema}}].alert_target atg
    WHERE atg.target_id IN
      <foreach collection="targetIds" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: AlertTargetEntityFindByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertTargetEntityFindByIds {
  List<AlertTargetEntity> findByIds(@Param("targetIds") List<Long> targetIds);
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not stated to me by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package org.apache.ambari.server.orm.entities of the input is kept for all domain classes, mapper interfaces and mapper namespaces.",
    "Each query of the input becomes one mapper document and one mapper interface. Mapper and interface name = entity name + capitalized query name (e.g. AlertCurrentEntityFindByCluster); method name = query name without the entity prefix.",
    "39 of the 47 named queries are translated. The 8 left out are the ones the input already notes: the 3 bulk-delete queries of AlertCurrentEntity (removeByHistoryId, removeByHistoryIds, removeByDefinitionId), AlertDefinitionEntity.findByServiceMaster (names an enum constant by its Java path), AlertGroupEntity.findByAssociatedDefinition (MEMBER OF with an entity parameter), the 2 bulk deletes of AlertHistoryEntity (removeByDefinitionId, removeInClusterBeforeDate), and AlertNoticeEntity.removeByHistoryIds.",
    "The schema placeholder is written as [{{schema}}] before every table name in the SQL text. The domain classes carry no table annotations, so no other place needs the placeholder.",
    "The SQL is T-SQL for SQL Server 2022. JPQL path expressions over to-one associations (alertHistory, alertDefinition) are translated as INNER JOIN to the referenced table on the foreign-key columns; the excerpt's foreign keys make this equal to the EclipseLink result.",
    "Each result column is aliased to the Java property name (for example ac.history_id AS historyId), so MyBatis automatic mapping works without mapUnderscoreToCamelCase or any other configuration.",
    "Entity results (resultType = domain class) carry the columns of the entity's own table only. The association properties (alertHistory, alertDefinition, alertTarget, alertGroups, alertDefinitions, alertTargets, alertNotices) are not populated by these queries; the rows returned are the same rows, but the nested objects are not loaded. This follows the rule that resultType names the domain class.",
    "Projections (findAllIdsInClusterBeforeDate, findHistoryIdsByDefinitionId) use resultType=map and return List<Map<String, Object>>; the map key is the alias alertId.",
    "Enum-typed columns (maintenance_state, firmness, scope, source_type, alert_state, notify_state) are String properties holding the constant names, as the input's excerpt rewrote them; the values read from the database are the same.",
    "Parameter types: Long for ids, cluster ids and BIGINT timestamps (startDate, endDate, beforeDate, afterDate); String for names, states, scope and source type; List<Long> or List<String> for the IN collections, which are expanded by a foreach over the parameter.",
    "IN-collection parameters that are empty produce invalid SQL in MyBatis (an empty IN list); the caller must not pass an empty list. EclipseLink's behaviour for an empty collection is not reproduced.",
    "Hard-coded JPQL literals are kept as SQL literals: enabled = 1 and enabled = 0 on alert_definition, is_default = 1 on alert_group, is_global = 1 on alert_target, and the IS NULL test on host_name.",
    "The EclipseLink query-results-cache hints of AlertDefinitionEntity.findByName are not translated; MyBatis has no session cache by default and the translation reads the rows directly from the table.",
    "Ordering is kept only where the JPQL has ORDER BY (findByState, findHistoryIdsByDefinitionId, and the ID-ordering of the notice query); the other queries have no ORDER BY in the input and none is added.",
    "Domain classes have private fields with a plain getter and setter per field, and no annotations. The equals, hashCode, toString and business methods of the input are dropped, since the shape asks for fields with accessors only; the side effects of the input setters (for example setAlertHistory copying the ids) are not reproduced.",
    "Boolean-typed accessors of the input (for example isDefault, isGlobal, isEnabled, getEnabled) are rendered as the Integer or Short accessors of the underlying column types, to keep the MyBatis property types equal to the column types.",
    "Fields for the excerpt's left-out associations and element collections (clusterEntity, alertStates) are not generated, as the input leaves them out. The table alert_target_states is not mapped by any query here.",
    "TEXT columns (alert_source, description, alert_text, latest_text, properties) are read as String.",
    "XML special characters are escaped: less-than-or-equal and greater-than-or-equal are written as entities in the mapper text.",
    "The XML documents use the standard MyBatis mapper DOCTYPE; the caller's class path supplies the MyBatis parser, which resolves the public identifier locally.",
    "The @TableGenerator definitions of the input and the write-side behaviour (ID generation on insert) are not translated, since the translation has no insert, update or delete query."
  ]
}
```