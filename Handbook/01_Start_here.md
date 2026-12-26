<!-- icon: Home -->
# Start here

This handbook explains how Computer Shop is built. One article, Daily work, is for the people in the shop. The others are for the people who work on the code. You need to know a little C# and SQL, not more.

## What do you want to do?

| I want to | Read |
|---|---|
| learn how to use the program | Daily work |
| understand what happens after a click | How the code works |
| read or save data | The adapter system |
| see which tables exist and how they link | Database and joins |
| know which query or procedure is used where | Queries and procedures |
| know where the pictures are | Pictures and buckets |
| build a new page or button | Components |
| check if code is repeated | No repeated code |
| explain the database to the teacher | Explain the database |
| prepare the presentation | The work of four people |
| find a file | All files |

## The program in one minute

- Computer Shop is a Windows program for a shop that sells computers and repairs devices. It uses C# with Windows Forms, .NET Framework 4.8 and SQL Server.
- It uses seven tables, the same ones as in the ER diagram of the report.
- Pictures lie in three folders, the buckets. The tables only keep their address.
- The screens never write SQL. They ask one class, called Adapter.
- Every list page (sales, products, customers and so on) is the same page with a different description.
- Every button, input, card and table is made once, in the folder Components.

## What it can do

| Page | What for | Who sees it |
|---|---|---|
| Dashboard | Key numbers and charts | Who may view |
| Sales | Who bought what. The stock changes by itself. | Who may view |
| Service | Devices in repair | Who may view |
| Products | What you sell, with pictures, stock and categories | Who may view |
| Customers | Who buys or brings a device | Who may view |
| Reports | Five reports, also as an Excel file | Who may view |
| Data transfer | Import from Excel or CSV with a sample for each kind, and export | Who may view, import needs Add |
| Deleted records | Copies of deleted sales and repairs | Who may delete |
| Users | Accounts and permissions | Admin |
| Backup | Save and restore the database and the pictures | Admin |
| Database | ER diagram, tables, links, procedures and triggers with their code | Admin |

## Help for users

Every page has a small i next to its title. It explains the page to the people who use it. The texts are in Handbook/Pages, one file for each page.
