\# IKEA Web Project



Навчальний командний проєкт інтернет-магазину меблів,

декору та товарів для дому.



\## Команда



| Учасник | Роль |

|---|---|

| Ольга Корнієва | Frontend Developer |

| Анна Носенко | Backend Developer |

| Вадим Левчук | Backend Developer |



Замовник: IT Step Academy.



\## Technologies



\- C#

\- .NET 11

\- ASP.NET Core MVC

\- Entity Framework Core

\- SQL Server LocalDB

\- ASP.NET Core Identity

\- Razor Views

\- HTML

\- CSS

\- JavaScript

\- Bootstrap

\- xUnit

\- Git and GitHub

\- Figma



\## Implemented functionality



\- Database and entity relationships

\- Entity Framework Core migrations

\- Initial seed data

\- Product catalog

\- Product details

\- Categories and rooms

\- Search by name and article number

\- Live search suggestions

\- Product filtering

\- Product sorting

\- Pagination

\- Product collections

\- Informational articles

\- Promotional banners

\- Homepage catalog service

\- Store selection using cookies

\- Unit and integration tests



\## Planned functionality



\- User registration and authentication

\- User roles and authorization

\- Shopping cart

\- Favorites

\- Orders and checkout

\- User profile

\- Administration panel

\- Frontend integration

\- Responsive design according to Figma



\## Requirements



\- Visual Studio 2026

\- .NET 11 SDK

\- SQL Server LocalDB

\- Git



\## Installation



Clone the repository:



```bash

git clone https://github.com/Niamey/Web-Ikea-Project.git

cd Web-Ikea-Project

```



Restore dependencies:



```bash

dotnet restore

```



Open IkeaWeb.slnx in Visual Studio.



Select IkeaWeb as the startup project.



\## Database configuration



Database: IkeaWebDb



Provider: SQL Server LocalDB



DbContext: ApplicationContext



Connection string is configured in appsettings.json.



Open Package Manager Console in Visual Studio.



Select IkeaWeb as the Default project.



Apply database migrations:



```powershell

Update-Database -Context ApplicationContext

```



Initial demonstration data is automatically added

when the application starts in Development mode.



\## Running the application



Build the solution:



```bash

dotnet build

```



Run the application:



```bash

dotnet run --project IkeaWeb/IkeaWeb.csproj --launch-profile https

```



Open the HTTPS address displayed in the terminal.



\## Available routes



| Route | Description |

|---|---|

| / | Home page |

| /Catalog | Product catalog |

| /Products/Details/ID | Product details |

| /Search/Suggestions?q=text | Search suggestions |

| /Collections | Product collections |

| /Collections/Details/ID | Collection details |

| /Content | Informational articles |

| /Content/Ideas | Interior ideas |

| /Content/Design | Design tips |

| /Content/News | News |

| /Content/Information | Useful information |

| /Stores | Store selection |

| /Stores/Details/ID | Store details |



\## Project structure



```text

Web-Ikea-Project/

├── IkeaWeb/

│   ├── Controllers/

│   ├── Data/

│   ├── Migrations/

│   ├── Models/

│   ├── Services/

│   ├── ViewModels/

│   ├── Views/

│   ├── wwwroot/

│   ├── appsettings.json

│   └── Program.cs

├── IkeaWeb.Tests/

│   ├── Helpers/

│   ├── Integration/

│   └── Unit/

├── IkeaWeb.slnx

└── README.md

```



\## Testing



Run all tests:



```bash

dotnet test

```



Run unit tests:



```bash

dotnet test --filter "FullyQualifiedName\~IkeaWeb.Tests.Unit"

```



Run integration tests:



```bash

dotnet test --filter "FullyQualifiedName\~IkeaWeb.Tests.Integration"

```



Integration tests require SQL Server LocalDB.



They use temporary databases and do not modify

the main IkeaWebDb database.



\## Design



Figma:



https://www.figma.com/design/o3GX32LeOR3BY7H4ZN5MRA/Ikea-web--Copy-



\## Development workflow



\- Main is the shared project branch.

\- New functionality is developed in feature branches.

\- Changes are reviewed through Pull Requests.

\- Database migrations must be coordinated between developers.



\## Project status



Catalog and content backend modules are implemented.



Authentication, shopping cart, orders, administration

and final frontend integration are planned.



\## Disclaimer



This project is created for educational purposes only.



Products, prices, stores and informational content

are demonstration data.



This is not an official IKEA website.



