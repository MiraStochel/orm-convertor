FILE: ClientAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

/** Row of [{{schema}}].[CLIENT_ATTRIBUTES]. */
public class ClientAttributeEntity {

    private ClientEntity client; // CLIENT_ID
    private String name;         // NAME
    private String value;        // VALUE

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

/** Row of [{{schema}}].[CLIENT]. */
public class ClientEntity {

    private String id;                          // ID
    private String name;                        // NAME
    private String description;                 // DESCRIPTION
    private String clientId;                    // CLIENT_ID
    private boolean enabled;                    // ENABLED
    private boolean alwaysDisplayInConsole;     // ALWAYS_DISPLAY_IN_CONSOLE
    private String secret;                      // SECRET
    private String registrationToken;           // REGISTRATION_TOKEN
    private String clientAuthenticatorType;     // CLIENT_AUTHENTICATOR_TYPE
    private int notBefore;                      // NOT_BEFORE
    private boolean publicClient;               // PUBLIC_CLIENT
    private String protocol;                    // PROTOCOL
    private boolean frontchannelLogout;         // FRONTCHANNEL_LOGOUT
    private boolean fullScopeAllowed;           // FULL_SCOPE_ALLOWED
    private String realmId;                     // REALM_ID
    private Long createdTimestamp;              // CREATED_TIMESTAMP
    private Long lastModifiedTimestamp;         // LAST_MODIFIED_TIMESTAMP
    private Set<String> webOrigins;             // WEB_ORIGINS.VALUE (not loaded)
    private Set<String> redirectUris;           // REDIRECT_URIS.VALUE (not loaded)
    private Collection<ClientAttributeEntity> attributes;       // CLIENT_ATTRIBUTES (not loaded)
    private Collection<ProtocolMapperEntity> protocolMappers;   // PROTOCOL_MAPPER (not loaded)
    private boolean surrogateAuthRequired;      // SURROGATE_AUTH_REQUIRED
    private String rootUrl;                     // ROOT_URL
    private String baseUrl;                     // BASE_URL
    private String managementUrl;               // MANAGEMENT_URL
    private boolean bearerOnly;                 // BEARER_ONLY
    private boolean consentRequired;            // CONSENT_REQUIRED
    private boolean standardFlowEnabled;        // STANDARD_FLOW_ENABLED
    private boolean implicitFlowEnabled;        // IMPLICIT_FLOW_ENABLED
    private boolean directAccessGrantsEnabled;  // DIRECT_ACCESS_GRANTS_ENABLED
    private boolean serviceAccountsEnabled;     // SERVICE_ACCOUNTS_ENABLED
    private int nodeReRegistrationTimeout;      // NODE_REREG_TIMEOUT
    private Set<String> scopeMappingIds;        // SCOPE_MAPPING.ROLE_ID (not loaded)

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

/** Row of [{{schema}}].[CLIENT_SCOPE_ATTRIBUTES]. */
public class ClientScopeAttributeEntity {

    private ClientScopeEntity clientScope; // SCOPE_ID
    private String name;                   // NAME
    private String value;                  // VALUE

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

/** Row of [{{schema}}].[CLIENT_SCOPE_CLIENT]. */
public class ClientScopeClientMappingEntity {

    private String clientScopeId; // SCOPE_ID
    private String clientId;      // CLIENT_ID
    private boolean defaultScope; // DEFAULT_SCOPE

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

/** Row of [{{schema}}].[CLIENT_SCOPE]. */
public class ClientScopeEntity {

    private String id;          // ID
    private String name;        // NAME
    private String description; // DESCRIPTION
    private Collection<ProtocolMapperEntity> protocolMappers;  // PROTOCOL_MAPPER (not loaded)
    private String realmId;     // REALM_ID
    private String protocol;    // PROTOCOL
    private Collection<ClientScopeAttributeEntity> attributes; // CLIENT_SCOPE_ATTRIBUTES (not loaded)
    private Set<String> scopeMappingIds;                       // CLIENT_SCOPE_ROLE_MAPPING.ROLE_ID (not loaded)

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

/** Row of [{{schema}}].[CLIENT_SCOPE_ROLE_MAPPING]. */
public class ClientScopeRoleMappingEntity {

    private ClientScopeEntity clientScope; // SCOPE_ID
    private RoleEntity role;               // ROLE_ID

    public ClientScopeEntity getClientScope() { return clientScope; }
    public void setClientScope(ClientScopeEntity clientScope) { this.clientScope = clientScope; }

    public RoleEntity getRole() { return role; }
    public void setRole(RoleEntity role) { this.role = role; }
}
```

FILE: CompositeRoleEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

/** Row of [{{schema}}].[COMPOSITE_ROLE]. */
public class CompositeRoleEntity {

    private RoleEntity parentRole; // COMPOSITE
    private RoleEntity childRole;  // CHILD_ROLE

    public RoleEntity getParentRole() { return parentRole; }
    public void setParentRole(RoleEntity parentRole) { this.parentRole = parentRole; }

    public RoleEntity getChildRole() { return childRole; }
    public void setChildRole(RoleEntity childRole) { this.childRole = childRole; }
}
```

FILE: CredentialEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

/** Row of [{{schema}}].[CREDENTIAL]. */
public class CredentialEntity {

    private String id;             // ID
    private String type;           // TYPE
    private String userLabel;      // USER_LABEL
    private Long createdDate;      // CREATED_DATE
    private UserEntity user;       // USER_ID
    private String secretData;     // SECRET_DATA
    private String credentialData; // CREDENTIAL_DATA
    private int priority;          // PRIORITY
    private byte[] salt;           // SALT
    private int version;           // VERSION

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

/** Row of [{{schema}}].[FEDERATED_IDENTITY]. */
public class FederatedIdentityEntity {

    private UserEntity user;         // USER_ID
    private String realmId;          // REALM_ID
    private String identityProvider; // IDENTITY_PROVIDER
    private String userId;           // FEDERATED_USER_ID
    private String userName;         // FEDERATED_USERNAME
    private String token;            // TOKEN

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }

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
package org.keycloak.models.jpa.entities;

/** Row of [{{schema}}].[GROUP_ATTRIBUTE]. */
public class GroupAttributeEntity {

    private String id;         // ID
    private GroupEntity group; // GROUP_ID
    private String name;       // NAME
    private String value;      // VALUE

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }

    public GroupEntity getGroup() { return group; }
    public void setGroup(GroupEntity group) { this.group = group; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }
}
```

FILE: GroupEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;

/** Row of [{{schema}}].[KEYCLOAK_GROUP]. */
public class GroupEntity {

    private String id;                  // ID
    private String name;                // NAME
    private String description;         // DESCRIPTION
    private String parentId;            // PARENT_GROUP
    private String realm;               // REALM_ID
    private int type;                   // TYPE
    private Long createdTimestamp;      // CREATED_TIMESTAMP
    private Long lastModifiedTimestamp; // LAST_MODIFIED_TIMESTAMP
    private String organizationId;      // ORG_ID
    private Collection<GroupAttributeEntity> attributes; // GROUP_ATTRIBUTE (not loaded)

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

    public Collection<GroupAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(Collection<GroupAttributeEntity> attributes) { this.attributes = attributes; }
}
```

FILE: GroupRoleMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

/** Row of [{{schema}}].[GROUP_ROLE_MAPPING]. */
public class GroupRoleMappingEntity {

    private GroupEntity group; // GROUP_ID
    private String roleId;     // ROLE_ID

    public GroupEntity getGroup() { return group; }
    public void setGroup(GroupEntity group) { this.group = group; }

    public String getRoleId() { return roleId; }
    public void setRoleId(String roleId) { this.roleId = roleId; }
}
```

FILE: ProtocolMapperEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

/** Row of [{{schema}}].[PROTOCOL_MAPPER]. */
public class ProtocolMapperEntity {

    private String id;                     // ID
    private String name;                   // NAME
    private String protocol;               // PROTOCOL
    private String protocolMapper;         // PROTOCOL_MAPPER_NAME
    private ClientEntity client;           // CLIENT_ID
    private ClientScopeEntity clientScope; // CLIENT_SCOPE_ID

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

/** Row of [{{schema}}].[ROLE_ATTRIBUTE]. */
public class RoleAttributeEntity {

    private String id;       // ID
    private RoleEntity role; // ROLE_ID
    private String name;     // NAME
    private String value;    // VALUE

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }

    public RoleEntity getRole() { return role; }
    public void setRole(RoleEntity role) { this.role = role; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }
}
```

FILE: RoleEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

/** Row of [{{schema}}].[KEYCLOAK_ROLE]. */
public class RoleEntity {

    private String id;                    // ID
    private String name;                  // NAME
    private String description;           // DESCRIPTION
    private String realmId;               // REALM_ID
    private boolean clientRole;           // CLIENT_ROLE
    private String clientId;              // CLIENT
    private String clientRealmConstraint; // CLIENT_REALM_CONSTRAINT
    private List<RoleAttributeEntity> attributes; // ROLE_ATTRIBUTE (not loaded)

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

    public List<RoleAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(List<RoleAttributeEntity> attributes) { this.attributes = attributes; }
}
```

FILE: UserAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

/** Row of [{{schema}}].[USER_ATTRIBUTE]. */
public class UserAttributeEntity {

    private String id;                     // ID
    private UserEntity user;               // USER_ID
    private String name;                   // NAME
    private String value;                  // VALUE
    private byte[] longValueHash;          // LONG_VALUE_HASH
    private byte[] longValueHashLowerCase; // LONG_VALUE_HASH_LOWER_CASE
    private String longValue;              // LONG_VALUE

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }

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
package org.keycloak.models.jpa.entities;

/** Row of [{{schema}}].[USER_CONSENT_CLIENT_SCOPE]. */
public class UserConsentClientScopeEntity {

    private UserConsentEntity userConsent; // USER_CONSENT_ID
    private String scopeId;                // SCOPE_ID
    private String parameter;              // PARAMETER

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

/** Row of [{{schema}}].[USER_CONSENT]. */
public class UserConsentEntity {

    private String id;                    // ID
    private UserEntity user;              // USER_ID
    private String clientId;              // CLIENT_ID
    private String clientStorageProvider; // CLIENT_STORAGE_PROVIDER
    private String externalClientId;      // EXTERNAL_CLIENT_ID
    private Collection<UserConsentClientScopeEntity> grantedClientScopes; // USER_CONSENT_CLIENT_SCOPE (not loaded)
    private Long createdDate;             // CREATED_DATE
    private Long lastUpdatedDate;         // LAST_UPDATED_DATE

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }

    public String getClientId() { return clientId; }
    public void setClientId(String clientId) { this.clientId = clientId; }

    public String getClientStorageProvider() { return clientStorageProvider; }
    public void setClientStorageProvider(String clientStorageProvider) { this.clientStorageProvider = clientStorageProvider; }

    public String getExternalClientId() { return externalClientId; }
    public void setExternalClientId(String externalClientId) { this.externalClientId = externalClientId; }

    public Collection<UserConsentClientScopeEntity> getGrantedClientScopes() { return grantedClientScopes; }
    public void setGrantedClientScopes(Collection<UserConsentClientScopeEntity> grantedClientScopes) { this.grantedClientScopes = grantedClientScopes; }

    public Long getCreatedDate() { return createdDate; }
    public void setCreatedDate(Long createdDate) { this.createdDate = createdDate; }

    public Long getLastUpdatedDate() { return lastUpdatedDate; }
    public void setLastUpdatedDate(Long lastUpdatedDate) { this.lastUpdatedDate = lastUpdatedDate; }
}
```

FILE: UserEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;

/** Row of [{{schema}}].[USER_ENTITY]. */
public class UserEntity {

    private String id;                       // ID
    private String username;                 // USERNAME
    private String firstName;                // FIRST_NAME
    private Long createdTimestamp;           // CREATED_TIMESTAMP
    private Long lastModifiedTimestamp;      // LAST_MODIFIED_TIMESTAMP
    private String lastName;                 // LAST_NAME
    private String email;                    // EMAIL
    private boolean enabled;                 // ENABLED
    private boolean emailVerified;           // EMAIL_VERIFIED
    private String emailConstraint;          // EMAIL_CONSTRAINT
    private String realmId;                  // REALM_ID
    private Collection<UserAttributeEntity> attributes;               // USER_ATTRIBUTE (not loaded)
    private Collection<UserRequiredActionEntity> requiredActions;     // USER_REQUIRED_ACTION (not loaded)
    private Collection<CredentialEntity> credentials;                 // CREDENTIAL (not loaded)
    private Collection<FederatedIdentityEntity> federatedIdentities;  // FEDERATED_IDENTITY (not loaded)
    private String federationLink;           // FEDERATION_LINK
    private String serviceAccountClientLink; // SERVICE_ACCOUNT_CLIENT_LINK
    private int notBefore;                   // NOT_BEFORE

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }

    public String getUsername() { return username; }
    public void setUsername(String username) { this.username = username; }

    public String getFirstName() { return firstName; }
    public void setFirstName(String firstName) { this.firstName = firstName; }

    public Long getCreatedTimestamp() { return createdTimestamp; }
    public void setCreatedTimestamp(Long createdTimestamp) { this.createdTimestamp = createdTimestamp; }

    public Long getLastModifiedTimestamp() { return lastModifiedTimestamp; }
    public void setLastModifiedTimestamp(Long lastModifiedTimestamp) { this.lastModifiedTimestamp = lastModifiedTimestamp; }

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

    public Collection<UserAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(Collection<UserAttributeEntity> attributes) { this.attributes = attributes; }

    public Collection<UserRequiredActionEntity> getRequiredActions() { return requiredActions; }
    public void setRequiredActions(Collection<UserRequiredActionEntity> requiredActions) { this.requiredActions = requiredActions; }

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

/** Row of [{{schema}}].[USER_GROUP_MEMBERSHIP]. */
public class UserGroupMembershipEntity {

    private UserEntity user;       // USER_ID
    private String groupId;        // GROUP_ID
    private String membershipType; // MEMBERSHIP_TYPE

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

/** Row of [{{schema}}].[USER_REQUIRED_ACTION]. */
public class UserRequiredActionEntity {

    private UserEntity user; // USER_ID
    private String action;   // REQUIRED_ACTION

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }

    public String getAction() { return action; }
    public void setAction(String action) { this.action = action; }
}
```

FILE: UserRoleMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

/** Row of [{{schema}}].[USER_ROLE_MAPPING]. */
public class UserRoleMappingEntity {

    private UserEntity user; // USER_ID
    private String roleId;   // ROLE_ID

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }

    public String getRoleId() { return roleId; }
    public void setRoleId(String roleId) { this.roleId = roleId; }
}
```

FILE: GetClientByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientByIdMapper">
  <select id="getClientById" resultType="org.keycloak.models.jpa.entities.ClientEntity">
    SELECT c.[ID] AS [id], c.[NAME] AS [name], c.[DESCRIPTION] AS [description], c.[CLIENT_ID] AS [clientId],
           c.[ENABLED] AS [enabled], c.[ALWAYS_DISPLAY_IN_CONSOLE] AS [alwaysDisplayInConsole], c.[SECRET] AS [secret],
           c.[REGISTRATION_TOKEN] AS [registrationToken], c.[CLIENT_AUTHENTICATOR_TYPE] AS [clientAuthenticatorType],
           c.[NOT_BEFORE] AS [notBefore], c.[PUBLIC_CLIENT] AS [publicClient], c.[PROTOCOL] AS [protocol],
           c.[FRONTCHANNEL_LOGOUT] AS [frontchannelLogout], c.[FULL_SCOPE_ALLOWED] AS [fullScopeAllowed],
           c.[REALM_ID] AS [realmId], c.[CREATED_TIMESTAMP] AS [createdTimestamp],
           c.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp], c.[SURROGATE_AUTH_REQUIRED] AS [surrogateAuthRequired],
           c.[ROOT_URL] AS [rootUrl], c.[BASE_URL] AS [baseUrl], c.[MANAGEMENT_URL] AS [managementUrl],
           c.[BEARER_ONLY] AS [bearerOnly], c.[CONSENT_REQUIRED] AS [consentRequired],
           c.[STANDARD_FLOW_ENABLED] AS [standardFlowEnabled], c.[IMPLICIT_FLOW_ENABLED] AS [implicitFlowEnabled],
           c.[DIRECT_ACCESS_GRANTS_ENABLED] AS [directAccessGrantsEnabled],
           c.[SERVICE_ACCOUNTS_ENABLED] AS [serviceAccountsEnabled], c.[NODE_REREG_TIMEOUT] AS [nodeReRegistrationTimeout]
    FROM [{{schema}}].[CLIENT] c
    WHERE c.[ID] = #{id,jdbcType=VARCHAR}
      AND c.[REALM_ID] = #{realm,jdbcType=VARCHAR}
  </select>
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

FILE: GetAlwaysDisplayInConsoleClientsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetAlwaysDisplayInConsoleClientsMapper">
  <select id="getAlwaysDisplayInConsoleClients" resultType="map">
    SELECT c.[ID] AS [id]
    FROM [{{schema}}].[CLIENT] c
    WHERE c.[ALWAYS_DISPLAY_IN_CONSOLE] = 1
      AND c.[REALM_ID] = #{realm,jdbcType=VARCHAR}
    ORDER BY c.[CLIENT_ID]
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

FILE: FindClientIdByClientIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindClientIdByClientIdMapper">
  <select id="findClientIdByClientId" resultType="map">
    SELECT c.[ID] AS [id]
    FROM [{{schema}}].[CLIENT] c
    WHERE c.[CLIENT_ID] = #{clientId,jdbcType=VARCHAR}
      AND c.[REALM_ID] = #{realm,jdbcType=VARCHAR}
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

FILE: FindClientByClientIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindClientByClientIdMapper">
  <select id="findClientByClientId" resultType="org.keycloak.models.jpa.entities.ClientEntity">
    SELECT c.[ID] AS [id], c.[NAME] AS [name], c.[DESCRIPTION] AS [description], c.[CLIENT_ID] AS [clientId],
           c.[ENABLED] AS [enabled], c.[ALWAYS_DISPLAY_IN_CONSOLE] AS [alwaysDisplayInConsole], c.[SECRET] AS [secret],
           c.[REGISTRATION_TOKEN] AS [registrationToken], c.[CLIENT_AUTHENTICATOR_TYPE] AS [clientAuthenticatorType],
           c.[NOT_BEFORE] AS [notBefore], c.[PUBLIC_CLIENT] AS [publicClient], c.[PROTOCOL] AS [protocol],
           c.[FRONTCHANNEL_LOGOUT] AS [frontchannelLogout], c.[FULL_SCOPE_ALLOWED] AS [fullScopeAllowed],
           c.[REALM_ID] AS [realmId], c.[CREATED_TIMESTAMP] AS [createdTimestamp],
           c.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp], c.[SURROGATE_AUTH_REQUIRED] AS [surrogateAuthRequired],
           c.[ROOT_URL] AS [rootUrl], c.[BASE_URL] AS [baseUrl], c.[MANAGEMENT_URL] AS [managementUrl],
           c.[BEARER_ONLY] AS [bearerOnly], c.[CONSENT_REQUIRED] AS [consentRequired],
           c.[STANDARD_FLOW_ENABLED] AS [standardFlowEnabled], c.[IMPLICIT_FLOW_ENABLED] AS [implicitFlowEnabled],
           c.[DIRECT_ACCESS_GRANTS_ENABLED] AS [directAccessGrantsEnabled],
           c.[SERVICE_ACCOUNTS_ENABLED] AS [serviceAccountsEnabled], c.[NODE_REREG_TIMEOUT] AS [nodeReRegistrationTimeout]
    FROM [{{schema}}].[CLIENT] c
    WHERE c.[CLIENT_ID] = #{clientId,jdbcType=VARCHAR}
      AND c.[REALM_ID] = #{realm,jdbcType=VARCHAR}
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

FILE: ClientScopeClientMappingIdsByClientMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.ClientScopeClientMappingIdsByClientMapper">
  <select id="clientScopeClientMappingIdsByClient" resultType="map">
    SELECT m.[SCOPE_ID] AS [clientScopeId]
    FROM [{{schema}}].[CLIENT_SCOPE_CLIENT] m
    WHERE m.[CLIENT_ID] = #{clientId,jdbcType=VARCHAR}
      AND m.[DEFAULT_SCOPE] = #{defaultScope,jdbcType=BIT}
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
    List<Map<String, Object>> clientScopeClientMappingIdsByClient(@Param("clientId") String clientId, @Param("defaultScope") Boolean defaultScope);
}
```

FILE: GetClientScopeIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientScopeIdsMapper">
  <select id="getClientScopeIds" resultType="map">
    SELECT s.[ID] AS [id]
    FROM [{{schema}}].[CLIENT_SCOPE] s
    WHERE s.[REALM_ID] = #{realm,jdbcType=VARCHAR}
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

FILE: GetClientScopesByProtocolMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientScopesByProtocolMapper">
  <select id="getClientScopesByProtocol" resultType="org.keycloak.models.jpa.entities.ClientScopeEntity">
    SELECT s.[ID] AS [id], s.[NAME] AS [name], s.[DESCRIPTION] AS [description],
           s.[REALM_ID] AS [realmId], s.[PROTOCOL] AS [protocol]
    FROM [{{schema}}].[CLIENT_SCOPE] s
    WHERE s.[REALM_ID] = #{realm,jdbcType=VARCHAR}
      AND s.[PROTOCOL] = #{protocol,jdbcType=VARCHAR}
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

FILE: CredentialByUserMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.CredentialByUserMapper">
  <select id="credentialByUser" resultType="org.keycloak.models.jpa.entities.CredentialEntity">
    SELECT c.[ID] AS [id], c.[TYPE] AS [type], c.[USER_LABEL] AS [userLabel], c.[CREATED_DATE] AS [createdDate],
           c.[USER_ID] AS [user.id], c.[SECRET_DATA] AS [secretData], c.[CREDENTIAL_DATA] AS [credentialData],
           c.[PRIORITY] AS [priority], c.[SALT] AS [salt], c.[VERSION] AS [version]
    FROM [{{schema}}].[CREDENTIAL] c
    WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[USER_ENTITY] u
            WHERE c.[USER_ID] = u.[ID]
              AND u.[ID] = #{userId,jdbcType=VARCHAR})
    ORDER BY c.[PRIORITY]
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

FILE: FindFederatedIdentityByUserMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindFederatedIdentityByUserMapper">
  <select id="findFederatedIdentityByUser" resultType="org.keycloak.models.jpa.entities.FederatedIdentityEntity">
    SELECT l.[USER_ID] AS [user.id], l.[REALM_ID] AS [realmId], l.[IDENTITY_PROVIDER] AS [identityProvider],
           l.[FEDERATED_USER_ID] AS [userId], l.[FEDERATED_USERNAME] AS [userName], l.[TOKEN] AS [token]
    FROM [{{schema}}].[FEDERATED_IDENTITY] l
    WHERE l.[USER_ID] = #{userId,jdbcType=VARCHAR}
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

FILE: FindFederatedIdentityByUserAndProviderMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindFederatedIdentityByUserAndProviderMapper">
  <select id="findFederatedIdentityByUserAndProvider" resultType="org.keycloak.models.jpa.entities.FederatedIdentityEntity">
    SELECT l.[USER_ID] AS [user.id], l.[REALM_ID] AS [realmId], l.[IDENTITY_PROVIDER] AS [identityProvider],
           l.[FEDERATED_USER_ID] AS [userId], l.[FEDERATED_USERNAME] AS [userName], l.[TOKEN] AS [token]
    FROM [{{schema}}].[FEDERATED_IDENTITY] l
    WHERE l.[USER_ID] = #{userId,jdbcType=VARCHAR}
      AND l.[IDENTITY_PROVIDER] = #{identityProvider,jdbcType=VARCHAR}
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

FILE: FindUserByFederatedIdentityAndRealmMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindUserByFederatedIdentityAndRealmMapper">
  <select id="findUserByFederatedIdentityAndRealm" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[FIRST_NAME] AS [firstName],
           u.[CREATED_TIMESTAMP] AS [createdTimestamp], u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
           u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email], u.[ENABLED] AS [enabled],
           u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId], u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink], u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[FEDERATED_IDENTITY] l
            WHERE l.[USER_ID] = u.[ID]
              AND l.[REALM_ID] = #{realmId,jdbcType=VARCHAR}
              AND l.[IDENTITY_PROVIDER] = #{identityProvider,jdbcType=VARCHAR}
              AND l.[FEDERATED_USER_ID] = #{userId,jdbcType=VARCHAR})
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

FILE: GetGroupAttributesByNameAndValueMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetGroupAttributesByNameAndValueMapper">
  <select id="getGroupAttributesByNameAndValue" resultType="org.keycloak.models.jpa.entities.GroupAttributeEntity">
    SELECT a.[ID] AS [id], a.[GROUP_ID] AS [group.id], a.[NAME] AS [name], a.[VALUE] AS [value]
    FROM [{{schema}}].[GROUP_ATTRIBUTE] a
    WHERE a.[NAME] = #{name,jdbcType=VARCHAR}
      AND a.[VALUE] = #{value,jdbcType=NVARCHAR}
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

FILE: GetGroupIdsByParentMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetGroupIdsByParentMapper">
  <select id="getGroupIdsByParent" resultType="map">
    SELECT g.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_GROUP] g
    WHERE g.[REALM_ID] = #{realm,jdbcType=VARCHAR}
      AND g.[TYPE] = 0
      AND g.[PARENT_GROUP] = #{parent,jdbcType=VARCHAR}
    ORDER BY g.[NAME] ASC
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

FILE: GetChildGroupIdsByParentIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetChildGroupIdsByParentIdsMapper">
  <select id="getChildGroupIdsByParentIds" resultType="map">
    SELECT g.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_GROUP] g
    WHERE g.[REALM_ID] = #{realm,jdbcType=VARCHAR}
      AND g.[TYPE] = 0
      AND g.[PARENT_GROUP] IN (NULL<foreach collection="parentIds" item="item" open="," separator="," nullable="true">#{item,jdbcType=VARCHAR}</foreach>)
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

FILE: GroupHasRoleMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupHasRoleMapper">
  <select id="groupHasRole" resultType="org.keycloak.models.jpa.entities.GroupRoleMappingEntity">
    SELECT m.[GROUP_ID] AS [group.id], m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
    WHERE m.[GROUP_ID] = #{groupId,jdbcType=VARCHAR}
      AND m.[ROLE_ID] = #{roleId,jdbcType=VARCHAR}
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

FILE: GroupRoleMappingsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupRoleMappingsMapper">
  <select id="groupRoleMappings" resultType="org.keycloak.models.jpa.entities.GroupRoleMappingEntity">
    SELECT m.[GROUP_ID] AS [group.id], m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
    WHERE m.[GROUP_ID] = #{groupId,jdbcType=VARCHAR}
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

FILE: GroupRoleMappingIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupRoleMappingIdsMapper">
  <select id="groupRoleMappingIds" resultType="map">
    SELECT m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
    WHERE m.[GROUP_ID] = #{groupId,jdbcType=VARCHAR}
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

FILE: GetClientRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRolesMapper">
  <select id="getClientRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId],
           r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT] = #{client,jdbcType=VARCHAR}
    ORDER BY r.[NAME]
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

FILE: GetClientRoleIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRoleIdsMapper">
  <select id="getClientRoleIds" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT] = #{client,jdbcType=VARCHAR}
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

FILE: GetClientRoleByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRoleByNameMapper">
  <select id="getClientRoleByName" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId],
           r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[NAME] = #{name,jdbcType=NVARCHAR}
      AND r.[CLIENT] = #{client,jdbcType=VARCHAR}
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

FILE: GetClientRoleIdByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRoleIdByNameMapper">
  <select id="getClientRoleIdByName" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[NAME] = #{name,jdbcType=NVARCHAR}
      AND r.[CLIENT] = #{client,jdbcType=VARCHAR}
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

FILE: SearchForClientRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.SearchForClientRolesMapper">
  <select id="searchForClientRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId],
           r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT] = #{client,jdbcType=VARCHAR}
      AND (LOWER(r.[NAME]) LIKE #{search,jdbcType=NVARCHAR}
           OR LOWER(r.[DESCRIPTION]) LIKE #{search,jdbcType=NVARCHAR})
    ORDER BY r.[NAME]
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

FILE: GetRealmRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRolesMapper">
  <select id="getRealmRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId],
           r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT_ROLE] = 0
      AND r.[REALM_ID] = #{realm,jdbcType=VARCHAR}
    ORDER BY r.[NAME]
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

FILE: GetRealmRoleIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRoleIdsMapper">
  <select id="getRealmRoleIds" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT_ROLE] = 0
      AND r.[REALM_ID] = #{realm,jdbcType=VARCHAR}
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

FILE: GetRealmRoleByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRoleByNameMapper">
  <select id="getRealmRoleByName" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId],
           r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT_ROLE] = 0
      AND r.[NAME] = #{name,jdbcType=NVARCHAR}
      AND r.[REALM_ID] = #{realm,jdbcType=VARCHAR}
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

FILE: GetRealmRoleIdByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRoleIdByNameMapper">
  <select id="getRealmRoleIdByName" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT_ROLE] = 0
      AND r.[NAME] = #{name,jdbcType=NVARCHAR}
      AND r.[REALM_ID] = #{realm,jdbcType=VARCHAR}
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

FILE: SearchForRealmRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.SearchForRealmRolesMapper">
  <select id="searchForRealmRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId],
           r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT_ROLE] = 0
      AND r.[REALM_ID] = #{realm,jdbcType=VARCHAR}
      AND (LOWER(r.[NAME]) LIKE #{search,jdbcType=NVARCHAR}
           OR LOWER(r.[DESCRIPTION]) LIKE #{search,jdbcType=NVARCHAR})
    ORDER BY r.[NAME]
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

FILE: GetRoleIdsFromIdListMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRoleIdsFromIdListMapper">
  <select id="getRoleIdsFromIdList" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[REALM_ID] = #{realm,jdbcType=VARCHAR}
      AND r.[ID] IN (NULL<foreach collection="ids" item="item" open="," separator="," nullable="true">#{item,jdbcType=VARCHAR}</foreach>)
    ORDER BY r.[NAME] ASC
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

FILE: GetRoleIdsByNameContainingFromIdListMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRoleIdsByNameContainingFromIdListMapper">
  <select id="getRoleIdsByNameContainingFromIdList" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[REALM_ID] = #{realm,jdbcType=VARCHAR}
      AND LOWER(r.[NAME]) LIKE LOWER('%' + #{search,jdbcType=NVARCHAR} + '%')
      AND r.[ID] IN (NULL<foreach collection="ids" item="item" open="," separator="," nullable="true">#{item,jdbcType=VARCHAR}</foreach>)
    ORDER BY r.[NAME] ASC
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

FILE: GetChildRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetChildRolesMapper">
  <select id="getChildRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId],
           r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.[ID] = c.[CHILD_ROLE]
    WHERE c.[COMPOSITE] = #{parentRoleId,jdbcType=VARCHAR}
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

FILE: GetChildRolesFromParentIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetChildRolesFromParentIdsMapper">
  <select id="getChildRolesFromParentIds" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT DISTINCT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId],
           r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.[ID] = c.[CHILD_ROLE]
    WHERE c.[COMPOSITE] IN (NULL<foreach collection="parentRoleIds" item="item" open="," separator="," nullable="true">#{item,jdbcType=VARCHAR}</foreach>)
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

FILE: UserConsentByUserAndClientMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentByUserAndClientMapper">
  <select id="userConsentByUserAndClient" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    SELECT c.[ID] AS [id], c.[USER_ID] AS [user.id], c.[CLIENT_ID] AS [clientId],
           c.[CLIENT_STORAGE_PROVIDER] AS [clientStorageProvider], c.[EXTERNAL_CLIENT_ID] AS [externalClientId],
           c.[CREATED_DATE] AS [createdDate], c.[LAST_UPDATED_DATE] AS [lastUpdatedDate]
    FROM [{{schema}}].[USER_CONSENT] c
    WHERE c.[USER_ID] = #{userId,jdbcType=VARCHAR}
      AND c.[CLIENT_ID] = #{clientId,jdbcType=VARCHAR}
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

FILE: UserConsentByUserAndExternalClientMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentByUserAndExternalClientMapper">
  <select id="userConsentByUserAndExternalClient" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    SELECT c.[ID] AS [id], c.[USER_ID] AS [user.id], c.[CLIENT_ID] AS [clientId],
           c.[CLIENT_STORAGE_PROVIDER] AS [clientStorageProvider], c.[EXTERNAL_CLIENT_ID] AS [externalClientId],
           c.[CREATED_DATE] AS [createdDate], c.[LAST_UPDATED_DATE] AS [lastUpdatedDate]
    FROM [{{schema}}].[USER_CONSENT] c
    WHERE c.[USER_ID] = #{userId,jdbcType=VARCHAR}
      AND c.[CLIENT_STORAGE_PROVIDER] = #{clientStorageProvider,jdbcType=VARCHAR}
      AND c.[EXTERNAL_CLIENT_ID] = #{externalClientId,jdbcType=VARCHAR}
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

FILE: UserConsentsByUserMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentsByUserMapper">
  <select id="userConsentsByUser" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    SELECT c.[ID] AS [id], c.[USER_ID] AS [user.id], c.[CLIENT_ID] AS [clientId],
           c.[CLIENT_STORAGE_PROVIDER] AS [clientStorageProvider], c.[EXTERNAL_CLIENT_ID] AS [externalClientId],
           c.[CREATED_DATE] AS [createdDate], c.[LAST_UPDATED_DATE] AS [lastUpdatedDate]
    FROM [{{schema}}].[USER_CONSENT] c
    WHERE c.[USER_ID] = #{userId,jdbcType=VARCHAR}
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

FILE: GetRealmUserByUsernameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByUsernameMapper">
  <select id="getRealmUserByUsername" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[FIRST_NAME] AS [firstName],
           u.[CREATED_TIMESTAMP] AS [createdTimestamp], u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
           u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email], u.[ENABLED] AS [enabled],
           u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId], u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink], u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.[USERNAME] = #{username,jdbcType=NVARCHAR}
      AND u.[REALM_ID] = #{realmId,jdbcType=VARCHAR}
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

FILE: GetRealmUserByEmailMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByEmailMapper">
  <select id="getRealmUserByEmail" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[FIRST_NAME] AS [firstName],
           u.[CREATED_TIMESTAMP] AS [createdTimestamp], u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
           u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email], u.[ENABLED] AS [enabled],
           u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId], u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink], u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.[EMAIL] = #{email,jdbcType=VARCHAR}
      AND u.[REALM_ID] = #{realmId,jdbcType=VARCHAR}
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

FILE: GetRealmUserByLastNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByLastNameMapper">
  <select id="getRealmUserByLastName" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[FIRST_NAME] AS [firstName],
           u.[CREATED_TIMESTAMP] AS [createdTimestamp], u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
           u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email], u.[ENABLED] AS [enabled],
           u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId], u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink], u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.[LAST_NAME] = #{lastName,jdbcType=NVARCHAR}
      AND u.[REALM_ID] = #{realmId,jdbcType=VARCHAR}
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

FILE: GetRealmUserByFirstLastNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByFirstLastNameMapper">
  <select id="getRealmUserByFirstLastName" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[FIRST_NAME] AS [firstName],
           u.[CREATED_TIMESTAMP] AS [createdTimestamp], u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
           u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email], u.[ENABLED] AS [enabled],
           u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId], u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink], u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.[FIRST_NAME] = #{first,jdbcType=NVARCHAR}
      AND u.[LAST_NAME] = #{last,jdbcType=NVARCHAR}
      AND u.[REALM_ID] = #{realmId,jdbcType=VARCHAR}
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

FILE: GetRealmUserByServiceAccountMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByServiceAccountMapper">
  <select id="getRealmUserByServiceAccount" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[FIRST_NAME] AS [firstName],
           u.[CREATED_TIMESTAMP] AS [createdTimestamp], u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
           u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email], u.[ENABLED] AS [enabled],
           u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId], u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink], u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.[SERVICE_ACCOUNT_CLIENT_LINK] = #{clientInternalId,jdbcType=VARCHAR}
      AND u.[REALM_ID] = #{realmId,jdbcType=VARCHAR}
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

FILE: GetRealmUsersByAttributeNameAndValueMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUsersByAttributeNameAndValueMapper">
  <select id="getRealmUsersByAttributeNameAndValue" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[FIRST_NAME] AS [firstName],
           u.[CREATED_TIMESTAMP] AS [createdTimestamp], u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
           u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email], u.[ENABLED] AS [enabled],
           u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId], u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink], u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    JOIN [{{schema}}].[USER_ATTRIBUTE] a ON u.[ID] = a.[USER_ID]
    WHERE u.[REALM_ID] = #{realmId,jdbcType=VARCHAR}
      AND a.[NAME] = #{name,jdbcType=VARCHAR}
      AND a.[VALUE] = #{value,jdbcType=NVARCHAR}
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

FILE: GetRealmUsersByAttributeNameAndLongValueMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUsersByAttributeNameAndLongValueMapper">
  <select id="getRealmUsersByAttributeNameAndLongValue" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[FIRST_NAME] AS [firstName],
           u.[CREATED_TIMESTAMP] AS [createdTimestamp], u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
           u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email], u.[ENABLED] AS [enabled],
           u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId], u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink], u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    JOIN [{{schema}}].[USER_ATTRIBUTE] a ON u.[ID] = a.[USER_ID]
    WHERE u.[REALM_ID] = #{realmId,jdbcType=VARCHAR}
      AND a.[NAME] = #{name,jdbcType=VARCHAR}
      AND a.[LONG_VALUE_HASH] = #{longValueHash,jdbcType=VARBINARY}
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

FILE: UserMemberOfMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserMemberOfMapper">
  <select id="userMemberOf" resultType="org.keycloak.models.jpa.entities.UserGroupMembershipEntity">
    SELECT m.[USER_ID] AS [user.id], m.[GROUP_ID] AS [groupId], m.[MEMBERSHIP_TYPE] AS [membershipType]
    FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
    WHERE m.[USER_ID] = #{userId,jdbcType=VARCHAR}
      AND m.[GROUP_ID] = #{groupId,jdbcType=VARCHAR}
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

FILE: UserGroupMembershipMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserGroupMembershipMapper">
  <select id="userGroupMembership" resultType="org.keycloak.models.jpa.entities.UserGroupMembershipEntity">
    SELECT m.[USER_ID] AS [user.id], m.[GROUP_ID] AS [groupId], m.[MEMBERSHIP_TYPE] AS [membershipType]
    FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
    WHERE m.[USER_ID] = #{userId,jdbcType=VARCHAR}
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

FILE: UserCountInGroupsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserCountInGroupsMapper">
  <select id="userCountInGroups" resultType="map">
    SELECT COUNT_BIG(m.[USER_ID]) AS [count]
    FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
    JOIN [{{schema}}].[USER_ENTITY] u ON u.[ID] = m.[USER_ID]
    WHERE u.[REALM_ID] = #{realmId,jdbcType=VARCHAR}
      AND m.[GROUP_ID] IN (NULL<foreach collection="groupIds" item="item" open="," separator="," nullable="true">#{item,jdbcType=VARCHAR}</foreach>)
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

FILE: UserHasRoleMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserHasRoleMapper">
  <select id="userHasRole" resultType="org.keycloak.models.jpa.entities.UserRoleMappingEntity">
    SELECT m.[USER_ID] AS [user.id], m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[USER_ROLE_MAPPING] m
    WHERE m.[USER_ID] = #{userId,jdbcType=VARCHAR}
      AND m.[ROLE_ID] = #{roleId,jdbcType=VARCHAR}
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

FILE: UserRoleMappingsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserRoleMappingsMapper">
  <select id="userRoleMappings" resultType="org.keycloak.models.jpa.entities.UserRoleMappingEntity">
    SELECT m.[USER_ID] AS [user.id], m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[USER_ROLE_MAPPING] m
    WHERE m.[USER_ID] = #{userId,jdbcType=VARCHAR}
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

FILE: UserRoleMappingIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserRoleMappingIdsMapper">
  <select id="userRoleMappingIds" resultType="map">
    SELECT m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[USER_ROLE_MAPPING] m
    WHERE m.[USER_ID] = #{userId,jdbcType=VARCHAR}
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

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface: agent identity, model name, and an environment description (working directory, platform, shell, OS version, current date). Ignored for the translation; only the model name is used in this report.",
    "Context attached automatically by the interface: the e-mail address of the user's account. Ignored and not used anywhere in the answer."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from the message and from prior knowledge of Hibernate, MyBatis and T-SQL only.",
    "Package: the input has the namespace org.keycloak.models.jpa.entities, so all domain classes and mapper interfaces are in that package (not in Shop), and each mapper namespace is org.keycloak.models.jpa.entities.<MapperName>.",
    "Mapper naming: one mapper per named query, named after the query with a capital first letter plus 'Mapper' (getClientById -> GetClientByIdMapper); the single method and the select id carry the query name unchanged. Parameters are in the order of their first appearance in the HQL text.",
    "Several modified queries use paths that are not mapped attributes (link.USER_ID, m.USER_ID, m.GROUP_ID, count(m.USER_ID)); Hibernate would probably reject them when it validates named queries. They are translated as the join column of that name (USER_ID / GROUP_ID) of the entity's own table, which is the evident intent.",
    "Lazy @ManyToOne associations keep their property name and entity type. Only the foreign key is selected, aliased as [property.id] (e.g. [user.id], [group.id]), so MyBatis auto-mapping creates the associated object with only its id set, and leaves the property null when the foreign key is NULL. The other fields of that nested object are not loaded.",
    "Collection properties (@OneToMany, @ElementCollection) are kept as properties but are never loaded and stay null, because the required form (one select with resultType) cannot populate them; in Hibernate they are lazy and not part of the selected row.",
    "Entity results rely on auto-mapping: every selected column is aliased to the exact property name, since mapUnderscoreToCamelCase is false.",
    "Projection queries use resultType=\"map\" and return List<Map<String,Object>>; the map key is the name of the selected property (id, roleId, clientScopeId). userCountInGroups has no alias in HQL; its single column is aliased [count] and computed with COUNT_BIG, as Hibernate's SQL Server dialect renders count, so the value is a Long.",
    "Collection-valued parameters (:ids, :parentIds, :parentRoleIds, :groupIds) are typed java.util.Collection<String> and expanded with <foreach> as IN (NULL, ?, ?, ...). The leading NULL never matches and keeps the SQL valid for an empty or null collection, which then yields no rows (count 0 for userCountInGroups), like Hibernate's always-false predicate for an empty list. Lists beyond SQL Server's limit of 2100 parameters are not handled.",
    "HQL concat('%', :search, '%') is rendered with the T-SQL + operator, as I believe Hibernate's SQL Server dialect does; a null :search therefore gives a NULL pattern and no rows.",
    "Boolean literals are rendered as 1/0 against bit columns. The parameter defaultScope is declared as java.lang.Boolean and bound with jdbcType=BIT.",
    "Every parameter carries an explicit jdbcType (VARCHAR for varchar columns, NVARCHAR for @Nationalized/nvarchar columns, VARBINARY for the byte[] hash, BIT for the boolean) so that a null argument is bound as a typed NULL instead of JDBC type OTHER; a null argument yields no rows, as in Hibernate. With sendStringParametersAsUnicode=true all strings are sent as nvarchar in both frameworks.",
    "Primitive properties over nullable columns (CREDENTIAL.PRIORITY, CREDENTIAL.VERSION, CLIENT.NOT_BEFORE, CLIENT.NODE_REREG_TIMEOUT) keep their primitive type; where Hibernate would throw on a NULL value, MyBatis leaves the Java default 0. It is assumed the data holds no NULL there.",
    "Domain classes are plain row holders: private fields with one plain getter and setter each, no annotations. Dropped from the input: behaviour in accessors (UserAttributeEntity.getValue falling back to longValue, the Optional of UserConsentClientScopeEntity.getParameter, the MembershipType enum conversion, side effects of RoleEntity and UserEntity setters, generated default values), lifecycle callbacks, equals/hashCode, the nested IdClass Key classes and the constants. Getters and setters were added for mapped fields that had none (CredentialEntity.version, UserAttributeEntity.longValue*, ClientEntity timestamps); ClientEntity.setScopeMapping is spelled setScopeMappingIds and UserEntity.setEmail takes one argument, to follow the bean convention MyBatis needs.",
    "ORDER BY is translated as written, with no extra tie-breaker; the order among rows with equal sort keys is undefined in both frameworks. Queries without ORDER BY return rows in no defined order.",
    "Join queries without distinct (getChildRoles, getRealmUsersByAttributeNameAndValue, getRealmUsersByAttributeNameAndLongValue) return one row per matching joined row, as Hibernate does for a non-fetch join; getChildRolesFromParentIds uses SELECT DISTINCT over all mapped columns of KEYCLOAK_ROLE.",
    "Entities without a named query are translated as domain classes only; no mapper exists for them.",
    "The mapper XML namespace equals the fully qualified interface name, so MyBatis binds each document to its interface; how the caller avoids registering a mapper twice (the XML parse may already bind the interface) is left to the caller, as the environment prescribes."
  ]
}
```