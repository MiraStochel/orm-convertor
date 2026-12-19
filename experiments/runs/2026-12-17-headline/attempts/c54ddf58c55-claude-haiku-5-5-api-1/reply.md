FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientAttributeEntity
{
    public virtual ClientEntity? client { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not ClientAttributeEntity that) return false;
        return Equals(client?.id, that.client?.id) && name == that.name;
    }

    public override int GetHashCode() => HashCode.Combine(client?.id, name);
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientEntity
{
    public const int ID_MAX_LENGTH = 36;

    public virtual string? id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string? clientId { get; set; }
    public virtual bool enabled { get; set; }
    public virtual bool alwaysDisplayInConsole { get; set; }
    public virtual string? secret { get; set; }
    public virtual string? registrationToken { get; set; }
    public virtual string? clientAuthenticatorType { get; set; }
    public virtual int notBefore { get; set; }
    public virtual bool publicClient { get; set; }
    public virtual string? protocol { get; set; }
    public virtual bool frontchannelLogout { get; set; }
    public virtual bool fullScopeAllowed { get; set; }
    public virtual string? realmId { get; set; }
    public virtual long? createdTimestamp { get; set; }
    public virtual long? lastModifiedTimestamp { get; set; }
    public virtual ISet<string> webOrigins { get; set; } = new HashSet<string>();
    public virtual ISet<string> redirectUris { get; set; } = new HashSet<string>();
    public virtual IList<ClientAttributeEntity> attributes { get; set; } = new List<ClientAttributeEntity>();
    public virtual IList<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();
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
    public virtual int nodeReRegistrationTimeout { get; set; }
    public virtual ISet<string> scopeMappingIds { get; set; } = new HashSet<string>();
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeAttributeEntity
{
    public virtual ClientScopeEntity? clientScope { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not ClientScopeAttributeEntity that) return false;
        return Equals(clientScope?.id, that.clientScope?.id) && name == that.name;
    }

    public override int GetHashCode() => HashCode.Combine(clientScope?.id, name);
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeClientMappingEntity
{
    public virtual string? clientScopeId { get; set; }
    public virtual string? clientId { get; set; }
    public virtual bool defaultScope { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not ClientScopeClientMappingEntity that) return false;
        return clientScopeId == that.clientScopeId && clientId == that.clientId;
    }

    public override int GetHashCode() => HashCode.Combine(clientScopeId, clientId);
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeEntity
{
    public virtual string? id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual IList<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();
    public virtual string? realmId { get; set; }
    public virtual string? protocol { get; set; }
    public virtual IList<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();
    public virtual ISet<string> scopeMappingIds { get; set; } = new HashSet<string>();
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeRoleMappingEntity
{
    public virtual ClientScopeEntity? clientScope { get; set; }
    public virtual RoleEntity? role { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not ClientScopeRoleMappingEntity that) return false;
        return Equals(clientScope?.id, that.clientScope?.id) && Equals(role?.id, that.role?.id);
    }

    public override int GetHashCode() => HashCode.Combine(clientScope?.id, role?.id);
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CompositeRoleEntity
{
    public virtual RoleEntity? parentRole { get; set; }
    public virtual RoleEntity? childRole { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not CompositeRoleEntity that) return false;
        return Equals(parentRole?.id, that.parentRole?.id) && Equals(childRole?.id, that.childRole?.id);
    }

    public override int GetHashCode() => HashCode.Combine(parentRole?.id, childRole?.id);
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CredentialEntity
{
    public virtual string? id { get; set; }
    public virtual string? type { get; set; }
    public virtual string? userLabel { get; set; }
    public virtual long? createdDate { get; set; }
    public virtual UserEntity? user { get; set; }
    public virtual string? secretData { get; set; }
    public virtual string? credentialData { get; set; }
    public virtual int priority { get; set; }
    public virtual byte[]? salt { get; set; }
    public virtual int version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class FederatedIdentityEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string? realmId { get; set; }
    public virtual string? identityProvider { get; set; }
    public virtual string? userId { get; set; }
    public virtual string? userName { get; set; }
    public virtual string? token { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not FederatedIdentityEntity that) return false;
        return Equals(user?.id, that.user?.id) && identityProvider == that.identityProvider;
    }

    public override int GetHashCode() => HashCode.Combine(user?.id, identityProvider);
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupAttributeEntity
{
    public virtual string? id { get; set; }
    public virtual GroupEntity? group { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupEntity
{
    public static string TOP_PARENT_ID = " ";

    public virtual string? id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string? parentId { get; set; }
    public virtual string? realm { get; set; }
    public virtual int type { get; set; }
    public virtual long? createdTimestamp { get; set; }
    public virtual long? lastModifiedTimestamp { get; set; }
    public virtual string? organizationId { get; set; }
    public virtual IList<GroupAttributeEntity> attributes { get; set; } = new List<GroupAttributeEntity>();
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupRoleMappingEntity
{
    public virtual GroupEntity? group { get; set; }
    public virtual string? roleId { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not GroupRoleMappingEntity that) return false;
        return Equals(group?.id, that.group?.id) && roleId == that.roleId;
    }

    public override int GetHashCode() => HashCode.Combine(group?.id, roleId);
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ProtocolMapperEntity
{
    public virtual string? id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? protocol { get; set; }
    public virtual string? protocolMapper { get; set; }
    public virtual ClientEntity? client { get; set; }
    public virtual ClientScopeEntity? clientScope { get; set; }
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleAttributeEntity
{
    public virtual string? id { get; set; }
    public virtual RoleEntity? role { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleEntity
{
    public virtual string? id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string? realmId { get; set; }
    public virtual bool clientRole { get; set; }
    public virtual string? clientId { get; set; }
    public virtual string? clientRealmConstraint { get; set; }
    public virtual IList<RoleAttributeEntity> attributes { get; set; } = new List<RoleAttributeEntity>();
}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserAttributeEntity
{
    public virtual string? id { get; set; }
    public virtual UserEntity? user { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }
    public virtual byte[]? longValueHash { get; set; }
    public virtual byte[]? longValueHashLowerCase { get; set; }
    public virtual string? longValue { get; set; }
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserConsentClientScopeEntity
{
    public static string NOT_AVAILABLE_PARAM = "#N A#";

    public virtual UserConsentEntity? userConsent { get; set; }
    public virtual string? scopeId { get; set; }
    public virtual string? parameter { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not UserConsentClientScopeEntity that) return false;
        return Equals(userConsent?.id, that.userConsent?.id) && scopeId == that.scopeId && parameter == that.parameter;
    }

    public override int GetHashCode() => HashCode.Combine(userConsent?.id, scopeId, parameter);
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserConsentEntity
{
    public virtual string? id { get; set; }
    public virtual UserEntity? user { get; set; }
    public virtual string? clientId { get; set; }
    public virtual string? clientStorageProvider { get; set; }
    public virtual string? externalClientId { get; set; }
    public virtual IList<UserConsentClientScopeEntity> grantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();
    public virtual long? createdDate { get; set; }
    public virtual long? lastUpdatedDate { get; set; }
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserEntity
{
    public virtual string? id { get; set; }
    public virtual string? username { get; set; }
    public virtual string? firstName { get; set; }
    public virtual long? createdTimestamp { get; set; }
    public virtual long? lastModifiedTimestamp { get; set; }
    public virtual string? lastName { get; set; }
    public virtual string? email { get; set; }
    public virtual bool enabled { get; set; }
    public virtual bool emailVerified { get; set; }
    public virtual string? emailConstraint { get; set; }
    public virtual string? realmId { get; set; }
    public virtual IList<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();
    public virtual IList<UserRequiredActionEntity> requiredActions { get; set; } = new List<UserRequiredActionEntity>();
    public virtual IList<CredentialEntity> credentials { get; set; } = new List<CredentialEntity>();
    public virtual IList<FederatedIdentityEntity> federatedIdentities { get; set; } = new List<FederatedIdentityEntity>();
    public virtual string? federationLink { get; set; }
    public virtual string? serviceAccountClientLink { get; set; }
    public virtual int notBefore { get; set; }
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserGroupMembershipEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string? groupId { get; set; }
    public virtual string? membershipType { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not UserGroupMembershipEntity that) return false;
        return Equals(user?.id, that.user?.id) && groupId == that.groupId;
    }

    public override int GetHashCode() => HashCode.Combine(user?.id, groupId);
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserRequiredActionEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string? action { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not UserRequiredActionEntity that) return false;
        return Equals(user?.id, that.user?.id) && action == that.action;
    }

    public override int GetHashCode() => HashCode.Combine(user?.id, action);
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserRoleMappingEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string? roleId { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not UserRoleMappingEntity that) return false;
        return Equals(user?.id, that.user?.id) && roleId == that.roleId;
    }

    public override int GetHashCode() => HashCode.Combine(user?.id, roleId);
}
```

FILE: KeycloakEntities.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true">

  <class name="org.keycloak.models.jpa.entities.ClientEntity" table="CLIENT" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="string" length="255" />
    <property name="description" column="DESCRIPTION" type="string" length="255" />
    <property name="clientId" column="CLIENT_ID" type="AnsiString" length="255" />
    <property name="enabled" column="ENABLED" type="boolean" />
    <property name="alwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE" type="boolean" />
    <property name="secret" column="SECRET" type="AnsiString" length="255" />
    <property name="registrationToken" column="REGISTRATION_TOKEN" type="AnsiString" length="255" />
    <property name="clientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE" type="AnsiString" length="255" />
    <property name="notBefore" column="NOT_BEFORE" type="int" />
    <property name="publicClient" column="PUBLIC_CLIENT" type="boolean" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" length="255" />
    <property name="frontchannelLogout" column="FRONTCHANNEL_LOGOUT" type="boolean" />
    <property name="fullScopeAllowed" column="FULL_SCOPE_ALLOWED" type="boolean" />
    <property name="realmId" column="REALM_ID" type="AnsiString" length="36" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="long" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="long" />
    <property name="surrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED" type="boolean" />
    <property name="rootUrl" column="ROOT_URL" type="AnsiString" length="255" />
    <property name="baseUrl" column="BASE_URL" type="AnsiString" length="255" />
    <property name="managementUrl" column="MANAGEMENT_URL" type="AnsiString" length="255" />
    <property name="bearerOnly" column="BEARER_ONLY" type="boolean" />
    <property name="consentRequired" column="CONSENT_REQUIRED" type="boolean" />
    <property name="standardFlowEnabled" column="STANDARD_FLOW_ENABLED" type="boolean" />
    <property name="implicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED" type="boolean" />
    <property name="directAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED" type="boolean" />
    <property name="serviceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED" type="boolean" />
    <property name="nodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT" type="int" />
    <set name="webOrigins" table="WEB_ORIGINS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element type="AnsiString"><column name="VALUE" length="255" /></element>
    </set>
    <set name="redirectUris" table="REDIRECT_URIS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element type="AnsiString"><column name="VALUE" length="255" /></element>
    </set>
    <set name="scopeMappingIds" table="SCOPE_MAPPING" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element type="AnsiString"><column name="ROLE_ID" length="36" /></element>
    </set>
    <bag name="attributes" inverse="true" cascade="all-delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.ClientAttributeEntity" />
    </bag>
    <bag name="protocolMappers" inverse="true" cascade="all-delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.ProtocolMapperEntity" />
    </bag>
  </class>

  <class name="org.keycloak.models.jpa.entities.ClientAttributeEntity" table="CLIENT_ATTRIBUTES" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="client" column="CLIENT_ID" class="org.keycloak.models.jpa.entities.ClientEntity" />
      <key-property name="name" column="NAME" type="AnsiString" length="255" />
    </composite-id>
    <property name="value" column="VALUE" type="string" length="2147483647" />
  </class>

  <class name="org.keycloak.models.jpa.entities.ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="clientScope" column="SCOPE_ID" class="org.keycloak.models.jpa.entities.ClientScopeEntity" />
      <key-property name="name" column="NAME" type="AnsiString" length="255" />
    </composite-id>
    <property name="value" column="VALUE" type="AnsiString" length="2048" />
  </class>

  <class name="org.keycloak.models.jpa.entities.ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="clientScopeId" column="SCOPE_ID" type="AnsiString" length="255" />
      <key-property name="clientId" column="CLIENT_ID" type="AnsiString" length="255" />
    </composite-id>
    <property name="defaultScope" column="DEFAULT_SCOPE" type="boolean" />
  </class>

  <class name="org.keycloak.models.jpa.entities.ClientScopeEntity" table="CLIENT_SCOPE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="AnsiString" length="255" />
    <property name="description" column="DESCRIPTION" type="string" length="255" />
    <property name="realmId" column="REALM_ID" type="AnsiString" length="36" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" length="255" />
    <bag name="protocolMappers" inverse="true" cascade="all-delete-orphan">
      <key column="CLIENT_SCOPE_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.ProtocolMapperEntity" />
    </bag>
    <bag name="attributes" inverse="true" cascade="all-delete-orphan">
      <key column="SCOPE_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.ClientScopeAttributeEntity" />
    </bag>
    <set name="scopeMappingIds" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
      <key column="SCOPE_ID" />
      <element type="AnsiString"><column name="ROLE_ID" length="36" /></element>
    </set>
  </class>

  <class name="org.keycloak.models.jpa.entities.ClientScopeRoleMappingEntity" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="clientScope" column="SCOPE_ID" class="org.keycloak.models.jpa.entities.ClientScopeEntity" />
      <key-many-to-one name="role" column="ROLE_ID" class="org.keycloak.models.jpa.entities.RoleEntity" />
    </composite-id>
  </class>

  <class name="org.keycloak.models.jpa.entities.CompositeRoleEntity" table="COMPOSITE_ROLE" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="parentRole" column="COMPOSITE" class="org.keycloak.models.jpa.entities.RoleEntity" />
      <key-many-to-one name="childRole" column="CHILD_ROLE" class="org.keycloak.models.jpa.entities.RoleEntity" />
    </composite-id>
  </class>

  <class name="org.keycloak.models.jpa.entities.CredentialEntity" table="CREDENTIAL" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <version name="version" column="VERSION" type="int" />
    <property name="type" column="TYPE" type="AnsiString" length="255" />
    <property name="userLabel" column="USER_LABEL" type="AnsiString" length="255" />
    <property name="createdDate" column="CREATED_DATE" type="long" />
    <many-to-one name="user" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity" />
    <property name="secretData" column="SECRET_DATA" type="AnsiString" length="2147483647" />
    <property name="credentialData" column="CREDENTIAL_DATA" type="AnsiString" length="2147483647" />
    <property name="priority" column="PRIORITY" type="int" />
    <property name="salt" column="SALT" type="binary" length="16" />
  </class>

  <class name="org.keycloak.models.jpa.entities.FederatedIdentityEntity" table="FEDERATED_IDENTITY" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="user" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity" />
      <key-property name="identityProvider" column="IDENTITY_PROVIDER" type="AnsiString" length="255" />
    </composite-id>
    <property name="realmId" column="REALM_ID" type="AnsiString" length="36" />
    <property name="userId" column="FEDERATED_USER_ID" type="AnsiString" length="255" />
    <property name="userName" column="FEDERATED_USERNAME" type="AnsiString" length="255" />
    <property name="token" column="TOKEN" type="AnsiString" length="2147483647" />
  </class>

  <class name="org.keycloak.models.jpa.entities.GroupAttributeEntity" table="GROUP_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="group" column="GROUP_ID" class="org.keycloak.models.jpa.entities.GroupEntity" />
    <property name="name" column="NAME" type="AnsiString" length="255" />
    <property name="value" column="VALUE" type="string" length="255" />
  </class>

  <class name="org.keycloak.models.jpa.entities.GroupEntity" table="KEYCLOAK_GROUP" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="string" length="255" />
    <property name="description" column="DESCRIPTION" type="string" length="255" />
    <property name="parentId" column="PARENT_GROUP" type="AnsiString" length="36" />
    <property name="realm" column="REALM_ID" type="AnsiString" length="36" />
    <property name="type" column="TYPE" type="int" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="long" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="long" />
    <property name="organizationId" column="ORG_ID" type="AnsiString" length="255" />
    <bag name="attributes" inverse="true" cascade="all-delete-orphan">
      <key column="GROUP_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.GroupAttributeEntity" />
    </bag>
  </class>

  <class name="org.keycloak.models.jpa.entities.GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="group" column="GROUP_ID" class="org.keycloak.models.jpa.entities.GroupEntity" />
      <key-property name="roleId" column="ROLE_ID" type="AnsiString" length="36" />
    </composite-id>
  </class>

  <class name="org.keycloak.models.jpa.entities.ProtocolMapperEntity" table="PROTOCOL_MAPPER" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="AnsiString" length="255" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" length="255" />
    <property name="protocolMapper" column="PROTOCOL_MAPPER_NAME" type="AnsiString" length="255" />
    <many-to-one name="client" column="CLIENT_ID" class="org.keycloak.models.jpa.entities.ClientEntity" />
    <many-to-one name="clientScope" column="CLIENT_SCOPE_ID" class="org.keycloak.models.jpa.entities.ClientScopeEntity" />
  </class>

  <class name="org.keycloak.models.jpa.entities.RoleAttributeEntity" table="ROLE_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="role" column="ROLE_ID" class="org.keycloak.models.jpa.entities.RoleEntity" />
    <property name="name" column="NAME" type="AnsiString" length="255" />
    <property name="value" column="VALUE" type="string" length="255" />
  </class>

  <class name="org.keycloak.models.jpa.entities.RoleEntity" table="KEYCLOAK_ROLE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="string" length="255" />
    <property name="description" column="DESCRIPTION" type="string" length="255" />
    <property name="realmId" column="REALM_ID" type="AnsiString" length="255" />
    <property name="clientRole" column="CLIENT_ROLE" type="boolean" />
    <property name="clientId" column="CLIENT" type="AnsiString" length="36" />
    <property name="clientRealmConstraint" column="CLIENT_REALM_CONSTRAINT" type="AnsiString" length="255" />
    <bag name="attributes" inverse="true" cascade="delete">
      <key column="ROLE_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.RoleAttributeEntity" />
    </bag>
  </class>

  <class name="org.keycloak.models.jpa.entities.UserAttributeEntity" table="USER_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity" />
    <property name="name" column="NAME" type="AnsiString" length="255" />
    <property name="value" column="VALUE" type="string" length="255" />
    <property name="longValueHash" column="LONG_VALUE_HASH" type="binary" length="64" />
    <property name="longValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE" type="binary" length="64" />
    <property name="longValue" column="LONG_VALUE" type="string" length="2147483647" />
  </class>

  <class name="org.keycloak.models.jpa.entities.UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="userConsent" column="USER_CONSENT_ID" class="org.keycloak.models.jpa.entities.UserConsentEntity" />
      <key-property name="scopeId" column="SCOPE_ID" type="AnsiString" length="36" />
      <key-property name="parameter" column="PARAMETER" type="AnsiString" length="255" />
    </composite-id>
  </class>

  <class name="org.keycloak.models.jpa.entities.UserConsentEntity" table="USER_CONSENT" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity" />
    <property name="clientId" column="CLIENT_ID" type="AnsiString" length="255" />
    <property name="clientStorageProvider" column="CLIENT_STORAGE_PROVIDER" type="AnsiString" length="36" />
    <property name="externalClientId" column="EXTERNAL_CLIENT_ID" type="AnsiString" length="255" />
    <bag name="grantedClientScopes" inverse="true" cascade="all-delete-orphan">
      <key column="USER_CONSENT_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.UserConsentClientScopeEntity" />
    </bag>
    <property name="createdDate" column="CREATED_DATE" type="long" />
    <property name="lastUpdatedDate" column="LAST_UPDATED_DATE" type="long" />
  </class>

  <class name="org.keycloak.models.jpa.entities.UserEntity" table="USER_ENTITY" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="username" column="USERNAME" type="string" length="255" />
    <property name="firstName" column="FIRST_NAME" type="string" length="255" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="long" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="long" />
    <property name="lastName" column="LAST_NAME" type="string" length="255" />
    <property name="email" column="EMAIL" type="AnsiString" length="255" />
    <property name="enabled" column="ENABLED" type="boolean" />
    <property name="emailVerified" column="EMAIL_VERIFIED" type="boolean" />
    <property name="emailConstraint" column="EMAIL_CONSTRAINT" type="AnsiString" length="255" />
    <property name="realmId" column="REALM_ID" type="AnsiString" length="255" />
    <bag name="attributes" inverse="true" cascade="delete">
      <key column="USER_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.UserAttributeEntity" />
    </bag>
    <bag name="requiredActions" inverse="true" cascade="all-delete-orphan">
      <key column="USER_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.UserRequiredActionEntity" />
    </bag>
    <bag name="credentials" inverse="true" cascade="all-delete-orphan">
      <key column="USER_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.CredentialEntity" />
    </bag>
    <bag name="federatedIdentities" inverse="true" cascade="all-delete-orphan">
      <key column="USER_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.FederatedIdentityEntity" />
    </bag>
    <property name="federationLink" column="FEDERATION_LINK" type="AnsiString" length="255" />
    <property name="serviceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK" type="AnsiString" length="255" />
    <property name="notBefore" column="NOT_BEFORE" type="int" />
  </class>

  <class name="org.keycloak.models.jpa.entities.UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="user" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity" />
      <key-property name="groupId" column="GROUP_ID" type="AnsiString" length="36" />
    </composite-id>
    <property name="membershipType" column="MEMBERSHIP_TYPE" type="AnsiString" length="255" />
  </class>

  <class name="org.keycloak.models.jpa.entities.UserRequiredActionEntity" table="USER_REQUIRED_ACTION" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="user" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity" />
      <key-property name="action" column="REQUIRED_ACTION" type="AnsiString" length="255" />
    </composite-id>
  </class>

  <class name="org.keycloak.models.jpa.entities.UserRoleMappingEntity" table="USER_ROLE_MAPPING" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="user" column="USER_ID" class="org.keycloak.models.jpa.entities.UserEntity" />
      <key-property name="roleId" column="ROLE_ID" type="AnsiString" length="255" />
    </composite-id>
  </class>

</hibernate-mapping>
```

FILE: getClientById.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientByIdQuery
{
    public static IQuery getClientById(ISession session, string id, string realm)
        => session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetParameter("realm", realm);
}
```

FILE: getClientById.hql | HqlQuery
```
select client from ClientEntity client where client.id = :id and client.realmId = :realm
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getAlwaysDisplayInConsoleClientsQuery
{
    public static IQuery getAlwaysDisplayInConsoleClients(ISession session, string realm)
        => session.CreateQuery(hql)
            .SetParameter("realm", realm);
}
```

FILE: getAlwaysDisplayInConsoleClients.hql | HqlQuery
```
select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findClientIdByClientIdQuery
{
    public static IQuery findClientIdByClientId(ISession session, string clientId, string realm)
        => session.CreateQuery(hql)
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
}
```

FILE: findClientIdByClientId.hql | HqlQuery
```
select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findClientByClientIdQuery
{
    public static IQuery findClientByClientId(ISession session, string clientId, string realm)
        => session.CreateQuery(hql)
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
}
```

FILE: findClientByClientId.hql | HqlQuery
```
select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class clientScopeClientMappingIdsByClientQuery
{
    public static IQuery clientScopeClientMappingIdsByClient(ISession session, string clientId, bool defaultScope)
        => session.CreateQuery(hql)
            .SetParameter("clientId", clientId)
            .SetParameter("defaultScope", defaultScope);
}
```

FILE: clientScopeClientMappingIdsByClient.hql | HqlQuery
```
select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopeIdsQuery
{
    public static IQuery getClientScopeIds(ISession session, string realm)
        => session.CreateQuery(hql)
            .SetParameter("realm", realm);
}
```

FILE: getClientScopeIds.hql | HqlQuery
```
select scope.id from ClientScopeEntity scope where scope.realmId = :realm
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopesByProtocolQuery
{
    public static IQuery getClientScopesByProtocol(ISession session, string realm, string protocol)
        => session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("protocol", protocol);
}
```

FILE: getClientScopesByProtocol.hql | HqlQuery
```
select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class credentialByUserQuery
{
    public static IQuery credentialByUser(ISession session, string userId)
        => session.CreateQuery(hql)
            .SetParameter("userId", userId);
}
```

FILE: credentialByUser.hql | HqlQuery
```
select cred from CredentialEntity cred where cred.user.id = :userId order by cred.priority
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserQuery
{
    public static IQuery findFederatedIdentityByUser(ISession session, string userId)
        => session.CreateQuery(hql)
            .SetParameter("userId", userId);
}
```

FILE: findFederatedIdentityByUser.hql | HqlQuery
```
select link from FederatedIdentityEntity link where link.user.id = :userId
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserAndProviderQuery
{
    public static IQuery findFederatedIdentityByUserAndProvider(ISession session, string userId, string identityProvider)
        => session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("identityProvider", identityProvider);
}
```

FILE: findFederatedIdentityByUserAndProvider.hql | HqlQuery
```
select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findUserByFederatedIdentityAndRealmQuery
{
    public static IQuery findUserByFederatedIdentityAndRealm(ISession session, string realmId, string identityProvider, string userId)
        => session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameter("identityProvider", identityProvider)
            .SetParameter("userId", userId);
}
```

FILE: findUserByFederatedIdentityAndRealm.hql | HqlQuery
```
select u from UserEntity u where exists (select link from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getGroupAttributesByNameAndValueQuery
{
    public static IQuery getGroupAttributesByNameAndValue(ISession session, string name, string value)
        => session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("value", value);
}
```

FILE: getGroupAttributesByNameAndValue.hql | HqlQuery
```
select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getGroupIdsByParentQuery
{
    public static IQuery getGroupIdsByParent(ISession session, string realm, string parent)
        => session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("parent", parent);
}
```

FILE: getGroupIdsByParent.hql | HqlQuery
```
select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getChildGroupIdsByParentIdsQuery
{
    public static IQuery getChildGroupIdsByParentIds(ISession session, string realm, IEnumerable<string> parentIds)
        => session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameterList("parentIds", parentIds);
}
```

FILE: getChildGroupIdsByParentIds.hql | HqlQuery
```
select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class groupHasRoleQuery
{
    public static IQuery groupHasRole(ISession session, string groupId, string roleId)
        => session.CreateQuery(hql)
            .SetParameter("groupId", groupId)
            .SetParameter("roleId", roleId);
}
```

FILE: groupHasRole.hql | HqlQuery
```
select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingsQuery
{
    public static IQuery groupRoleMappings(ISession session, string groupId)
        => session.CreateQuery(hql)
            .SetParameter("groupId", groupId);
}
```

FILE: groupRoleMappings.hql | HqlQuery
```
select m from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingIdsQuery
{
    public static IQuery groupRoleMappingIds(ISession session, string groupId)
        => session.CreateQuery(hql)
            .SetParameter("groupId", groupId);
}
```

FILE: groupRoleMappingIds.hql | HqlQuery
```
select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRolesQuery
{
    public static IQuery getClientRoles(ISession session, string client)
        => session.CreateQuery(hql)
            .SetParameter("client", client);
}
```

FILE: getClientRoles.hql | HqlQuery
```
select role from RoleEntity role where role.clientId = :client order by role.name
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdsQuery
{
    public static IQuery getClientRoleIds(ISession session, string client)
        => session.CreateQuery(hql)
            .SetParameter("client", client);
}
```

FILE: getClientRoleIds.hql | HqlQuery
```
select role.id from RoleEntity role where role.clientId = :client
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleByNameQuery
{
    public static IQuery getClientRoleByName(ISession session, string name, string client)
        => session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("client", client);
}
```

FILE: getClientRoleByName.hql | HqlQuery
```
select role from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdByNameQuery
{
    public static IQuery getClientRoleIdByName(ISession session, string name, string client)
        => session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("client", client);
}
```

FILE: getClientRoleIdByName.hql | HqlQuery
```
select role.id from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class searchForClientRolesQuery
{
    public static IQuery searchForClientRoles(ISession session, string client, string search)
        => session.CreateQuery(hql)
            .SetParameter("client", client)
            .SetParameter("search", search);
}
```

FILE: searchForClientRoles.hql | HqlQuery
```
select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRolesQuery
{
    public static IQuery getRealmRoles(ISession session, string realm)
        => session.CreateQuery(hql)
            .SetParameter("realm", realm);
}
```

FILE: getRealmRoles.hql | HqlQuery
```
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdsQuery
{
    public static IQuery getRealmRoleIds(ISession session, string realm)
        => session.CreateQuery(hql)
            .SetParameter("realm", realm);
}
```

FILE: getRealmRoleIds.hql | HqlQuery
```
select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleByNameQuery
{
    public static IQuery getRealmRoleByName(ISession session, string name, string realm)
        => session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("realm", realm);
}
```

FILE: getRealmRoleByName.hql | HqlQuery
```
select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdByNameQuery
{
    public static IQuery getRealmRoleIdByName(ISession session, string name, string realm)
        => session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("realm", realm);
}
```

FILE: getRealmRoleIdByName.hql | HqlQuery
```
select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class searchForRealmRolesQuery
{
    public static IQuery searchForRealmRoles(ISession session, string realm, string search)
        => session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("search", search);
}
```

FILE: searchForRealmRoles.hql | HqlQuery
```
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsFromIdListQuery
{
    public static IQuery getRoleIdsFromIdList(ISession session, string realm, IEnumerable<string> ids)
        => session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameterList("ids", ids);
}
```

FILE: getRoleIdsFromIdList.hql | HqlQuery
```
select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name ASC
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsByNameContainingFromIdListQuery
{
    public static IQuery getRoleIdsByNameContainingFromIdList(ISession session, string realm, string search, IEnumerable<string> ids)
        => session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("search", search)
            .SetParameterList("ids", ids);
}
```

FILE: getRoleIdsByNameContainingFromIdList.hql | HqlQuery
```
select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%',:search,'%')) and role.id in (:ids) order by role.name ASC
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesQuery
{
    public static IQuery getChildRoles(ISession session, string parentRoleId)
        => session.CreateQuery(hql)
            .SetParameter("parentRoleId", parentRoleId);
}
```

FILE: getChildRoles.hql | HqlQuery
```
select r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id = :parentRoleId
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesFromParentIdsQuery
{
    public static IQuery getChildRolesFromParentIds(ISession session, IEnumerable<string> parentRoleIds)
        => session.CreateQuery(hql)
            .SetParameterList("parentRoleIds", parentRoleIds);
}
```

FILE: getChildRolesFromParentIds.hql | HqlQuery
```
select distinct r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id in (:parentRoleIds)
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndClientQuery
{
    public static IQuery userConsentByUserAndClient(ISession session, string userId, string clientId)
        => session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("clientId", clientId);
}
```

FILE: userConsentByUserAndClient.hql | HqlQuery
```
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndExternalClientQuery
{
    public static IQuery userConsentByUserAndExternalClient(ISession session, string userId, string clientStorageProvider, string externalClientId)
        => session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("clientStorageProvider", clientStorageProvider)
            .SetParameter("externalClientId", externalClientId);
}
```

FILE: userConsentByUserAndExternalClient.hql | HqlQuery
```
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userConsentsByUserQuery
{
    public static IQuery userConsentsByUser(ISession session, string userId)
        => session.CreateQuery(hql)
            .SetParameter("userId", userId);
}
```

FILE: userConsentsByUser.hql | HqlQuery
```
select consent from UserConsentEntity consent where consent.user.id = :userId
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByUsernameQuery
{
    public static IQuery getRealmUserByUsername(ISession session, string username, string realmId)
        => session.CreateQuery(hql)
            .SetParameter("username", username)
            .SetParameter("realmId", realmId);
}
```

FILE: getRealmUserByUsername.hql | HqlQuery
```
select u from UserEntity u where u.username = :username and u.realmId = :realmId
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByEmailQuery
{
    public static IQuery getRealmUserByEmail(ISession session, string email, string realmId)
        => session.CreateQuery(hql)
            .SetParameter("email", email)
            .SetParameter("realmId", realmId);
}
```

FILE: getRealmUserByEmail.hql | HqlQuery
```
select u from UserEntity u where u.email = :email and u.realmId = :realmId
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByLastNameQuery
{
    public static IQuery getRealmUserByLastName(ISession session, string lastName, string realmId)
        => session.CreateQuery(hql)
            .SetParameter("lastName", lastName)
            .SetParameter("realmId", realmId);
}
```

FILE: getRealmUserByLastName.hql | HqlQuery
```
select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByFirstLastNameQuery
{
    public static IQuery getRealmUserByFirstLastName(ISession session, string first, string last, string realmId)
        => session.CreateQuery(hql)
            .SetParameter("first", first)
            .SetParameter("last", last)
            .SetParameter("realmId", realmId);
}
```

FILE: getRealmUserByFirstLastName.hql | HqlQuery
```
select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByServiceAccountQuery
{
    public static IQuery getRealmUserByServiceAccount(ISession session, string clientInternalId, string realmId)
        => session.CreateQuery(hql)
            .SetParameter("clientInternalId", clientInternalId)
            .SetParameter("realmId", realmId);
}
```

FILE: getRealmUserByServiceAccount.hql | HqlQuery
```
select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndValue(ISession session, string realmId, string name, string value)
        => session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("value", value);
}
```

FILE: getRealmUsersByAttributeNameAndValue.hql | HqlQuery
```
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndLongValue(ISession session, string realmId, string name, byte[] longValueHash)
        => session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("longValueHash", longValueHash);
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.hql | HqlQuery
```
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userMemberOfQuery
{
    public static IQuery userMemberOf(ISession session, string userId, string groupId)
        => session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("groupId", groupId);
}
```

FILE: userMemberOf.hql | HqlQuery
```
select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userGroupMembershipQuery
{
    public static IQuery userGroupMembership(ISession session, string userId)
        => session.CreateQuery(hql)
            .SetParameter("userId", userId);
}
```

FILE: userGroupMembership.hql | HqlQuery
```
select m from UserGroupMembershipEntity m where m.user.id = :userId
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userCountInGroupsQuery
{
    public static IQuery userCountInGroups(ISession session, string realmId, IEnumerable<string> groupIds)
        => session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameterList("groupIds", groupIds);
}
```

FILE: userCountInGroups.hql | HqlQuery
```
select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in (:groupIds)
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userHasRoleQuery
{
    public static IQuery userHasRole(ISession session, string userId, string roleId)
        => session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("roleId", roleId);
}
```

FILE: userHasRole.hql | HqlQuery
```
select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingsQuery
{
    public static IQuery userRoleMappings(ISession session, string userId)
        => session.CreateQuery(hql)
            .SetParameter("userId", userId);
}
```

FILE: userRoleMappings.hql | HqlQuery
```
select m from UserRoleMappingEntity m where m.user.id = :userId
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingIdsQuery
{
    public static IQuery userRoleMappingIds(ISession session, string userId)
        => session.CreateQuery(hql)
            .SetParameter("userId", userId);
}
```

FILE: userRoleMappingIds.hql | HqlQuery
```
select m.roleId from UserRoleMappingEntity m where m.user.id = :userId
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not determined by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace of all C# files is org.keycloak.models.jpa.entities, taken from the input package. Query classes are in that namespace as well.",
    "C# property names keep the Java field names (camelCase), since rule 5 asks for the names to be kept; NHibernate does not require PascalCase.",
    "The schema placeholder {{schema}} is written as the schema attribute of every class and as the schema of every collection table.",
    "Composite keys use <composite-id mapped=\"true\"> with the entity itself as identifier, the NHibernate equivalent of JPA @IdClass. The Java nested Key classes are therefore not translated. Composite entities implement Equals/GetHashCode over their key properties, replacing the Java equals/hashCode.",
    "Single-id entities do not get Equals/GetHashCode; the Java equals/hashCode methods are not translated.",
    "Behavioural Java code is not translated: @PrePersist/@PreUpdate timestamp callbacks in ClientEntity, the value/longValue split and hashing (JpaHashUtils) in UserAttributeEntity, KeycloakModelUtils.generateId initialisers, Time.currentTimeMillis, extra constructors, Optional/enum-typed accessors (the mapped fields are kept as strings or primitives), and @Deprecated markers. Data fields and their columns are translated.",
    "Assigned identifiers are used (generator class assigned), as the Java code assigns ids itself.",
    "Element collections of the input are translated as set mappings (webOrigins, redirectUris, scopeMappingIds of ClientEntity; scopeMappingIds of ClientScopeEntity). The excluded element collections authFlowBindings, registeredNodes and config are not mapped, as the excerpt leaves them out.",
    "Collections: Java List/Collection become IList with bag mappings, Java Set becomes ISet with set mappings. Cascades mirror the Java cascade REMOVE (cascade=delete) and orphanRemoval (cascade=all-delete-orphan).",
    "Types: varchar columns map to AnsiString so parameters bind as varchar; nvarchar columns map to string; bit to boolean; bigint to long (nullable in C#); int to int; binary/varbinary to binary; varchar(MAX)/nvarchar(MAX) use length 2147483647. Lengths are given on all string and binary properties.",
    "Rewritten queries keep their parameter names. The key-column comparisons of the input (USER_ID, GROUP_ID) are written as the association id (m.user.id, m.group.id), which NHibernate reads from the foreign key without a join.",
    "credentialByUser is written as cred.user.id = :userId instead of the correlated exists of the input; it returns the same rows, because the user row exists whenever the foreign key holds a value.",
    "IN lists are written with parentheses, in (:name), with SetParameterList, as NHibernate HQL requires them.",
    "Auto-import (default true) lets HQL use short entity names such as ClientEntity.",
    "Each query method takes ISession session and then its parameters, and returns session.CreateQuery(hql) with the parameters set. The HQL text is not listed in the C# files; the file hql is assumed to be supplied by the caller as the identifier hql, as the form requires. If the caller does not supply hql, the query files will not compile.",
    "Query classes are named <queryName>Query and each query has its own file, because class names must be unique in the namespace.",
    "Excluded from the translation as the excerpt leaves them out or as they are bulk writes: all delete and insert statements, ClientEntity getAllRedirectUrisOfEnabledClients (it needs the element collection's map), and the four ClientScopeClientMappingEntity writes, UserEntity writes, and other write-only named queries listed in the excerpt notes.",
    "Two foreign keys outside the excerpt (KEYCLOAK_ROLE.REALM and KEYCLOAK_GROUP.ORG_ID to ORG) are not mapped as relationships. GroupEntity.organizationId and RoleEntity.realmId stay plain columns.",
    "The table CLIENT_SCOPE_ROLE_MAPPING is mapped both as a collection of ClientScopeEntity and as ClientScopeRoleMappingEntity, as the input does.",
    "No tool, search, file access or code execution was used; no memory, custom instruction, project or file context was supplied to me for this answer."
  ]
}
```