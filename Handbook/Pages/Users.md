<!-- icon: Info -->
# Users

Everyone who can sign in. Only the admin sees this page.

## How to use it

1. Click New user. Fill in the name, the password and the permissions.
2. For a new password, open the user, type it and save.
3. Add a picture if you like. It is shown in the menu after sign in.
4. Use the tab Access to change permissions with one click.

## Good to know

- A user name cannot be changed later.
- The Admin account cannot be deleted and always has all permissions.
- A user who made sales or received repairs cannot be deleted.
- Passwords are saved as plain text. Do not use one from somewhere else.

## How it is linked

| Linked with | How |
|---|---|
| Access | The permissions of the same people |
| Sales, Service | Show who made them |

## For the team

User management is three files: Modules/UsersModule.cs (screen), Lib/Adapters/UserAdapter.cs (rules), Lib/Queries/Users.cs (SQL). Pictures are in the bucket accounts.
