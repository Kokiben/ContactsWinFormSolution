# Contacts Solution

A **desktop application** with a **3-tier architecture** for managing contacts.  
The application provides a user-friendly interface to add, edit, delete, and view contacts, including saving a contact image.

## Project Structure

- **Presentation Layer**  
  Desktop UI for interacting with contacts (Add, Edit, Delete, View All, with contact image).

- **ContactData**  
  Handles data access and communication with the SQL Server database.

- **BusinessContactLayer**  
  Contains the business rules and logic for managing contacts.

## Features

- ➕ **Add New Contact (with image)**  
- ✏️ **Edit / Update Contact**  
- ❌ **Delete Contact**  
- 📋 **View All Contacts**  

- Desktop UI with intuitive forms and image support  
- Clear separation of concerns using 3-tier architecture  
- Scalable and easy to maintain  

## Technologies

- C# (.NET Windows Forms)  
- SQL Server  

## How to Run

1. Open the solution file (`.sln`) in **Visual Studio**.  
2. Update the connection string in `DataAccessSettings.cs` to match your SQL Server configuration.  
3. Build and run the project.  
4. Use the forms to manage contacts and save images directly from the desktop UI.  

## License

This project is licensed under the MIT License.
