# Mars Colonization Database Management System

A comprehensive Windows Forms application for managing Mars colonization operations, developed for Database Design and Development coursework (E121495). This system manages all aspects of Mars colonization including astronauts, colonists, housing, jobs, trips, and administrative operations.

## Features

### 👨‍🚀 Astronaut Management
- **Astronaut Registration**: Add and manage astronaut profiles
- **E-Jet Assignments**: Assign astronauts to space vessels
- **Mission Tracking**: Monitor astronaut assignments and missions
- **Qualification Management**: Track astronaut skills and certifications

### 🏘️ Colonist Management
- **Colonist Registration**: Comprehensive colonist profile management
- **House Assignments**: Allocate housing to colonists
- **Job Assignments**: Assign roles and responsibilities
- **Trip Assignments**: Coordinate colonist transportation
- **Dependent Management**: Handle family members and dependents

### 🏠 Infrastructure Management
- **Housing System**: Manage residential units and facilities
- **Job Categories**: Define and manage employment opportunities
- **Transportation**: Coordinate E-Jets and space travel
- **Trip Planning**: Schedule and organize colonization trips

### 📊 Administrative Features
- **Admin Dashboard**: Comprehensive system overview
- **Reporting System**: Generate detailed reports and analytics
- **Data Management**: CRUD operations for all entities
- **Database Backup**: Built-in backup and restore functionality

## Technology Stack

- **Framework**: .NET Framework 4.7.2
- **UI**: Windows Forms
- **Language**: C#
- **Database**: SQL Server
- **Data Access**: ADO.NET
- **Architecture**: Layered architecture with separation of concerns

## Project Structure

```
mars-colonization-db/
├── MainForm.cs              # Main application entry point
├── AdminForm.cs             # Administrative interface
├── DatabaseConnection.cs   # Database connectivity layer
├── AstronautForm.cs         # Astronaut management
├── ColonistForm.cs          # Colonist management
├── DependentForm.cs         # Dependent management
├── HouseForm.cs             # Housing management
├── JobForm.cs               # Job management
├── EJetForm.cs              # Space vessel management
├── TripForm.cs              # Trip coordination
├── ReportsForm.cs           # Reporting system
├── AstronautEJetAssignmentForm.cs    # Astronaut assignments
├── ColonistHouseAssignmentForm.cs    # Housing assignments
├── ColonistJobAssignmentForm.cs      # Job assignments
├── ColonistTripAssignmentForm.cs     # Trip assignments
├── MarsColonizationDB.bak   # Database backup
├── Program.cs               # Application startup
└── App.config               # Application configuration
```

## Installation

### Prerequisites
- Windows 10 or later
- .NET Framework 4.7.2 or higher
- SQL Server 2016 or later (Express edition supported)
- Visual Studio 2019 or later (for development)

### Setup Instructions

1. **Clone the repository**
   ```bash
   git clone https://github.com/hammadhrilwan/mars-colonization-db.git
   cd mars-colonization-db
   ```

2. **Database Setup**
   - Install SQL Server (Express edition is sufficient)
   - Restore the `MarsColonizationDB.bak` file to your SQL Server instance
   - Update connection string in `App.config` if necessary

3. **Build and Run**
   - Open `MarsColonization.sln` in Visual Studio
   - Build the solution (Ctrl+Shift+B)
   - Run the application (F5)

## Database Schema

### Core Tables
- **Astronauts**: Astronaut profiles and qualifications
- **Colonists**: Colonist information and status
- **Dependents**: Family members and dependent data
- **Houses**: Residential units and facilities
- **Jobs**: Employment opportunities and roles
- **EJets**: Space vessels and transportation
- **Trips**: Colonization missions and schedules

### Relationship Tables
- **AstronautEJetAssignments**: Astronaut-vessel relationships
- **ColonistHouseAssignments**: Housing allocations
- **ColonistJobAssignments**: Job assignments
- **ColonistTripAssignments**: Trip participation

## Key Features in Detail

### Multi-Form Architecture
- **Modular Design**: Separate forms for each major function
- **Data Integrity**: Consistent validation across all forms
- **User-Friendly Interface**: Intuitive navigation and workflows

### Assignment Management
- **Dynamic Assignments**: Real-time assignment tracking
- **Conflict Resolution**: Prevent double-bookings and conflicts
- **Historical Tracking**: Maintain assignment history

### Reporting System
- **Comprehensive Reports**: Detailed analytics and summaries
- **Export Functionality**: Generate reports in multiple formats
- **Dashboard Metrics**: Key performance indicators

### Security Features
- **Admin Controls**: Restricted access to administrative functions
- **Data Validation**: Input validation and error handling
- **Audit Trail**: Track system changes and user actions

## Academic Context

This project was developed for:
- **Course**: E121495 - Database Design and Development
- **Institution**: ESOFT Metro Campus
- **Focus Areas**:
  - Database design principles
  - Normalization and relationships
  - Windows Forms development
  - Data access patterns
  - System architecture

## Learning Objectives Demonstrated

- **Database Design**: Proper normalization and relationship modeling
- **Application Architecture**: Layered design with separation of concerns
- **User Interface Design**: Professional Windows Forms interfaces
- **Data Management**: CRUD operations and data integrity
- **Reporting**: Business intelligence and analytics

## Development Patterns

- **Repository Pattern**: Data access abstraction
- **MVC Concepts**: Separation of presentation and business logic
- **Event-Driven Programming**: Windows Forms event handling
- **Error Handling**: Comprehensive exception management

## Future Enhancements

- Web-based interface for remote access
- Real-time communication systems
- Advanced reporting and analytics
- Mobile companion application
- Integration with space mission APIs
- Enhanced security and user management

## Testing

The application includes:
- **Unit Testing**: Core functionality validation
- **Integration Testing**: Database connectivity testing
- **User Acceptance Testing**: End-to-end workflow validation
- **Performance Testing**: Database query optimization

## Contributing

This is an academic project, but suggestions are welcome:

1. Fork the repository
2. Create a feature branch
3. Implement your changes
4. Test thoroughly
5. Submit a pull request

## License

This project is created for educational purposes as part of Database Design and Development coursework.

## Contact

**Hammadh Mohamed Rilwan**
- Email: hammadhrilwan@gmail.com
- Portfolio: [hammadhrilwan.github.io](https://hammadhrilwan.github.io)
- Course: E121495 - Database Design and Development
- Institution: ESOFT Metro Campus

## Acknowledgments

- Course instructors for database design guidance
- Classmates for collaborative learning
- Microsoft documentation for Windows Forms development

---

*Mars Colonization Database - Managing Humanity's Next Frontier*