<!-- icon: Rules -->
# Team rules

## Files

- No code file is longer than 200 lines. If it grows, move one task to a new file.
- Every code file starts with the comment FILE, PURPOSE, CONNECTS, USED BY.
- After adding a file, run Handbook/Update-FileList.ps1. It writes the article "All files" from these comments.

## Changing the database

1. Change or add a file in the folder Database. Never change only your own database.
2. Run Database/Install.ps1 with a new name, for example `-Database Test2`, and look if everything works.
3. For the database you already use, write an ALTER TABLE command and send it to the team. The installer never changes tables that are there.
4. Change the ER diagram in Assets and in REPORT.md too.

## New columns

1. Add the column in Database/1_Tables.
2. Add it to Write, and to Select if needed, in Lib/Queries.
3. Add a field to the form in Modules, with an example: `.WithExample("Ankara")`.
4. If users need to know it, change the help in Handbook/Pages.

## Before you share your work

- Build without errors and open the page you changed, in light and in dark mode.
- Make the window small and check that nothing is cut off.
- Try it with the account staff, which may only view and add.
- Work in your own branch, not in master.

## Data and passwords

- Passwords in this database are plain text. Use only test passwords.
- Make a backup before you change a database with real data.
