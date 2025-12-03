# Clinic Management System  
A Windows Forms application built with **C#** and **MSSQL**, designed to manage essential clinical operations such as patient registration, doctor management, appointments, and administrative tasks.

This project simulates a simplified hospital/clinic workflow and demonstrates the use of WinForms UI, ADO.NET, and SQL-based data operations.

---

## 🏥 Features

### 👨‍⚕️ Doctor Module
- Doctor login
- Edit doctor information
- View appointment list
- Announcement panel for doctors

### 👩‍💼 Secretary Module
- Secretary login
- Add / update doctors
- Add / update medical branches
- Create announcements
- Register new patients

### 🧑 Patient Module
- Patient registration
- Patient login
- Create appointments
- View appointment details

---

## 🗄️ Technologies Used
- **C# (.NET Framework 4.7.2)**
- **Windows Forms**
- **MSSQL**
- **ADO.NET**
- Resource-based WinForms UI (Designer files, resx)

---

## 📂 Project Structure

- `anagiris` → Main login screen  
- `hastagiris`, `hastaislem`, `yenikayit` → Patient management  
- `doktorpaneli`, `doktorbilgiduzenle`, `doktorislem` → Doctor management  
- `sekretergiris`, `sekreterislem` → Secretary operations  
- `veritabani.cs` → Database connectivity & core CRUD functions  
- `randevu listesi` → Appointment list form  

---

## ▶️ How to Run the Project

1. Open the solution in **Visual Studio**.  
2. Update the SQL connection string inside `veritabani.cs` to match your local SQL Server instance.  
3. Run the project in **Debug** or **Release** mode.  

The project includes a pre-compiled `.exe` under the `bin/` folder for quick testing.

---

## 📌 Notes

This project was originally developed during the developer's training period and represents a practical example of a **real-world domain application** (healthcare).  
It models basic clinic operations using WinForms and relational database logic.

---

## 📧 Contact

**Mustafa Tekpınar**  
GitHub: https://github.com/mustafatekpinar  
LinkedIn: www.linkedin.com/in/mustafa-tekpinar  

