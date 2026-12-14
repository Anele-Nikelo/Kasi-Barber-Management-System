# 💈 Kasi Barber – Barber Shop Management System

**Look Sharp. Feel Confident.**

Kasi Barber is a web-based Barber Shop Management System developed using C#, ASP.NET Core MVC and Microsoft SQL Server. The system is designed to simplify barbershop operations by allowing clients to book appointments online while providing administrators with tools to manage daily business activities.

The main goal of this project is to reduce long queues, minimise waiting times and improve appointment scheduling and overall customer experience.

## 🚀 Features

### Customer-Facing Website
- Modern and responsive landing page.
- Online client registration and login.
- Online appointment booking.
- Service selection.
- Barber selection.
- Appointment scheduling.
- Haircut showcase gallery.
- Client information management.

### Admin Dashboard
- Dashboard with business statistics.
- Appointment management.
- Calendar-based appointment scheduling.
- Barber management.
- Service management.
- Client management.
- Appointment status tracking.
- Revenue statistics and reporting.
- Administrative login and access control.

### Appointment Scheduling
- Calendar-based booking management.
- 30-minute appointment intervals.
- Operating hours from 08:00 to 18:00.
- Sunday appointments disabled because the shop is closed.
- Appointment status management, including Completed and Cancelled.

## 🛠️ Technology Stack

| Technology | Purpose |
|---|---|
| C# | Backend programming |
| ASP.NET Core MVC | Web application framework |
| Microsoft SQL Server | Database management |
| Dapper | Data access and database operations |
| SQL Server Stored Procedures | Database communication |
| HTML5 | Website structure |
| CSS3 | Styling and layout |
| JavaScript | Client-side functionality |
| Bootstrap | Responsive user interface |
| Git / GitHub | Version control |

## 🏗️ Application Architecture

The application follows a separation-of-concerns approach to keep the code organised and maintainable.

- **Presentation Layer:** Handles the user interface and user interactions.
- **Business Logic Layer:** Handles application rules and processing.
- **Data Access Layer:** Manages database communication using Dapper and SQL Server stored procedures.

## 📸 Screenshots and Demo

A demonstration of the system is available below:

- **Live Demo:** [Insert your live application link]
- **Demo Video:** [Insert your video link]

*Screenshots of the customer website and admin dashboard can be added here.*

## ⚙️ Installation and Setup

Follow these steps to run the project locally.

### Prerequisites

Make sure you have the following installed:

- Visual Studio 2022 or later.
- .NET SDK compatible with the project.
- Microsoft SQL Server.
- SQL Server Management Studio (SSMS).
- Git.

### 1. Clone the Repository

```bash
git clone https://github.com/Anele-Nikelo/KasiBarber.git
```

### 2. Open the Project

- Navigate to the cloned project folder.
- Open the solution file (`.sln`) in Visual Studio.
- Restore the NuGet packages.

### 3. Configure the Database

- Open SQL Server Management Studio.
- Create your database.
- Execute the project's SQL database scripts and stored procedures.
- Ensure the database objects required by the application are available.

### 4. Configure the Connection String

Open `appsettings.json` and configure your SQL Server connection string:

```json
{
  "ConnectionStrings": {
    "conn": "Server=YOUR_SERVER_NAME;Database=KasiBarberDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Replace `YOUR_SERVER_NAME` with your SQL Server instance name.

**Security:** Never upload real database passwords, private connection strings or other sensitive credentials to GitHub.

### 5. Run the Application

- Build the solution in Visual Studio.
- Resolve any missing dependencies if necessary.
- Press `F5` or click **Run** to launch the application.

## 🎯 Project Objectives

The project was developed to demonstrate practical skills in:

- Full-stack web application development.
- Object-oriented programming with C#.
- Database design and SQL Server development.
- Stored procedure implementation.
- CRUD operations.
- Appointment scheduling and management.
- Application architecture and separation of concerns.
- Form validation and troubleshooting.
- Building responsive user interfaces.

## 📚 What I Learned

Developing Kasi Barber helped me strengthen my understanding of full-stack software development and the process of turning a real-world business problem into a working software solution.

Throughout the project, I improved my skills in C#, ASP.NET Core MVC, Dapper, SQL Server, JavaScript and responsive web design. I also gained valuable experience in database communication, application architecture, debugging, validation and implementing business requirements.

## 🔮 Future Improvements

Potential enhancements include:
- Online payment integration.
- Automated appointment reminders.
- Email and SMS notifications.
- Additional business analytics.
- Improved appointment availability management.

## 👨‍💻 Developer

**Anele Nikelo**

Software Developer | Information Technology Graduate

- GitHub: [Anele-Nikelo](https://github.com/Anele-Nikelo)
- LinkedIn: [Anele Nikelo](https://linkedin.com/in/anele-nikelo)

---

⭐ If you find this project interesting, feel free to explore the repository and share your feedback!

**Kasi Barber – Look Sharp. Feel Confident.**
