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

    private static String idOf(ClientEntity c) {
        return c == null ? null : c.getId();
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ClientAttributeEntity that)) return false;
        return Objects.equals(idOf(client), idOf(that.client)) && Objects.equals(name, that.name);
    }

    @Override
    public int hashCode() {
        return Objects.hash(idOf(client), name);
    }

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

        public void setClient(String client) { this.client = client; }

        public String getName() { return name; }

        public void setName(String name) { this.name = name; }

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
}
```

FILE: ClientEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.HashSet;
import java.util.LinkedList;
import java.util.Objects;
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

    public void setScopeMapping(Set<String> scopeMappingIds) { this.scopeMappingIds = scopeMappingIds; }

    public void setScopeMappingIds(Set<String> scopeMappingIds) { this.scopeMappingIds = scopeMappingIds; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ClientEntity that)) return false;
        return Objects.equals(id, that.getId());
    }

    @Override
    public int hashCode() {
        return Objects.hashCode(id);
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

    private static String idOf(ClientScopeEntity s) {
        return s == null ? null : s.getId();
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ClientScopeAttributeEntity that)) return false;
        return Objects.equals(idOf(clientScope), idOf(that.clientScope)) && Objects.equals(name, that.name);
    }

    @Override
    public int hashCode() {
        return Objects.hash(idOf(clientScope), name);
    }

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

        public void setClientScope(String clientScope) { this.clientScope = clientScope; }

        public String getName() { return name; }

        public void setName(String name) { this.name = name; }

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

@Table(name = "CLIENT_SCOPE_CLIENT", schema = "{{schema}}")
@Entity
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

        public void setClientScopeId(String clientScopeId) { this.clientScopeId = clientScopeId; }

        public String getClientId() { return clientId; }

        public void setClientId(String clientId) { this.clientId = clientId; }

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
import java.util.Objects;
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
        return Objects.equals(id, that.getId());
    }

    @Override
    public int hashCode() {
        return Objects.hashCode(id);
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

    private static String idOf(ClientScopeEntity s) {
        return s == null ? null : s.getId();
    }

    private static String idOf(RoleEntity r) {
        return r == null ? null : r.getId();
    }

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

        public void setClientScope(String clientScope) { this.clientScope = clientScope; }

        public String getRole() { return role; }

        public void setRole(String role) { this.role = role; }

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
        return Objects.equals(idOf(clientScope), idOf(that.clientScope)) && Objects.equals(idOf(role), idOf(that.role));
    }

    @Override
    public int hashCode() {
        return Objects.hash(idOf(clientScope), idOf(role));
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
            if (this == o) return true;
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
        return java.util.Objects.equals(id, that.getId());
    }

    @Override
    public int hashCode() {
        return java.util.Objects.hashCode(id);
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

    private static String idOf(UserEntity u) {
        return u == null ? null : u.getId();
    }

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

        public void setUser(String user) { this.user = user; }

        public String getIdentityProvider() { return identityProvider; }

        public void setIdentityProvider(String identityProvider) { this.identityProvider = identityProvider; }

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
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof FederatedIdentityEntity that)) return false;
        return Objects.equals(idOf(user), idOf(that.user)) && Objects.equals(identityProvider, that.identityProvider);
    }

    @Override
    public int hashCode() {
        return Objects.hash(idOf(user), identityProvider);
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
        return java.util.Objects.equals(id, that.getId());
    }

    @Override
    public int hashCode() {
        return java.util.Objects.hashCode(id);
    }
}
```

FILE: GroupEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.LinkedList;
import java.util.Objects;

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

    // The association to OrganizationEntity is outside the excerpt; it is mapped as the column it stands on.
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
        return Objects.equals(id, that.id);
    }

    @Override
    public int hashCode() {
        return Objects.hashCode(id);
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

        public void setGroup(String group) { this.group = group; }

        public String getRoleId() { return roleId; }

        public void setRoleId(String roleId) { this.roleId = roleId; }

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
        return Objects.equals(group == null ? null : group.getId(), that.group == null ? null : that.group.getId())
                && Objects.equals(roleId, that.roleId);
    }

    @Override
    public int hashCode() {
        return Objects.hash(group == null ? null : group.getId(), roleId);
    }
}
```

FILE: ProtocolMapperEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.Objects;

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
        return Objects.equals(id, that.id);
    }

    @Override
    public int hashCode() {
        return Objects.hashCode(id);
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
            result = java.util.Objects.equals(id, otherRole.id);
        }
        return result;
    }

    @Override
    public int hashCode() {
        return java.util.Objects.hashCode(id);
    }
}
```

FILE: RoleEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.LinkedList;
import java.util.List;
import java.util.Objects;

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
        return Objects.equals(id, that.getId());
    }

    @Override
    public int hashCode() {
        return Objects.hashCode(id);
    }
}
```

FILE: UserAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.util.Locale;
import java.util.Objects;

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
            this.longValueHash = sha512(value);
            this.longValueHashLowerCase = sha512(value.toLowerCase(Locale.ROOT));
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

    private static byte[] sha512(String s) {
        try {
            return MessageDigest.getInstance("SHA-512").digest(s.getBytes(StandardCharsets.UTF_8));
        } catch (NoSuchAlgorithmException e) {
            throw new IllegalStateException(e);
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof UserAttributeEntity that)) return false;
        return Objects.equals(id, that.getId());
    }

    @Override
    public int hashCode() {
        return Objects.hashCode(id);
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

    private static String idOf(UserConsentEntity c) {
        return c == null ? null : c.getId();
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof UserConsentClientScopeEntity that)) return false;
        return Objects.equals(idOf(userConsent), idOf(that.userConsent))
                && Objects.equals(scopeId, that.scopeId)
                && Objects.equals(parameter, that.parameter);
    }

    @Override
    public int hashCode() {
        return Objects.hash(idOf(userConsent), scopeId, parameter);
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

        public void setUserConsent(String userConsent) { this.userConsent = userConsent; }

        public String getScopeId() { return scopeId; }

        public void setScopeId(String scopeId) { this.scopeId = scopeId; }

        public String getParameter() { return parameter; }

        public void setParameter(String parameter) { this.parameter = parameter; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Key key)) return false;
            return Objects.equals(userConsent, key.userConsent)
                    && Objects.equals(scopeId, key.scopeId)
                    && Objects.equals(parameter, key.parameter);
        }

        @Override
        public int hashCode() {
            return Objects.hash(userConsent, scopeId, parameter);
        }
    }
}
```

FILE: UserConsentEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.LinkedList;
import java.util.Objects;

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
        return Objects.equals(id, that.getId());
    }

    @Override
    public int hashCode() {
        return Objects.hashCode(id);
    }
}
```

FILE: UserEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.LinkedList;
import java.util.Objects;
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

    // Replaces KeycloakModelUtils.generateId(), which is outside the excerpt.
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
        return Objects.equals(id, that.id);
    }

    @Override
    public int hashCode() {
        return Objects.hashCode(id);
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

        public void setUser(String user) { this.user = user; }

        public String getGroupId() { return groupId; }

        public void setGroupId(String groupId) { this.groupId = groupId; }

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
        return Objects.equals(user == null ? null : user.getId(), that.user == null ? null : that.user.getId())
                && Objects.equals(groupId, that.groupId);
    }

    @Override
    public int hashCode() {
        return Objects.hash(user == null ? null : user.getId(), groupId);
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

        public void setUser(String user) { this.user = user; }

        public String getAction() { return action; }

        public void setAction(String action) { this.action = action; }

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
        return Objects.equals(user == null ? null : user.getId(), that.user == null ? null : that.user.getId())
                && Objects.equals(action, that.action);
    }

    @Override
    public int hashCode() {
        return Objects.hash(user == null ? null : user.getId(), action);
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

        public void setUser(String user) { this.user = user; }

        public String getRoleId() { return roleId; }

        public void setRoleId(String roleId) { this.roleId = roleId; }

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
        return Objects.equals(user == null ? null : user.getId(), that.user == null ? null : that.user.getId())
                && Objects.equals(roleId, that.roleId);
    }

    @Override
    public int hashCode() {
        return Objects.hash(user == null ? null : user.getId(), roleId);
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
        TypedQuery<ClientEntity> query = em.createQuery(jpql, ClientEntity.class);
        query.setParameter("id", id);
        query.setParameter("realm", realm);
        return query;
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
        Query query = em.createQuery(jpql);
        query.setParameter("realm", realm);
        return query;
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
        Query query = em.createQuery(jpql);
        query.setParameter("clientId", clientId);
        query.setParameter("realm", realm);
        return query;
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
        TypedQuery<ClientEntity> query = em.createQuery(jpql, ClientEntity.class);
        query.setParameter("clientId", clientId);
        query.setParameter("realm", realm);
        return query;
    }
}
```

FILE: FindClientByClientId.jpql | JpqlQuery
```text
select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: GetClientScopeIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetClientScopeIds {

    public static Query getClientScopeIds(EntityManager em, String realm) {
        String jpql = "select scope.id from ClientScopeEntity scope where scope.realmId = :realm";
        Query query = em.createQuery(jpql);
        query.setParameter("realm", realm);
        return query;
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
        TypedQuery<ClientScopeEntity> query = em.createQuery(jpql, ClientScopeEntity.class);
        query.setParameter("realm", realm);
        query.setParameter("protocol", protocol);
        return query;
    }
}
```

FILE: GetClientScopesByProtocol.jpql | JpqlQuery
```text
select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol
```

FILE: ClientScopeClientMappingIdsByClient.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ClientScopeClientMappingIdsByClient {

    public static Query clientScopeClientMappingIdsByClient(EntityManager em, String clientId, boolean defaultScope) {
        String jpql = "select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope";
        Query query = em.createQuery(jpql);
        query.setParameter("clientId", clientId);
        query.setParameter("defaultScope", defaultScope);
        return query;
    }
}
```

FILE: ClientScopeClientMappingIdsByClient.jpql | JpqlQuery
```text
select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope
```

FILE: CredentialByUser.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CredentialByUser {

    public static TypedQuery<CredentialEntity> credentialByUser(EntityManager em, String userId) {
        String jpql = "select cred from CredentialEntity cred where exists ( select u from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority";
        TypedQuery<CredentialEntity> query = em.createQuery(jpql, CredentialEntity.class);
        query.setParameter("userId", userId);
        return query;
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
        TypedQuery<FederatedIdentityEntity> query = em.createQuery(jpql, FederatedIdentityEntity.class);
        query.setParameter("userId", userId);
        return query;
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
        TypedQuery<FederatedIdentityEntity> query = em.createQuery(jpql, FederatedIdentityEntity.class);
        query.setParameter("userId", userId);
        query.setParameter("identityProvider", identityProvider);
        return query;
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
        TypedQuery<UserEntity> query = em.createQuery(jpql, UserEntity.class);
        query.setParameter("realmId", realmId);
        query.setParameter("identityProvider", identityProvider);
        query.setParameter("userId", userId);
        return query;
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
        TypedQuery<GroupAttributeEntity> query = em.createQuery(jpql, GroupAttributeEntity.class);
        query.setParameter("name", name);
        query.setParameter("value", value);
        return query;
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
        Query query = em.createQuery(jpql);
        query.setParameter("realm", realm);
        query.setParameter("parent", parent);
        return query;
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
        Query query = em.createQuery(jpql);
        query.setParameter("realm", realm);
        query.setParameter("parentIds", parentIds);
        return query;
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
        TypedQuery<GroupRoleMappingEntity> query = em.createQuery(jpql, GroupRoleMappingEntity.class);
        query.setParameter("groupId", groupId);
        query.setParameter("roleId", roleId);
        return query;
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
        TypedQuery<GroupRoleMappingEntity> query = em.createQuery(jpql, GroupRoleMappingEntity.class);
        query.setParameter("groupId", groupId);
        return query;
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
        Query query = em.createQuery(jpql);
        query.setParameter("groupId", groupId);
        return query;
    }
}
```

FILE: GroupRoleMappingIds.jpql | JpqlQuery
```text
select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: GetClientRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetClientRoles {

    public static TypedQuery<RoleEntity> getClientRoles(EntityManager em, String client) {
        String jpql = "select role from RoleEntity role where role.clientId = :client order by role.name";
        TypedQuery<RoleEntity> query = em.createQuery(jpql, RoleEntity.class);
        query.setParameter("client", client);
        return query;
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
        Query query = em.createQuery(jpql);
        query.setParameter("client", client);
        return query;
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
        TypedQuery<RoleEntity> query = em.createQuery(jpql, RoleEntity.class);
        query.setParameter("name", name);
        query.setParameter("client", client);
        return query;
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
        Query query = em.createQuery(jpql);
        query.setParameter("name", name);
        query.setParameter("client", client);
        return query;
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
        TypedQuery<RoleEntity> query = em.createQuery(jpql, RoleEntity.class);
        query.setParameter("client", client);
        query.setParameter("search", search);
        return query;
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
        TypedQuery<RoleEntity> query = em.createQuery(jpql, RoleEntity.class);
        query.setParameter("realm", realm);
        return query;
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
        Query query = em.createQuery(jpql);
        query.setParameter("realm", realm);
        return query;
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
        TypedQuery<RoleEntity> query = em.createQuery(jpql, RoleEntity.class);
        query.setParameter("name", name);
        query.setParameter("realm", realm);
        return query;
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
        Query query = em.createQuery(jpql);
        query.setParameter("name", name);
        query.setParameter("realm", realm);
        return query;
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
        TypedQuery<RoleEntity> query = em.createQuery(jpql, RoleEntity.class);
        query.setParameter("realm", realm);
        query.setParameter("search", search);
        return query;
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
        Query query = em.createQuery(jpql);
        query.setParameter("realm", realm);
        query.setParameter("ids", ids);
        return query;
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
        String jpql = "select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%',:search,'%')) and role.id in :ids order by role.name ASC";
        Query query = em.createQuery(jpql);
        query.setParameter("realm", realm);
        query.setParameter("search", search);
        query.setParameter("ids", ids);
        return query;
    }
}
```

FILE: GetRoleIdsByNameContainingFromIdList.jpql | JpqlQuery
```text
select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%',:search,'%')) and role.id in :ids order by role.name ASC
```

FILE: GetChildRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetChildRoles {

    public static TypedQuery<RoleEntity> getChildRoles(EntityManager em, String parentRoleId) {
        String jpql = "select r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id = :parentRoleId";
        TypedQuery<RoleEntity> query = em.createQuery(jpql, RoleEntity.class);
        query.setParameter("parentRoleId", parentRoleId);
        return query;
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
        TypedQuery<RoleEntity> query = em.createQuery(jpql, RoleEntity.class);
        query.setParameter("parentRoleIds", parentRoleIds);
        return query;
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
        TypedQuery<UserConsentEntity> query = em.createQuery(jpql, UserConsentEntity.class);
        query.setParameter("userId", userId);
        query.setParameter("clientId", clientId);
        return query;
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
        TypedQuery<UserConsentEntity> query = em.createQuery(jpql, UserConsentEntity.class);
        query.setParameter("userId", userId);
        query.setParameter("clientStorageProvider", clientStorageProvider);
        query.setParameter("externalClientId", externalClientId);
        return query;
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
        TypedQuery<UserConsentEntity> query = em.createQuery(jpql, UserConsentEntity.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: UserConsentsByUser.jpql | JpqlQuery
```text
select consent from UserConsentEntity consent where consent.user.id = :userId
```

FILE: GetRealmUserByUsername.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmUserByUsername {

    public static TypedQuery<UserEntity> getRealmUserByUsername(EntityManager em, String username, String realmId) {
        String jpql = "select u from UserEntity u where u.username = :username and u.realmId = :realmId";
        TypedQuery<UserEntity> query = em.createQuery(jpql, UserEntity.class);
        query.setParameter("username", username);
        query.setParameter("realmId", realmId);
        return query;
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
        TypedQuery<UserEntity> query = em.createQuery(jpql, UserEntity.class);
        query.setParameter("email", email);
        query.setParameter("realmId", realmId);
        return query;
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
        TypedQuery<UserEntity> query = em.createQuery(jpql, UserEntity.class);
        query.setParameter("lastName", lastName);
        query.setParameter("realmId", realmId);
        return query;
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
        TypedQuery<UserEntity> query = em.createQuery(jpql, UserEntity.class);
        query.setParameter("first", first);
        query.setParameter("last", last);
        query.setParameter("realmId", realmId);
        return query;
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
        TypedQuery<UserEntity> query = em.createQuery(jpql, UserEntity.class);
        query.setParameter("clientInternalId", clientInternalId);
        query.setParameter("realmId", realmId);
        return query;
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
        TypedQuery<UserEntity> query = em.createQuery(jpql, UserEntity.class);
        query.setParameter("realmId", realmId);
        query.setParameter("name", name);
        query.setParameter("value", value);
        return query;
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
        TypedQuery<UserEntity> query = em.createQuery(jpql, UserEntity.class);
        query.setParameter("realmId", realmId);
        query.setParameter("name", name);
        query.setParameter("longValueHash", longValueHash);
        return query;
    }
}
```

FILE: GetRealmUsersByAttributeNameAndLongValue.jpql | JpqlQuery
```text
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
```

FILE: UserMemberOf.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class UserMemberOf {

    public static TypedQuery<UserGroupMembershipEntity> userMemberOf(EntityManager em, String userId, String groupId) {
        String jpql = "select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId";
        TypedQuery<UserGroupMembershipEntity> query = em.createQuery(jpql, UserGroupMembershipEntity.class);
        query.setParameter("userId", userId);
        query.setParameter("groupId", groupId);
        return query;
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
        TypedQuery<UserGroupMembershipEntity> query = em.createQuery(jpql, UserGroupMembershipEntity.class);
        query.setParameter("userId", userId);
        return query;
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
        Query query = em.createQuery(jpql);
        query.setParameter("realmId", realmId);
        query.setParameter("groupIds", groupIds);
        return query;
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
        TypedQuery<UserRoleMappingEntity> query = em.createQuery(jpql, UserRoleMappingEntity.class);
        query.setParameter("userId", userId);
        query.setParameter("roleId", roleId);
        return query;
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
        TypedQuery<UserRoleMappingEntity> query = em.createQuery(jpql, UserRoleMappingEntity.class);
        query.setParameter("userId", userId);
        return query;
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
        Query query = em.createQuery(jpql);
        query.setParameter("userId", userId);
        return query;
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
  "model": "Claude, by Anthropic; exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the input namespace org.keycloak.models.jpa.entities is kept for all entity and query classes, so the files are in that package instead of Shop.",
    "Write queries (bulk delete, bulk insert, bulk update) are not translated, as the input's own notes state; the 47 read-only named queries are translated, one query file pair each, with the query name as method name and as file name in UpperCamelCase.",
    "Query methods return TypedQuery of the entity where the JPQL selects an entity, and Query where it selects a column or an aggregate; the JPQL text is held both in a string constant in the Java file and in the matching .jpql file.",
    "Excerpt comments, license headers and the removed entity-level @NamedQueries blocks are not carried over; the left-out and rewritten queries are described here instead.",
    "Rewritten excerpt queries are kept as the excerpt wrote them (credentialByUser, findUserByFederatedIdentityAndRealm). Queries that compared the key column by name (link.USER_ID, m.GROUP_ID, m.USER_ID) are rewritten to navigate the mapped association (.user.id, .group.id), because USER_ID and GROUP_ID are not attributes of the entities; the rows returned are the same. userCountInGroups counts m.user.id instead of m.USER_ID.",
    "Hibernate-only annotations are dropped: @Nationalized (column types are taken from the database), @Access(AccessType.PROPERTY) (field access is used throughout), @Fetch and @BatchSize.",
    "Every @Table and @CollectionTable carries schema = {{schema}}.",
    "IdClass keys whose attribute is an entity reference (ClientAttributeEntity, ClientScopeAttributeEntity, ClientScopeRoleMappingEntity, CompositeRoleEntity, FederatedIdentityEntity, GroupRoleMappingEntity, UserConsentClientScopeEntity, UserGroupMembershipEntity, UserRequiredActionEntity, UserRoleMappingEntity) use String for that attribute, the type of the referenced primary key, as the JPA derived-identity rule requires; the entity-valued property of the entity class is unchanged.",
    "Two element collections of maps (authFlowBindings, registeredNodes) and the map collection config of ProtocolMapperEntity are left out with their accessors, as the input says; the other element collections (webOrigins, redirectUris, scopeMappingIds, ClientScopeEntity.scopeMappingIds) are mapped to WEB_ORIGINS, REDIRECT_URIS, SCOPE_MAPPING and CLIENT_SCOPE_ROLE_MAPPING.",
    "Classes outside the excerpt or outside the allowed class path are replaced: org.keycloak.common.util.Time becomes System.currentTimeMillis(); KeycloakModelUtils.generateId() becomes UUID.randomUUID().toString(); JpaHashUtils is replaced by a SHA-512 digest of the UTF-8 bytes (the lowercase variant hashes the lowercased value) - this hash function was not verified against the project and is an assumption matching the binary(64) columns; MembershipType is replaced by a String property membershipType with a String getter and setter.",
    "UserEntity gains setEmail(String), which delegates to setEmail(email, false); missing getters and setters were added for every mapped field (ClientEntity timestamps and scopeMappingIds, CredentialEntity version, UserAttributeEntity longValueHash, longValueHashLowerCase and longValue).",
    "The entity equals and hashCode methods are kept in null-safe form based on the ids; Key classes compare with java.util.Objects.",
    "Primitive mappings of nullable columns are kept as the input has them (for example CLIENT.NOT_BEFORE, CLIENT.NODE_REREG_TIMEOUT and CREDENTIAL.PRIORITY), which fails on NULL rows; this is not changed.",
    "JPQL attribute names that are also JPQL reserved words (group, type, value) are used after a dot as in the input; EclipseLink's acceptance of these after a dot was not verified.",
    "The JPQL concat with three arguments in getRoleIdsByNameContainingFromIdList is kept as written, relying on the multi-argument CONCAT of Jakarta Persistence 3.2.",
    "No code was compiled, run or checked against a database; no tool was used and no source was consulted."
  ]
}
```