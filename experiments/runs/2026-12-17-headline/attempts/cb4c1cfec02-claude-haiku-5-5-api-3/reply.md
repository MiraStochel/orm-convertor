FILE: ClientAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;
import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Table(name = "CLIENT_ATTRIBUTES", schema = "{{schema}}")
@Entity
@IdClass(ClientAttributeEntity.Key.class)
public class ClientAttributeEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CLIENT_ID")
    protected ClientEntity client;

    @Id
    @Column(name = "NAME")
    protected String name;

    @Column(name = "VALUE")
    protected String value;

    public ClientEntity getClient() { return client; }
    public void setClient(ClientEntity client) { this.client = client; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }

    public static class Key implements Serializable {

        protected String client;
        protected String name;

        public Key() {
        }

        public Key(String client, String name) {
            this.client = client;
            this.name = name;
        }

        public String getClient() { return client; }
        public String getName() { return name; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Key key)) return false;
            return Objects.equals(client, key.client) && Objects.equals(name, key.name);
        }

        @Override
        public int hashCode() {
            return Objects.hash(client, name);
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ClientAttributeEntity that)) return false;
        return Objects.equals(client, that.client) && Objects.equals(name, that.name);
    }

    @Override
    public int hashCode() {
        return Objects.hash(client, name);
    }
}
```

FILE: ClientEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.HashSet;
import java.util.LinkedList;
import java.util.Set;

import jakarta.persistence.CascadeType;
import jakarta.persistence.CollectionTable;
import jakarta.persistence.Column;
import jakarta.persistence.ElementCollection;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToMany;
import jakarta.persistence.PrePersist;
import jakarta.persistence.PreUpdate;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

@Entity
@Table(name = "CLIENT", schema = "{{schema}}", uniqueConstraints = {@UniqueConstraint(columnNames = {"REALM_ID", "CLIENT_ID"})})
public class ClientEntity {

    public static final int ID_MAX_LENGTH = 36;

    @Id
    @Column(name = "ID", length = ID_MAX_LENGTH)
    private String id;

    @Column(name = "NAME")
    private String name;

    @Column(name = "DESCRIPTION")
    private String description;

    @Column(name = "CLIENT_ID")
    private String clientId;

    @Column(name = "ENABLED")
    private boolean enabled;

    @Column(name = "ALWAYS_DISPLAY_IN_CONSOLE")
    private boolean alwaysDisplayInConsole;

    @Column(name = "SECRET")
    private String secret;

    @Column(name = "REGISTRATION_TOKEN")
    private String registrationToken;

    @Column(name = "CLIENT_AUTHENTICATOR_TYPE")
    private String clientAuthenticatorType;

    @Column(name = "NOT_BEFORE")
    private int notBefore;

    @Column(name = "PUBLIC_CLIENT")
    private boolean publicClient;

    @Column(name = "PROTOCOL")
    private String protocol;

    @Column(name = "FRONTCHANNEL_LOGOUT")
    private boolean frontchannelLogout;

    @Column(name = "FULL_SCOPE_ALLOWED")
    private boolean fullScopeAllowed;

    @Column(name = "REALM_ID")
    protected String realmId;

    @Column(name = "CREATED_TIMESTAMP")
    private Long createdTimestamp;

    @Column(name = "LAST_MODIFIED_TIMESTAMP")
    private Long lastModifiedTimestamp;

    @ElementCollection
    @Column(name = "VALUE")
    @CollectionTable(name = "WEB_ORIGINS", schema = "{{schema}}", joinColumns = {@JoinColumn(name = "CLIENT_ID")})
    protected Set<String> webOrigins;

    @ElementCollection
    @Column(name = "VALUE")
    @CollectionTable(name = "REDIRECT_URIS", schema = "{{schema}}", joinColumns = {@JoinColumn(name = "CLIENT_ID")})
    protected Set<String> redirectUris;

    @OneToMany(cascade = {CascadeType.REMOVE}, orphanRemoval = true, mappedBy = "client")
    protected Collection<ClientAttributeEntity> attributes = new LinkedList<>();

    // The element collection "authFlowBindings" (Map over CLIENT_AUTH_FLOW_BINDINGS) is left out, as in the input.

    @OneToMany(cascade = {CascadeType.REMOVE}, orphanRemoval = true, mappedBy = "client")
    Collection<ProtocolMapperEntity> protocolMappers = new LinkedList<>();

    @Column(name = "SURROGATE_AUTH_REQUIRED")
    private boolean surrogateAuthRequired;

    @Column(name = "ROOT_URL")
    private String rootUrl;

    @Column(name = "BASE_URL")
    private String baseUrl;

    @Column(name = "MANAGEMENT_URL")
    private String managementUrl;

    @Column(name = "BEARER_ONLY")
    private boolean bearerOnly;

    @Column(name = "CONSENT_REQUIRED")
    private boolean consentRequired;

    @Column(name = "STANDARD_FLOW_ENABLED")
    private boolean standardFlowEnabled;

    @Column(name = "IMPLICIT_FLOW_ENABLED")
    private boolean implicitFlowEnabled;

    @Column(name = "DIRECT_ACCESS_GRANTS_ENABLED")
    private boolean directAccessGrantsEnabled;

    @Column(name = "SERVICE_ACCOUNTS_ENABLED")
    private boolean serviceAccountsEnabled;

    @Column(name = "NODE_REREG_TIMEOUT")
    private int nodeReRegistrationTimeout;

    @ElementCollection
    @Column(name = "ROLE_ID")
    @CollectionTable(name = "SCOPE_MAPPING", schema = "{{schema}}", joinColumns = {@JoinColumn(name = "CLIENT_ID")})
    private Set<String> scopeMappingIds;

    // The element collection "registeredNodes" (Map over CLIENT_NODE_REGISTRATIONS) is left out, as in the input.

    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }

    public Long getCreatedTimestamp() { return createdTimestamp; }
    public void setCreatedTimestamp(Long createdTimestamp) { this.createdTimestamp = createdTimestamp; }

    public Long getLastModifiedTimestamp() { return lastModifiedTimestamp; }
    public void setLastModifiedTimestamp(Long lastModifiedTimestamp) { this.lastModifiedTimestamp = lastModifiedTimestamp; }

    @PrePersist
    public void updateTimestampsOnCreate() {
        long now = System.currentTimeMillis();
        if (createdTimestamp == null) {
            createdTimestamp = now;
        }
        if (lastModifiedTimestamp == null) {
            lastModifiedTimestamp = createdTimestamp;
        }
    }

    @PreUpdate
    public void updateLastModifiedTimestamp() {
        lastModifiedTimestamp = System.currentTimeMillis();
    }

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }

    public boolean isEnabled() { return enabled; }
    public void setEnabled(boolean enabled) { this.enabled = enabled; }

    public boolean isAlwaysDisplayInConsole() { return alwaysDisplayInConsole; }
    public void setAlwaysDisplayInConsole(boolean alwaysDisplayInConsole) { this.alwaysDisplayInConsole = alwaysDisplayInConsole; }

    public String getClientId() { return clientId; }
    public void setClientId(String clientId) { this.clientId = clientId; }

    public Set<String> getWebOrigins() {
        if (webOrigins == null) {
            webOrigins = new HashSet<>();
        }
        return webOrigins;
    }
    public void setWebOrigins(Set<String> webOrigins) { this.webOrigins = webOrigins; }

    public Set<String> getRedirectUris() {
        if (redirectUris == null) {
            redirectUris = new HashSet<>();
        }
        return redirectUris;
    }
    public void setRedirectUris(Set<String> redirectUris) { this.redirectUris = redirectUris; }

    public String getClientAuthenticatorType() { return clientAuthenticatorType; }
    public void setClientAuthenticatorType(String clientAuthenticatorType) { this.clientAuthenticatorType = clientAuthenticatorType; }

    public String getSecret() { return secret; }
    public void setSecret(String secret) { this.secret = secret; }

    public String getRegistrationToken() { return registrationToken; }
    public void setRegistrationToken(String registrationToken) { this.registrationToken = registrationToken; }

    public int getNotBefore() { return notBefore; }
    public void setNotBefore(int notBefore) { this.notBefore = notBefore; }

    public boolean isPublicClient() { return publicClient; }
    public void setPublicClient(boolean publicClient) { this.publicClient = publicClient; }

    public boolean isFullScopeAllowed() { return fullScopeAllowed; }
    public void setFullScopeAllowed(boolean fullScopeAllowed) { this.fullScopeAllowed = fullScopeAllowed; }

    public Collection<ClientAttributeEntity> getAttributes() {
        if (attributes == null) {
            attributes = new LinkedList<>();
        }
        return attributes;
    }
    public void setAttributes(Collection<ClientAttributeEntity> attributes) { this.attributes = attributes; }

    public String getProtocol() { return protocol; }
    public void setProtocol(String protocol) { this.protocol = protocol; }

    public boolean isFrontchannelLogout() { return frontchannelLogout; }
    public void setFrontchannelLogout(boolean frontchannelLogout) { this.frontchannelLogout = frontchannelLogout; }

    public Collection<ProtocolMapperEntity> getProtocolMappers() {
        if (protocolMappers == null) {
            protocolMappers = new LinkedList<>();
        }
        return protocolMappers;
    }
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

    public Set<String> getScopeMappingIds() {
        if (scopeMappingIds == null) {
            scopeMappingIds = new HashSet<>();
        }
        return scopeMappingIds;
    }
    public void setScopeMappingIds(Set<String> scopeMappingIds) { this.scopeMappingIds = scopeMappingIds; }
    public void setScopeMapping(Set<String> scopeMappingIds) { this.scopeMappingIds = scopeMappingIds; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ClientEntity that)) return false;
        return id.equals(that.getId());
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: ClientScopeAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;
import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Table(name = "CLIENT_SCOPE_ATTRIBUTES", schema = "{{schema}}")
@Entity
@IdClass(ClientScopeAttributeEntity.Key.class)
public class ClientScopeAttributeEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "SCOPE_ID")
    protected ClientScopeEntity clientScope;

    @Id
    @Column(name = "NAME")
    protected String name;

    @Column(name = "VALUE", length = 2048)
    protected String value;

    public ClientScopeEntity getClientScope() { return clientScope; }
    public void setClientScope(ClientScopeEntity clientScope) { this.clientScope = clientScope; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }

    public static class Key implements Serializable {

        protected String clientScope;
        protected String name;

        public Key() {
        }

        public Key(String clientScope, String name) {
            this.clientScope = clientScope;
            this.name = name;
        }

        public String getClientScope() { return clientScope; }
        public String getName() { return name; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Key key)) return false;
            return Objects.equals(clientScope, key.clientScope) && Objects.equals(name, key.name);
        }

        @Override
        public int hashCode() {
            return Objects.hash(clientScope, name);
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ClientScopeAttributeEntity that)) return false;
        return Objects.equals(clientScope, that.clientScope) && Objects.equals(name, that.name);
    }

    @Override
    public int hashCode() {
        return Objects.hash(clientScope, name);
    }
}
```

FILE: ClientScopeClientMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;
import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

/**
 * Binding between client and clientScope.
 */
@Entity
@Table(name = "CLIENT_SCOPE_CLIENT", schema = "{{schema}}")
@IdClass(ClientScopeClientMappingEntity.Key.class)
public class ClientScopeClientMappingEntity {

    @Id
    @Column(name = "SCOPE_ID")
    protected String clientScopeId;

    @Id
    @Column(name = "CLIENT_ID")
    protected String clientId;

    @Column(name = "DEFAULT_SCOPE")
    protected boolean defaultScope;

    public String getClientScopeId() { return clientScopeId; }
    public void setClientScopeId(String clientScopeId) { this.clientScopeId = clientScopeId; }
    public String getClientId() { return clientId; }
    public void setClientId(String clientId) { this.clientId = clientId; }
    public boolean isDefaultScope() { return defaultScope; }
    public void setDefaultScope(boolean defaultScope) { this.defaultScope = defaultScope; }

    public static class Key implements Serializable {

        protected String clientScopeId;
        protected String clientId;

        public Key() {
        }

        public Key(String clientScopeId, String clientId) {
            this.clientScopeId = clientScopeId;
            this.clientId = clientId;
        }

        public String getClientScopeId() { return clientScopeId; }
        public String getClientId() { return clientId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Key key)) return false;
            return Objects.equals(clientScopeId, key.clientScopeId) && Objects.equals(clientId, key.clientId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(clientScopeId, clientId);
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ClientScopeClientMappingEntity that)) return false;
        return Objects.equals(clientScopeId, that.clientScopeId) && Objects.equals(clientId, that.clientId);
    }

    @Override
    public int hashCode() {
        return Objects.hash(clientScopeId, clientId);
    }
}
```

FILE: ClientScopeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.HashSet;
import java.util.LinkedList;
import java.util.Set;

import jakarta.persistence.CascadeType;
import jakarta.persistence.CollectionTable;
import jakarta.persistence.Column;
import jakarta.persistence.ElementCollection;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

@Entity
@Table(name = "CLIENT_SCOPE", schema = "{{schema}}", uniqueConstraints = {@UniqueConstraint(columnNames = {"REALM_ID", "NAME"})})
public class ClientScopeEntity {

    @Id
    @Column(name = "ID", length = 36)
    private String id;

    @Column(name = "NAME")
    private String name;

    @Column(name = "DESCRIPTION")
    private String description;

    @OneToMany(cascade = {CascadeType.REMOVE}, orphanRemoval = true, mappedBy = "clientScope")
    Collection<ProtocolMapperEntity> protocolMappers = new LinkedList<>();

    @Column(name = "REALM_ID")
    protected String realmId;

    @Column(name = "PROTOCOL")
    private String protocol;

    @OneToMany(cascade = {CascadeType.REMOVE}, orphanRemoval = true, mappedBy = "clientScope")
    protected Collection<ClientScopeAttributeEntity> attributes = new LinkedList<>();

    @ElementCollection
    @Column(name = "ROLE_ID")
    @CollectionTable(name = "CLIENT_SCOPE_ROLE_MAPPING", schema = "{{schema}}", joinColumns = {@JoinColumn(name = "SCOPE_ID")})
    private Set<String> scopeMappingIds = new HashSet<>();

    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }
    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }

    public Collection<ProtocolMapperEntity> getProtocolMappers() {
        if (protocolMappers == null) {
            protocolMappers = new LinkedList<>();
        }
        return protocolMappers;
    }
    public void setProtocolMappers(Collection<ProtocolMapperEntity> protocolMappers) { this.protocolMappers = protocolMappers; }

    public String getProtocol() { return protocol; }
    public void setProtocol(String protocol) { this.protocol = protocol; }

    public Collection<ClientScopeAttributeEntity> getAttributes() {
        if (attributes == null) {
            attributes = new LinkedList<>();
        }
        return attributes;
    }
    public void setAttributes(Collection<ClientScopeAttributeEntity> attributes) { this.attributes = attributes; }

    public Set<String> getScopeMappingIds() { return scopeMappingIds; }
    public void setScopeMappingIds(Set<String> scopeMappingIds) { this.scopeMappingIds = scopeMappingIds; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ClientScopeEntity that)) return false;
        return id.equals(that.getId());
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: ClientScopeRoleMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;
import java.util.Objects;

import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Table(name = "CLIENT_SCOPE_ROLE_MAPPING", schema = "{{schema}}")
@Entity
@IdClass(ClientScopeRoleMappingEntity.Key.class)
public class ClientScopeRoleMappingEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "SCOPE_ID")
    protected ClientScopeEntity clientScope;

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ROLE_ID")
    protected RoleEntity role;

    public ClientScopeEntity getClientScope() { return clientScope; }
    public void setClientScope(ClientScopeEntity clientScope) { this.clientScope = clientScope; }
    public RoleEntity getRole() { return role; }
    public void setRole(RoleEntity role) { this.role = role; }

    public static class Key implements Serializable {

        protected String clientScope;
        protected String role;

        public Key() {
        }

        public Key(String clientScope, String role) {
            this.clientScope = clientScope;
            this.role = role;
        }

        public String getClientScope() { return clientScope; }
        public String getRole() { return role; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Key key)) return false;
            return Objects.equals(clientScope, key.clientScope) && Objects.equals(role, key.role);
        }

        @Override
        public int hashCode() {
            return Objects.hash(clientScope, role);
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ClientScopeRoleMappingEntity that)) return false;
        return Objects.equals(clientScope, that.clientScope) && Objects.equals(role, that.role);
    }

    @Override
    public int hashCode() {
        return Objects.hash(clientScope, role);
    }
}
```

FILE: CompositeRoleEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;
import java.util.Objects;

import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

/**
 * Manage composite role relations.
 */
@Entity
@Table(name = "COMPOSITE_ROLE", schema = "{{schema}}")
@IdClass(CompositeRoleEntity.Key.class)
public class CompositeRoleEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "COMPOSITE")
    private RoleEntity parentRole;

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CHILD_ROLE")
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

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof CompositeRoleEntity that)) return false;
        return Objects.equals(parentRole, that.parentRole) && Objects.equals(childRole, that.childRole);
    }

    @Override
    public int hashCode() {
        return Objects.hash(childRole, parentRole);
    }

    public static class Key implements Serializable {

        private String childRole;
        private String parentRole;

        public Key() {
        }

        public Key(String parentRole, String childRole) {
            this.childRole = childRole;
            this.parentRole = parentRole;
        }

        public String getChildRole() { return childRole; }
        public void setChildRole(String childRole) { this.childRole = childRole; }
        public String getParentRole() { return parentRole; }
        public void setParentRole(String parentRole) { this.parentRole = parentRole; }

        @Override
        public boolean equals(Object o) {
            if (!(o instanceof Key key)) return false;
            return Objects.equals(childRole, key.childRole) && Objects.equals(parentRole, key.parentRole);
        }

        @Override
        public int hashCode() {
            return Objects.hash(childRole, parentRole);
        }
    }
}
```

FILE: CredentialEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import jakarta.persistence.Version;

@Table(name = "CREDENTIAL", schema = "{{schema}}")
@Entity
public class CredentialEntity {

    @Id
    @Column(name = "ID", length = 36)
    protected String id;

    @Column(name = "TYPE")
    protected String type;

    @Column(name = "USER_LABEL")
    protected String userLabel;

    @Column(name = "CREATED_DATE")
    protected Long createdDate;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "USER_ID")
    protected UserEntity user;

    @Column(name = "SECRET_DATA")
    protected String secretData;

    @Column(name = "CREDENTIAL_DATA")
    protected String credentialData;

    @Column(name = "PRIORITY")
    protected int priority;

    @Deprecated
    @Column(name = "SALT")
    protected byte[] salt;

    @Version
    @Column(name = "VERSION")
    private int version;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getType() { return type; }
    public void setType(String type) { this.type = type; }
    public String getUserLabel() { return userLabel; }
    public void setUserLabel(String userLabel) { this.userLabel = userLabel; }
    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }

    @Deprecated
    public byte[] getSalt() { return salt; }

    @Deprecated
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

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof CredentialEntity that)) return false;
        return id.equals(that.getId());
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: FederatedIdentityEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;
import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Table(name = "FEDERATED_IDENTITY", schema = "{{schema}}")
@Entity
@IdClass(FederatedIdentityEntity.Key.class)
public class FederatedIdentityEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "USER_ID")
    private UserEntity user;

    @Column(name = "REALM_ID")
    protected String realmId;

    @Id
    @Column(name = "IDENTITY_PROVIDER")
    protected String identityProvider;

    @Column(name = "FEDERATED_USER_ID")
    protected String userId;

    @Column(name = "FEDERATED_USERNAME")
    protected String userName;

    @Column(name = "TOKEN")
    protected String token;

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
    public void setToken(String token) { this.token = token; }
    public String getToken() { return token; }

    public static class Key implements Serializable {

        protected String user;
        protected String identityProvider;

        public Key() {
        }

        public Key(String user, String identityProvider) {
            this.user = user;
            this.identityProvider = identityProvider;
        }

        public String getUser() { return user; }
        public String getIdentityProvider() { return identityProvider; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Key key)) return false;
            return Objects.equals(user, key.user) && Objects.equals(identityProvider, key.identityProvider);
        }

        @Override
        public int hashCode() {
            return Objects.hash(user, identityProvider);
        }

        @Override
        public String toString() {
            return "FederatedIdentityEntity.Key [user=" + user + ", identityProvider=" + identityProvider + "]";
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof FederatedIdentityEntity that)) return false;
        return Objects.equals(user, that.user) && Objects.equals(identityProvider, that.identityProvider);
    }

    @Override
    public int hashCode() {
        return Objects.hash(user, identityProvider);
    }
}
```

FILE: GroupAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Table(name = "GROUP_ATTRIBUTE", schema = "{{schema}}")
@Entity
public class GroupAttributeEntity {

    @Id
    @Column(name = "ID", length = 36)
    protected String id;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "GROUP_ID")
    protected GroupEntity group;

    @Column(name = "NAME")
    protected String name;

    @Column(name = "VALUE")
    protected String value;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }
    public GroupEntity getGroup() { return group; }
    public void setGroup(GroupEntity group) { this.group = group; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof GroupAttributeEntity that)) return false;
        return id.equals(that.getId());
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: GroupEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.LinkedList;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

@Entity
@Table(name = "KEYCLOAK_GROUP", schema = "{{schema}}",
        uniqueConstraints = {@UniqueConstraint(columnNames = {"REALM_ID", "PARENT_GROUP", "NAME"})})
public class GroupEntity {

    /**
     * ID set in the PARENT column to mark the group as top level.
     */
    public static String TOP_PARENT_ID = " ";

    @Id
    @Column(name = "ID", length = 36)
    protected String id;

    @Column(name = "NAME")
    protected String name;

    @Column(name = "DESCRIPTION")
    protected String description;

    @Column(name = "PARENT_GROUP")
    private String parentId;

    @Column(name = "REALM_ID")
    private String realm;

    @Column(name = "TYPE")
    private int type;

    @Column(name = "CREATED_TIMESTAMP")
    private Long createdTimestamp;

    @Column(name = "LAST_MODIFIED_TIMESTAMP")
    private Long lastModifiedTimestamp;

    // The association "organization" (OrganizationEntity, outside the excerpt) is read as the column it stands on.
    @Column(name = "ORG_ID")
    private String organizationId;

    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = true, mappedBy = "group")
    protected Collection<GroupAttributeEntity> attributes = new LinkedList<>();

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }

    public Collection<GroupAttributeEntity> getAttributes() {
        if (attributes == null) {
            attributes = new LinkedList<>();
        }
        return attributes;
    }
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

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof GroupEntity that)) return false;
        return id.equals(that.id);
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: GroupRoleMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;
import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Table(name = "GROUP_ROLE_MAPPING", schema = "{{schema}}")
@Entity
@IdClass(GroupRoleMappingEntity.Key.class)
public class GroupRoleMappingEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "GROUP_ID")
    protected GroupEntity group;

    @Id
    @Column(name = "ROLE_ID")
    protected String roleId;

    public GroupEntity getGroup() { return group; }
    public void setGroup(GroupEntity group) { this.group = group; }
    public String getRoleId() { return roleId; }
    public void setRoleId(String roleId) { this.roleId = roleId; }

    public static class Key implements Serializable {

        protected String group;
        protected String roleId;

        public Key() {
        }

        public Key(String group, String roleId) {
            this.group = group;
            this.roleId = roleId;
        }

        public String getGroup() { return group; }
        public String getRoleId() { return roleId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Key key)) return false;
            return Objects.equals(group, key.group) && Objects.equals(roleId, key.roleId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(group, roleId);
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof GroupRoleMappingEntity that)) return false;
        return Objects.equals(group, that.group) && Objects.equals(roleId, that.roleId);
    }

    @Override
    public int hashCode() {
        return Objects.hash(group, roleId);
    }
}
```

FILE: ProtocolMapperEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PROTOCOL_MAPPER", schema = "{{schema}}")
public class ProtocolMapperEntity {

    @Id
    @Column(name = "ID", length = 36)
    protected String id;

    @Column(name = "NAME")
    protected String name;

    @Column(name = "PROTOCOL")
    protected String protocol;

    @Column(name = "PROTOCOL_MAPPER_NAME")
    protected String protocolMapper;

    // The element collection "config" (Map over PROTOCOL_MAPPER_CONFIG) is left out, as in the input.

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CLIENT_ID")
    private ClientEntity client;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CLIENT_SCOPE_ID")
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

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ProtocolMapperEntity that)) return false;
        return id.equals(that.id);
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: RoleAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Table(name = "ROLE_ATTRIBUTE", schema = "{{schema}}")
@Entity
public class RoleAttributeEntity {

    @Id
    @Column(name = "ID", length = 36)
    protected String id;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ROLE_ID")
    protected RoleEntity role;

    @Column(name = "NAME")
    protected String name;

    @Column(name = "VALUE")
    protected String value;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }
    public RoleEntity getRole() { return role; }
    public void setRole(RoleEntity role) { this.role = role; }

    @Override
    public boolean equals(Object o) {
        boolean result = false;
        if (o instanceof RoleAttributeEntity otherRole) {
            result = id.equals(otherRole.id);
        }
        return result;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: RoleEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.LinkedList;
import java.util.List;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

@Entity
@Table(name = "KEYCLOAK_ROLE", schema = "{{schema}}", uniqueConstraints = {
        @UniqueConstraint(columnNames = {"NAME", "CLIENT_REALM_CONSTRAINT"})
})
public class RoleEntity {

    @Id
    @Column(name = "ID", length = 36)
    private String id;

    @Column(name = "NAME")
    private String name;

    @Column(name = "DESCRIPTION")
    private String description;

    @Column(name = "REALM_ID")
    private String realmId;

    @Column(name = "CLIENT_ROLE")
    private boolean clientRole;

    @Column(name = "CLIENT")
    private String clientId;

    @Column(name = "CLIENT_REALM_CONSTRAINT", length = 36)
    private String clientRealmConstraint;

    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = false, mappedBy = "role")
    protected List<RoleAttributeEntity> attributes = new LinkedList<>();

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getRealmId() { return realmId; }

    public void setRealmId(String realmId) {
        this.realmId = realmId;
        this.clientRealmConstraint = realmId;
    }

    public List<RoleAttributeEntity> getAttributes() {
        if (attributes == null) {
            attributes = new LinkedList<>();
        }
        return attributes;
    }
    public void setAttributes(List<RoleAttributeEntity> attributes) { this.attributes = attributes; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public boolean isClientRole() { return clientRole; }
    public void setClientRole(boolean clientRole) { this.clientRole = clientRole; }
    public String getClientId() { return clientId; }

    public void setClientId(String clientId) {
        this.clientId = clientId;
        this.clientRealmConstraint = clientId;
    }

    public String getClientRealmConstraint() { return clientRealmConstraint; }
    public void setClientRealmConstraint(String clientRealmConstraint) { this.clientRealmConstraint = clientRealmConstraint; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof RoleEntity that)) return false;
        return id.equals(that.getId());
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: UserAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Table(name = "USER_ATTRIBUTE", schema = "{{schema}}")
@Entity
public class UserAttributeEntity {

    @Id
    @Column(name = "ID", length = 36)
    protected String id;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "USER_ID")
    protected UserEntity user;

    @Column(name = "NAME")
    protected String name;

    @Column(name = "VALUE")
    protected String value;

    @Column(name = "LONG_VALUE_HASH")
    private byte[] longValueHash;

    @Column(name = "LONG_VALUE_HASH_LOWER_CASE")
    private byte[] longValueHashLowerCase;

    @Column(name = "LONG_VALUE")
    private String longValue;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public String getValue() {
        if (value != null && longValue != null) {
            throw new IllegalStateException(String.format("User with id %s should not have set both `value` and `longValue` for attribute %s.", user.getId(), name));
        }
        return value != null ? value : longValue;
    }

    public void setValue(String value) {
        if (value == null) {
            this.value = null;
            this.longValue = null;
            this.longValueHash = null;
            this.longValueHashLowerCase = null;
        } else if (value.length() > 255) {
            this.value = null;
            this.longValue = value;
            this.longValueHash = hashForAttributeValue(value);
            this.longValueHashLowerCase = hashForAttributeValue(value.toLowerCase());
        } else {
            this.value = value;
            this.longValue = null;
            this.longValueHash = null;
            this.longValueHashLowerCase = null;
        }
    }

    public byte[] getLongValueHash() { return longValueHash; }
    public void setLongValueHash(byte[] longValueHash) { this.longValueHash = longValueHash; }
    public byte[] getLongValueHashLowerCase() { return longValueHashLowerCase; }
    public void setLongValueHashLowerCase(byte[] longValueHashLowerCase) { this.longValueHashLowerCase = longValueHashLowerCase; }
    public String getLongValue() { return longValue; }
    public void setLongValue(String longValue) { this.longValue = longValue; }
    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }

    // Reconstruction of the project's JpaHashUtils (not on the class path): SHA-512 over the UTF-8 bytes.
    private static byte[] hashForAttributeValue(String value) {
        try {
            return MessageDigest.getInstance("SHA-512").digest(value.getBytes(StandardCharsets.UTF_8));
        } catch (NoSuchAlgorithmException e) {
            throw new IllegalStateException(e);
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof UserAttributeEntity that)) return false;
        return id.equals(that.getId());
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: UserConsentClientScopeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;
import java.util.Objects;
import java.util.Optional;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "USER_CONSENT_CLIENT_SCOPE", schema = "{{schema}}")
@IdClass(UserConsentClientScopeEntity.Key.class)
public class UserConsentClientScopeEntity {

    public static String NOT_AVAILABLE_PARAM = "#N A#";

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "USER_CONSENT_ID")
    protected UserConsentEntity userConsent;

    @Id
    @Column(name = "SCOPE_ID")
    protected String scopeId;

    @Id
    @Column(name = "PARAMETER")
    protected String parameter;

    public UserConsentEntity getUserConsent() { return userConsent; }
    public void setUserConsent(UserConsentEntity userConsent) { this.userConsent = userConsent; }
    public String getScopeId() { return scopeId; }
    public void setScopeId(String scopeId) { this.scopeId = scopeId; }

    public Optional<String> getParameter() {
        return Optional.ofNullable(NOT_AVAILABLE_PARAM.equals(parameter) ? null : parameter);
    }

    public void setParameter(String parameter) {
        this.parameter = parameter == null ? NOT_AVAILABLE_PARAM : parameter;
    }

    public static class Key implements Serializable {

        protected String userConsent;
        protected String scopeId;
        protected String parameter;

        public Key() {
        }

        public Key(String userConsent, String scopeId, String parameter) {
            this.userConsent = userConsent;
            this.scopeId = scopeId;
            this.parameter = parameter;
        }

        public String getUserConsent() { return userConsent; }
        public String getScopeId() { return scopeId; }
        public String getParameter() { return parameter; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Key key)) return false;
            return Objects.equals(userConsent, key.userConsent) && Objects.equals(scopeId, key.scopeId) && Objects.equals(parameter, key.parameter);
        }

        @Override
        public int hashCode() {
            return Objects.hash(userConsent, scopeId, parameter);
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof UserConsentClientScopeEntity that)) return false;
        return Objects.equals(userConsent, that.userConsent) && Objects.equals(scopeId, that.scopeId) && Objects.equals(parameter, that.parameter);
    }

    @Override
    public int hashCode() {
        return Objects.hash(userConsent, scopeId, parameter);
    }
}
```

FILE: UserConsentEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.LinkedList;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

@Entity
@Table(name = "USER_CONSENT", schema = "{{schema}}", uniqueConstraints = {
        @UniqueConstraint(columnNames = {"USER_ID", "CLIENT_ID"})
})
public class UserConsentEntity {

    @Id
    @Column(name = "ID", length = 36)
    protected String id;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "USER_ID")
    protected UserEntity user;

    @Column(name = "CLIENT_ID")
    protected String clientId;

    @Column(name = "CLIENT_STORAGE_PROVIDER")
    protected String clientStorageProvider;

    @Column(name = "EXTERNAL_CLIENT_ID")
    protected String externalClientId;

    @OneToMany(cascade = {CascadeType.REMOVE}, orphanRemoval = true, mappedBy = "userConsent")
    Collection<UserConsentClientScopeEntity> grantedClientScopes = new LinkedList<>();

    @Column(name = "CREATED_DATE")
    private Long createdDate;

    @Column(name = "LAST_UPDATED_DATE")
    private Long lastUpdatedDate;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }

    public Collection<UserConsentClientScopeEntity> getGrantedClientScopes() {
        if (grantedClientScopes == null) {
            grantedClientScopes = new LinkedList<>();
        }
        return grantedClientScopes;
    }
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

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof UserConsentEntity that)) return false;
        return id.equals(that.getId());
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: UserEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.LinkedList;
import java.util.UUID;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

@Entity
@Table(name = "USER_ENTITY", schema = "{{schema}}", uniqueConstraints = {
        @UniqueConstraint(columnNames = {"REALM_ID", "USERNAME"}),
        @UniqueConstraint(columnNames = {"REALM_ID", "EMAIL_CONSTRAINT"})
})
public class UserEntity {

    @Id
    @Column(name = "ID", length = 36)
    protected String id;

    @Column(name = "USERNAME")
    protected String username;

    @Column(name = "FIRST_NAME")
    protected String firstName;

    @Column(name = "CREATED_TIMESTAMP")
    protected Long createdTimestamp;

    @Column(name = "LAST_MODIFIED_TIMESTAMP")
    protected Long lastModifiedTimestamp;

    @Column(name = "LAST_NAME")
    protected String lastName;

    @Column(name = "EMAIL")
    protected String email;

    @Column(name = "ENABLED")
    protected boolean enabled;

    @Column(name = "EMAIL_VERIFIED")
    protected boolean emailVerified;

    // Necessary to be able to dynamically switch unique email constraints on and off in the realm settings
    @Column(name = "EMAIL_CONSTRAINT")
    protected String emailConstraint = UUID.randomUUID().toString();

    @Column(name = "REALM_ID")
    protected String realmId;

    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = false, mappedBy = "user")
    protected Collection<UserAttributeEntity> attributes = new LinkedList<>();

    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = true, mappedBy = "user")
    protected Collection<UserRequiredActionEntity> requiredActions = new LinkedList<>();

    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = true, mappedBy = "user")
    protected Collection<CredentialEntity> credentials = new LinkedList<>();

    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = true, mappedBy = "user")
    protected Collection<FederatedIdentityEntity> federatedIdentities = new LinkedList<>();

    @Column(name = "FEDERATION_LINK")
    protected String federationLink;

    @Column(name = "SERVICE_ACCOUNT_CLIENT_LINK")
    protected String serviceAccountClientLink;

    @Column(name = "NOT_BEFORE")
    protected int notBefore;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getUsername() { return username; }
    public void setUsername(String username) { this.username = username; }
    public Long getCreatedTimestamp() { return createdTimestamp; }
    public void setCreatedTimestamp(Long timestamp) { createdTimestamp = timestamp; }
    public Long getLastModifiedTimestamp() { return lastModifiedTimestamp; }
    public void setLastModifiedTimestamp(Long timestamp) { lastModifiedTimestamp = timestamp; }
    public String getFirstName() { return firstName; }
    public void setFirstName(String firstName) { this.firstName = firstName; }
    public String getLastName() { return lastName; }
    public void setLastName(String lastName) { this.lastName = lastName; }
    public String getEmail() { return email; }
    public void setEmail(String email) { setEmail(email, false); }

    public void setEmail(String email, boolean allowDuplicate) {
        this.email = email;
        this.emailConstraint = email == null || allowDuplicate ? UUID.randomUUID().toString() : email;
    }

    public boolean isEnabled() { return enabled; }
    public void setEnabled(boolean enabled) { this.enabled = enabled; }
    public String getEmailConstraint() { return emailConstraint; }
    public void setEmailConstraint(String emailConstraint) { this.emailConstraint = emailConstraint; }
    public boolean isEmailVerified() { return emailVerified; }
    public void setEmailVerified(boolean emailVerified) { this.emailVerified = emailVerified; }

    public Collection<UserAttributeEntity> getAttributes() {
        if (attributes == null) {
            attributes = new LinkedList<>();
        }
        return attributes;
    }
    public void setAttributes(Collection<UserAttributeEntity> attributes) { this.attributes = attributes; }

    public Collection<UserRequiredActionEntity> getRequiredActions() {
        if (requiredActions == null) {
            requiredActions = new LinkedList<>();
        }
        return requiredActions;
    }
    public void setRequiredActions(Collection<UserRequiredActionEntity> requiredActions) { this.requiredActions = requiredActions; }
    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }

    public Collection<CredentialEntity> getCredentials() {
        if (credentials == null) {
            credentials = new LinkedList<>();
        }
        return credentials;
    }
    public void setCredentials(Collection<CredentialEntity> credentials) { this.credentials = credentials; }

    public Collection<FederatedIdentityEntity> getFederatedIdentities() {
        if (federatedIdentities == null) {
            federatedIdentities = new LinkedList<>();
        }
        return federatedIdentities;
    }
    public void setFederatedIdentities(Collection<FederatedIdentityEntity> federatedIdentities) { this.federatedIdentities = federatedIdentities; }
    public String getFederationLink() { return federationLink; }
    public void setFederationLink(String federationLink) { this.federationLink = federationLink; }
    public String getServiceAccountClientLink() { return serviceAccountClientLink; }
    public void setServiceAccountClientLink(String serviceAccountClientLink) { this.serviceAccountClientLink = serviceAccountClientLink; }
    public int getNotBefore() { return notBefore; }
    public void setNotBefore(int notBefore) { this.notBefore = notBefore; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof UserEntity that)) return false;
        return id.equals(that.id);
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: UserGroupMembershipEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;
import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Table(name = "USER_GROUP_MEMBERSHIP", schema = "{{schema}}")
@Entity
@IdClass(UserGroupMembershipEntity.Key.class)
public class UserGroupMembershipEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "USER_ID")
    protected UserEntity user;

    @Id
    @Column(name = "GROUP_ID")
    protected String groupId;

    // Held as the column text; the membership type enum of the project is not on the class path.
    @Column(name = "MEMBERSHIP_TYPE")
    private String membershipType;

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public String getGroupId() { return groupId; }
    public void setGroupId(String groupId) { this.groupId = groupId; }
    public String getMembershipType() { return membershipType; }
    public void setMembershipType(String membershipType) { this.membershipType = membershipType; }

    public static class Key implements Serializable {

        protected String user;
        protected String groupId;

        public Key() {
        }

        public Key(String user, String groupId) {
            this.user = user;
            this.groupId = groupId;
        }

        public String getUser() { return user; }
        public String getGroupId() { return groupId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Key key)) return false;
            return Objects.equals(user, key.user) && Objects.equals(groupId, key.groupId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(user, groupId);
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof UserGroupMembershipEntity that)) return false;
        return Objects.equals(user, that.user) && Objects.equals(groupId, that.groupId);
    }

    @Override
    public int hashCode() {
        return Objects.hash(user, groupId);
    }
}
```

FILE: UserRequiredActionEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;
import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "USER_REQUIRED_ACTION", schema = "{{schema}}")
@IdClass(UserRequiredActionEntity.Key.class)
public class UserRequiredActionEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "USER_ID")
    protected UserEntity user;

    @Id
    @Column(name = "REQUIRED_ACTION")
    protected String action;

    public String getAction() { return action; }
    public void setAction(String action) { this.action = action; }
    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }

    public static class Key implements Serializable {

        protected String user;
        protected String action;

        public Key() {
        }

        public Key(String user, String action) {
            this.user = user;
            this.action = action;
        }

        public String getUser() { return user; }
        public String getAction() { return action; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Key key)) return false;
            return Objects.equals(user, key.user) && Objects.equals(action, key.action);
        }

        @Override
        public int hashCode() {
            return Objects.hash(user, action);
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof UserRequiredActionEntity that)) return false;
        return Objects.equals(user, that.user) && Objects.equals(action, that.action);
    }

    @Override
    public int hashCode() {
        return Objects.hash(user, action);
    }
}
```

FILE: UserRoleMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;
import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Table(name = "USER_ROLE_MAPPING", schema = "{{schema}}")
@Entity
@IdClass(UserRoleMappingEntity.Key.class)
public class UserRoleMappingEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "USER_ID")
    protected UserEntity user;

    @Id
    @Column(name = "ROLE_ID")
    protected String roleId;

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }
    public String getRoleId() { return roleId; }
    public void setRoleId(String roleId) { this.roleId = roleId; }

    public static class Key implements Serializable {

        protected String user;
        protected String roleId;

        public Key() {
        }

        public Key(String user, String roleId) {
            this.user = user;
            this.roleId = roleId;
        }

        public String getUser() { return user; }
        public String getRoleId() { return roleId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Key key)) return false;
            return Objects.equals(user, key.user) && Objects.equals(roleId, key.roleId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(user, roleId);
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof UserRoleMappingEntity that)) return false;
        return Objects.equals(user, that.user) && Objects.equals(roleId, that.roleId);
    }

    @Override
    public int hashCode() {
        return Objects.hash(user, roleId);
    }
}
```

FILE: GetClientById.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetClientById {

    public static TypedQuery<ClientEntity> getClientById(EntityManager em, String id, String realm) {
        String jpql = "select client from ClientEntity client where client.id = :id and client.realmId = :realm";
        return em.createQuery(jpql, ClientEntity.class)
                .setParameter("id", id)
                .setParameter("realm", realm);
    }
}
```

FILE: GetClientById.jpql | JpqlQuery
```text
select client from ClientEntity client where client.id = :id and client.realmId = :realm
```

FILE: GetAlwaysDisplayInConsoleClients.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAlwaysDisplayInConsoleClients {

    public static Query getAlwaysDisplayInConsoleClients(EntityManager em, String realm) {
        String jpql = "select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId";
        return em.createQuery(jpql)
                .setParameter("realm", realm);
    }
}
```

FILE: GetAlwaysDisplayInConsoleClients.jpql | JpqlQuery
```text
select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId
```

FILE: FindClientIdByClientId.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindClientIdByClientId {

    public static Query findClientIdByClientId(EntityManager em, String clientId, String realm) {
        String jpql = "select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm";
        return em.createQuery(jpql)
                .setParameter("clientId", clientId)
                .setParameter("realm", realm);
    }
}
```

FILE: FindClientIdByClientId.jpql | JpqlQuery
```text
select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: FindClientByClientId.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindClientByClientId {

    public static TypedQuery<ClientEntity> findClientByClientId(EntityManager em, String clientId, String realm) {
        String jpql = "select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm";
        return em.createQuery(jpql, ClientEntity.class)
                .setParameter("clientId", clientId)
                .setParameter("realm", realm);
    }
}
```

FILE: FindClientByClientId.jpql | JpqlQuery
```text
select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: ClientScopeClientMappingIdsByClient.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ClientScopeClientMappingIdsByClient {

    public static Query clientScopeClientMappingIdsByClient(EntityManager em, String clientId, boolean defaultScope) {
        String jpql = "select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope";
        return em.createQuery(jpql)
                .setParameter("clientId", clientId)
                .setParameter("defaultScope", defaultScope);
    }
}
```

FILE: ClientScopeClientMappingIdsByClient.jpql | JpqlQuery
```text
select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope
```

FILE: GetClientScopeIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetClientScopeIds {

    public static Query getClientScopeIds(EntityManager em, String realm) {
        String jpql = "select scope.id from ClientScopeEntity scope where scope.realmId = :realm";
        return em.createQuery(jpql)
                .setParameter("realm", realm);
    }
}
```

FILE: GetClientScopeIds.jpql | JpqlQuery
```text
select scope.id from ClientScopeEntity scope where scope.realmId = :realm
```

FILE: GetClientScopesByProtocol.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetClientScopesByProtocol {

    public static TypedQuery<ClientScopeEntity> getClientScopesByProtocol(EntityManager em, String realm, String protocol) {
        String jpql = "select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol";
        return em.createQuery(jpql, ClientScopeEntity.class)
                .setParameter("realm", realm)
                .setParameter("protocol", protocol);
    }
}
```

FILE: GetClientScopesByProtocol.jpql | JpqlQuery
```text
select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol
```

FILE: CredentialByUser.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CredentialByUser {

    public static TypedQuery<CredentialEntity> credentialByUser(EntityManager em, String userId) {
        String jpql = "select cred from CredentialEntity cred where exists ( select u from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority";
        return em.createQuery(jpql, CredentialEntity.class)
                .setParameter("userId", userId);
    }
}
```

FILE: CredentialByUser.jpql | JpqlQuery
```text
select cred from CredentialEntity cred where exists ( select u from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority
```

FILE: FindFederatedIdentityByUser.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindFederatedIdentityByUser {

    public static TypedQuery<FederatedIdentityEntity> findFederatedIdentityByUser(EntityManager em, String userId) {
        String jpql = "select link from FederatedIdentityEntity link where link.user.id = :userId";
        return em.createQuery(jpql, FederatedIdentityEntity.class)
                .setParameter("userId", userId);
    }
}
```

FILE: FindFederatedIdentityByUser.jpql | JpqlQuery
```text
select link from FederatedIdentityEntity link where link.user.id = :userId
```

FILE: FindFederatedIdentityByUserAndProvider.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindFederatedIdentityByUserAndProvider {

    public static TypedQuery<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(EntityManager em, String userId, String identityProvider) {
        String jpql = "select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider";
        return em.createQuery(jpql, FederatedIdentityEntity.class)
                .setParameter("userId", userId)
                .setParameter("identityProvider", identityProvider);
    }
}
```

FILE: FindFederatedIdentityByUserAndProvider.jpql | JpqlQuery
```text
select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider
```

FILE: FindUserByFederatedIdentityAndRealm.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindUserByFederatedIdentityAndRealm {

    public static TypedQuery<UserEntity> findUserByFederatedIdentityAndRealm(EntityManager em, String realmId, String identityProvider, String userId) {
        String jpql = "select u from UserEntity u where exists ( select link from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)";
        return em.createQuery(jpql, UserEntity.class)
                .setParameter("realmId", realmId)
                .setParameter("identityProvider", identityProvider)
                .setParameter("userId", userId);
    }
}
```

FILE: FindUserByFederatedIdentityAndRealm.jpql | JpqlQuery
```text
select u from UserEntity u where exists ( select link from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
```

FILE: GetGroupAttributesByNameAndValue.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetGroupAttributesByNameAndValue {

    public static TypedQuery<GroupAttributeEntity> getGroupAttributesByNameAndValue(EntityManager em, String name, String value) {
        String jpql = "select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value";
        return em.createQuery(jpql, GroupAttributeEntity.class)
                .setParameter("name", name)
                .setParameter("value", value);
    }
}
```

FILE: GetGroupAttributesByNameAndValue.jpql | JpqlQuery
```text
select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value
```

FILE: GetGroupIdsByParent.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetGroupIdsByParent {

    public static Query getGroupIdsByParent(EntityManager em, String realm, String parent) {
        String jpql = "select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC";
        return em.createQuery(jpql)
                .setParameter("realm", realm)
                .setParameter("parent", parent);
    }
}
```

FILE: GetGroupIdsByParent.jpql | JpqlQuery
```text
select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC
```

FILE: GetChildGroupIdsByParentIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetChildGroupIdsByParentIds {

    public static Query getChildGroupIdsByParentIds(EntityManager em, String realm, Collection<String> parentIds) {
        String jpql = "select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in :parentIds";
        return em.createQuery(jpql)
                .setParameter("realm", realm)
                .setParameter("parentIds", parentIds);
    }
}
```

FILE: GetChildGroupIdsByParentIds.jpql | JpqlQuery
```text
select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in :parentIds
```

FILE: GroupHasRole.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GroupHasRole {

    public static TypedQuery<GroupRoleMappingEntity> groupHasRole(EntityManager em, String groupId, String roleId) {
        String jpql = "select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId";
        return em.createQuery(jpql, GroupRoleMappingEntity.class)
                .setParameter("groupId", groupId)
                .setParameter("roleId", roleId);
    }
}
```

FILE: GroupHasRole.jpql | JpqlQuery
```text
select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId
```

FILE: GroupRoleMappings.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GroupRoleMappings {

    public static TypedQuery<GroupRoleMappingEntity> groupRoleMappings(EntityManager em, String groupId) {
        String jpql = "select m from GroupRoleMappingEntity m where m.group.id = :groupId";
        return em.createQuery(jpql, GroupRoleMappingEntity.class)
                .setParameter("groupId", groupId);
    }
}
```

FILE: GroupRoleMappings.jpql | JpqlQuery
```text
select m from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: GroupRoleMappingIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GroupRoleMappingIds {

    public static Query groupRoleMappingIds(EntityManager em, String groupId) {
        String jpql = "select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId";
        return em.createQuery(jpql)
                .setParameter("groupId", groupId);
    }
}
```

FILE: GroupRoleMappingIds.jpql | JpqlQuery
```text
select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: GetRealmUserByUsername.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmUserByUsername {

    public static TypedQuery<UserEntity> getRealmUserByUsername(EntityManager em, String username, String realmId) {
        String jpql = "select u from UserEntity u where u.username = :username and u.realmId = :realmId";
        return em.createQuery(jpql, UserEntity.class)
                .setParameter("username", username)
                .setParameter("realmId", realmId);
    }
}
```

FILE: GetRealmUserByUsername.jpql | JpqlQuery
```text
select u from UserEntity u where u.username = :username and u.realmId = :realmId
```

FILE: GetRealmUserByEmail.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmUserByEmail {

    public static TypedQuery<UserEntity> getRealmUserByEmail(EntityManager em, String email, String realmId) {
        String jpql = "select u from UserEntity u where u.email = :email and u.realmId = :realmId";
        return em.createQuery(jpql, UserEntity.class)
                .setParameter("email", email)
                .setParameter("realmId", realmId);
    }
}
```

FILE: GetRealmUserByEmail.jpql | JpqlQuery
```text
select u from UserEntity u where u.email = :email and u.realmId = :realmId
```

FILE: GetRealmUserByLastName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmUserByLastName {

    public static TypedQuery<UserEntity> getRealmUserByLastName(EntityManager em, String lastName, String realmId) {
        String jpql = "select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId";
        return em.createQuery(jpql, UserEntity.class)
                .setParameter("lastName", lastName)
                .setParameter("realmId", realmId);
    }
}
```

FILE: GetRealmUserByLastName.jpql | JpqlQuery
```text
select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId
```

FILE: GetRealmUserByFirstLastName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmUserByFirstLastName {

    public static TypedQuery<UserEntity> getRealmUserByFirstLastName(EntityManager em, String first, String last, String realmId) {
        String jpql = "select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId";
        return em.createQuery(jpql, UserEntity.class)
                .setParameter("first", first)
                .setParameter("last", last)
                .setParameter("realmId", realmId);
    }
}
```

FILE: GetRealmUserByFirstLastName.jpql | JpqlQuery
```text
select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
```

FILE: GetRealmUserByServiceAccount.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmUserByServiceAccount {

    public static TypedQuery<UserEntity> getRealmUserByServiceAccount(EntityManager em, String clientInternalId, String realmId) {
        String jpql = "select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId";
        return em.createQuery(jpql, UserEntity.class)
                .setParameter("clientInternalId", clientInternalId)
                .setParameter("realmId", realmId);
    }
}
```

FILE: GetRealmUserByServiceAccount.jpql | JpqlQuery
```text
select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
```

FILE: GetRealmUsersByAttributeNameAndValue.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmUsersByAttributeNameAndValue {

    public static TypedQuery<UserEntity> getRealmUsersByAttributeNameAndValue(EntityManager em, String realmId, String name, String value) {
        String jpql = "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value";
        return em.createQuery(jpql, UserEntity.class)
                .setParameter("realmId", realmId)
                .setParameter("name", name)
                .setParameter("value", value);
    }
}
```

FILE: GetRealmUsersByAttributeNameAndValue.jpql | JpqlQuery
```text
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value
```

FILE: GetRealmUsersByAttributeNameAndLongValue.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmUsersByAttributeNameAndLongValue {

    public static TypedQuery<UserEntity> getRealmUsersByAttributeNameAndLongValue(EntityManager em, String realmId, String name, byte[] longValueHash) {
        String jpql = "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash";
        return em.createQuery(jpql, UserEntity.class)
                .setParameter("realmId", realmId)
                .setParameter("name", name)
                .setParameter("longValueHash", longValueHash);
    }
}
```

FILE: GetRealmUsersByAttributeNameAndLongValue.jpql | JpqlQuery
```text
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
```

FILE: GetClientRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetClientRoles {

    public static TypedQuery<RoleEntity> getClientRoles(EntityManager em, String client) {
        String jpql = "select role from RoleEntity role where role.clientId = :client order by role.name";
        return em.createQuery(jpql, RoleEntity.class)
                .setParameter("client", client);
    }
}
```

FILE: GetClientRoles.jpql | JpqlQuery
```text
select role from RoleEntity role where role.clientId = :client order by role.name
```

FILE: GetClientRoleIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetClientRoleIds {

    public static Query getClientRoleIds(EntityManager em, String client) {
        String jpql = "select role.id from RoleEntity role where role.clientId = :client";
        return em.createQuery(jpql)
                .setParameter("client", client);
    }
}
```

FILE: GetClientRoleIds.jpql | JpqlQuery
```text
select role.id from RoleEntity role where role.clientId = :client
```

FILE: GetClientRoleByName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetClientRoleByName {

    public static TypedQuery<RoleEntity> getClientRoleByName(EntityManager em, String name, String client) {
        String jpql = "select role from RoleEntity role where role.name = :name and role.clientId = :client";
        return em.createQuery(jpql, RoleEntity.class)
                .setParameter("name", name)
                .setParameter("client", client);
    }
}
```

FILE: GetClientRoleByName.jpql | JpqlQuery
```text
select role from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: GetClientRoleIdByName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetClientRoleIdByName {

    public static Query getClientRoleIdByName(EntityManager em, String name, String client) {
        String jpql = "select role.id from RoleEntity role where role.name = :name and role.clientId = :client";
        return em.createQuery(jpql)
                .setParameter("name", name)
                .setParameter("client", client);
    }
}
```

FILE: GetClientRoleIdByName.jpql | JpqlQuery
```text
select role.id from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: SearchForClientRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class SearchForClientRoles {

    public static TypedQuery<RoleEntity> searchForClientRoles(EntityManager em, String client, String search) {
        String jpql = "select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name";
        return em.createQuery(jpql, RoleEntity.class)
                .setParameter("client", client)
                .setParameter("search", search);
    }
}
```

FILE: SearchForClientRoles.jpql | JpqlQuery
```text
select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
```

FILE: GetRealmRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmRoles {

    public static TypedQuery<RoleEntity> getRealmRoles(EntityManager em, String realm) {
        String jpql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name";
        return em.createQuery(jpql, RoleEntity.class)
                .setParameter("realm", realm);
    }
}
```

FILE: GetRealmRoles.jpql | JpqlQuery
```text
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name
```

FILE: GetRealmRoleIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRealmRoleIds {

    public static Query getRealmRoleIds(EntityManager em, String realm) {
        String jpql = "select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm";
        return em.createQuery(jpql)
                .setParameter("realm", realm);
    }
}
```

FILE: GetRealmRoleIds.jpql | JpqlQuery
```text
select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm
```

FILE: GetRealmRoleByName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmRoleByName {

    public static TypedQuery<RoleEntity> getRealmRoleByName(EntityManager em, String name, String realm) {
        String jpql = "select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm";
        return em.createQuery(jpql, RoleEntity.class)
                .setParameter("name", name)
                .setParameter("realm", realm);
    }
}
```

FILE: GetRealmRoleByName.jpql | JpqlQuery
```text
select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: GetRealmRoleIdByName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRealmRoleIdByName {

    public static Query getRealmRoleIdByName(EntityManager em, String name, String realm) {
        String jpql = "select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm";
        return em.createQuery(jpql)
                .setParameter("name", name)
                .setParameter("realm", realm);
    }
}
```

FILE: GetRealmRoleIdByName.jpql | JpqlQuery
```text
select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: SearchForRealmRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class SearchForRealmRoles {

    public static TypedQuery<RoleEntity> searchForRealmRoles(EntityManager em, String realm, String search) {
        String jpql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name";
        return em.createQuery(jpql, RoleEntity.class)
                .setParameter("realm", realm)
                .setParameter("search", search);
    }
}
```

FILE: SearchForRealmRoles.jpql | JpqlQuery
```text
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
```

FILE: GetRoleIdsFromIdList.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleIdsFromIdList {

    public static Query getRoleIdsFromIdList(EntityManager em, String realm, Collection<String> ids) {
        String jpql = "select role.id from RoleEntity role where role.realmId = :realm and role.id in :ids order by role.name ASC";
        return em.createQuery(jpql)
                .setParameter("realm", realm)
                .setParameter("ids", ids);
    }
}
```

FILE: GetRoleIdsFromIdList.jpql | JpqlQuery
```text
select role.id from RoleEntity role where role.realmId = :realm and role.id in :ids order by role.name ASC
```

FILE: GetRoleIdsByNameContainingFromIdList.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleIdsByNameContainingFromIdList {

    public static Query getRoleIdsByNameContainingFromIdList(EntityManager em, String realm, String search, Collection<String> ids) {
        String jpql = "select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat(concat('%', :search), '%')) and role.id in :ids order by role.name ASC";
        return em.createQuery(jpql)
                .setParameter("realm", realm)
                .setParameter("search", search)
                .setParameter("ids", ids);
    }
}
```

FILE: GetRoleIdsByNameContainingFromIdList.jpql | JpqlQuery
```text
select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat(concat('%', :search), '%')) and role.id in :ids order by role.name ASC
```

FILE: GetChildRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetChildRoles {

    public static TypedQuery<RoleEntity> getChildRoles(EntityManager em, String parentRoleId) {
        String jpql = "select r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id = :parentRoleId";
        return em.createQuery(jpql, RoleEntity.class)
                .setParameter("parentRoleId", parentRoleId);
    }
}
```

FILE: GetChildRoles.jpql | JpqlQuery
```text
select r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id = :parentRoleId
```

FILE: GetChildRolesFromParentIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetChildRolesFromParentIds {

    public static TypedQuery<RoleEntity> getChildRolesFromParentIds(EntityManager em, Collection<String> parentRoleIds) {
        String jpql = "select distinct r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id in :parentRoleIds";
        return em.createQuery(jpql, RoleEntity.class)
                .setParameter("parentRoleIds", parentRoleIds);
    }
}
```

FILE: GetChildRolesFromParentIds.jpql | JpqlQuery
```text
select distinct r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id in :parentRoleIds
```

FILE: UserConsentByUserAndClient.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class UserConsentByUserAndClient {

    public static TypedQuery<UserConsentEntity> userConsentByUserAndClient(EntityManager em, String userId, String clientId) {
        String jpql = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId";
        return em.createQuery(jpql, UserConsentEntity.class)
                .setParameter("userId", userId)
                .setParameter("clientId", clientId);
    }
}
```

FILE: UserConsentByUserAndClient.jpql | JpqlQuery
```text
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId
```

FILE: UserConsentByUserAndExternalClient.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class UserConsentByUserAndExternalClient {

    public static TypedQuery<UserConsentEntity> userConsentByUserAndExternalClient(EntityManager em, String userId, String clientStorageProvider, String externalClientId) {
        String jpql = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId";
        return em.createQuery(jpql, UserConsentEntity.class)
                .setParameter("userId", userId)
                .setParameter("clientStorageProvider", clientStorageProvider)
                .setParameter("externalClientId", externalClientId);
    }
}
```

FILE: UserConsentByUserAndExternalClient.jpql | JpqlQuery
```text
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId
```

FILE: UserConsentsByUser.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class UserConsentsByUser {

    public static TypedQuery<UserConsentEntity> userConsentsByUser(EntityManager em, String userId) {
        String jpql = "select consent from UserConsentEntity consent where consent.user.id = :userId";
        return em.createQuery(jpql, UserConsentEntity.class)
                .setParameter("userId", userId);
    }
}
```

FILE: UserConsentsByUser.jpql | JpqlQuery
```text
select consent from UserConsentEntity consent where consent.user.id = :userId
```

FILE: UserMemberOf.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class UserMemberOf {

    public static TypedQuery<UserGroupMembershipEntity> userMemberOf(EntityManager em, String userId, String groupId) {
        String jpql = "select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId";
        return em.createQuery(jpql, UserGroupMembershipEntity.class)
                .setParameter("userId", userId)
                .setParameter("groupId", groupId);
    }
}
```

FILE: UserMemberOf.jpql | JpqlQuery
```text
select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId
```

FILE: UserGroupMembership.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class UserGroupMembership {

    public static TypedQuery<UserGroupMembershipEntity> userGroupMembership(EntityManager em, String userId) {
        String jpql = "select m from UserGroupMembershipEntity m where m.user.id = :userId";
        return em.createQuery(jpql, UserGroupMembershipEntity.class)
                .setParameter("userId", userId);
    }
}
```

FILE: UserGroupMembership.jpql | JpqlQuery
```text
select m from UserGroupMembershipEntity m where m.user.id = :userId
```

FILE: UserCountInGroups.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class UserCountInGroups {

    public static Query userCountInGroups(EntityManager em, String realmId, Collection<String> groupIds) {
        String jpql = "select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in :groupIds";
        return em.createQuery(jpql)
                .setParameter("realmId", realmId)
                .setParameter("groupIds", groupIds);
    }
}
```

FILE: UserCountInGroups.jpql | JpqlQuery
```text
select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in :groupIds
```

FILE: UserHasRole.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class UserHasRole {

    public static TypedQuery<UserRoleMappingEntity> userHasRole(EntityManager em, String userId, String roleId) {
        String jpql = "select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId";
        return em.createQuery(jpql, UserRoleMappingEntity.class)
                .setParameter("userId", userId)
                .setParameter("roleId", roleId);
    }
}
```

FILE: UserHasRole.jpql | JpqlQuery
```text
select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId
```

FILE: UserRoleMappings.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class UserRoleMappings {

    public static TypedQuery<UserRoleMappingEntity> userRoleMappings(EntityManager em, String userId) {
        String jpql = "select m from UserRoleMappingEntity m where m.user.id = :userId";
        return em.createQuery(jpql, UserRoleMappingEntity.class)
                .setParameter("userId", userId);
    }
}
```

FILE: UserRoleMappings.jpql | JpqlQuery
```text
select m from UserRoleMappingEntity m where m.user.id = :userId
```

FILE: UserRoleMappingIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class UserRoleMappingIds {

    public static Query userRoleMappingIds(EntityManager em, String userId) {
        String jpql = "select m.roleId from UserRoleMappingEntity m where m.user.id = :userId";
        return em.createQuery(jpql)
                .setParameter("userId", userId);
    }
}
```

FILE: UserRoleMappingIds.jpql | JpqlQuery
```text
select m.roleId from UserRoleMappingEntity m where m.user.id = :userId
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not stated by the interface; not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package kept as the input's namespace: org.keycloak.models.jpa.entities, for all entity and query files.",
    "Every table annotation carries schema = \"{{schema}}\"; collection tables carry it in @CollectionTable.",
    "Hibernate-only annotations were removed: @Nationalized, @Fetch, @BatchSize, and @Access(AccessType.PROPERTY) on ids. EclipseLink maps by field access here, because @Id sits on fields. Column types come from the DDL.",
    "@NamedQueries were removed from the entity classes. Every named query lives in its own query file under its original name (method name, file name with an initial capital, and .jpql file). The JPQL text is held identically in the .jpql file and as a local string in the Java method.",
    "Queries returning a projection (select of an id or column, or count) return jakarta.persistence.Query; the others return TypedQuery of the entity. Collection parameters are typed Collection<String>, longValueHash is byte[], defaultScope is boolean; all other parameters are String.",
    "Keycloak's rewritten queries used column names (USER_ID, GROUP_ID) in JPQL; these are not attributes in EclipseLink. They were translated to the relationship path (.user.id, .group.id). count(m.user) became count(m.user.id), which counts the same rows because user is part of the key.",
    "Entities with a ManyToOne id use a Key class whose field has the referenced entity's id type (String), as the JPA derived-identity rule requires. Entity getters for those ids still return the entity type.",
    "Classes outside the class path were replaced: org.keycloak.common.util.Time became System.currentTimeMillis(); KeycloakModelUtils.generateId() became UUID.randomUUID().toString(); MembershipType became String in UserGroupMembershipEntity; the project's JpaHashUtils was reconstructed inside UserAttributeEntity as SHA-512 over the UTF-8 bytes, the lower-case variant hashing value.toLowerCase(). The reconstruction is unverified against the project.",
    "The organization association (OrganizationEntity, outside the excerpt) remains the ORG_ID column, as the input wrote it.",
    "Element collections WEB_ORIGINS, REDIRECT_URIS, SCOPE_MAPPING and CLIENT_SCOPE_ROLE_MAPPING are mapped. Map element collections (CLIENT_AUTH_FLOW_BINDINGS, CLIENT_NODE_REGISTRATIONS, PROTOCOL_MAPPER_CONFIG) stay out, as the input left them.",
    "Bulk delete and update statements stay out, as the input excluded them; the excluded ones are not in any file.",
    "Getters and setters were added where the input had none for a mapped field: createdTimestamp and lastModifiedTimestamp setters (ClientEntity), scopeMappingIds setter (ClientEntity, ClientScopeEntity), version getter and setter (CredentialEntity), setEmail(String) (UserEntity), the long-value accessors (UserAttributeEntity).",
    "UserRequiredActionEntity.Key equality compared the action strings by reference in the input; it now uses Objects.equals, which is the same mapping with correct equality.",
    "The license headers and the excerpt notes were not copied into the files; the excluded-query notes are represented here only by this report.",
    "Only the JPQL in the query files was checked by reading against the entity mapping; nothing was compiled or run. EclipseLink's acceptance of the lower(concat(concat(...))) and the EXISTS subqueries is assumed.",
    "No native query was needed, so no SqlQuery file is included."
  ]
}
```