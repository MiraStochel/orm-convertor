FILE: ClientAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public Collection<ProtocolMapperEntity> getProtocolMappers() { return protocolMappers; }
    public void setProtocolMappers(Collection<ProtocolMapperEntity> protocolMappers) { this.protocolMappers = protocolMappers; }
    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }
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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

public class CompositeRoleEntity {
    private RoleEntity parentRole;
    private RoleEntity childRole;

    public CompositeRoleEntity() {
    }

    public CompositeRoleEntity(RoleEntity parentRole, RoleEntity childRole) {
        this.parentRole = parentRole;
        this.childRole = childRole;
    }

    public RoleEntity getParentRole() { return parentRole; }
    public void setParentRole(RoleEntity parentRole) { this.parentRole = parentRole; }
    public RoleEntity getChildRole() { return childRole; }
    public void setChildRole(RoleEntity childRole) { this.childRole = childRole; }
}
```

FILE: CredentialEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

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
    public Long getCreatedDate() { return createdDate; }
    public void setCreatedDate(Long createdDate) { this.createdDate = createdDate; }
    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

public class GroupAttributeEntity {
    private String id;
    private GroupEntity group;
    private String name;
    private String value;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

import java.util.Collection;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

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
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientByIdQuery">
  <select id="getClientById" resultType="org.keycloak.models.jpa.entities.ClientEntity">
    SELECT c.ID AS id, c.NAME AS name, c.DESCRIPTION AS description, c.CLIENT_ID AS clientId, c.ENABLED AS enabled,
           c.ALWAYS_DISPLAY_IN_CONSOLE AS alwaysDisplayInConsole, c.SECRET AS secret, c.REGISTRATION_TOKEN AS registrationToken,
           c.CLIENT_AUTHENTICATOR_TYPE AS clientAuthenticatorType, c.NOT_BEFORE AS notBefore, c.PUBLIC_CLIENT AS publicClient,
           c.PROTOCOL AS protocol, c.FRONTCHANNEL_LOGOUT AS frontchannelLogout, c.FULL_SCOPE_ALLOWED AS fullScopeAllowed,
           c.REALM_ID AS realmId, c.CREATED_TIMESTAMP AS createdTimestamp, c.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp,
           c.SURROGATE_AUTH_REQUIRED AS surrogateAuthRequired, c.ROOT_URL AS rootUrl, c.BASE_URL AS baseUrl,
           c.MANAGEMENT_URL AS managementUrl, c.BEARER_ONLY AS bearerOnly, c.CONSENT_REQUIRED AS consentRequired,
           c.STANDARD_FLOW_ENABLED AS standardFlowEnabled, c.IMPLICIT_FLOW_ENABLED AS implicitFlowEnabled,
           c.DIRECT_ACCESS_GRANTS_ENABLED AS directAccessGrantsEnabled, c.SERVICE_ACCOUNTS_ENABLED AS serviceAccountsEnabled,
           c.NODE_REREG_TIMEOUT AS nodeReRegistrationTimeout
    FROM [{{schema}}].[CLIENT] c
    WHERE c.ID = #{id} AND c.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: GetAlwaysDisplayInConsoleClientsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetAlwaysDisplayInConsoleClientsQuery">
  <select id="getAlwaysDisplayInConsoleClients" resultType="map">
    SELECT c.ID AS id
    FROM [{{schema}}].[CLIENT] c
    WHERE c.ALWAYS_DISPLAY_IN_CONSOLE = 1 AND c.REALM_ID = #{realm}
    ORDER BY c.CLIENT_ID
  </select>
</mapper>
```

FILE: FindClientIdByClientIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindClientIdByClientIdQuery">
  <select id="findClientIdByClientId" resultType="map">
    SELECT c.ID AS id
    FROM [{{schema}}].[CLIENT] c
    WHERE c.CLIENT_ID = #{clientId} AND c.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: FindClientByClientIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindClientByClientIdQuery">
  <select id="findClientByClientId" resultType="org.keycloak.models.jpa.entities.ClientEntity">
    SELECT c.ID AS id, c.NAME AS name, c.DESCRIPTION AS description, c.CLIENT_ID AS clientId, c.ENABLED AS enabled,
           c.ALWAYS_DISPLAY_IN_CONSOLE AS alwaysDisplayInConsole, c.SECRET AS secret, c.REGISTRATION_TOKEN AS registrationToken,
           c.CLIENT_AUTHENTICATOR_TYPE AS clientAuthenticatorType, c.NOT_BEFORE AS notBefore, c.PUBLIC_CLIENT AS publicClient,
           c.PROTOCOL AS protocol, c.FRONTCHANNEL_LOGOUT AS frontchannelLogout, c.FULL_SCOPE_ALLOWED AS fullScopeAllowed,
           c.REALM_ID AS realmId, c.CREATED_TIMESTAMP AS createdTimestamp, c.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp,
           c.SURROGATE_AUTH_REQUIRED AS surrogateAuthRequired, c.ROOT_URL AS rootUrl, c.BASE_URL AS baseUrl,
           c.MANAGEMENT_URL AS managementUrl, c.BEARER_ONLY AS bearerOnly, c.CONSENT_REQUIRED AS consentRequired,
           c.STANDARD_FLOW_ENABLED AS standardFlowEnabled, c.IMPLICIT_FLOW_ENABLED AS implicitFlowEnabled,
           c.DIRECT_ACCESS_GRANTS_ENABLED AS directAccessGrantsEnabled, c.SERVICE_ACCOUNTS_ENABLED AS serviceAccountsEnabled,
           c.NODE_REREG_TIMEOUT AS nodeReRegistrationTimeout
    FROM [{{schema}}].[CLIENT] c
    WHERE c.CLIENT_ID = #{clientId} AND c.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: ClientScopeClientMappingIdsByClientQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.ClientScopeClientMappingIdsByClientQuery">
  <select id="clientScopeClientMappingIdsByClient" resultType="map">
    SELECT m.SCOPE_ID AS clientScopeId
    FROM [{{schema}}].[CLIENT_SCOPE_CLIENT] m
    WHERE m.CLIENT_ID = #{clientId} AND m.DEFAULT_SCOPE = #{defaultScope}
  </select>
</mapper>
```

FILE: GetClientScopeIdsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientScopeIdsQuery">
  <select id="getClientScopeIds" resultType="map">
    SELECT s.ID AS id
    FROM [{{schema}}].[CLIENT_SCOPE] s
    WHERE s.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: GetClientScopesByProtocolQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientScopesByProtocolQuery">
  <select id="getClientScopesByProtocol" resultType="org.keycloak.models.jpa.entities.ClientScopeEntity">
    SELECT s.ID AS id, s.NAME AS name, s.DESCRIPTION AS description, s.PROTOCOL AS protocol, s.REALM_ID AS realmId
    FROM [{{schema}}].[CLIENT_SCOPE] s
    WHERE s.REALM_ID = #{realm} AND s.PROTOCOL = #{protocol}
  </select>
</mapper>
```

FILE: CredentialByUserQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.CredentialByUserQuery">
  <select id="credentialByUser" resultType="org.keycloak.models.jpa.entities.CredentialEntity">
    SELECT cred.ID AS id, cred.TYPE AS type, cred.USER_LABEL AS userLabel, cred.CREATED_DATE AS createdDate,
           cred.SECRET_DATA AS secretData, cred.CREDENTIAL_DATA AS credentialData, cred.PRIORITY AS priority,
           cred.SALT AS salt, cred.VERSION AS version
    FROM [{{schema}}].[CREDENTIAL] cred
    WHERE EXISTS (SELECT 1 FROM [{{schema}}].[USER_ENTITY] u WHERE cred.USER_ID = u.ID AND u.ID = #{userId})
    ORDER BY cred.PRIORITY
  </select>
</mapper>
```

FILE: FindFederatedIdentityByUserQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindFederatedIdentityByUserQuery">
  <select id="findFederatedIdentityByUser" resultType="org.keycloak.models.jpa.entities.FederatedIdentityEntity">
    SELECT fi.IDENTITY_PROVIDER AS identityProvider, fi.REALM_ID AS realmId, fi.FEDERATED_USER_ID AS userId,
           fi.FEDERATED_USERNAME AS userName, fi.TOKEN AS token
    FROM [{{schema}}].[FEDERATED_IDENTITY] fi
    WHERE fi.USER_ID = #{userId}
  </select>
</mapper>
```

FILE: FindFederatedIdentityByUserAndProviderQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindFederatedIdentityByUserAndProviderQuery">
  <select id="findFederatedIdentityByUserAndProvider" resultType="org.keycloak.models.jpa.entities.FederatedIdentityEntity">
    SELECT fi.IDENTITY_PROVIDER AS identityProvider, fi.REALM_ID AS realmId, fi.FEDERATED_USER_ID AS userId,
           fi.FEDERATED_USERNAME AS userName, fi.TOKEN AS token
    FROM [{{schema}}].[FEDERATED_IDENTITY] fi
    WHERE fi.USER_ID = #{userId} AND fi.IDENTITY_PROVIDER = #{identityProvider}
  </select>
</mapper>
```

FILE: FindUserByFederatedIdentityAndRealmQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindUserByFederatedIdentityAndRealmQuery">
  <select id="findUserByFederatedIdentityAndRealm" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.ID AS id, u.USERNAME AS username, u.CREATED_TIMESTAMP AS createdTimestamp,
           u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.FIRST_NAME AS firstName, u.LAST_NAME AS lastName,
           u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint,
           u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink,
           u.NOT_BEFORE AS notBefore
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE EXISTS (SELECT 1 FROM [{{schema}}].[FEDERATED_IDENTITY] fi
                  WHERE fi.USER_ID = u.ID AND fi.REALM_ID = #{realmId}
                    AND fi.IDENTITY_PROVIDER = #{identityProvider} AND fi.FEDERATED_USER_ID = #{userId})
  </select>
</mapper>
```

FILE: GetGroupAttributesByNameAndValueQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetGroupAttributesByNameAndValueQuery">
  <select id="getGroupAttributesByNameAndValue" resultType="org.keycloak.models.jpa.entities.GroupAttributeEntity">
    SELECT attr.ID AS id, attr.NAME AS name, attr.VALUE AS value
    FROM [{{schema}}].[GROUP_ATTRIBUTE] attr
    WHERE attr.NAME = #{name} AND attr.VALUE = #{value}
  </select>
</mapper>
```

FILE: GetGroupIdsByParentQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetGroupIdsByParentQuery">
  <select id="getGroupIdsByParent" resultType="map">
    SELECT u.ID AS id
    FROM [{{schema}}].[KEYCLOAK_GROUP] u
    WHERE u.REALM_ID = #{realm} AND u.TYPE = 0 AND u.PARENT_GROUP = #{parent}
    ORDER BY u.NAME ASC
  </select>
</mapper>
```

FILE: GetChildGroupIdsByParentIdsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetChildGroupIdsByParentIdsQuery">
  <select id="getChildGroupIdsByParentIds" resultType="map">
    SELECT g.ID AS id
    FROM [{{schema}}].[KEYCLOAK_GROUP] g
    WHERE g.REALM_ID = #{realm} AND g.TYPE = 0
      AND g.PARENT_GROUP IN
      <foreach collection="parentIds" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: GroupHasRoleQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupHasRoleQuery">
  <select id="groupHasRole" resultType="org.keycloak.models.jpa.entities.GroupRoleMappingEntity">
    SELECT m.ROLE_ID AS roleId
    FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
    WHERE m.GROUP_ID = #{groupId} AND m.ROLE_ID = #{roleId}
  </select>
</mapper>
```

FILE: GroupRoleMappingsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupRoleMappingsQuery">
  <select id="groupRoleMappings" resultType="org.keycloak.models.jpa.entities.GroupRoleMappingEntity">
    SELECT m.ROLE_ID AS roleId
    FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
    WHERE m.GROUP_ID = #{groupId}
  </select>
</mapper>
```

FILE: GroupRoleMappingIdsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupRoleMappingIdsQuery">
  <select id="groupRoleMappingIds" resultType="map">
    SELECT m.ROLE_ID AS roleId
    FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
    WHERE m.GROUP_ID = #{groupId}
  </select>
</mapper>
```

FILE: GetClientRolesQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRolesQuery">
  <select id="getClientRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId, r.CLIENT_ROLE AS clientRole,
           r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.CLIENT = #{client}
    ORDER BY r.NAME
  </select>
</mapper>
```

FILE: GetClientRoleIdsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRoleIdsQuery">
  <select id="getClientRoleIds" resultType="map">
    SELECT r.ID AS id
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.CLIENT = #{client}
  </select>
</mapper>
```

FILE: GetClientRoleByNameQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRoleByNameQuery">
  <select id="getClientRoleByName" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId, r.CLIENT_ROLE AS clientRole,
           r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.NAME = #{name} AND r.CLIENT = #{client}
  </select>
</mapper>
```

FILE: GetClientRoleIdByNameQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRoleIdByNameQuery">
  <select id="getClientRoleIdByName" resultType="map">
    SELECT r.ID AS id
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.NAME = #{name} AND r.CLIENT = #{client}
  </select>
</mapper>
```

FILE: SearchForClientRolesQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.SearchForClientRolesQuery">
  <select id="searchForClientRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId, r.CLIENT_ROLE AS clientRole,
           r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.CLIENT = #{client}
      AND (LOWER(r.NAME) LIKE #{search} OR LOWER(r.DESCRIPTION) LIKE #{search})
    ORDER BY r.NAME
  </select>
</mapper>
```

FILE: GetRealmRolesQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRolesQuery">
  <select id="getRealmRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId, r.CLIENT_ROLE AS clientRole,
           r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.CLIENT_ROLE = 0 AND r.REALM_ID = #{realm}
    ORDER BY r.NAME
  </select>
</mapper>
```

FILE: GetRealmRoleIdsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRoleIdsQuery">
  <select id="getRealmRoleIds" resultType="map">
    SELECT r.ID AS id
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.CLIENT_ROLE = 0 AND r.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: GetRealmRoleByNameQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRoleByNameQuery">
  <select id="getRealmRoleByName" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId, r.CLIENT_ROLE AS clientRole,
           r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.CLIENT_ROLE = 0 AND r.NAME = #{name} AND r.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: GetRealmRoleIdByNameQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRoleIdByNameQuery">
  <select id="getRealmRoleIdByName" resultType="map">
    SELECT r.ID AS id
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.CLIENT_ROLE = 0 AND r.NAME = #{name} AND r.REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: SearchForRealmRolesQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.SearchForRealmRolesQuery">
  <select id="searchForRealmRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId, r.CLIENT_ROLE AS clientRole,
           r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.CLIENT_ROLE = 0 AND r.REALM_ID = #{realm}
      AND (LOWER(r.NAME) LIKE #{search} OR LOWER(r.DESCRIPTION) LIKE #{search})
    ORDER BY r.NAME
  </select>
</mapper>
```

FILE: GetRoleIdsFromIdListQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRoleIdsFromIdListQuery">
  <select id="getRoleIdsFromIdList" resultType="map">
    SELECT r.ID AS id
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.REALM_ID = #{realm}
      AND r.ID IN
      <foreach collection="ids" item="item" open="(" separator="," close=")">#{item}</foreach>
    ORDER BY r.NAME ASC
  </select>
</mapper>
```

FILE: GetRoleIdsByNameContainingFromIdListQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRoleIdsByNameContainingFromIdListQuery">
  <select id="getRoleIdsByNameContainingFromIdList" resultType="map">
    SELECT r.ID AS id
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.REALM_ID = #{realm}
      AND LOWER(r.NAME) LIKE LOWER(CONCAT('%', #{search}, '%'))
      AND r.ID IN
      <foreach collection="ids" item="item" open="(" separator="," close=")">#{item}</foreach>
    ORDER BY r.NAME ASC
  </select>
</mapper>
```

FILE: GetChildRolesQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetChildRolesQuery">
  <select id="getChildRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId, r.CLIENT_ROLE AS clientRole,
           r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    INNER JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.ID = c.CHILD_ROLE
    WHERE c.COMPOSITE = #{parentRoleId}
  </select>
</mapper>
```

FILE: GetChildRolesFromParentIdsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetChildRolesFromParentIdsQuery">
  <select id="getChildRolesFromParentIds" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT DISTINCT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId, r.CLIENT_ROLE AS clientRole,
           r.CLIENT AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    INNER JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.ID = c.CHILD_ROLE
    WHERE c.COMPOSITE IN
      <foreach collection="parentRoleIds" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: GetRealmUserByUsernameQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByUsernameQuery">
  <select id="getRealmUserByUsername" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.ID AS id, u.USERNAME AS username, u.CREATED_TIMESTAMP AS createdTimestamp,
           u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.FIRST_NAME AS firstName, u.LAST_NAME AS lastName,
           u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint,
           u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink,
           u.NOT_BEFORE AS notBefore
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.USERNAME = #{username} AND u.REALM_ID = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUserByEmailQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByEmailQuery">
  <select id="getRealmUserByEmail" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.ID AS id, u.USERNAME AS username, u.CREATED_TIMESTAMP AS createdTimestamp,
           u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.FIRST_NAME AS firstName, u.LAST_NAME AS lastName,
           u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint,
           u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink,
           u.NOT_BEFORE AS notBefore
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.EMAIL = #{email} AND u.REALM_ID = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUserByLastNameQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByLastNameQuery">
  <select id="getRealmUserByLastName" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.ID AS id, u.USERNAME AS username, u.CREATED_TIMESTAMP AS createdTimestamp,
           u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.FIRST_NAME AS firstName, u.LAST_NAME AS lastName,
           u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint,
           u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink,
           u.NOT_BEFORE AS notBefore
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.LAST_NAME = #{lastName} AND u.REALM_ID = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUserByFirstLastNameQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByFirstLastNameQuery">
  <select id="getRealmUserByFirstLastName" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.ID AS id, u.USERNAME AS username, u.CREATED_TIMESTAMP AS createdTimestamp,
           u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.FIRST_NAME AS firstName, u.LAST_NAME AS lastName,
           u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint,
           u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink,
           u.NOT_BEFORE AS notBefore
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.FIRST_NAME = #{first} AND u.LAST_NAME = #{last} AND u.REALM_ID = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUserByServiceAccountQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByServiceAccountQuery">
  <select id="getRealmUserByServiceAccount" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.ID AS id, u.USERNAME AS username, u.CREATED_TIMESTAMP AS createdTimestamp,
           u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.FIRST_NAME AS firstName, u.LAST_NAME AS lastName,
           u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint,
           u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink,
           u.NOT_BEFORE AS notBefore
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.SERVICE_ACCOUNT_CLIENT_LINK = #{clientInternalId} AND u.REALM_ID = #{realmId}
  </select>
</mapper>
```

FILE: GetRealmUsersByAttributeNameAndValueQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUsersByAttributeNameAndValueQuery">
  <select id="getRealmUsersByAttributeNameAndValue" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.ID AS id, u.USERNAME AS username, u.CREATED_TIMESTAMP AS createdTimestamp,
           u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.FIRST_NAME AS firstName, u.LAST_NAME AS lastName,
           u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint,
           u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink,
           u.NOT_BEFORE AS notBefore
    FROM [{{schema}}].[USER_ENTITY] u
    INNER JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON attr.USER_ID = u.ID
    WHERE u.REALM_ID = #{realmId} AND attr.NAME = #{name} AND attr.VALUE = #{value}
  </select>
</mapper>
```

FILE: GetRealmUsersByAttributeNameAndLongValueQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUsersByAttributeNameAndLongValueQuery">
  <select id="getRealmUsersByAttributeNameAndLongValue" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.ID AS id, u.USERNAME AS username, u.CREATED_TIMESTAMP AS createdTimestamp,
           u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.FIRST_NAME AS firstName, u.LAST_NAME AS lastName,
           u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint,
           u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink,
           u.NOT_BEFORE AS notBefore
    FROM [{{schema}}].[USER_ENTITY] u
    INNER JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON attr.USER_ID = u.ID
    WHERE u.REALM_ID = #{realmId} AND attr.NAME = #{name} AND attr.LONG_VALUE_HASH = #{longValueHash}
  </select>
</mapper>
```

FILE: UserConsentByUserAndClientQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentByUserAndClientQuery">
  <select id="userConsentByUserAndClient" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    SELECT c.ID AS id, c.CLIENT_ID AS clientId, c.CLIENT_STORAGE_PROVIDER AS clientStorageProvider,
           c.EXTERNAL_CLIENT_ID AS externalClientId, c.CREATED_DATE AS createdDate, c.LAST_UPDATED_DATE AS lastUpdatedDate
    FROM [{{schema}}].[USER_CONSENT] c
    WHERE c.USER_ID = #{userId} AND c.CLIENT_ID = #{clientId}
  </select>
</mapper>
```

FILE: UserConsentByUserAndExternalClientQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentByUserAndExternalClientQuery">
  <select id="userConsentByUserAndExternalClient" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    SELECT c.ID AS id, c.CLIENT_ID AS clientId, c.CLIENT_STORAGE_PROVIDER AS clientStorageProvider,
           c.EXTERNAL_CLIENT_ID AS externalClientId, c.CREATED_DATE AS createdDate, c.LAST_UPDATED_DATE AS lastUpdatedDate
    FROM [{{schema}}].[USER_CONSENT] c
    WHERE c.USER_ID = #{userId} AND c.CLIENT_STORAGE_PROVIDER = #{clientStorageProvider} AND c.EXTERNAL_CLIENT_ID = #{externalClientId}
  </select>
</mapper>
```

FILE: UserConsentsByUserQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentsByUserQuery">
  <select id="userConsentsByUser" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    SELECT c.ID AS id, c.CLIENT_ID AS clientId, c.CLIENT_STORAGE_PROVIDER AS clientStorageProvider,
           c.EXTERNAL_CLIENT_ID AS externalClientId, c.CREATED_DATE AS createdDate, c.LAST_UPDATED_DATE AS lastUpdatedDate
    FROM [{{schema}}].[USER_CONSENT] c
    WHERE c.USER_ID = #{userId}
  </select>
</mapper>
```

FILE: UserMemberOfQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserMemberOfQuery">
  <select id="userMemberOf" resultType="org.keycloak.models.jpa.entities.UserGroupMembershipEntity">
    SELECT m.GROUP_ID AS groupId, m.MEMBERSHIP_TYPE AS membershipType
    FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
    WHERE m.USER_ID = #{userId} AND m.GROUP_ID = #{groupId}
  </select>
</mapper>
```

FILE: UserGroupMembershipQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserGroupMembershipQuery">
  <select id="userGroupMembership" resultType="org.keycloak.models.jpa.entities.UserGroupMembershipEntity">
    SELECT m.GROUP_ID AS groupId, m.MEMBERSHIP_TYPE AS membershipType
    FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
    WHERE m.USER_ID = #{userId}
  </select>
</mapper>
```

FILE: UserCountInGroupsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserCountInGroupsQuery">
  <select id="userCountInGroups" resultType="map">
    SELECT COUNT(m.USER_ID) AS cnt
    FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
    INNER JOIN [{{schema}}].[USER_ENTITY] u ON u.ID = m.USER_ID
    WHERE u.REALM_ID = #{realmId}
      AND m.GROUP_ID IN
      <foreach collection="groupIds" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: UserHasRoleQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserHasRoleQuery">
  <select id="userHasRole" resultType="org.keycloak.models.jpa.entities.UserRoleMappingEntity">
    SELECT m.ROLE_ID AS roleId
    FROM [{{schema}}].[USER_ROLE_MAPPING] m
    WHERE m.USER_ID = #{userId} AND m.ROLE_ID = #{roleId}
  </select>
</mapper>
```

FILE: UserRoleMappingsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserRoleMappingsQuery">
  <select id="userRoleMappings" resultType="org.keycloak.models.jpa.entities.UserRoleMappingEntity">
    SELECT m.ROLE_ID AS roleId
    FROM [{{schema}}].[USER_ROLE_MAPPING] m
    WHERE m.USER_ID = #{userId}
  </select>
</mapper>
```

FILE: UserRoleMappingIdsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserRoleMappingIdsQuery">
  <select id="userRoleMappingIds" resultType="map">
    SELECT m.ROLE_ID AS roleId
    FROM [{{schema}}].[USER_ROLE_MAPPING] m
    WHERE m.USER_ID = #{userId}
  </select>
</mapper>
```

FILE: GetClientByIdQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetClientByIdQuery {
    List<ClientEntity> getClientById(@Param("id") String id, @Param("realm") String realm);
}
```

FILE: GetAlwaysDisplayInConsoleClientsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetAlwaysDisplayInConsoleClientsQuery {
    List<Map<String, Object>> getAlwaysDisplayInConsoleClients(@Param("realm") String realm);
}
```

FILE: FindClientIdByClientIdQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface FindClientIdByClientIdQuery {
    List<Map<String, Object>> findClientIdByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```

FILE: FindClientByClientIdQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FindClientByClientIdQuery {
    List<ClientEntity> findClientByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```

FILE: ClientScopeClientMappingIdsByClientQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface ClientScopeClientMappingIdsByClientQuery {
    List<Map<String, Object>> clientScopeClientMappingIdsByClient(@Param("clientId") String clientId, @Param("defaultScope") boolean defaultScope);
}
```

FILE: GetClientScopeIdsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetClientScopeIdsQuery {
    List<Map<String, Object>> getClientScopeIds(@Param("realm") String realm);
}
```

FILE: GetClientScopesByProtocolQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetClientScopesByProtocolQuery {
    List<ClientScopeEntity> getClientScopesByProtocol(@Param("realm") String realm, @Param("protocol") String protocol);
}
```

FILE: CredentialByUserQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface CredentialByUserQuery {
    List<CredentialEntity> credentialByUser(@Param("userId") String userId);
}
```

FILE: FindFederatedIdentityByUserQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FindFederatedIdentityByUserQuery {
    List<FederatedIdentityEntity> findFederatedIdentityByUser(@Param("userId") String userId);
}
```

FILE: FindFederatedIdentityByUserAndProviderQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FindFederatedIdentityByUserAndProviderQuery {
    List<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(@Param("userId") String userId, @Param("identityProvider") String identityProvider);
}
```

FILE: FindUserByFederatedIdentityAndRealmQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FindUserByFederatedIdentityAndRealmQuery {
    List<UserEntity> findUserByFederatedIdentityAndRealm(@Param("realmId") String realmId, @Param("identityProvider") String identityProvider, @Param("userId") String userId);
}
```

FILE: GetGroupAttributesByNameAndValueQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetGroupAttributesByNameAndValueQuery {
    List<GroupAttributeEntity> getGroupAttributesByNameAndValue(@Param("name") String name, @Param("value") String value);
}
```

FILE: GetGroupIdsByParentQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetGroupIdsByParentQuery {
    List<Map<String, Object>> getGroupIdsByParent(@Param("realm") String realm, @Param("parent") String parent);
}
```

FILE: GetChildGroupIdsByParentIdsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetChildGroupIdsByParentIdsQuery {
    List<Map<String, Object>> getChildGroupIdsByParentIds(@Param("realm") String realm, @Param("parentIds") List<String> parentIds);
}
```

FILE: GroupHasRoleQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GroupHasRoleQuery {
    List<GroupRoleMappingEntity> groupHasRole(@Param("groupId") String groupId, @Param("roleId") String roleId);
}
```

FILE: GroupRoleMappingsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingsQuery {
    List<GroupRoleMappingEntity> groupRoleMappings(@Param("groupId") String groupId);
}
```

FILE: GroupRoleMappingIdsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingIdsQuery {
    List<Map<String, Object>> groupRoleMappingIds(@Param("groupId") String groupId);
}
```

FILE: GetClientRolesQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetClientRolesQuery {
    List<RoleEntity> getClientRoles(@Param("client") String client);
}
```

FILE: GetClientRoleIdsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetClientRoleIdsQuery {
    List<Map<String, Object>> getClientRoleIds(@Param("client") String client);
}
```

FILE: GetClientRoleByNameQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetClientRoleByNameQuery {
    List<RoleEntity> getClientRoleByName(@Param("name") String name, @Param("client") String client);
}
```

FILE: GetClientRoleIdByNameQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetClientRoleIdByNameQuery {
    List<Map<String, Object>> getClientRoleIdByName(@Param("name") String name, @Param("client") String client);
}
```

FILE: SearchForClientRolesQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface SearchForClientRolesQuery {
    List<RoleEntity> searchForClientRoles(@Param("client") String client, @Param("search") String search);
}
```

FILE: GetRealmRolesQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmRolesQuery {
    List<RoleEntity> getRealmRoles(@Param("realm") String realm);
}
```

FILE: GetRealmRoleIdsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetRealmRoleIdsQuery {
    List<Map<String, Object>> getRealmRoleIds(@Param("realm") String realm);
}
```

FILE: GetRealmRoleByNameQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmRoleByNameQuery {
    List<RoleEntity> getRealmRoleByName(@Param("name") String name, @Param("realm") String realm);
}
```

FILE: GetRealmRoleIdByNameQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetRealmRoleIdByNameQuery {
    List<Map<String, Object>> getRealmRoleIdByName(@Param("name") String name, @Param("realm") String realm);
}
```

FILE: SearchForRealmRolesQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface SearchForRealmRolesQuery {
    List<RoleEntity> searchForRealmRoles(@Param("realm") String realm, @Param("search") String search);
}
```

FILE: GetRoleIdsFromIdListQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetRoleIdsFromIdListQuery {
    List<Map<String, Object>> getRoleIdsFromIdList(@Param("realm") String realm, @Param("ids") List<String> ids);
}
```

FILE: GetRoleIdsByNameContainingFromIdListQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetRoleIdsByNameContainingFromIdListQuery {
    List<Map<String, Object>> getRoleIdsByNameContainingFromIdList(@Param("realm") String realm, @Param("search") String search, @Param("ids") List<String> ids);
}
```

FILE: GetChildRolesQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetChildRolesQuery {
    List<RoleEntity> getChildRoles(@Param("parentRoleId") String parentRoleId);
}
```

FILE: GetChildRolesFromParentIdsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetChildRolesFromParentIdsQuery {
    List<RoleEntity> getChildRolesFromParentIds(@Param("parentRoleIds") List<String> parentRoleIds);
}
```

FILE: GetRealmUserByUsernameQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByUsernameQuery {
    List<UserEntity> getRealmUserByUsername(@Param("username") String username, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByEmailQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByEmailQuery {
    List<UserEntity> getRealmUserByEmail(@Param("email") String email, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByLastNameQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByLastNameQuery {
    List<UserEntity> getRealmUserByLastName(@Param("lastName") String lastName, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByFirstLastNameQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByFirstLastNameQuery {
    List<UserEntity> getRealmUserByFirstLastName(@Param("first") String first, @Param("last") String last, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByServiceAccountQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByServiceAccountQuery {
    List<UserEntity> getRealmUserByServiceAccount(@Param("clientInternalId") String clientInternalId, @Param("realmId") String realmId);
}
```

FILE: GetRealmUsersByAttributeNameAndValueQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUsersByAttributeNameAndValueQuery {
    List<UserEntity> getRealmUsersByAttributeNameAndValue(@Param("realmId") String realmId, @Param("name") String name, @Param("value") String value);
}
```

FILE: GetRealmUsersByAttributeNameAndLongValueQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUsersByAttributeNameAndLongValueQuery {
    List<UserEntity> getRealmUsersByAttributeNameAndLongValue(@Param("realmId") String realmId, @Param("name") String name, @Param("longValueHash") byte[] longValueHash);
}
```

FILE: UserConsentByUserAndClientQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserConsentByUserAndClientQuery {
    List<UserConsentEntity> userConsentByUserAndClient(@Param("userId") String userId, @Param("clientId") String clientId);
}
```

FILE: UserConsentByUserAndExternalClientQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserConsentByUserAndExternalClientQuery {
    List<UserConsentEntity> userConsentByUserAndExternalClient(@Param("userId") String userId, @Param("clientStorageProvider") String clientStorageProvider, @Param("externalClientId") String externalClientId);
}
```

FILE: UserConsentsByUserQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserConsentsByUserQuery {
    List<UserConsentEntity> userConsentsByUser(@Param("userId") String userId);
}
```

FILE: UserMemberOfQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserMemberOfQuery {
    List<UserGroupMembershipEntity> userMemberOf(@Param("userId") String userId, @Param("groupId") String groupId);
}
```

FILE: UserGroupMembershipQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserGroupMembershipQuery {
    List<UserGroupMembershipEntity> userGroupMembership(@Param("userId") String userId);
}
```

FILE: UserCountInGroupsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface UserCountInGroupsQuery {
    List<Map<String, Object>> userCountInGroups(@Param("realmId") String realmId, @Param("groupIds") List<String> groupIds);
}
```

FILE: UserHasRoleQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserHasRoleQuery {
    List<UserRoleMappingEntity> userHasRole(@Param("userId") String userId, @Param("roleId") String roleId);
}
```

FILE: UserRoleMappingsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingsQuery {
    List<UserRoleMappingEntity> userRoleMappings(@Param("userId") String userId);
}
```

FILE: UserRoleMappingIdsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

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
  "model": "Claude, a model by Anthropic (exact version not stated by the interface; not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is the input package org.keycloak.models.jpa.entities (the input has one), not the example name Shop.",
    "The 22 entity classes are translated to plain domain classes. JPA annotations, the nested Key classes, equals/hashCode, lifecycle callbacks (@PrePersist/@PreUpdate), and default initializers (collections, emailConstraint generation) are omitted, because MyBatis needs none of them.",
    "Association fields (ManyToOne, OneToMany, ElementCollection) are kept as properties with their input types, but no query populates them; the join columns of those associations are not mapped into the result objects.",
    "Where the HQL refers to a join column by its name (m.USER_ID, m.GROUP_ID, link.USER_ID, c.USER_ID in other queries), the translation uses that column of the table.",
    "Column aliases in the SQL equal the Java property names, because mapUnderscoreToCamelCase is false and auto-mapping matches names only ignoring case.",
    "Entity-returning queries select every column that backs a scalar property of the entity; the select-list of each query is written out in full.",
    "Projections (HQL select of one scalar property, and the count query) use resultType=\"map\" and the Java type List<Map<String, Object>>; the key is the alias (id, clientScopeId, roleId, cnt, ...).",
    "HQL boolean literals are translated to bit literals: = false becomes = 0 and = true becomes = 1.",
    "The HQL join on an association (for example join u.attributes, consent.user.id, m.user.realmId, c.childRole.id) is translated to an INNER JOIN or an equality on the join column; the duplicate rows that HQL produces for a join are kept, and DISTINCT is kept where the HQL has it.",
    "The count query counts membership rows joined to USER_ENTITY on the user id to obtain the realm.",
    "The lists (ids, parentIds, parentRoleIds, groupIds) are expanded with a foreach into an IN list; an empty list produces invalid SQL, which the caller must avoid; the input has the same limitation in practice.",
    "LIKE patterns (search) are passed as given by the caller, as in the HQL; the query that concatenates % adds it in SQL as the HQL does.",
    "Parameters are written as #{name} with no jdbcType; null values follow the caller's jdbcTypeForNull = OTHER setting.",
    "The mapper interfaces are named after the query with the suffix Query, to keep names unique; method names and parameter names are those of the input queries.",
    "The setter of ClientEntity.scopeMappingIds is named setScopeMappingIds (the input names it setScopeMapping), so that the property matches its field.",
    "UserEntity.getEmail/setEmail, UserAttributeEntity.getValue/setValue, CredentialEntity, and other value accessors are plain accessors; the input's special logic (long-value splitting, Optional parameter, MembershipType enum conversion, setEmail with two arguments) is not reproduced, and the entity property types are the stored types (String for membershipType and parameter).",
    "The static fields TOP_PARENT_ID and NOT_AVAILABLE_PARAM are kept as public static non-final fields as in the input; ID_MAX_LENGTH constant in ClientEntity is kept as public static final.",
    "The column names are written without brackets; the names are not reserved words in SQL Server 2022. Table names and the schema are written in brackets with the {{schema}} placeholder.",
    "The XML mapper documents use the public DTD identifier of MyBatis 3 mapper documents; there is no cache and no result map; each document has one select statement.",
    "The interfaces are placed in the package org.keycloak.models.jpa.entities, so that domain classes need no import."
  ]
}
```