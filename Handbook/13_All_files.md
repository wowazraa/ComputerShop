<!-- icon: Files -->
# All files

This list comes from the comment at the top of each file.

## Main folder

| File | What it does |
|---|---|
| Program.cs | Starting point of the application. |

## Components/Buttons

| File | What it does |
|---|---|
| AppButton.cs | The normal button. |
| ButtonRow.cs | Buttons next to each other, for example Import and New. |
| IconButton.cs | Square button with only an icon and a tooltip. |
| InfoButton.cs | The small "i" next to the title of a page. |
| NavButton.cs | One menu item: icon and text. |
| PaintedButton.cs | Parent of all buttons. |
| ThemeToggle.cs | The sun/moon button that switches between light and dark mode. |

## Components/Cards

| File | What it does |
|---|---|
| ActionCard.cs | Card with an icon, a title, a short explanation and its buttons. |
| Card.cs | White box with round corners that holds a part of a page. |
| DetailList.cs | Names and values in groups, in one column or in two that are about equally high. |
| FormPanel.cs | Card as high as its content, for short forms and for texts. |
| StatCard.cs | Card with one key number: name, value, icon and, when there is room, one line below it or a small trend line. |

## Components/Charts

| File | What it does |
|---|---|
| AreaChart.cs | Line over time with a soft area below it. |
| BarChart.cs | Standing bars with the value above and the name below each bar. |
| Chart.cs | Parent of all charts: holds the data and shows the exact value when the mouse is over a part of the chart. |
| DonutChart.cs | Ring that shows parts of a whole, with the total in the middle and a list of names and percentages next to it. |
| RankChart.cs | Ranked list: number, name, value and a thin bar. |

## Components/Docs

| File | What it does |
|---|---|
| Article.cs | Turns simple text into cards that are easy to read. |
| DocCode.cs | Grey box with code or a drawing made of letters. |
| DocImage.cs | Picture inside a text, as wide as the text. |
| DocTable.cs | Table inside a text. |
| DocText.cs | One paragraph, or one point of a list with its sign in front. |

## Components/Feedback

| File | What it does |
|---|---|
| AskDialog.cs | Small window that asks a question or tells something important. |
| ErrorLog.cs | Last safety net for errors nobody expected. |
| MessageBar.cs | Short message after an action. |

## Components/Inputs

| File | What it does |
|---|---|
| CheckField.cs | Checkbox in the theme colours. |
| Field.cs | Describes one input: which column it belongs to, its label and its rules. |
| Field.Options.cs | Small additions to a field that can be chained, and the filter for a date. |
| FieldBox.cs | One complete input: label, text box or list, and below it a note or, in red, what is wrong. |
| FieldBox.Layout.cs | Size and look of an input: the label above it, and below it the note or what is wrong. |
| FieldFrame.cs | Rounded frame around a text box. |
| FieldRules.cs | Turns typed text into a value and checks it. |
| FilterBar.cs | The "Filters" card above a table: search box, lists, dates and price ranges, a Reset button, and "More" when there are many. |
| FormCard.cs | Shows one section of a form: title, step "1 / 2", groups with a line between them, and the fields in two columns. |
| HintTextBox.cs | Text box that shows a hint while it is empty. |
| IFieldInput.cs | What a larger input must offer, so that FieldBox can use it like a text box. |
| SelectBox.cs | Drop-down list in the style of the other inputs. |

## Components/Layout

| File | What it does |
|---|---|
| AccountBar.cs | Bottom of the menu: picture and name of the signed-in user, Admin or Staff, and "Sign out". |
| Area.cs | Empty panel without flicker, the parent of all other containers. |
| CardGrid.cs | Puts cards next to each other in equal columns. |
| ContentDialog.cs | Wide window with a title, content and buttons below it. |
| PageHeader.cs | Top of every page: name of the shop in small blue letters, title, one line of explanation, the "i" that opens the help, and the main button on the right. |
| ScrollArea.cs | Shows content that can be higher than the window, with the thin scroll bar. |
| ScrollStrip.cs | Thin scroll bar in the theme colours. |
| SidePanel.cs | Panel that opens on the right side of the main window and is as high as the window. |
| Stack.cs | Puts controls below each other with the same space between them. |
| TabRow.cs | Row of buttons to switch between the parts of one page. |
| TextLabel.cs | Text with a fixed role (title, heading, hint ...). |
| TopBar.cs | Bar at the top of a form: arrow back, where you are, what you are editing, and the buttons on the right with the help "i". |

## Components/Pick

| File | What it does |
|---|---|
| PickArt.cs | Draws one record of a picker: picture, name, a grey line, and for a product its price and stock. |
| PickCard.cs | One customer or product in the window where it is chosen. |
| PickDialog.cs | Window to choose a customer or a product: search box, category buttons, cards with pictures, and page numbers. |
| Picker.cs | Describes how a record is chosen from another table: which adapter reads it and which columns are shown. |
| PickField.cs | Input that holds a customer or a product. |

## Components/Pictures

| File | What it does |
|---|---|
| PhotoCache.cs | The small pictures of one list. |
| PictureArt.cs | Draws a picture in a frame. |
| PictureBoard.cs | Shows one large picture, for example in the details window. |
| PictureField.cs | Input for one picture: choose a file or drop it here, see it at once, or remove it. |

## Components/Tables

| File | What it does |
|---|---|
| Badge.cs | Small coloured label for a status in a table, for example "Completed" in green. |
| Pager.cs | Pagination: "21-40 of 53", Previous, the page numbers and Next. |
| TableCard.cs | Card around a table: title, "10 found", the rows and, when there are more than 20, the pager. |
| TableView.Actions.cs | The small buttons at the end of a row, for example the pencil and the bin. |
| TableView.Columns.cs | Creates the grid and its columns from the column texts. |
| TableView.cs | The table for all lists and reports: headings that sort, rows that react to the mouse, and status badges. |
| TableView.Painting.cs | Draws headings, rows, badges and the text for an empty table. |
| TableView.Photos.cs | Draws a name with its small picture, and a second line below it. |
| TableView.Switches.cs | Switches inside a table, for columns with the format "switch". |

## Components/Theme

| File | What it does |
|---|---|
| Brand.cs | The name of the shop and the line below it. |
| Draw.cs | Drawing helpers shared by all components: rounded box, text, input frame and mixing two colours. |
| FontLoader.cs | Loads the fonts that ship with the program, so nobody has to install them. |
| Icons.cs | Names for the icons. |
| LogoMark.cs | The logo: a white computer on a blue square, with or without the name next to it. |
| Motion.cs | Small animations of one control: mouse-over, press, focus, tick. |
| Palette.cs | The colours of light mode and dark mode. |
| Sizes.cs | Height, width, padding, margin and corner sizes of all components, measured from the Medora admin panel. |
| Snapshot.cs | A picture of a part of the screen that lies on top of the window and can fade out and slide. |
| Theme.cs | The one place where components read colours and fonts. |
| ThemeSwitcher.cs | Changes between light and dark mode while the program is running and remembers the choice for the next start. |
| Transition.cs | Changes a part of the window without any flicker. |

## Database

| File | What it does |
|---|---|
| Practice.sql | Learn and show the four commands of this project: INSERT, SELECT, UPDATE and DELETE. |

## Database/1_Tables

| File | What it does |
|---|---|
| 01_Users.sql | Everyone who can sign in, and what each person may do. |
| 02_Customers.sql | People who buy something or bring in a device. |
| 03_Categories.sql | The groups of products, for example Laptop. |
| 04_Products.sql | Everything the shop sells, with price and stock. |
| 05_Sales.sql | One row for each sale: who bought what, how many, at which price. |
| 06_ServiceRecords.sql | One row for each device that a customer brings in for repair. |
| 07_DeletedRecords.sql | A short copy of every deleted sale and repair. |
| 08_Indexes.sql | Makes searching faster, like the index at the end of a book. |

## Database/2_Procedures

| File | What it does |
|---|---|
| sp_DeleteSale.sql | Deletes a sale in two steps: 1. |
| sp_DeleteService.sql | Deletes a repair in two steps: 1. |
| sp_SalesReport.sql | All sales between two dates. |
| sp_SearchCustomers.sql | Finds customers whose names begin with these letters. |

## Database/3_Triggers

| File | What it does |
|---|---|
| trg_Sales_Delete.sql | Returns the pieces to the stock when a sale is deleted. |
| trg_Sales_Stock.sql | Keeps the stock right when a sale is added or changed. |
| trg_Service_Status.sql | Writes the delivery date when a repair is delivered, and removes it when the status goes back. |

## Database/4_SampleData

| File | What it does |
|---|---|
| 01_Users.sql | Two accounts: the admin, and a staff account that may view and add. |
| 02_Customers.sql | Eight customers. |
| 03_Categories.sql | Four groups. |
| 04_Products.sql | Ten products of all four categories. |
| 05_Sales.sql | Eight sales. |
| 06_ServiceRecords.sql | Six repairs, with every status at least once. |

## Forms

| File | What it does |
|---|---|
| AppForm.cs | Parent of every window: colours, font, title bar and icon. |
| LoginForm.cs | Login window. |
| LoginForm.Layout.cs | Draws the login window: the form on the left and a large computer on the right. |
| MainForm.cs | Main window after login. |
| MainForm.Layout.cs | Draws the main window: navy icon rail, menu panel and the place for the page. |

## Lib/Adapters

| File | What it does |
|---|---|
| Adapter.cs | The one door to the database. |
| ArchiveAdapter.cs | The copies of deleted sales and repairs. |
| AuthAdapter.cs | Sign in, sign out, and the permission check that all other adapters use. |
| BackupAdapter.cs | Saves the whole database to a file and brings it back. |
| BucketAdapter.cs | Keeps the pictures. |
| CategoryAdapter.cs | Categories, and their names for lists to choose from. |
| DashboardAdapter.cs | The numbers and charts of the Dashboard page. |
| DbAdapter.cs | Talks to SQL Server. |
| ImportAdapter.cs | Imports records from an Excel or CSV file, and writes sample files and exports. |
| PictureAdapter.cs | A table whose records have a picture. |
| ProductAdapter.cs | Products. |
| ReportAdapter.cs | Runs a report. |
| SaleAdapter.cs | Sales. |
| SchemaAdapter.cs | Reads how the database itself is built: tables, links, procedures and triggers. |
| ServiceAdapter.cs | Repairs. |
| TableAdapter.cs | List, Find, Stats, Insert, Update and Delete for any table. |
| UserAdapter.cs | User accounts. |

## Lib/Data

| File | What it does |
|---|---|
| AuthenticatedUser.cs | The account that is signed in and what it is allowed to do. |
| DbErrors.cs | Turns technical SQL Server errors into simple sentences. |
| Filter.cs | The one filter system for every list: search text plus any number of named filters. |
| ImportCheck.cs | What was found in a file, before and after it is saved: the new records, those that are already there, and the lines with a mistake. |
| ImportPlan.cs | Describes one kind of file that can be imported: its columns, two or more example lines, and how a record is recognised that is already there. |
| Paging.cs | Lists are read page by page, so the program never holds more rows than it shows. |
| Record.cs | The values of one row, by column name. |
| Source.cs | Describes one table for the adapter: how to read it, what can be searched, filtered and saved. |

## Lib/Queries

| File | What it does |
|---|---|
| Backup.cs | The SQL for backup and restore. |
| Categories.cs | The SQL of the categories, with the numbers of their products. |
| Customers.cs | The SQL of the customers. |
| Dashboard.cs | The SQL of the numbers and charts on the dashboard. |
| Deleted.cs | The SQL of the deleted records. |
| Products.cs | The SQL of the products. |
| Reports.cs | The SQL of the five reports. |
| Sales.cs | The SQL of the sales. |
| Schema.cs | Asks SQL Server how our own database is built, for the page Database. |
| Services.cs | The SQL of the repairs. |
| Users.cs | The SQL of the accounts: sign in and the page Users. |

## Lib/Tools

| File | What it does |
|---|---|
| CsvFile.cs | Reads and writes CSV files. |
| ExcelFile.cs | Writes a table to an Excel file (.xlsx) with the ClosedXML library, and reads the first sheet of one. |
| Handbook.cs | Reads the articles of the handbook. |
| ImportReader.cs | Turns the lines of a file into records. |
| Picture.cs | Reads a picture file and makes it ready for the bucket: turned the right way up, a JPEG of at most 1000 pixels, plus a small copy for lists. |
| SampleFile.cs | Writes an Excel file that fits an import: the right headings, lists to choose from in the cells, a sheet that explains the columns, and a sheet for each lookup, for example all products. |
| SqlText.cs | Prepares SQL for reading. |

## Modules

| File | What it does |
|---|---|
| CategoriesModule.cs | The tab Categories on the page Products: the groups of products, with how many products and pieces are in each one. |
| CustomersModule.cs | The Customers page: columns, filters and form fields, and how a customer is chosen for a sale or a repair. |
| DatabaseModule.cs | The Database page, to learn and explain the database: the ER diagram, every table with its columns and the SQL that creates it, the links with their JOIN, and the code of all procedures and triggers. |
| DeletedModule.cs | The Deleted records page: a short copy of every sale and repair that was deleted, by whom and when. |
| ImportCatalog.cs | Everything that can be imported from a file. |
| ListModule.cs | Describes one list page: texts, columns, filters, form fields and the adapter that reads and saves the data. |
| ModuleCatalog.cs | The menu of the program, the page each item opens, and who may see it. |
| ProductsModule.cs | The Products page: columns, filters and form fields, and how a product is chosen for a sale. |
| ReportsModule.cs | The five reports. |
| SalesModule.cs | The Sales page: columns, filters and form fields. |
| ServiceModule.cs | The Service page: devices that customers bring in for repair. |
| UsersModule.cs | User management, the page Users with two tabs. |

## Pages

| File | What it does |
|---|---|
| BackupPage.cs | Saves the whole database to a file, or replaces it by a file. |
| DetailsDialog.cs | Window that shows one record: its picture, everything that was filled in, and what is still missing. |
| EditPage.cs | Full page to add or change one record. |
| EditPage.Layout.cs | Draws the edit page: bar on top, list of sections on the left, the form on the right with Back and Next below it. |
| HandbookPage.cs | The documentation of the program, inside the program: articles on the left, the open article on the right. |
| HomePage.cs | First page after login: key numbers, stock and sales charts, and the latest sales. |
| ImportDialog.cs | Side panel to import a file in three steps: get the sample and choose a file, see what is in it, see what was added. |
| ImportDialog.Sample.cs | First step of the import panel: download the sample, read what goes into each column, choose the filled file. |
| ListPage.Actions.cs | What happens after a click in the list: details, new, edit, delete, the switches of the page Access, the import, and the Excel file of a report. |
| ListPage.cs | The page for every list: number cards, filters and the table, with New, Edit and Delete. |
| PageBase.cs | Parent of every page shown in the main window: background colour, message bar, and errors shown as a message instead of a crash. |
| StockDialog.cs | Small window to change the stock of a product: add the pieces that arrived, or take out broken ones. |
| TransferPage.cs | One card for everything that can be imported from a file. |
