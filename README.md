# Computer Sales and Technical Service Tracking System

Desktop application for a computer store that sells hardware and repairs devices.
It manages customers, products, stock, sales and service records in a Microsoft
SQL Server database.

Created by Shahzaib Rehman Khattak and group members.

![Dashboard](Docs/Screens/dashboard.png)

## Downloads

Each link downloads the file directly.

| File                                                              | Content                                  | Size  |
|-------------------------------------------------------------------|------------------------------------------|-------|
| [ComputerShopSetup.exe](Installer/ComputerShopSetup.exe?raw=true) | Installer for Windows                    | 6 MB  |
| [Report.pdf](Docs/Report.pdf?raw=true)                            | Project report                           | 4 MB  |
| [Presentation.mp4](Docs/Presentation.mp4?raw=true)                | Presentation video                       | 26 MB |
| [Team-guide.mp4](Docs/Team-guide.mp4?raw=true)                    | Explanation of the code and the database | 34 MB |

If the browser stops the installer, open its download list and select Keep.

## Features

| Area            | Description                                                 |
|-----------------|-------------------------------------------------------------|
| Sales           | Records sales and updates the stock automatically           |
| Service         | Tracks repairs with status, warranty, fee and delivery date |
| Products        | Categories, prices, stock levels and pictures               |
| Customers       | Contact details with sales and repair history               |
| Reports         | Five reports with export to Excel                           |
| Import          | Excel and CSV files, checked before saving                  |
| Permissions     | Separate rights to view, add, edit and delete               |
| Deleted records | Archive of deleted sales and service records                |
| Backup          | Backup and restore of the database and pictures             |
| Appearance      | Light and dark theme                                        |

## Technologies

| Component            | Version            |
|----------------------|--------------------|
| C# Windows Forms     | .NET Framework 4.8 |
| Microsoft SQL Server | 2017 or later      |
| ClosedXML            | 0.102.2            |

## Install the application

This is the quickest way to use the program. Visual Studio is not needed, and SQL
Server does not have to be installed first.

| Step | Action                                                                                |
|------|---------------------------------------------------------------------------------------|
| 1    | Download [ComputerShopSetup.exe](Installer/ComputerShopSetup.exe?raw=true) and run it |
| 2    | Keep Automatic selected and choose Next until the installation is finished            |
| 3    | Start Computer Shop and sign in with a sample account from the table below            |

The setup uses Microsoft SQL Server LocalDB, a free and small version of SQL Server.
If it is missing, the setup downloads it from Microsoft (up to 90 MB) and Windows asks
for permission to install it. Choose Yes. The database with its sample data is then created
automatically. It is stored on the same computer, so every computer has its own data.

To use an existing SQL Server, select Use my own SQL Server in the setup.

Windows may show a blue warning, because the setup file has no paid certificate.
Select More info and then Run anyway.

## Run the source code

This is for developers who want to read or change the code.

### Step 1. Install the software

| Software                                                                | Notes                                        |
|-------------------------------------------------------------------------|----------------------------------------------|
| Windows                                                                 | Version 10 or 11                             |
| [Visual Studio 2022](https://visualstudio.microsoft.com)                | Select the .NET desktop development workload |
| [SQL Server](https://www.microsoft.com/sql-server/sql-server-downloads) | Developer or Express edition                 |

ClosedXML is downloaded by Visual Studio during the first build, which requires an
internet connection. No other downloads are needed.

### Step 2. Download the project

Select Code and then Download ZIP on this page, and extract the file.

### Step 3. Create the database

Open PowerShell in the project folder and run this command:

    powershell -ExecutionPolicy Bypass -File Database\Install.ps1

For SQL Server Express, use this command instead:

    powershell -ExecutionPolicy Bypass -File Database\Install.ps1 -Server "localhost\SQLEXPRESS"

### Step 4. Check the connection

The server name is in the file App.config. The default is localhost. For SQL Server
Express, change it to localhost\SQLEXPRESS.

### Step 5. Start the program

Open ComputerShop.sln in Visual Studio and press F5.

## Sample accounts

| Account | Password  | Permissions  |
|---------|-----------|--------------|
| Admin   | Admin123! | Full access  |
| staff   | 1234      | View and add |

## Troubleshooting

| Problem                                | Solution                                                                                                                       |
|----------------------------------------|--------------------------------------------------------------------------------------------------------------------------------|
| The database does not exist yet        | Run ComputerShopSetup.exe again. Existing data is kept                                                                         |
| SQL Server LocalDB was not installed   | Run the setup again and choose Yes when Windows asks for permission. An administrator password may be needed                   |
| LocalDB could not be downloaded        | Check the internet connection and select Install again                                                                         |
| Setup reports a disk with large blocks | This happens with some new SSDs on Windows 11. Allow the setting, restart the computer and run the setup again                 |
| Cannot reach the database              | Check that SQL Server is running and that the server name in App.config is correct                                             |
| ClosedXML cannot be found              | Right click the solution in Visual Studio and select Restore NuGet Packages                                                    |
| Older design is reported               | Choose another database name in the setup, or add -Database "ComputerShop2" to the command and set the same name in App.config |

## Database

The database has seven tables, four stored procedures and three triggers. The
scripts are in the [Database](Database) folder.

![ER diagram](Assets/er-diagram.png)

## Project structure

| Folder     | Contents                                         |
|------------|--------------------------------------------------|
| Assets     | Fonts, icons and ER diagram                      |
| Buckets    | Product, customer and account pictures           |
| Components | Reusable interface controls                      |
| Database   | Tables, procedures, triggers and sample data     |
| Docs       | Report, videos and screenshots                   |
| Forms      | Login and main window                            |
| Handbook   | Documentation, also available in the application |
| Installer  | Setup file and its script                        |
| Lib        | Database access, SQL queries and business rules  |
| Modules    | Definition of each page                          |
| Pages      | Page layouts and dialogs                         |
| SampleData | Example import file                              |

## Documentation

| Document                                             | Content                                     |
|------------------------------------------------------|---------------------------------------------|
| [Project report](Docs/Report.pdf?raw=true)           | Analysis, ER diagram, tables, SQL and tests |
| [Presentation video](Docs/Presentation.mp4?raw=true) | Overview of the application                 |
| [Technical video](Docs/Team-guide.mp4?raw=true)      | Explanation of the code and the database    |
| [Code overview](Handbook/03_How_the_code_works.md)   | Structure of the source code                |

## Limitations

Passwords are stored as plain text, so the application should be used with test data
only. Each sale contains one product.

## Team

| Name                    | Responsibility                                            |
|-------------------------|-----------------------------------------------------------|
| Shahzaib Rehman Khattak | Report, ER diagram, tables, products, customers, accounts |
| Member 2                | Sales, service records, triggers                          |
| Member 3                | Stored procedures, reports, deleted records, permissions  |
| Member 4                | Import, export, backup, setup                             |
