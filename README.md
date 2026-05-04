# 🚀 Android-to-.NET REST API Integration

A robust Full-Stack implementation showcasing a seamless connection between an **Android Frontend** and a **.NET Backend**. This project demonstrates complete CRUD (Create, Read, Update, Delete) operations with real-time data hosting.

---

## 🛠️ Technology Stack

| Layer | Technology |
| :--- | :--- |
| **Mobile Frontend** | Android (Java) |
| **Networking** | Retrofit 2 & GSON |
| **Backend API** | ASP.NET Core Web API |
| **Hosting** | Monster ASP.NET |
| **Architecture** | RESTful Services |

---

## 🌟 Key Features

*   **Real-time Data Sync:** Fully integrated with a live hosted backend on Monster ASP.NET.
*   **Dynamic UI:** Uses `RecyclerView` and `useradapter` to display data smoothly.
*   **Full CRUD Support:**
    *   **Create:** Add new users via custom dialogs.
    *   **Read:** Fetch all user posts using the `allposts` endpoint.
    *   **Update:** Edit existing user details with `PATCH` requests.
    *   **Delete:** Remove records with a confirmation prompt.

---

## 📸 Project Architecture & Implementation

### 1. Backend Development (.NET)
The backend is built with **UserControllers** to handle HTTP requests.
*   **Source Reference:** See `Screenshot 2026-05-04 183035.png` for Controller logic.
*   **Data Models:** Uses `ReponseModal` for consistent API feedback.

### 2. API Endpoints
The following endpoints were developed and tested:
*   `GET /allposts` - Retrieves all user data.
*   `POST /post` - Inserts new records.
*   `PATCH /updateuser` - Modifies user info.
*   `DELETE /deletepost/{id}` - Deletes a specific entry.

### 3. Android Integration (Retrofit)
*   **API Controller:** Centralized `apicontroller` using the Singleton pattern to manage the `BASE_URL`.
*   **Service Interface:** Defines the `myapi` interface for Retrofit mapping.
*   **UI Implementation:** Managed within `MainActivity` and `useradapter` for responsive user interaction.

---

## 🚀 Deployment
The API is live and accessible at:
`https://androidtestingapi.runasp.net/api/User/`

---

## 👨‍💻 Author
**Ankul Singh**
*   Junior Associate Developer at DigiCoders Technologies Private Limited
*   Passionate about Android Development, Flutter, and Full-Stack Engineering

---

### 📝 Usage
To test this project locally:
1. Clone the repository.
2. Open the Backend in Visual Studio and run the .NET project.
3. Update the `BASE_URL` in the Android `apicontroller.java` to point to your local or hosted server.
4. Run the Android app in Android Studio.

*If you find this project helpful, please give it a ⭐!*
