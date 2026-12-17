# Test template of the variant tools: the database and a paragraph on the tools. This note is not part of a prompt.
=== prompt ===
Translate {{SOURCE}} {{SOURCE_VERSION}} into {{TARGET}} {{TARGET_VERSION}}. The database is {{DIALECT}}. Tables live in `{{schema}}`.

## Shape

{{SHAPE}}

## Call

{{CALL}}

## Database

{{DATABASE}}

## Input

{{INPUT}}

## Tools

Call `check` with a whole answer. The final answer is plain text without a tool call.

## Answer

Roles: {{ROLES}}. End with `REPORT:`.
=== shape Dapper ===
- Dapper shape.
=== shape EFCore ===
- EF Core shape.
=== shape NHibernate ===
- NHibernate shape.
=== shape Hibernate ===
- Hibernate shape.
=== shape EclipseLink ===
- EclipseLink shape.
=== shape MyBatis ===
- MyBatis shape.
