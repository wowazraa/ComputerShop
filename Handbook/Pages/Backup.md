<!-- icon: Info -->
# Backup

Saves the whole database and all pictures, and brings them back. Only the admin sees this page.

## How to use it

1. Click Back up now. The message shows the name of the file.
2. To go back, click Choose a backup, choose a file and confirm.
3. Sign in again after restoring.

## Good to know

- Files are saved in C:\SqlBackup: one .bak file for the database and one .pictures.zip for the pictures. Keep both together.
- Restoring replaces everything that was added since the backup.
- The file can come from another computer, and it can be in any folder.
- A damaged file or the file of another program is refused before anything changes.

## How it is linked

| Linked with | How |
|---|---|
| All pages | A backup has all seven tables and the three buckets |

## For the team

Pages/BackupPage.cs shows it, Lib/Adapters/BackupAdapter.cs does the work, Lib/Adapters/BucketAdapter.cs packs the pictures, Lib/Queries/Backup.cs has the SQL.
