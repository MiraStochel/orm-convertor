FILE: ClientAttributeEntity.java | JavaEntity
```java
package Shop;

public class ClientAttributeEntity {
    private ClientEntity client;
    private String name;
    private String value;

    public ClientEntity getClient() { return client; }
    public void setClient(ClientEntity client) { this.client = client; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }
}
```

FILE: ClientEntity.java | JavaEntity
```java
package Shop;

import java.util.Collection;
import java.util.Set;

public class ClientEntity {

    public static final int ID_MAX_LENGTH = 36;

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
    private Set<String> webOrigins;
    private Set<String> redirectUris;
    private Collection<ClientAttributeEntity> attributes;
    private Collection<ProtocolMapperEntity> protocolMappers;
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
    private Set<String> scopeMappingIds;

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
    public Set<String> getWebOrigins() { return webOrigins; }
    public void setWebOrigins(Set<String> webOrigins) { this.webOrigins = webOrigins; }
    public Set<String> getRedirectUris() { return redirectUris; }
    public void setRedirectUris(Set<String> redirectUris) { this.redirectUris = redirectUris; }
    public Collection<ClientAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(Collection<ClientAttributeEntity> attributes) { this.attributes = attributes; }
    public Collection<ProtocolMapperEntity> getProtocolMappers() { return protocolMappers; }
    public void setProtocolMappers(Collection<ProtocolMapperEntity> protocolMappers) { this.protocolMappers = protocolMappers; }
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
    public Set<String> getScopeMappingIds() { return scopeMappingIds; }
    public void setScopeMappingIds(Set<String> scopeMappingIds) { this.scopeMappingIds = scopeMappingIds; }
}
```

FILE: ClientScopeAttributeEntity.java | JavaEntity
```java
package Shop;

public class ClientScopeAttributeEntity {
    private ClientScopeEntity clientScope;
    private String name;
    private String value;

    public ClientScopeEntity getClientScope() { return clientScope; }
    public void setClientScope(ClientScopeEntity clientScope) { this.clientScope = clientScope; }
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

import java.util.Collection;
import java.util.Set;

public class ClientScopeEntity {
    private String id;
    private String name;
    private String description;
    private Collection<ProtocolMapperEntity> protocolMappers;
    private String realmId;
    private String protocol;
    private Collection<ClientScopeAttributeEntity> attributes;
    private Set<String> scopeMappingIds;

    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }
    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public Collection<ProtocolMapperEntity> getProtocolMappers() { return protocolMappers; }
    public void setProtocolMappers(Collection<ProtocolMapperEntity> protocolMappers) { this.protocolMappers = protocolMappers; }
    public String getProtocol() { return protocol; }
    public void setProtocol(String protocol) { this.protocol = protocol; }
    public Collection<ClientScopeAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(Collection<ClientScopeAttributeEntity> attributes) { this.attributes = attributes; }
    public Set<String> getScopeMappingIds() { return scopeMappingIds; }
    public void setScopeMappingIds(Set<String> scopeMappingIds) { this.scopeMappingIds = scopeMappingIds; }
}
```

FILE: ClientScopeRoleMappingEntity.java | JavaEntity
```java
package Shop;

public class ClientScopeRoleMappingEntity {
    private ClientScopeEntity clientScope;
    private RoleEntity role;

    public ClientScopeEntity getClientScope() { return clientScope; }
    public void setClientScope(ClientScopeEntity clientScope) { this.clientScope = clientScope; }
    public RoleEntity getRole() { return role; }
    public void setRole(RoleEntity role) { this.role = role; }
}
```

FILE: CompositeRoleEntity.java | JavaEntity
```java
package Shop;

public class CompositeRoleEntity {
    private RoleEntity parentRole;
    private RoleEntity childRole;

    public RoleEntity getParentRole() { return parentRole; }
    public void setParentRole(RoleEntity parentRole) { this.parentRole = parentRole; }
    public RoleEntity getChildRole() { return childRole; }
    public void setChildRole(RoleEntity childRole) { this.childRole = childRole; }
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
    private UserEntity user;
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
    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public byte[] getSalt() { return salt; }
    public void setSalt(byte[] salt) { this.salt = salt; }
    public Long getCreatedDate() { return createdDate; }
    public void setCreatedDate(Long createdDate) { this.createdDate = createdDate; }
    public String getSecretData() { return secretData; }
    public void setSecretData(String secretData) { this.secretData = secretData; }
    public String getCredentialData() { return credentialData; }
    public void setCredentialData(String credentialData) { this.credentialData = credentialData; }
    public int getPriority() { return priority; }
    public void setPriority(int priority) { this.priority = priority; }
    public int getVersion() { return version; }
    public void setVersion(int version) { this.version = version; }
}
```

FILE: FederatedIdentityEntity.java | JavaEntity
```java
package Shop;

public class FederatedIdentityEntity {
    private UserEntity user;
    private String realmId;
    private String identityProvider;
    private String userId;
    private String userName;
    private String token;

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public String getIdentityProvider() { return identityProvider; }
    public void setIdentityProvider(String identityProvider) { this.identityProvider = identityProvider; }
    public String getUserId() { return userId; }
    public void setUserId(String userId) { this.userId = userId; }
    public String getUserName() { return userName; }
    public void setUserName(String userName) { this.userName = userName; }
    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }
    public String getToken() { return token; }
    public void setToken(String token) { this.token = token; }
}
```

FILE: GroupAttributeEntity.java | JavaEntity
```java
package Shop;

public class GroupAttributeEntity {
    private String id;
    private String name;
    private String value;
    private GroupEntity group;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }
    public GroupEntity getGroup() { return group; }
    public void setGroup(GroupEntity group) { this.group = group; }
}
```

FILE: GroupEntity.java | JavaEntity
```java
package Shop;

import java.util.Collection;

public class GroupEntity {

    public static String TOP_PARENT_ID = " ";

    private String id;
    private String name;
    private String description;
    private String parentId;
    private String realm;
    private int type;
    private Long createdTimestamp;
    private Long lastModifiedTimestamp;
    private String organizationId;
    private Collection<GroupAttributeEntity> attributes;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public Collection<GroupAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(Collection<GroupAttributeEntity> attributes) { this.attributes = attributes; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getRealm() { return realm; }
    public void setRealm(String realm) { this.realm = realm; }
    public String getParentId() { return parentId; }
    public void setParentId(String parentId) { this.parentId = parentId; }
    public int getType() { return type; }
    public void setType(int type) { this.type = type; }
    public String getOrganizationId() { return organizationId; }
    public void setOrganizationId(String organizationId) { this.organizationId = organizationId; }
    public Long getCreatedTimestamp() { return createdTimestamp; }
    public void setCreatedTimestamp(Long createdTimestamp) { this.createdTimestamp = createdTimestamp; }
    public Long getLastModifiedTimestamp() { return lastModifiedTimestamp; }
    public void setLastModifiedTimestamp(Long lastModifiedTimestamp) { this.lastModifiedTimestamp = lastModifiedTimestamp; }
}
```

FILE: GroupRoleMappingEntity.java | JavaEntity
```java
package Shop;

public class GroupRoleMappingEntity {
    private GroupEntity group;
    private String roleId;

    public GroupEntity getGroup() { return group; }
    public void setGroup(GroupEntity group) { this.group = group; }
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
    private ClientEntity client;
    private ClientScopeEntity clientScope;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getProtocol() { return protocol; }
    public void setProtocol(String protocol) { this.protocol = protocol; }
    public String getProtocolMapper() { return protocolMapper; }
    public void setProtocolMapper(String protocolMapper) { this.protocolMapper = protocolMapper; }
    public ClientEntity getClient() { return client; }
    public void setClient(ClientEntity client) { this.client = client; }
    public ClientScopeEntity getClientScope() { return clientScope; }
    public void setClientScope(ClientScopeEntity clientScope) { this.clientScope = clientScope; }
}
```

FILE: RoleAttributeEntity.java | JavaEntity
```java
package Shop;

public class RoleAttributeEntity {
    private String id;
    private RoleEntity role;
    private String name;
    private String value;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }
    public RoleEntity getRole() { return role; }
    public void setRole(RoleEntity role) { this.role = role; }
}
```

FILE: RoleEntity.java | JavaEntity
```java
package Shop;

import java.util.List;

public class RoleEntity {
    private String id;
    private String name;
    private String description;
    private String realmId;
    private boolean clientRole;
    private String clientId;
    private String clientRealmConstraint;
    private List<RoleAttributeEntity> attributes;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }
    public List<RoleAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(List<RoleAttributeEntity> attributes) { this.attributes = attributes; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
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
    private UserEntity user;
    private String name;
    private String value;
    private byte[] longValueHash;
    private byte[] longValueHashLowerCase;
    private String longValue;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }
    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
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

    public static String NOT_AVAILABLE_PARAM = "#N A#";

    private UserConsentEntity userConsent;
    private String scopeId;
    private String parameter;

    public UserConsentEntity getUserConsent() { return userConsent; }
    public void setUserConsent(UserConsentEntity userConsent) { this.userConsent = userConsent; }
    public String getScopeId() { return scopeId; }
    public void setScopeId(String scopeId) { this.scopeId = scopeId; }
    public String getParameter() { return parameter; }
    public void setParameter(String parameter) { this.parameter = parameter; }
}
```

FILE: UserConsentEntity.java | JavaEntity
```java
package Shop;

import java.util.Collection;

public class UserConsentEntity {
    private String id;
    private UserEntity user;
    private String clientId;
    private String clientStorageProvider;
    private String externalClientId;
    private Collection<UserConsentClientScopeEntity> grantedClientScopes;
    private Long createdDate;
    private Long lastUpdatedDate;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public Collection<UserConsentClientScopeEntity> getGrantedClientScopes() { return grantedClientScopes; }
    public void setGrantedClientScopes(Collection<UserConsentClientScopeEntity> grantedClientScopes) { this.grantedClientScopes = grantedClientScopes; }
    public Long getCreatedDate() { return createdDate; }
    public void setCreatedDate(Long createdDate) { this.createdDate = createdDate; }
    public Long getLastUpdatedDate() { return lastUpdatedDate; }
    public void setLastUpdatedDate(Long lastUpdatedDate) { this.lastUpdatedDate = lastUpdatedDate; }
    public String getClientId() { return clientId; }
    public void setClientId(String clientId) { this.clientId = clientId; }
    public String getClientStorageProvider() { return clientStorageProvider; }
    public void setClientStorageProvider(String clientStorageProvider) { this.clientStorageProvider = clientStorageProvider; }
    public String getExternalClientId() { return externalClientId; }
    public void setExternalClientId(String externalClientId) { this.externalClientId = externalClientId; }
}
```

FILE: UserEntity.java | JavaEntity
```java
package Shop;

import java.util.Collection;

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
    private Collection<UserAttributeEntity> attributes;
    private Collection<UserRequiredActionEntity> requiredActions;
    private Collection<CredentialEntity> credentials;
    private Collection<FederatedIdentityEntity> federatedIdentities;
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
    public String getEmailConstraint() { return emailConstraint; }
    public void setEmailConstraint(String emailConstraint) { this.emailConstraint = emailConstraint; }
    public boolean isEmailVerified() { return emailVerified; }
    public void setEmailVerified(boolean emailVerified) { this.emailVerified = emailVerified; }
    public Collection<UserAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(Collection<UserAttributeEntity> attributes) { this.attributes = attributes; }
    public Collection<UserRequiredActionEntity> getRequiredActions() { return requiredActions; }
    public void setRequiredActions(Collection<UserRequiredActionEntity> requiredActions) { this.requiredActions = requiredActions; }
    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }
    public Collection<CredentialEntity> getCredentials() { return credentials; }
    public void setCredentials(Collection<CredentialEntity> credentials) { this.credentials = credentials; }
    public Collection<FederatedIdentityEntity> getFederatedIdentities() { return federatedIdentities; }
    public void setFederatedIdentities(Collection<FederatedIdentityEntity> federatedIdentities) { this.federatedIdentities = federatedIdentities; }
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
    private UserEntity user;
    private String groupId;
    private String membershipType;

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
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
    private UserEntity user;
    private String action;

    public String getAction() { return action; }
    public void setAction(String action) { this.action = action; }
    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
}
```

FILE: UserRoleMappingEntity.java | JavaEntity
```java
package Shop;

public class UserRoleMappingEntity {
    private UserEntity user;
    private String roleId;

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public String getRoleId() { return roleId; }
    public void setRoleId(String roleId) { this.roleId = roleId; }
}
```

FILE: GetClientByIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientByIdQuery">
  <select id="getClientById" resultType="Shop.ClientEntity">
    SELECT c.ID AS id, c.NAME AS name, c.DESCRIPTION AS description, c.CLIENT_ID AS clientId,
           c.ENABLED AS enabled, c.ALWAYS_DISPLAY_IN_CONSOLE AS alwaysDisplayInConsole, c.SECRET AS secret,
           c.REGISTRATION_TOKEN AS registrationToken, c.CLIENT_AUTHENTICATOR_TYPE AS clientAuthenticatorType,
           c.NOT_BEFORE AS notBefore, c.PUBLIC_CLIENT AS publicClient, c.PROTOCOL AS protocol,
           c.FRONTCHANNEL_LOGOUT AS frontchannelLogout, c.FULL_SCOPE_ALLOWED AS fullScopeAllowed,
           c.REALM_ID AS realmId, c.CREATED_TIMESTAMP AS createdTimestamp,
           c.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp,
           c.SURROGATE_AUTH_REQUIRED AS surrogateAuthRequired, c.ROOT_URL AS rootUrl, c.BASE_URL AS baseUrl,
           c.MANAGEMENT_URL AS managementUrl, c.BEARER_ONLY AS bearerOnly, c.CONSENT_REQUIRED AS consentRequired,
           c.STANDARD_FLOW_ENABLED AS standardFlowEnabled, c.IMPLICIT_FLOW_ENABLED AS implicitFlowEnabled,
           c.DIRECT_ACCESS_GRANTS_ENABLED AS directAccessGrantsEnabled,
           c.SERVICE_ACCOUNTS_ENABLED AS serviceAccountsEnabled,
           c.NODE_REREG_TIMEOUT AS nodeReRegistrationTimeout
    FROM {{schema}}.CLIENT c
    WHERE c.ID = #{id} AND c.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: GetClientByIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetClientByIdQuery {
    List<ClientEntity> getClientById(@Param("id") String id, @Param("realm") String realm);
}
```

FILE: GetAlwaysDisplayInConsoleClientsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAlwaysDisplayInConsoleClientsQuery">
  <select id="getAlwaysDisplayInConsoleClients" resultType="map">
    SELECT c.ID AS id
    FROM {{schema}}.CLIENT c
    WHERE c.ALWAYS_DISPLAY_IN_CONSOLE = 1 AND c.REALM_ID = #{realm}
    ORDER BY c.CLIENT_ID
  </select>
</mapper>
```

FILE: GetAlwaysDisplayInConsoleClientsQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetAlwaysDisplayInConsoleClientsQuery {
    List<Map<String, Object>> getAlwaysDisplayInConsoleClients(@Param("realm") String realm);
}
```

FILE: FindClientIdByClientIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindClientIdByClientIdQuery">
  <select id="findClientIdByClientId" resultType="map">
    SELECT c.ID AS id
    FROM {{schema}}.CLIENT c
    WHERE c.CLIENT_ID = #{clientId} AND c.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: FindClientIdByClientIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface FindClientIdByClientIdQuery {
    List<Map<String, Object>> findClientIdByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```

FILE: FindClientByClientIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindClientByClientIdQuery">
  <select id="findClientByClientId" resultType="Shop.ClientEntity">
    SELECT c.ID AS id, c.NAME AS name, c.DESCRIPTION AS description, c.CLIENT_ID AS clientId,
           c.ENABLED AS enabled, c.ALWAYS_DISPLAY_IN_CONSOLE AS alwaysDisplayInConsole, c.SECRET AS secret,
           c.REGISTRATION_TOKEN AS registrationToken, c.CLIENT_AUTHENTICATOR_TYPE AS clientAuthenticatorType,
           c.NOT_BEFORE AS notBefore, c.PUBLIC_CLIENT AS publicClient, c.PROTOCOL AS protocol,
           c.FRONTCHANNEL_LOGOUT AS frontchannelLogout, c.FULL_SCOPE_ALLOWED AS fullScopeAllowed,
           c.REALM_ID AS realmId, c.CREATED_TIMESTAMP AS createdTimestamp,
           c.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp,
           c.SURROGATE_AUTH_REQUIRED AS surrogateAuthRequired, c.ROOT_URL AS rootUrl, c.BASE_URL AS baseUrl,
           c.MANAGEMENT_URL AS managementUrl, c.BEARER_ONLY AS bearerOnly, c.CONSENT_REQUIRED AS consentRequired,
           c.STANDARD_FLOW_ENABLED AS standardFlowEnabled, c.IMPLICIT_FLOW_ENABLED AS implicitFlowEnabled,
           c.DIRECT_ACCESS_GRANTS_ENABLED AS directAccessGrantsEnabled,
           c.SERVICE_ACCOUNTS_ENABLED AS serviceAccountsEnabled,
           c.NODE_REREG_TIMEOUT AS nodeReRegistrationTimeout
    FROM {{schema}}.CLIENT c
    WHERE c.CLIENT_ID = #{clientId} AND c.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: FindClientByClientIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FindClientByClientIdQuery {
    List<ClientEntity> findClientByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```

FILE: ClientScopeClientMappingIdsByClientQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientScopeClientMappingIdsByClientQuery">
  <select id="clientScopeClientMappingIdsByClient" resultType="map">
    SELECT m.SCOPE_ID AS clientScopeId
    FROM {{schema}}.CLIENT_SCOPE_CLIENT m
    WHERE m.CLIENT_ID = #{clientId} AND m.DEFAULT_SCOPE = #{defaultScope}
  </select>
</mapper>
```

FILE: ClientScopeClientMappingIdsByClientQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface ClientScopeClientMappingIdsByClientQuery {
    List<Map<String, Object>> clientScopeClientMappingIdsByClient(@Param("clientId") String clientId, @Param("defaultScope") boolean defaultScope);
}
```

FILE: GetClientScopeIdsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientScopeIdsQuery">
  <select id="getClientScopeIds" resultType="map">
    SELECT s.ID AS id
    FROM {{schema}}.CLIENT_SCOPE s
    WHERE s.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: GetClientScopeIdsQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetClientScopeIdsQuery {
    List<Map<String, Object>> getClientScopeIds(@Param("realm") String realm);
}
```

FILE: GetClientScopesByProtocolQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientScopesByProtocolQuery">
  <select id="getClientScopesByProtocol" resultType="Shop.ClientScopeEntity">
    SELECT s.ID AS id, s.NAME AS name, s.DESCRIPTION AS description, s.REALM_ID AS realmId, s.PROTOCOL AS protocol
    FROM {{schema}}.CLIENT_SCOPE s
    WHERE s.REALM_ID = #{realm} AND s.PROTOCOL = #{protocol}
  </select>
</mapper>
```

FILE: GetClientScopesByProtocolQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetClientScopesByProtocolQuery {
    List<ClientScopeEntity> getClientScopesByProtocol(@Param("realm") String realm, @Param("protocol") String protocol);
}
```

FILE: CredentialByUserQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CredentialByUserQuery">
  <select id="credentialByUser" resultType="Shop.CredentialEntity">
    SELECT cred.ID AS id, cred.TYPE AS type, cred.USER_LABEL AS userLabel, cred.CREATED_DATE AS createdDate,
           cred.SECRET_DATA AS secretData, cred.CREDENTIAL_DATA AS credentialData, cred.PRIORITY AS priority,
           cred.SALT AS salt, cred.VERSION AS version
    FROM {{schema}}.CREDENTIAL cred
    WHERE EXISTS (SELECT 1 FROM {{schema}}.USER_ENTITY u WHERE cred.USER_ID = u.ID AND u.ID = #{userId})
    ORDER BY cred.PRIORITY
  </select>
</mapper>
```

FILE: CredentialByUserQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface CredentialByUserQuery {
    List<CredentialEntity> credentialByUser(@Param("userId") String userId);
}
```

FILE: FindFederatedIdentityByUserQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindFederatedIdentityByUserQuery">
  <select id="findFederatedIdentityByUser" resultType="Shop.FederatedIdentityEntity">
    SELECT link.REALM_ID AS realmId, link.IDENTITY_PROVIDER AS identityProvider,
           link.FEDERATED_USER_ID AS userId, link.FEDERATED_USERNAME AS userName, link.TOKEN AS token
    FROM {{schema}}.FEDERATED_IDENTITY link
    WHERE link.USER_ID = #{userId}
  </select>
</mapper>
```

FILE: FindFederatedIdentityByUserQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FindFederatedIdentityByUserQuery {
    List<FederatedIdentityEntity> findFederatedIdentityByUser(@Param("userId") String userId);
}
```

FILE: FindFederatedIdentityByUserAndProviderQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindFederatedIdentityByUserAndProviderQuery">
  <select id="findFederatedIdentityByUserAndProvider" resultType="Shop.FederatedIdentityEntity">
    SELECT link.REALM_ID AS realmId, link.IDENTITY_PROVIDER AS identityProvider,
           link.FEDERATED_USER_ID AS userId, link.FEDERATED_USERNAME AS userName, link.TOKEN AS token
    FROM {{schema}}.FEDERATED_IDENTITY link
    WHERE link.USER_ID = #{userId} AND link.IDENTITY_PROVIDER = #{identityProvider}
  </select>
</mapper>
```

FILE: FindFederatedIdentityByUserAndProviderQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FindFederatedIdentityByUserAndProviderQuery {
    List<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(@Param("userId") String userId, @Param("identityProvider") String identityProvider);
}
```

FILE: FindUserByFederatedIdentityAndRealmQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindUserByFederatedIdentityAndRealmQuery">
  <select id="findUserByFederatedIdentityAndRealm" resultType="Shop.UserEntity">
    SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName, u.CREATED_TIMESTAMP AS createdTimestamp,
           u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName, u.EMAIL AS email,
           u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint,
           u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink,
           u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
    FROM {{schema}}.USER_ENTITY u
    WHERE EXISTS (
      SELECT 1 FROM {{schema}}.FEDERATED_IDENTITY link
      WHERE link.USER_ID = u.ID AND link.REALM_ID = #{realmId}
        AND link.IDENTITY_PROVIDER = #{identityProvider} AND link.FEDERATED_USER_ID = #{userId})
  </select>
</mapper>
```

FILE: FindUserByFederatedIdentityAndRealmQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FindUserByFederatedIdentityAndRealmQuery {
    List<UserEntity> findUserByFederatedIdentityAndRealm(@Param("realmId") String realmId, @Param("identityProvider") String identityProvider, @Param("userId") String userId);
}
```

FILE: GetGroupAttributesByNameAndValueQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetGroupAttributesByNameAndValueQuery">
  <select id="getGroupAttributesByNameAndValue" resultType="Shop.GroupAttributeEntity">
    SELECT attr.ID AS id, attr.NAME AS name, attr.VALUE AS value
    FROM {{schema}}.GROUP_ATTRIBUTE attr
    WHERE attr.NAME = #{name} AND attr.VALUE = #{value}
  </select>
</mapper>
```

FILE: GetGroupAttributesByNameAndValueQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetGroupAttributesByNameAndValueQuery {
    List<GroupAttributeEntity> getGroupAttributesByNameAndValue(@Param("name") String name, @Param("value") String value);
}
```

FILE: GetGroupIdsByParentQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetGroupIdsByParentQuery">
  <select id="getGroupIdsByParent" resultType="map">
    SELECT g.ID AS id
    FROM {{schema}}.KEYCLOAK_GROUP g
    WHERE g.REALM_ID = #{realm} AND g.TYPE = 0 AND g.PARENT_GROUP = #{parent}
    ORDER BY g.NAME ASC
  </select>
</mapper>
```

FILE: GetGroupIdsByParentQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetGroupIdsByParentQuery {
    List<Map<String, Object>> getGroupIdsByParent(@Param("realm") String realm, @Param("parent") String parent);
}
```

FILE: GetChildGroupIdsByParentIdsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetChildGroupIdsByParentIdsQuery">
  <select id="getChildGroupIdsByParentIds" resultType="map">
    SELECT g.ID AS id
    FROM {{schema}}.KEYCLOAK_GROUP g
    WHERE g.REALM_ID = #{realm} AND g.TYPE = 0 AND g.PARENT_GROUP IN
    <foreach collection="parentIds" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: GetChildGroupIdsByParentIdsQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetChildGroupIdsByParentIdsQuery {
    List<Map<String, Object>> getChildGroupIdsByParentIds(@Param("realm") String realm, @Param("parentIds") List<String> parentIds);
}
```

FILE: GroupHasRoleQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupHasRoleQuery">
  <select id="groupHasRole" resultType="Shop.GroupRoleMappingEntity">
    SELECT m.ROLE_ID AS roleId
    FROM {{schema}}.GROUP_ROLE_MAPPING m
    WHERE m.GROUP_ID = #{groupId} AND m.ROLE_ID = #{roleId}
  </select>
</mapper>
```

FILE: GroupHasRoleQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GroupHasRoleQuery {
    List<GroupRoleMappingEntity> groupHasRole(@Param("groupId") String groupId, @Param("roleId") String roleId);
}
```

FILE: GroupRoleMappingsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupRoleMappingsQuery">
  <select id="groupRoleMappings" resultType="Shop.GroupRoleMappingEntity">
    SELECT m.ROLE_ID AS roleId
    FROM {{schema}}.GROUP_ROLE_MAPPING m
    WHERE m.GROUP_ID = #{groupId}
  </select>
</mapper>
```

FILE: GroupRoleMappingsQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingsQuery {
    List<GroupRoleMappingEntity> groupRoleMappings(@Param("groupId") String groupId);
}
```

FILE: GroupRoleMappingIdsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupRoleMappingIdsQuery">
  <select id="groupRoleMappingIds" resultType="map">
    SELECT m.ROLE_ID AS roleId
    FROM {{schema}}.GROUP_ROLE_MAPPING m
    WHERE m.GROUP_ID = #{groupId}
  </select>
</mapper>
```

FILE: GroupRoleMappingIdsQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingIdsQuery {
    List<Map<String, Object>> groupRoleMappingIds(@Param("groupId") String groupId);
}
```

FILE: GetClientRolesQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientRolesQuery">
  <select id="getClientRoles" resultType="Shop.RoleEntity">
    SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId,
           r.CLIENT_ROLE AS clientRole, r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM {{schema}}.KEYCLOAK_ROLE r
    WHERE r.CLIENT = #{client}
    ORDER BY r.NAME
  </select>
</mapper>
```

FILE: GetClientRolesQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetClientRolesQuery {
    List<RoleEntity> getClientRoles(@Param("client") String client);
}
```

FILE: GetClientRoleIdsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientRoleIdsQuery">
  <select id="getClientRoleIds" resultType="map">
    SELECT r.ID AS id
    FROM {{schema}}.KEYCLOAK_ROLE r
    WHERE r.CLIENT = #{client}
  </select>
</mapper>
```

FILE: GetClientRoleIdsQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetClientRoleIdsQuery {
    List<Map<String, Object>> getClientRoleIds(@Param("client") String client);
}
```

FILE: GetClientRoleByNameQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientRoleByNameQuery">
  <select id="getClientRoleByName" resultType="Shop.RoleEntity">
    SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId,
           r.CLIENT_ROLE AS clientRole, r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM {{schema}}.KEYCLOAK_ROLE r
    WHERE r.NAME = #{name} AND r.CLIENT = #{client}
  </select>
</mapper>
```

FILE: GetClientRoleByNameQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetClientRoleByNameQuery {
    List<RoleEntity> getClientRoleByName(@Param("name") String name, @Param("client") String client);
}
```

FILE: GetClientRoleIdByNameQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientRoleIdByNameQuery">
  <select id="getClientRoleIdByName" resultType="map">
    SELECT r.ID AS id
    FROM {{schema}}.KEYCLOAK_ROLE r
    WHERE r.NAME = #{name} AND r.CLIENT = #{client}
  </select>
</mapper>
```

FILE: GetClientRoleIdByNameQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetClientRoleIdByNameQuery {
    List<Map<String, Object>> getClientRoleIdByName(@Param("name") String name, @Param("client") String client);
}
```

FILE: SearchForClientRolesQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.SearchForClientRolesQuery">
  <select id="searchForClientRoles" resultType="Shop.RoleEntity">
    SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId,
           r.CLIENT_ROLE AS clientRole, r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM {{schema}}.KEYCLOAK_ROLE r
    WHERE r.CLIENT = #{client}
      AND (LOWER(r.NAME) LIKE #{search} OR LOWER(r.DESCRIPTION) LIKE #{search})
    ORDER BY r.NAME
  </select>
</mapper>
```

FILE: SearchForClientRolesQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface SearchForClientRolesQuery {
    List<RoleEntity> searchForClientRoles(@Param("client") String client, @Param("search") String search);
}
```

FILE: GetRealmRolesQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmRolesQuery">
  <select id="getRealmRoles" resultType="Shop.RoleEntity">
    SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId,
           r.CLIENT_ROLE AS clientRole, r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM {{schema}}.KEYCLOAK_ROLE r
    WHERE r.CLIENT_ROLE = 0 AND r.REALM_ID = #{realm}
    ORDER BY r.NAME
  </select>
</mapper>
```

FILE: GetRealmRolesQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmRolesQuery {
    List<RoleEntity> getRealmRoles(@Param("realm") String realm);
}
```

FILE: GetRealmRoleIdsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmRoleIdsQuery">
  <select id="getRealmRoleIds" resultType="map">
    SELECT r.ID AS id
    FROM {{schema}}.KEYCLOAK_ROLE r
    WHERE r.CLIENT_ROLE = 0 AND r.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: GetRealmRoleIdsQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetRealmRoleIdsQuery {
    List<Map<String, Object>> getRealmRoleIds(@Param("realm") String realm);
}
```

FILE: GetRealmRoleByNameQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmRoleByNameQuery">
  <select id="getRealmRoleByName" resultType="Shop.RoleEntity">
    SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId,
           r.CLIENT_ROLE AS clientRole, r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM {{schema}}.KEYCLOAK_ROLE r
    WHERE r.CLIENT_ROLE = 0 AND r.NAME = #{name} AND r.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: GetRealmRoleByNameQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmRoleByNameQuery {
    List<RoleEntity> getRealmRoleByName(@Param("name") String name, @Param("realm") String realm);
}
```

FILE: GetRealmRoleIdByNameQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmRoleIdByNameQuery">
  <select id="getRealmRoleIdByName" resultType="map">
    SELECT r.ID AS id
    FROM {{schema}}.KEYCLOAK_ROLE r
    WHERE r.CLIENT_ROLE = 0 AND r.NAME = #{name} AND r.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: GetRealmRoleIdByNameQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetRealmRoleIdByNameQuery {
    List<Map<String, Object>> getRealmRoleIdByName(@Param("name") String name, @Param("realm") String realm);
}
```

FILE: SearchForRealmRolesQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.SearchForRealmRolesQuery">
  <select id="searchForRealmRoles" resultType="Shop.RoleEntity">
    SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId,
           r.CLIENT_ROLE AS clientRole, r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM {{schema}}.KEYCLOAK_ROLE r
    WHERE r.CLIENT_ROLE = 0 AND r.REALM_ID = #{realm}
      AND (LOWER(r.NAME) LIKE #{search} OR LOWER(r.DESCRIPTION) LIKE #{search})
    ORDER BY r.NAME
  </select>
</mapper>
```

FILE: SearchForRealmRolesQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface SearchForRealmRolesQuery {
    List<RoleEntity> searchForRealmRoles(@Param("realm") String realm, @Param("search") String search);
}
```

FILE: GetRoleIdsFromIdListQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRoleIdsFromIdListQuery">
  <select id="getRoleIdsFromIdList" resultType="map">
    SELECT r.ID AS id
    FROM {{schema}}.KEYCLOAK_ROLE r
    WHERE r.REALM_ID = #{realm} AND r.ID IN
    <foreach collection="ids" item="item" open="(" separator="," close=")">#{item}</foreach>
    ORDER BY r.NAME ASC
  </select>
</mapper>
```

FILE: GetRoleIdsFromIdListQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetRoleIdsFromIdListQuery {
    List<Map<String, Object>> getRoleIdsFromIdList(@Param("realm") String realm, @Param("ids") List<String> ids);
}
```

FILE: GetRoleIdsByNameContainingFromIdListQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRoleIdsByNameContainingFromIdListQuery">
  <select id="getRoleIdsByNameContainingFromIdList" resultType="map">
    SELECT r.ID AS id
    FROM {{schema}}.KEYCLOAK_ROLE r
    WHERE r.REALM_ID = #{realm}
      AND LOWER(r.NAME) LIKE LOWER(CONCAT('%', #{search}, '%'))
      AND r.ID IN
    <foreach collection="ids" item="item" open="(" separator="," close=")">#{item}</foreach>
    ORDER BY r.NAME ASC
  </select>
</mapper>
```

FILE: GetRoleIdsByNameContainingFromIdListQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetRoleIdsByNameContainingFromIdListQuery {
    List<Map<String, Object>> getRoleIdsByNameContainingFromIdList(@Param("realm") String realm, @Param("search") String search, @Param("ids") List<String> ids);
}
```

FILE: GetChildRolesQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetChildRolesQuery">
  <select id="getChildRoles" resultType="Shop.RoleEntity">
    SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId,
           r.CLIENT_ROLE AS clientRole, r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM {{schema}}.KEYCLOAK_ROLE r
    INNER JOIN {{schema}}.COMPOSITE_ROLE c ON r.ID = c.CHILD_ROLE
    WHERE c.COMPOSITE = #{parentRoleId}
  </select>
</mapper>
```

FILE: GetChildRolesQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetChildRolesQuery {
    List<RoleEntity> getChildRoles(@Param("parentRoleId") String parentRoleId);
}
```

FILE: GetChildRolesFromParentIdsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetChildRolesFromParentIdsQuery">
  <select id="getChildRolesFromParentIds" resultType="Shop.RoleEntity">
    SELECT DISTINCT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId,
           r.CLIENT_ROLE AS clientRole, r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM {{schema}}.KEYCLOAK_ROLE r
    INNER JOIN {{schema}}.COMPOSITE_ROLE c ON r.ID = c.CHILD_ROLE
    WHERE c.COMPOSITE IN
    <foreach collection="parentRoleIds" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: GetChildRolesFromParentIdsQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetChildRolesFromParentIdsQuery {
    List<RoleEntity> getChildRolesFromParentIds(@Param("parentRoleIds") List<String> parentRoleIds);
}
```

FILE: UserConsentByUserAndClientQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserConsentByUserAndClientQuery">
  <select id="userConsentByUserAndClient" resultType="Shop.UserConsentEntity">
    SELECT consent.ID AS id, consent.CLIENT_ID AS clientId, consent.CLIENT_STORAGE_PROVIDER AS clientStorageProvider,
           consent.EXTERNAL_CLIENT_ID AS externalClientId, consent.CREATED_DATE AS createdDate,
           consent.LAST_UPDATED_DATE AS lastUpdatedDate
    FROM {{schema}}.USER_CONSENT consent
    WHERE consent.USER_ID = #{userId} AND consent.CLIENT_ID = #{clientId}
  </select>
</mapper>
```

FILE: UserConsentByUserAndClientQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserConsentByUserAndClientQuery {
    List<UserConsentEntity> userConsentByUserAndClient(@Param("userId") String userId, @Param("clientId") String clientId);
}
```

FILE: UserConsentByUserAndExternalClientQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserConsentByUserAndExternalClientQuery">
  <select id="userConsentByUserAndExternalClient" resultType="Shop.UserConsentEntity">
    SELECT consent.ID AS id, consent.CLIENT_ID AS clientId, consent.CLIENT_STORAGE_PROVIDER AS clientStorageProvider,
           consent.EXTERNAL_CLIENT_ID AS externalClientId, consent.CREATED_DATE AS createdDate,
           consent.LAST_UPDATED_DATE AS lastUpdatedDate
    FROM {{schema}}.USER_CONSENT consent
    WHERE consent.USER_ID = #{userId}
      AND consent.CLIENT_STORAGE_PROVIDER = #{clientStorageProvider}
      AND consent.EXTERNAL_CLIENT_ID = #{externalClientId}
  </select>
</mapper>
```

FILE: UserConsentByUserAndExternalClientQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserConsentByUserAndExternalClientQuery {
    List<UserConsentEntity> userConsentByUserAndExternalClient(@Param("userId") String userId, @Param("clientStorageProvider") String clientStorageProvider, @Param("externalClientId") String externalClientId);
}
```

FILE: UserConsentsByUserQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserConsentsByUserQuery">
  <select id="userConsentsByUser" resultType="Shop.UserConsentEntity">
    SELECT consent.ID AS id, consent.CLIENT_ID AS clientId, consent.CLIENT_STORAGE_PROVIDER AS clientStorageProvider,
           consent.EXTERNAL_CLIENT_ID AS externalClientId, consent.CREATED_DATE AS createdDate,
           consent.LAST_UPDATED_DATE AS lastUpdatedDate
    FROM {{schema}}.USER_CONSENT consent
    WHERE consent.USER_ID = #{userId}
  </select>
</mapper>
```

FILE: UserConsentsByUserQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserConsentsByUserQuery {
    List<UserConsentEntity> userConsentsByUser(@Param("userId") String userId);
}
```

FILE: GetRealmUserByUsernameQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUserByUsernameQuery">
  <select id="getRealmUserByUsername" resultType="Shop.UserEntity">
    SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName, u.CREATED_TIMESTAMP AS createdTimestamp,
           u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName, u.EMAIL AS email,
           u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint,
           u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink,
           u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
    FROM {{schema}}.USER_ENTITY u
    WHERE u.USERNAME = #{username} AND u.REALM_ID = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUserByUsernameQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByUsernameQuery {
    List<UserEntity> getRealmUserByUsername(@Param("username") String username, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByEmailQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUserByEmailQuery">
  <select id="getRealmUserByEmail" resultType="Shop.UserEntity">
    SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName, u.CREATED_TIMESTAMP AS createdTimestamp,
           u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName, u.EMAIL AS email,
           u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint,
           u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink,
           u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
    FROM {{schema}}.USER_ENTITY u
    WHERE u.EMAIL = #{email} AND u.REALM_ID = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUserByEmailQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByEmailQuery {
    List<UserEntity> getRealmUserByEmail(@Param("email") String email, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByLastNameQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUserByLastNameQuery">
  <select id="getRealmUserByLastName" resultType="Shop.UserEntity">
    SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName, u.CREATED_TIMESTAMP AS createdTimestamp,
           u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName, u.EMAIL AS email,
           u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint,
           u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink,
           u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
    FROM {{schema}}.USER_ENTITY u
    WHERE u.LAST_NAME = #{lastName} AND u.REALM_ID = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUserByLastNameQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByLastNameQuery {
    List<UserEntity> getRealmUserByLastName(@Param("lastName") String lastName, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByFirstLastNameQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUserByFirstLastNameQuery">
  <select id="getRealmUserByFirstLastName" resultType="Shop.UserEntity">
    SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName, u.CREATED_TIMESTAMP AS createdTimestamp,
           u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName, u.EMAIL AS email,
           u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint,
           u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink,
           u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
    FROM {{schema}}.USER_ENTITY u
    WHERE u.FIRST_NAME = #{first} AND u.LAST_NAME = #{last} AND u.REALM_ID = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUserByFirstLastNameQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByFirstLastNameQuery {
    List<UserEntity> getRealmUserByFirstLastName(@Param("first") String first, @Param("last") String last, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByServiceAccountQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUserByServiceAccountQuery">
  <select id="getRealmUserByServiceAccount" resultType="Shop.UserEntity">
    SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName, u.CREATED_TIMESTAMP AS createdTimestamp,
           u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName, u.EMAIL AS email,
           u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint,
           u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink,
           u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
    FROM {{schema}}.USER_ENTITY u
    WHERE u.SERVICE_ACCOUNT_CLIENT_LINK = #{clientInternalId} AND u.REALM_ID = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUserByServiceAccountQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByServiceAccountQuery {
    List<UserEntity> getRealmUserByServiceAccount(@Param("clientInternalId") String clientInternalId, @Param("realmId") String realmId);
}
```

FILE: GetRealmUsersByAttributeNameAndValueQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUsersByAttributeNameAndValueQuery">
  <select id="getRealmUsersByAttributeNameAndValue" resultType="Shop.UserEntity">
    SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName, u.CREATED_TIMESTAMP AS createdTimestamp,
           u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName, u.EMAIL AS email,
           u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint,
           u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink,
           u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
    FROM {{schema}}.USER_ENTITY u
    INNER JOIN {{schema}}.USER_ATTRIBUTE attr ON attr.USER_ID = u.ID
    WHERE u.REALM_ID = #{realmId} AND attr.NAME = #{name} AND attr.VALUE = #{value}
  </select>
</mapper>
```

FILE: GetRealmUsersByAttributeNameAndValueQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUsersByAttributeNameAndValueQuery {
    List<UserEntity> getRealmUsersByAttributeNameAndValue(@Param("realmId") String realmId, @Param("name") String name, @Param("value") String value);
}
```

FILE: GetRealmUsersByAttributeNameAndLongValueQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUsersByAttributeNameAndLongValueQuery">
  <select id="getRealmUsersByAttributeNameAndLongValue" resultType="Shop.UserEntity">
    SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName, u.CREATED_TIMESTAMP AS createdTimestamp,
           u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName, u.EMAIL AS email,
           u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint,
           u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink,
           u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
    FROM {{schema}}.USER_ENTITY u
    INNER JOIN {{schema}}.USER_ATTRIBUTE attr ON attr.USER_ID = u.ID
    WHERE u.REALM_ID = #{realmId} AND attr.NAME = #{name} AND attr.LONG_VALUE_HASH = #{longValueHash}
  </select>
</mapper>
```

FILE: GetRealmUsersByAttributeNameAndLongValueQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUsersByAttributeNameAndLongValueQuery {
    List<UserEntity> getRealmUsersByAttributeNameAndLongValue(@Param("realmId") String realmId, @Param("name") String name, @Param("longValueHash") byte[] longValueHash);
}
```

FILE: UserMemberOfQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserMemberOfQuery">
  <select id="userMemberOf" resultType="Shop.UserGroupMembershipEntity">
    SELECT m.GROUP_ID AS groupId, m.MEMBERSHIP_TYPE AS membershipType
    FROM {{schema}}.USER_GROUP_MEMBERSHIP m
    WHERE m.USER_ID = #{userId} AND m.GROUP_ID = #{groupId}
  </select>
</mapper>
```

FILE: UserMemberOfQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserMemberOfQuery {
    List<UserGroupMembershipEntity> userMemberOf(@Param("userId") String userId, @Param("groupId") String groupId);
}
```

FILE: UserGroupMembershipQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserGroupMembershipQuery">
  <select id="userGroupMembership" resultType="Shop.UserGroupMembershipEntity">
    SELECT m.GROUP_ID AS groupId, m.MEMBERSHIP_TYPE AS membershipType
    FROM {{schema}}.USER_GROUP_MEMBERSHIP m
    WHERE m.USER_ID = #{userId}
  </select>
</mapper>
```

FILE: UserGroupMembershipQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserGroupMembershipQuery {
    List<UserGroupMembershipEntity> userGroupMembership(@Param("userId") String userId);
}
```

FILE: UserCountInGroupsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserCountInGroupsQuery">
  <select id="userCountInGroups" resultType="map">
    SELECT COUNT(m.USER_ID) AS userCount
    FROM {{schema}}.USER_GROUP_MEMBERSHIP m
    INNER JOIN {{schema}}.USER_ENTITY u ON u.ID = m.USER_ID
    WHERE u.REALM_ID = #{realmId} AND m.GROUP_ID IN
    <foreach collection="groupIds" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: UserCountInGroupsQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface UserCountInGroupsQuery {
    List<Map<String, Object>> userCountInGroups(@Param("realmId") String realmId, @Param("groupIds") List<String> groupIds);
}
```

FILE: UserHasRoleQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserHasRoleQuery">
  <select id="userHasRole" resultType="Shop.UserRoleMappingEntity">
    SELECT m.ROLE_ID AS roleId
    FROM {{schema}}.USER_ROLE_MAPPING m
    WHERE m.USER_ID = #{userId} AND m.ROLE_ID = #{roleId}
  </select>
</mapper>
```

FILE: UserHasRoleQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserHasRoleQuery {
    List<UserRoleMappingEntity> userHasRole(@Param("userId") String userId, @Param("roleId") String roleId);
}
```

FILE: UserRoleMappingsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserRoleMappingsQuery">
  <select id="userRoleMappings" resultType="Shop.UserRoleMappingEntity">
    SELECT m.ROLE_ID AS roleId
    FROM {{schema}}.USER_ROLE_MAPPING m
    WHERE m.USER_ID = #{userId}
  </select>
</mapper>
```

FILE: UserRoleMappingsQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingsQuery {
    List<UserRoleMappingEntity> userRoleMappings(@Param("userId") String userId);
}
```

FILE: UserRoleMappingIdsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserRoleMappingIdsQuery">
  <select id="userRoleMappingIds" resultType="map">
    SELECT m.ROLE_ID AS roleId
    FROM {{schema}}.USER_ROLE_MAPPING m
    WHERE m.USER_ID = #{userId}
  </select>
</mapper>
```

FILE: UserRoleMappingIdsQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingIdsQuery {
    List<Map<String, Object>> userRoleMappingIds(@Param("userId") String userId);
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in this context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Schema placeholder {{schema}} is written before every table name in every SQL text; no annotations are used, so no table annotation carries it.",
    "Only read-only named queries are translated: 47 queries in 13 entity inputs. Queries the input excerpt marks as bulk delete/update/insert are left out, and so is the commented-out getAllRedirectUrisOfEnabledClients. Entities with no read query (ClientAttributeEntity, ClientScopeAttributeEntity, ClientScopeRoleMappingEntity, CompositeRoleEntity, ProtocolMapperEntity, RoleAttributeEntity, UserAttributeEntity, UserConsentClientScopeEntity, UserRequiredActionEntity) get a domain class and no mapper.",
    "Each query has its own mapper, named <QueryName capitalized>Query (namespace Shop.<Name>Query, one interface Shop.<Name>Query, one XML file). The statement id is the query name, which is also the method name.",
    "Entity results use resultType set to the domain class; every selected column is aliased to the exact Java property name, because MyBatis does not map underscored column names to camel-case properties without configuration.",
    "Projections (select of one column, count) use resultType map and return List<Map<String, Object>>; the alias is the property name of the source projection (id, roleId, clientScopeId, userCount).",
    "Association foreign-key columns (USER_ID, GROUP_ID as an association, COMPOSITE, CHILD_ROLE, etc.) are not selected in entity results. With resultType, MyBatis cannot fill a nested association such as user.id, so the association property stays null. The set of rows returned is the same, but the entity objects of these queries do not carry the association. Scalar foreign keys that are not associations (e.g. GROUP_ROLE_MAPPING.ROLE_ID, USER_GROUP_MEMBERSHIP.GROUP_ID) are selected.",
    "The rewritten queries of the input (credentialByUser, findFederatedIdentityByUser, findFederatedIdentityByUserAndProvider, findUserByFederatedIdentityAndRealm, groupHasRole, groupRoleMappings, groupRoleMappingIds, userHasRole, userRoleMappings, userRoleMappingIds, userMemberOf, userGroupMembership, userCountInGroups) are translated in their rewritten form, with the key column in place of the association. userCountInGroups counts USER_ID, and its path m.user.realmId becomes an inner join to USER_ENTITY.",
    "JPQL path expressions through associations are translated to joins or EXISTS: consent.user.id to USER_ID, c.childRole.id to CHILD_ROLE, c.parentRole.id to COMPOSITE, u.attributes to an inner join on USER_ATTRIBUTE.USER_ID.",
    "Boolean literals become bit comparisons: = true is = 1, = false is = 0. Boolean parameters are passed as Java boolean.",
    "Parameter Java types: String for string columns and ids; boolean for defaultScope; List<String> for the 'in :x' lists (rendered with a foreach, so an empty list would produce invalid SQL, which the input's JPQL would also reject); byte[] for longValueHash.",
    "Where a query has the same parameter named twice or in different order, the parameters are listed in order of first appearance in the source query.",
    "Domain classes: one public class per file in package Shop, private fields, one getter and setter per field, no annotations, no equals/hashCode. Nested Key classes of the IdClass entities are not translated, because MyBatis does not use composite key classes.",
    "Logic of the input is removed from domain classes: Time.currentTimeMillis, KeycloakModelUtils.generateId, JpaHashUtils and lazy-initialising getters are not used; plain accessors are generated. UserEntity.setEmail(email, allowDuplicate) is replaced by setEmail(email). RoleEntity.setRealmId/setClientId no longer also set clientRealmConstraint. UserAttributeEntity.setValue/getValue no longer split long values.",
    "ClientEntity.setScopeMapping of the input is written as setScopeMappingIds, so that the property has a setter matching its getter.",
    "UserConsentClientScopeEntity.getParameter returns String (the input returns Optional<String>), and UserGroupMembershipEntity.getMembershipType returns String (the input returns the MembershipType enum, which is outside the translated files).",
    "CredentialEntity keeps the salt field as byte[] and version as int, as the input has them. The deprecated annotations are dropped.",
    "The JPQL bulk-free projections count and distinct are translated as T-SQL COUNT and SELECT DISTINCT; the DISTINCT on the role row uses only nvarchar/bit/bigint-free columns, so it is valid on SQL Server.",
    "T-SQL specifics: CONCAT for the search pattern (SQL Server 2012 or later); LOWER and LIKE for the case-insensitive searches as in the input; ORDER BY columns that are not in the projection are used only where the projection is not DISTINCT.",
    "Mapper DOCTYPE uses the public MyBatis 3.0 mapper DTD identifier; the caller's MyBatis resolves it from its own bundled copy.",
    "Table aliases avoid the words group and role; a table alias named link or attr is used for FEDERATED_IDENTITY and USER_ATTRIBUTE.",
    "Statements whose entity result has an unmapped column type (CREDENTIAL.SALT varbinary) map to byte[] via MyBatis's built-in type handler.",
    "The caller's Java compiler and the MyBatis version 3.5.19 accept @Param on each parameter, the List<...> return types and the Map<String, Object> rows; no other annotation is used in the Java interfaces.",
    "No tool, search, file access or code execution was used. No memory, custom instruction, project or uploaded file was used."
  ]
}
```