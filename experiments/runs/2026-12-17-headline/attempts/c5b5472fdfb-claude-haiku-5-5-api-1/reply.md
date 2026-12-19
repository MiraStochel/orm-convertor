FILE: AlertCurrentEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity {

  private Long alertId;
  private Long historyId;
  private Long definitionId;
  private Long latestTimestamp;
  private String maintenanceState = "OFF";
  private Long originalTimestamp;
  private String latestText;
  private Long occurrences = Long.valueOf(1);
  private String firmness = "HARD";
  private AlertHistoryEntity alertHistory;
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
  public void setLatestText(String latestText) { this.latestText = latestText; }

  public Long getOccurrences() { return occurrences; }
  public void setOccurrences(Long occurrences) { this.occurrences = occurrences; }

  public String getFirmness() { return firmness; }
  public void setFirmness(String firmness) { this.firmness = firmness; }

  public AlertHistoryEntity getAlertHistory() { return alertHistory; }
  public void setAlertHistory(AlertHistoryEntity alertHistory) { this.alertHistory = alertHistory; }

  public AlertDefinitionEntity getAlertDefinition() { return alertDefinition; }
  public void setAlertDefinition(AlertDefinitionEntity alertDefinition) { this.alertDefinition = alertDefinition; }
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
  private Integer enabled = Integer.valueOf(1);
  private String hash;
  private Integer scheduleInterval;
  private String serviceName;
  private String sourceType;
  private Integer ignoreHost = Integer.valueOf(0);
  private Integer repeatTolerance = Integer.valueOf(1);
  private Short repeatToleranceEnabled = Short.valueOf((short) 0);
  private Set<AlertGroupEntity> alertGroups;

  public Long getDefinitionId() { return definitionId; }
  public void setDefinitionId(Long definitionId) { this.definitionId = definitionId; }

  public String getSource() { return source; }
  public void setSource(String source) { this.source = source; }

  public Long getClusterId() { return clusterId; }
  public void setClusterId(Long clusterId) { this.clusterId = clusterId; }

  public String getComponentName() { return componentName; }
  public void setComponentName(String componentName) { this.componentName = componentName; }

  public String getDefinitionName() { return definitionName; }
  public void setDefinitionName(String definitionName) { this.definitionName = definitionName; }

  public String getLabel() { return label; }
  public void setLabel(String label) { this.label = label; }

  public String getHelpURL() { return helpURL; }
  public void setHelpURL(String helpURL) { this.helpURL = helpURL; }

  public String getDescription() { return description; }
  public void setDescription(String description) { this.description = description; }

  public String getScope() { return scope; }
  public void setScope(String scope) { this.scope = scope; }

  public Integer getEnabled() { return enabled; }
  public void setEnabled(Integer enabled) { this.enabled = enabled; }

  public String getHash() { return hash; }
  public void setHash(String hash) { this.hash = hash; }

  public Integer getScheduleInterval() { return scheduleInterval; }
  public void setScheduleInterval(Integer scheduleInterval) { this.scheduleInterval = scheduleInterval; }

  public String getServiceName() { return serviceName; }
  public void setServiceName(String serviceName) { this.serviceName = serviceName; }

  public String getSourceType() { return sourceType; }
  public void setSourceType(String sourceType) { this.sourceType = sourceType; }

  public Integer getIgnoreHost() { return ignoreHost; }
  public void setIgnoreHost(Integer ignoreHost) { this.ignoreHost = ignoreHost; }

  public Integer getRepeatTolerance() { return repeatTolerance; }
  public void setRepeatTolerance(Integer repeatTolerance) { this.repeatTolerance = repeatTolerance; }

  public Short getRepeatToleranceEnabled() { return repeatToleranceEnabled; }
  public void setRepeatToleranceEnabled(Short repeatToleranceEnabled) { this.repeatToleranceEnabled = repeatToleranceEnabled; }

  public Set<AlertGroupEntity> getAlertGroups() { return alertGroups; }
  public void setAlertGroups(Set<AlertGroupEntity> alertGroups) { this.alertGroups = alertGroups; }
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
  private Integer isDefault = Integer.valueOf(0);
  private String serviceName;
  private Set<AlertDefinitionEntity> alertDefinitions;
  private Set<AlertTargetEntity> alertTargets;

  public Long getGroupId() { return groupId; }
  public void setGroupId(Long groupId) { this.groupId = groupId; }

  public Long getClusterId() { return clusterId; }
  public void setClusterId(Long clusterId) { this.clusterId = clusterId; }

  public String getGroupName() { return groupName; }
  public void setGroupName(String groupName) { this.groupName = groupName; }

  public Integer getIsDefault() { return isDefault; }
  public void setIsDefault(Integer isDefault) { this.isDefault = isDefault; }

  public String getServiceName() { return serviceName; }
  public void setServiceName(String serviceName) { this.serviceName = serviceName; }

  public Set<AlertDefinitionEntity> getAlertDefinitions() { return alertDefinitions; }
  public void setAlertDefinitions(Set<AlertDefinitionEntity> alertDefinitions) { this.alertDefinitions = alertDefinitions; }

  public Set<AlertTargetEntity> getAlertTargets() { return alertTargets; }
  public void setAlertTargets(Set<AlertTargetEntity> alertTargets) { this.alertTargets = alertTargets; }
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
  public void setAlertDefinition(AlertDefinitionEntity alertDefinition) { this.alertDefinition = alertDefinition; }

  public Long getAlertDefinitionId() { return alertDefinitionId; }
  public void setAlertDefinitionId(Long alertDefinitionId) { this.alertDefinitionId = alertDefinitionId; }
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

  public Long getNotificationId() { return notificationId; }
  public void setNotificationId(Long notificationId) { this.notificationId = notificationId; }

  public String getNotifyState() { return notifyState; }
  public void setNotifyState(String notifyState) { this.notifyState = notifyState; }

  public String getUuid() { return uuid; }
  public void setUuid(String uuid) { this.uuid = uuid; }

  public AlertHistoryEntity getAlertHistory() { return alertHistory; }
  public void setAlertHistory(AlertHistoryEntity alertHistory) { this.alertHistory = alertHistory; }

  public Long getHistoryId() { return historyId; }
  public void setHistoryId(Long historyId) { this.historyId = historyId; }

  public AlertTargetEntity getAlertTarget() { return alertTarget; }
  public void setAlertTarget(AlertTargetEntity alertTarget) { this.alertTarget = alertTarget; }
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
  private Short isGlobal = Short.valueOf((short) 0);
  private Short isEnabled = Short.valueOf((short) 1);
  private Set<AlertGroupEntity> alertGroups;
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
  public void setTargetName(String targetName) { this.targetName = targetName; }

  public Short getIsGlobal() { return isGlobal; }
  public void setIsGlobal(Short isGlobal) { this.isGlobal = isGlobal; }

  public Short getIsEnabled() { return isEnabled; }
  public void setIsEnabled(Short isEnabled) { this.isEnabled = isEnabled; }

  public Set<AlertGroupEntity> getAlertGroups() { return alertGroups; }
  public void setAlertGroups(Set<AlertGroupEntity> alertGroups) { this.alertGroups = alertGroups; }

  public List<AlertNoticeEntity> getAlertNotices() { return alertNotices; }
  public void setAlertNotices(List<AlertNoticeEntity> alertNotices) { this.alertNotices = alertNotices; }
}
```

FILE: AlertCurrentEntityFindAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByCluster">
  <select id="findByCluster" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByDefinitionId">
  <select id="findByDefinitionId" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ac.definition_id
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByService">
  <select id="findByService" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
    INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ah.alert_definition_id
    WHERE ah.cluster_id = #{clusterId}
      AND ah.service_name = #{serviceName}
      AND ad.scope IN <foreach collection="inlist" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByService.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByService {
  List<AlertCurrentEntity> findByService(@Param("clusterId") Long clusterId, @Param("serviceName") String serviceName, @Param("inlist") List<String> inlist);
}
```

FILE: AlertCurrentEntityFindByHostAndName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByHostAndName">
  <select id="findByHostAndName" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
    INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ah.alert_definition_id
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
  List<AlertCurrentEntity> findByHostAndName(@Param("clusterId") Long clusterId, @Param("definitionName") String definitionName, @Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntityFindByNameAndNoHost.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByNameAndNoHost">
  <select id="findByNameAndNoHost" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
    INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ah.alert_definition_id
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
  List<AlertCurrentEntity> findByNameAndNoHost(@Param("clusterId") Long clusterId, @Param("definitionName") String definitionName);
}
```

FILE: AlertCurrentEntityFindByHostComponent.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByHostComponent">
  <select id="findByHostComponent" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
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
  List<AlertCurrentEntity> findByHostComponent(@Param("serviceName") String serviceName, @Param("componentName") String componentName, @Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntityFindByHost.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByHost">
  <select id="findByHost" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByServiceName">
  <select id="findByServiceName" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    INNER JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindDisabled">
  <select id="findDisabled" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    INNER JOIN {{schema}}.alert_definition ad ON ad.definition_id = ac.definition_id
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId, ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label, ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition ad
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindAllInCluster">
  <select id="findAllInCluster" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId, ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label, ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition ad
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindAllEnabledInCluster">
  <select id="findAllEnabledInCluster" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId, ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label, ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition ad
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindByName">
  <select id="findByName" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId, ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label, ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition ad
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
  List<AlertDefinitionEntity> findByName(@Param("definitionName") String definitionName, @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByService.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindByService">
  <select id="findByService" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId, ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label, ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition ad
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
  List<AlertDefinitionEntity> findByService(@Param("serviceName") String serviceName, @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponent.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindByServiceAndComponent">
  <select id="findByServiceAndComponent" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId, ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label, ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition ad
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
  List<AlertDefinitionEntity> findByServiceAndComponent(@Param("serviceName") String serviceName, @Param("componentName") String componentName, @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindByIds">
  <select id="findByIds" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId, ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label, ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition ad
    WHERE ad.definition_id IN <foreach collection="definitionIds" item="item" open="(" separator="," close=")">#{item}</foreach>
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindBySourceType">
  <select id="findBySourceType" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId, ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label, ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition ad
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
  List<AlertDefinitionEntity> findBySourceType(@Param("clusterId") Long clusterId, @Param("sourceType") String sourceType);
}
```

FILE: AlertGroupEntityFindAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntityFindAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName, ag.is_default AS isDefault, ag.service_name AS serviceName
    FROM {{schema}}.alert_group ag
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntityFindAllInCluster">
  <select id="findAllInCluster" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName, ag.is_default AS isDefault, ag.service_name AS serviceName
    FROM {{schema}}.alert_group ag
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntityFindByNameInCluster">
  <select id="findByNameInCluster" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName, ag.is_default AS isDefault, ag.service_name AS serviceName
    FROM {{schema}}.alert_group ag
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
  List<AlertGroupEntity> findByNameInCluster(@Param("groupName") String groupName, @Param("clusterId") Long clusterId);
}
```

FILE: AlertGroupEntityFindServiceDefaultGroup.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntityFindServiceDefaultGroup">
  <select id="findServiceDefaultGroup" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName, ag.is_default AS isDefault, ag.service_name AS serviceName
    FROM {{schema}}.alert_group ag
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
  List<AlertGroupEntity> findServiceDefaultGroup(@Param("clusterId") Long clusterId, @Param("serviceName") String serviceName);
}
```

FILE: AlertGroupEntityFindByIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntityFindByIds">
  <select id="findByIds" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName, ag.is_default AS isDefault, ag.service_name AS serviceName
    FROM {{schema}}.alert_group ag
    WHERE ag.group_id IN <foreach collection="groupIds" item="item" open="(" separator="," close=")">#{item}</foreach>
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel, ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp, ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName, ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
    FROM {{schema}}.alert_history ah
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllInCluster">
  <select id="findAllInCluster" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel, ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp, ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName, ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
    FROM {{schema}}.alert_history ah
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllInClusterWithState">
  <select id="findAllInClusterWithState" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel, ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp, ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName, ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
    FROM {{schema}}.alert_history ah
    WHERE ah.cluster_id = #{clusterId}
      AND ah.alert_state IN <foreach collection="alertStates" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterWithState.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterWithState {
  List<AlertHistoryEntity> findAllInClusterWithState(@Param("clusterId") Long clusterId, @Param("alertStates") List<String> alertStates);
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDates.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllInClusterBetweenDates">
  <select id="findAllInClusterBetweenDates" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel, ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp, ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName, ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
    FROM {{schema}}.alert_history ah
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
  List<AlertHistoryEntity> findAllInClusterBetweenDates(@Param("clusterId") Long clusterId, @Param("startDate") Long startDate, @Param("endDate") Long endDate);
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllInClusterBeforeDate">
  <select id="findAllInClusterBeforeDate" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel, ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp, ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName, ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
    FROM {{schema}}.alert_history ah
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
  List<AlertHistoryEntity> findAllInClusterBeforeDate(@Param("clusterId") Long clusterId, @Param("beforeDate") Long beforeDate);
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllIdsInClusterBeforeDate">
  <select id="findAllIdsInClusterBeforeDate" resultType="map">
    SELECT ah.alert_id AS alertId
    FROM {{schema}}.alert_history ah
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
  List<Map<String, Object>> findAllIdsInClusterBeforeDate(@Param("clusterId") Long clusterId, @Param("beforeDate") Long beforeDate);
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllInClusterAfterDate">
  <select id="findAllInClusterAfterDate" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT ah.alert_id AS alertId, ah.alert_instance AS alertInstance, ah.alert_label AS alertLabel, ah.alert_state AS alertState, ah.alert_text AS alertText, ah.alert_timestamp AS alertTimestamp, ah.cluster_id AS clusterId, ah.component_name AS componentName, ah.host_name AS hostName, ah.service_name AS serviceName, ah.alert_definition_id AS alertDefinitionId
    FROM {{schema}}.alert_history ah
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
  List<AlertHistoryEntity> findAllInClusterAfterDate(@Param("clusterId") Long clusterId, @Param("afterDate") Long afterDate);
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindHistoryIdsByDefinitionId">
  <select id="findHistoryIdsByDefinitionId" resultType="map">
    SELECT ah.alert_id AS alertId
    FROM {{schema}}.alert_history ah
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntityFindAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT an.notification_id AS notificationId, an.notify_state AS notifyState, an.uuid AS uuid, an.history_id AS historyId
    FROM {{schema}}.alert_notice an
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntityFindByState">
  <select id="findByState" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT an.notification_id AS notificationId, an.notify_state AS notifyState, an.uuid AS uuid, an.history_id AS historyId
    FROM {{schema}}.alert_notice an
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntityFindByUuid">
  <select id="findByUuid" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT an.notification_id AS notificationId, an.notify_state AS notifyState, an.uuid AS uuid, an.history_id AS historyId
    FROM {{schema}}.alert_notice an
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntityFindByHistoryIds">
  <select id="findByHistoryIds" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT an.notification_id AS notificationId, an.notify_state AS notifyState, an.uuid AS uuid, an.history_id AS historyId
    FROM {{schema}}.alert_notice an
    WHERE an.history_id IN <foreach collection="historyIds" item="item" open="(" separator="," close=")">#{item}</foreach>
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntityFindAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT tg.target_id AS targetId, tg.description AS description, tg.notification_type AS notificationType, tg.properties AS properties, tg.target_name AS targetName, tg.is_global AS isGlobal, tg.is_enabled AS isEnabled
    FROM {{schema}}.alert_target tg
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntityFindAllGlobal">
  <select id="findAllGlobal" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT tg.target_id AS targetId, tg.description AS description, tg.notification_type AS notificationType, tg.properties AS properties, tg.target_name AS targetName, tg.is_global AS isGlobal, tg.is_enabled AS isEnabled
    FROM {{schema}}.alert_target tg
    WHERE tg.is_global = 1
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntityFindByName">
  <select id="findByName" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT tg.target_id AS targetId, tg.description AS description, tg.notification_type AS notificationType, tg.properties AS properties, tg.target_name AS targetName, tg.is_global AS isGlobal, tg.is_enabled AS isEnabled
    FROM {{schema}}.alert_target tg
    WHERE tg.target_name = #{targetName}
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntityFindByIds">
  <select id="findByIds" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT tg.target_id AS targetId, tg.description AS description, tg.notification_type AS notificationType, tg.properties AS properties, tg.target_name AS targetName, tg.is_global AS isGlobal, tg.is_enabled AS isEnabled
    FROM {{schema}}.alert_target tg
    WHERE tg.target_id IN <foreach collection="targetIds" item="item" open="(" separator="," close=")">#{item}</foreach>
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
  "model": "Claude, a model made by Anthropic (exact model name and version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package of all domain classes and mapper interfaces is org.apache.ambari.server.orm.entities, the package of the input.",
    "Translated are the 39 read-only named queries: 10 in AlertCurrentEntity, 8 in AlertDefinitionEntity, 5 in AlertGroupEntity, 8 in AlertHistoryEntity, 4 in AlertNoticeEntity, 4 in AlertTargetEntity. Left out as the input's excerpt notes say: the bulk deletes AlertCurrentEntity.removeByHistoryId, removeByHistoryIds and removeByDefinitionId, AlertHistoryEntity.removeByDefinitionId and removeInClusterBeforeDate, and AlertNoticeEntity.removeByHistoryIds.",
    "The queries AlertDefinitionEntity.findByServiceMaster and AlertGroupEntity.findByAssociatedDefinition are not in the input as queries (only notes), so no mapper was written for them.",
    "Mapper and interface names are the entity name followed by the method name, for example AlertCurrentEntityFindByCluster; the mapper method id is the query name without the entity prefix.",
    "Each mapper's namespace is package.MapperName, and each interface method is named after the query; the interface has one method, so no further naming is needed.",
    "Results are mapped with resultType and SQL column aliases equal to the Java property names (for example ah.alert_id AS alertId), so MyBatis needs no mapUnderscoreToCamelCase setting.",
    "Only the entity's own columns are mapped. Association fields (alertHistory, alertDefinition, alertTarget, alertGroups, alertDefinitions, alertTargets, alertNotices) are declared in the domain classes but are not populated by these mappers; no nested result maps were written.",
    "JPQL path expressions in WHERE (for example alert.alertHistory.clusterId, alert.alertHistory.alertDefinition.scope) are translated to INNER JOINs along the foreign keys (alert_current.history_id, alert_history.alert_definition_id, alert_current.definition_id), assuming referential integrity so that these inner joins keep the same rows.",
    "Enum-typed columns (maintenance_state, firmness, scope, source_type, alert_state, notify_state) are read as String holding the constant names, as the input's rewritten fields do; parameters of those columns are String.",
    "The accessors are written in standard bean form for every field (for example getIsDefault/setIsDefault with Integer, getEnabled returning Integer, getIsGlobal/getIsEnabled with Short), replacing the input's boolean-style accessors, so that the MyBatis property names match the column aliases; the input's logic in setters and equals/hashCode/toString, and the lifecycle callbacks, are not carried over because they are not data access.",
    "Field initial values of the input are kept; the input's annotations (JPA, EclipseLink, TableGenerator, NamedQuery, QueryHint) are removed because the domain classes carry no annotations.",
    "The EclipseLink query-results-cache hints of AlertDefinitionEntity.findByName have no MyBatis counterpart and are not carried over.",
    "The IN lists use MyBatis foreach with parentheses; an empty collection passed by the caller yields invalid SQL, and the caller must not pass an empty list.",
    "The projection queries (AlertHistoryEntity.findAllIdsInClusterBeforeDate and findHistoryIdsByDefinitionId) use resultType=\"map\", so their methods return List<Map<String, Object>> with the key alertId.",
    "Every table is written as {{schema}}.<table>; column types are assumed to match the Java types (bigint to Long, int to Integer, smallint to Short, character types to String).",
    "The Mapper 3.0 DTD public identifier is used in the DOCTYPE; MyBatis resolves it locally, so no network access is needed.",
    "Since the input uses BETWEEN, <= and >= on Long timestamps, the parameters of those queries are Long."
  ]
}
```