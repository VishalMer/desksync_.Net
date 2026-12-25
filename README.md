<div align="center">

# 🎧 DeskSync
### Enterprise IT Helpdesk & Support Ticketing System

*Streamline IT support, empower agents, and resolve tickets faster—all in one clean workspace.*

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![ASP.NET Web Forms](https://img.shields.io/badge/ASP.NET-Web%20Forms-0078D4?style=for-the-badge&logo=microsoft&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-LocalDB-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Crystal Reports](https://img.shields.io/badge/SAP-Crystal%20Reports-0FAAFF?style=for-the-badge&logo=sap&logoColor=white)

[✨ Features](#-key-features) • [🔐 Role Access](#-role-permissions-matrix) • [🚀 Quick Start](#-quick-start) • [📂 Structure](#-project-structure)

</div>

---

## 💡 Why DeskSync?

Managing IT issues over scattered emails is chaotic. **DeskSync** brings structure to IT support with a clean, responsive dashboard, strict **Role-Based Access Control (RBAC)**, a self-service **Knowledge Base**, and one-click **PDF Reporting** via SAP Crystal Reports.

---

## ✨ Key Features

- 🎫 **End-to-End Ticketing** — Raise tickets with categories, priorities, and image attachments (`.png`/`.jpg`), then track every reply in a clean thread.
- 🛡️ **Role-Based Access Control (RBAC)** — Tailored views and permissions for **Users**, **Agents**, and **Admins** powered by ASP.NET Sessions.
- ⚡ **Agent Support Queue** — Dedicated **Agent Board** for instant status updates (*Open* → *In Progress* → *Resolved*).
- 📚 **Self-Service Knowledge Base** — Categorized help articles (*Network & VPN*, *Software*, *Hardware*, *Access*) to deflect repeat tickets.
- 🔔 **Notification Center** — Real-time user alerts with one-click *Mark all as read*.
- 📊 **Crystal Reports PDF Export** — Generate and download formatted helpdesk reports (`Tickets_Report.pdf`) straight from the Dashboard.
- 🧩 **Master Page Architecture** — Unified responsive sidebar and topbar layout across the entire app via `Site1.Master`.

---

## 🔐 Role Permissions Matrix

| Feature / Module | 👤 User | 🛠️ Agent | 👑 Admin |
| :--- | :---: | :---: | :---: |
| **Dashboard KPIs & Recent Tickets** | 🔒 Own Only | ✅ All | ✅ All |
| **Create Ticket & Post Replies** | ✅ | ✅ | ✅ |
| **View / Delete Tickets** | 🔒 Own Only | ✅ All | ✅ All |
| **Update Ticket Status** | ❌ | ✅ | ✅ |
| **Agent Board Queue** | ❌ | ✅ | ✅ |
| **Knowledge Base & Notifications** | ✅ | ✅ | ✅ |
| **Manage Users & Ticket Categories** | ❌ | ❌ | ✅ |
| **Export Crystal Report (PDF)** | ✅ | ✅ | ✅ |

---

## 🛠️ Tech Stack

| Layer | Technology |
| :--- | :--- |
| **Framework** | ASP.NET Web Forms (.NET Framework 4.7.2) |
| **Backend** | C# (Code-Behind + Centralized `desksync_bl.cs` Business Logic) |
| **Data Access** | ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataAdapter`, `DataSet`) |
| **Database** | Microsoft SQL Server LocalDB (`App_Data/desksync_db.mdf`) |
| **Reporting** | SAP Crystal Reports for Visual Studio (SP40) |
| **Frontend** | HTML5, Modular CSS3, Vanilla JavaScript |

---

## 📂 Project Structure

<details>
<summary><b>Click to expand folder tree</b></summary>

```text
desksync/
├── App_Data/
│   └── desksync_db.mdf             # SQL Server LocalDB database
├── Admin/
│   ├── AdminSettings.aspx          # Manage ticket categories
│   └── Users.aspx                  # User & agent CRUD management
├── Agent/
│   └── AgentBoard.aspx             # Agent support queue & quick actions
├── User/
│   ├── CreateTicket.aspx           # Raise a new support ticket + attachment
│   ├── KnowledgeBase.aspx          # Help articles & publishing
│   ├── Notifications.aspx          # User notification center
│   ├── Settings.aspx               # Profile & password management
│   ├── TicketDetails.aspx          # Ticket thread, replies, & status controls
│   └── Tickets.aspx                # Filterable ticket directory
├── assets/
│   ├── css/                        # Modular stylesheets
│   └── js/app.js                   # Sidebar toggle, active nav, & toasts
├── uploads/
│   ├── avatars/                    # User profile avatars
│   └── attachments/                # Ticket file attachments
├── Dashboard.aspx                  # KPI summary, recent tickets, & PDF export
├── Login.aspx                      # Standalone authentication (Start Page)
├── Register.aspx                   # Standalone user registration
├── Site1.Master                    # Shared Master Page (Sidebar, Topbar, Auth)
├── desksync_bl.cs                  # Business Logic & DB operations
├── tickets.xml                     # Dynamic XML schema for Crystal Reports
├── Tickets_Report.rpt              # SAP Crystal Report template
└── Web.config                      # Connection string & app settings
```

</details>

---

## 🗄️ Database Schema

<details>
<summary><b>Click to view all 6 SQL tables</b></summary>

1. **`Users_tbl`** — `User_Id`, `Name`, `Email`, `Password`, `Role`, `Department`, `Avatar`, `Status`
2. **`Categories_tbl`** — `Cat_Id`, `Cat_Name`, `Cat_Description`
3. **`Tickets_tbl`** — `Ticket_Id`, `Ticket_User_Id`, `Ticket_Agent_Id`, `Ticket_Cat_Id`, `Subject`, `Description`, `Priority`, `Status`, `Attachment`, `Created_Date`
4. **`Comments_tbl`** — `Comment_Id`, `Comment_Ticket_Id`, `Comment_User_Id`, `Message`, `Created_Date`
5. **`KB_Articles_tbl`** — `Article_Id`, `Title`, `Category`, `Content`, `Created_Date`
6. **`Notifications_tbl`** — `Notif_Id`, `Notif_User_Id`, `Message`, `Is_Read`, `Created_Date`

</details>

---

## 🚀 Quick Start

### 1. Prerequisites
- **Visual Studio** (*ASP.NET and web development* workload)
- **.NET Framework 4.7.2** & **SQL Server Express LocalDB**
- **SAP Crystal Reports for Visual Studio** (`CRforVS6413SP40_0-80007712.exe`)

### 2. Run Locally
1. **Install Crystal Reports** *(close Visual Studio before running the installer)*.
2. **Open** the `desksync` solution in Visual Studio.
3. **Check `Web.config`** to ensure the `db` connection string points to your LocalDB file:
   ```xml
   <connectionStrings>
     <add name="db"
          connectionString="Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\desksync_db.mdf;Integrated Security=True;Pooling=false;"
          providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```
4. Right-click **`Login.aspx`** → **Set As Start Page**.
5. Press **`Ctrl + Shift + B`** to build, then **`F5`** to launch!

---

## 🔑 Default Credentials

> **Admin Login**
> - **Email:** `admin@desksync.com`
> - **Password:** `admin123`
>
> *Additional Agent and User accounts can be created anytime via `Admin/Users.aspx` or `Register.aspx`.*

---

<div align="center">
  <sub>Built with ❤️ using ASP.NET Web Forms & SAP Crystal Reports</sub>
</div>