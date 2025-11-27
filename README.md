# Stage Equipment Rental System

Professional stage equipment rental management system with React frontend and .NET backend.

## Features

- **Customer Management** - Registration, login, profile management
- **Product Catalog** - Browse equipment by categories (Sound, Lighting, Instruments, Stage)
- **Order Management** - Cart, checkout, order history
- **Admin Dashboard** - Manage products, customers, orders, and branches
- **Favorites System** - Save preferred equipment
- **Responsive Design** - Works on desktop and mobile

## Tech Stack

**Frontend:**
- React 18
- Redux Toolkit
- CSS3

**Backend:**
- .NET 7 Web API
- Entity Framework Core
- SQL Server

**Architecture:**
- 3-tier architecture (DAL, BL, API)
- RESTful API design

## Project Structure


Copy

Insert at cursor
markdown
├── ProjectMain/ # .NET Web API
├── Bl/ # Business Logic Layer
├── Dal/ # Data Access Layer
└── ProjectReact/ # React Frontend


## Getting Started

### Prerequisites
- .NET 7 SDK
- Node.js 16+
- SQL Server

### Installation

1. Clone the repository
```bash
git clone https://github.com/chani0343/stage-equipment-rental.git

Copy

Insert at cursor
Setup Backend

cd ProjectMain
dotnet restore
dotnet run

Copy

Insert at cursor
bash
Setup Frontend

cd ProjectReact
npm install
npm start

Copy

Insert at cursor
bash
API Endpoints
/api/products - Product management

/api/customers - Customer operations

/api/orders - Order processing

/api/categories - Equipment categories

License
This project is for educational purposes.
```




