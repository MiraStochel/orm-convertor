FILE: ClientAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class ClientAttributeEntity {

    private String CLIENT_ID;

    private String name;

    private String value;

    private ClientEntity client;

    public String getCLIENT_ID() {
        return CLIENT_ID;
    }

    public void setCLIENT_ID(String value) {
        this.CLIENT_ID = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }

    public ClientEntity getClient() {
        return client;
    }

    public void setClient(ClientEntity value) {
        this.client = value;
    }
}
```

FILE: ClientAttributeEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.ClientAttributeEntityMapper">
    <resultMap id="ClientAttributeEntity" type="org.keycloak.models.jpa.entities.ClientAttributeEntity" autoMapping="false">
        <id column="CLIENT_ID" property="CLIENT_ID" jdbcType="VARCHAR" />
        <id column="NAME" property="name" jdbcType="VARCHAR" />
        <result column="VALUE" property="value" jdbcType="NVARCHAR" />
    </resultMap>
</mapper>
```

FILE: ClientEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.ArrayList;
import java.util.List;

public class ClientEntity {

    private String id;

    private String name;

    private String description;

    private String clientId;

    private boolean enabled;

    private boolean alwaysDisplayInConsole;

    private String secret;

    private String registrationToken;

    private String clientAuthenticatorType;

    private int notBefore;

    private boolean publicClient;

    private String protocol;

    private boolean frontchannelLogout;

    private boolean fullScopeAllowed;

    private String realmId;

    private Long createdTimestamp;

    private Long lastModifiedTimestamp;

    private boolean surrogateAuthRequired;

    private String rootUrl;

    private String baseUrl;

    private String managementUrl;

    private boolean bearerOnly;

    private boolean consentRequired;

    private boolean standardFlowEnabled;

    private boolean implicitFlowEnabled;

    private boolean directAccessGrantsEnabled;

    private boolean serviceAccountsEnabled;

    private int nodeReRegistrationTimeout;

    private List<ClientAttributeEntity> attributes = new ArrayList<>();

    private List<ProtocolMapperEntity> protocolMappers = new ArrayList<>();

    public String getId() {
        return id;
    }

    public void setId(String value) {
        this.id = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String value) {
        this.description = value;
    }

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String value) {
        this.clientId = value;
    }

    public boolean isEnabled() {
        return enabled;
    }

    public void setEnabled(boolean value) {
        this.enabled = value;
    }

    public boolean isAlwaysDisplayInConsole() {
        return alwaysDisplayInConsole;
    }

    public void setAlwaysDisplayInConsole(boolean value) {
        this.alwaysDisplayInConsole = value;
    }

    public String getSecret() {
        return secret;
    }

    public void setSecret(String value) {
        this.secret = value;
    }

    public String getRegistrationToken() {
        return registrationToken;
    }

    public void setRegistrationToken(String value) {
        this.registrationToken = value;
    }

    public String getClientAuthenticatorType() {
        return clientAuthenticatorType;
    }

    public void setClientAuthenticatorType(String value) {
        this.clientAuthenticatorType = value;
    }

    public int getNotBefore() {
        return notBefore;
    }

    public void setNotBefore(int value) {
        this.notBefore = value;
    }

    public boolean isPublicClient() {
        return publicClient;
    }

    public void setPublicClient(boolean value) {
        this.publicClient = value;
    }

    public String getProtocol() {
        return protocol;
    }

    public void setProtocol(String value) {
        this.protocol = value;
    }

    public boolean isFrontchannelLogout() {
        return frontchannelLogout;
    }

    public void setFrontchannelLogout(boolean value) {
        this.frontchannelLogout = value;
    }

    public boolean isFullScopeAllowed() {
        return fullScopeAllowed;
    }

    public void setFullScopeAllowed(boolean value) {
        this.fullScopeAllowed = value;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String value) {
        this.realmId = value;
    }

    public Long getCreatedTimestamp() {
        return createdTimestamp;
    }

    public Long getLastModifiedTimestamp() {
        return lastModifiedTimestamp;
    }

    public boolean isSurrogateAuthRequired() {
        return surrogateAuthRequired;
    }

    public void setSurrogateAuthRequired(boolean value) {
        this.surrogateAuthRequired = value;
    }

    public String getRootUrl() {
        return rootUrl;
    }

    public void setRootUrl(String value) {
        this.rootUrl = value;
    }

    public String getBaseUrl() {
        return baseUrl;
    }

    public void setBaseUrl(String value) {
        this.baseUrl = value;
    }

    public String getManagementUrl() {
        return managementUrl;
    }

    public void setManagementUrl(String value) {
        this.managementUrl = value;
    }

    public boolean isBearerOnly() {
        return bearerOnly;
    }

    public void setBearerOnly(boolean value) {
        this.bearerOnly = value;
    }

    public boolean isConsentRequired() {
        return consentRequired;
    }

    public void setConsentRequired(boolean value) {
        this.consentRequired = value;
    }

    public boolean isStandardFlowEnabled() {
        return standardFlowEnabled;
    }

    public void setStandardFlowEnabled(boolean value) {
        this.standardFlowEnabled = value;
    }

    public boolean isImplicitFlowEnabled() {
        return implicitFlowEnabled;
    }

    public void setImplicitFlowEnabled(boolean value) {
        this.implicitFlowEnabled = value;
    }

    public boolean isDirectAccessGrantsEnabled() {
        return directAccessGrantsEnabled;
    }

    public void setDirectAccessGrantsEnabled(boolean value) {
        this.directAccessGrantsEnabled = value;
    }

    public boolean isServiceAccountsEnabled() {
        return serviceAccountsEnabled;
    }

    public void setServiceAccountsEnabled(boolean value) {
        this.serviceAccountsEnabled = value;
    }

    public int getNodeReRegistrationTimeout() {
        return nodeReRegistrationTimeout;
    }

    public void setNodeReRegistrationTimeout(int value) {
        this.nodeReRegistrationTimeout = value;
    }

    public List<ClientAttributeEntity> getAttributes() {
        return attributes;
    }

    public void setAttributes(List<ClientAttributeEntity> value) {
        this.attributes = value;
    }

    public List<ProtocolMapperEntity> getProtocolMappers() {
        return protocolMappers;
    }

    public void setProtocolMappers(List<ProtocolMapperEntity> value) {
        this.protocolMappers = value;
    }
}
```

FILE: ClientEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.ClientEntityMapper">
    <resultMap id="ClientEntity" type="org.keycloak.models.jpa.entities.ClientEntity" autoMapping="false">
        <id column="ID" property="id" jdbcType="VARCHAR" />
        <result column="NAME" property="name" jdbcType="NVARCHAR" />
        <result column="DESCRIPTION" property="description" jdbcType="NVARCHAR" />
        <result column="CLIENT_ID" property="clientId" jdbcType="VARCHAR" />
        <result column="ENABLED" property="enabled" jdbcType="BOOLEAN" />
        <result column="ALWAYS_DISPLAY_IN_CONSOLE" property="alwaysDisplayInConsole" jdbcType="BOOLEAN" />
        <result column="SECRET" property="secret" jdbcType="VARCHAR" />
        <result column="REGISTRATION_TOKEN" property="registrationToken" jdbcType="VARCHAR" />
        <result column="CLIENT_AUTHENTICATOR_TYPE" property="clientAuthenticatorType" jdbcType="VARCHAR" />
        <result column="NOT_BEFORE" property="notBefore" jdbcType="INTEGER" />
        <result column="PUBLIC_CLIENT" property="publicClient" jdbcType="BOOLEAN" />
        <result column="PROTOCOL" property="protocol" jdbcType="VARCHAR" />
        <result column="FRONTCHANNEL_LOGOUT" property="frontchannelLogout" jdbcType="BOOLEAN" />
        <result column="FULL_SCOPE_ALLOWED" property="fullScopeAllowed" jdbcType="BOOLEAN" />
        <result column="REALM_ID" property="realmId" jdbcType="VARCHAR" />
        <result column="CREATED_TIMESTAMP" property="createdTimestamp" jdbcType="BIGINT" />
        <result column="LAST_MODIFIED_TIMESTAMP" property="lastModifiedTimestamp" jdbcType="BIGINT" />
        <result column="SURROGATE_AUTH_REQUIRED" property="surrogateAuthRequired" jdbcType="BOOLEAN" />
        <result column="ROOT_URL" property="rootUrl" jdbcType="VARCHAR" />
        <result column="BASE_URL" property="baseUrl" jdbcType="VARCHAR" />
        <result column="MANAGEMENT_URL" property="managementUrl" jdbcType="VARCHAR" />
        <result column="BEARER_ONLY" property="bearerOnly" jdbcType="BOOLEAN" />
        <result column="CONSENT_REQUIRED" property="consentRequired" jdbcType="BOOLEAN" />
        <result column="STANDARD_FLOW_ENABLED" property="standardFlowEnabled" jdbcType="BOOLEAN" />
        <result column="IMPLICIT_FLOW_ENABLED" property="implicitFlowEnabled" jdbcType="BOOLEAN" />
        <result column="DIRECT_ACCESS_GRANTS_ENABLED" property="directAccessGrantsEnabled" jdbcType="BOOLEAN" />
        <result column="SERVICE_ACCOUNTS_ENABLED" property="serviceAccountsEnabled" jdbcType="BOOLEAN" />
        <result column="NODE_REREG_TIMEOUT" property="nodeReRegistrationTimeout" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: ClientScopeAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class ClientScopeAttributeEntity {

    private String SCOPE_ID;

    private String name;

    private String value;

    private ClientScopeEntity clientScope;

    public String getSCOPE_ID() {
        return SCOPE_ID;
    }

    public void setSCOPE_ID(String value) {
        this.SCOPE_ID = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }

    public ClientScopeEntity getClientScope() {
        return clientScope;
    }

    public void setClientScope(ClientScopeEntity value) {
        this.clientScope = value;
    }
}
```

FILE: ClientScopeAttributeEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.ClientScopeAttributeEntityMapper">
    <resultMap id="ClientScopeAttributeEntity" type="org.keycloak.models.jpa.entities.ClientScopeAttributeEntity" autoMapping="false">
        <id column="SCOPE_ID" property="SCOPE_ID" jdbcType="VARCHAR" />
        <id column="NAME" property="name" jdbcType="VARCHAR" />
        <result column="VALUE" property="value" jdbcType="VARCHAR" />
    </resultMap>
</mapper>
```

FILE: ClientScopeClientMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class ClientScopeClientMappingEntity {

    private String clientScopeId;

    private String clientId;

    private boolean defaultScope;

    public String getClientScopeId() {
        return clientScopeId;
    }

    public void setClientScopeId(String value) {
        this.clientScopeId = value;
    }

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String value) {
        this.clientId = value;
    }

    public boolean isDefaultScope() {
        return defaultScope;
    }

    public void setDefaultScope(boolean value) {
        this.defaultScope = value;
    }
}
```

FILE: ClientScopeClientMappingEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.ClientScopeClientMappingEntityMapper">
    <resultMap id="ClientScopeClientMappingEntity" type="org.keycloak.models.jpa.entities.ClientScopeClientMappingEntity" autoMapping="false">
        <id column="SCOPE_ID" property="clientScopeId" jdbcType="VARCHAR" />
        <id column="CLIENT_ID" property="clientId" jdbcType="VARCHAR" />
        <result column="DEFAULT_SCOPE" property="defaultScope" jdbcType="BOOLEAN" />
    </resultMap>
</mapper>
```

FILE: ClientScopeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.ArrayList;
import java.util.List;

public class ClientScopeEntity {

    private String id;

    private String name;

    private String description;

    private String realmId;

    private String protocol;

    private List<ProtocolMapperEntity> protocolMappers = new ArrayList<>();

    private List<ClientScopeAttributeEntity> attributes = new ArrayList<>();

    public String getId() {
        return id;
    }

    public void setId(String value) {
        this.id = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String value) {
        this.description = value;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String value) {
        this.realmId = value;
    }

    public String getProtocol() {
        return protocol;
    }

    public void setProtocol(String value) {
        this.protocol = value;
    }

    public List<ProtocolMapperEntity> getProtocolMappers() {
        return protocolMappers;
    }

    public void setProtocolMappers(List<ProtocolMapperEntity> value) {
        this.protocolMappers = value;
    }

    public List<ClientScopeAttributeEntity> getAttributes() {
        return attributes;
    }

    public void setAttributes(List<ClientScopeAttributeEntity> value) {
        this.attributes = value;
    }
}
```

FILE: ClientScopeEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.ClientScopeEntityMapper">
    <resultMap id="ClientScopeEntity" type="org.keycloak.models.jpa.entities.ClientScopeEntity" autoMapping="false">
        <id column="ID" property="id" jdbcType="VARCHAR" />
        <result column="NAME" property="name" jdbcType="VARCHAR" />
        <result column="DESCRIPTION" property="description" jdbcType="NVARCHAR" />
        <result column="REALM_ID" property="realmId" jdbcType="VARCHAR" />
        <result column="PROTOCOL" property="protocol" jdbcType="VARCHAR" />
    </resultMap>
</mapper>
```

FILE: ClientScopeRoleMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class ClientScopeRoleMappingEntity {

    private String SCOPE_ID;

    private String ROLE_ID;

    private ClientScopeEntity clientScope;

    private RoleEntity role;

    public String getSCOPE_ID() {
        return SCOPE_ID;
    }

    public void setSCOPE_ID(String value) {
        this.SCOPE_ID = value;
    }

    public String getROLE_ID() {
        return ROLE_ID;
    }

    public void setROLE_ID(String value) {
        this.ROLE_ID = value;
    }

    public ClientScopeEntity getClientScope() {
        return clientScope;
    }

    public void setClientScope(ClientScopeEntity value) {
        this.clientScope = value;
    }

    public RoleEntity getRole() {
        return role;
    }

    public void setRole(RoleEntity value) {
        this.role = value;
    }
}
```

FILE: ClientScopeRoleMappingEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.ClientScopeRoleMappingEntityMapper">
    <resultMap id="ClientScopeRoleMappingEntity" type="org.keycloak.models.jpa.entities.ClientScopeRoleMappingEntity" autoMapping="false">
        <id column="SCOPE_ID" property="SCOPE_ID" jdbcType="VARCHAR" />
        <id column="ROLE_ID" property="ROLE_ID" jdbcType="VARCHAR" />
    </resultMap>
</mapper>
```

FILE: CompositeRoleEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class CompositeRoleEntity {

    private String COMPOSITE;

    private String CHILD_ROLE;

    private RoleEntity parentRole;

    private RoleEntity childRole;

    public String getCOMPOSITE() {
        return COMPOSITE;
    }

    public void setCOMPOSITE(String value) {
        this.COMPOSITE = value;
    }

    public String getCHILD_ROLE() {
        return CHILD_ROLE;
    }

    public void setCHILD_ROLE(String value) {
        this.CHILD_ROLE = value;
    }

    public RoleEntity getParentRole() {
        return parentRole;
    }

    public void setParentRole(RoleEntity value) {
        this.parentRole = value;
    }

    public RoleEntity getChildRole() {
        return childRole;
    }

    public void setChildRole(RoleEntity value) {
        this.childRole = value;
    }
}
```

FILE: CompositeRoleEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.CompositeRoleEntityMapper">
    <resultMap id="CompositeRoleEntity" type="org.keycloak.models.jpa.entities.CompositeRoleEntity" autoMapping="false">
        <id column="COMPOSITE" property="COMPOSITE" jdbcType="VARCHAR" />
        <id column="CHILD_ROLE" property="CHILD_ROLE" jdbcType="VARCHAR" />
    </resultMap>
</mapper>
```

FILE: CredentialEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class CredentialEntity {

    private String id;

    private String type;

    private String userLabel;

    private Long createdDate;

    private String secretData;

    private String credentialData;

    private int priority;

    private byte[] salt;

    private int version;

    private UserEntity user;

    public String getId() {
        return id;
    }

    public void setId(String value) {
        this.id = value;
    }

    public String getType() {
        return type;
    }

    public void setType(String value) {
        this.type = value;
    }

    public String getUserLabel() {
        return userLabel;
    }

    public void setUserLabel(String value) {
        this.userLabel = value;
    }

    public Long getCreatedDate() {
        return createdDate;
    }

    public void setCreatedDate(Long value) {
        this.createdDate = value;
    }

    public String getSecretData() {
        return secretData;
    }

    public void setSecretData(String value) {
        this.secretData = value;
    }

    public String getCredentialData() {
        return credentialData;
    }

    public void setCredentialData(String value) {
        this.credentialData = value;
    }

    public int getPriority() {
        return priority;
    }

    public void setPriority(int value) {
        this.priority = value;
    }

    public byte[] getSalt() {
        return salt;
    }

    public void setSalt(byte[] value) {
        this.salt = value;
    }

    public int getVersion() {
        return version;
    }

    public void setVersion(int value) {
        this.version = value;
    }

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity value) {
        this.user = value;
    }
}
```

FILE: CredentialEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.CredentialEntityMapper">
    <resultMap id="CredentialEntity" type="org.keycloak.models.jpa.entities.CredentialEntity" autoMapping="false">
        <id column="ID" property="id" jdbcType="VARCHAR" />
        <result column="TYPE" property="type" jdbcType="VARCHAR" />
        <result column="USER_LABEL" property="userLabel" jdbcType="VARCHAR" />
        <result column="CREATED_DATE" property="createdDate" jdbcType="BIGINT" />
        <result column="SECRET_DATA" property="secretData" jdbcType="VARCHAR" />
        <result column="CREDENTIAL_DATA" property="credentialData" jdbcType="VARCHAR" />
        <result column="PRIORITY" property="priority" jdbcType="INTEGER" />
        <result column="SALT" property="salt" jdbcType="VARBINARY" />
        <result column="VERSION" property="version" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: FederatedIdentityEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class FederatedIdentityEntity {

    private String USER_ID;

    private String identityProvider;

    private String realmId;

    private String userId;

    private String userName;

    private String token;

    private UserEntity user;

    public String getUSER_ID() {
        return USER_ID;
    }

    public void setUSER_ID(String value) {
        this.USER_ID = value;
    }

    public String getIdentityProvider() {
        return identityProvider;
    }

    public void setIdentityProvider(String value) {
        this.identityProvider = value;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String value) {
        this.realmId = value;
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String value) {
        this.userId = value;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String value) {
        this.userName = value;
    }

    public String getToken() {
        return token;
    }

    public void setToken(String value) {
        this.token = value;
    }

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity value) {
        this.user = value;
    }
}
```

FILE: FederatedIdentityEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FederatedIdentityEntityMapper">
    <resultMap id="FederatedIdentityEntity" type="org.keycloak.models.jpa.entities.FederatedIdentityEntity" autoMapping="false">
        <id column="USER_ID" property="USER_ID" jdbcType="VARCHAR" />
        <id column="IDENTITY_PROVIDER" property="identityProvider" jdbcType="VARCHAR" />
        <result column="REALM_ID" property="realmId" jdbcType="VARCHAR" />
        <result column="FEDERATED_USER_ID" property="userId" jdbcType="VARCHAR" />
        <result column="FEDERATED_USERNAME" property="userName" jdbcType="VARCHAR" />
        <result column="TOKEN" property="token" jdbcType="VARCHAR" />
    </resultMap>
</mapper>
```

FILE: GroupAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class GroupAttributeEntity {

    private String id;

    private String name;

    private String value;

    private GroupEntity group;

    public String getId() {
        return id;
    }

    public void setId(String value) {
        this.id = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }

    public GroupEntity getGroup() {
        return group;
    }

    public void setGroup(GroupEntity value) {
        this.group = value;
    }
}
```

FILE: GroupAttributeEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupAttributeEntityMapper">
    <resultMap id="GroupAttributeEntity" type="org.keycloak.models.jpa.entities.GroupAttributeEntity" autoMapping="false">
        <id column="ID" property="id" jdbcType="VARCHAR" />
        <result column="NAME" property="name" jdbcType="VARCHAR" />
        <result column="VALUE" property="value" jdbcType="NVARCHAR" />
    </resultMap>
</mapper>
```

FILE: GroupEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.ArrayList;
import java.util.List;

public class GroupEntity {

    private String id;

    private String name;

    private String description;

    private String parentId;

    private String realm;

    private int type;

    private Long createdTimestamp;

    private Long lastModifiedTimestamp;

    private String organizationId;

    private List<GroupAttributeEntity> attributes = new ArrayList<>();

    public String getId() {
        return id;
    }

    public void setId(String value) {
        this.id = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String value) {
        this.description = value;
    }

    public String getParentId() {
        return parentId;
    }

    public void setParentId(String value) {
        this.parentId = value;
    }

    public String getRealm() {
        return realm;
    }

    public void setRealm(String value) {
        this.realm = value;
    }

    public int getType() {
        return type;
    }

    public void setType(int value) {
        this.type = value;
    }

    public Long getCreatedTimestamp() {
        return createdTimestamp;
    }

    public void setCreatedTimestamp(Long value) {
        this.createdTimestamp = value;
    }

    public Long getLastModifiedTimestamp() {
        return lastModifiedTimestamp;
    }

    public void setLastModifiedTimestamp(Long value) {
        this.lastModifiedTimestamp = value;
    }

    public String getOrganizationId() {
        return organizationId;
    }

    public void setOrganizationId(String value) {
        this.organizationId = value;
    }

    public List<GroupAttributeEntity> getAttributes() {
        return attributes;
    }

    public void setAttributes(List<GroupAttributeEntity> value) {
        this.attributes = value;
    }
}
```

FILE: GroupEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupEntityMapper">
    <resultMap id="GroupEntity" type="org.keycloak.models.jpa.entities.GroupEntity" autoMapping="false">
        <id column="ID" property="id" jdbcType="VARCHAR" />
        <result column="NAME" property="name" jdbcType="NVARCHAR" />
        <result column="DESCRIPTION" property="description" jdbcType="NVARCHAR" />
        <result column="PARENT_GROUP" property="parentId" jdbcType="VARCHAR" />
        <result column="REALM_ID" property="realm" jdbcType="VARCHAR" />
        <result column="TYPE" property="type" jdbcType="INTEGER" />
        <result column="CREATED_TIMESTAMP" property="createdTimestamp" jdbcType="BIGINT" />
        <result column="LAST_MODIFIED_TIMESTAMP" property="lastModifiedTimestamp" jdbcType="BIGINT" />
        <result column="ORG_ID" property="organizationId" jdbcType="VARCHAR" />
    </resultMap>
</mapper>
```

FILE: GroupRoleMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class GroupRoleMappingEntity {

    private String GROUP_ID;

    private String roleId;

    private GroupEntity group;

    public String getGROUP_ID() {
        return GROUP_ID;
    }

    public void setGROUP_ID(String value) {
        this.GROUP_ID = value;
    }

    public String getRoleId() {
        return roleId;
    }

    public void setRoleId(String value) {
        this.roleId = value;
    }

    public GroupEntity getGroup() {
        return group;
    }

    public void setGroup(GroupEntity value) {
        this.group = value;
    }
}
```

FILE: GroupRoleMappingEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupRoleMappingEntityMapper">
    <resultMap id="GroupRoleMappingEntity" type="org.keycloak.models.jpa.entities.GroupRoleMappingEntity" autoMapping="false">
        <id column="GROUP_ID" property="GROUP_ID" jdbcType="VARCHAR" />
        <id column="ROLE_ID" property="roleId" jdbcType="VARCHAR" />
    </resultMap>
</mapper>
```

FILE: ProtocolMapperEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class ProtocolMapperEntity {

    private String id;

    private String name;

    private String protocol;

    private String protocolMapper;

    private ClientEntity client;

    private ClientScopeEntity clientScope;

    public String getId() {
        return id;
    }

    public void setId(String value) {
        this.id = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public String getProtocol() {
        return protocol;
    }

    public void setProtocol(String value) {
        this.protocol = value;
    }

    public String getProtocolMapper() {
        return protocolMapper;
    }

    public void setProtocolMapper(String value) {
        this.protocolMapper = value;
    }

    public ClientEntity getClient() {
        return client;
    }

    public void setClient(ClientEntity value) {
        this.client = value;
    }

    public ClientScopeEntity getClientScope() {
        return clientScope;
    }

    public void setClientScope(ClientScopeEntity value) {
        this.clientScope = value;
    }
}
```

FILE: ProtocolMapperEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.ProtocolMapperEntityMapper">
    <resultMap id="ProtocolMapperEntity" type="org.keycloak.models.jpa.entities.ProtocolMapperEntity" autoMapping="false">
        <id column="ID" property="id" jdbcType="VARCHAR" />
        <result column="NAME" property="name" jdbcType="VARCHAR" />
        <result column="PROTOCOL" property="protocol" jdbcType="VARCHAR" />
        <result column="PROTOCOL_MAPPER_NAME" property="protocolMapper" jdbcType="VARCHAR" />
    </resultMap>
</mapper>
```

FILE: RoleAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class RoleAttributeEntity {

    private String id;

    private String name;

    private String value;

    private RoleEntity role;

    public String getId() {
        return id;
    }

    public void setId(String value) {
        this.id = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }

    public RoleEntity getRole() {
        return role;
    }

    public void setRole(RoleEntity value) {
        this.role = value;
    }
}
```

FILE: RoleAttributeEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.RoleAttributeEntityMapper">
    <resultMap id="RoleAttributeEntity" type="org.keycloak.models.jpa.entities.RoleAttributeEntity" autoMapping="false">
        <id column="ID" property="id" jdbcType="VARCHAR" />
        <result column="NAME" property="name" jdbcType="VARCHAR" />
        <result column="VALUE" property="value" jdbcType="NVARCHAR" />
    </resultMap>
</mapper>
```

FILE: RoleEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.ArrayList;
import java.util.List;

public class RoleEntity {

    private String id;

    private String name;

    private String description;

    private String realmId;

    private boolean clientRole;

    private String clientId;

    private String clientRealmConstraint;

    private List<RoleAttributeEntity> attributes = new ArrayList<>();

    public String getId() {
        return id;
    }

    public void setId(String value) {
        this.id = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String value) {
        this.description = value;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String value) {
        this.realmId = value;
    }

    public boolean isClientRole() {
        return clientRole;
    }

    public void setClientRole(boolean value) {
        this.clientRole = value;
    }

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String value) {
        this.clientId = value;
    }

    public String getClientRealmConstraint() {
        return clientRealmConstraint;
    }

    public void setClientRealmConstraint(String value) {
        this.clientRealmConstraint = value;
    }

    public List<RoleAttributeEntity> getAttributes() {
        return attributes;
    }

    public void setAttributes(List<RoleAttributeEntity> value) {
        this.attributes = value;
    }
}
```

FILE: RoleEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.RoleEntityMapper">
    <resultMap id="RoleEntity" type="org.keycloak.models.jpa.entities.RoleEntity" autoMapping="false">
        <id column="ID" property="id" jdbcType="VARCHAR" />
        <result column="NAME" property="name" jdbcType="NVARCHAR" />
        <result column="DESCRIPTION" property="description" jdbcType="NVARCHAR" />
        <result column="REALM_ID" property="realmId" jdbcType="VARCHAR" />
        <result column="CLIENT_ROLE" property="clientRole" jdbcType="BOOLEAN" />
        <result column="CLIENT" property="clientId" jdbcType="VARCHAR" />
        <result column="CLIENT_REALM_CONSTRAINT" property="clientRealmConstraint" jdbcType="VARCHAR" />
    </resultMap>
</mapper>
```

FILE: UserAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class UserAttributeEntity {

    private String id;

    private String name;

    private String value;

    private byte[] longValueHash;

    private byte[] longValueHashLowerCase;

    private String longValue;

    private UserEntity user;

    public String getId() {
        return id;
    }

    public void setId(String value) {
        this.id = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }

    public byte[] getLongValueHash() {
        return longValueHash;
    }

    public void setLongValueHash(byte[] value) {
        this.longValueHash = value;
    }

    public byte[] getLongValueHashLowerCase() {
        return longValueHashLowerCase;
    }

    public void setLongValueHashLowerCase(byte[] value) {
        this.longValueHashLowerCase = value;
    }

    public String getLongValue() {
        return longValue;
    }

    public void setLongValue(String value) {
        this.longValue = value;
    }

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity value) {
        this.user = value;
    }
}
```

FILE: UserAttributeEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserAttributeEntityMapper">
    <resultMap id="UserAttributeEntity" type="org.keycloak.models.jpa.entities.UserAttributeEntity" autoMapping="false">
        <id column="ID" property="id" jdbcType="VARCHAR" />
        <result column="NAME" property="name" jdbcType="VARCHAR" />
        <result column="VALUE" property="value" jdbcType="NVARCHAR" />
        <result column="LONG_VALUE_HASH" property="longValueHash" jdbcType="BINARY" />
        <result column="LONG_VALUE_HASH_LOWER_CASE" property="longValueHashLowerCase" jdbcType="BINARY" />
        <result column="LONG_VALUE" property="longValue" jdbcType="NVARCHAR" />
    </resultMap>
</mapper>
```

FILE: UserConsentClientScopeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class UserConsentClientScopeEntity {

    private String USER_CONSENT_ID;

    private String scopeId;

    private String parameter;

    private UserConsentEntity userConsent;

    public String getUSER_CONSENT_ID() {
        return USER_CONSENT_ID;
    }

    public void setUSER_CONSENT_ID(String value) {
        this.USER_CONSENT_ID = value;
    }

    public String getScopeId() {
        return scopeId;
    }

    public void setScopeId(String value) {
        this.scopeId = value;
    }

    public String getParameter() {
        return parameter;
    }

    public void setParameter(String value) {
        this.parameter = value;
    }

    public UserConsentEntity getUserConsent() {
        return userConsent;
    }

    public void setUserConsent(UserConsentEntity value) {
        this.userConsent = value;
    }
}
```

FILE: UserConsentClientScopeEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentClientScopeEntityMapper">
    <resultMap id="UserConsentClientScopeEntity" type="org.keycloak.models.jpa.entities.UserConsentClientScopeEntity" autoMapping="false">
        <id column="USER_CONSENT_ID" property="USER_CONSENT_ID" jdbcType="VARCHAR" />
        <id column="SCOPE_ID" property="scopeId" jdbcType="VARCHAR" />
        <id column="PARAMETER" property="parameter" jdbcType="VARCHAR" />
    </resultMap>
</mapper>
```

FILE: UserConsentEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.ArrayList;
import java.util.List;

public class UserConsentEntity {

    private String id;

    private String clientId;

    private String clientStorageProvider;

    private String externalClientId;

    private Long createdDate;

    private Long lastUpdatedDate;

    private UserEntity user;

    private List<UserConsentClientScopeEntity> grantedClientScopes = new ArrayList<>();

    public String getId() {
        return id;
    }

    public void setId(String value) {
        this.id = value;
    }

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String value) {
        this.clientId = value;
    }

    public String getClientStorageProvider() {
        return clientStorageProvider;
    }

    public void setClientStorageProvider(String value) {
        this.clientStorageProvider = value;
    }

    public String getExternalClientId() {
        return externalClientId;
    }

    public void setExternalClientId(String value) {
        this.externalClientId = value;
    }

    public Long getCreatedDate() {
        return createdDate;
    }

    public void setCreatedDate(Long value) {
        this.createdDate = value;
    }

    public Long getLastUpdatedDate() {
        return lastUpdatedDate;
    }

    public void setLastUpdatedDate(Long value) {
        this.lastUpdatedDate = value;
    }

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity value) {
        this.user = value;
    }

    public List<UserConsentClientScopeEntity> getGrantedClientScopes() {
        return grantedClientScopes;
    }

    public void setGrantedClientScopes(List<UserConsentClientScopeEntity> value) {
        this.grantedClientScopes = value;
    }
}
```

FILE: UserConsentEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentEntityMapper">
    <resultMap id="UserConsentEntity" type="org.keycloak.models.jpa.entities.UserConsentEntity" autoMapping="false">
        <id column="ID" property="id" jdbcType="VARCHAR" />
        <result column="CLIENT_ID" property="clientId" jdbcType="VARCHAR" />
        <result column="CLIENT_STORAGE_PROVIDER" property="clientStorageProvider" jdbcType="VARCHAR" />
        <result column="EXTERNAL_CLIENT_ID" property="externalClientId" jdbcType="VARCHAR" />
        <result column="CREATED_DATE" property="createdDate" jdbcType="BIGINT" />
        <result column="LAST_UPDATED_DATE" property="lastUpdatedDate" jdbcType="BIGINT" />
    </resultMap>
</mapper>
```

FILE: UserEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.ArrayList;
import java.util.List;

public class UserEntity {

    private String id;

    private String username;

    private String firstName;

    private Long createdTimestamp;

    private Long lastModifiedTimestamp;

    private String lastName;

    private String email;

    private boolean enabled;

    private boolean emailVerified;

    private String emailConstraint;

    private String realmId;

    private String federationLink;

    private String serviceAccountClientLink;

    private int notBefore;

    private List<UserAttributeEntity> attributes = new ArrayList<>();

    private List<UserRequiredActionEntity> requiredActions = new ArrayList<>();

    private List<CredentialEntity> credentials = new ArrayList<>();

    private List<FederatedIdentityEntity> federatedIdentities = new ArrayList<>();

    public String getId() {
        return id;
    }

    public void setId(String value) {
        this.id = value;
    }

    public String getUsername() {
        return username;
    }

    public void setUsername(String value) {
        this.username = value;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String value) {
        this.firstName = value;
    }

    public Long getCreatedTimestamp() {
        return createdTimestamp;
    }

    public void setCreatedTimestamp(Long value) {
        this.createdTimestamp = value;
    }

    public Long getLastModifiedTimestamp() {
        return lastModifiedTimestamp;
    }

    public void setLastModifiedTimestamp(Long value) {
        this.lastModifiedTimestamp = value;
    }

    public String getLastName() {
        return lastName;
    }

    public void setLastName(String value) {
        this.lastName = value;
    }

    public String getEmail() {
        return email;
    }

    public boolean isEnabled() {
        return enabled;
    }

    public void setEnabled(boolean value) {
        this.enabled = value;
    }

    public boolean isEmailVerified() {
        return emailVerified;
    }

    public void setEmailVerified(boolean value) {
        this.emailVerified = value;
    }

    public String getEmailConstraint() {
        return emailConstraint;
    }

    public void setEmailConstraint(String value) {
        this.emailConstraint = value;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String value) {
        this.realmId = value;
    }

    public String getFederationLink() {
        return federationLink;
    }

    public void setFederationLink(String value) {
        this.federationLink = value;
    }

    public String getServiceAccountClientLink() {
        return serviceAccountClientLink;
    }

    public void setServiceAccountClientLink(String value) {
        this.serviceAccountClientLink = value;
    }

    public int getNotBefore() {
        return notBefore;
    }

    public void setNotBefore(int value) {
        this.notBefore = value;
    }

    public List<UserAttributeEntity> getAttributes() {
        return attributes;
    }

    public void setAttributes(List<UserAttributeEntity> value) {
        this.attributes = value;
    }

    public List<UserRequiredActionEntity> getRequiredActions() {
        return requiredActions;
    }

    public void setRequiredActions(List<UserRequiredActionEntity> value) {
        this.requiredActions = value;
    }

    public List<CredentialEntity> getCredentials() {
        return credentials;
    }

    public void setCredentials(List<CredentialEntity> value) {
        this.credentials = value;
    }

    public List<FederatedIdentityEntity> getFederatedIdentities() {
        return federatedIdentities;
    }

    public void setFederatedIdentities(List<FederatedIdentityEntity> value) {
        this.federatedIdentities = value;
    }
}
```

FILE: UserEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserEntityMapper">
    <resultMap id="UserEntity" type="org.keycloak.models.jpa.entities.UserEntity" autoMapping="false">
        <id column="ID" property="id" jdbcType="VARCHAR" />
        <result column="USERNAME" property="username" jdbcType="NVARCHAR" />
        <result column="FIRST_NAME" property="firstName" jdbcType="NVARCHAR" />
        <result column="CREATED_TIMESTAMP" property="createdTimestamp" jdbcType="BIGINT" />
        <result column="LAST_MODIFIED_TIMESTAMP" property="lastModifiedTimestamp" jdbcType="BIGINT" />
        <result column="LAST_NAME" property="lastName" jdbcType="NVARCHAR" />
        <result column="EMAIL" property="email" jdbcType="VARCHAR" />
        <result column="ENABLED" property="enabled" jdbcType="BOOLEAN" />
        <result column="EMAIL_VERIFIED" property="emailVerified" jdbcType="BOOLEAN" />
        <result column="EMAIL_CONSTRAINT" property="emailConstraint" jdbcType="VARCHAR" />
        <result column="REALM_ID" property="realmId" jdbcType="VARCHAR" />
        <result column="FEDERATION_LINK" property="federationLink" jdbcType="VARCHAR" />
        <result column="SERVICE_ACCOUNT_CLIENT_LINK" property="serviceAccountClientLink" jdbcType="VARCHAR" />
        <result column="NOT_BEFORE" property="notBefore" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: UserGroupMembershipEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class UserGroupMembershipEntity {

    private String USER_ID;

    private String groupId;

    private String membershipType;

    private UserEntity user;

    public String getUSER_ID() {
        return USER_ID;
    }

    public void setUSER_ID(String value) {
        this.USER_ID = value;
    }

    public String getGroupId() {
        return groupId;
    }

    public void setGroupId(String value) {
        this.groupId = value;
    }

    public String getMembershipType() {
        return membershipType;
    }

    public void setMembershipType(String value) {
        this.membershipType = value;
    }

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity value) {
        this.user = value;
    }
}
```

FILE: UserGroupMembershipEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserGroupMembershipEntityMapper">
    <resultMap id="UserGroupMembershipEntity" type="org.keycloak.models.jpa.entities.UserGroupMembershipEntity" autoMapping="false">
        <id column="USER_ID" property="USER_ID" jdbcType="VARCHAR" />
        <id column="GROUP_ID" property="groupId" jdbcType="VARCHAR" />
        <result column="MEMBERSHIP_TYPE" property="membershipType" jdbcType="VARCHAR" />
    </resultMap>
</mapper>
```

FILE: UserRequiredActionEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class UserRequiredActionEntity {

    private String USER_ID;

    private String action;

    private UserEntity user;

    public String getUSER_ID() {
        return USER_ID;
    }

    public void setUSER_ID(String value) {
        this.USER_ID = value;
    }

    public String getAction() {
        return action;
    }

    public void setAction(String value) {
        this.action = value;
    }

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity value) {
        this.user = value;
    }
}
```

FILE: UserRequiredActionEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserRequiredActionEntityMapper">
    <resultMap id="UserRequiredActionEntity" type="org.keycloak.models.jpa.entities.UserRequiredActionEntity" autoMapping="false">
        <id column="USER_ID" property="USER_ID" jdbcType="VARCHAR" />
        <id column="REQUIRED_ACTION" property="action" jdbcType="VARCHAR" />
    </resultMap>
</mapper>
```

FILE: UserRoleMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class UserRoleMappingEntity {

    private String USER_ID;

    private String roleId;

    private UserEntity user;

    public String getUSER_ID() {
        return USER_ID;
    }

    public void setUSER_ID(String value) {
        this.USER_ID = value;
    }

    public String getRoleId() {
        return roleId;
    }

    public void setRoleId(String value) {
        this.roleId = value;
    }

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity value) {
        this.user = value;
    }
}
```

FILE: UserRoleMappingEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserRoleMappingEntityMapper">
    <resultMap id="UserRoleMappingEntity" type="org.keycloak.models.jpa.entities.UserRoleMappingEntity" autoMapping="false">
        <id column="USER_ID" property="USER_ID" jdbcType="VARCHAR" />
        <id column="ROLE_ID" property="roleId" jdbcType="VARCHAR" />
    </resultMap>
</mapper>
```

FILE: GetClientByIdMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetClientByIdMapper {
List<ClientEntity> getClientById(@Param("id") String id, @Param("realm") String realm);
}
```

FILE: XML.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientByIdMapper">
    <select id="getClientById" resultMap="org.keycloak.models.jpa.entities.ClientEntityMapper.ClientEntity">
        SELECT *
        FROM CLIENT AS client
        WHERE client.ID = #{id} AND client.REALM_ID = #{realm}
    </select>
</mapper>
```

FILE: GetAlwaysDisplayInConsoleClientsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetAlwaysDisplayInConsoleClientsMapper {
List<Map<String, Object>> getAlwaysDisplayInConsoleClients(@Param("realm") String realm);
}
```

FILE: XML2.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetAlwaysDisplayInConsoleClientsMapper">
    <select id="getAlwaysDisplayInConsoleClients" resultType="map">
        SELECT client.ID
        FROM CLIENT AS client
        WHERE client.ALWAYS_DISPLAY_IN_CONSOLE = 1 AND client.REALM_ID = #{realm}
        ORDER BY client.CLIENT_ID ASC
    </select>
</mapper>
```

FILE: FindClientIdByClientIdMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface FindClientIdByClientIdMapper {
List<Map<String, Object>> findClientIdByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```

FILE: XML3.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindClientIdByClientIdMapper">
    <select id="findClientIdByClientId" resultType="map">
        SELECT client.ID
        FROM CLIENT AS client
        WHERE client.CLIENT_ID = #{clientId} AND client.REALM_ID = #{realm}
    </select>
</mapper>
```

FILE: FindClientByClientIdMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FindClientByClientIdMapper {
List<ClientEntity> findClientByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```

FILE: XML4.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindClientByClientIdMapper">
    <select id="findClientByClientId" resultMap="org.keycloak.models.jpa.entities.ClientEntityMapper.ClientEntity">
        SELECT *
        FROM CLIENT AS client
        WHERE client.CLIENT_ID = #{clientId} AND client.REALM_ID = #{realm}
    </select>
</mapper>
```

FILE: ClientScopeClientMappingIdsByClientMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface ClientScopeClientMappingIdsByClientMapper {
List<Map<String, Object>> clientScopeClientMappingIdsByClient(@Param("clientId") String clientId, @Param("defaultScope") boolean defaultScope);
}
```

FILE: XML5.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.ClientScopeClientMappingIdsByClientMapper">
    <select id="clientScopeClientMappingIdsByClient" resultType="map">
        SELECT m.SCOPE_ID
        FROM CLIENT_SCOPE_CLIENT AS m
        WHERE m.CLIENT_ID = #{clientId} AND m.DEFAULT_SCOPE = #{defaultScope}
    </select>
</mapper>
```

FILE: GetClientScopeIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetClientScopeIdsMapper {
List<Map<String, Object>> getClientScopeIds(@Param("realm") String realm);
}
```

FILE: XML6.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientScopeIdsMapper">
    <select id="getClientScopeIds" resultType="map">
        SELECT scope.ID
        FROM CLIENT_SCOPE AS scope
        WHERE scope.REALM_ID = #{realm}
    </select>
</mapper>
```

FILE: GetClientScopesByProtocolMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetClientScopesByProtocolMapper {
List<ClientScopeEntity> getClientScopesByProtocol(@Param("realm") String realm, @Param("protocol") String protocol);
}
```

FILE: XML7.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientScopesByProtocolMapper">
    <select id="getClientScopesByProtocol" resultMap="org.keycloak.models.jpa.entities.ClientScopeEntityMapper.ClientScopeEntity">
        SELECT *
        FROM CLIENT_SCOPE AS S
        WHERE S.REALM_ID = #{realm} AND S.PROTOCOL = #{protocol}
    </select>
</mapper>
```

FILE: CredentialByUserMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CredentialByUserMapper {
List<CredentialEntity> credentialByUser(@Param("userId") String userId);
}
```

FILE: XML8.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.CredentialByUserMapper">
    <select id="credentialByUser" resultMap="org.keycloak.models.jpa.entities.CredentialEntityMapper.CredentialEntity">
        SELECT *
        FROM CREDENTIAL AS cred
        WHERE EXISTS (SELECT * FROM USER_ENTITY AS u WHERE cred.USER_ID = u.ID AND u.ID = #{userId})
        ORDER BY cred.PRIORITY ASC
    </select>
</mapper>
```

FILE: FindFederatedIdentityByUserMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FindFederatedIdentityByUserMapper {
List<FederatedIdentityEntity> findFederatedIdentityByUser(@Param("userId") String userId);
}
```

FILE: XML9.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindFederatedIdentityByUserMapper">
    <select id="findFederatedIdentityByUser" resultMap="org.keycloak.models.jpa.entities.FederatedIdentityEntityMapper.FederatedIdentityEntity">
        SELECT *
        FROM FEDERATED_IDENTITY AS link
        WHERE link.USER_ID = #{userId}
    </select>
</mapper>
```

FILE: FindFederatedIdentityByUserAndProviderMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FindFederatedIdentityByUserAndProviderMapper {
List<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(@Param("userId") String userId, @Param("identityProvider") String identityProvider);
}
```

FILE: XML10.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindFederatedIdentityByUserAndProviderMapper">
    <select id="findFederatedIdentityByUserAndProvider" resultMap="org.keycloak.models.jpa.entities.FederatedIdentityEntityMapper.FederatedIdentityEntity">
        SELECT *
        FROM FEDERATED_IDENTITY AS link
        WHERE link.USER_ID = #{userId} AND link.IDENTITY_PROVIDER = #{identityProvider}
    </select>
</mapper>
```

FILE: FindUserByFederatedIdentityAndRealmMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FindUserByFederatedIdentityAndRealmMapper {
List<UserEntity> findUserByFederatedIdentityAndRealm(@Param("realmId") String realmId, @Param("identityProvider") String identityProvider, @Param("userId") String userId);
}
```

FILE: XML11.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindUserByFederatedIdentityAndRealmMapper">
    <select id="findUserByFederatedIdentityAndRealm" resultMap="org.keycloak.models.jpa.entities.UserEntityMapper.UserEntity">
        SELECT *
        FROM USER_ENTITY AS u
        WHERE EXISTS (SELECT * FROM FEDERATED_IDENTITY AS link WHERE link.USER_ID = u.ID AND link.REALM_ID = #{realmId} AND link.IDENTITY_PROVIDER = #{identityProvider} AND link.FEDERATED_USER_ID = #{userId})
    </select>
</mapper>
```

FILE: GetGroupAttributesByNameAndValueMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetGroupAttributesByNameAndValueMapper {
List<GroupAttributeEntity> getGroupAttributesByNameAndValue(@Param("name") String name, @Param("value") String value);
}
```

FILE: XML12.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetGroupAttributesByNameAndValueMapper">
    <select id="getGroupAttributesByNameAndValue" resultMap="org.keycloak.models.jpa.entities.GroupAttributeEntityMapper.GroupAttributeEntity">
        SELECT *
        FROM GROUP_ATTRIBUTE AS attr
        WHERE attr.NAME = #{name} AND attr.VALUE = #{value}
    </select>
</mapper>
```

FILE: GetGroupIdsByParentMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetGroupIdsByParentMapper {
List<Map<String, Object>> getGroupIdsByParent(@Param("realm") String realm, @Param("parent") String parent);
}
```

FILE: XML13.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetGroupIdsByParentMapper">
    <select id="getGroupIdsByParent" resultType="map">
        SELECT u.ID
        FROM KEYCLOAK_GROUP AS u
        WHERE u.REALM_ID = #{realm} AND u.TYPE = 0 AND u.PARENT_GROUP = #{parent}
        ORDER BY u.NAME ASC
    </select>
</mapper>
```

FILE: GetChildGroupIdsByParentIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetChildGroupIdsByParentIdsMapper {
List<Map<String, Object>> getChildGroupIdsByParentIds(@Param("realm") String realm, @Param("parentIds") Collection<String> parentIds);
}
```

FILE: XML14.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetChildGroupIdsByParentIdsMapper">
    <select id="getChildGroupIdsByParentIds" resultType="map">
        SELECT g.ID
        FROM KEYCLOAK_GROUP AS g
        WHERE g.REALM_ID = #{realm} AND g.TYPE = 0 AND g.PARENT_GROUP IN <foreach item="item" collection="parentIds" open="(" separator="," close=")">#{item}</foreach>
    </select>
</mapper>
```

FILE: GroupHasRoleMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GroupHasRoleMapper {
List<GroupRoleMappingEntity> groupHasRole(@Param("groupId") String groupId, @Param("roleId") String roleId);
}
```

FILE: XML15.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupHasRoleMapper">
    <select id="groupHasRole" resultMap="org.keycloak.models.jpa.entities.GroupRoleMappingEntityMapper.GroupRoleMappingEntity">
        SELECT *
        FROM GROUP_ROLE_MAPPING AS m
        WHERE m.GROUP_ID = #{groupId} AND m.ROLE_ID = #{roleId}
    </select>
</mapper>
```

FILE: GroupRoleMappingsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingsMapper {
List<GroupRoleMappingEntity> groupRoleMappings(@Param("groupId") String groupId);
}
```

FILE: XML16.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupRoleMappingsMapper">
    <select id="groupRoleMappings" resultMap="org.keycloak.models.jpa.entities.GroupRoleMappingEntityMapper.GroupRoleMappingEntity">
        SELECT *
        FROM GROUP_ROLE_MAPPING AS m
        WHERE m.GROUP_ID = #{groupId}
    </select>
</mapper>
```

FILE: GroupRoleMappingIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingIdsMapper {
List<Map<String, Object>> groupRoleMappingIds(@Param("groupId") String groupId);
}
```

FILE: XML17.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupRoleMappingIdsMapper">
    <select id="groupRoleMappingIds" resultType="map">
        SELECT m.ROLE_ID
        FROM GROUP_ROLE_MAPPING AS m
        WHERE m.GROUP_ID = #{groupId}
    </select>
</mapper>
```

FILE: GetClientRolesMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetClientRolesMapper {
List<RoleEntity> getClientRoles(@Param("client") String client);
}
```

FILE: XML18.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRolesMapper">
    <select id="getClientRoles" resultMap="org.keycloak.models.jpa.entities.RoleEntityMapper.RoleEntity">
        SELECT *
        FROM KEYCLOAK_ROLE AS role
        WHERE role.CLIENT = #{client}
        ORDER BY role.NAME ASC
    </select>
</mapper>
```

FILE: GetClientRoleIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetClientRoleIdsMapper {
List<Map<String, Object>> getClientRoleIds(@Param("client") String client);
}
```

FILE: XML19.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRoleIdsMapper">
    <select id="getClientRoleIds" resultType="map">
        SELECT role.ID
        FROM KEYCLOAK_ROLE AS role
        WHERE role.CLIENT = #{client}
    </select>
</mapper>
```

FILE: GetClientRoleByNameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetClientRoleByNameMapper {
List<RoleEntity> getClientRoleByName(@Param("name") String name, @Param("client") String client);
}
```

FILE: XML20.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRoleByNameMapper">
    <select id="getClientRoleByName" resultMap="org.keycloak.models.jpa.entities.RoleEntityMapper.RoleEntity">
        SELECT *
        FROM KEYCLOAK_ROLE AS role
        WHERE role.NAME = #{name} AND role.CLIENT = #{client}
    </select>
</mapper>
```

FILE: GetClientRoleIdByNameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetClientRoleIdByNameMapper {
List<Map<String, Object>> getClientRoleIdByName(@Param("name") String name, @Param("client") String client);
}
```

FILE: XML21.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRoleIdByNameMapper">
    <select id="getClientRoleIdByName" resultType="map">
        SELECT role.ID
        FROM KEYCLOAK_ROLE AS role
        WHERE role.NAME = #{name} AND role.CLIENT = #{client}
    </select>
</mapper>
```

FILE: SearchForClientRolesMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface SearchForClientRolesMapper {
List<RoleEntity> searchForClientRoles(@Param("client") String client, @Param("search") String search);
}
```

FILE: XML22.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.SearchForClientRolesMapper">
    <select id="searchForClientRoles" resultMap="org.keycloak.models.jpa.entities.RoleEntityMapper.RoleEntity">
        SELECT *
        FROM KEYCLOAK_ROLE AS role
        WHERE role.CLIENT = #{client} AND (LOWER(role.NAME) LIKE #{search} OR LOWER(role.DESCRIPTION) LIKE #{search})
        ORDER BY role.NAME ASC
    </select>
</mapper>
```

FILE: GetRealmRolesMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmRolesMapper {
List<RoleEntity> getRealmRoles(@Param("realm") String realm);
}
```

FILE: XML23.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRolesMapper">
    <select id="getRealmRoles" resultMap="org.keycloak.models.jpa.entities.RoleEntityMapper.RoleEntity">
        SELECT *
        FROM KEYCLOAK_ROLE AS role
        WHERE role.CLIENT_ROLE = 0 AND role.REALM_ID = #{realm}
        ORDER BY role.NAME ASC
    </select>
</mapper>
```

FILE: GetRealmRoleIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetRealmRoleIdsMapper {
List<Map<String, Object>> getRealmRoleIds(@Param("realm") String realm);
}
```

FILE: XML24.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRoleIdsMapper">
    <select id="getRealmRoleIds" resultType="map">
        SELECT role.ID
        FROM KEYCLOAK_ROLE AS role
        WHERE role.CLIENT_ROLE = 0 AND role.REALM_ID = #{realm}
    </select>
</mapper>
```

FILE: GetRealmRoleByNameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmRoleByNameMapper {
List<RoleEntity> getRealmRoleByName(@Param("name") String name, @Param("realm") String realm);
}
```

FILE: XML25.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRoleByNameMapper">
    <select id="getRealmRoleByName" resultMap="org.keycloak.models.jpa.entities.RoleEntityMapper.RoleEntity">
        SELECT *
        FROM KEYCLOAK_ROLE AS role
        WHERE role.CLIENT_ROLE = 0 AND role.NAME = #{name} AND role.REALM_ID = #{realm}
    </select>
</mapper>
```

FILE: GetRealmRoleIdByNameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetRealmRoleIdByNameMapper {
List<Map<String, Object>> getRealmRoleIdByName(@Param("name") String name, @Param("realm") String realm);
}
```

FILE: XML26.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRoleIdByNameMapper">
    <select id="getRealmRoleIdByName" resultType="map">
        SELECT role.ID
        FROM KEYCLOAK_ROLE AS role
        WHERE role.CLIENT_ROLE = 0 AND role.NAME = #{name} AND role.REALM_ID = #{realm}
    </select>
</mapper>
```

FILE: SearchForRealmRolesMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface SearchForRealmRolesMapper {
List<RoleEntity> searchForRealmRoles(@Param("realm") String realm, @Param("search") String search);
}
```

FILE: XML27.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.SearchForRealmRolesMapper">
    <select id="searchForRealmRoles" resultMap="org.keycloak.models.jpa.entities.RoleEntityMapper.RoleEntity">
        SELECT *
        FROM KEYCLOAK_ROLE AS role
        WHERE role.CLIENT_ROLE = 0 AND role.REALM_ID = #{realm} AND (LOWER(role.NAME) LIKE #{search} OR LOWER(role.DESCRIPTION) LIKE #{search})
        ORDER BY role.NAME ASC
    </select>
</mapper>
```

FILE: GetRoleIdsFromIdListMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetRoleIdsFromIdListMapper {
List<Map<String, Object>> getRoleIdsFromIdList(@Param("realm") String realm, @Param("ids") Collection<String> ids);
}
```

FILE: XML28.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRoleIdsFromIdListMapper">
    <select id="getRoleIdsFromIdList" resultType="map">
        SELECT role.ID
        FROM KEYCLOAK_ROLE AS role
        WHERE role.REALM_ID = #{realm} AND role.ID IN <foreach item="item" collection="ids" open="(" separator="," close=")">#{item}</foreach>
        ORDER BY role.NAME ASC
    </select>
</mapper>
```

FILE: GetRoleIdsByNameContainingFromIdListMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetRoleIdsByNameContainingFromIdListMapper {
List<Map<String, Object>> getRoleIdsByNameContainingFromIdList(@Param("realm") String realm, @Param("search") String search, @Param("ids") Collection<String> ids);
}
```

FILE: XML29.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRoleIdsByNameContainingFromIdListMapper">
    <select id="getRoleIdsByNameContainingFromIdList" resultType="map">
        SELECT role.ID
        FROM KEYCLOAK_ROLE AS role
        WHERE role.REALM_ID = #{realm} AND LOWER(role.NAME) LIKE LOWER('%' + #{search} + '%') AND role.ID IN <foreach item="item" collection="ids" open="(" separator="," close=")">#{item}</foreach>
        ORDER BY role.NAME ASC
    </select>
</mapper>
```

FILE: GetChildRolesMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetChildRolesMapper {
List<RoleEntity> getChildRoles(@Param("parentRoleId") String parentRoleId);
}
```

FILE: XML30.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetChildRolesMapper">
    <select id="getChildRoles" resultMap="org.keycloak.models.jpa.entities.RoleEntityMapper.RoleEntity">
        SELECT DISTINCT r.*
        FROM KEYCLOAK_ROLE AS r
        INNER JOIN COMPOSITE_ROLE c ON r.ID = c.CHILD_ROLE
        WHERE c.COMPOSITE = #{parentRoleId}
    </select>
</mapper>
```

FILE: GetChildRolesFromParentIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetChildRolesFromParentIdsMapper {
List<RoleEntity> getChildRolesFromParentIds(@Param("parentRoleIds") Collection<String> parentRoleIds);
}
```

FILE: XML31.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetChildRolesFromParentIdsMapper">
    <select id="getChildRolesFromParentIds" resultMap="org.keycloak.models.jpa.entities.RoleEntityMapper.RoleEntity">
        SELECT DISTINCT r.*
        FROM KEYCLOAK_ROLE AS r
        INNER JOIN COMPOSITE_ROLE c ON r.ID = c.CHILD_ROLE
        WHERE c.COMPOSITE IN <foreach item="item" collection="parentRoleIds" open="(" separator="," close=")">#{item}</foreach>
    </select>
</mapper>
```

FILE: UserConsentByUserAndClientMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserConsentByUserAndClientMapper {
List<UserConsentEntity> userConsentByUserAndClient(@Param("userId") String userId, @Param("clientId") String clientId);
}
```

FILE: XML32.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentByUserAndClientMapper">
    <select id="userConsentByUserAndClient" resultMap="org.keycloak.models.jpa.entities.UserConsentEntityMapper.UserConsentEntity">
        SELECT *
        FROM USER_CONSENT AS consent
        WHERE consent.USER_ID = #{userId} AND consent.CLIENT_ID = #{clientId}
    </select>
</mapper>
```

FILE: UserConsentByUserAndExternalClientMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserConsentByUserAndExternalClientMapper {
List<UserConsentEntity> userConsentByUserAndExternalClient(@Param("userId") String userId, @Param("clientStorageProvider") String clientStorageProvider, @Param("externalClientId") String externalClientId);
}
```

FILE: XML33.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentByUserAndExternalClientMapper">
    <select id="userConsentByUserAndExternalClient" resultMap="org.keycloak.models.jpa.entities.UserConsentEntityMapper.UserConsentEntity">
        SELECT *
        FROM USER_CONSENT AS consent
        WHERE consent.USER_ID = #{userId} AND consent.CLIENT_STORAGE_PROVIDER = #{clientStorageProvider} AND consent.EXTERNAL_CLIENT_ID = #{externalClientId}
    </select>
</mapper>
```

FILE: UserConsentsByUserMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserConsentsByUserMapper {
List<UserConsentEntity> userConsentsByUser(@Param("userId") String userId);
}
```

FILE: XML34.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentsByUserMapper">
    <select id="userConsentsByUser" resultMap="org.keycloak.models.jpa.entities.UserConsentEntityMapper.UserConsentEntity">
        SELECT *
        FROM USER_CONSENT AS consent
        WHERE consent.USER_ID = #{userId}
    </select>
</mapper>
```

FILE: GetRealmUserByUsernameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByUsernameMapper {
List<UserEntity> getRealmUserByUsername(@Param("username") String username, @Param("realmId") String realmId);
}
```

FILE: XML35.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByUsernameMapper">
    <select id="getRealmUserByUsername" resultMap="org.keycloak.models.jpa.entities.UserEntityMapper.UserEntity">
        SELECT *
        FROM USER_ENTITY AS u
        WHERE u.USERNAME = #{username} AND u.REALM_ID = #{realmId}
    </select>
</mapper>
```

FILE: GetRealmUserByEmailMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByEmailMapper {
List<UserEntity> getRealmUserByEmail(@Param("email") String email, @Param("realmId") String realmId);
}
```

FILE: XML36.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByEmailMapper">
    <select id="getRealmUserByEmail" resultMap="org.keycloak.models.jpa.entities.UserEntityMapper.UserEntity">
        SELECT *
        FROM USER_ENTITY AS u
        WHERE u.EMAIL = #{email} AND u.REALM_ID = #{realmId}
    </select>
</mapper>
```

FILE: GetRealmUserByLastNameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByLastNameMapper {
List<UserEntity> getRealmUserByLastName(@Param("lastName") String lastName, @Param("realmId") String realmId);
}
```

FILE: XML37.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByLastNameMapper">
    <select id="getRealmUserByLastName" resultMap="org.keycloak.models.jpa.entities.UserEntityMapper.UserEntity">
        SELECT *
        FROM USER_ENTITY AS u
        WHERE u.LAST_NAME = #{lastName} AND u.REALM_ID = #{realmId}
    </select>
</mapper>
```

FILE: GetRealmUserByFirstLastNameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByFirstLastNameMapper {
List<UserEntity> getRealmUserByFirstLastName(@Param("first") String first, @Param("last") String last, @Param("realmId") String realmId);
}
```

FILE: XML38.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByFirstLastNameMapper">
    <select id="getRealmUserByFirstLastName" resultMap="org.keycloak.models.jpa.entities.UserEntityMapper.UserEntity">
        SELECT *
        FROM USER_ENTITY AS u
        WHERE u.FIRST_NAME = #{first} AND u.LAST_NAME = #{last} AND u.REALM_ID = #{realmId}
    </select>
</mapper>
```

FILE: GetRealmUserByServiceAccountMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByServiceAccountMapper {
List<UserEntity> getRealmUserByServiceAccount(@Param("clientInternalId") String clientInternalId, @Param("realmId") String realmId);
}
```

FILE: XML39.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByServiceAccountMapper">
    <select id="getRealmUserByServiceAccount" resultMap="org.keycloak.models.jpa.entities.UserEntityMapper.UserEntity">
        SELECT *
        FROM USER_ENTITY AS u
        WHERE u.SERVICE_ACCOUNT_CLIENT_LINK = #{clientInternalId} AND u.REALM_ID = #{realmId}
    </select>
</mapper>
```

FILE: GetRealmUsersByAttributeNameAndValueMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUsersByAttributeNameAndValueMapper {
List<UserEntity> getRealmUsersByAttributeNameAndValue(@Param("realmId") String realmId, @Param("name") String name, @Param("value") String value);
}
```

FILE: XML40.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUsersByAttributeNameAndValueMapper">
    <select id="getRealmUsersByAttributeNameAndValue" resultMap="org.keycloak.models.jpa.entities.UserEntityMapper.UserEntity">
        SELECT DISTINCT u.*
        FROM USER_ENTITY AS u
        INNER JOIN USER_ATTRIBUTE attr ON attr.USER_ID = u.ID
        WHERE u.REALM_ID = #{realmId} AND attr.NAME = #{name} AND attr.VALUE = #{value}
    </select>
</mapper>
```

FILE: GetRealmUsersByAttributeNameAndLongValueMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetRealmUsersByAttributeNameAndLongValueMapper {
List<UserEntity> getRealmUsersByAttributeNameAndLongValue(@Param("realmId") String realmId, @Param("name") String name, @Param("longValueHash") byte[] longValueHash);
}
```

FILE: XML41.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUsersByAttributeNameAndLongValueMapper">
    <select id="getRealmUsersByAttributeNameAndLongValue" resultMap="org.keycloak.models.jpa.entities.UserEntityMapper.UserEntity">
        SELECT DISTINCT u.*
        FROM USER_ENTITY AS u
        INNER JOIN USER_ATTRIBUTE attr ON attr.USER_ID = u.ID
        WHERE u.REALM_ID = #{realmId} AND attr.NAME = #{name} AND attr.LONG_VALUE_HASH = #{longValueHash}
    </select>
</mapper>
```

FILE: UserMemberOfMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserMemberOfMapper {
List<UserGroupMembershipEntity> userMemberOf(@Param("userId") String userId, @Param("groupId") String groupId);
}
```

FILE: XML42.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserMemberOfMapper">
    <select id="userMemberOf" resultMap="org.keycloak.models.jpa.entities.UserGroupMembershipEntityMapper.UserGroupMembershipEntity">
        SELECT *
        FROM USER_GROUP_MEMBERSHIP AS m
        WHERE m.USER_ID = #{userId} AND m.GROUP_ID = #{groupId}
    </select>
</mapper>
```

FILE: UserGroupMembershipMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserGroupMembershipMapper {
List<UserGroupMembershipEntity> userGroupMembership(@Param("userId") String userId);
}
```

FILE: XML43.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserGroupMembershipMapper">
    <select id="userGroupMembership" resultMap="org.keycloak.models.jpa.entities.UserGroupMembershipEntityMapper.UserGroupMembershipEntity">
        SELECT *
        FROM USER_GROUP_MEMBERSHIP AS m
        WHERE m.USER_ID = #{userId}
    </select>
</mapper>
```

FILE: UserCountInGroupsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface UserCountInGroupsMapper {
List<Map<String, Object>> userCountInGroups(@Param("realmId") String realmId, @Param("groupIds") Collection<String> groupIds);
}
```

FILE: XML44.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserCountInGroupsMapper">
    <select id="userCountInGroups" resultType="map">
        SELECT COUNT(m.USER_ID)
        FROM USER_GROUP_MEMBERSHIP AS m
        INNER JOIN USER_ENTITY m_user ON m.USER_ID = m_user.ID
        WHERE m_user.REALM_ID = #{realmId} AND m.GROUP_ID IN <foreach item="item" collection="groupIds" open="(" separator="," close=")">#{item}</foreach>
    </select>
</mapper>
```

FILE: UserHasRoleMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserHasRoleMapper {
List<UserRoleMappingEntity> userHasRole(@Param("userId") String userId, @Param("roleId") String roleId);
}
```

FILE: XML45.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserHasRoleMapper">
    <select id="userHasRole" resultMap="org.keycloak.models.jpa.entities.UserRoleMappingEntityMapper.UserRoleMappingEntity">
        SELECT *
        FROM USER_ROLE_MAPPING AS m
        WHERE m.USER_ID = #{userId} AND m.ROLE_ID = #{roleId}
    </select>
</mapper>
```

FILE: UserRoleMappingsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingsMapper {
List<UserRoleMappingEntity> userRoleMappings(@Param("userId") String userId);
}
```

FILE: XML46.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserRoleMappingsMapper">
    <select id="userRoleMappings" resultMap="org.keycloak.models.jpa.entities.UserRoleMappingEntityMapper.UserRoleMappingEntity">
        SELECT *
        FROM USER_ROLE_MAPPING AS m
        WHERE m.USER_ID = #{userId}
    </select>
</mapper>
```

FILE: UserRoleMappingIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingIdsMapper {
List<Map<String, Object>> userRoleMappingIds(@Param("userId") String userId);
}
```

FILE: XML47.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserRoleMappingIdsMapper">
    <select id="userRoleMappingIds" resultType="map">
        SELECT m.ROLE_ID
        FROM USER_ROLE_MAPPING AS m
        WHERE m.USER_ID = #{userId}
    </select>
</mapper>
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Loss (ClientAttributeEntity.client, unit ClientAttributeEntity.java, artifact JavaEntity): @Id on the relation 'client' (derived identity) is read as its join column(s) 'CLIENT_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (ClientEntity.attributes, unit ClientEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (ClientEntity.protocolMappers, unit ClientEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (ClientEntity.webOrigins, unit ClientEntity.java, artifact JavaEntity): The property is mapped by @ElementCollection, which the intermediate representation does not carry (excluded area 2); it is left out of the entity with everything stated about it (decision 177).",
    "Loss (ClientEntity.redirectUris, unit ClientEntity.java, artifact JavaEntity): The property is mapped by @ElementCollection, which the intermediate representation does not carry (excluded area 2); it is left out of the entity with everything stated about it (decision 177).",
    "Loss (ClientEntity.scopeMappingIds, unit ClientEntity.java, artifact JavaEntity): The property is mapped by @ElementCollection, which the intermediate representation does not carry (excluded area 2); it is left out of the entity with everything stated about it (decision 177).",
    "Loss (ClientEntity.id, unit ClientEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientEntity.attributes, unit ClientEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientEntity.attributes, unit ClientEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientEntity.protocolMappers, unit ClientEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientEntity.protocolMappers, unit ClientEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientScopeAttributeEntity.clientScope, unit ClientScopeAttributeEntity.java, artifact JavaEntity): @Id on the relation 'clientScope' (derived identity) is read as its join column(s) 'SCOPE_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (ClientScopeEntity.protocolMappers, unit ClientScopeEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (ClientScopeEntity.attributes, unit ClientScopeEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (ClientScopeEntity.scopeMappingIds, unit ClientScopeEntity.java, artifact JavaEntity): The initializer 'new HashSet<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (ClientScopeEntity.scopeMappingIds, unit ClientScopeEntity.java, artifact JavaEntity): The property is mapped by @ElementCollection, which the intermediate representation does not carry (excluded area 2); it is left out of the entity with everything stated about it (decision 177).",
    "Loss (ClientScopeEntity.id, unit ClientScopeEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientScopeEntity.protocolMappers, unit ClientScopeEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientScopeEntity.protocolMappers, unit ClientScopeEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientScopeEntity.attributes, unit ClientScopeEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientScopeEntity.attributes, unit ClientScopeEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientScopeRoleMappingEntity.clientScope, unit ClientScopeRoleMappingEntity.java, artifact JavaEntity): @Id on the relation 'clientScope' (derived identity) is read as its join column(s) 'SCOPE_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (ClientScopeRoleMappingEntity.role, unit ClientScopeRoleMappingEntity.java, artifact JavaEntity): @Id on the relation 'role' (derived identity) is read as its join column(s) 'ROLE_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (CompositeRoleEntity.parentRole, unit CompositeRoleEntity.java, artifact JavaEntity): @Id on the relation 'parentRole' (derived identity) is read as its join column(s) 'COMPOSITE' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (CompositeRoleEntity.childRole, unit CompositeRoleEntity.java, artifact JavaEntity): @Id on the relation 'childRole' (derived identity) is read as its join column(s) 'CHILD_ROLE' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (CredentialEntity.id, unit CredentialEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (CredentialEntity.salt, unit CredentialEntity.java, artifact JavaEntity): The annotation @Deprecated has no counterpart in the intermediate representation and was dropped.",
    "Loss (FederatedIdentityEntity.user, unit FederatedIdentityEntity.java, artifact JavaEntity): @Id on the relation 'user' (derived identity) is read as its join column(s) 'USER_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (GroupAttributeEntity.id, unit GroupAttributeEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (GroupEntity.attributes, unit GroupEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (GroupEntity.id, unit GroupEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (GroupEntity.attributes, unit GroupEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (GroupEntity.attributes, unit GroupEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (GroupRoleMappingEntity.group, unit GroupRoleMappingEntity.java, artifact JavaEntity): @Id on the relation 'group' (derived identity) is read as its join column(s) 'GROUP_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (ProtocolMapperEntity.id, unit ProtocolMapperEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (RoleAttributeEntity.id, unit RoleAttributeEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (RoleEntity.attributes, unit RoleEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (RoleEntity.id, unit RoleEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (RoleEntity.attributes, unit RoleEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (RoleEntity.attributes, unit RoleEntity.java, artifact JavaEntity): The annotation @Fetch has no counterpart in the intermediate representation and was dropped.",
    "Loss (RoleEntity.attributes, unit RoleEntity.java, artifact JavaEntity): The annotation @BatchSize has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserAttributeEntity.id, unit UserAttributeEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserConsentClientScopeEntity.userConsent, unit UserConsentClientScopeEntity.java, artifact JavaEntity): @Id on the relation 'userConsent' (derived identity) is read as its join column(s) 'USER_CONSENT_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (UserConsentEntity.grantedClientScopes, unit UserConsentEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserConsentEntity.id, unit UserConsentEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserConsentEntity.grantedClientScopes, unit UserConsentEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserConsentEntity.grantedClientScopes, unit UserConsentEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.emailConstraint, unit UserEntity.java, artifact JavaEntity): The initializer 'KeycloakModelUtils.generateId()' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserEntity.attributes, unit UserEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserEntity.requiredActions, unit UserEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserEntity.credentials, unit UserEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserEntity.federatedIdentities, unit UserEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserEntity.id, unit UserEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.attributes, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.attributes, unit UserEntity.java, artifact JavaEntity): The annotation @Fetch has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.attributes, unit UserEntity.java, artifact JavaEntity): The annotation @BatchSize has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.requiredActions, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.requiredActions, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.requiredActions, unit UserEntity.java, artifact JavaEntity): The annotation @Fetch has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.requiredActions, unit UserEntity.java, artifact JavaEntity): The annotation @BatchSize has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.credentials, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.credentials, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.credentials, unit UserEntity.java, artifact JavaEntity): The annotation @Fetch has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.credentials, unit UserEntity.java, artifact JavaEntity): The annotation @BatchSize has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.federatedIdentities, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.federatedIdentities, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.federatedIdentities, unit UserEntity.java, artifact JavaEntity): The annotation @Fetch has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.federatedIdentities, unit UserEntity.java, artifact JavaEntity): The annotation @BatchSize has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserGroupMembershipEntity.user, unit UserGroupMembershipEntity.java, artifact JavaEntity): @Id on the relation 'user' (derived identity) is read as its join column(s) 'USER_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (UserRequiredActionEntity.user, unit UserRequiredActionEntity.java, artifact JavaEntity): @Id on the relation 'user' (derived identity) is read as its join column(s) 'USER_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (UserRoleMappingEntity.user, unit UserRoleMappingEntity.java, artifact JavaEntity): @Id on the relation 'user' (derived identity) is read as its join column(s) 'USER_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Supplied (ClientAttributeEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_ATTRIBUTES'.",
    "Supplied (ClientAttributeEntity.value): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_ATTRIBUTES'.",
    "Supplied (ClientAttributeEntity.CLIENT_ID): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_ATTRIBUTES'.",
    "Supplied (ClientAttributeEntity.name): Assigned generation supplied by the database catalog: 'NAME' of '{{schema}}.CLIENT_ATTRIBUTES' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ClientEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.description): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.clientId): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.enabled): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.alwaysDisplayInConsole): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.secret): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.registrationToken): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.clientAuthenticatorType): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.notBefore): Database type Integer supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.publicClient): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.protocol): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.frontchannelLogout): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.fullScopeAllowed): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.realmId): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.createdTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.lastModifiedTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.surrogateAuthRequired): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.rootUrl): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.baseUrl): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.managementUrl): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.bearerOnly): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.consentRequired): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.standardFlowEnabled): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.implicitFlowEnabled): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.directAccessGrantsEnabled): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.serviceAccountsEnabled): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.nodeReRegistrationTimeout): Database type Integer supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.CLIENT' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ClientScopeAttributeEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ATTRIBUTES'.",
    "Supplied (ClientScopeAttributeEntity.value): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ATTRIBUTES'.",
    "Supplied (ClientScopeAttributeEntity.SCOPE_ID): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ATTRIBUTES'.",
    "Supplied (ClientScopeAttributeEntity.name): Assigned generation supplied by the database catalog: 'NAME' of '{{schema}}.CLIENT_SCOPE_ATTRIBUTES' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ClientScopeClientMappingEntity.clientScopeId): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_CLIENT'.",
    "Supplied (ClientScopeClientMappingEntity.clientId): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_CLIENT'.",
    "Supplied (ClientScopeClientMappingEntity.defaultScope): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_CLIENT'.",
    "Conflict (ClientScopeClientMappingEntity): The source states the primary key (SCOPE_ID, CLIENT_ID), the catalog states (CLIENT_ID, SCOPE_ID) for '{{schema}}.CLIENT_SCOPE_CLIENT'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (ClientScopeEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.description): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.realmId): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.protocol): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.CLIENT_SCOPE' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ClientScopeRoleMappingEntity.SCOPE_ID): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ROLE_MAPPING'.",
    "Supplied (ClientScopeRoleMappingEntity.ROLE_ID): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ROLE_MAPPING'.",
    "Supplied (CompositeRoleEntity.COMPOSITE): Database type VarChar supplied by the database catalog from '{{schema}}.COMPOSITE_ROLE'.",
    "Supplied (CompositeRoleEntity.CHILD_ROLE): Database type VarChar supplied by the database catalog from '{{schema}}.COMPOSITE_ROLE'.",
    "Supplied (CredentialEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.type): Database type VarChar supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.userLabel): Database type VarChar supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.createdDate): Database type BigInt supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.secretData): Database type VarChar supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.credentialData): Database type VarChar supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.priority): Database type Integer supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.salt): Database type VarBinary supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.version): Database type Integer supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.CREDENTIAL' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (FederatedIdentityEntity.realmId): Database type VarChar supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.identityProvider): Database type VarChar supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.userId): Database type VarChar supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.userName): Database type VarChar supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.token): Database type VarChar supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.USER_ID): Database type VarChar supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Conflict (FederatedIdentityEntity): The source states the primary key (USER_ID, IDENTITY_PROVIDER), the catalog states (IDENTITY_PROVIDER, USER_ID) for '{{schema}}.FEDERATED_IDENTITY'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (GroupAttributeEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.GROUP_ATTRIBUTE'.",
    "Supplied (GroupAttributeEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.GROUP_ATTRIBUTE'.",
    "Supplied (GroupAttributeEntity.value): Database type VarChar supplied by the database catalog from '{{schema}}.GROUP_ATTRIBUTE'.",
    "Incompleteness (GroupAttributeEntity.id): The key column 'ID' of '{{schema}}.GROUP_ATTRIBUTE' is filled by a default constraint; the catalog cannot name the mechanism, so the generation strategy stays unspecified (decision 064).",
    "Supplied (GroupEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.description): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.parentId): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.realm): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.type): Database type Integer supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.createdTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.lastModifiedTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.organizationId): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.KEYCLOAK_GROUP' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (GroupRoleMappingEntity.roleId): Database type VarChar supplied by the database catalog from '{{schema}}.GROUP_ROLE_MAPPING'.",
    "Supplied (GroupRoleMappingEntity.GROUP_ID): Database type VarChar supplied by the database catalog from '{{schema}}.GROUP_ROLE_MAPPING'.",
    "Conflict (GroupRoleMappingEntity): The source states the primary key (GROUP_ID, ROLE_ID), the catalog states (ROLE_ID, GROUP_ID) for '{{schema}}.GROUP_ROLE_MAPPING'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (ProtocolMapperEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.PROTOCOL_MAPPER'.",
    "Supplied (ProtocolMapperEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.PROTOCOL_MAPPER'.",
    "Supplied (ProtocolMapperEntity.protocol): Database type VarChar supplied by the database catalog from '{{schema}}.PROTOCOL_MAPPER'.",
    "Supplied (ProtocolMapperEntity.protocolMapper): Database type VarChar supplied by the database catalog from '{{schema}}.PROTOCOL_MAPPER'.",
    "Supplied (ProtocolMapperEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.PROTOCOL_MAPPER' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (RoleAttributeEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.ROLE_ATTRIBUTE'.",
    "Supplied (RoleAttributeEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.ROLE_ATTRIBUTE'.",
    "Supplied (RoleAttributeEntity.value): Database type VarChar supplied by the database catalog from '{{schema}}.ROLE_ATTRIBUTE'.",
    "Supplied (RoleAttributeEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.ROLE_ATTRIBUTE' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (RoleEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.description): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.realmId): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.clientRole): Database type Boolean supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.clientId): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.clientRealmConstraint): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.KEYCLOAK_ROLE' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (UserAttributeEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.value): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.longValueHash): Database type Binary supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.longValueHashLowerCase): Database type Binary supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.longValue): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Incompleteness (UserAttributeEntity.id): The key column 'ID' of '{{schema}}.USER_ATTRIBUTE' is filled by a default constraint; the catalog cannot name the mechanism, so the generation strategy stays unspecified (decision 064).",
    "Supplied (UserConsentClientScopeEntity.scopeId): Database type VarChar supplied by the database catalog from '{{schema}}.USER_CONSENT_CLIENT_SCOPE'.",
    "Supplied (UserConsentClientScopeEntity.parameter): Database type VarChar supplied by the database catalog from '{{schema}}.USER_CONSENT_CLIENT_SCOPE'.",
    "Supplied (UserConsentClientScopeEntity.USER_CONSENT_ID): Database type VarChar supplied by the database catalog from '{{schema}}.USER_CONSENT_CLIENT_SCOPE'.",
    "Supplied (UserConsentClientScopeEntity.scopeId): Assigned generation supplied by the database catalog: 'SCOPE_ID' of '{{schema}}.USER_CONSENT_CLIENT_SCOPE' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Incompleteness (UserConsentClientScopeEntity.parameter): The key column 'PARAMETER' of '{{schema}}.USER_CONSENT_CLIENT_SCOPE' is filled by a default constraint; the catalog cannot name the mechanism, so the generation strategy stays unspecified (decision 064).",
    "Supplied (UserConsentEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.clientId): Database type VarChar supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.clientStorageProvider): Database type VarChar supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.externalClientId): Database type VarChar supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.createdDate): Database type BigInt supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.lastUpdatedDate): Database type BigInt supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.USER_CONSENT' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (UserEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.username): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.firstName): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.createdTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.lastModifiedTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.lastName): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.email): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.enabled): Database type Boolean supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.emailVerified): Database type Boolean supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.emailConstraint): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.realmId): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.federationLink): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.serviceAccountClientLink): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.notBefore): Database type Integer supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.USER_ENTITY' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (UserGroupMembershipEntity.groupId): Database type VarChar supplied by the database catalog from '{{schema}}.USER_GROUP_MEMBERSHIP'.",
    "Supplied (UserGroupMembershipEntity.membershipType): Database type VarChar supplied by the database catalog from '{{schema}}.USER_GROUP_MEMBERSHIP'.",
    "Supplied (UserGroupMembershipEntity.USER_ID): Database type VarChar supplied by the database catalog from '{{schema}}.USER_GROUP_MEMBERSHIP'.",
    "Conflict (UserGroupMembershipEntity): The source states the primary key (USER_ID, GROUP_ID), the catalog states (GROUP_ID, USER_ID) for '{{schema}}.USER_GROUP_MEMBERSHIP'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (UserRequiredActionEntity.action): Database type VarChar supplied by the database catalog from '{{schema}}.USER_REQUIRED_ACTION'.",
    "Supplied (UserRequiredActionEntity.USER_ID): Database type VarChar supplied by the database catalog from '{{schema}}.USER_REQUIRED_ACTION'.",
    "Conflict (UserRequiredActionEntity): The source states the primary key (USER_ID, REQUIRED_ACTION), the catalog states (REQUIRED_ACTION, USER_ID) for '{{schema}}.USER_REQUIRED_ACTION'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (UserRoleMappingEntity.roleId): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ROLE_MAPPING'.",
    "Supplied (UserRoleMappingEntity.USER_ID): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ROLE_MAPPING'.",
    "Conflict (UserRoleMappingEntity): The source states the primary key (USER_ID, ROLE_ID), the catalog states (ROLE_ID, USER_ID) for '{{schema}}.USER_ROLE_MAPPING'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Convention (ClientAttributeEntity.CLIENT_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (ClientScopeAttributeEntity.SCOPE_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (ClientScopeRoleMappingEntity.SCOPE_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (ClientScopeRoleMappingEntity.ROLE_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (CompositeRoleEntity.COMPOSITE): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (CompositeRoleEntity.CHILD_ROLE): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (FederatedIdentityEntity.USER_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (GroupRoleMappingEntity.GROUP_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (UserConsentClientScopeEntity.USER_CONSENT_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (UserGroupMembershipEntity.USER_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (UserRequiredActionEntity.USER_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (UserRoleMappingEntity.USER_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Loss (ClientAttributeEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientAttributeEntity.client): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientAttributeEntity.CLIENT_ID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientAttributeEntity.name): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientAttributeEntity.client): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.enabled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.alwaysDisplayInConsole): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.notBefore): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.publicClient): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.frontchannelLogout): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.fullScopeAllowed): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.surrogateAuthRequired): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.bearerOnly): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.consentRequired): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.standardFlowEnabled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.implicitFlowEnabled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.directAccessGrantsEnabled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.serviceAccountsEnabled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.nodeReRegistrationTimeout): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity): The source states UniqueConstraint and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientEntity.attributes, artifact XML): The relation to 'ClientAttributeEntity' has no place in a MyBatis mapper: the framework states a relation only inside the result shape of a statement, and the entity mapper carries none. The member stays on the class and the navigation is not mapped.",
    "Loss (ClientEntity.protocolMappers, artifact XML): The relation to 'ProtocolMapperEntity' has no place in a MyBatis mapper: the framework states a relation only inside the result shape of a statement, and the entity mapper carries none. The member stays on the class and the navigation is not mapped.",
    "Loss (ClientScopeAttributeEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeAttributeEntity.value): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeAttributeEntity.clientScope): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeAttributeEntity.SCOPE_ID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeAttributeEntity.name): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeAttributeEntity.clientScope): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeClientMappingEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeClientMappingEntity.defaultScope): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeEntity.id): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeEntity.id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeEntity): The source states UniqueConstraint and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeEntity.protocolMappers, artifact XML): The relation to 'ProtocolMapperEntity' has no place in a MyBatis mapper: the framework states a relation only inside the result shape of a statement, and the entity mapper carries none. The member stays on the class and the navigation is not mapped.",
    "Loss (ClientScopeEntity.attributes, artifact XML): The relation to 'ClientScopeAttributeEntity' has no place in a MyBatis mapper: the framework states a relation only inside the result shape of a statement, and the entity mapper carries none. The member stays on the class and the navigation is not mapped.",
    "Loss (ClientScopeRoleMappingEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeRoleMappingEntity.clientScope): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeRoleMappingEntity.role): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeRoleMappingEntity.SCOPE_ID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeRoleMappingEntity.ROLE_ID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeRoleMappingEntity.clientScope): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ClientScopeRoleMappingEntity.role): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CompositeRoleEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CompositeRoleEntity.parentRole): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CompositeRoleEntity.childRole): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CompositeRoleEntity.COMPOSITE): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CompositeRoleEntity.CHILD_ROLE): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CompositeRoleEntity.parentRole): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CompositeRoleEntity.childRole): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CredentialEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CredentialEntity.id): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CredentialEntity.priority): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CredentialEntity.version): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CredentialEntity.id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CredentialEntity.user): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CredentialEntity.version): The source states VersionColumn and the target has no way to record it; the fact is dropped from the output.",
    "Loss (FederatedIdentityEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (FederatedIdentityEntity.user): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (FederatedIdentityEntity.USER_ID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (FederatedIdentityEntity.user): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupAttributeEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupAttributeEntity.id): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupAttributeEntity.group): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupEntity.id): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupEntity.type): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupEntity.id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupEntity): The source states UniqueConstraint and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupEntity.attributes, artifact XML): The relation to 'GroupAttributeEntity' has no place in a MyBatis mapper: the framework states a relation only inside the result shape of a statement, and the entity mapper carries none. The member stays on the class and the navigation is not mapped.",
    "Loss (GroupRoleMappingEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupRoleMappingEntity.group): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupRoleMappingEntity.GROUP_ID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (GroupRoleMappingEntity.group): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ProtocolMapperEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ProtocolMapperEntity.id): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ProtocolMapperEntity.id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ProtocolMapperEntity.client): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ProtocolMapperEntity.clientScope): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleAttributeEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleAttributeEntity.id): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleAttributeEntity.id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleAttributeEntity.role): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleEntity.id): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleEntity.clientRealmConstraint): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleEntity.clientRole): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleEntity.id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleEntity): The source states UniqueConstraint and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RoleEntity.attributes, artifact XML): The relation to 'RoleAttributeEntity' has no place in a MyBatis mapper: the framework states a relation only inside the result shape of a statement, and the entity mapper carries none. The member stays on the class and the navigation is not mapped.",
    "Loss (UserAttributeEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserAttributeEntity.id): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserAttributeEntity.user): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentClientScopeEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentClientScopeEntity.userConsent): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentClientScopeEntity.USER_CONSENT_ID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentClientScopeEntity.scopeId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentClientScopeEntity.userConsent): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentEntity.id): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentEntity.id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentEntity.user): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentEntity): The source states UniqueConstraint and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserConsentEntity.grantedClientScopes, artifact XML): The relation to 'UserConsentClientScopeEntity' has no place in a MyBatis mapper: the framework states a relation only inside the result shape of a statement, and the entity mapper carries none. The member stays on the class and the navigation is not mapped.",
    "Loss (UserEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.id): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.enabled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.emailVerified): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.notBefore): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity): The source states UniqueConstraint and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity): The source states UniqueConstraint and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserEntity.attributes, artifact XML): The relation to 'UserAttributeEntity' has no place in a MyBatis mapper: the framework states a relation only inside the result shape of a statement, and the entity mapper carries none. The member stays on the class and the navigation is not mapped.",
    "Loss (UserEntity.requiredActions, artifact XML): The relation to 'UserRequiredActionEntity' has no place in a MyBatis mapper: the framework states a relation only inside the result shape of a statement, and the entity mapper carries none. The member stays on the class and the navigation is not mapped.",
    "Loss (UserEntity.credentials, artifact XML): The relation to 'CredentialEntity' has no place in a MyBatis mapper: the framework states a relation only inside the result shape of a statement, and the entity mapper carries none. The member stays on the class and the navigation is not mapped.",
    "Loss (UserEntity.federatedIdentities, artifact XML): The relation to 'FederatedIdentityEntity' has no place in a MyBatis mapper: the framework states a relation only inside the result shape of a statement, and the entity mapper carries none. The member stays on the class and the navigation is not mapped.",
    "Loss (UserGroupMembershipEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserGroupMembershipEntity.user): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserGroupMembershipEntity.USER_ID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserGroupMembershipEntity.user): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserRequiredActionEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserRequiredActionEntity.user): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserRequiredActionEntity.USER_ID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserRequiredActionEntity.user): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserRoleMappingEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserRoleMappingEntity.user): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserRoleMappingEntity.USER_ID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserRoleMappingEntity.user): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Convention (query getChildRoles, unit RoleEntity.java, artifact JpqlQuery): The query selects the entity 'r' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows.",
    "Convention (query getRealmUsersByAttributeNameAndValue, unit UserEntity.java, artifact JpqlQuery): The query selects the entity 'u' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows.",
    "Convention (query getRealmUsersByAttributeNameAndLongValue, unit UserEntity.java, artifact JpqlQuery): The query selects the entity 'u' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows."
  ]
}
```
