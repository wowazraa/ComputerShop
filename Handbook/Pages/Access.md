<!-- icon: Info -->
# Access

Who may do what. Every row is a user, every column a permission. Only the admin sees this page.

## How to use it

1. Click a switch to turn it on or off. It is saved at once.
2. For a new user or a new password, go to the tab Users.

## Good to know

- Without View nobody can add, edit or delete, so these switch off too.
- The Admin account always has all permissions.
- A change counts from the next sign in of that user.

## How it is linked

| Linked with | How |
|---|---|
| Users | The same accounts, with name and password |
| All pages | View, Add, Edit and Delete decide which buttons somebody sees |

## For the team

Modules/UsersModule.cs describes the switches, Lib/Adapters/UserAdapter.cs saves them (Switch), Components/Tables/TableView.Switches.cs draws them.
