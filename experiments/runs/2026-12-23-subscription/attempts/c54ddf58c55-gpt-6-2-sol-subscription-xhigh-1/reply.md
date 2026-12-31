FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
// Copyright 2017 Red Hat, Inc. and/or its affiliates and other contributors.
// Translated from the Apache License 2.0 source by Marek Posolda.
namespace org.keycloak.models.jpa.entities;

public class ClientAttributeEntity
{
    public virtual ClientEntity client { get; set; } = null!;
    public virtual string name { get; set; } = null!;
    public virtual string? value { get; set; }

    public override bool Equals(object? obj) =>
        obj is ClientAttributeEntity other && client?.id == other.client?.id && name == other.name;

    public override int GetHashCode() => HashCode.Combine(client?.id, name);
}
```
FILE: ClientEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
// Translated from the modified Apache License 2.0 source by Bill Burke.
namespace org.keycloak.models.jpa.entities;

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

    public virtual void updateTimestampsOnCreate()
    {
        createdTimestamp ??= DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        lastModifiedTimestamp ??= createdTimestamp;
    }

    public virtual void updateLastModifiedTimestamp() =>
        lastModifiedTimestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || obj is ClientEntity other && id != null && id == other.id;

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```
FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
// Copyright 2017 Red Hat, Inc. and/or its affiliates and other contributors.
// Translated from the Apache License 2.0 source by Marek Posolda.
namespace org.keycloak.models.jpa.entities;

public class ClientScopeAttributeEntity
{
    public virtual ClientScopeEntity clientScope { get; set; } = null!;
    public virtual string name { get; set; } = null!;
    public virtual string? value { get; set; }

    public override bool Equals(object? obj) =>
        obj is ClientScopeAttributeEntity other &&
        clientScope?.id == other.clientScope?.id && name == other.name;

    public override int GetHashCode() => HashCode.Combine(clientScope?.id, name);
}
```
FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
// Copyright 2017 Red Hat, Inc. and/or its affiliates and other contributors.
// Translated from the modified Apache License 2.0 source by Marek Posolda.
namespace org.keycloak.models.jpa.entities;

public class ClientScopeClientMappingEntity
{
    public virtual string clientScopeId { get; set; } = null!;
    public virtual string clientId { get; set; } = null!;
    public virtual bool defaultScope { get; set; }

    public override bool Equals(object? obj) =>
        obj is ClientScopeClientMappingEntity other &&
        clientScopeId == other.clientScopeId && clientId == other.clientId;

    public override int GetHashCode() => HashCode.Combine(clientScopeId, clientId);
}
```
FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
// Translated from the Apache License 2.0 source by Bill Burke.
namespace org.keycloak.models.jpa.entities;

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

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || obj is ClientScopeEntity other && id != null && id == other.id;

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```
FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
// Translated from the modified Apache License 2.0 source by Bill Burke.
namespace org.keycloak.models.jpa.entities;

public class ClientScopeRoleMappingEntity
{
    public virtual ClientScopeEntity clientScope { get; set; } = null!;
    public virtual RoleEntity role { get; set; } = null!;

    public override bool Equals(object? obj) =>
        obj is ClientScopeRoleMappingEntity other &&
        clientScope?.id == other.clientScope?.id && role?.id == other.role?.id;

    public override int GetHashCode() => HashCode.Combine(clientScope?.id, role?.id);
}
```
FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
// Copyright 2026 Red Hat, Inc. and/or its affiliates and other contributors.
// Translated from the modified Apache License 2.0 source.
namespace org.keycloak.models.jpa.entities;

public class CompositeRoleEntity
{
    public virtual RoleEntity parentRole { get; set; } = null!;
    public virtual RoleEntity childRole { get; set; } = null!;

    public CompositeRoleEntity() { }

    public CompositeRoleEntity(RoleEntity parentRole, RoleEntity childRole)
    {
        this.parentRole = parentRole;
        this.childRole = childRole;
    }

    public override bool Equals(object? obj) =>
        obj is CompositeRoleEntity other &&
        parentRole?.id == other.parentRole?.id && childRole?.id == other.childRole?.id;

    public override int GetHashCode() => HashCode.Combine(childRole?.id, parentRole?.id);
}
```
FILE: CredentialEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
// Translated from the modified Apache License 2.0 source by Bill Burke.
namespace org.keycloak.models.jpa.entities;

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
    public virtual int? version { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || obj is CredentialEntity other && id != null && id == other.id;

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```
FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
// Translated from the modified Apache License 2.0 source by Bill Burke.
namespace org.keycloak.models.jpa.entities;

public class FederatedIdentityEntity
{
    public virtual UserEntity user { get; set; } = null!;
    public virtual string? realmId { get; set; }
    public virtual string identityProvider { get; set; } = null!;
    public virtual string? userId { get; set; }
    public virtual string? userName { get; set; }
    public virtual string? token { get; set; }

    public override bool Equals(object? obj) =>
        obj is FederatedIdentityEntity other &&
        user?.id == other.user?.id && identityProvider == other.identityProvider;

    public override int GetHashCode() => HashCode.Combine(user?.id, identityProvider);
}
```
FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
// Translated from the modified Apache License 2.0 source by Bill Burke.
namespace org.keycloak.models.jpa.entities;

public class GroupAttributeEntity
{
    public virtual string id { get; set; } = null!;
    public virtual GroupEntity group { get; set; } = null!;
    public virtual string name { get; set; } = null!;
    public virtual string? value { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || obj is GroupAttributeEntity other && id != null && id == other.id;

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```
FILE: GroupEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
// Translated from the modified Apache License 2.0 source by Bill Burke.
namespace org.keycloak.models.jpa.entities;

public class GroupEntity
{
    public static string TOP_PARENT_ID = " ";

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

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || obj is GroupEntity other && id != null && id == other.id;

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```
FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
// Translated from the modified Apache License 2.0 source by Bill Burke.
namespace org.keycloak.models.jpa.entities;

public class GroupRoleMappingEntity
{
    public virtual GroupEntity group { get; set; } = null!;
    public virtual string roleId { get; set; } = null!;

    public override bool Equals(object? obj) =>
        obj is GroupRoleMappingEntity other && group?.id == other.group?.id && roleId == other.roleId;

    public override int GetHashCode() => HashCode.Combine(group?.id, roleId);
}
```
FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
// Translated from the modified Apache License 2.0 source by Bill Burke.
namespace org.keycloak.models.jpa.entities;

public class ProtocolMapperEntity
{
    public virtual string id { get; set; } = null!;
    public virtual string name { get; set; } = null!;
    public virtual string protocol { get; set; } = null!;
    public virtual string protocolMapper { get; set; } = null!;
    public virtual ClientEntity? client { get; set; }
    public virtual ClientScopeEntity? clientScope { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || obj is ProtocolMapperEntity other && id != null && id == other.id;

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```
FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
// Copyright 2018 Red Hat, Inc. and/or its affiliates and other contributors.
// Translated from the modified Apache License 2.0 source by Leon Graser.
namespace org.keycloak.models.jpa.entities;

public class RoleAttributeEntity
{
    public virtual string id { get; set; } = null!;
    public virtual RoleEntity role { get; set; } = null!;
    public virtual string name { get; set; } = null!;
    public virtual string? value { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || obj is RoleAttributeEntity other && id != null && id == other.id;

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```
FILE: RoleEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
// Translated from the Apache License 2.0 source by Bill Burke.
namespace org.keycloak.models.jpa.entities;

public class RoleEntity
{
    private string? _realmId;
    private string? _clientId;

    public virtual string id { get; set; } = null!;
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string? realmId
    {
        get => _realmId;
        set => _realmId = clientRealmConstraint = value;
    }
    public virtual bool clientRole { get; set; }
    public virtual string? clientId
    {
        get => _clientId;
        set => _clientId = clientRealmConstraint = value;
    }
    public virtual string? clientRealmConstraint { get; set; }
    public virtual IList<RoleAttributeEntity> attributes { get; set; } = new List<RoleAttributeEntity>();

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || obj is RoleEntity other && id != null && id == other.id;

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```
FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
// Translated from the modified Apache License 2.0 source by Bill Burke.
namespace org.keycloak.models.jpa.entities;

public class UserAttributeEntity
{
    private string? _value;

    public virtual string id { get; set; } = null!;
    public virtual UserEntity user { get; set; } = null!;
    public virtual string name { get; set; } = null!;
    public virtual byte[]? longValueHash { get; set; }
    public virtual byte[]? longValueHashLowerCase { get; set; }
    public virtual string? longValue { get; set; }

    public virtual string? value
    {
        get
        {
            if (_value != null && longValue != null)
                throw new InvalidOperationException(
                    $"User {user.id} has both value and longValue for attribute {name}.");
            return _value ?? longValue;
        }
        set
        {
            if (value is { Length: > 255 })
                throw new NotSupportedException("Long attribute writes require the source JpaHashUtils implementation.");

            _value = value;
            longValue = null;
            longValueHash = null;
            longValueHashLowerCase = null;
        }
    }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || obj is UserAttributeEntity other && id != null && id == other.id;

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```
FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
// Copyright 2017 Red Hat, Inc. and/or its affiliates and other contributors.
// Translated from the modified Apache License 2.0 source by Marek Posolda.
namespace org.keycloak.models.jpa.entities;

public class UserConsentClientScopeEntity
{
    public static string NOT_AVAILABLE_PARAM = "#N A#";
    private string _parameter = NOT_AVAILABLE_PARAM;

    public virtual UserConsentEntity userConsent { get; set; } = null!;
    public virtual string scopeId { get; set; } = null!;
    public virtual string? parameter
    {
        get => _parameter == NOT_AVAILABLE_PARAM ? null : _parameter;
        set => _parameter = value ?? NOT_AVAILABLE_PARAM;
    }

    public override bool Equals(object? obj) =>
        obj is UserConsentClientScopeEntity other &&
        userConsent?.id == other.userConsent?.id && scopeId == other.scopeId &&
        _parameter == other._parameter;

    public override int GetHashCode() => HashCode.Combine(userConsent?.id, scopeId, _parameter);
}
```
FILE: UserConsentEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
// Translated from the modified Apache License 2.0 source by Marek Posolda.
namespace org.keycloak.models.jpa.entities;

public class UserConsentEntity
{
    public virtual string id { get; set; } = null!;
    public virtual UserEntity user { get; set; } = null!;
    public virtual string? clientId { get; set; }
    public virtual string? clientStorageProvider { get; set; }
    public virtual string? externalClientId { get; set; }
    public virtual ICollection<UserConsentClientScopeEntity> grantedClientScopes { get; set; }
        = new List<UserConsentClientScopeEntity>();
    public virtual long? createdDate { get; set; }
    public virtual long? lastUpdatedDate { get; set; }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || obj is UserConsentEntity other && id != null && id == other.id;

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```
FILE: UserEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
// Translated from the modified Apache License 2.0 source by Bill Burke.
namespace org.keycloak.models.jpa.entities;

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

    public virtual void setEmail(string? email, bool allowDuplicate)
    {
        this.email = email;
        emailConstraint = email == null || allowDuplicate ? Guid.NewGuid().ToString() : email;
    }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj) || obj is UserEntity other && id != null && id == other.id;

    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
```
FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
// Translated from the modified Apache License 2.0 source by Bill Burke.
namespace org.keycloak.models.jpa.entities;

public class UserGroupMembershipEntity
{
    public virtual UserEntity user { get; set; } = null!;
    public virtual string groupId { get; set; } = null!;
    public virtual string membershipType { get; set; } = null!;

    public override bool Equals(object? obj) =>
        obj is UserGroupMembershipEntity other && user?.id == other.user?.id && groupId == other.groupId;

    public override int GetHashCode() => HashCode.Combine(user?.id, groupId);
}
```
FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
// Translated from the modified Apache License 2.0 source by Bill Burke.
namespace org.keycloak.models.jpa.entities;

public class UserRequiredActionEntity
{
    public virtual UserEntity user { get; set; } = null!;
    public virtual string action { get; set; } = null!;

    public override bool Equals(object? obj) =>
        obj is UserRequiredActionEntity other && user?.id == other.user?.id && action == other.action;

    public override int GetHashCode() => HashCode.Combine(user?.id, action);
}
```
FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
// Copyright 2016 Red Hat, Inc. and/or its affiliates and other contributors.
// Translated from the modified Apache License 2.0 source by Bill Burke.
namespace org.keycloak.models.jpa.entities;

public class UserRoleMappingEntity
{
    public virtual UserEntity user { get; set; } = null!;
    public virtual string roleId { get; set; } = null!;

    public override bool Equals(object? obj) =>
        obj is UserRoleMappingEntity other && user?.id == other.user?.id && roleId == other.roleId;

    public override int GetHashCode() => HashCode.Combine(user?.id, roleId);
}
```
FILE: Entities.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
  <class name="ClientEntity" table="`CLIENT`" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned"/>
    </id>
    <property name="name" column="`NAME`" type="String" length="255"/>
    <property name="description" column="`DESCRIPTION`" type="String" length="255"/>
    <property name="clientId" column="CLIENT_ID" type="AnsiString" length="255"/>
    <property name="enabled" column="ENABLED" type="Boolean" not-null="true"/>
    <property name="alwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE" type="Boolean" not-null="true"/>
    <property name="secret" column="SECRET" type="AnsiString" length="255"/>
    <property name="registrationToken" column="REGISTRATION_TOKEN" type="AnsiString" length="255"/>
    <property name="clientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE" type="AnsiString" length="255"/>
    <property name="notBefore" column="NOT_BEFORE" type="Int32"/>
    <property name="publicClient" column="PUBLIC_CLIENT" type="Boolean" not-null="true"/>
    <property name="protocol" column="PROTOCOL" type="AnsiString" length="255"/>
    <property name="frontchannelLogout" column="FRONTCHANNEL_LOGOUT" type="Boolean" not-null="true"/>
    <property name="fullScopeAllowed" column="FULL_SCOPE_ALLOWED" type="Boolean" not-null="true"/>
    <property name="realmId" column="REALM_ID" type="AnsiString" length="36"/>
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64"/>
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64"/>
    <property name="surrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED" type="Boolean" not-null="true"/>
    <property name="rootUrl" column="ROOT_URL" type="AnsiString" length="255"/>
    <property name="baseUrl" column="BASE_URL" type="AnsiString" length="255"/>
    <property name="managementUrl" column="MANAGEMENT_URL" type="AnsiString" length="255"/>
    <property name="bearerOnly" column="BEARER_ONLY" type="Boolean" not-null="true"/>
    <property name="consentRequired" column="CONSENT_REQUIRED" type="Boolean" not-null="true"/>
    <property name="standardFlowEnabled" column="STANDARD_FLOW_ENABLED" type="Boolean" not-null="true"/>
    <property name="implicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED" type="Boolean" not-null="true"/>
    <property name="directAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED" type="Boolean" not-null="true"/>
    <property name="serviceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED" type="Boolean" not-null="true"/>
    <property name="nodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT" type="Int32"/>
    <set name="webOrigins" table="WEB_ORIGINS" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID"/>
      <element column="`VALUE`" type="AnsiString" length="255" not-null="true"/>
    </set>
    <set name="redirectUris" table="REDIRECT_URIS" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID"/>
      <element column="`VALUE`" type="AnsiString" length="255" not-null="true"/>
    </set>
    <set name="scopeMappingIds" table="SCOPE_MAPPING" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID"/>
      <element column="ROLE_ID" type="AnsiString" length="36" not-null="true"/>
    </set>
    <bag name="attributes" inverse="true" lazy="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID"/>
      <one-to-many class="ClientAttributeEntity"/>
    </bag>
    <bag name="protocolMappers" inverse="true" lazy="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID"/>
      <one-to-many class="ProtocolMapperEntity"/>
    </bag>
  </class>

  <class name="ClientAttributeEntity" table="CLIENT_ATTRIBUTES" schema="{{schema}}" lazy="false">
    <composite-id>
      <key-many-to-one name="client" class="ClientEntity" column="CLIENT_ID" lazy="proxy"/>
      <key-property name="name" column="`NAME`" type="AnsiString" length="255"/>
    </composite-id>
    <property name="value" column="`VALUE`" type="String" length="1073741823"/>
  </class>

  <class name="ClientScopeEntity" table="CLIENT_SCOPE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned"/>
    </id>
    <property name="name" column="`NAME`" type="AnsiString" length="255"/>
    <property name="description" column="`DESCRIPTION`" type="String" length="255"/>
    <property name="realmId" column="REALM_ID" type="AnsiString" length="36"/>
    <property name="protocol" column="PROTOCOL" type="AnsiString" length="255"/>
    <bag name="protocolMappers" inverse="true" lazy="true" cascade="delete,delete-orphan">
      <key column="CLIENT_SCOPE_ID"/>
      <one-to-many class="ProtocolMapperEntity"/>
    </bag>
    <bag name="attributes" inverse="true" lazy="true" cascade="delete,delete-orphan">
      <key column="SCOPE_ID"/>
      <one-to-many class="ClientScopeAttributeEntity"/>
    </bag>
    <set name="scopeMappingIds" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}" lazy="true">
      <key column="SCOPE_ID"/>
      <element column="ROLE_ID" type="AnsiString" length="36" not-null="true"/>
    </set>
  </class>

  <class name="ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}" lazy="false">
    <composite-id>
      <key-many-to-one name="clientScope" class="ClientScopeEntity" column="SCOPE_ID" lazy="proxy"/>
      <key-property name="name" column="`NAME`" type="AnsiString" length="255"/>
    </composite-id>
    <property name="value" column="`VALUE`" type="AnsiString" length="2048"/>
  </class>

  <class name="ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT" schema="{{schema}}" lazy="false">
    <composite-id>
      <key-property name="clientScopeId" column="SCOPE_ID" type="AnsiString" length="255"/>
      <key-property name="clientId" column="CLIENT_ID" type="AnsiString" length="255"/>
    </composite-id>
    <property name="defaultScope" column="DEFAULT_SCOPE" type="Boolean" not-null="true"/>
  </class>

  <class name="ClientScopeRoleMappingEntity" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}" lazy="false">
    <composite-id>
      <key-many-to-one name="clientScope" class="ClientScopeEntity" column="SCOPE_ID" lazy="proxy"/>
      <key-many-to-one name="role" class="RoleEntity" column="ROLE_ID" lazy="proxy"/>
    </composite-id>
  </class>

  <class name="ProtocolMapperEntity" table="PROTOCOL_MAPPER" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned"/>
    </id>
    <property name="name" column="`NAME`" type="AnsiString" length="255" not-null="true"/>
    <property name="protocol" column="PROTOCOL" type="AnsiString" length="255" not-null="true"/>
    <property name="protocolMapper" column="PROTOCOL_MAPPER_NAME" type="AnsiString" length="255" not-null="true"/>
    <many-to-one name="client" class="ClientEntity" column="CLIENT_ID" lazy="proxy"/>
    <many-to-one name="clientScope" class="ClientScopeEntity" column="CLIENT_SCOPE_ID" lazy="proxy"/>
  </class>

  <class name="RoleEntity" table="KEYCLOAK_ROLE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned"/>
    </id>
    <property name="name" column="`NAME`" type="String" length="255"/>
    <property name="description" column="`DESCRIPTION`" type="String" length="255"/>
    <property name="realmId" access="field.camelcase-underscore" column="REALM_ID" type="AnsiString" length="255"/>
    <property name="clientRole" column="CLIENT_ROLE" type="Boolean" not-null="true"/>
    <property name="clientId" access="field.camelcase-underscore" column="`CLIENT`" type="AnsiString" length="36"/>
    <property name="clientRealmConstraint" column="CLIENT_REALM_CONSTRAINT" type="AnsiString" length="255"/>
    <bag name="attributes" inverse="true" lazy="true" cascade="delete" fetch="select" batch-size="20">
      <key column="ROLE_ID"/>
      <one-to-many class="RoleAttributeEntity"/>
    </bag>
  </class>

  <class name="RoleAttributeEntity" table="ROLE_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned"/>
    </id>
    <many-to-one name="role" class="RoleEntity" column="ROLE_ID" not-null="true" lazy="proxy"/>
    <property name="name" column="`NAME`" type="AnsiString" length="255" not-null="true"/>
    <property name="value" column="`VALUE`" type="String" length="255"/>
  </class>

  <class name="CompositeRoleEntity" table="COMPOSITE_ROLE" schema="{{schema}}" lazy="false">
    <composite-id>
      <key-many-to-one name="parentRole" class="RoleEntity" column="`COMPOSITE`" lazy="proxy"/>
      <key-many-to-one name="childRole" class="RoleEntity" column="CHILD_ROLE" lazy="proxy"/>
    </composite-id>
  </class>

  <class name="GroupEntity" table="KEYCLOAK_GROUP" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned"/>
    </id>
    <property name="name" column="`NAME`" type="String" length="255"/>
    <property name="description" column="`DESCRIPTION`" type="String" length="255"/>
    <property name="parentId" column="PARENT_GROUP" type="AnsiString" length="36" not-null="true"/>
    <property name="realm" column="REALM_ID" type="AnsiString" length="36"/>
    <property name="type" column="`TYPE`" type="Int32" not-null="true"/>
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64"/>
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64"/>
    <property name="organizationId" column="ORG_ID" type="AnsiString" length="255"/>
    <bag name="attributes" inverse="true" lazy="true" cascade="delete,delete-orphan">
      <key column="GROUP_ID"/>
      <one-to-many class="GroupAttributeEntity"/>
    </bag>
  </class>

  <class name="GroupAttributeEntity" table="GROUP_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned"/>
    </id>
    <many-to-one name="group" class="GroupEntity" column="GROUP_ID" not-null="true" lazy="proxy"/>
    <property name="name" column="`NAME`" type="AnsiString" length="255" not-null="true"/>
    <property name="value" column="`VALUE`" type="String" length="255"/>
  </class>

  <class name="GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}" lazy="false">
    <composite-id>
      <key-many-to-one name="group" class="GroupEntity" column="GROUP_ID" lazy="proxy"/>
      <key-property name="roleId" column="ROLE_ID" type="AnsiString" length="36"/>
    </composite-id>
  </class>

  <class name="UserEntity" table="USER_ENTITY" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned"/>
    </id>
    <property name="username" column="USERNAME" type="String" length="255"/>
    <property name="firstName" column="FIRST_NAME" type="String" length="255"/>
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64"/>
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64"/>
    <property name="lastName" column="LAST_NAME" type="String" length="255"/>
    <property name="email" column="EMAIL" type="AnsiString" length="255"/>
    <property name="enabled" column="ENABLED" type="Boolean" not-null="true"/>
    <property name="emailVerified" column="EMAIL_VERIFIED" type="Boolean" not-null="true"/>
    <property name="emailConstraint" column="EMAIL_CONSTRAINT" type="AnsiString" length="255"/>
    <property name="realmId" column="REALM_ID" type="AnsiString" length="255"/>
    <property name="federationLink" column="FEDERATION_LINK" type="AnsiString" length="255"/>
    <property name="serviceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK" type="AnsiString" length="255"/>
    <property name="notBefore" column="NOT_BEFORE" type="Int32" not-null="true"/>
    <bag name="attributes" inverse="true" lazy="true" cascade="delete" fetch="select" batch-size="20">
      <key column="USER_ID"/>
      <one-to-many class="UserAttributeEntity"/>
    </bag>
    <bag name="requiredActions" inverse="true" lazy="true" cascade="delete,delete-orphan" fetch="select" batch-size="20">
      <key column="USER_ID"/>
      <one-to-many class="UserRequiredActionEntity"/>
    </bag>
    <bag name="credentials" inverse="true" lazy="true" cascade="delete,delete-orphan" fetch="select" batch-size="20">
      <key column="USER_ID"/>
      <one-to-many class="CredentialEntity"/>
    </bag>
    <bag name="federatedIdentities" inverse="true" lazy="true" cascade="delete,delete-orphan" fetch="select" batch-size="20">
      <key column="USER_ID"/>
      <one-to-many class="FederatedIdentityEntity"/>
    </bag>
  </class>

  <class name="UserAttributeEntity" table="USER_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned"/>
    </id>
    <many-to-one name="user" class="UserEntity" column="USER_ID" not-null="true" lazy="proxy"/>
    <property name="name" column="`NAME`" type="AnsiString" length="255" not-null="true"/>
    <property name="value" access="field.camelcase-underscore" column="`VALUE`" type="String" length="255"/>
    <property name="longValueHash" column="LONG_VALUE_HASH" type="Binary" length="64"/>
    <property name="longValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE" type="Binary" length="64"/>
    <property name="longValue" column="LONG_VALUE" type="String" length="1073741823"/>
  </class>

  <class name="CredentialEntity" table="CREDENTIAL" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned"/>
    </id>
    <version name="version" column="`VERSION`" type="Int32"/>
    <property name="type" column="`TYPE`" type="AnsiString" length="255"/>
    <property name="userLabel" column="USER_LABEL" type="AnsiString" length="255"/>
    <property name="createdDate" column="CREATED_DATE" type="Int64"/>
    <many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy"/>
    <property name="secretData" column="SECRET_DATA" type="AnsiString" length="2147483647"/>
    <property name="credentialData" column="CREDENTIAL_DATA" type="AnsiString" length="2147483647"/>
    <property name="priority" column="`PRIORITY`" type="Int32"/>
    <property name="salt" column="SALT" type="Binary" length="16"/>
  </class>

  <class name="FederatedIdentityEntity" table="FEDERATED_IDENTITY" schema="{{schema}}" lazy="false">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy"/>
      <key-property name="identityProvider" column="IDENTITY_PROVIDER" type="AnsiString" length="255"/>
    </composite-id>
    <property name="realmId" column="REALM_ID" type="AnsiString" length="36"/>
    <property name="userId" column="FEDERATED_USER_ID" type="AnsiString" length="255"/>
    <property name="userName" column="FEDERATED_USERNAME" type="AnsiString" length="255"/>
    <property name="token" column="`TOKEN`" type="AnsiString" length="2147483647"/>
  </class>

  <class name="UserConsentEntity" table="USER_CONSENT" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned"/>
    </id>
    <many-to-one name="user" class="UserEntity" column="USER_ID" not-null="true" lazy="proxy"/>
    <property name="clientId" column="CLIENT_ID" type="AnsiString" length="255"/>
    <property name="clientStorageProvider" column="CLIENT_STORAGE_PROVIDER" type="AnsiString" length="36"/>
    <property name="externalClientId" column="EXTERNAL_CLIENT_ID" type="AnsiString" length="255"/>
    <property name="createdDate" column="CREATED_DATE" type="Int64"/>
    <property name="lastUpdatedDate" column="LAST_UPDATED_DATE" type="Int64"/>
    <bag name="grantedClientScopes" inverse="true" lazy="true" cascade="delete,delete-orphan">
      <key column="USER_CONSENT_ID"/>
      <one-to-many class="UserConsentClientScopeEntity"/>
    </bag>
  </class>

  <class name="UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}" lazy="false">
    <composite-id>
      <key-many-to-one name="userConsent" class="UserConsentEntity" column="USER_CONSENT_ID" lazy="proxy"/>
      <key-property name="scopeId" column="SCOPE_ID" type="AnsiString" length="36"/>
      <key-property name="parameter" access="field.camelcase-underscore" column="`PARAMETER`" type="AnsiString" length="255"/>
    </composite-id>
  </class>

  <class name="UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}" lazy="false">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy"/>
      <key-property name="groupId" column="GROUP_ID" type="AnsiString" length="36"/>
    </composite-id>
    <property name="membershipType" column="MEMBERSHIP_TYPE" type="AnsiString" length="255" not-null="true"/>
  </class>

  <class name="UserRequiredActionEntity" table="USER_REQUIRED_ACTION" schema="{{schema}}" lazy="false">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy"/>
      <key-property name="action" column="REQUIRED_ACTION" type="AnsiString" length="255"/>
    </composite-id>
  </class>

  <class name="UserRoleMappingEntity" table="USER_ROLE_MAPPING" schema="{{schema}}" lazy="false">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy"/>
      <key-property name="roleId" column="ROLE_ID" type="AnsiString" length="255"/>
    </composite-id>
  </class>
</hibernate-mapping>
```
FILE: getClientById.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientByIdQuery
{
    public static IQuery getClientById(ISession session, string id, string realm) =>
        session.CreateQuery("select c from ClientEntity c where c.id = :id and c.realmId = :realm")
            .SetParameter("id", id, NHibernateUtil.AnsiString)
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
}
```
FILE: getClientById.hql | HqlQuery
```hql
select c from ClientEntity c where c.id = :id and c.realmId = :realm
```
FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetAlwaysDisplayInConsoleClientsQuery
{
    public static IQuery getAlwaysDisplayInConsoleClients(ISession session, string realm) =>
        session.CreateQuery("select c.id from ClientEntity c where c.alwaysDisplayInConsole = true and c.realmId = :realm order by c.clientId")
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
}
```
FILE: getAlwaysDisplayInConsoleClients.hql | HqlQuery
```hql
select c.id from ClientEntity c where c.alwaysDisplayInConsole = true and c.realmId = :realm order by c.clientId
```
FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindClientIdByClientIdQuery
{
    public static IQuery findClientIdByClientId(ISession session, string clientId, string realm) =>
        session.CreateQuery("select c.id from ClientEntity c where c.clientId = :clientId and c.realmId = :realm")
            .SetParameter("clientId", clientId, NHibernateUtil.AnsiString)
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
}
```
FILE: findClientIdByClientId.hql | HqlQuery
```hql
select c.id from ClientEntity c where c.clientId = :clientId and c.realmId = :realm
```
FILE: findClientByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindClientByClientIdQuery
{
    public static IQuery findClientByClientId(ISession session, string clientId, string realm) =>
        session.CreateQuery("select c from ClientEntity c where c.clientId = :clientId and c.realmId = :realm")
            .SetParameter("clientId", clientId, NHibernateUtil.AnsiString)
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
}
```
FILE: findClientByClientId.hql | HqlQuery
```hql
select c from ClientEntity c where c.clientId = :clientId and c.realmId = :realm
```
FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeClientMappingIdsByClientQuery
{
    public static IQuery clientScopeClientMappingIdsByClient(ISession session, string clientId, bool defaultScope) =>
        session.CreateQuery("select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope")
            .SetParameter("clientId", clientId, NHibernateUtil.AnsiString)
            .SetParameter("defaultScope", defaultScope, NHibernateUtil.Boolean);
}
```
FILE: clientScopeClientMappingIdsByClient.hql | HqlQuery
```hql
select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope
```
FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopeIdsQuery
{
    public static IQuery getClientScopeIds(ISession session, string realm) =>
        session.CreateQuery("select s.id from ClientScopeEntity s where s.realmId = :realm")
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
}
```
FILE: getClientScopeIds.hql | HqlQuery
```hql
select s.id from ClientScopeEntity s where s.realmId = :realm
```
FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopesByProtocolQuery
{
    public static IQuery getClientScopesByProtocol(ISession session, string realm, string protocol) =>
        session.CreateQuery("select s from ClientScopeEntity s where s.realmId = :realm and s.protocol = :protocol")
            .SetParameter("realm", realm, NHibernateUtil.AnsiString)
            .SetParameter("protocol", protocol, NHibernateUtil.AnsiString);
}
```
FILE: getClientScopesByProtocol.hql | HqlQuery
```hql
select s from ClientScopeEntity s where s.realmId = :realm and s.protocol = :protocol
```
FILE: credentialByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class CredentialByUserQuery
{
    public static IQuery credentialByUser(ISession session, string userId) =>
        session.CreateQuery("select cred from CredentialEntity cred where exists (select u.id from UserEntity u where cred.user.id = u.id and u.id = :userId) order by cred.priority")
            .SetParameter("userId", userId, NHibernateUtil.AnsiString);
}
```
FILE: credentialByUser.hql | HqlQuery
```hql
select cred from CredentialEntity cred where exists (select u.id from UserEntity u where cred.user.id = u.id and u.id = :userId) order by cred.priority
```
FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserQuery
{
    public static IQuery findFederatedIdentityByUser(ISession session, string userId) =>
        session.CreateQuery("select f from FederatedIdentityEntity f where f.user.id = :userId")
            .SetParameter("userId", userId, NHibernateUtil.AnsiString);
}
```
FILE: findFederatedIdentityByUser.hql | HqlQuery
```hql
select f from FederatedIdentityEntity f where f.user.id = :userId
```
FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserAndProviderQuery
{
    public static IQuery findFederatedIdentityByUserAndProvider(ISession session, string userId, string identityProvider) =>
        session.CreateQuery("select f from FederatedIdentityEntity f where f.user.id = :userId and f.identityProvider = :identityProvider")
            .SetParameter("userId", userId, NHibernateUtil.AnsiString)
            .SetParameter("identityProvider", identityProvider, NHibernateUtil.AnsiString);
}
```
FILE: findFederatedIdentityByUserAndProvider.hql | HqlQuery
```hql
select f from FederatedIdentityEntity f where f.user.id = :userId and f.identityProvider = :identityProvider
```
FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindUserByFederatedIdentityAndRealmQuery
{
    public static IQuery findUserByFederatedIdentityAndRealm(ISession session, string realmId, string identityProvider, string userId) =>
        session.CreateQuery("select u from UserEntity u where exists (select f.identityProvider from FederatedIdentityEntity f where f.user.id = u.id and f.realmId = :realmId and f.identityProvider = :identityProvider and f.userId = :userId)")
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString)
            .SetParameter("identityProvider", identityProvider, NHibernateUtil.AnsiString)
            .SetParameter("userId", userId, NHibernateUtil.AnsiString);
}
```
FILE: findUserByFederatedIdentityAndRealm.hql | HqlQuery
```hql
select u from UserEntity u where exists (select f.identityProvider from FederatedIdentityEntity f where f.user.id = u.id and f.realmId = :realmId and f.identityProvider = :identityProvider and f.userId = :userId)
```
FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupAttributesByNameAndValueQuery
{
    public static IQuery getGroupAttributesByNameAndValue(ISession session, string name, string value) =>
        session.CreateQuery("select a from GroupAttributeEntity a where a.name = :name and a.value = :value")
            .SetParameter("name", name, NHibernateUtil.AnsiString)
            .SetParameter("value", value, NHibernateUtil.String);
}
```
FILE: getGroupAttributesByNameAndValue.hql | HqlQuery
```hql
select a from GroupAttributeEntity a where a.name = :name and a.value = :value
```
FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupIdsByParentQuery
{
    public static IQuery getGroupIdsByParent(ISession session, string realm, string parent) =>
        session.CreateQuery("select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId = :parent order by g.name asc")
            .SetParameter("realm", realm, NHibernateUtil.AnsiString)
            .SetParameter("parent", parent, NHibernateUtil.AnsiString);
}
```
FILE: getGroupIdsByParent.hql | HqlQuery
```hql
select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId = :parent order by g.name asc
```
FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetChildGroupIdsByParentIdsQuery
{
    public static IQuery getChildGroupIdsByParentIds(ISession session, string realm, IEnumerable<string> parentIds) =>
        session.CreateQuery("select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)")
            .SetParameter("realm", realm, NHibernateUtil.AnsiString)
            .SetParameterList("parentIds", parentIds.DefaultIfEmpty(null!).ToArray(), NHibernateUtil.AnsiString);
}
```
FILE: getChildGroupIdsByParentIds.hql | HqlQuery
```hql
select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)
```
FILE: groupHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GroupHasRoleQuery
{
    public static IQuery groupHasRole(ISession session, string groupId, string roleId) =>
        session.CreateQuery("select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId")
            .SetParameter("groupId", groupId, NHibernateUtil.AnsiString)
            .SetParameter("roleId", roleId, NHibernateUtil.AnsiString);
}
```
FILE: groupHasRole.hql | HqlQuery
```hql
select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId
```
FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingsQuery
{
    public static IQuery groupRoleMappings(ISession session, string groupId) =>
        session.CreateQuery("select m from GroupRoleMappingEntity m where m.group.id = :groupId")
            .SetParameter("groupId", groupId, NHibernateUtil.AnsiString);
}
```
FILE: groupRoleMappings.hql | HqlQuery
```hql
select m from GroupRoleMappingEntity m where m.group.id = :groupId
```
FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingIdsQuery
{
    public static IQuery groupRoleMappingIds(ISession session, string groupId) =>
        session.CreateQuery("select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId")
            .SetParameter("groupId", groupId, NHibernateUtil.AnsiString);
}
```
FILE: groupRoleMappingIds.hql | HqlQuery
```hql
select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId
```
FILE: getClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRolesQuery
{
    public static IQuery getClientRoles(ISession session, string client) =>
        session.CreateQuery("select r from RoleEntity r where r.clientId = :client order by r.name")
            .SetParameter("client", client, NHibernateUtil.AnsiString);
}
```
FILE: getClientRoles.hql | HqlQuery
```hql
select r from RoleEntity r where r.clientId = :client order by r.name
```
FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdsQuery
{
    public static IQuery getClientRoleIds(ISession session, string client) =>
        session.CreateQuery("select r.id from RoleEntity r where r.clientId = :client")
            .SetParameter("client", client, NHibernateUtil.AnsiString);
}
```
FILE: getClientRoleIds.hql | HqlQuery
```hql
select r.id from RoleEntity r where r.clientId = :client
```
FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleByNameQuery
{
    public static IQuery getClientRoleByName(ISession session, string name, string client) =>
        session.CreateQuery("select r from RoleEntity r where r.name = :name and r.clientId = :client")
            .SetParameter("name", name, NHibernateUtil.String)
            .SetParameter("client", client, NHibernateUtil.AnsiString);
}
```
FILE: getClientRoleByName.hql | HqlQuery
```hql
select r from RoleEntity r where r.name = :name and r.clientId = :client
```
FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdByNameQuery
{
    public static IQuery getClientRoleIdByName(ISession session, string name, string client) =>
        session.CreateQuery("select r.id from RoleEntity r where r.name = :name and r.clientId = :client")
            .SetParameter("name", name, NHibernateUtil.String)
            .SetParameter("client", client, NHibernateUtil.AnsiString);
}
```
FILE: getClientRoleIdByName.hql | HqlQuery
```hql
select r.id from RoleEntity r where r.name = :name and r.clientId = :client
```
FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class SearchForClientRolesQuery
{
    public static IQuery searchForClientRoles(ISession session, string client, string search) =>
        session.CreateQuery("select r from RoleEntity r where r.clientId = :client and (lower(r.name) like :search or lower(r.description) like :search) order by r.name")
            .SetParameter("client", client, NHibernateUtil.AnsiString)
            .SetParameter("search", search, NHibernateUtil.String);
}
```
FILE: searchForClientRoles.hql | HqlQuery
```hql
select r from RoleEntity r where r.clientId = :client and (lower(r.name) like :search or lower(r.description) like :search) order by r.name
```
FILE: getRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRolesQuery
{
    public static IQuery getRealmRoles(ISession session, string realm) =>
        session.CreateQuery("select r from RoleEntity r where r.clientRole = false and r.realmId = :realm order by r.name")
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
}
```
FILE: getRealmRoles.hql | HqlQuery
```hql
select r from RoleEntity r where r.clientRole = false and r.realmId = :realm order by r.name
```
FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdsQuery
{
    public static IQuery getRealmRoleIds(ISession session, string realm) =>
        session.CreateQuery("select r.id from RoleEntity r where r.clientRole = false and r.realmId = :realm")
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
}
```
FILE: getRealmRoleIds.hql | HqlQuery
```hql
select r.id from RoleEntity r where r.clientRole = false and r.realmId = :realm
```
FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleByNameQuery
{
    public static IQuery getRealmRoleByName(ISession session, string name, string realm) =>
        session.CreateQuery("select r from RoleEntity r where r.clientRole = false and r.name = :name and r.realmId = :realm")
            .SetParameter("name", name, NHibernateUtil.String)
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
}
```
FILE: getRealmRoleByName.hql | HqlQuery
```hql
select r from RoleEntity r where r.clientRole = false and r.name = :name and r.realmId = :realm
```
FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdByNameQuery
{
    public static IQuery getRealmRoleIdByName(ISession session, string name, string realm) =>
        session.CreateQuery("select r.id from RoleEntity r where r.clientRole = false and r.name = :name and r.realmId = :realm")
            .SetParameter("name", name, NHibernateUtil.String)
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
}
```
FILE: getRealmRoleIdByName.hql | HqlQuery
```hql
select r.id from RoleEntity r where r.clientRole = false and r.name = :name and r.realmId = :realm
```
FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class SearchForRealmRolesQuery
{
    public static IQuery searchForRealmRoles(ISession session, string realm, string search) =>
        session.CreateQuery("select r from RoleEntity r where r.clientRole = false and r.realmId = :realm and (lower(r.name) like :search or lower(r.description) like :search) order by r.name")
            .SetParameter("realm", realm, NHibernateUtil.AnsiString)
            .SetParameter("search", search, NHibernateUtil.String);
}
```
FILE: searchForRealmRoles.hql | HqlQuery
```hql
select r from RoleEntity r where r.clientRole = false and r.realmId = :realm and (lower(r.name) like :search or lower(r.description) like :search) order by r.name
```
FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsFromIdListQuery
{
    public static IQuery getRoleIdsFromIdList(ISession session, string realm, IEnumerable<string> ids) =>
        session.CreateQuery("select r.id from RoleEntity r where r.realmId = :realm and r.id in (:ids) order by r.name asc")
            .SetParameter("realm", realm, NHibernateUtil.AnsiString)
            .SetParameterList("ids", ids.DefaultIfEmpty(null!).ToArray(), NHibernateUtil.AnsiString);
}
```
FILE: getRoleIdsFromIdList.hql | HqlQuery
```hql
select r.id from RoleEntity r where r.realmId = :realm and r.id in (:ids) order by r.name asc
```
FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
    public static IQuery getRoleIdsByNameContainingFromIdList(ISession session, string realm, string search, IEnumerable<string> ids) =>
        session.CreateQuery("select r.id from RoleEntity r where r.realmId = :realm and lower(r.name) like lower(concat('%', :search, '%')) and r.id in (:ids) order by r.name asc")
            .SetParameter("realm", realm, NHibernateUtil.AnsiString)
            .SetParameter("search", search, NHibernateUtil.String)
            .SetParameterList("ids", ids.DefaultIfEmpty(null!).ToArray(), NHibernateUtil.AnsiString);
}
```
FILE: getRoleIdsByNameContainingFromIdList.hql | HqlQuery
```hql
select r.id from RoleEntity r where r.realmId = :realm and lower(r.name) like lower(concat('%', :search, '%')) and r.id in (:ids) order by r.name asc
```
FILE: getChildRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesQuery
{
    public static IQuery getChildRoles(ISession session, string parentRoleId) =>
        session.CreateQuery("select r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id = :parentRoleId")
            .SetParameter("parentRoleId", parentRoleId, NHibernateUtil.AnsiString);
}
```
FILE: getChildRoles.hql | HqlQuery
```hql
select r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id = :parentRoleId
```
FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesFromParentIdsQuery
{
    public static IQuery getChildRolesFromParentIds(ISession session, IEnumerable<string> parentRoleIds) =>
        session.CreateQuery("select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in (:parentRoleIds)")
            .SetParameterList("parentRoleIds", parentRoleIds.DefaultIfEmpty(null!).ToArray(), NHibernateUtil.AnsiString);
}
```
FILE: getChildRolesFromParentIds.hql | HqlQuery
```hql
select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in (:parentRoleIds)
```
FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndClientQuery
{
    public static IQuery userConsentByUserAndClient(ISession session, string userId, string clientId) =>
        session.CreateQuery("select c from UserConsentEntity c where c.user.id = :userId and c.clientId = :clientId")
            .SetParameter("userId", userId, NHibernateUtil.AnsiString)
            .SetParameter("clientId", clientId, NHibernateUtil.AnsiString);
}
```
FILE: userConsentByUserAndClient.hql | HqlQuery
```hql
select c from UserConsentEntity c where c.user.id = :userId and c.clientId = :clientId
```
FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndExternalClientQuery
{
    public static IQuery userConsentByUserAndExternalClient(ISession session, string userId, string clientStorageProvider, string externalClientId) =>
        session.CreateQuery("select c from UserConsentEntity c where c.user.id = :userId and c.clientStorageProvider = :clientStorageProvider and c.externalClientId = :externalClientId")
            .SetParameter("userId", userId, NHibernateUtil.AnsiString)
            .SetParameter("clientStorageProvider", clientStorageProvider, NHibernateUtil.AnsiString)
            .SetParameter("externalClientId", externalClientId, NHibernateUtil.AnsiString);
}
```
FILE: userConsentByUserAndExternalClient.hql | HqlQuery
```hql
select c from UserConsentEntity c where c.user.id = :userId and c.clientStorageProvider = :clientStorageProvider and c.externalClientId = :externalClientId
```
FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentsByUserQuery
{
    public static IQuery userConsentsByUser(ISession session, string userId) =>
        session.CreateQuery("select c from UserConsentEntity c where c.user.id = :userId")
            .SetParameter("userId", userId, NHibernateUtil.AnsiString);
}
```
FILE: userConsentsByUser.hql | HqlQuery
```hql
select c from UserConsentEntity c where c.user.id = :userId
```
FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByUsernameQuery
{
    public static IQuery getRealmUserByUsername(ISession session, string username, string realmId) =>
        session.CreateQuery("select u from UserEntity u where u.username = :username and u.realmId = :realmId")
            .SetParameter("username", username, NHibernateUtil.String)
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString);
}
```
FILE: getRealmUserByUsername.hql | HqlQuery
```hql
select u from UserEntity u where u.username = :username and u.realmId = :realmId
```
FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByEmailQuery
{
    public static IQuery getRealmUserByEmail(ISession session, string email, string realmId) =>
        session.CreateQuery("select u from UserEntity u where u.email = :email and u.realmId = :realmId")
            .SetParameter("email", email, NHibernateUtil.AnsiString)
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString);
}
```
FILE: getRealmUserByEmail.hql | HqlQuery
```hql
select u from UserEntity u where u.email = :email and u.realmId = :realmId
```
FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByLastNameQuery
{
    public static IQuery getRealmUserByLastName(ISession session, string lastName, string realmId) =>
        session.CreateQuery("select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId")
            .SetParameter("lastName", lastName, NHibernateUtil.String)
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString);
}
```
FILE: getRealmUserByLastName.hql | HqlQuery
```hql
select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId
```
FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByFirstLastNameQuery
{
    public static IQuery getRealmUserByFirstLastName(ISession session, string first, string last, string realmId) =>
        session.CreateQuery("select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId")
            .SetParameter("first", first, NHibernateUtil.String)
            .SetParameter("last", last, NHibernateUtil.String)
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString);
}
```
FILE: getRealmUserByFirstLastName.hql | HqlQuery
```hql
select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
```
FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByServiceAccountQuery
{
    public static IQuery getRealmUserByServiceAccount(ISession session, string clientInternalId, string realmId) =>
        session.CreateQuery("select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId")
            .SetParameter("clientInternalId", clientInternalId, NHibernateUtil.AnsiString)
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString);
}
```
FILE: getRealmUserByServiceAccount.hql | HqlQuery
```hql
select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
```
FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndValue(ISession session, string realmId, string name, string value) =>
        session.CreateQuery("select u from UserEntity u where u.realmId = :realmId and exists (select a.id from UserAttributeEntity a where a.user.id = u.id and a.name = :name and a.value = :value)")
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString)
            .SetParameter("name", name, NHibernateUtil.AnsiString)
            .SetParameter("value", value, NHibernateUtil.String);
}
```
FILE: getRealmUsersByAttributeNameAndValue.hql | HqlQuery
```hql
select u from UserEntity u where u.realmId = :realmId and exists (select a.id from UserAttributeEntity a where a.user.id = u.id and a.name = :name and a.value = :value)
```
FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndLongValue(ISession session, string realmId, string name, byte[] longValueHash) =>
        session.CreateQuery("select u from UserEntity u where u.realmId = :realmId and exists (select a.id from UserAttributeEntity a where a.user.id = u.id and a.name = :name and a.longValueHash = :longValueHash)")
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString)
            .SetParameter("name", name, NHibernateUtil.AnsiString)
            .SetParameter("longValueHash", longValueHash, NHibernateUtil.Binary);
}
```
FILE: getRealmUsersByAttributeNameAndLongValue.hql | HqlQuery
```hql
select u from UserEntity u where u.realmId = :realmId and exists (select a.id from UserAttributeEntity a where a.user.id = u.id and a.name = :name and a.longValueHash = :longValueHash)
```
FILE: userMemberOf.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserMemberOfQuery
{
    public static IQuery userMemberOf(ISession session, string userId, string groupId) =>
        session.CreateQuery("select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId")
            .SetParameter("userId", userId, NHibernateUtil.AnsiString)
            .SetParameter("groupId", groupId, NHibernateUtil.AnsiString);
}
```
FILE: userMemberOf.hql | HqlQuery
```hql
select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId
```
FILE: userGroupMembership.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipQuery
{
    public static IQuery userGroupMembership(ISession session, string userId) =>
        session.CreateQuery("select m from UserGroupMembershipEntity m where m.user.id = :userId")
            .SetParameter("userId", userId, NHibernateUtil.AnsiString);
}
```
FILE: userGroupMembership.hql | HqlQuery
```hql
select m from UserGroupMembershipEntity m where m.user.id = :userId
```
FILE: userCountInGroups.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserCountInGroupsQuery
{
    public static IQuery userCountInGroups(ISession session, string realmId, IEnumerable<string> groupIds) =>
        session.CreateQuery("select count(m.groupId) from UserGroupMembershipEntity m join m.user u where u.realmId = :realmId and m.groupId in (:groupIds)")
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString)
            .SetParameterList("groupIds", groupIds.DefaultIfEmpty(null!).ToArray(), NHibernateUtil.AnsiString);
}
```
FILE: userCountInGroups.hql | HqlQuery
```hql
select count(m.groupId) from UserGroupMembershipEntity m join m.user u where u.realmId = :realmId and m.groupId in (:groupIds)
```
FILE: userHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRoleQuery
{
    public static IQuery userHasRole(ISession session, string userId, string roleId) =>
        session.CreateQuery("select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId")
            .SetParameter("userId", userId, NHibernateUtil.AnsiString)
            .SetParameter("roleId", roleId, NHibernateUtil.AnsiString);
}
```
FILE: userHasRole.hql | HqlQuery
```hql
select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId
```
FILE: userRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingsQuery
{
    public static IQuery userRoleMappings(ISession session, string userId) =>
        session.CreateQuery("select m from UserRoleMappingEntity m where m.user.id = :userId")
            .SetParameter("userId", userId, NHibernateUtil.AnsiString);
}
```
FILE: userRoleMappings.hql | HqlQuery
```hql
select m from UserRoleMappingEntity m where m.user.id = :userId
```
FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingIdsQuery
{
    public static IQuery userRoleMappingIds(ISession session, string userId) =>
        session.CreateQuery("select m.roleId from UserRoleMappingEntity m where m.user.id = :userId")
            .SetParameter("userId", userId, NHibernateUtil.AnsiString);
}
```
FILE: userRoleMappingIds.hql | HqlQuery
```hql
select m.roleId from UserRoleMappingEntity m where m.user.id = :userId
```
REPORT:
```json
{
  "model": "GPT-6, accessed through Codex. Exact revision unavailable.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied Codex workspace and project metadata, a working directory, shell, date, time zone, filesystem permissions, approved command prefixes, tool and skill descriptions, and general operating and style instructions. I ignored the workspace and personal context for the translation. No project files, saved memories or prior conversations were consulted."
  ],
  "assumptions": [
    "The caller supplies the mapping assembly name and substitutes a valid schema identifier for {{schema}}. All one-to-many collections inherit their table and schema from the mapped child class.",
    "The 21 Java entities and four element-collection tables define the mapping scope. Tables present only in the database description have no corresponding input class or collection.",
    "NHibernate's unnamed composite identifiers use the entity itself as the key. The nested Java IdClass helpers are represented by the mapped key properties and entity equality and hashing. Required actions compare by string content to reflect database key identity.",
    "The source USER_ID and GROUP_ID paths mean the associated local entity identifier. FederatedIdentityEntity.userId remains the external identifier. The source count includes every qualifying membership, including multiple groups for the same user.",
    "The two attribute searches use EXISTS to return each matching user once, assuming Hibernate 7 entity-result deduplication for collection joins. The short-value search compares only the stored VALUE column. The long-value search accepts the caller's existing binary hash.",
    "Empty IN collections bind one typed SQL NULL so that no rows qualify. Lists are assumed to fit SQL Server's command parameter limit. Ordering ties follow the database's unspecified order.",
    "Database nullability governs client timeout, client notBefore, credential priority and credential version. Membership type uses the stored string because the Java enum definition was absent.",
    "The supplied database uses '#N A#' as its missing consent parameter marker. The public property exposes that marker as null and the mapped field retains the stored key.",
    "The requested workflow is query execution. Client timestamp helpers are callable explicitly and have no automatic lifecycle registration. GUID strings stand in for generated email constraints. JpaHashUtils was absent, so assigning a long attribute through value throws instead of generating unverified hashes. Existing long values and hashes are mapped directly.",
    "The translation was reviewed from the message alone. Compilation, mapping acceptance, generated SQL and row equivalence were not tested."
  ]
}
```