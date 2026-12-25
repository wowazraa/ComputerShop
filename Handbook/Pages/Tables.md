<!-- icon: Info -->
# Tables

Every table of the database as it is now. Only admins see this page.

## How to use it

1. Click a table to see its columns, an explanation and the SQL that creates it.

## Good to know

- NOT NULL means the column must be filled in. UNIQUE means no value twice.
- CHECK is a rule, for example a price above 0. DEFAULT is the value when nothing is given.
- Nothing can be changed here.

## How it is linked

| Linked with | How |
|---|---|
| ER diagram | The same tables as a picture |
| Links | How the tables belong together |

## For the team

Lib/Adapters/SchemaAdapter.cs asks SQL Server for the columns. The CREATE TABLE code comes from the files in Database/1_Tables.
