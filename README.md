# Order & Stock Microservices

## Overview
This project is developed using ASP.NET Core Web API following Microservices Architecture principles.  
The application consists of two independent services:

- Product Service
- Order Service

The main objective of this project is to manage products, stock quantities, and order processing with proper inter-service communication.

---

# Project Architecture

The project follows a clean layered architecture with:

- Controllers
- Services
- Repositories
- DTOs
- Entities

Each microservice is developed independently and communicates through REST APIs.

---

# Services

## 1. Product Service

The Product Service is responsible for managing product-related operations.

### Features
- Create Product
- Update Product
- Delete Product
- Get Product By Id
- Get All Products
- Pagination Support
- Logging Management
- Global Exception Handling

### Product Fields
- ProductId
- Name
- Price
- StockQty

---

## 2. Order Service

The Order Service is responsible for managing customer orders.

### Features
- Create Order
- Validate Product Stock
- Prevent Orders if Stock is Insufficient
- Reduce Stock After Successful Order
- Proper Error Handling
- Logging Management
- Global Exception Handling

### Order Fields
- OrderId
- ProductId
- Quantity
- OrderStatus

---

# Business Rules

The following business rules are implemented:

- Order quantity must not exceed available stock
- Stock updates must happen atomically
- Proper error responses are returned
- Order Service must not access Product Database directly
- Product validation is done through Product Service APIs

---

# Technologies Used

- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Serilog
- REST APIs
- Microservices Architecture

---

# Logging

Serilog is used for file-based logging.

Logs are stored inside:

```bash
Logs/log.txt
