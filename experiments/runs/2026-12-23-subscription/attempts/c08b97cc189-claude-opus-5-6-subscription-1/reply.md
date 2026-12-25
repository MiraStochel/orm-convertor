FILE: Entities.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace org.keycloak.models.jpa.entities;

[Serializable]
public class ClientAttributeEntity
{
    public virtual ClientEntity client { get; set; } = null!;
    public virtual string name { get; set; } = null!;
    public virtual string? value { get; set; }

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj)
            || (obj is ClientAttributeEntity that
                && Equals(client?.id, that.client?.id)
                && Equals(name, that.name));
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(client?.id, name);
    }
}

public class ClientEntity
{
    public const int ID_MAX_LENGTH = 36;

    public virtual string id { get; set; } = null!;
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string? clientId { get; set; }
    public virtual bool enabled { get; set; }
    public virtual bool alwaysDisplayInConsole { get; set; }
    public virtual string? secret { get; set; }
    public virtual string? registrationToken { get; set; }
    public virtual string? clientAuthenticatorType { get; set; }
    public virtual int? notBefore { get; set; }
    public virtual bool publicClient { get; set; }
    public virtual string? protocol { get; set; }
    public virtual bool frontchannelLogout { get; set; }
    public virtual bool fullScopeAllowed { get; set; }
    public virtual string? realmId { get; set; }
    public virtual long? createdTimestamp { get; set; }
    public virtual long? lastModifiedTimestamp { get; set; }
    public virtual ISet<string> webOrigins { get; set; } = new HashSet<string>();
    public virtual ISet<string> redirectUris { get; set; } = new HashSet<string>();
    public virtual ICollection<ClientAttributeEntity> attributes { get; set; } = new List<ClientAttributeEntity>();
    public virtual ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();
    public virtual bool surrogateAuthRequired { get; set; }
    public virtual string? rootUrl { get; set; }
    public virtual string? baseUrl { get; set; }
    public virtual string? managementUrl { get; set; }
    public virtual bool bearerOnly { get; set; }
    public virtual bool consentRequired { get; set; }
    public virtual bool standardFlowEnabled { get; set; }
    public virtual bool implicitFlowEnabled { get; set; }
    public virtual bool directAccessGrantsEnabled { get; set; }
    public virtual bool serviceAccountsEnabled { get; set; }
    public virtual int? nodeReRegistrationTimeout { get; set; }
    public virtual ISet<string> scopeMappingIds { get; set; } = new HashSet<string>();

    // @PrePersist in the source: to be called before the entity is saved.
    public virtual void updateTimestampsOnCreate()
    {
        createdTimestamp ??= DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        lastModifiedTimestamp ??= createdTimestamp;
    }

    // @PreUpdate in the source: to be called before a changed entity is flushed.
    public virtual void updateLastModifiedTimestamp()
    {
        lastModifiedTimestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    }

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj)
            || (obj is ClientEntity that && Equals(id, that.id));
    }

    public override int GetHashCode()
    {
        return id is null ? 0 : id.GetHashCode();
    }
}

[Serializable]
public class ClientScopeAttributeEntity
{
    public virtual ClientScopeEntity clientScope { get; set; } = null!;
    public virtual string name { get; set; } = null!;
    public virtual string? value { get; set; }

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj)
            || (obj is ClientScopeAttributeEntity that
                && Equals(clientScope?.id, that.clientScope?.id)
                && Equals(name, that.name));
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(clientScope?.id, name);
    }
}

[Serializable]
public class ClientScopeClientMappingEntity
{
    public virtual string clientScopeId { get; set; } = null!;
    public virtual string clientId { get; set; } = null!;
    public virtual bool defaultScope { get; set; }

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj)
            || (obj is ClientScopeClientMappingEntity that
                && Equals(clientScopeId, that.clientScopeId)
                && Equals(clientId, that.clientId));
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(clientScopeId, clientId);
    }
}

public class ClientScopeEntity
{
    public virtual string id { get; set; } = null!;
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();
    public virtual string? realmId { get; set; }
    public virtual string? protocol { get; set; }
    public virtual ICollection<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();
    public virtual ISet<string> scopeMappingIds { get; set; } = new HashSet<string>();

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj)
            || (obj is ClientScopeEntity that && Equals(id, that.id));
    }

    public override int GetHashCode()
    {
        return id is null ? 0 : id.GetHashCode();
    }
}

[Serializable]
public class ClientScopeRoleMappingEntity
{
    public virtual ClientScopeEntity clientScope { get; set; } = null!;
    public virtual RoleEntity role { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj)
            || (obj is ClientScopeRoleMappingEntity that
                && Equals(clientScope?.id, that.clientScope?.id)
                && Equals(role?.id, that.role?.id));
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(clientScope?.id, role?.id);
    }
}

[Serializable]
public class CompositeRoleEntity
{
    public CompositeRoleEntity()
    {
    }

    public CompositeRoleEntity(RoleEntity parentRole, RoleEntity childRole)
    {
        this.parentRole = parentRole;
        this.childRole = childRole;
    }

    public virtual RoleEntity parentRole { get; set; } = null!;
    public virtual RoleEntity childRole { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj)
            || (obj is CompositeRoleEntity that
                && Equals(parentRole?.id, that.parentRole?.id)
                && Equals(childRole?.id, that.childRole?.id));
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(childRole?.id, parentRole?.id);
    }
}

public class CredentialEntity
{
    public virtual string id { get; set; } = null!;
    public virtual string? type { get; set; }
    public virtual string? userLabel { get; set; }
    public virtual long? createdDate { get; set; }
    public virtual UserEntity? user { get; set; }
    public virtual string? secretData { get; set; }
    public virtual string? credentialData { get; set; }
    public virtual int? priority { get; set; }
    public virtual byte[]? salt { get; set; }
    public virtual int version { get; set; }

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj)
            || (obj is CredentialEntity that && Equals(id, that.id));
    }

    public override int GetHashCode()
    {
        return id is null ? 0 : id.GetHashCode();
    }
}

[Serializable]
public class FederatedIdentityEntity
{
    public virtual UserEntity user { get; set; } = null!;
    public virtual string? realmId { get; set; }
    public virtual string identityProvider { get; set; } = null!;
    public virtual string? userId { get; set; }
    public virtual string? userName { get; set; }
    public virtual string? token { get; set; }

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj)
            || (obj is FederatedIdentityEntity that
                && Equals(identityProvider, that.identityProvider)
                && Equals(user?.id, that.user?.id));
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(user?.id, identityProvider);
    }
}

public class GroupAttributeEntity
{
    public virtual string id { get; set; } = null!;
    public virtual GroupEntity group { get; set; } = null!;
    public virtual string name { get; set; } = null!;
    public virtual string? value { get; set; }

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj)
            || (obj is GroupAttributeEntity that && Equals(id, that.id));
    }

    public override int GetHashCode()
    {
        return id is null ? 0 : id.GetHashCode();
    }
}

public class GroupEntity
{
    // ID set in the PARENT column to mark the group as top level.
    public const string TOP_PARENT_ID = " ";

    public virtual string id { get; set; } = null!;
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string parentId { get; set; } = null!;
    public virtual string? realm { get; set; }
    public virtual int type { get; set; }
    public virtual long? createdTimestamp { get; set; }
    public virtual long? lastModifiedTimestamp { get; set; }
    public virtual string? organizationId { get; set; }
    public virtual ICollection<GroupAttributeEntity> attributes { get; set; } = new List<GroupAttributeEntity>();

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj)
            || (obj is GroupEntity that && Equals(id, that.id));
    }

    public override int GetHashCode()
    {
        return id is null ? 0 : id.GetHashCode();
    }
}

[Serializable]
public class GroupRoleMappingEntity
{
    public virtual GroupEntity group { get; set; } = null!;
    public virtual string roleId { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj)
            || (obj is GroupRoleMappingEntity that
                && Equals(roleId, that.roleId)
                && Equals(group?.id, that.group?.id));
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(group?.id, roleId);
    }
}

public class ProtocolMapperEntity
{
    public virtual string id { get; set; } = null!;
    public virtual string name { get; set; } = null!;
    public virtual string protocol { get; set; } = null!;
    public virtual string protocolMapper { get; set; } = null!;
    public virtual ClientEntity? client { get; set; }
    public virtual ClientScopeEntity? clientScope { get; set; }

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj)
            || (obj is ProtocolMapperEntity that && Equals(id, that.id));
    }

    public override int GetHashCode()
    {
        return id is null ? 0 : id.GetHashCode();
    }
}

public class RoleAttributeEntity
{
    public virtual string id { get; set; } = null!;
    public virtual RoleEntity role { get; set; } = null!;
    public virtual string name { get; set; } = null!;
    public virtual string? value { get; set; }

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj)
            || (obj is RoleAttributeEntity that && Equals(id, that.id));
    }

    public override int GetHashCode()
    {
        return id is null ? 0 : id.GetHashCode();
    }
}

public class RoleEntity
{
    public virtual string id { get; set; } = null!;
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string? realmId { get; set; }
    public virtual bool clientRole { get; set; }
    public virtual string? clientId { get; set; }
    public virtual string? clientRealmConstraint { get; set; }
    public virtual IList<RoleAttributeEntity> attributes { get; set; } = new List<RoleAttributeEntity>();

    // Setter of the source: keeps the unique constraint column in step.
    public virtual void setRealmId(string? realmId)
    {
        this.realmId = realmId;
        this.clientRealmConstraint = realmId;
    }

    // Setter of the source: keeps the unique constraint column in step.
    public virtual void setClientId(string? clientId)
    {
        this.clientId = clientId;
        this.clientRealmConstraint = clientId;
    }

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj)
            || (obj is RoleEntity that && Equals(id, that.id));
    }

    public override int GetHashCode()
    {
        return id is null ? 0 : id.GetHashCode();
    }
}

public class UserAttributeEntity
{
    public virtual string id { get; set; } = null!;
    public virtual UserEntity user { get; set; } = null!;
    public virtual string name { get; set; } = null!;
    public virtual string? value { get; set; }
    public virtual byte[]? longValueHash { get; set; }
    public virtual byte[]? longValueHashLowerCase { get; set; }
    public virtual string? longValue { get; set; }

    // Getter of the source: the short or the long value, whichever is set.
    public virtual string? getValue()
    {
        if (value != null && longValue != null)
        {
            throw new InvalidOperationException(
                $"User with id {user?.id} should not have set both `value` and `longValue` for attribute {name}.");
        }

        return value ?? longValue;
    }

    // Setter of the source: stores values over 255 characters in the long columns.
    public virtual void setValue(string? newValue)
    {
        if (newValue != null && newValue.Length > 255)
        {
            this.value = null;
            this.longValue = newValue;
            this.longValueHash = SHA512.HashData(Encoding.UTF8.GetBytes(newValue));
            this.longValueHashLowerCase = SHA512.HashData(Encoding.UTF8.GetBytes(newValue.ToLowerInvariant()));
        }
        else
        {
            this.value = newValue;
            this.longValue = null;
            this.longValueHash = null;
            this.longValueHashLowerCase = null;
        }
    }

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj)
            || (obj is UserAttributeEntity that && Equals(id, that.id));
    }

    public override int GetHashCode()
    {
        return id is null ? 0 : id.GetHashCode();
    }
}

[Serializable]
public class UserConsentClientScopeEntity
{
    public const string NOT_AVAILABLE_PARAM = "#N A#";

    public virtual UserConsentEntity userConsent { get; set; } = null!;
    public virtual string scopeId { get; set; } = null!;
    public virtual string parameter { get; set; } = null!;

    // Getter of the source: null stands for the "not available" marker.
    public virtual string? getParameter()
    {
        return parameter == NOT_AVAILABLE_PARAM ? null : parameter;
    }

    // Setter of the source: stores the "not available" marker for null.
    public virtual void setParameter(string? newParameter)
    {
        this.parameter = newParameter ?? NOT_AVAILABLE_PARAM;
    }

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj)
            || (obj is UserConsentClientScopeEntity that
                && Equals(userConsent?.id, that.userConsent?.id)
                && Equals(scopeId, that.scopeId)
                && Equals(parameter, that.parameter));
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(userConsent?.id, scopeId, parameter);
    }
}

public class UserConsentEntity
{
    public virtual string id { get; set; } = null!;
    public virtual UserEntity user { get; set; } = null!;
    public virtual string? clientId { get; set; }
    public virtual string? clientStorageProvider { get; set; }
    public virtual string? externalClientId { get; set; }
    public virtual ICollection<UserConsentClientScopeEntity> grantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();
    public virtual long? createdDate { get; set; }
    public virtual long? lastUpdatedDate { get; set; }

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj)
            || (obj is UserConsentEntity that && Equals(id, that.id));
    }

    public override int GetHashCode()
    {
        return id is null ? 0 : id.GetHashCode();
    }
}

public class UserEntity
{
    public virtual string id { get; set; } = null!;
    public virtual string? username { get; set; }
    public virtual string? firstName { get; set; }
    public virtual long? createdTimestamp { get; set; }
    public virtual long? lastModifiedTimestamp { get; set; }
    public virtual string? lastName { get; set; }
    public virtual string? email { get; set; }
    public virtual bool enabled { get; set; }
    public virtual bool emailVerified { get; set; }
    public virtual string? emailConstraint { get; set; } = Guid.NewGuid().ToString();
    public virtual string? realmId { get; set; }
    public virtual ICollection<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();
    public virtual ICollection<UserRequiredActionEntity> requiredActions { get; set; } = new List<UserRequiredActionEntity>();
    public virtual ICollection<CredentialEntity> credentials { get; set; } = new List<CredentialEntity>();
    public virtual ICollection<FederatedIdentityEntity> federatedIdentities { get; set; } = new List<FederatedIdentityEntity>();
    public virtual string? federationLink { get; set; }
    public virtual string? serviceAccountClientLink { get; set; }
    public virtual int notBefore { get; set; }

    // Setter of the source: keeps the unique constraint column in step.
    public virtual void setEmail(string? newEmail, bool allowDuplicate)
    {
        this.email = newEmail;
        this.emailConstraint = newEmail == null || allowDuplicate ? Guid.NewGuid().ToString() : newEmail;
    }

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj)
            || (obj is UserEntity that && Equals(id, that.id));
    }

    public override int GetHashCode()
    {
        return id is null ? 0 : id.GetHashCode();
    }
}

[Serializable]
public class UserGroupMembershipEntity
{
    public virtual UserEntity user { get; set; } = null!;
    public virtual string groupId { get; set; } = null!;
    public virtual string membershipType { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj)
            || (obj is UserGroupMembershipEntity that
                && Equals(groupId, that.groupId)
                && Equals(user?.id, that.user?.id));
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(user?.id, groupId);
    }
}

[Serializable]
public class UserRequiredActionEntity
{
    public virtual UserEntity user { get; set; } = null!;
    public virtual string action { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj)
            || (obj is UserRequiredActionEntity that
                && Equals(action, that.action)
                && Equals(user?.id, that.user?.id));
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(user?.id, action);
    }
}

[Serializable]
public class UserRoleMappingEntity
{
    public virtual UserEntity user { get; set; } = null!;
    public virtual string roleId { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj)
            || (obj is UserRoleMappingEntity that
                && Equals(roleId, that.roleId)
                && Equals(user?.id, that.user?.id));
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(user?.id, roleId);
    }
}
```

FILE: Entities.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
  <class name="ClientAttributeEntity" table="CLIENT_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="client" column="CLIENT_ID" class="ClientEntity" />
      <key-property name="name" column="NAME" type="AnsiString" />
    </composite-id>
    <property name="value" column="VALUE" type="StringClob" />
  </class>
  <class name="ClientEntity" table="CLIENT" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" />
    <property name="description" column="DESCRIPTION" type="String" />
    <property name="clientId" column="CLIENT_ID" type="AnsiString" />
    <property name="enabled" column="ENABLED" type="Boolean" not-null="true" />
    <property name="alwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE" type="Boolean" not-null="true" />
    <property name="secret" column="SECRET" type="AnsiString" />
    <property name="registrationToken" column="REGISTRATION_TOKEN" type="AnsiString" />
    <property name="clientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE" type="AnsiString" />
    <property name="notBefore" column="NOT_BEFORE" type="Int32" />
    <property name="publicClient" column="PUBLIC_CLIENT" type="Boolean" not-null="true" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" />
    <property name="frontchannelLogout" column="FRONTCHANNEL_LOGOUT" type="Boolean" not-null="true" />
    <property name="fullScopeAllowed" column="FULL_SCOPE_ALLOWED" type="Boolean" not-null="true" />
    <property name="realmId" column="REALM_ID" type="AnsiString" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64" />
    <set name="webOrigins" table="WEB_ORIGINS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="AnsiString" not-null="true" />
    </set>
    <set name="redirectUris" table="REDIRECT_URIS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="AnsiString" not-null="true" />
    </set>
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="ClientAttributeEntity" />
    </bag>
    <bag name="protocolMappers" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
    <property name="surrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED" type="Boolean" not-null="true" />
    <property name="rootUrl" column="ROOT_URL" type="AnsiString" />
    <property name="baseUrl" column="BASE_URL" type="AnsiString" />
    <property name="managementUrl" column="MANAGEMENT_URL" type="AnsiString" />
    <property name="bearerOnly" column="BEARER_ONLY" type="Boolean" not-null="true" />
    <property name="consentRequired" column="CONSENT_REQUIRED" type="Boolean" not-null="true" />
    <property name="standardFlowEnabled" column="STANDARD_FLOW_ENABLED" type="Boolean" not-null="true" />
    <property name="implicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED" type="Boolean" not-null="true" />
    <property name="directAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED" type="Boolean" not-null="true" />
    <property name="serviceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED" type="Boolean" not-null="true" />
    <property name="nodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT" type="Int32" />
    <set name="scopeMappingIds" table="SCOPE_MAPPING" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="ROLE_ID" type="AnsiString" not-null="true" />
    </set>
  </class>
  <class name="ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="clientScope" column="SCOPE_ID" class="ClientScopeEntity" />
      <key-property name="name" column="NAME" type="AnsiString" />
    </composite-id>
    <property name="value" column="VALUE" type="AnsiString" />
  </class>
  <class name="ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT" schema="{{schema}}">
    <composite-id>
      <key-property name="clientScopeId" column="SCOPE_ID" type="AnsiString" />
      <key-property name="clientId" column="CLIENT_ID" type="AnsiString" />
    </composite-id>
    <property name="defaultScope" column="DEFAULT_SCOPE" type="Boolean" not-null="true" />
  </class>
  <class name="ClientScopeEntity" table="CLIENT_SCOPE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="AnsiString" />
    <property name="description" column="DESCRIPTION" type="String" />
    <bag name="protocolMappers" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_SCOPE_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
    <property name="realmId" column="REALM_ID" type="AnsiString" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" />
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="SCOPE_ID" />
      <one-to-many class="ClientScopeAttributeEntity" />
    </bag>
    <set name="scopeMappingIds" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
      <key column="SCOPE_ID" />
      <element column="ROLE_ID" type="AnsiString" not-null="true" />
    </set>
  </class>
  <class name="ClientScopeRoleMappingEntity" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="clientScope" column="SCOPE_ID" class="ClientScopeEntity" />
      <key-many-to-one name="role" column="ROLE_ID" class="RoleEntity" />
    </composite-id>
  </class>
  <class name="CompositeRoleEntity" table="COMPOSITE_ROLE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="parentRole" column="COMPOSITE" class="RoleEntity" />
      <key-many-to-one name="childRole" column="CHILD_ROLE" class="RoleEntity" />
    </composite-id>
  </class>
  <class name="CredentialEntity" table="CREDENTIAL" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <version name="version" column="VERSION" type="Int32" />
    <property name="type" column="TYPE" type="AnsiString" />
    <property name="userLabel" column="USER_LABEL" type="AnsiString" />
    <property name="createdDate" column="CREATED_DATE" type="Int64" />
    <many-to-one name="user" column="USER_ID" class="UserEntity" />
    <property name="secretData" column="SECRET_DATA" type="AnsiString" length="2147483647" />
    <property name="credentialData" column="CREDENTIAL_DATA" type="AnsiString" length="2147483647" />
    <property name="priority" column="PRIORITY" type="Int32" />
    <property name="salt" column="SALT" />
  </class>
  <class name="FederatedIdentityEntity" table="FEDERATED_IDENTITY" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" column="USER_ID" class="UserEntity" />
      <key-property name="identityProvider" column="IDENTITY_PROVIDER" type="AnsiString" />
    </composite-id>
    <property name="realmId" column="REALM_ID" type="AnsiString" />
    <property name="userId" column="FEDERATED_USER_ID" type="AnsiString" />
    <property name="userName" column="FEDERATED_USERNAME" type="AnsiString" />
    <property name="token" column="TOKEN" type="AnsiString" length="2147483647" />
  </class>
  <class name="GroupAttributeEntity" table="GROUP_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <many-to-one name="group" column="GROUP_ID" class="GroupEntity" not-null="true" />
    <property name="name" column="NAME" type="AnsiString" not-null="true" />
    <property name="value" column="VALUE" type="String" />
  </class>
  <class name="GroupEntity" table="KEYCLOAK_GROUP" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" />
    <property name="description" column="DESCRIPTION" type="String" />
    <property name="parentId" column="PARENT_GROUP" type="AnsiString" not-null="true" />
    <property name="realm" column="REALM_ID" type="AnsiString" />
    <property name="type" column="TYPE" type="Int32" not-null="true" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64" />
    <property name="organizationId" column="ORG_ID" type="AnsiString" />
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="GROUP_ID" />
      <one-to-many class="GroupAttributeEntity" />
    </bag>
  </class>
  <class name="GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="group" column="GROUP_ID" class="GroupEntity" />
      <key-property name="roleId" column="ROLE_ID" type="AnsiString" />
    </composite-id>
  </class>
  <class name="ProtocolMapperEntity" table="PROTOCOL_MAPPER" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="AnsiString" not-null="true" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" not-null="true" />
    <property name="protocolMapper" column="PROTOCOL_MAPPER_NAME" type="AnsiString" not-null="true" />
    <many-to-one name="client" column="CLIENT_ID" class="ClientEntity" />
    <many-to-one name="clientScope" column="CLIENT_SCOPE_ID" class="ClientScopeEntity" />
  </class>
  <class name="RoleAttributeEntity" table="ROLE_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <many-to-one name="role" column="ROLE_ID" class="RoleEntity" not-null="true" />
    <property name="name" column="NAME" type="AnsiString" not-null="true" />
    <property name="value" column="VALUE" type="String" />
  </class>
  <class name="RoleEntity" table="KEYCLOAK_ROLE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" />
    <property name="description" column="DESCRIPTION" type="String" />
    <property name="realmId" column="REALM_ID" type="AnsiString" />
    <property name="clientRole" column="CLIENT_ROLE" type="Boolean" not-null="true" />
    <property name="clientId" column="CLIENT" type="AnsiString" />
    <property name="clientRealmConstraint" column="CLIENT_REALM_CONSTRAINT" type="AnsiString" />
    <bag name="attributes" inverse="true" cascade="delete" fetch="select" batch-size="20">
      <key column="ROLE_ID" />
      <one-to-many class="RoleAttributeEntity" />
    </bag>
  </class>
  <class name="UserAttributeEntity" table="USER_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" column="USER_ID" class="UserEntity" not-null="true" />
    <property name="name" column="NAME" type="AnsiString" not-null="true" />
    <property name="value" column="VALUE" type="String" />
    <property name="longValueHash" column="LONG_VALUE_HASH" />
    <property name="longValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE" />
    <property name="longValue" column="LONG_VALUE" type="StringClob" />
  </class>
  <class name="UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="userConsent" column="USER_CONSENT_ID" class="UserConsentEntity" />
      <key-property name="scopeId" column="SCOPE_ID" type="AnsiString" />
      <key-property name="parameter" column="PARAMETER" type="AnsiString" />
    </composite-id>
  </class>
  <class name="UserConsentEntity" table="USER_CONSENT" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" column="USER_ID" class="UserEntity" not-null="true" />
    <property name="clientId" column="CLIENT_ID" type="AnsiString" />
    <property name="clientStorageProvider" column="CLIENT_STORAGE_PROVIDER" type="AnsiString" />
    <property name="externalClientId" column="EXTERNAL_CLIENT_ID" type="AnsiString" />
    <bag name="grantedClientScopes" inverse="true" cascade="delete,delete-orphan">
      <key column="USER_CONSENT_ID" />
      <one-to-many class="UserConsentClientScopeEntity" />
    </bag>
    <property name="createdDate" column="CREATED_DATE" type="Int64" />
    <property name="lastUpdatedDate" column="LAST_UPDATED_DATE" type="Int64" />
  </class>
  <class name="UserEntity" table="USER_ENTITY" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="username" column="USERNAME" type="String" />
    <property name="firstName" column="FIRST_NAME" type="String" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64" />
    <property name="lastName" column="LAST_NAME" type="String" />
    <property name="email" column="EMAIL" type="AnsiString" />
    <property name="enabled" column="ENABLED" type="Boolean" not-null="true" />
    <property name="emailVerified" column="EMAIL_VERIFIED" type="Boolean" not-null="true" />
    <property name="emailConstraint" column="EMAIL_CONSTRAINT" type="AnsiString" />
    <property name="realmId" column="REALM_ID" type="AnsiString" />
    <bag name="attributes" inverse="true" cascade="delete" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="UserAttributeEntity" />
    </bag>
    <bag name="requiredActions" inverse="true" cascade="delete,delete-orphan" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="UserRequiredActionEntity" />
    </bag>
    <bag name="credentials" inverse="true" cascade="delete,delete-orphan" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="CredentialEntity" />
    </bag>
    <bag name="federatedIdentities" inverse="true" cascade="delete,delete-orphan" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="FederatedIdentityEntity" />
    </bag>
    <property name="federationLink" column="FEDERATION_LINK" type="AnsiString" />
    <property name="serviceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK" type="AnsiString" />
    <property name="notBefore" column="NOT_BEFORE" type="Int32" not-null="true" />
  </class>
  <class name="UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" column="USER_ID" class="UserEntity" />
      <key-property name="groupId" column="GROUP_ID" type="AnsiString" />
    </composite-id>
    <property name="membershipType" column="MEMBERSHIP_TYPE" type="AnsiString" not-null="true" />
  </class>
  <class name="UserRequiredActionEntity" table="USER_REQUIRED_ACTION" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" column="USER_ID" class="UserEntity" />
      <key-property name="action" column="REQUIRED_ACTION" type="AnsiString" />
    </composite-id>
  </class>
  <class name="UserRoleMappingEntity" table="USER_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" column="USER_ID" class="UserEntity" />
      <key-property name="roleId" column="ROLE_ID" type="AnsiString" />
    </composite-id>
  </class>
</hibernate-mapping>
```

FILE: GetClientByIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientByIdQuery
{
    public static IQuery GetClientById(ISession session, string id, string realm)
    {
        return session.CreateQuery(
                "select client from ClientEntity client where client.id = :id and client.realmId = :realm")
            .SetAnsiString("id", id)
            .SetAnsiString("realm", realm);
    }
}
```

FILE: GetClientById.hql | HqlQuery
```hql
select client from ClientEntity client where client.id = :id and client.realmId = :realm
```

FILE: GetAlwaysDisplayInConsoleClientsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetAlwaysDisplayInConsoleClientsQuery
{
    public static IQuery GetAlwaysDisplayInConsoleClients(ISession session, string realm)
    {
        return session.CreateQuery(
                "select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId")
            .SetAnsiString("realm", realm);
    }
}
```

FILE: GetAlwaysDisplayInConsoleClients.hql | HqlQuery
```hql
select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId
```

FILE: FindClientIdByClientIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindClientIdByClientIdQuery
{
    public static IQuery FindClientIdByClientId(ISession session, string clientId, string realm)
    {
        return session.CreateQuery(
                "select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm")
            .SetAnsiString("clientId", clientId)
            .SetAnsiString("realm", realm);
    }
}
```

FILE: FindClientIdByClientId.hql | HqlQuery
```hql
select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: FindClientByClientIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindClientByClientIdQuery
{
    public static IQuery FindClientByClientId(ISession session, string clientId, string realm)
    {
        return session.CreateQuery(
                "select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm")
            .SetAnsiString("clientId", clientId)
            .SetAnsiString("realm", realm);
    }
}
```

FILE: FindClientByClientId.hql | HqlQuery
```hql
select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: ClientScopeClientMappingIdsByClientQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeClientMappingIdsByClientQuery
{
    public static IQuery ClientScopeClientMappingIdsByClient(ISession session, string clientId, bool defaultScope)
    {
        return session.CreateQuery(
                "select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope")
            .SetAnsiString("clientId", clientId)
            .SetBoolean("defaultScope", defaultScope);
    }
}
```

FILE: ClientScopeClientMappingIdsByClient.hql | HqlQuery
```hql
select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope
```

FILE: GetClientScopeIdsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopeIdsQuery
{
    public static IQuery GetClientScopeIds(ISession session, string realm)
    {
        return session.CreateQuery(
                "select scope.id from ClientScopeEntity scope where scope.realmId = :realm")
            .SetAnsiString("realm", realm);
    }
}
```

FILE: GetClientScopeIds.hql | HqlQuery
```hql
select scope.id from ClientScopeEntity scope where scope.realmId = :realm
```

FILE: GetClientScopesByProtocolQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopesByProtocolQuery
{
    public static IQuery GetClientScopesByProtocol(ISession session, string realm, string protocol)
    {
        return session.CreateQuery(
                "select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol")
            .SetAnsiString("realm", realm)
            .SetAnsiString("protocol", protocol);
    }
}
```

FILE: GetClientScopesByProtocol.hql | HqlQuery
```hql
select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol
```

FILE: CredentialByUserQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class CredentialByUserQuery
{
    public static IQuery CredentialByUser(ISession session, string userId)
    {
        return session.CreateQuery(
                "select cred from CredentialEntity cred where exists (select u.id from UserEntity u where cred.user.id = u.id and u.id = :userId) order by cred.priority")
            .SetAnsiString("userId", userId);
    }
}
```

FILE: CredentialByUser.hql | HqlQuery
```hql
select cred from CredentialEntity cred where exists (select u.id from UserEntity u where cred.user.id = u.id and u.id = :userId) order by cred.priority
```

FILE: FindFederatedIdentityByUserQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserQuery
{
    public static IQuery FindFederatedIdentityByUser(ISession session, string userId)
    {
        return session.CreateQuery(
                "select link from FederatedIdentityEntity link where link.user.id = :userId")
            .SetAnsiString("userId", userId);
    }
}
```

FILE: FindFederatedIdentityByUser.hql | HqlQuery
```hql
select link from FederatedIdentityEntity link where link.user.id = :userId
```

FILE: FindFederatedIdentityByUserAndProviderQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserAndProviderQuery
{
    public static IQuery FindFederatedIdentityByUserAndProvider(ISession session, string userId, string identityProvider)
    {
        return session.CreateQuery(
                "select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider")
            .SetAnsiString("userId", userId)
            .SetAnsiString("identityProvider", identityProvider);
    }
}
```

FILE: FindFederatedIdentityByUserAndProvider.hql | HqlQuery
```hql
select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider
```

FILE: FindUserByFederatedIdentityAndRealmQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindUserByFederatedIdentityAndRealmQuery
{
    public static IQuery FindUserByFederatedIdentityAndRealm(ISession session, string realmId, string identityProvider, string userId)
    {
        return session.CreateQuery(
                "select u from UserEntity u where exists (select link.identityProvider from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)")
            .SetAnsiString("realmId", realmId)
            .SetAnsiString("identityProvider", identityProvider)
            .SetAnsiString("userId", userId);
    }
}
```

FILE: FindUserByFederatedIdentityAndRealm.hql | HqlQuery
```hql
select u from UserEntity u where exists (select link.identityProvider from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
```

FILE: GetGroupAttributesByNameAndValueQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupAttributesByNameAndValueQuery
{
    public static IQuery GetGroupAttributesByNameAndValue(ISession session, string name, string value)
    {
        return session.CreateQuery(
                "select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value")
            .SetAnsiString("name", name)
            .SetString("value", value);
    }
}
```

FILE: GetGroupAttributesByNameAndValue.hql | HqlQuery
```hql
select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value
```

FILE: GetGroupIdsByParentQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupIdsByParentQuery
{
    public static IQuery GetGroupIdsByParent(ISession session, string realm, string parent)
    {
        return session.CreateQuery(
                "select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name asc")
            .SetAnsiString("realm", realm)
            .SetAnsiString("parent", parent);
    }
}
```

FILE: GetGroupIdsByParent.hql | HqlQuery
```hql
select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name asc
```

FILE: GetChildGroupIdsByParentIdsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetChildGroupIdsByParentIdsQuery
{
    public static IQuery GetChildGroupIdsByParentIds(ISession session, string realm, IEnumerable<string> parentIds)
    {
        // An empty list matches no row, as in the source: "in (null)" is never true.
        var parentIdList = new List<string?>(parentIds);
        if (parentIdList.Count == 0)
        {
            parentIdList.Add(null);
        }

        return session.CreateQuery(
                "select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)")
            .SetAnsiString("realm", realm)
            .SetParameterList("parentIds", parentIdList, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetChildGroupIdsByParentIds.hql | HqlQuery
```hql
select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)
```

FILE: GroupHasRoleQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GroupHasRoleQuery
{
    public static IQuery GroupHasRole(ISession session, string groupId, string roleId)
    {
        return session.CreateQuery(
                "select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId")
            .SetAnsiString("groupId", groupId)
            .SetAnsiString("roleId", roleId);
    }
}
```

FILE: GroupHasRole.hql | HqlQuery
```hql
select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId
```

FILE: GroupRoleMappingsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingsQuery
{
    public static IQuery GroupRoleMappings(ISession session, string groupId)
    {
        return session.CreateQuery(
                "select m from GroupRoleMappingEntity m where m.group.id = :groupId")
            .SetAnsiString("groupId", groupId);
    }
}
```

FILE: GroupRoleMappings.hql | HqlQuery
```hql
select m from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: GroupRoleMappingIdsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingIdsQuery
{
    public static IQuery GroupRoleMappingIds(ISession session, string groupId)
    {
        return session.CreateQuery(
                "select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId")
            .SetAnsiString("groupId", groupId);
    }
}
```

FILE: GroupRoleMappingIds.hql | HqlQuery
```hql
select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: GetClientRolesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRolesQuery
{
    public static IQuery GetClientRoles(ISession session, string client)
    {
        return session.CreateQuery(
                "select role from RoleEntity role where role.clientId = :client order by role.name")
            .SetAnsiString("client", client);
    }
}
```

FILE: GetClientRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientId = :client order by role.name
```

FILE: GetClientRoleIdsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdsQuery
{
    public static IQuery GetClientRoleIds(ISession session, string client)
    {
        return session.CreateQuery(
                "select role.id from RoleEntity role where role.clientId = :client")
            .SetAnsiString("client", client);
    }
}
```

FILE: GetClientRoleIds.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.clientId = :client
```

FILE: GetClientRoleByNameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleByNameQuery
{
    public static IQuery GetClientRoleByName(ISession session, string name, string client)
    {
        return session.CreateQuery(
                "select role from RoleEntity role where role.name = :name and role.clientId = :client")
            .SetString("name", name)
            .SetAnsiString("client", client);
    }
}
```

FILE: GetClientRoleByName.hql | HqlQuery
```hql
select role from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: GetClientRoleIdByNameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdByNameQuery
{
    public static IQuery GetClientRoleIdByName(ISession session, string name, string client)
    {
        return session.CreateQuery(
                "select role.id from RoleEntity role where role.name = :name and role.clientId = :client")
            .SetString("name", name)
            .SetAnsiString("client", client);
    }
}
```

FILE: GetClientRoleIdByName.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: SearchForClientRolesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class SearchForClientRolesQuery
{
    public static IQuery SearchForClientRoles(ISession session, string client, string search)
    {
        return session.CreateQuery(
                "select role from RoleEntity role where role.clientId = :client and (lower(role.name) like :search or lower(role.description) like :search) order by role.name")
            .SetAnsiString("client", client)
            .SetString("search", search);
    }
}
```

FILE: SearchForClientRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientId = :client and (lower(role.name) like :search or lower(role.description) like :search) order by role.name
```

FILE: GetRealmRolesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRolesQuery
{
    public static IQuery GetRealmRoles(ISession session, string realm)
    {
        return session.CreateQuery(
                "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name")
            .SetAnsiString("realm", realm);
    }
}
```

FILE: GetRealmRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name
```

FILE: GetRealmRoleIdsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdsQuery
{
    public static IQuery GetRealmRoleIds(ISession session, string realm)
    {
        return session.CreateQuery(
                "select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm")
            .SetAnsiString("realm", realm);
    }
}
```

FILE: GetRealmRoleIds.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm
```

FILE: GetRealmRoleByNameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleByNameQuery
{
    public static IQuery GetRealmRoleByName(ISession session, string name, string realm)
    {
        return session.CreateQuery(
                "select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm")
            .SetString("name", name)
            .SetAnsiString("realm", realm);
    }
}
```

FILE: GetRealmRoleByName.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: GetRealmRoleIdByNameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdByNameQuery
{
    public static IQuery GetRealmRoleIdByName(ISession session, string name, string realm)
    {
        return session.CreateQuery(
                "select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm")
            .SetString("name", name)
            .SetAnsiString("realm", realm);
    }
}
```

FILE: GetRealmRoleIdByName.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: SearchForRealmRolesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class SearchForRealmRolesQuery
{
    public static IQuery SearchForRealmRoles(ISession session, string realm, string search)
    {
        return session.CreateQuery(
                "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and (lower(role.name) like :search or lower(role.description) like :search) order by role.name")
            .SetAnsiString("realm", realm)
            .SetString("search", search);
    }
}
```

FILE: SearchForRealmRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and (lower(role.name) like :search or lower(role.description) like :search) order by role.name
```

FILE: GetRoleIdsFromIdListQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsFromIdListQuery
{
    public static IQuery GetRoleIdsFromIdList(ISession session, string realm, IEnumerable<string> ids)
    {
        // An empty list matches no row, as in the source: "in (null)" is never true.
        var idList = new List<string?>(ids);
        if (idList.Count == 0)
        {
            idList.Add(null);
        }

        return session.CreateQuery(
                "select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name asc")
            .SetAnsiString("realm", realm)
            .SetParameterList("ids", idList, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetRoleIdsFromIdList.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name asc
```

FILE: GetRoleIdsByNameContainingFromIdListQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
    public static IQuery GetRoleIdsByNameContainingFromIdList(ISession session, string realm, string search, IEnumerable<string> ids)
    {
        // An empty list matches no row, as in the source: "in (null)" is never true.
        var idList = new List<string?>(ids);
        if (idList.Count == 0)
        {
            idList.Add(null);
        }

        return session.CreateQuery(
                "select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%', :search, '%')) and role.id in (:ids) order by role.name asc")
            .SetAnsiString("realm", realm)
            .SetString("search", search)
            .SetParameterList("ids", idList, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetRoleIdsByNameContainingFromIdList.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%', :search, '%')) and role.id in (:ids) order by role.name asc
```

FILE: GetChildRolesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesQuery
{
    public static IQuery GetChildRoles(ISession session, string parentRoleId)
    {
        return session.CreateQuery(
                "select r from RoleEntity r inner join CompositeRoleEntity c with r.id = c.childRole.id where c.parentRole.id = :parentRoleId")
            .SetAnsiString("parentRoleId", parentRoleId);
    }
}
```

FILE: GetChildRoles.hql | HqlQuery
```hql
select r from RoleEntity r inner join CompositeRoleEntity c with r.id = c.childRole.id where c.parentRole.id = :parentRoleId
```

FILE: GetChildRolesFromParentIdsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesFromParentIdsQuery
{
    public static IQuery GetChildRolesFromParentIds(ISession session, IEnumerable<string> parentRoleIds)
    {
        // An empty list matches no row, as in the source: "in (null)" is never true.
        var parentRoleIdList = new List<string?>(parentRoleIds);
        if (parentRoleIdList.Count == 0)
        {
            parentRoleIdList.Add(null);
        }

        return session.CreateQuery(
                "select distinct r from RoleEntity r inner join CompositeRoleEntity c with r.id = c.childRole.id where c.parentRole.id in (:parentRoleIds)")
            .SetParameterList("parentRoleIds", parentRoleIdList, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetChildRolesFromParentIds.hql | HqlQuery
```hql
select distinct r from RoleEntity r inner join CompositeRoleEntity c with r.id = c.childRole.id where c.parentRole.id in (:parentRoleIds)
```

FILE: UserConsentByUserAndClientQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndClientQuery
{
    public static IQuery UserConsentByUserAndClient(ISession session, string userId, string clientId)
    {
        return session.CreateQuery(
                "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId")
            .SetAnsiString("userId", userId)
            .SetAnsiString("clientId", clientId);
    }
}
```

FILE: UserConsentByUserAndClient.hql | HqlQuery
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId
```

FILE: UserConsentByUserAndExternalClientQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndExternalClientQuery
{
    public static IQuery UserConsentByUserAndExternalClient(ISession session, string userId, string clientStorageProvider, string externalClientId)
    {
        return session.CreateQuery(
                "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId")
            .SetAnsiString("userId", userId)
            .SetAnsiString("clientStorageProvider", clientStorageProvider)
            .SetAnsiString("externalClientId", externalClientId);
    }
}
```

FILE: UserConsentByUserAndExternalClient.hql | HqlQuery
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId
```

FILE: UserConsentsByUserQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentsByUserQuery
{
    public static IQuery UserConsentsByUser(ISession session, string userId)
    {
        return session.CreateQuery(
                "select consent from UserConsentEntity consent where consent.user.id = :userId")
            .SetAnsiString("userId", userId);
    }
}
```

FILE: UserConsentsByUser.hql | HqlQuery
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId
```

FILE: GetRealmUserByUsernameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByUsernameQuery
{
    public static IQuery GetRealmUserByUsername(ISession session, string username, string realmId)
    {
        return session.CreateQuery(
                "select u from UserEntity u where u.username = :username and u.realmId = :realmId")
            .SetString("username", username)
            .SetAnsiString("realmId", realmId);
    }
}
```

FILE: GetRealmUserByUsername.hql | HqlQuery
```hql
select u from UserEntity u where u.username = :username and u.realmId = :realmId
```

FILE: GetRealmUserByEmailQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByEmailQuery
{
    public static IQuery GetRealmUserByEmail(ISession session, string email, string realmId)
    {
        return session.CreateQuery(
                "select u from UserEntity u where u.email = :email and u.realmId = :realmId")
            .SetAnsiString("email", email)
            .SetAnsiString("realmId", realmId);
    }
}
```

FILE: GetRealmUserByEmail.hql | HqlQuery
```hql
select u from UserEntity u where u.email = :email and u.realmId = :realmId
```

FILE: GetRealmUserByLastNameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByLastNameQuery
{
    public static IQuery GetRealmUserByLastName(ISession session, string lastName, string realmId)
    {
        return session.CreateQuery(
                "select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId")
            .SetString("lastName", lastName)
            .SetAnsiString("realmId", realmId);
    }
}
```

FILE: GetRealmUserByLastName.hql | HqlQuery
```hql
select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId
```

FILE: GetRealmUserByFirstLastNameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByFirstLastNameQuery
{
    public static IQuery GetRealmUserByFirstLastName(ISession session, string first, string last, string realmId)
    {
        return session.CreateQuery(
                "select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId")
            .SetString("first", first)
            .SetString("last", last)
            .SetAnsiString("realmId", realmId);
    }
}
```

FILE: GetRealmUserByFirstLastName.hql | HqlQuery
```hql
select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
```

FILE: GetRealmUserByServiceAccountQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByServiceAccountQuery
{
    public static IQuery GetRealmUserByServiceAccount(ISession session, string clientInternalId, string realmId)
    {
        return session.CreateQuery(
                "select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId")
            .SetAnsiString("clientInternalId", clientInternalId)
            .SetAnsiString("realmId", realmId);
    }
}
```

FILE: GetRealmUserByServiceAccount.hql | HqlQuery
```hql
select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
```

FILE: GetRealmUsersByAttributeNameAndValueQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndValueQuery
{
    public static IQuery GetRealmUsersByAttributeNameAndValue(ISession session, string realmId, string name, string value)
    {
        return session.CreateQuery(
                "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value")
            .SetAnsiString("realmId", realmId)
            .SetAnsiString("name", name)
            .SetString("value", value);
    }
}
```

FILE: GetRealmUsersByAttributeNameAndValue.hql | HqlQuery
```hql
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value
```

FILE: GetRealmUsersByAttributeNameAndLongValueQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQuery GetRealmUsersByAttributeNameAndLongValue(ISession session, string realmId, string name, byte[] longValueHash)
    {
        return session.CreateQuery(
                "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash")
            .SetAnsiString("realmId", realmId)
            .SetAnsiString("name", name)
            .SetBinary("longValueHash", longValueHash);
    }
}
```

FILE: GetRealmUsersByAttributeNameAndLongValue.hql | HqlQuery
```hql
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
```

FILE: UserMemberOfQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserMemberOfQuery
{
    public static IQuery UserMemberOf(ISession session, string userId, string groupId)
    {
        return session.CreateQuery(
                "select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId")
            .SetAnsiString("userId", userId)
            .SetAnsiString("groupId", groupId);
    }
}
```

FILE: UserMemberOf.hql | HqlQuery
```hql
select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId
```

FILE: UserGroupMembershipQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipQuery
{
    public static IQuery UserGroupMembership(ISession session, string userId)
    {
        return session.CreateQuery(
                "select m from UserGroupMembershipEntity m where m.user.id = :userId")
            .SetAnsiString("userId", userId);
    }
}
```

FILE: UserGroupMembership.hql | HqlQuery
```hql
select m from UserGroupMembershipEntity m where m.user.id = :userId
```

FILE: UserCountInGroupsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserCountInGroupsQuery
{
    public static IQuery UserCountInGroups(ISession session, string realmId, IEnumerable<string> groupIds)
    {
        // An empty list matches no row, as in the source: "in (null)" is never true.
        var groupIdList = new List<string?>(groupIds);
        if (groupIdList.Count == 0)
        {
            groupIdList.Add(null);
        }

        return session.CreateQuery(
                "select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in (:groupIds)")
            .SetAnsiString("realmId", realmId)
            .SetParameterList("groupIds", groupIdList, NHibernateUtil.AnsiString);
    }
}
```

FILE: UserCountInGroups.hql | HqlQuery
```hql
select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in (:groupIds)
```

FILE: UserHasRoleQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRoleQuery
{
    public static IQuery UserHasRole(ISession session, string userId, string roleId)
    {
        return session.CreateQuery(
                "select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId")
            .SetAnsiString("userId", userId)
            .SetAnsiString("roleId", roleId);
    }
}
```

FILE: UserHasRole.hql | HqlQuery
```hql
select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId
```

FILE: UserRoleMappingsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingsQuery
{
    public static IQuery UserRoleMappings(ISession session, string userId)
    {
        return session.CreateQuery(
                "select m from UserRoleMappingEntity m where m.user.id = :userId")
            .SetAnsiString("userId", userId);
    }
}
```

FILE: UserRoleMappings.hql | HqlQuery
```hql
select m from UserRoleMappingEntity m where m.user.id = :userId
```

FILE: UserRoleMappingIdsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingIdsQuery
{
    public static IQuery UserRoleMappingIds(ISession session, string userId)
    {
        return session.CreateQuery(
                "select m.roleId from UserRoleMappingEntity m where m.user.id = :userId")
            .SetAnsiString("userId", userId);
    }
}
```

FILE: UserRoleMappingIds.hql | HqlQuery
```hql
select m.roleId from UserRoleMappingEntity m where m.user.id = :userId
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (Claude Code / Claude Agent SDK) supplied a system prompt with environment details: working directory, platform, shell, OS version, model name, current date, notes on handling downloaded files, and a note on time estimates. None of it was used for the translation.",
    "The interface supplied the user's e-mail address as context. It was not used."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation was written from knowledge of NHibernate only.",
    "The Java package org.keycloak.models.jpa.entities is kept as the C# namespace, and the properties keep the camelCase names of the Java fields. Query methods and classes are written in PascalCase, as in the worked example (getClientById becomes GetClientById in class GetClientByIdQuery); parameter names are unchanged.",
    "The source queries refer to USER_ID and GROUP_ID, which are column names and not attributes of the entities. They are read as the foreign key columns of the associations user and group and written as user.id and group.id, which should resolve to the foreign key column without a join.",
    "The IdClass key classes are not translated as separate classes: the composite identifiers are embedded in the entities (composite-id without a class), which therefore override Equals and GetHashCode over the key values.",
    "The exists subqueries select a scalar (u.id, link.identityProvider) in place of the entity, because an entity with a composite key does not render safely in an NHibernate subquery. In credentialByUser the comparison cred.user = u is written as cred.user.id = u.id. The rows are the same.",
    "The entity joins with 'on' in getChildRoles and getChildRolesFromParentIds are written with 'with', the HQL form NHibernate uses.",
    "List parameters are typed IEnumerable<string> and bound with SetParameterList. An empty list is replaced by a list holding one null, so that the predicate matches no row; the source is assumed to return no row (or a count of 0) for an empty list.",
    "Parameters compared with varchar columns are bound as AnsiString, those compared with nvarchar columns as String. Characters outside the code page of the varchar columns are assumed not to occur in the varchar parameters.",
    "Nullable INT columns that the source maps to a primitive int (CLIENT.NOT_BEFORE, CLIENT.NODE_REREG_TIMEOUT, CREDENTIAL.PRIORITY) are mapped to int?, so that a NULL is read as null. CREDENTIAL.VERSION stays int, as in the source, because NHibernate increments it as the version.",
    "The binary properties carry no type attribute; NHibernate infers its binary type from byte[]. The varchar(MAX) columns are mapped as AnsiString with the maximum length and the nvarchar(MAX) columns as StringClob.",
    "CascadeType.REMOVE is mapped to cascade 'delete' and orphanRemoval = true to 'delete-orphan'. Collections without an order column are mapped as bags, sets of strings as sets; BatchSize(20) becomes batch-size=\"20\".",
    "Accessors of the source with logic are kept as additional unmapped virtual methods (setRealmId, setClientId, setEmail, getValue, setValue, getParameter, setParameter), while the mapped properties give the raw column values.",
    "The PrePersist and PreUpdate callbacks of ClientEntity are kept as methods, but nothing calls them automatically: that would need an event listener or interceptor in the session factory, which the caller configures. The queries are not affected.",
    "JpaHashUtils, KeycloakModelUtils.generateId, Time and MembershipType are not part of the input. The hashes are assumed to be SHA-512 over the UTF-8 bytes of the value (matching binary(64)), the generated id a random UUID string and the time the current Unix time in milliseconds; membershipType is exposed as the stored string.",
    "Unique constraints declared in the source annotations are not repeated in the mapping, since the tables exist and no schema is generated."
  ]
}
```