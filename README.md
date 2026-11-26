# StudentAttendanceSystem
# Student Attendance Management System

A role-based web application built with **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core**, and **SQL Server LocalDB** to replace manual attendance registers for **Class 5EC3** (B.Tech Computer Engineering, Semester 5 — Marwadi University).

## Features

- **Role-Based Session Authentication (`HttpContext.Session`):**
  - **Faculty:** View attendance summary across all or individual subjects, mark/update daily attendance, and enroll new students.
  - **Student:** Log in using Enrollment Number to view personal overall and subject-wise attendance.
- **Duplicate Prevention (Two-Level):**
  - Application-level upsert logic updates existing attendance records instead of creating duplicates for the same student, subject, and date.
  - Database-level unique composite index on `(StudentId, SubjectId, AttendanceDate)`.
- **Real-Time Percentage & Status Badges:**
  - Automatically calculates attended classes, total classes, and percentage (`Green ≥ 75%`, `Amber 50%–74.9%`, `Red < 50%`).
- **Validation:**
  - Client-side and server-side validation, including duplicate Enrollment Number checks.

## Tech Stack

- **Framework:** ASP.NET Core MVC (.NET 10)
- **Language:** C#, Razor Views (`.cshtml`), HTML5, CSS3, Bootstrap 5
- **ORM & Database:** Entity Framework Core 10.0.0 (Code-First), Microsoft SQL Server LocalDB (`StudentAttendanceDb`)
- **State Management:** `HttpContext.Session` with Distributed Memory Cache

## Demo Credentials

- **Faculty Login:**
  - **Username:** `faculty`
  - **Password:** `faculty123`
- **Student Login (Seeded Enrollment Numbers):**
  - `92400103438` — Amit Kumar
  - `92400103229` — Suresh Kumar
  - `92400103007` — Nirbhay Mishra

## How to Run Locally

1. **Clone the repository:**
   ```bash
   git clone [https://github.com/](https://github.com/)<your-username>/<your-repo-name>.git
   cd StudentAttendanceSystem
