# DpWordlProject

Visitor Entry Registration System (Frontend)

This project is a modern, fully responsive, single-page web application designed for quickly registering visitors entering a building or office.

🚀 About the Project

The application collects essential visitor data (ID, personal info, and visited team) and submits it to a Backend API to complete the check-in process. All React components, styling (Tailwind CSS), and logic reside within a single .jsx file, utilizing a Single-File Component architecture.

⚙️ Technologies Used

React: Main library for the user interface.

Tailwind CSS: Utility-first CSS for rapid and responsive design.

Context API & Hooks: Manages application state (data, steps, API status).

ES6+ JavaScript: Modern language features.

🏗️ Setup and Execution

The project runs within a standard React development environment.

1. File Structure

All core code is located in the BuildingEntry.Frontend/src/App.jsx file.

2. Dependencies (Packages)

Dependencies (including react, react-dom, and Tailwind CSS) are loaded via CDN, eliminating the need for Node.js package installation. A React Development Environment is still required to serve the app.

3. Local Development

To run the project locally:

Place App.jsx as your main component.

Start your project:
Change directory  to VisitorEntranceUI 
npm install
npm run dev 



4. API Integration Note

The application communicates with the Backend API at the base URL below. Ensure this address points to your running server (likely .NET Core). It utilizes the /api/teams endpoint for team data and /api/visitorentry/checkin to finalize registration.
Swagger integrated.
const API_BASE_URL = 'https://localhost:44309/api'; 

💾 Backend and Data Persistence

The Check-In data persistence is handled by a separate .NET Core Backend API.

Database: PostgreSQL 

ORM (Object-Relational Mapper): Entity Framework Core (EF Core).
 

📐 Form Flow

The application uses a streamlined 5-step flow for data input:

Entrance ID: Unique visit identifier input.

Personal Details: Name, email, and company name.

Team and Rules: Team selection and security rules acceptance.

Review and Register: Final verification and Check-In initiation.

Success Summary: Registration confirmation screen.