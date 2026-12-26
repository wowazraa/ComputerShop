<!-- icon: Info -->
# Links

Which table belongs to which, and the JOIN that reads them together. Only admins see this page.

## How to use it

1. Click a link to read it in words and in SQL.
2. Copy the SQL as a start for your own query.

## Good to know

- Each link is a foreign key. SQL Server uses it to refuse wrong numbers and to protect rows that are still used.

## How it is linked

| Linked with | How |
|---|---|
| Tables | The tables on both sides |
| Handbook | The article Database and joins explains INNER and LEFT JOIN |

## For the team

Lib/Adapters/SchemaAdapter.cs and Lib/Queries/Schema.cs. Each link is written in the CREATE TABLE of the table that has the foreign key.
