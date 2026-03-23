# Equipment Rental Service

## Project Overview
This project is a C# console application that simulates a university equipment rental service.
It allows students and employees to rent equipment such as laptops, projectors, and cameras.

The system supports:
- user registration
- equipment registration
- rental creation
- equipment return
- late return penalty calculation
- reporting of users, equipment, and rentals

## Object-Oriented Design
The solution is designed using object-oriented principles.

### Classes and Responsibilities
- **User**: abstract base class for all users.
- **Student**: inherits from User and has a rental limit of 2.
- **Employee**: inherits from User and has a rental limit of 5.
- **Equipment**: abstract base class for all equipment items.
- **Laptop**: equipment type with operating system information.
- **Projector**: equipment type with lumens information.
- **Camera**: equipment type with resolution information.
- **Rental**: represents one rental transaction.
- **EquipmentRentalManager**: manages all business logic for users, equipment, rentals, and returns.
- **PenaltyCalculator**: calculates late return penalties.

### Cohesion
Each class has a single clear responsibility:
- model classes represent domain entities
- the manager handles business rules
- the utility class handles penalty calculation

This improves readability and maintainability.

### Coupling
The classes are separated by purpose, reducing unnecessary dependencies.
For example:
- `PenaltyCalculator` is independent from the manager
- `User` and `Equipment` use inheritance for extensibility
- `EquipmentRentalManager` coordinates operations without mixing UI code into domain classes

This keeps coupling low and makes the system easier to extend.

### Encapsulation
Important properties such as equipment availability and rental return date are protected through methods or private setters.

## Implemented Business Rules
- A student can rent up to **2** items.
- An employee can rent up to **5** items.
- Equipment must be available to be rented.
- Returned equipment becomes available again.
- Late returns generate a penalty of **5 euros per late day**.

## Example Scenario
The program demonstrates:
- creation of students and employees
- creation of different equipment types
- successful rentals
- an invalid rental attempt for unavailable equipment
- return of equipment
- penalty calculation for a late return
- final reporting of the system state

## How to Run
Open a terminal in the project folder and run:

dotnet run

## Repository Requirements
This repository is public and prepared for submission as required in the tutorial instructions.
