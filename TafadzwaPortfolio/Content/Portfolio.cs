namespace TafadzwaPortfolio.Content;

public sealed record ProjectLink(string Label, string Url, bool IsDownload = false, bool IsPrimary = false);

public sealed record Feature(string Title, string Text);

public sealed record Screenshot(string Src, string Alt, string Caption);

public sealed record DemoLogin(string Username, string Password);

public sealed record Project
{
    public required string Slug { get; init; }
    /// <summary>Number used by the old /project-N routes, kept so existing links still work.</summary>
    public required int LegacyId { get; init; }
    public required string Name { get; init; }
    public required ProjectKind Kind { get; init; }
    /// <summary>One or two sentences shown in project lists.</summary>
    public required string Summary { get; init; }
    public required string Image { get; init; }
    public required string ImageAlt { get; init; }
    public required IReadOnlyList<string> Overview { get; init; }
    public required IReadOnlyList<string> Stack { get; init; }
    public required IReadOnlyList<ProjectLink> Links { get; init; }
    public IReadOnlyList<Feature> Features { get; init; } = [];
    public IReadOnlyList<Feature> Architecture { get; init; } = [];
    public IReadOnlyList<Screenshot> Gallery { get; init; } = [];
    public IReadOnlyList<Feature> AtAGlance { get; init; } = [];
    public DemoLogin? Demo { get; init; }
    public string? DemoNote { get; init; }
}

public enum ProjectKind { BusinessSystem, Api, Website }

public static class ProjectKindExtensions
{
    public static string Label(this ProjectKind kind) => kind switch
    {
        ProjectKind.BusinessSystem => "Business system",
        ProjectKind.Api => "API",
        _ => "Website",
    };
}

public sealed record SkillGroup(string Title, IReadOnlyList<string> Skills);

public sealed record Role(string Period, string Title, string Organisation, string Text);

public static class Profile
{
    public const string Name = "Tafadzwa Kahwai";
    public const string Title = "Systems Developer and Analyst";
    public const string Location = "Zimbabwe";
    public const string Email = "kahwaitafadzwa@gmail.com";
    public const string Phone = "+263 784 706 556";
    public const string PhoneHref = "tel:+263784706556";
    public const string WhatsApp = "https://api.whatsapp.com/send?phone=263784706556";
    public const string LinkedIn = "https://www.linkedin.com/in/tafadzwakahwai/";
    public const string LinkedInLabel = "linkedin.com/in/tafadzwakahwai";
    public const string GitHub = "https://github.com/tafadzwaonline";
    public const string GitHubLabel = "github.com/tafadzwaonline";
    public const string CvPath = "assets/files/Tafadzwa Kahwai.pdf";
    public const string CvFileName = "Tafadzwa Kahwai.pdf";

    private static readonly DateOnly CareerStart = new(2020, 3, 1);

    /// <summary>Whole years of professional experience, so the site never goes stale.</summary>
    public static int YearsOfExperience
    {
        get
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var years = today.Year - CareerStart.Year;
            return today < CareerStart.AddYears(years) ? years - 1 : years;
        }
    }

    public static readonly IReadOnlyList<Role> Experience =
    [
        new("Mar 2022 to now", "Senior Systems Analyst", "Comarsoft Solutions",
            "Leads development and maintenance of enterprise software: turning business requirements into specifications, designing interfaces, building and testing the full stack, deploying, and supporting systems in production."),
        new("Mar 2020 to Nov 2021", "Junior Software Developer and QA Tester", "Escrow Systems",
            "Built a USSD application for a Ugandan trading company and co-developed a loan-processing credit management system for a local bank. Moved a legacy USSD app's inline SQL into parameterised stored procedures, closing SQL injection holes and speeding up queries by about 30%. Led QA across 10+ web systems and supported the broker office system."),
        new("Feb 2018 to Feb 2022", "BSc Computer Science", "University of Zimbabwe",
            "Software engineering, databases, algorithms and systems analysis."),
    ];

    public static readonly IReadOnlyList<SkillGroup> Skills =
    [
        new("Languages", ["C#", "VB.NET", "SQL", "JavaScript", "TypeScript"]),
        new("Backend", [".NET / ASP.NET Core", "Entity Framework Core", "LINQ", "REST API design", "Hangfire", "Windows Services"]),
        new("Frontend and apps", ["Blazor Server and WebAssembly", ".NET MAUI", "ASP.NET MVC", "Razor Pages", "Web Forms", "Windows Forms", "React", "Responsive CSS"]),
        new("Data", ["SQL Server", "PostgreSQL", "MySQL", "SQLite and SQLCipher", "Stored procedures", "Database design", "Query tuning"]),
        new("AI", ["Semantic Kernel", "Model Context Protocol", "ML.NET", "Document extraction"]),
        new("Security and integration", ["ASP.NET Identity", "OAuth and Google sign-in", "JWT", "API keys", "ZIMRA FDMS", "Paynow", "WhatsApp messaging"]),
        new("Engineering", ["Systems analysis", "Clean architecture", "SOLID", "Unit and integration testing", "Code review", "Offline sync design"]),
        new("Delivery", ["Azure", "IIS", "CI/CD", "Git and GitHub", "Crystal Reports", "DevExpress", "Agile / Scrum"]),
    ];

    public static readonly IReadOnlyList<Project> Projects =
    [
        new()
        {
            Slug = "managefy",
            LegacyId = 9,
            Name = "Managefy",
            Kind = ProjectKind.BusinessSystem,
            Summary = "Invoicing, ZIMRA fiscalisation and finance software for Zimbabwean businesses, on the web and on an Android app that keeps working offline.",
            Image = "assets/projects/managefy/dashboard-live.png",
            ImageAlt = "Managefy dashboard with document totals, fiscalisation status and the live RBZ exchange rate",
            Overview =
            [
                "Managefy runs the paperwork of a Zimbabwean business: customers, quotations, proformas, invoices, receipts and statements, purchase and sale orders, income, expenses and the books behind them. It works in USD, ZWG or both, and keeps each currency separate in every report so totals are never mixed.",
                "It connects to ZIMRA's Fiscal Device Gateway as a virtual fiscal device. Invoices, credit notes and debit notes are signed and submitted as they are issued and stamped with a verification code and QR. Fiscal days, X and Z reports and recovery of interrupted submissions are handled from the same screens.",
                "Around the paperwork sit the tools a business uses every day: purchase and sale orders, messaging by email, SMS and WhatsApp, folders for every file it keeps, accounting reports for its accountant, and a dashboard that shows the current RBZ interbank rate. Every account sees only its own data, and important changes are recorded in an audit trail.",
                "The Android app, built with .NET MAUI, mirrors the web workflows for receipts, invoices, quotations, customers and finances. Data is kept in an SQLCipher-encrypted database on the phone, changes queue with idempotent operation keys, and everything syncs through the Ledger API when the connection returns. Conflicts go to a sync centre for review instead of being silently overwritten.",
            ],
            Features =
            [
                new("Billing", "Quotations become proformas and invoices in one step. Receipts settle invoices, including part payments, and customer statements show what is owed. Documents print to A4 or 80 mm, export to PDF and Excel, and go out by email or WhatsApp."),
                new("ZIMRA fiscalisation", "Real-time submission to FDMS, a searchable HS code catalogue, fiscal day open and close, X and Z reports, and QR verification codes customers can check with ZIMRA."),
                new("Finance and accounting", "Income and expenses with categories, budgets and savings goals, ledger books, journals, general ledger, trial balance, income statement and balance sheet."),
                new("Analytics and board reports", "Executive overview, customer rankings, receivables ageing and collections, with frozen board-report snapshots exported to PDF, PowerPoint, Excel or CSV."),
                new("Offline Android app", "Encrypted local storage, offline unlock for seven days after an online sign-in, a durable sync queue with retries, conflict review, local PDF printing and in-app updates."),
                new("Orders, messaging and files", "Purchase and sale orders, documents and reminders sent by email, SMS or WhatsApp, and organised folders for contracts, statements and supporting documents."),
            ],
            Architecture =
            [
                new("Web application", "ASP.NET Core and Blazor on .NET 10 with Radzen components, ASP.NET Identity with Google sign-in, and Entity Framework Core on SQL Server."),
                new("Ledger API", "REST API for the mobile app with bearer and refresh tokens, Swagger documentation and replay-safe sync receipts so a retried request never creates a duplicate."),
                new("Background work", "Hangfire runs fiscal device checks, scheduled jobs and outgoing messages, with its dashboard restricted to the platform owner."),
                new("Documents", "PDFsharp and MigraDoc render documents, QRCoder produces fiscal QR codes and EPPlus handles Excel import and export."),
                new("Mobile", ".NET MAUI for Android and Windows, SQLite encrypted with SQLCipher, and a shared protocol library used by both the app and the API."),
                new("Marketing site", "A Blazor WebAssembly progressive web app that loads offline after the first visit."),
                new("Quality and release", "xUnit suites for fiscal rules, analytics, the mobile API and offline sync, browser smoke tests, and scripted releases that review migrations and check server readiness."),
            ],
            Gallery =
            [
                new("assets/projects/managefy/dashboard-live.png", "Managefy dashboard", "Dashboard with document totals, fiscalisation status and the live RBZ interbank rate."),
                new("assets/projects/managefy/invoices.png", "Managefy invoice list", "Invoices with search, filters, CSV export and import from a quotation."),
                new("assets/projects/managefy/receipt.png", "Managefy receipt details", "A posted receipt and the invoice it settles."),
                new("assets/projects/managefy/dark-theme.png", "Managefy in dark theme", "The same workflows in the dark theme."),
                new("assets/projects/managefy/mobile.png", "Managefy on a phone-width screen", "Invoices, new invoice, new receipt and the dashboard at phone width."),
            ],
            AtAGlance =
            [
                new("Platforms", "Web, Android and Windows"),
                new("Currencies", "USD and ZWG"),
                new("Compliance", "ZIMRA FDMS virtual fiscal device"),
                new("Status", "In production"),
            ],
            Stack =
            [
                "C#", ".NET 10", "ASP.NET Core", "Blazor", "Radzen Blazor", "Entity Framework Core", "SQL Server",
                "ASP.NET Identity", "Google sign-in", "Hangfire", "REST API", "Swagger / OpenAPI", ".NET MAUI",
                "SQLite and SQLCipher", "PDFsharp / MigraDoc", "QRCoder", "EPPlus", "WhatsApp messaging", "xUnit",
            ],
            Links =
            [
                new("Open Managefy", "https://tafadzwakahwai.ddns.net/Manage/Account/Login", IsPrimary: true),
                new("Create an account", "https://tafadzwakahwai.ddns.net/Manage/Account/Register"),
            ],
        },
        new()
        {
            Slug = "rbz-exchange-rate-api",
            LegacyId = 10,
            Name = "RBZ Exchange Rate API",
            Kind = ProjectKind.Api,
            Summary = "Reads the Reserve Bank of Zimbabwe's daily rate PDFs and serves USD/ZWG and other rates as a cached, key-protected API with a live dashboard.",
            Image = "assets/png/zwg_exchange.png",
            ImageAlt = "ZWG exchange rate dashboard",
            Overview =
            [
                "The RBZ Exchange Rate API is a lightweight .NET 8 web API that extracts live exchange rates, such as USD/ZWG and other pairs, directly from the Reserve Bank of Zimbabwe's daily PDF publications.",
                "It downloads each day's PDF from its predictable URL, extracts the text with PdfPig and uses regular expressions to read the bid, ask and average rates. When the PDF is late or it is a holiday, the service falls back to an external exchange rate API so callers always get an answer.",
                "Responses are cached in memory to keep it fast and avoid hammering the official site. The API is protected with API keys, documented with Swagger, and comes with a responsive dashboard for viewing rates and refreshing the cache. Managefy's dashboard uses it to show the current interbank rate.",
            ],
            Stack = ["C#", ".NET 8", "ASP.NET Core Web API", "HttpClient", "PdfPig", "Regular expressions", "In-memory caching", "API key authentication", "Swagger / OpenAPI", "HTML, CSS and JavaScript", "IIS"],
            Links =
            [
                new("Open the dashboard", "https://tafadzwakahwai.ddns.net/RbzApi/", IsPrimary: true),
                new("Source on GitHub", "https://github.com/tafadzwaonline/RbzRateApi"),
            ],
        },
        new()
        {
            Slug = "zimra-tax-tables-api",
            LegacyId = 11,
            Name = "ZIMRA Tax Tables API",
            Kind = ProjectKind.Api,
            Summary = "Scrapes and parses ZIMRA's official PAYE tax tables for USD and ZWG into a durable, cached API, so payroll tools never need hand-maintained tables.",
            Image = "assets/png/zimra_taxtables.png",
            ImageAlt = "ZIMRA tax tables dashboard",
            Overview =
            [
                "The ZIMRA PAYE Tax Tables API is a .NET 8 web API that finds, downloads and parses the official Pay-As-You-Earn tax tables published by the Zimbabwe Revenue Authority.",
                "A background service scans ZIMRA's site for the USD and ZWG PDFs, extracts each page's text and uses whitespace-tolerant patterns and structure detection to split the brackets into daily, weekly, fortnightly, monthly and annual tables.",
                "A persistent disk cache restores the tables instantly on startup, and safety thresholds stop a bad scrape from replacing good data. The dashboard shows status badges and alerts when scraping fails, and the API shares its key-based security with the RBZ Exchange Rate API.",
            ],
            Stack = ["C#", ".NET 8", "ASP.NET Core Web API", "HttpClient", "PdfPig", "HtmlAgilityPack", "Regular expressions", "JSON disk cache", "API key authentication", "Swagger / OpenAPI", "HTML, CSS and JavaScript", "IIS"],
            Links =
            [
                new("Open the dashboard", "https://tafadzwakahwai.ddns.net/ZimraApi/", IsPrimary: true),
                new("Source on GitHub", "https://github.com/tafadzwaonline/RbzRateApi/tree/master/ZimraTaxTablesApi"),
            ],
        },
        new()
        {
            Slug = "salari",
            LegacyId = 6,
            Name = "Salari",
            Kind = ProjectKind.Website,
            Summary = "A net salary calculator for Zimbabwe that always uses the current PAYE bands by reading them from the ZIMRA Tax Tables API.",
            Image = "assets/png/salari.png",
            ImageAlt = "Salari net salary calculator",
            Overview =
            [
                "Salari is a net salary calculator built with Blazor Server. Enter a gross salary and it estimates take-home pay.",
                "Instead of keeping tax tables in code, it calls the ZIMRA Tax Tables API, which scrapes the official USD and ZWG PAYE tables from ZIMRA, parses them with PdfPig and caches them on disk. When ZIMRA publishes new tables, Salari picks them up without a release.",
            ],
            Stack = ["Blazor Server", ".NET 8", "C#", "ASP.NET Core Web API", "Entity Framework Core", "SQL Server", "PdfPig", "HtmlAgilityPack", "HttpClient", "Bootstrap 5"],
            Links = [new("Open Salari", "https://tafadzwakahwai.ddns.net/Salari/net-salary-calculator", IsPrimary: true)],
        },
        new()
        {
            Slug = "asset-management-system",
            LegacyId = 1,
            Name = "Asset Management System",
            Kind = ProjectKind.BusinessSystem,
            Summary = "Tracks an organisation's assets from purchase to disposal: inventories, assignments, lending, depreciation and reports, with a staff requisition portal.",
            Image = "assets/png/assethome.png",
            ImageAlt = "Asset Management System home screen",
            Overview =
            [
                "A web-based system, built with C# and ASP.NET Web Forms, for recording and managing an organisation's assets. It covers asset registers, stock takes, short and long-term assignment to staff, lending, depreciation and reporting.",
                "It includes a separate requisition portal where employees request assets, and it has been extended steadily since the first release with new features and cleaner, better-structured code.",
            ],
            Stack = ["C#", "ASP.NET Web Forms", ".NET Framework", "Web API (REST)", "SQL Server", "SAP Crystal Reports", "JavaScript", "Bootstrap 5", "HTML and CSS", "Git"],
            Demo = new("kahwaitafadzwa@gmail.com", "pass@123"),
            Links =
            [
                new("Open the system", "https://tafadzwakahwai.ddns.net/AssetManager/login", IsPrimary: true),
                new("Open the requisition portal", "https://tafadzwakahwai.ddns.net/AssetManagerPortal/login"),
            ],
        },
        new()
        {
            Slug = "pos-and-inventory",
            LegacyId = 2,
            Name = "POS and Inventory Management System",
            Kind = ProjectKind.BusinessSystem,
            Summary = "Point of sale and stock control with live stock levels, low-stock monitoring and detailed reports.",
            Image = "assets/png/phoenixhome.png",
            ImageAlt = "POS and Inventory Management System home screen",
            Overview =
            [
                "A point of sale and inventory system built with C# and ASP.NET Web Forms. It keeps stock levels current as sales and receipts happen, monitors stock against reorder levels and reduces manual errors.",
                "It includes detailed reporting and is still being extended with new features.",
            ],
            Stack = ["C#", "ASP.NET Web Forms", ".NET Framework", "SQL Server", "SAP Crystal Reports", "JavaScript", "Bootstrap 5", "HTML and CSS", "Git"],
            Demo = new("tafadzwa.kahwai", "pass@123"),
            Links = [new("Open the system", "https://tafadzwakahwai.ddns.net/pheonix/login", IsPrimary: true)],
        },
        new()
        {
            Slug = "myagc",
            LegacyId = 8,
            Name = "MyAGC",
            Kind = ProjectKind.BusinessSystem,
            Summary = "College admissions across Africa: students apply to many institutions at once, and licensed agents apply for them and earn commission.",
            Image = "assets/png/MyAGC.png",
            ImageAlt = "MyAGC application home screen",
            Overview =
            [
                "MyAGC, built with C# and ASP.NET Web Forms, streamlines college admissions for students across Africa. Undergraduate and postgraduate applicants can apply to several colleges, universities and community colleges with open programmes.",
                "Consultants and licensed agents can apply on behalf of students and earn commission through a points system, paid through Paynow. The platform also includes a tracking module for sending and receiving goods.",
            ],
            Stack = ["C#", "ASP.NET Web Forms", ".NET Framework", "Web API (REST)", "SQL Server", "Paynow", "SAP Crystal Reports", "JavaScript", "Bootstrap 5", "HTML and CSS", "Git"],
            DemoNote = "Create your own account to try it.",
            Links = [new("Open MyAGC", "https://tafadzwakahwai.ddns.net/MyAGC/login", IsPrimary: true)],
        },
        new()
        {
            Slug = "portfolio",
            LegacyId = 5,
            Name = "This portfolio",
            Kind = ProjectKind.Website,
            Summary = "A Blazor WebAssembly progressive web app that installs like an app and works offline after the first visit.",
            Image = "assets/projects/portfolio/home.png",
            ImageAlt = "Portfolio home page in dark theme, with the career summary styled as a fiscal receipt",
            Overview =
            [
                "This site is a standalone Blazor WebAssembly app on .NET 10. A service worker caches the app, fonts, images and CV on the first visit, so every page and the CV download keep working without a connection. Live demos still need the internet.",
                "Project content lives in one typed C# catalogue that drives the home page, project list and case studies. Fonts are self-hosted, there are no third-party scripts in the critical path, and it follows the system light or dark setting.",
            ],
            Stack = ["C#", ".NET 10", "Blazor WebAssembly", "Progressive web app", "Service worker", "CSS"],
            Links =
            [
                new("Source on GitHub", "https://github.com/tafadzwaonline/TafadzwaPortfolio", IsPrimary: true),
            ],
        },
    ];

    public static Project? FindProject(string slug) =>
        Projects.FirstOrDefault(p => string.Equals(p.Slug, slug, StringComparison.OrdinalIgnoreCase));

    public static Project? FindLegacyProject(int id) => Projects.FirstOrDefault(p => p.LegacyId == id);

    /// <summary>Projects that have something live to open.</summary>
    public static int LiveSystemCount => Projects.Count(p => p.Links.Any(l => l.Url.StartsWith("https://tafadzwakahwai", StringComparison.Ordinal)));
}
