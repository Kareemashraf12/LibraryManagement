Library Management System

Library Management System is a web application built using ASP.NET Core MVC.
The system is designed to manage customers, products, debts, and transactions in a clear and organized way, with support for soft delete and permanent delete.

Project Overview

This project helps small libraries or stores manage their daily operations by tracking customers, product inventory, and financial transactions.
It focuses on simplicity, clean logic, and real-world business rules.

Main Features
Customers Management

Add new customers with optional profile image

Track customer debts accurately

Increase or decrease debt with full transaction history

Automatic archive when customer debt becomes zero

Restore archived customers when debt becomes greater than zero

Soft delete (archive) customers

Permanent delete customers including all related transactions

View detailed customer information and transaction history

Products Management

Add, edit, and view products

Prevent duplicate products based on name and category

Manage product quantity by increasing or decreasing stock

Soft delete products (archive)

Restore deleted products only if quantity is greater than zero

Permanently delete products from the deleted list

Deletion System

Soft delete keeps data in the database and hides it from active lists

Permanent delete removes data completely from the database

Customer permanent delete also removes all related transactions

Technologies Used

ASP.NET Core MVC

Entity Framework Core

SQL Server

Razor Pages

LINQ

Bootstrap

Project Structure

LibraryManagement
Controllers
CustomersController
ProductsController

Models
Customer
Product
CustomerTransaction

ViewModels
CustomerDetailsViewModel
CustomerTransactionsViewModel

Views
Customers
Products
Shared

wwwroot
images

LibraryContext

How to Run the Project

Clone the repository from GitHub

Open the project in Visual Studio

Update the database connection string in appsettings.json

Apply database migrations

Run the application
