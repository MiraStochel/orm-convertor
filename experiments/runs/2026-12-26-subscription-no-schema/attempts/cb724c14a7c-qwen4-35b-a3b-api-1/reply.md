FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ClientAttributeEntity
{
    public virtual ClientEntity Client { get; set; } = null!;

    public virtual string? Name { get; set; }

    public virtual string? Value { get; set; }
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ClientEntity
{
    public const int IdMaxLength = 36;

    public virtual string? Id { get; set; }

    public virtual string? Name { get; set; }

    public virtual string? Description { get; set; }

    public virtual string? ClientId { get; set; }

    public virtual bool Enabled { get; set; }

    public virtual bool AlwaysDisplayInConsole { get; set; }

    public virtual string? Secret { get; set; }

    public virtual string? RegistrationToken { get; set; }

    public virtual string? ClientAuthenticatorType { get; set; }

    public virtual int NotBefore { get; set; }

    public virtual bool PublicClient { get; set; }

    public virtual string? Protocol { get; set; }

    public virtual bool FrontchannelLogout { get; set; }

    public virtual bool FullScopeAllowed { get; set; }

    public virtual string? RealmId { get; set; }

    public virtual long? CreatedTimestamp { get; set; }

    public virtual long? LastModifiedTimestamp { get; set; }

    public virtual ISet<string> WebOrigins { get; set; } = new HashSet<string>();

    public virtual ISet<string> RedirectUris { get; set; } = new HashSet<string>();

    public virtual IList<ClientAttributeEntity> Attributes { get; set; } = new List<ClientAttributeEntity>();

    public virtual IList<ProtocolMapperEntity> ProtocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    public virtual bool SurrogateAuthRequired { get; set; }

    public virtual string? RootUrl { get; set; }

    public virtual string? BaseUrl { get; set; }

    public virtual string? ManagementUrl { get; set; }

    public virtual bool BearerOnly { get; set; }

    public virtual bool ConsentRequired { get; set; }

    public virtual bool StandardFlowEnabled { get; set; }

    public virtual bool ImplicitFlowEnabled { get; set; }

    public virtual bool DirectAccessGrantsEnabled { get; set; }

    public virtual bool ServiceAccountsEnabled { get; set; }

    public virtual int NodeReRegistrationTimeout { get; set; }

    public virtual ISet<string> ScopeMappingIds { get; set; } = new HashSet<string>();
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ClientScopeAttributeEntity
{
    public virtual ClientScopeEntity ClientScope { get; set; } = null!;

    public virtual string? Name { get; set; }

    public virtual string? Value { get; set; }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ClientScopeClientMappingEntity
{
    public virtual string? ClientScopeId { get; set; }

    public virtual string? ClientId { get; set; }

    public virtual bool DefaultScope { get; set; }
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ClientScopeEntity
{
    public virtual string? Id { get; set; }

    public virtual string? Name { get; set; }

    public virtual string? Description { get; set; }

    public virtual IList<ProtocolMapperEntity> ProtocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    public virtual string? RealmId { get; set; }

    public virtual string? Protocol { get; set; }

    public virtual IList<ClientScopeAttributeEntity> Attributes { get; set; } = new List<ClientScopeAttributeEntity>();

    public virtual ISet<string> ScopeMappingIds { get; set; } = new HashSet<string>();
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ClientScopeRoleMappingEntity
{
    public virtual ClientScopeEntity ClientScope { get; set; } = null!;

    public virtual RoleEntity Role { get; set; } = null!;
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class CompositeRoleEntity
{
    public CompositeRoleEntity()
    {
    }

    public CompositeRoleEntity(RoleEntity parentRole, RoleEntity childRole)
    {
        ParentRole = parentRole;
        ChildRole = childRole;
    }

    public virtual RoleEntity ParentRole { get; set; } = null!;

    public virtual RoleEntity ChildRole { get; set; } = null!;
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class CredentialEntity
{
    public virtual string? Id { get; set; }

    public virtual string? Type { get; set; }

    public virtual string? UserLabel { get; set; }

    public virtual long? CreatedDate { get; set; }

    public virtual UserEntity User { get; set; } = null!;

    public virtual string? SecretData { get; set; }

    public virtual string? CredentialData { get; set; }

    public virtual int Priority { get; set; }

    public virtual byte[]? Salt { get; set; }

    public virtual int Version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class FederatedIdentityEntity
{
    public virtual UserEntity User { get; set; } = null!;

    public virtual string? RealmId { get; set; }

    public virtual string? IdentityProvider { get; set; }

    public virtual string? UserId { get; set; }

    public virtual string? UserName { get; set; }

    public virtual string? Token { get; set; }
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class GroupAttributeEntity
{
    public virtual string? Id { get; set; }

    public virtual GroupEntity Group { get; set; } = null!;

    public virtual string? Name { get; set; }

    public virtual string? Value { get; set; }
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class GroupEntity
{
    /// <summary>
    /// ID set in the PARENT column to mark the group as top level.
    /// </summary>
    public static string TopParentId = " ";

    public virtual string? Id { get; set; }

    public virtual string? Name { get; set; }

    public virtual string? Description { get; set; }

    public virtual string? ParentId { get; set; }

    public virtual string? Realm { get; set; }

    public virtual int Type { get; set; }

    public virtual long? CreatedTimestamp { get; set; }

    public virtual long? LastModifiedTimestamp { get; set; }

    public virtual string? OrganizationId { get; set; }

    public virtual IList<GroupAttributeEntity> Attributes { get; set; } = new List<GroupAttributeEntity>();
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class GroupRoleMappingEntity
{
    public virtual GroupEntity Group { get; set; } = null!;

    public virtual string? RoleId { get; set; }
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ProtocolMapperEntity
{
    public virtual string? Id { get; set; }

    public virtual string? Name { get; set; }

    public virtual string? Protocol { get; set; }

    public virtual string? ProtocolMapper { get; set; }

    public virtual ClientEntity Client { get; set; } = null!;

    public virtual ClientScopeEntity ClientScope { get; set; } = null!;
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class RoleAttributeEntity
{
    public virtual string? Id { get; set; }

    public virtual RoleEntity Role { get; set; } = null!;

    public virtual string? Name { get; set; }

    public virtual string? Value { get; set; }
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class RoleEntity
{
    public virtual string? Id { get; set; }

    public virtual string? Name { get; set; }

    public virtual string? Description { get; set; }

    public virtual string? RealmId { get; set; }

    public virtual bool ClientRole { get; set; }

    public virtual string? ClientId { get; set; }

    public virtual string? ClientRealmConstraint { get; set; }

    public virtual IList<RoleAttributeEntity> Attributes { get; set; } = new List<RoleAttributeEntity>();
}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserAttributeEntity
{
    public virtual string? Id { get; set; }

    public virtual UserEntity User { get; set; } = null!;

    public virtual string? Name { get; set; }

    public virtual string? Value { get; set; }

    public virtual byte[]? LongValueHash { get; set; }

    public virtual byte[]? LongValueHashLowerCase { get; set; }

    public virtual string? LongValue { get; set; }
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserConsentClientScopeEntity
{
    public static string NotAvailableParam = "#N A#";

    public virtual UserConsentEntity UserConsent { get; set; } = null!;

    public virtual string? ScopeId { get; set; }

    public virtual string? Parameter { get; set; }
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserConsentEntity
{
    public virtual string? Id { get; set; }

    public virtual UserEntity User { get; set; } = null!;

    public virtual string? ClientId { get; set; }

    public virtual string? ClientStorageProvider { get; set; }

    public virtual string? ExternalClientId { get; set; }

    public virtual IList<UserConsentClientScopeEntity> GrantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();

    public virtual long? CreatedDate { get; set; }

    public virtual long? LastUpdatedDate { get; set; }
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserEntity
{
    public virtual string? Id { get; set; }

    public virtual string? Username { get; set; }

    public virtual string? FirstName { get; set; }

    public virtual long? CreatedTimestamp { get; set; }

    public virtual long? LastModifiedTimestamp { get; set; }

    public virtual string? LastName { get; set; }

    public virtual string? Email { get; set; }

    public virtual bool Enabled { get; set; }

    public virtual bool EmailVerified { get; set; }

    public virtual string? EmailConstraint { get; set; }

    public virtual string? RealmId { get; set; }

    public virtual IList<UserAttributeEntity> Attributes { get; set; } = new List<UserAttributeEntity>();

    public virtual IList<UserRequiredActionEntity> RequiredActions { get; set; } = new List<UserRequiredActionEntity>();

    public virtual IList<CredentialEntity> Credentials { get; set; } = new List<CredentialEntity>();

    public virtual IList<FederatedIdentityEntity> FederatedIdentities { get; set; } = new List<FederatedIdentityEntity>();

    public virtual string? FederationLink { get; set; }

    public virtual string? ServiceAccountClientLink { get; set; }

    public virtual int NotBefore { get; set; }
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserGroupMembershipEntity
{
    public virtual UserEntity User { get; set; } = null!;

    public virtual string? GroupId { get; set; }

    public virtual string? MembershipType { get; set; }
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserRequiredActionEntity
{
    public virtual UserEntity User { get; set; } = null!;

    public virtual string? Action { get; set; }
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserRoleMappingEntity
{
    public virtual UserEntity User { get; set; } = null!;

    public virtual string? RoleId { get; set; }
}
```

FILE: Entities.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
                   auto-import="true"
                   default-access="property">

  <class name="ClientEntity" table="CLIENT" schema="{{schema}}">
    <id name="Id" column="ID" length="36">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="NAME"/>
    <property name="Description" column="DESCRIPTION"/>
    <property name="ClientId" column="CLIENT_ID"/>
    <property name="Enabled" column="ENABLED"/>
    <property name="AlwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE"/>
    <property name="Secret" column="SECRET"/>
    <property name="RegistrationToken" column="REGISTRATION_TOKEN"/>
    <property name="ClientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE"/>
    <property name="NotBefore" column="NOT_BEFORE"/>
    <property name="PublicClient" column="PUBLIC_CLIENT"/>
    <property name="Protocol" column="PROTOCOL"/>
    <property name="FrontchannelLogout" column="FRONTCHANNEL_LOGOUT"/>
    <property name="FullScopeAllowed" column="FULL_SCOPE_ALLOWED"/>
    <property name="RealmId" column="REALM_ID"/>
    <property name="CreatedTimestamp" column="CREATED_TIMESTAMP"/>
    <property name="LastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP"/>
    <property name="SurrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED"/>
    <property name="RootUrl" column="ROOT_URL"/>
    <property name="BaseUrl" column="BASE_URL"/>
    <property name="ManagementUrl" column="MANAGEMENT_URL"/>
    <property name="BearerOnly" column="BEARER_ONLY"/>
    <property name="ConsentRequired" column="CONSENT_REQUIRED"/>
    <property name="StandardFlowEnabled" column="STANDARD_FLOW_ENABLED"/>
    <property name="ImplicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED"/>
    <property name="DirectAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED"/>
    <property name="ServiceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED"/>
    <property name="NodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT"/>
    <set name="WebOrigins" table="WEB_ORIGINS" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID"/>
      <element column="VALUE" type="String"/>
    </set>
    <set name="RedirectUris" table="REDIRECT_URIS" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID"/>
      <element column="VALUE" type="String"/>
    </set>
    <set name="ScopeMappingIds" table="SCOPE_MAPPING" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID"/>
      <element column="ROLE_ID" type="String"/>
    </set>
    <bag name="Attributes" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="CLIENT_ID"/>
    </bag>
    <bag name="ProtocolMappers" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="CLIENT_ID"/>
    </bag>
  </class>

  <class name="ClientAttributeEntity" table="CLIENT_ATTRIBUTES" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="Client" class="ClientEntity" column="CLIENT_ID"/>
      <key-property name="Name" column="NAME"/>
    </composite-id>
    <property name="Value" column="VALUE"/>
  </class>

  <class name="ClientScopeEntity" table="CLIENT_SCOPE" schema="{{schema}}">
    <id name="Id" column="ID" length="36">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="NAME"/>
    <property name="Description" column="DESCRIPTION"/>
    <property name="RealmId" column="REALM_ID"/>
    <property name="Protocol" column="PROTOCOL"/>
    <set name="ScopeMappingIds" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}" lazy="true">
      <key column="SCOPE_ID"/>
      <element column="ROLE_ID" type="String"/>
    </set>
    <bag name="ProtocolMappers" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="SCOPE_ID"/>
    </bag>
    <bag name="Attributes" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="SCOPE_ID"/>
    </bag>
  </class>

  <class name="ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="ClientScope" class="ClientScopeEntity" column="SCOPE_ID"/>
      <key-property name="Name" column="NAME"/>
    </composite-id>
    <property name="Value" column="VALUE" length="2048"/>
  </class>

  <class name="ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="ClientScopeId" column="SCOPE_ID"/>
      <key-property name="ClientId" column="CLIENT_ID"/>
    </composite-id>
    <property name="DefaultScope" column="DEFAULT_SCOPE"/>
  </class>

  <class name="ClientScopeRoleMappingEntity" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="ClientScope" class="ClientScopeEntity" column="SCOPE_ID"/>
      <key-many-to-one name="Role" class="RoleEntity" column="ROLE_ID"/>
    </composite-id>
  </class>

  <class name="CompositeRoleEntity" table="COMPOSITE_ROLE" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="ParentRole" class="RoleEntity" column="COMPOSITE"/>
      <key-many-to-one name="ChildRole" class="RoleEntity" column="CHILD_ROLE"/>
    </composite-id>
  </class>

  <class name="CredentialEntity" table="CREDENTIAL" schema="{{schema}}">
    <id name="Id" column="ID" length="36">
      <generator class="assigned"/>
    </id>
    <property name="Type" column="TYPE"/>
    <property name="UserLabel" column="USER_LABEL"/>
    <property name="CreatedDate" column="CREATED_DATE"/>
    <many-to-one name="User" class="UserEntity" column="USER_ID"/>
    <property name="SecretData" column="SECRET_DATA"/>
    <property name="CredentialData" column="CREDENTIAL_DATA"/>
    <property name="Priority" column="PRIORITY"/>
    <property name="Salt" column="SALT"/>
    <version name="Version" column="VERSION"/>
  </class>

  <class name="FederatedIdentityEntity" table="FEDERATED_IDENTITY" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="User" class="UserEntity" column="USER_ID"/>
      <key-property name="IdentityProvider" column="IDENTITY_PROVIDER"/>
    </composite-id>
    <property name="RealmId" column="REALM_ID"/>
    <property name="UserId" column="FEDERATED_USER_ID"/>
    <property name="UserName" column="FEDERATED_USERNAME"/>
    <property name="Token" column="TOKEN"/>
  </class>

  <class name="GroupEntity" table="KEYCLOAK_GROUP" schema="{{schema}}">
    <id name="Id" column="ID" length="36">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="NAME"/>
    <property name="Description" column="DESCRIPTION"/>
    <property name="ParentId" column="PARENT_GROUP"/>
    <property name="Realm" column="REALM_ID"/>
    <property name="Type" column="TYPE"/>
    <property name="CreatedTimestamp" column="CREATED_TIMESTAMP"/>
    <property name="LastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP"/>
    <property name="OrganizationId" column="ORG_ID"/>
    <bag name="Attributes" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="GROUP_ID"/>
    </bag>
  </class>

  <class name="GroupAttributeEntity" table="GROUP_ATTRIBUTE" schema="{{schema}}">
    <id name="Id" column="ID" length="36">
      <generator class="assigned"/>
    </id>
    <many-to-one name="Group" class="GroupEntity" column="GROUP_ID"/>
    <property name="Name" column="NAME"/>
    <property name="Value" column="VALUE"/>
  </class>

  <class name="GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="Group" class="GroupEntity" column="GROUP_ID"/>
      <key-property name="RoleId" column="ROLE_ID"/>
    </composite-id>
  </class>

  <class name="ProtocolMapperEntity" table="PROTOCOL_MAPPER" schema="{{schema}}">
    <id name="Id" column="ID" length="36">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="NAME"/>
    <property name="Protocol" column="PROTOCOL"/>
    <property name="ProtocolMapper" column="PROTOCOL_MAPPER_NAME"/>
    <many-to-one name="Client" class="ClientEntity" column="CLIENT_ID"/>
    <many-to-one name="ClientScope" class="ClientScopeEntity" column="CLIENT_SCOPE_ID"/>
  </class>

  <class name="RoleEntity" table="KEYCLOAK_ROLE" schema="{{schema}}">
    <id name="Id" column="ID" length="36">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="NAME"/>
    <property name="Description" column="DESCRIPTION"/>
    <property name="RealmId" column="REALM_ID"/>
    <property name="ClientRole" column="CLIENT_ROLE"/>
    <property name="ClientId" column="CLIENT"/>
    <property name="ClientRealmConstraint" column="CLIENT_REALM_CONSTRAINT"/>
    <bag name="Attributes" inverse="true" cascade="all" lazy="true" batch-size="20">
      <key column="ROLE_ID"/>
    </bag>
  </class>

  <class name="RoleAttributeEntity" table="ROLE_ATTRIBUTE" schema="{{schema}}">
    <id name="Id" column="ID" length="36">
      <generator class="assigned"/>
    </id>
    <many-to-one name="Role" class="RoleEntity" column="ROLE_ID"/>
    <property name="Name" column="NAME"/>
    <property name="Value" column="VALUE"/>
  </class>

  <class name="UserEntity" table="USER_ENTITY" schema="{{schema}}">
    <id name="Id" column="ID" length="36">
      <generator class="assigned"/>
    </id>
    <property name="Username" column="USERNAME"/>
    <property name="FirstName" column="FIRST_NAME"/>
    <property name="CreatedTimestamp" column="CREATED_TIMESTAMP"/>
    <property name="LastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP"/>
    <property name="LastName" column="LAST_NAME"/>
    <property name="Email" column="EMAIL"/>
    <property name="Enabled" column="ENABLED"/>
    <property name="EmailVerified" column="EMAIL_VERIFIED"/>
    <property name="EmailConstraint" column="EMAIL_CONSTRAINT"/>
    <property name="RealmId" column="REALM_ID"/>
    <property name="FederationLink" column="FEDERATION_LINK"/>
    <property name="ServiceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK"/>
    <property name="NotBefore" column="NOT_BEFORE"/>
    <bag name="Attributes" inverse="true" cascade="all" lazy="true" batch-size="20">
      <key column="USER_ID"/>
    </bag>
    <bag name="RequiredActions" inverse="true" cascade="all-delete-orphan" lazy="true" batch-size="20">
      <key column="USER_ID"/>
    </bag>
    <bag name="Credentials" inverse="true" cascade="all-delete-orphan" lazy="true" batch-size="20">
      <key column="USER_ID"/>
    </bag>
    <bag name="FederatedIdentities" inverse="true" cascade="all-delete-orphan" lazy="true" batch-size="20">
      <key column="USER_ID"/>
    </bag>
  </class>

  <class name="UserAttributeEntity" table="USER_ATTRIBUTE" schema="{{schema}}">
    <id name="Id" column="ID" length="36">
      <generator class="assigned"/>
    </id>
    <many-to-one name="User" class="UserEntity" column="USER_ID"/>
    <property name="Name" column="NAME"/>
    <property name="Value" column="VALUE"/>
    <property name="LongValueHash" column="LONG_VALUE_HASH"/>
    <property name="LongValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE"/>
    <property name="LongValue" column="LONG_VALUE"/>
  </class>

  <class name="UserConsentEntity" table="USER_CONSENT" schema="{{schema}}">
    <id name="Id" column="ID" length="36">
      <generator class="assigned"/>
    </id>
    <many-to-one name="User" class="UserEntity" column="USER_ID"/>
    <property name="ClientId" column="CLIENT_ID"/>
    <property name="ClientStorageProvider" column="CLIENT_STORAGE_PROVIDER"/>
    <property name="ExternalClientId" column="EXTERNAL_CLIENT_ID"/>
    <property name="CreatedDate" column="CREATED_DATE"/>
    <property name="LastUpdatedDate" column="LAST_UPDATED_DATE"/>
    <bag name="GrantedClientScopes" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="USER_CONSENT_ID"/>
    </bag>
  </class>

  <class name="UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="UserConsent" class="UserConsentEntity" column="USER_CONSENT_ID"/>
      <key-property name="ScopeId" column="SCOPE_ID"/>
      <key-property name="Parameter" column="PARAMETER"/>
    </composite-id>
  </class>

  <class name="UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="User" class="UserEntity" column="USER_ID"/>
      <key-property name="GroupId" column="GROUP_ID"/>
    </composite-id>
    <property name="MembershipType" column="MEMBERSHIP_TYPE"/>
  </class>

  <class name="UserRequiredActionEntity" table="USER_REQUIRED_ACTION" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="User" class="UserEntity" column="USER_ID"/>
      <key-property name="Action" column="REQUIRED_ACTION"/>
    </composite-id>
  </class>

  <class name="UserRoleMappingEntity" table="USER_ROLE_MAPPING" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="User" class="UserEntity" column="USER_ID"/>
      <key-property name="RoleId" column="ROLE_ID"/>
    </composite-id>
  </class>

</hibernate-mapping>
```

FILE: getClientById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getClientById
{
    private const string Hql = "select client from ClientEntity client where client.Id = :id and client.RealmId = :realm";

    public static IQuery getClientById(ISession session, string? id, string? realm)
    {
        return session.CreateQuery(Hql)
            .SetParameter("id", id)
            .SetParameter("realm", realm);
    }
}
```

FILE: getClientById.hql | HqlQuery
```
select client from ClientEntity client where client.Id = :id and client.RealmId = :realm
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getAlwaysDisplayInConsoleClients
{
    private const string Hql = "select client.Id from ClientEntity client where client.AlwaysDisplayInConsole = true and client.RealmId = :realm order by client.ClientId";

    public static IQuery getAlwaysDisplayInConsoleClients(ISession session, string? realm)
    {
        return session.CreateQuery(Hql)
            .SetParameter("realm", realm);
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.hql | HqlQuery
```
select client.Id from ClientEntity client where client.AlwaysDisplayInConsole = true and client.RealmId = :realm order by client.ClientId
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class findClientIdByClientId
{
    private const string Hql = "select client.Id from ClientEntity client where client.ClientId = :clientId and client.RealmId = :realm";

    public static IQuery findClientIdByClientId(ISession session, string? clientId, string? realm)
    {
        return session.CreateQuery(Hql)
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
    }
}
```

FILE: findClientIdByClientId.hql | HqlQuery
```
select client.Id from ClientEntity client where client.ClientId = :clientId and client.RealmId = :realm
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class findClientByClientId
{
    private const string Hql = "select client from ClientEntity client where client.ClientId = :clientId and client.RealmId = :realm";

    public static IQuery findClientByClientId(ISession session, string? clientId, string? realm)
    {
        return session.CreateQuery(Hql)
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
    }
}
```

FILE: findClientByClientId.hql | HqlQuery
```
select client from ClientEntity client where client.ClientId = :clientId and client.RealmId = :realm
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getClientScopeIds
{
    private const string Hql = "select scope.Id from ClientScopeEntity scope where scope.RealmId = :realm";

    public static IQuery getClientScopeIds(ISession session, string? realm)
    {
        return session.CreateQuery(Hql)
            .SetParameter("realm", realm);
    }
}
```

FILE: getClientScopeIds.hql | HqlQuery
```
select scope.Id from ClientScopeEntity scope where scope.RealmId = :realm
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getClientScopesByProtocol
{
    private const string Hql = "select S from ClientScopeEntity S where S.RealmId = :realm and S.Protocol = :protocol";

    public static IQuery getClientScopesByProtocol(ISession session, string? realm, string? protocol)
    {
        return session.CreateQuery(Hql)
            .SetParameter("realm", realm)
            .SetParameter("protocol", protocol);
    }
}
```

FILE: getClientScopesByProtocol.hql | HqlQuery
```
select S from ClientScopeEntity S where S.RealmId = :realm and S.Protocol = :protocol
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class clientScopeClientMappingIdsByClient
{
    private const string Hql = "select m.ClientScopeId from ClientScopeClientMappingEntity m where m.ClientId = :clientId and m.DefaultScope = :defaultScope";

    public static IQuery clientScopeClientMappingIdsByClient(ISession session, string? clientId, bool defaultScope)
    {
        return session.CreateQuery(Hql)
            .SetParameter("clientId", clientId)
            .SetParameter("defaultScope", defaultScope);
    }
}
```

FILE: clientScopeClientMappingIdsByClient.hql | HqlQuery
```
select m.ClientScopeId from ClientScopeClientMappingEntity m where m.ClientId = :clientId and m.DefaultScope = :defaultScope
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class credentialByUser
{
    private const string Hql = "select cred from CredentialEntity cred where cred.User.Id = :userId order by cred.Priority";

    public static IQuery credentialByUser(ISession session, string? userId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: credentialByUser.hql | HqlQuery
```
select cred from CredentialEntity cred where cred.User.Id = :userId order by cred.Priority
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class findFederatedIdentityByUser
{
    private const string Hql = "select link from FederatedIdentityEntity link where link.User.Id = :userId";

    public static IQuery findFederatedIdentityByUser(ISession session, string? userId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: findFederatedIdentityByUser.hql | HqlQuery
```
select link from FederatedIdentityEntity link where link.User.Id = :userId
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class findFederatedIdentityByUserAndProvider
{
    private const string Hql = "select link from FederatedIdentityEntity link where link.User.Id = :userId and link.IdentityProvider = :identityProvider";

    public static IQuery findFederatedIdentityByUserAndProvider(ISession session, string? userId, string? identityProvider)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId)
            .SetParameter("identityProvider", identityProvider);
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.hql | HqlQuery
```
select link from FederatedIdentityEntity link where link.User.Id = :userId and link.IdentityProvider = :identityProvider
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class findUserByFederatedIdentityAndRealm
{
    private const string Hql = "select u from UserEntity u where u.Id in (select link.User.Id from FederatedIdentityEntity link where link.RealmId = :realmId and link.IdentityProvider = :identityProvider and link.UserId = :userId)";

    public static IQuery findUserByFederatedIdentityAndRealm(ISession session, string? realmId, string? identityProvider, string? userId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("realmId", realmId)
            .SetParameter("identityProvider", identityProvider)
            .SetParameter("userId", userId);
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.hql | HqlQuery
```
select u from UserEntity u where u.Id in (select link.User.Id from FederatedIdentityEntity link where link.RealmId = :realmId and link.IdentityProvider = :identityProvider and link.UserId = :userId)
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getGroupIdsByParent
{
    private const string Hql = "select u.Id from GroupEntity u where u.Realm = :realm and u.Type = 0 and u.ParentId = :parent order by u.Name asc";

    public static IQuery getGroupIdsByParent(ISession session, string? realm, string? parent)
    {
        return session.CreateQuery(Hql)
            .SetParameter("realm", realm)
            .SetParameter("parent", parent);
    }
}
```

FILE: getGroupIdsByParent.hql | HqlQuery
```
select u.Id from GroupEntity u where u.Realm = :realm and u.Type = 0 and u.ParentId = :parent order by u.Name asc
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getChildGroupIdsByParentIds
{
    private const string Hql = "select g.Id from GroupEntity g where g.Realm = :realm and g.Type = 0 and g.ParentId in :parentIds";

    public static IQuery getChildGroupIdsByParentIds(ISession session, string? realm, IEnumerable<string>? parentIds)
    {
        return session.CreateQuery(Hql)
            .SetParameter("realm", realm)
            .SetParameter("parentIds", parentIds);
    }
}
```

FILE: getChildGroupIdsByParentIds.hql | HqlQuery
```
select g.Id from GroupEntity g where g.Realm = :realm and g.Type = 0 and g.ParentId in :parentIds
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getGroupAttributesByNameAndValue
{
    private const string Hql = "select attr from GroupAttributeEntity attr where attr.Name = :name and attr.Value = :value";

    public static IQuery getGroupAttributesByNameAndValue(ISession session, string? name, string? value)
    {
        return session.CreateQuery(Hql)
            .SetParameter("name", name)
            .SetParameter("value", value);
    }
}
```

FILE: getGroupAttributesByNameAndValue.hql | HqlQuery
```
select attr from GroupAttributeEntity attr where attr.Name = :name and attr.Value = :value
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class groupHasRole
{
    private const string Hql = "select m from GroupRoleMappingEntity m where m.Group.Id = :groupId and m.RoleId = :roleId";

    public static IQuery groupHasRole(ISession session, string? groupId, string? roleId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("groupId", groupId)
            .SetParameter("roleId", roleId);
    }
}
```

FILE: groupHasRole.hql | HqlQuery
```
select m from GroupRoleMappingEntity m where m.Group.Id = :groupId and m.RoleId = :roleId
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class groupRoleMappings
{
    private const string Hql = "select m from GroupRoleMappingEntity m where m.Group.Id = :groupId";

    public static IQuery groupRoleMappings(ISession session, string? groupId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("groupId", groupId);
    }
}
```

FILE: groupRoleMappings.hql | HqlQuery
```
select m from GroupRoleMappingEntity m where m.Group.Id = :groupId
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class groupRoleMappingIds
{
    private const string Hql = "select m.RoleId from GroupRoleMappingEntity m where m.Group.Id = :groupId";

    public static IQuery groupRoleMappingIds(ISession session, string? groupId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("groupId", groupId);
    }
}
```

FILE: groupRoleMappingIds.hql | HqlQuery
```
select m.RoleId from GroupRoleMappingEntity m where m.Group.Id = :groupId
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getClientRoles
{
    private const string Hql = "select role from RoleEntity role where role.ClientId = :client order by role.Name";

    public static IQuery getClientRoles(ISession session, string? client)
    {
        return session.CreateQuery(Hql)
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoles.hql | HqlQuery
```
select role from RoleEntity role where role.ClientId = :client order by role.Name
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getClientRoleIds
{
    private const string Hql = "select role.Id from RoleEntity role where role.ClientId = :client";

    public static IQuery getClientRoleIds(ISession session, string? client)
    {
        return session.CreateQuery(Hql)
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoleIds.hql | HqlQuery
```
select role.Id from RoleEntity role where role.ClientId = :client
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getClientRoleByName
{
    private const string Hql = "select role from RoleEntity role where role.Name = :name and role.ClientId = :client";

    public static IQuery getClientRoleByName(ISession session, string? name, string? client)
    {
        return session.CreateQuery(Hql)
            .SetParameter("name", name)
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoleByName.hql | HqlQuery
```
select role from RoleEntity role where role.Name = :name and role.ClientId = :client
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getClientRoleIdByName
{
    private const string Hql = "select role.Id from RoleEntity role where role.Name = :name and role.ClientId = :client";

    public static IQuery getClientRoleIdByName(ISession session, string? name, string? client)
    {
        return session.CreateQuery(Hql)
            .SetParameter("name", name)
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoleIdByName.hql | HqlQuery
```
select role.Id from RoleEntity role where role.Name = :name and role.ClientId = :client
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class searchForClientRoles
{
    private const string Hql = "select role from RoleEntity role where role.ClientId = :client and ( lower(role.Name) like :search or lower(role.Description) like :search ) order by role.Name";

    public static IQuery searchForClientRoles(ISession session, string? client, string? search)
    {
        return session.CreateQuery(Hql)
            .SetParameter("client", client)
            .SetParameter("search", search);
    }
}
```

FILE: searchForClientRoles.hql | HqlQuery
```
select role from RoleEntity role where role.ClientId = :client and ( lower(role.Name) like :search or lower(role.Description) like :search ) order by role.Name
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getRealmRoles
{
    private const string Hql = "select role from RoleEntity role where role.ClientRole = false and role.RealmId = :realm order by role.Name";

    public static IQuery getRealmRoles(ISession session, string? realm)
    {
        return session.CreateQuery(Hql)
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoles.hql | HqlQuery
```
select role from RoleEntity role where role.ClientRole = false and role.RealmId = :realm order by role.Name
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getRealmRoleIds
{
    private const string Hql = "select role.Id from RoleEntity role where role.ClientRole = false and role.RealmId = :realm";

    public static IQuery getRealmRoleIds(ISession session, string? realm)
    {
        return session.CreateQuery(Hql)
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoleIds.hql | HqlQuery
```
select role.Id from RoleEntity role where role.ClientRole = false and role.RealmId = :realm
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getRealmRoleByName
{
    private const string Hql = "select role from RoleEntity role where role.ClientRole = false and role.Name = :name and role.RealmId = :realm";

    public static IQuery getRealmRoleByName(ISession session, string? name, string? realm)
    {
        return session.CreateQuery(Hql)
            .SetParameter("name", name)
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoleByName.hql | HqlQuery
```
select role from RoleEntity role where role.ClientRole = false and role.Name = :name and role.RealmId = :realm
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getRealmRoleIdByName
{
    private const string Hql = "select role.Id from RoleEntity role where role.ClientRole = false and role.Name = :name and role.RealmId = :realm";

    public static IQuery getRealmRoleIdByName(ISession session, string? name, string? realm)
    {
        return session.CreateQuery(Hql)
            .SetParameter("name", name)
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoleIdByName.hql | HqlQuery
```
select role.Id from RoleEntity role where role.ClientRole = false and role.Name = :name and role.RealmId = :realm
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class searchForRealmRoles
{
    private const string Hql = "select role from RoleEntity role where role.ClientRole = false and role.RealmId = :realm and ( lower(role.Name) like :search or lower(role.Description) like :search ) order by role.Name";

    public static IQuery searchForRealmRoles(ISession session, string? realm, string? search)
    {
        return session.CreateQuery(Hql)
            .SetParameter("realm", realm)
            .SetParameter("search", search);
    }
}
```

FILE: searchForRealmRoles.hql | HqlQuery
```
select role from RoleEntity role where role.ClientRole = false and role.RealmId = :realm and ( lower(role.Name) like :search or lower(role.Description) like :search ) order by role.Name
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getRoleIdsFromIdList
{
    private const string Hql = "select role.Id from RoleEntity role where role.RealmId = :realm and role.Id in :ids order by role.Name asc";

    public static IQuery getRoleIdsFromIdList(ISession session, string? realm, IEnumerable<string>? ids)
    {
        return session.CreateQuery(Hql)
            .SetParameter("realm", realm)
            .SetParameter("ids", ids);
    }
}
```

FILE: getRoleIdsFromIdList.hql | HqlQuery
```
select role.Id from RoleEntity role where role.RealmId = :realm and role.Id in :ids order by role.Name asc
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getRoleIdsByNameContainingFromIdList
{
    private const string Hql = "select role.Id from RoleEntity role where role.RealmId = :realm and lower(role.Name) like lower(concat('%', :search, '%')) and role.Id in :ids order by role.Name asc";

    public static IQuery getRoleIdsByNameContainingFromIdList(ISession session, string? realm, string? search, IEnumerable<string>? ids)
    {
        return session.CreateQuery(Hql)
            .SetParameter("realm", realm)
            .SetParameter("search", search)
            .SetParameter("ids", ids);
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.hql | HqlQuery
```
select role.Id from RoleEntity role where role.RealmId = :realm and lower(role.Name) like lower(concat('%', :search, '%')) and role.Id in :ids order by role.Name asc
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getChildRoles
{
    private const string Hql = "select r from RoleEntity r where r.Id in (select c.ChildRole.Id from CompositeRoleEntity c where c.ParentRole.Id = :parentRoleId)";

    public static IQuery getChildRoles(ISession session, string? parentRoleId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("parentRoleId", parentRoleId);
    }
}
```

FILE: getChildRoles.hql | HqlQuery
```
select r from RoleEntity r where r.Id in (select c.ChildRole.Id from CompositeRoleEntity c where c.ParentRole.Id = :parentRoleId)
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getChildRolesFromParentIds
{
    private const string Hql = "select distinct r from RoleEntity r where r.Id in (select c.ChildRole.Id from CompositeRoleEntity c where c.ParentRole.Id in :parentRoleIds)";

    public static IQuery getChildRolesFromParentIds(ISession session, IEnumerable<string>? parentRoleIds)
    {
        return session.CreateQuery(Hql)
            .SetParameter("parentRoleIds", parentRoleIds);
    }
}
```

FILE: getChildRolesFromParentIds.hql | HqlQuery
```
select distinct r from RoleEntity r where r.Id in (select c.ChildRole.Id from CompositeRoleEntity c where c.ParentRole.Id in :parentRoleIds)
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getRealmUserByUsername
{
    private const string Hql = "select u from UserEntity u where u.Username = :username and u.RealmId = :realmId";

    public static IQuery getRealmUserByUsername(ISession session, string? username, string? realmId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("username", username)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByUsername.hql | HqlQuery
```
select u from UserEntity u where u.Username = :username and u.RealmId = :realmId
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getRealmUserByEmail
{
    private const string Hql = "select u from UserEntity u where u.Email = :email and u.RealmId = :realmId";

    public static IQuery getRealmUserByEmail(ISession session, string? email, string? realmId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("email", email)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByEmail.hql | HqlQuery
```
select u from UserEntity u where u.Email = :email and u.RealmId = :realmId
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getRealmUserByLastName
{
    private const string Hql = "select u from UserEntity u where u.LastName = :lastName and u.RealmId = :realmId";

    public static IQuery getRealmUserByLastName(ISession session, string? lastName, string? realmId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("lastName", lastName)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByLastName.hql | HqlQuery
```
select u from UserEntity u where u.LastName = :lastName and u.RealmId = :realmId
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getRealmUserByFirstLastName
{
    private const string Hql = "select u from UserEntity u where u.FirstName = :first and u.LastName = :last and u.RealmId = :realmId";

    public static IQuery getRealmUserByFirstLastName(ISession session, string? first, string? last, string? realmId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("first", first)
            .SetParameter("last", last)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByFirstLastName.hql | HqlQuery
```
select u from UserEntity u where u.FirstName = :first and u.LastName = :last and u.RealmId = :realmId
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getRealmUserByServiceAccount
{
    private const string Hql = "select u from UserEntity u where u.ServiceAccountClientLink = :clientInternalId and u.RealmId = :realmId";

    public static IQuery getRealmUserByServiceAccount(ISession session, string? clientInternalId, string? realmId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("clientInternalId", clientInternalId)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByServiceAccount.hql | HqlQuery
```
select u from UserEntity u where u.ServiceAccountClientLink = :clientInternalId and u.RealmId = :realmId
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getRealmUsersByAttributeNameAndValue
{
    private const string Hql = "select u from UserEntity u join u.Attributes attr where u.RealmId = :realmId and attr.Name = :name and attr.Value = :value";

    public static IQuery getRealmUsersByAttributeNameAndValue(ISession session, string? realmId, string? name, string? value)
    {
        return session.CreateQuery(Hql)
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("value", value);
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.hql | HqlQuery
```
select u from UserEntity u join u.Attributes attr where u.RealmId = :realmId and attr.Name = :name and attr.Value = :value
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getRealmUsersByAttributeNameAndLongValue
{
    private const string Hql = "select u from UserEntity u join u.Attributes attr where u.RealmId = :realmId and attr.LongValueHash = :longValueHash";

    public static IQuery getRealmUsersByAttributeNameAndLongValue(ISession session, string? realmId, string? name, byte[]? longValueHash)
    {
        return session.CreateQuery(Hql)
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("longValueHash", longValueHash);
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.hql | HqlQuery
```
select u from UserEntity u join u.Attributes attr where u.RealmId = :realmId and attr.LongValueHash = :longValueHash
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class userConsentByUserAndClient
{
    private const string Hql = "select consent from UserConsentEntity consent where consent.User.Id = :userId and consent.ClientId = :clientId";

    public static IQuery userConsentByUserAndClient(ISession session, string? userId, string? clientId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId)
            .SetParameter("clientId", clientId);
    }
}
```

FILE: userConsentByUserAndClient.hql | HqlQuery
```
select consent from UserConsentEntity consent where consent.User.Id = :userId and consent.ClientId = :clientId
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class userConsentByUserAndExternalClient
{
    private const string Hql = "select consent from UserConsentEntity consent where consent.User.Id = :userId and consent.ClientStorageProvider = :clientStorageProvider and consent.ExternalClientId = :externalClientId";

    public static IQuery userConsentByUserAndExternalClient(ISession session, string? userId, string? clientStorageProvider, string? externalClientId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId)
            .SetParameter("clientStorageProvider", clientStorageProvider)
            .SetParameter("externalClientId", externalClientId);
    }
}
```

FILE: userConsentByUserAndExternalClient.hql | HqlQuery
```
select consent from UserConsentEntity consent where consent.User.Id = :userId and consent.ClientStorageProvider = :clientStorageProvider and consent.ExternalClientId = :externalClientId
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class userConsentsByUser
{
    private const string Hql = "select consent from UserConsentEntity consent where consent.User.Id = :userId";

    public static IQuery userConsentsByUser(ISession session, string? userId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: userConsentsByUser.hql | HqlQuery
```
select consent from UserConsentEntity consent where consent.User.Id = :userId
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class userMemberOf
{
    private const string Hql = "select m from UserGroupMembershipEntity m where m.User.Id = :userId and m.GroupId = :groupId";

    public static IQuery userMemberOf(ISession session, string? userId, string? groupId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId)
            .SetParameter("groupId", groupId);
    }
}
```

FILE: userMemberOf.hql | HqlQuery
```
select m from UserGroupMembershipEntity m where m.User.Id = :userId and m.GroupId = :groupId
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class userGroupMembership
{
    private const string Hql = "select m from UserGroupMembershipEntity m where m.User.Id = :userId";

    public static IQuery userGroupMembership(ISession session, string? userId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: userGroupMembership.hql | HqlQuery
```
select m from UserGroupMembershipEntity m where m.User.Id = :userId
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class userCountInGroups
{
    private const string Hql = "select count(m.User.Id) from UserGroupMembershipEntity m where m.User.RealmId = :realmId and m.GroupId in :groupIds";

    public static IQuery userCountInGroups(ISession session, string? realmId, IEnumerable<string>? groupIds)
    {
        return session.CreateQuery(Hql)
            .SetParameter("realmId", realmId)
            .SetParameter("groupIds", groupIds);
    }
}
```

FILE: userCountInGroups.hql | HqlQuery
```
select count(m.User.Id) from UserGroupMembershipEntity m where m.User.RealmId = :realmId and m.GroupId in :groupIds
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class userHasRole
{
    private const string Hql = "select m from UserRoleMappingEntity m where m.User.Id = :userId and m.RoleId = :roleId";

    public static IQuery userHasRole(ISession session, string? userId, string? roleId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId)
            .SetParameter("roleId", roleId);
    }
}
```

FILE: userHasRole.hql | HqlQuery
```
select m from UserRoleMappingEntity m where m.User.Id = :userId and m.RoleId = :roleId
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class userRoleMappings
{
    private const string Hql = "select m from UserRoleMappingEntity m where m.User.Id = :userId";

    public static IQuery userRoleMappings(ISession session, string? userId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: userRoleMappings.hql | HqlQuery
```
select m from UserRoleMappingEntity m where m.User.Id = :userId
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class userRoleMappingIds
{
    private const string Hql = "select m.RoleId from UserRoleMappingEntity m where m.User.Id = :userId";

    public static IQuery userRoleMappingIds(ISession session, string? userId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: userRoleMappingIds.hql | HqlQuery
```
select m.RoleId from UserRoleMappingEntity m where m.User.Id = :userId
```

REPORT:

```json
{
  "model": "Claude Opus 4 (as served through this assistant interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: every translated type (entities and query holder classes) is declared in the file-scoped namespace 'Shop', as the answer form prescribes; the Java package org.keycloak.models.jpa.entities has no C# counterpart.",
    "The static holder class of each query file is named exactly like the named query (and like its method), which keeps every file uniquely typed; the HQL string is kept in a private const in the same file and the .hql file repeats it verbatim.",
    "Composite identifiers: the Java nested 'Key' classes are JPA @IdClass artefacts and are not translated. Each composite id is declared inline with <composite-id mapped=\"true\"> whose <key-many-to-one>/<key-property> children bind the entity's own properties (Client+Name, ClientScope+Name, ClientScopeId+ClientId, ClientScope+Role, ParentRole+ChildRole, User+IdentityProvider, Group+RoleId, UserConsent+ScopeId+Parameter, User+GroupId, User+Action, User+RoleId), which is the NHibernate equivalent of @IdClass.",
    "@Nationalized was dropped: NHibernate 5.7 offers no built-in NString/unicode string type without a registered user type, and no user type may be registered here. Those columns (which are nvarchar in the database) are mapped with the default string type; SQL Server converts the ANSI parameter to nvarchar by data type precedence, so the same rows are matched.",
    "byte[] columns (CREDENTIAL.SALT, USER_ATTRIBUTE.LONG_VALUE_HASH, USER_ATTRIBUTE.LONG_VALUE_HASH_LOWER_CASE) are mapped without an explicit type attribute so that NHibernate infers the type from the CLR type byte[]; LONG_VALUE_HASH must be mapped because getRealmUsersByAttributeNameAndLongValue filters on it and its parameter is a byte[].",
    "credentialByUser: the redundant correlated 'exists (select u from UserEntity u where cred.user = u and u.id = :userId)' wrapper was reduced to 'cred.User.Id = :userId'; the row set and the order by Priority are unchanged.",
    "findUserByFederatedIdentityAndRealm: the correlated EXISTS was rewritten as a non-correlated 'u.Id in (select link.User.Id ...)' subquery, because NHibernate's support for correlated subqueries is less dependable; the row set is identical (IN cannot duplicate users).",
    "getChildRoles and getChildRolesFromParentIds: the Hibernate ad-hoc join 'join CompositeRoleEntity c on r.id = c.childRole.id' was rewritten as an 'in (select c.ChildRole.Id ...)' subquery for the same reason; the row set is identical.",
    "JPQL paths written with column names (link.USER_ID, m.GROUP_ID, m.USER_ID) were translated to the mapped association property (link.User.Id, m.Group.Id, m.User.Id); count(m.USER_ID) became count(m.User.Id).",
    "Java property names were capitalised for C# (clientId -> ClientId, realmId -> RealmId, etc.); all class names, query names and query parameter names are unchanged. 'order by ... ASC' was kept as 'order by ... asc'.",
    "Collection mapping: Java 'cascade = REMOVE, orphanRemoval = true' became cascade=\"all-delete-orphan\"; Java 'cascade = REMOVE, orphanRemoval = false' became cascade=\"all\". Cascade type has no effect on the read queries. Fetch/lazy attributes of many-to-one associations were left at the NHibernate defaults, and @BatchSize(20) became batch-size=\"20\" on the corresponding bags.",
    "UserGroupMembershipEntity.MembershipType is mapped as a plain string column (MEMBERSHIP_TYPE); the Keycloak MembershipType enum belongs to the model layer that is out of scope, so getMembershipType()/setMembershipType(MembershipType) conversions are not translated.",
    "Behaviour that lives in the Java model layer was not translated: the value/longValue split with hashes in UserAttributeEntity, the '#N A#' sentinel logic in UserConsentClientScopeEntity, the @PrePersist/@PreUpdate timestamp callbacks of ClientEntity, the KeycloakModelUtils.generateId() default for emailConstraint, and the equals/hashCode overrides. The constants ID_MAX_LENGTH, TOP_PARENT_ID and NOT_AVAILABLE_PARAM are kept as static members.",
    "The unique constraints and the 'length' attributes of @Column are informational only (NHibernate creates nothing), so they are not declared; the table, schema and column names are exactly those of the input, with {{schema}} written on every table of every class and every collection table.",
    "hbm2ddl.keywords is 'none', so no column is quoted although some names (VALUE, NAME, TYPE, TOKEN, SECRET, PRIORITY) are reserved-ish in T-SQL; the tables exist already and NHibernate only refers to them by name in SELECT lists, which SQL Server accepts unqualified in that position."
  ]
}
```