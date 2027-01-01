FILE: ClientAttributeEntity.java | JavaEntity
```java
package Shop;

public class ClientAttributeEntity {
    private String client;
    private String name;
    private String value;

    public String getClient() { return client; }
    public void setClient(String client) { this.client = client; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }
}
```

FILE: ClientEntity.java | JavaEntity
```java
package Shop;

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

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getClientId() { return clientId; }
    public void setClientId(String clientId) { this.clientId = clientId; }
    public boolean isEnabled() { return enabled; }
    public void setEnabled(boolean enabled) { this.enabled = enabled; }
    public boolean isAlwaysDisplayInConsole() { return alwaysDisplayInConsole; }
    public void setAlwaysDisplayInConsole(boolean alwaysDisplayInConsole) { this.alwaysDisplayInConsole = alwaysDisplayInConsole; }
    public String getSecret() { return secret; }
    public void setSecret(String secret) { this.secret = secret; }
    public String getRegistrationToken() { return registrationToken; }
    public void setRegistrationToken(String registrationToken) { this.registrationToken = registrationToken; }
    public String getClientAuthenticatorType() { return clientAuthenticatorType; }
    public void setClientAuthenticatorType(String clientAuthenticatorType) { this.clientAuthenticatorType = clientAuthenticatorType; }
    public int getNotBefore() { return notBefore; }
    public void setNotBefore(int notBefore) { this.notBefore = notBefore; }
    public boolean isPublicClient() { return publicClient; }
    public void setPublicClient(boolean publicClient) { this.publicClient = publicClient; }
    public String getProtocol() { return protocol; }
    public void setProtocol(String protocol) { this.protocol = protocol; }
    public boolean isFrontchannelLogout() { return frontchannelLogout; }
    public void setFrontchannelLogout(boolean frontchannelLogout) { this.frontchannelLogout = frontchannelLogout; }
    public boolean isFullScopeAllowed() { return fullScopeAllowed; }
    public void setFullScopeAllowed(boolean fullScopeAllowed) { this.fullScopeAllowed = fullScopeAllowed; }
    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }
    public Long getCreatedTimestamp() { return createdTimestamp; }
    public void setCreatedTimestamp(Long createdTimestamp) { this.createdTimestamp = createdTimestamp; }
    public Long getLastModifiedTimestamp() { return lastModifiedTimestamp; }
    public void setLastModifiedTimestamp(Long lastModifiedTimestamp) { this.lastModifiedTimestamp = lastModifiedTimestamp; }
    public boolean isSurrogateAuthRequired() { return surrogateAuthRequired; }
    public void setSurrogateAuthRequired(boolean surrogateAuthRequired) { this.surrogateAuthRequired = surrogateAuthRequired; }
    public String getRootUrl() { return rootUrl; }
    public void setRootUrl(String rootUrl) { this.rootUrl = rootUrl; }
    public String getBaseUrl() { return baseUrl; }
    public void setBaseUrl(String baseUrl) { this.baseUrl = baseUrl; }
    public String getManagementUrl() { return managementUrl; }
    public void setManagementUrl(String managementUrl) { this.managementUrl = managementUrl; }
    public boolean isBearerOnly() { return bearerOnly; }
    public void setBearerOnly(boolean bearerOnly) { this.bearerOnly = bearerOnly; }
    public boolean isConsentRequired() { return consentRequired; }
    public void setConsentRequired(boolean consentRequired) { this.consentRequired = consentRequired; }
    public boolean isStandardFlowEnabled() { return standardFlowEnabled; }
    public void setStandardFlowEnabled(boolean standardFlowEnabled) { this.standardFlowEnabled = standardFlowEnabled; }
    public boolean isImplicitFlowEnabled() { return implicitFlowEnabled; }
    public void setImplicitFlowEnabled(boolean implicitFlowEnabled) { this.implicitFlowEnabled = implicitFlowEnabled; }
    public boolean isDirectAccessGrantsEnabled() { return directAccessGrantsEnabled; }
    public void setDirectAccessGrantsEnabled(boolean directAccessGrantsEnabled) { this.directAccessGrantsEnabled = directAccessGrantsEnabled; }
    public boolean isServiceAccountsEnabled() { return serviceAccountsEnabled; }
    public void setServiceAccountsEnabled(boolean serviceAccountsEnabled) { this.serviceAccountsEnabled = serviceAccountsEnabled; }
    public int getNodeReRegistrationTimeout() { return nodeReRegistrationTimeout; }
    public void setNodeReRegistrationTimeout(int nodeReRegistrationTimeout) { this.nodeReRegistrationTimeout = nodeReRegistrationTimeout; }
}
```

FILE: ClientScopeAttributeEntity.java | JavaEntity
```java
package Shop;

public class ClientScopeAttributeEntity {
    private String clientScope;
    private String name;
    private String value;

    public String getClientScope() { return clientScope; }
    public void setClientScope(String clientScope) { this.clientScope = clientScope; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }
}
```

FILE: ClientScopeClientMappingEntity.java | JavaEntity
```java
package Shop;

public class ClientScopeClientMappingEntity {
    private String clientScopeId;
    private String clientId;
    private boolean defaultScope;

    public String getClientScopeId() { return clientScopeId; }
    public void setClientScopeId(String clientScopeId) { this.clientScopeId = clientScopeId; }
    public String getClientId() { return clientId; }
    public void setClientId(String clientId) { this.clientId = clientId; }
    public boolean isDefaultScope() { return defaultScope; }
    public void setDefaultScope(boolean defaultScope) { this.defaultScope = defaultScope; }
}
```

FILE: ClientScopeEntity.java | JavaEntity
```java
package Shop;

public class ClientScopeEntity {
    private String id;
    private String name;
    private String description;
    private String realmId;
    private String protocol;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }
    public String getProtocol() { return protocol; }
    public void setProtocol(String protocol) { this.protocol = protocol; }
}
```

FILE: ClientScopeRoleMappingEntity.java | JavaEntity
```java
package Shop;

public class ClientScopeRoleMappingEntity {
    private String clientScope;
    private String role;

    public String getClientScope() { return clientScope; }
    public void setClientScope(String clientScope) { this.clientScope = clientScope; }
    public String getRole() { return role; }
    public void setRole(String role) { this.role = role; }
}
```

FILE: CompositeRoleEntity.java | JavaEntity
```java
package Shop;

public class CompositeRoleEntity {
    private String parentRole;
    private String childRole;

    public String getParentRole() { return parentRole; }
    public void setParentRole(String parentRole) { this.parentRole = parentRole; }
    public String getChildRole() { return childRole; }
    public void setChildRole(String childRole) { this.childRole = childRole; }
}
```

FILE: CredentialEntity.java | JavaEntity
```java
package Shop;

public class CredentialEntity {
    private String id;
    private String type;
    private String userLabel;
    private Long createdDate;
    private String user;
    private String secretData;
    private String credentialData;
    private int priority;
    private byte[] salt;
    private int version;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getType() { return type; }
    public void setType(String type) { this.type = type; }
    public String getUserLabel() { return userLabel; }
    public void setUserLabel(String userLabel) { this.userLabel = userLabel; }
    public Long getCreatedDate() { return createdDate; }
    public void setCreatedDate(Long createdDate) { this.createdDate = createdDate; }
    public String getUser() { return user; }
    public void setUser(String user) { this.user = user; }
    public String getSecretData() { return secretData; }
    public void setSecretData(String secretData) { this.secretData = secretData; }
    public String getCredentialData() { return credentialData; }
    public void setCredentialData(String credentialData) { this.credentialData = credentialData; }
    public int getPriority() { return priority; }
    public void setPriority(int priority) { this.priority = priority; }
    public byte[] getSalt() { return salt; }
    public void setSalt(byte[] salt) { this.salt = salt; }
    public int getVersion() { return version; }
    public void setVersion(int version) { this.version = version; }
}
```

FILE: FederatedIdentityEntity.java | JavaEntity
```java
package Shop;

public class FederatedIdentityEntity {
    private String user;
    private String realmId;
    private String identityProvider;
    private String userId;
    private String userName;
    private String token;

    public String getUser() { return user; }
    public void setUser(String user) { this.user = user; }
    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }
    public String getIdentityProvider() { return identityProvider; }
    public void setIdentityProvider(String identityProvider) { this.identityProvider = identityProvider; }
    public String getUserId() { return userId; }
    public void setUserId(String userId) { this.userId = userId; }
    public String getUserName() { return userName; }
    public void setUserName(String userName) { this.userName = userName; }
    public String getToken() { return token; }
    public void setToken(String token) { this.token = token; }
}
```

FILE: GroupAttributeEntity.java | JavaEntity
```java
package Shop;

public class GroupAttributeEntity {
    private String id;
    private String group;
    private String name;
    private String value;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getGroup() { return group; }
    public void setGroup(String group) { this.group = group; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }
}
```

FILE: GroupEntity.java | JavaEntity
```java
package Shop;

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

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getParentId() { return parentId; }
    public void setParentId(String parentId) { this.parentId = parentId; }
    public String getRealm() { return realm; }
    public void setRealm(String realm) { this.realm = realm; }
    public int getType() { return type; }
    public void setType(int type) { this.type = type; }
    public Long getCreatedTimestamp() { return createdTimestamp; }
    public void setCreatedTimestamp(Long createdTimestamp) { this.createdTimestamp = createdTimestamp; }
    public Long getLastModifiedTimestamp() { return lastModifiedTimestamp; }
    public void setLastModifiedTimestamp(Long lastModifiedTimestamp) { this.lastModifiedTimestamp = lastModifiedTimestamp; }
    public String getOrganizationId() { return organizationId; }
    public void setOrganizationId(String organizationId) { this.organizationId = organizationId; }
}
```

FILE: GroupRoleMappingEntity.java | JavaEntity
```java
package Shop;

public class GroupRoleMappingEntity {
    private String group;
    private String roleId;

    public String getGroup() { return group; }
    public void setGroup(String group) { this.group = group; }
    public String getRoleId() { return roleId; }
    public void setRoleId(String roleId) { this.roleId = roleId; }
}
```

FILE: ProtocolMapperEntity.java | JavaEntity
```java
package Shop;

public class ProtocolMapperEntity {
    private String id;
    private String name;
    private String protocol;
    private String protocolMapper;
    private String client;
    private String clientScope;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getProtocol() { return protocol; }
    public void setProtocol(String protocol) { this.protocol = protocol; }
    public String getProtocolMapper() { return protocolMapper; }
    public void setProtocolMapper(String protocolMapper) { this.protocolMapper = protocolMapper; }
    public String getClient() { return client; }
    public void setClient(String client) { this.client = client; }
    public String getClientScope() { return clientScope; }
    public void setClientScope(String clientScope) { this.clientScope = clientScope; }
}
```

FILE: RoleAttributeEntity.java | JavaEntity
```java
package Shop;

public class RoleAttributeEntity {
    private String id;
    private String role;
    private String name;
    private String value;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getRole() { return role; }
    public void setRole(String role) { this.role = role; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }
}
```

FILE: RoleEntity.java | JavaEntity
```java
package Shop;

public class RoleEntity {
    private String id;
    private String name;
    private String description;
    private String realmId;
    private boolean clientRole;
    private String clientId;
    private String clientRealmConstraint;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }
    public boolean isClientRole() { return clientRole; }
    public void setClientRole(boolean clientRole) { this.clientRole = clientRole; }
    public String getClientId() { return clientId; }
    public void setClientId(String clientId) { this.clientId = clientId; }
    public String getClientRealmConstraint() { return clientRealmConstraint; }
    public void setClientRealmConstraint(String clientRealmConstraint) { this.clientRealmConstraint = clientRealmConstraint; }
}
```

FILE: UserAttributeEntity.java | JavaEntity
```java
package Shop;

public class UserAttributeEntity {
    private String id;
    private String user;
    private String name;
    private String value;
    private byte[] longValueHash;
    private byte[] longValueHashLowerCase;
    private String longValue;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getUser() { return user; }
    public void setUser(String user) { this.user = user; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }
    public byte[] getLongValueHash() { return longValueHash; }
    public void setLongValueHash(byte[] longValueHash) { this.longValueHash = longValueHash; }
    public byte[] getLongValueHashLowerCase() { return longValueHashLowerCase; }
    public void setLongValueHashLowerCase(byte[] longValueHashLowerCase) { this.longValueHashLowerCase = longValueHashLowerCase; }
    public String getLongValue() { return longValue; }
    public void setLongValue(String longValue) { this.longValue = longValue; }
}
```

FILE: UserConsentClientScopeEntity.java | JavaEntity
```java
package Shop;

public class UserConsentClientScopeEntity {
    private String userConsent;
    private String scopeId;
    private String parameter;

    public String getUserConsent() { return userConsent; }
    public void setUserConsent(String userConsent) { this.userConsent = userConsent; }
    public String getScopeId() { return scopeId; }
    public void setScopeId(String scopeId) { this.scopeId = scopeId; }
    public String getParameter() { return parameter; }
    public void setParameter(String parameter) { this.parameter = parameter; }
}
```

FILE: UserConsentEntity.java | JavaEntity
```java
package Shop;

public class UserConsentEntity {
    private String id;
    private String user;
    private String clientId;
    private String clientStorageProvider;
    private String externalClientId;
    private Long createdDate;
    private Long lastUpdatedDate;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getUser() { return user; }
    public void setUser(String user) { this.user = user; }
    public String getClientId() { return clientId; }
    public void setClientId(String clientId) { this.clientId = clientId; }
    public String getClientStorageProvider() { return clientStorageProvider; }
    public void setClientStorageProvider(String clientStorageProvider) { this.clientStorageProvider = clientStorageProvider; }
    public String getExternalClientId() { return externalClientId; }
    public void setExternalClientId(String externalClientId) { this.externalClientId = externalClientId; }
    public Long getCreatedDate() { return createdDate; }
    public void setCreatedDate(Long createdDate) { this.createdDate = createdDate; }
    public Long getLastUpdatedDate() { return lastUpdatedDate; }
    public void setLastUpdatedDate(Long lastUpdatedDate) { this.lastUpdatedDate = lastUpdatedDate; }
}
```

FILE: UserEntity.java | JavaEntity
```java
package Shop;

public class UserEntity {
    private String id;
    private String username;
    private Long createdTimestamp;
    private Long lastModifiedTimestamp;
    private String firstName;
    private String lastName;
    private String email;
    private boolean enabled;
    private boolean emailVerified;
    private String emailConstraint;
    private String realmId;
    private String federationLink;
    private String serviceAccountClientLink;
    private int notBefore;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getUsername() { return username; }
    public void setUsername(String username) { this.username = username; }
    public Long getCreatedTimestamp() { return createdTimestamp; }
    public void setCreatedTimestamp(Long createdTimestamp) { this.createdTimestamp = createdTimestamp; }
    public Long getLastModifiedTimestamp() { return lastModifiedTimestamp; }
    public void setLastModifiedTimestamp(Long lastModifiedTimestamp) { this.lastModifiedTimestamp = lastModifiedTimestamp; }
    public String getFirstName() { return firstName; }
    public void setFirstName(String firstName) { this.firstName = firstName; }
    public String getLastName() { return lastName; }
    public void setLastName(String lastName) { this.lastName = lastName; }
    public String getEmail() { return email; }
    public void setEmail(String email) { this.email = email; }
    public boolean isEnabled() { return enabled; }
    public void setEnabled(boolean enabled) { this.enabled = enabled; }
    public boolean isEmailVerified() { return emailVerified; }
    public void setEmailVerified(boolean emailVerified) { this.emailVerified = emailVerified; }
    public String getEmailConstraint() { return emailConstraint; }
    public void setEmailConstraint(String emailConstraint) { this.emailConstraint = emailConstraint; }
    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }
    public String getFederationLink() { return federationLink; }
    public void setFederationLink(String federationLink) { this.federationLink = federationLink; }
    public String getServiceAccountClientLink() { return serviceAccountClientLink; }
    public void setServiceAccountClientLink(String serviceAccountClientLink) { this.serviceAccountClientLink = serviceAccountClientLink; }
    public int getNotBefore() { return notBefore; }
    public void setNotBefore(int notBefore) { this.notBefore = notBefore; }
}
```

FILE: UserGroupMembershipEntity.java | JavaEntity
```java
package Shop;

public class UserGroupMembershipEntity {
    private String user;
    private String groupId;
    private String membershipType;

    public String getUser() { return user; }
    public void setUser(String user) { this.user = user; }
    public String getGroupId() { return groupId; }
    public void setGroupId(String groupId) { this.groupId = groupId; }
    public String getMembershipType() { return membershipType; }
    public void setMembershipType(String membershipType) { this.membershipType = membershipType; }
}
```

FILE: UserRequiredActionEntity.java | JavaEntity
```java
package Shop;

public class UserRequiredActionEntity {
    private String user;
    private String action;

    public String getUser() { return user; }
    public void setUser(String user) { this.user = user; }
    public String getAction() { return action; }
    public void setAction(String action) { this.action = action; }
}
```

FILE: UserRoleMappingEntity.java | JavaEntity
```java
package Shop;

public class UserRoleMappingEntity {
    private String user;
    private String roleId;

    public String getUser() { return user; }
    public void setUser(String user) { this.user = user; }
    public String getRoleId() { return roleId; }
    public void setRoleId(String roleId) { this.roleId = roleId; }
}
```

FILE: ClientEntityGetClientById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientEntityGetClientById">
    <select id="getClientById" resultType="Shop.ClientEntity">
        SELECT c.ID AS id, c.NAME AS name, c.DESCRIPTION AS description, c.CLIENT_ID AS clientId,
               c.ENABLED AS enabled, c.ALWAYS_DISPLAY_IN_CONSOLE AS alwaysDisplayInConsole,
               c.SECRET AS secret, c.REGISTRATION_TOKEN AS registrationToken,
               c.CLIENT_AUTHENTICATOR_TYPE AS clientAuthenticatorType, c.NOT_BEFORE AS notBefore,
               c.PUBLIC_CLIENT AS publicClient, c.PROTOCOL AS protocol,
               c.FRONTCHANNEL_LOGOUT AS frontchannelLogout, c.FULL_SCOPE_ALLOWED AS fullScopeAllowed,
               c.REALM_ID AS realmId, c.CREATED_TIMESTAMP AS createdTimestamp,
               c.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp,
               c.SURROGATE_AUTH_REQUIRED AS surrogateAuthRequired, c.ROOT_URL AS rootUrl,
               c.BASE_URL AS baseUrl, c.MANAGEMENT_URL AS managementUrl, c.BEARER_ONLY AS bearerOnly,
               c.CONSENT_REQUIRED AS consentRequired, c.STANDARD_FLOW_ENABLED AS standardFlowEnabled,
               c.IMPLICIT_FLOW_ENABLED AS implicitFlowEnabled,
               c.DIRECT_ACCESS_GRANTS_ENABLED AS directAccessGrantsEnabled,
               c.SERVICE_ACCOUNTS_ENABLED AS serviceAccountsEnabled,
               c.NODE_REREG_TIMEOUT AS nodeReRegistrationTimeout
        FROM [{{schema}}].[CLIENT] c
        WHERE c.ID = #{id} AND c.REALM_ID = #{realm}
    </select>
</mapper>
```

FILE: ClientEntityGetClientById.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface ClientEntityGetClientById {
    List<ClientEntity> getClientById(@Param("id") String id, @Param("realm") String realm);
}
```

FILE: ClientEntityGetAlwaysDisplayInConsoleClients.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientEntityGetAlwaysDisplayInConsoleClients">
    <select id="getAlwaysDisplayInConsoleClients" resultType="map">
        SELECT c.ID AS id
        FROM [{{schema}}].[CLIENT] c
        WHERE c.ALWAYS_DISPLAY_IN_CONSOLE = 1 AND c.REALM_ID = #{realm}
        ORDER BY c.CLIENT_ID
    </select>
</mapper>
```

FILE: ClientEntityGetAlwaysDisplayInConsoleClients.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface ClientEntityGetAlwaysDisplayInConsoleClients {
    List<Map<String, Object>> getAlwaysDisplayInConsoleClients(@Param("realm") String realm);
}
```

FILE: ClientEntityFindClientIdByClientId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientEntityFindClientIdByClientId">
    <select id="findClientIdByClientId" resultType="map">
        SELECT c.ID AS id
        FROM [{{schema}}].[CLIENT] c
        WHERE c.CLIENT_ID = #{clientId} AND c.REALM_ID = #{realm}
    </select>
</mapper>
```

FILE: ClientEntityFindClientIdByClientId.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface ClientEntityFindClientIdByClientId {
    List<Map<String, Object>> findClientIdByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```

FILE: ClientEntityFindClientByClientId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientEntityFindClientByClientId">
    <select id="findClientByClientId" resultType="Shop.ClientEntity">
        SELECT c.ID AS id, c.NAME AS name, c.DESCRIPTION AS description, c.CLIENT_ID AS clientId,
               c.ENABLED AS enabled, c.ALWAYS_DISPLAY_IN_CONSOLE AS alwaysDisplayInConsole,
               c.SECRET AS secret, c.REGISTRATION_TOKEN AS registrationToken,
               c.CLIENT_AUTHENTICATOR_TYPE AS clientAuthenticatorType, c.NOT_BEFORE AS notBefore,
               c.PUBLIC_CLIENT AS publicClient, c.PROTOCOL AS protocol,
               c.FRONTCHANNEL_LOGOUT AS frontchannelLogout, c.FULL_SCOPE_ALLOWED AS fullScopeAllowed,
               c.REALM_ID AS realmId, c.CREATED_TIMESTAMP AS createdTimestamp,
               c.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp,
               c.SURROGATE_AUTH_REQUIRED AS surrogateAuthRequired, c.ROOT_URL AS rootUrl,
               c.BASE_URL AS baseUrl, c.MANAGEMENT_URL AS managementUrl, c.BEARER_ONLY AS bearerOnly,
               c.CONSENT_REQUIRED AS consentRequired, c.STANDARD_FLOW_ENABLED AS standardFlowEnabled,
               c.IMPLICIT_FLOW_ENABLED AS implicitFlowEnabled,
               c.DIRECT_ACCESS_GRANTS_ENABLED AS directAccessGrantsEnabled,
               c.SERVICE_ACCOUNTS_ENABLED AS serviceAccountsEnabled,
               c.NODE_REREG_TIMEOUT AS nodeReRegistrationTimeout
        FROM [{{schema}}].[CLIENT] c
        WHERE c.CLIENT_ID = #{clientId} AND c.REALM_ID = #{realm}
    </select>
</mapper>
```

FILE: ClientEntityFindClientByClientId.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface ClientEntityFindClientByClientId {
    List<ClientEntity> findClientByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```

FILE: ClientScopeEntityGetClientScopeIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientScopeEntityGetClientScopeIds">
    <select id="getClientScopeIds" resultType="map">
        SELECT s.ID AS id
        FROM [{{schema}}].[CLIENT_SCOPE] s
        WHERE s.REALM_ID = #{realm}
    </select>
</mapper>
```

FILE: ClientScopeEntityGetClientScopeIds.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface ClientScopeEntityGetClientScopeIds {
    List<Map<String, Object>> getClientScopeIds(@Param("realm") String realm);
}
```

FILE: ClientScopeEntityGetClientScopesByProtocol.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientScopeEntityGetClientScopesByProtocol">
    <select id="getClientScopesByProtocol" resultType="Shop.ClientScopeEntity">
        SELECT s.ID AS id, s.NAME AS name, s.DESCRIPTION AS description,
               s.REALM_ID AS realmId, s.PROTOCOL AS protocol
        FROM [{{schema}}].[CLIENT_SCOPE] s
        WHERE s.REALM_ID = #{realm} AND s.PROTOCOL = #{protocol}
    </select>
</mapper>
```

FILE: ClientScopeEntityGetClientScopesByProtocol.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface ClientScopeEntityGetClientScopesByProtocol {
    List<ClientScopeEntity> getClientScopesByProtocol(@Param("realm") String realm, @Param("protocol") String protocol);
}
```

FILE: ClientScopeClientMappingEntityClientScopeClientMappingIdsByClient.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientScopeClientMappingEntityClientScopeClientMappingIdsByClient">
    <select id="clientScopeClientMappingIdsByClient" resultType="map">
        SELECT m.SCOPE_ID AS clientScopeId
        FROM [{{schema}}].[CLIENT_SCOPE_CLIENT] m
        WHERE m.CLIENT_ID = #{clientId} AND m.DEFAULT_SCOPE = #{defaultScope}
    </select>
</mapper>
```

FILE: ClientScopeClientMappingEntityClientScopeClientMappingIdsByClient.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface ClientScopeClientMappingEntityClientScopeClientMappingIdsByClient {
    List<Map<String, Object>> clientScopeClientMappingIdsByClient(@Param("clientId") String clientId, @Param("defaultScope") boolean defaultScope);
}
```

FILE: CredentialEntityCredentialByUser.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CredentialEntityCredentialByUser">
    <select id="credentialByUser" resultType="Shop.CredentialEntity">
        SELECT cred.ID AS id, cred.TYPE AS type, cred.USER_LABEL AS userLabel,
               cred.CREATED_DATE AS createdDate, cred.USER_ID AS [user],
               cred.SECRET_DATA AS secretData, cred.CREDENTIAL_DATA AS credentialData,
               cred.PRIORITY AS priority, cred.SALT AS salt, cred.VERSION AS version
        FROM [{{schema}}].[CREDENTIAL] cred
        WHERE EXISTS (SELECT 1 FROM [{{schema}}].[USER_ENTITY] u
                      WHERE cred.USER_ID = u.ID AND u.ID = #{userId})
        ORDER BY cred.PRIORITY
    </select>
</mapper>
```

FILE: CredentialEntityCredentialByUser.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface CredentialEntityCredentialByUser {
    List<CredentialEntity> credentialByUser(@Param("userId") String userId);
}
```

FILE: FederatedIdentityEntityFindFederatedIdentityByUser.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FederatedIdentityEntityFindFederatedIdentityByUser">
    <select id="findFederatedIdentityByUser" resultType="Shop.FederatedIdentityEntity">
        SELECT link.IDENTITY_PROVIDER AS identityProvider, link.REALM_ID AS realmId,
               link.FEDERATED_USER_ID AS userId, link.FEDERATED_USERNAME AS userName,
               link.TOKEN AS token, link.USER_ID AS [user]
        FROM [{{schema}}].[FEDERATED_IDENTITY] link
        WHERE link.USER_ID = #{userId}
    </select>
</mapper>
```

FILE: FederatedIdentityEntityFindFederatedIdentityByUser.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FederatedIdentityEntityFindFederatedIdentityByUser {
    List<FederatedIdentityEntity> findFederatedIdentityByUser(@Param("userId") String userId);
}
```

FILE: FederatedIdentityEntityFindFederatedIdentityByUserAndProvider.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FederatedIdentityEntityFindFederatedIdentityByUserAndProvider">
    <select id="findFederatedIdentityByUserAndProvider" resultType="Shop.FederatedIdentityEntity">
        SELECT link.IDENTITY_PROVIDER AS identityProvider, link.REALM_ID AS realmId,
               link.FEDERATED_USER_ID AS userId, link.FEDERATED_USERNAME AS userName,
               link.TOKEN AS token, link.USER_ID AS [user]
        FROM [{{schema}}].[FEDERATED_IDENTITY] link
        WHERE link.USER_ID = #{userId} AND link.IDENTITY_PROVIDER = #{identityProvider}
    </select>
</mapper>
```

FILE: FederatedIdentityEntityFindFederatedIdentityByUserAndProvider.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FederatedIdentityEntityFindFederatedIdentityByUserAndProvider {
    List<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(@Param("userId") String userId, @Param("identityProvider") String identityProvider);
}
```

FILE: FederatedIdentityEntityFindUserByFederatedIdentityAndRealm.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FederatedIdentityEntityFindUserByFederatedIdentityAndRealm">
    <select id="findUserByFederatedIdentityAndRealm" resultType="Shop.UserEntity">
        SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName,
               u.CREATED_TIMESTAMP AS createdTimestamp,
               u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName,
               u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified,
               u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId,
               u.FEDERATION_LINK AS federationLink,
               u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
        FROM [{{schema}}].[USER_ENTITY] u
        WHERE EXISTS (SELECT 1 FROM [{{schema}}].[FEDERATED_IDENTITY] link
                      WHERE link.USER_ID = u.ID
                        AND link.REALM_ID = #{realmId}
                        AND link.IDENTITY_PROVIDER = #{identityProvider}
                        AND link.FEDERATED_USER_ID = #{userId})
    </select>
</mapper>
```

FILE: FederatedIdentityEntityFindUserByFederatedIdentityAndRealm.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FederatedIdentityEntityFindUserByFederatedIdentityAndRealm {
    List<UserEntity> findUserByFederatedIdentityAndRealm(@Param("realmId") String realmId, @Param("identityProvider") String identityProvider, @Param("userId") String userId);
}
```

FILE: GroupAttributeEntityGetGroupAttributesByNameAndValue.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupAttributeEntityGetGroupAttributesByNameAndValue">
    <select id="getGroupAttributesByNameAndValue" resultType="Shop.GroupAttributeEntity">
        SELECT attr.ID AS id, attr.GROUP_ID AS [group], attr.NAME AS name, attr.VALUE AS value
        FROM [{{schema}}].[GROUP_ATTRIBUTE] attr
        WHERE attr.NAME = #{name} AND attr.VALUE = #{value}
    </select>
</mapper>
```

FILE: GroupAttributeEntityGetGroupAttributesByNameAndValue.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GroupAttributeEntityGetGroupAttributesByNameAndValue {
    List<GroupAttributeEntity> getGroupAttributesByNameAndValue(@Param("name") String name, @Param("value") String value);
}
```

FILE: GroupEntityGetGroupIdsByParent.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupEntityGetGroupIdsByParent">
    <select id="getGroupIdsByParent" resultType="map">
        SELECT u.ID AS id
        FROM [{{schema}}].[KEYCLOAK_GROUP] u
        WHERE u.REALM_ID = #{realm} AND u.TYPE = 0 AND u.PARENT_GROUP = #{parent}
        ORDER BY u.NAME ASC
    </select>
</mapper>
```

FILE: GroupEntityGetGroupIdsByParent.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GroupEntityGetGroupIdsByParent {
    List<Map<String, Object>> getGroupIdsByParent(@Param("realm") String realm, @Param("parent") String parent);
}
```

FILE: GroupEntityGetChildGroupIdsByParentIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupEntityGetChildGroupIdsByParentIds">
    <select id="getChildGroupIdsByParentIds" resultType="map">
        SELECT g.ID AS id
        FROM [{{schema}}].[KEYCLOAK_GROUP] g
        WHERE g.REALM_ID = #{realm} AND g.TYPE = 0
          AND g.PARENT_GROUP IN (<foreach collection="parentIds" item="itemId" separator=",">#{itemId}</foreach><if test="parentIds.isEmpty()">NULL</if>)
    </select>
</mapper>
```

FILE: GroupEntityGetChildGroupIdsByParentIds.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GroupEntityGetChildGroupIdsByParentIds {
    List<Map<String, Object>> getChildGroupIdsByParentIds(@Param("realm") String realm, @Param("parentIds") List<String> parentIds);
}
```

FILE: GroupRoleMappingEntityGroupHasRole.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupRoleMappingEntityGroupHasRole">
    <select id="groupHasRole" resultType="Shop.GroupRoleMappingEntity">
        SELECT m.GROUP_ID AS [group], m.ROLE_ID AS roleId
        FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
        WHERE m.GROUP_ID = #{groupId} AND m.ROLE_ID = #{roleId}
    </select>
</mapper>
```

FILE: GroupRoleMappingEntityGroupHasRole.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingEntityGroupHasRole {
    List<GroupRoleMappingEntity> groupHasRole(@Param("groupId") String groupId, @Param("roleId") String roleId);
}
```

FILE: GroupRoleMappingEntityGroupRoleMappings.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupRoleMappingEntityGroupRoleMappings">
    <select id="groupRoleMappings" resultType="Shop.GroupRoleMappingEntity">
        SELECT m.GROUP_ID AS [group], m.ROLE_ID AS roleId
        FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
        WHERE m.GROUP_ID = #{groupId}
    </select>
</mapper>
```

FILE: GroupRoleMappingEntityGroupRoleMappings.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingEntityGroupRoleMappings {
    List<GroupRoleMappingEntity> groupRoleMappings(@Param("groupId") String groupId);
}
```

FILE: GroupRoleMappingEntityGroupRoleMappingIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupRoleMappingEntityGroupRoleMappingIds">
    <select id="groupRoleMappingIds" resultType="map">
        SELECT m.ROLE_ID AS roleId
        FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
        WHERE m.GROUP_ID = #{groupId}
    </select>
</mapper>
```

FILE: GroupRoleMappingEntityGroupRoleMappingIds.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingEntityGroupRoleMappingIds {
    List<Map<String, Object>> groupRoleMappingIds(@Param("groupId") String groupId);
}
```

FILE: UserConsentEntityUserConsentByUserAndClient.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserConsentEntityUserConsentByUserAndClient">
    <select id="userConsentByUserAndClient" resultType="Shop.UserConsentEntity">
        SELECT consent.ID AS id, consent.USER_ID AS [user], consent.CLIENT_ID AS clientId,
               consent.CLIENT_STORAGE_PROVIDER AS clientStorageProvider,
               consent.EXTERNAL_CLIENT_ID AS externalClientId, consent.CREATED_DATE AS createdDate,
               consent.LAST_UPDATED_DATE AS lastUpdatedDate
        FROM [{{schema}}].[USER_CONSENT] consent
        WHERE consent.USER_ID = #{userId} AND consent.CLIENT_ID = #{clientId}
    </select>
</mapper>
```

FILE: UserConsentEntityUserConsentByUserAndClient.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserConsentEntityUserConsentByUserAndClient {
    List<UserConsentEntity> userConsentByUserAndClient(@Param("userId") String userId, @Param("clientId") String clientId);
}
```

FILE: UserConsentEntityUserConsentByUserAndExternalClient.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserConsentEntityUserConsentByUserAndExternalClient">
    <select id="userConsentByUserAndExternalClient" resultType="Shop.UserConsentEntity">
        SELECT consent.ID AS id, consent.USER_ID AS [user], consent.CLIENT_ID AS clientId,
               consent.CLIENT_STORAGE_PROVIDER AS clientStorageProvider,
               consent.EXTERNAL_CLIENT_ID AS externalClientId, consent.CREATED_DATE AS createdDate,
               consent.LAST_UPDATED_DATE AS lastUpdatedDate
        FROM [{{schema}}].[USER_CONSENT] consent
        WHERE consent.USER_ID = #{userId}
          AND consent.CLIENT_STORAGE_PROVIDER = #{clientStorageProvider}
          AND consent.EXTERNAL_CLIENT_ID = #{externalClientId}
    </select>
</mapper>
```

FILE: UserConsentEntityUserConsentByUserAndExternalClient.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserConsentEntityUserConsentByUserAndExternalClient {
    List<UserConsentEntity> userConsentByUserAndExternalClient(@Param("userId") String userId, @Param("clientStorageProvider") String clientStorageProvider, @Param("externalClientId") String externalClientId);
}
```

FILE: UserConsentEntityUserConsentsByUser.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserConsentEntityUserConsentsByUser">
    <select id="userConsentsByUser" resultType="Shop.UserConsentEntity">
        SELECT consent.ID AS id, consent.USER_ID AS [user], consent.CLIENT_ID AS clientId,
               consent.CLIENT_STORAGE_PROVIDER AS clientStorageProvider,
               consent.EXTERNAL_CLIENT_ID AS externalClientId, consent.CREATED_DATE AS createdDate,
               consent.LAST_UPDATED_DATE AS lastUpdatedDate
        FROM [{{schema}}].[USER_CONSENT] consent
        WHERE consent.USER_ID = #{userId}
    </select>
</mapper>
```

FILE: UserConsentEntityUserConsentsByUser.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserConsentEntityUserConsentsByUser {
    List<UserConsentEntity> userConsentsByUser(@Param("userId") String userId);
}
```

FILE: UserEntityGetRealmUserByUsername.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserEntityGetRealmUserByUsername">
    <select id="getRealmUserByUsername" resultType="Shop.UserEntity">
        SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName,
               u.CREATED_TIMESTAMP AS createdTimestamp,
               u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName,
               u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified,
               u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId,
               u.FEDERATION_LINK AS federationLink,
               u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
        FROM [{{schema}}].[USER_ENTITY] u
        WHERE u.USERNAME = #{username} AND u.REALM_ID = #{realmId}
    </select>
</mapper>
```

FILE: UserEntityGetRealmUserByUsername.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserEntityGetRealmUserByUsername {
    List<UserEntity> getRealmUserByUsername(@Param("username") String username, @Param("realmId") String realmId);
}
```

FILE: UserEntityGetRealmUserByEmail.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserEntityGetRealmUserByEmail">
    <select id="getRealmUserByEmail" resultType="Shop.UserEntity">
        SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName,
               u.CREATED_TIMESTAMP AS createdTimestamp,
               u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName,
               u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified,
               u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId,
               u.FEDERATION_LINK AS federationLink,
               u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
        FROM [{{schema}}].[USER_ENTITY] u
        WHERE u.EMAIL = #{email} AND u.REALM_ID = #{realmId}
    </select>
</mapper>
```

FILE: UserEntityGetRealmUserByEmail.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserEntityGetRealmUserByEmail {
    List<UserEntity> getRealmUserByEmail(@Param("email") String email, @Param("realmId") String realmId);
}
```

FILE: UserEntityGetRealmUserByLastName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserEntityGetRealmUserByLastName">
    <select id="getRealmUserByLastName" resultType="Shop.UserEntity">
        SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName,
               u.CREATED_TIMESTAMP AS createdTimestamp,
               u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName,
               u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified,
               u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId,
               u.FEDERATION_LINK AS federationLink,
               u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
        FROM [{{schema}}].[USER_ENTITY] u
        WHERE u.LAST_NAME = #{lastName} AND u.REALM_ID = #{realmId}
    </select>
</mapper>
```

FILE: UserEntityGetRealmUserByLastName.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserEntityGetRealmUserByLastName {
    List<UserEntity> getRealmUserByLastName(@Param("lastName") String lastName, @Param("realmId") String realmId);
}
```

FILE: UserEntityGetRealmUserByFirstLastName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserEntityGetRealmUserByFirstLastName">
    <select id="getRealmUserByFirstLastName" resultType="Shop.UserEntity">
        SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName,
               u.CREATED_TIMESTAMP AS createdTimestamp,
               u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName,
               u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified,
               u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId,
               u.FEDERATION_LINK AS federationLink,
               u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
        FROM [{{schema}}].[USER_ENTITY] u
        WHERE u.FIRST_NAME = #{first} AND u.LAST_NAME = #{last} AND u.REALM_ID = #{realmId}
    </select>
</mapper>
```

FILE: UserEntityGetRealmUserByFirstLastName.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserEntityGetRealmUserByFirstLastName {
    List<UserEntity> getRealmUserByFirstLastName(@Param("first") String first, @Param("last") String last, @Param("realmId") String realmId);
}
```

FILE: UserEntityGetRealmUserByServiceAccount.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserEntityGetRealmUserByServiceAccount">
    <select id="getRealmUserByServiceAccount" resultType="Shop.UserEntity">
        SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName,
               u.CREATED_TIMESTAMP AS createdTimestamp,
               u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName,
               u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified,
               u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId,
               u.FEDERATION_LINK AS federationLink,
               u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
        FROM [{{schema}}].[USER_ENTITY] u
        WHERE u.SERVICE_ACCOUNT_CLIENT_LINK = #{clientInternalId} AND u.REALM_ID = #{realmId}
    </select>
</mapper>
```

FILE: UserEntityGetRealmUserByServiceAccount.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserEntityGetRealmUserByServiceAccount {
    List<UserEntity> getRealmUserByServiceAccount(@Param("clientInternalId") String clientInternalId, @Param("realmId") String realmId);
}
```

FILE: UserEntityGetRealmUsersByAttributeNameAndValue.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserEntityGetRealmUsersByAttributeNameAndValue">
    <select id="getRealmUsersByAttributeNameAndValue" resultType="Shop.UserEntity">
        SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName,
               u.CREATED_TIMESTAMP AS createdTimestamp,
               u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName,
               u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified,
               u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId,
               u.FEDERATION_LINK AS federationLink,
               u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
        FROM [{{schema}}].[USER_ENTITY] u
        INNER JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON attr.USER_ID = u.ID
        WHERE u.REALM_ID = #{realmId} AND attr.NAME = #{name} AND attr.VALUE = #{value}
    </select>
</mapper>
```

FILE: UserEntityGetRealmUsersByAttributeNameAndValue.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserEntityGetRealmUsersByAttributeNameAndValue {
    List<UserEntity> getRealmUsersByAttributeNameAndValue(@Param("realmId") String realmId, @Param("name") String name, @Param("value") String value);
}
```

FILE: UserEntityGetRealmUsersByAttributeNameAndLongValue.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserEntityGetRealmUsersByAttributeNameAndLongValue">
    <select id="getRealmUsersByAttributeNameAndLongValue" resultType="Shop.UserEntity">
        SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName,
               u.CREATED_TIMESTAMP AS createdTimestamp,
               u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName,
               u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified,
               u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId,
               u.FEDERATION_LINK AS federationLink,
               u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
        FROM [{{schema}}].[USER_ENTITY] u
        INNER JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON attr.USER_ID = u.ID
        WHERE u.REALM_ID = #{realmId} AND attr.NAME = #{name} AND attr.LONG_VALUE_HASH = #{longValueHash}
    </select>
</mapper>
```

FILE: UserEntityGetRealmUsersByAttributeNameAndLongValue.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserEntityGetRealmUsersByAttributeNameAndLongValue {
    List<UserEntity> getRealmUsersByAttributeNameAndLongValue(@Param("realmId") String realmId, @Param("name") String name, @Param("longValueHash") byte[] longValueHash);
}
```

FILE: RoleEntityGetClientRoles.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntityGetClientRoles">
    <select id="getClientRoles" resultType="Shop.RoleEntity">
        SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId,
               r.CLIENT_ROLE AS clientRole, r.CLIENT AS clientId,
               r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        WHERE r.CLIENT = #{client}
        ORDER BY r.NAME
    </select>
</mapper>
```

FILE: RoleEntityGetClientRoles.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface RoleEntityGetClientRoles {
    List<RoleEntity> getClientRoles(@Param("client") String client);
}
```

FILE: RoleEntityGetClientRoleIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntityGetClientRoleIds">
    <select id="getClientRoleIds" resultType="map">
        SELECT r.ID AS id
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        WHERE r.CLIENT = #{client}
    </select>
</mapper>
```

FILE: RoleEntityGetClientRoleIds.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface RoleEntityGetClientRoleIds {
    List<Map<String, Object>> getClientRoleIds(@Param("client") String client);
}
```

FILE: RoleEntityGetClientRoleByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntityGetClientRoleByName">
    <select id="getClientRoleByName" resultType="Shop.RoleEntity">
        SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId,
               r.CLIENT_ROLE AS clientRole, r.CLIENT AS clientId,
               r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        WHERE r.NAME = #{name} AND r.CLIENT = #{client}
    </select>
</mapper>
```

FILE: RoleEntityGetClientRoleByName.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface RoleEntityGetClientRoleByName {
    List<RoleEntity> getClientRoleByName(@Param("name") String name, @Param("client") String client);
}
```

FILE: RoleEntityGetClientRoleIdByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntityGetClientRoleIdByName">
    <select id="getClientRoleIdByName" resultType="map">
        SELECT r.ID AS id
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        WHERE r.NAME = #{name} AND r.CLIENT = #{client}
    </select>
</mapper>
```

FILE: RoleEntityGetClientRoleIdByName.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface RoleEntityGetClientRoleIdByName {
    List<Map<String, Object>> getClientRoleIdByName(@Param("name") String name, @Param("client") String client);
}
```

FILE: RoleEntitySearchForClientRoles.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntitySearchForClientRoles">
    <select id="searchForClientRoles" resultType="Shop.RoleEntity">
        SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId,
               r.CLIENT_ROLE AS clientRole, r.CLIENT AS clientId,
               r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        WHERE r.CLIENT = #{client}
          AND (LOWER(r.NAME) LIKE #{search} OR LOWER(r.DESCRIPTION) LIKE #{search})
        ORDER BY r.NAME
    </select>
</mapper>
```

FILE: RoleEntitySearchForClientRoles.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface RoleEntitySearchForClientRoles {
    List<RoleEntity> searchForClientRoles(@Param("client") String client, @Param("search") String search);
}
```

FILE: RoleEntityGetRealmRoles.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntityGetRealmRoles">
    <select id="getRealmRoles" resultType="Shop.RoleEntity">
        SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId,
               r.CLIENT_ROLE AS clientRole, r.CLIENT AS clientId,
               r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        WHERE r.CLIENT_ROLE = 0 AND r.REALM_ID = #{realm}
        ORDER BY r.NAME
    </select>
</mapper>
```

FILE: RoleEntityGetRealmRoles.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface RoleEntityGetRealmRoles {
    List<RoleEntity> getRealmRoles(@Param("realm") String realm);
}
```

FILE: RoleEntityGetRealmRoleIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntityGetRealmRoleIds">
    <select id="getRealmRoleIds" resultType="map">
        SELECT r.ID AS id
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        WHERE r.CLIENT_ROLE = 0 AND r.REALM_ID = #{realm}
    </select>
</mapper>
```

FILE: RoleEntityGetRealmRoleIds.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface RoleEntityGetRealmRoleIds {
    List<Map<String, Object>> getRealmRoleIds(@Param("realm") String realm);
}
```

FILE: RoleEntityGetRealmRoleByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntityGetRealmRoleByName">
    <select id="getRealmRoleByName" resultType="Shop.RoleEntity">
        SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId,
               r.CLIENT_ROLE AS clientRole, r.CLIENT AS clientId,
               r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        WHERE r.CLIENT_ROLE = 0 AND r.NAME = #{name} AND r.REALM_ID = #{realm}
    </select>
</mapper>
```

FILE: RoleEntityGetRealmRoleByName.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface RoleEntityGetRealmRoleByName {
    List<RoleEntity> getRealmRoleByName(@Param("name") String name, @Param("realm") String realm);
}
```

FILE: RoleEntityGetRealmRoleIdByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntityGetRealmRoleIdByName">
    <select id="getRealmRoleIdByName" resultType="map">
        SELECT r.ID AS id
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        WHERE r.CLIENT_ROLE = 0 AND r.NAME = #{name} AND r.REALM_ID = #{realm}
    </select>
</mapper>
```

FILE: RoleEntityGetRealmRoleIdByName.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface RoleEntityGetRealmRoleIdByName {
    List<Map<String, Object>> getRealmRoleIdByName(@Param("name") String name, @Param("realm") String realm);
}
```

FILE: RoleEntitySearchForRealmRoles.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntitySearchForRealmRoles">
    <select id="searchForRealmRoles" resultType="Shop.RoleEntity">
        SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId,
               r.CLIENT_ROLE AS clientRole, r.CLIENT AS clientId,
               r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        WHERE r.CLIENT_ROLE = 0 AND r.REALM_ID = #{realm}
          AND (LOWER(r.NAME) LIKE #{search} OR LOWER(r.DESCRIPTION) LIKE #{search})
        ORDER BY r.NAME
    </select>
</mapper>
```

FILE: RoleEntitySearchForRealmRoles.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface RoleEntitySearchForRealmRoles {
    List<RoleEntity> searchForRealmRoles(@Param("realm") String realm, @Param("search") String search);
}
```

FILE: RoleEntityGetRoleIdsFromIdList.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntityGetRoleIdsFromIdList">
    <select id="getRoleIdsFromIdList" resultType="map">
        SELECT r.ID AS id
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        WHERE r.REALM_ID = #{realm}
          AND r.ID IN (<foreach collection="ids" item="itemId" separator=",">#{itemId}</foreach><if test="ids.isEmpty()">NULL</if>)
        ORDER BY r.NAME ASC
    </select>
</mapper>
```

FILE: RoleEntityGetRoleIdsFromIdList.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface RoleEntityGetRoleIdsFromIdList {
    List<Map<String, Object>> getRoleIdsFromIdList(@Param("realm") String realm, @Param("ids") List<String> ids);
}
```

FILE: RoleEntityGetRoleIdsByNameContainingFromIdList.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntityGetRoleIdsByNameContainingFromIdList">
    <select id="getRoleIdsByNameContainingFromIdList" resultType="map">
        SELECT r.ID AS id
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        WHERE r.REALM_ID = #{realm}
          AND LOWER(r.NAME) LIKE LOWER(CONCAT('%', #{search}, '%'))
          AND r.ID IN (<foreach collection="ids" item="itemId" separator=",">#{itemId}</foreach><if test="ids.isEmpty()">NULL</if>)
        ORDER BY r.NAME ASC
    </select>
</mapper>
```

FILE: RoleEntityGetRoleIdsByNameContainingFromIdList.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface RoleEntityGetRoleIdsByNameContainingFromIdList {
    List<Map<String, Object>> getRoleIdsByNameContainingFromIdList(@Param("realm") String realm, @Param("search") String search, @Param("ids") List<String> ids);
}
```

FILE: RoleEntityGetChildRoles.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntityGetChildRoles">
    <select id="getChildRoles" resultType="Shop.RoleEntity">
        SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId,
               r.CLIENT_ROLE AS clientRole, r.CLIENT AS clientId,
               r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        INNER JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.ID = c.CHILD_ROLE
        WHERE c.COMPOSITE = #{parentRoleId}
    </select>
</mapper>
```

FILE: RoleEntityGetChildRoles.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface RoleEntityGetChildRoles {
    List<RoleEntity> getChildRoles(@Param("parentRoleId") String parentRoleId);
}
```

FILE: RoleEntityGetChildRolesFromParentIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.RoleEntityGetChildRolesFromParentIds">
    <select id="getChildRolesFromParentIds" resultType="Shop.RoleEntity">
        SELECT DISTINCT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId,
               r.CLIENT_ROLE AS clientRole, r.CLIENT AS clientId,
               r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
        FROM [{{schema}}].[KEYCLOAK_ROLE] r
        INNER JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.ID = c.CHILD_ROLE
        WHERE c.COMPOSITE IN (<foreach collection="parentRoleIds" item="itemId" separator=",">#{itemId}</foreach><if test="parentRoleIds.isEmpty()">NULL</if>)
    </select>
</mapper>
```

FILE: RoleEntityGetChildRolesFromParentIds.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface RoleEntityGetChildRolesFromParentIds {
    List<RoleEntity> getChildRolesFromParentIds(@Param("parentRoleIds") List<String> parentRoleIds);
}
```

FILE: UserRoleMappingEntityUserHasRole.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserRoleMappingEntityUserHasRole">
    <select id="userHasRole" resultType="Shop.UserRoleMappingEntity">
        SELECT m.USER_ID AS [user], m.ROLE_ID AS roleId
        FROM [{{schema}}].[USER_ROLE_MAPPING] m
        WHERE m.USER_ID = #{userId} AND m.ROLE_ID = #{roleId}
    </select>
</mapper>
```

FILE: UserRoleMappingEntityUserHasRole.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingEntityUserHasRole {
    List<UserRoleMappingEntity> userHasRole(@Param("userId") String userId, @Param("roleId") String roleId);
}
```

FILE: UserRoleMappingEntityUserRoleMappings.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserRoleMappingEntityUserRoleMappings">
    <select id="userRoleMappings" resultType="Shop.UserRoleMappingEntity">
        SELECT m.USER_ID AS [user], m.ROLE_ID AS roleId
        FROM [{{schema}}].[USER_ROLE_MAPPING] m
        WHERE m.USER_ID = #{userId}
    </select>
</mapper>
```

FILE: UserRoleMappingEntityUserRoleMappings.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingEntityUserRoleMappings {
    List<UserRoleMappingEntity> userRoleMappings(@Param("userId") String userId);
}
```

FILE: UserRoleMappingEntityUserRoleMappingIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserRoleMappingEntityUserRoleMappingIds">
    <select id="userRoleMappingIds" resultType="map">
        SELECT m.ROLE_ID AS roleId
        FROM [{{schema}}].[USER_ROLE_MAPPING] m
        WHERE m.USER_ID = #{userId}
    </select>
</mapper>
```

FILE: UserRoleMappingEntityUserRoleMappingIds.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingEntityUserRoleMappingIds {
    List<Map<String, Object>> userRoleMappingIds(@Param("userId") String userId);
}
```

FILE: UserGroupMembershipEntityUserMemberOf.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserGroupMembershipEntityUserMemberOf">
    <select id="userMemberOf" resultType="Shop.UserGroupMembershipEntity">
        SELECT m.USER_ID AS [user], m.GROUP_ID AS groupId, m.MEMBERSHIP_TYPE AS membershipType
        FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
        WHERE m.USER_ID = #{userId} AND m.GROUP_ID = #{groupId}
    </select>
</mapper>
```

FILE: UserGroupMembershipEntityUserMemberOf.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserGroupMembershipEntityUserMemberOf {
    List<UserGroupMembershipEntity> userMemberOf(@Param("userId") String userId, @Param("groupId") String groupId);
}
```

FILE: UserGroupMembershipEntityUserGroupMembership.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserGroupMembershipEntityUserGroupMembership">
    <select id="userGroupMembership" resultType="Shop.UserGroupMembershipEntity">
        SELECT m.USER_ID AS [user], m.GROUP_ID AS groupId, m.MEMBERSHIP_TYPE AS membershipType
        FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
        WHERE m.USER_ID = #{userId}
    </select>
</mapper>
```

FILE: UserGroupMembershipEntityUserGroupMembership.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserGroupMembershipEntityUserGroupMembership {
    List<UserGroupMembershipEntity> userGroupMembership(@Param("userId") String userId);
}
```

FILE: UserGroupMembershipEntityUserCountInGroups.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserGroupMembershipEntityUserCountInGroups">
    <select id="userCountInGroups" resultType="map">
        SELECT COUNT(m.USER_ID) AS cnt
        FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
        INNER JOIN [{{schema}}].[USER_ENTITY] u ON u.ID = m.USER_ID
        WHERE u.REALM_ID = #{realmId}
          AND m.GROUP_ID IN (<foreach collection="groupIds" item="itemId" separator=",">#{itemId}</foreach><if test="groupIds.isEmpty()">NULL</if>)
    </select>
</mapper>
```

FILE: UserGroupMembershipEntityUserCountInGroups.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface UserGroupMembershipEntityUserCountInGroups {
    List<Map<String, Object>> userCountInGroups(@Param("realmId") String realmId, @Param("groupIds") List<String> groupIds);
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Translation covers all 22 input entity files (one domain class each, package Shop) and all 47 named queries (one mapper XML and one mapper interface each). Mapper name = <EntityFile>+<QueryName>; the statement id equals the query name, which is also the interface method name.",
    "Domain classes hold the columns of their entity's table, with the input property names. Entity-to-entity associations (ManyToOne) become String properties holding the foreign-key value, under the input property name (e.g. user, client, role, group, clientScope, userConsent, parentRole, childRole). Collections (OneToMany, ElementCollection), JPA Key classes, IdClass wiring, equals/hashCode, lifecycle callbacks, annotations and business logic (UserAttributeEntity value/longValue switching, UserConsentClientScopeEntity Optional parameter, UserGroupMembershipEntity enum conversion, RoleEntity/ClientEntity side-effect setters, KeycloakModelUtils and Time calls) are dropped.",
    "UserEntity.setEmail(String, boolean) is replaced by setEmail(String) so that MyBatis can find the setter; UserGroupMembershipEntity.membershipType is a String (the MembershipType enum lives outside this input).",
    "The HQL in the input references properties that do not exist on the entities: FederatedIdentityEntity link.USER_ID (no property USER_ID; the entity field is 'user'), UserGroupMembershipEntity m.USER_ID and count(m.USER_ID), UserRoleMappingEntity m.USER_ID, GroupRoleMappingEntity m.GROUP_ID. Under Hibernate these would not resolve. They are translated as the column names they name (USER_ID, GROUP_ID), which is the evident intent.",
    "Column-to-property mapping is done with explicit SQL aliases equal to the domain property names, because mapUnderscoreToCamelCase is false and PARTIAL auto-mapping would not match names such as REALM_ID to realmId. Aliases user and group are bracketed because they are T-SQL reserved words.",
    "Entity queries (resultType = domain class) select every column that the entity maps; table columns not mapped by the entity (for example KEYCLOAK_ROLE.REALM) are not selected. Projection queries (single or count column) use resultType=\"map\" and return List<Map<String, Object>>, with the alias as the map key.",
    "Boolean literals true/false in HQL are rendered as bit comparisons 1/0 (ALWAYS_DISPLAY_IN_CONSOLE = 1, CLIENT_ROLE = 0). The defaultScope parameter is a Java boolean bound to a bit column.",
    "Collection parameters (IN :ids, IN :parentIds, IN :parentRoleIds, IN :groupIds) are expanded with foreach. For an empty list the clause becomes IN (NULL), which yields no rows, assumed to match the result of Hibernate for an empty list.",
    "No DISTINCT, GROUP BY or other de-duplication was added beyond the source; the inner join in findUserByFederatedIdentityAndRealm is an EXISTS subquery, and the attribute joins are plain INNER JOINs, so row multiplicity follows the source HQL. The implicit join m.user.realmId in userCountInGroups is an INNER JOIN to USER_ENTITY. getChildRolesFromParentIds keeps DISTINCT as in the source.",
    "LIKE patterns are passed in by the caller; no wildcard is added, except that getRoleIdsByNameContainingFromIdList builds '%'+search+'%' with CONCAT as in the source. LOWER is applied to the column as in the source.",
    "ORDER BY clauses are kept as in the source (ORDER BY on the name or client id column). Rows with equal sort keys have an undefined order in both Hibernate and SQL Server.",
    "The table of each query is written as [{{schema}}].[TABLE] with the placeholder kept literally, as required; no other schema is used. Table aliases (c, s, m, u, r, link, attr, consent, cred) are not reserved words.",
    "Mapper documents declare the MyBatis 3.0 mapper DTD (public id -//mybatis.org//DTD Mapper 3.0//EN); MyBatis resolves that public id from its own jar.",
    "Parameters use @Param names equal to the HQL parameter names (for example parentRoleId, realmId, first, last, clientInternalId), and the mapper XML uses the same names in #{...}.",
    "Interface method parameter types: String for varchar/nvarchar parameters, boolean for defaultScope, byte[] for longValueHash, List<String> for the IN-list parameters."
  ]
}
```