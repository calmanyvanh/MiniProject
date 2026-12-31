# Flight Finder and Comparison System

A C# console-based application that allows users to search, compare, add, edit, and delete flight information. The system helps users find flights based on departure airport, destination airport, travel date, and optional maximum budget.

## Project Overview

- **Project Name:** Flight Finder and Comparison System
- **Language:** C#
- **Framework:** .NET 10
- **Application Type:** Console Application
- **Data Storage:** CSV file with mock flight data
- **Architecture:** Object-Oriented Programming (OOP)
- **Collections:** `List<Flight>`
- **Sorting:** `IComparable<Flight>`

## Features

### 1. Show All Flights
- Displays all available flights loaded from the CSV file.
- Shows airline, flight number, departure city, destination city, travel date, and ticket price.

### 2. Search Flights
- Search for flights using:
  - Departure airport
  - Destination airport
  - Travel date
  - Optional maximum budget
- Search is case-insensitive.
- Matching flights are automatically sorted by price, from lowest to highest.
- Displays a message if no matching flights are found.

### 3. Add Flight
- Allows users to add a new flight.
- Collects the following information:
  - Airline name
  - Flight number
  - Departure city
  - Destination city
  - Travel date
  - Ticket price
- Adds the new flight to the flight collection.

### 4. Edit Flight
- Search for an existing flight using its flight number.
- Allows users to update:
  - Flight number
  - Airline
  - Ticket price
  - Travel date

### 5. Delete Flight
- Finds an existing flight using its flight number.
- Allows users to remove the selected flight from the collection.

### 6. Exit Application
- Allows users to safely exit the application.

## Project Structure

The application is organized into separate classes to demonstrate object-oriented programming principles.

| Class | Responsibility |
|---|---|
| `Program` | Initializes the application and starts the main menu. |
| `Flight` | Represents a flight and stores its properties. Implements flight price comparison. |
| `FlightService` | Handles flight data, searching, adding, deleting, and displaying flights. |
| `MainView` | Displays the main application menu and handles navigation. |
| `ShowAllView` | Intended for the show-all-flights interface. |
| `SearchView` | Collects search criteria from the user. |
| `ResultsView` | Displays matching flights sorted by price. |
| `AddFlightView` | Collects information and creates new flight records. |
| `EditDeleteFlightView` | Handles editing and deleting existing flights. |

## Object-Oriented Programming Concepts

This project demonstrates several important C# and OOP concepts.

### Classes and Objects
The application uses multiple classes to separate responsibilities and organize the code.

Examples:
- `Flight`
- `FlightService`
- `MainView`
- `SearchView`

### Properties
The `Flight` class uses properties to store flight information.

Examples:
- `Airline`
- `FlightNumber`
- `DepartureCity`
- `DestinationCity`
- `TravelDate`
- `Price`

### Constructors
Constructors initialize objects with the required information.

The `Flight` constructor receives flight details and assigns them to the corresponding properties.

### Encapsulation
The `FlightService` class uses a private `List<Flight>` to manage flight records internally.

Users interact with the collection through methods such as:
- `AddFlight()`
- `DeleteFlight()`
- `SearchFlights()`
- `ShowAll()`

### Interfaces and Sorting
The `Flight` class implements `IComparable<Flight>`.

The `CompareTo()` method compares flight prices, allowing the application to sort flights from cheapest to most expensive using:

`matchingFlights.Sort();`

### Dependency Injection
The application passes a `FlightService` object into the different view classes through their constructors.

This allows multiple views to access and manage the same flight collection without creating separate instances of the service.

### Collections
The application uses `List<Flight>` to store and manage multiple flight objects dynamically.

## Data Source

The application reads mock flight information from a CSV file named:

`mock_flight_data.csv`

The CSV file contains flight information, including:
- Flight number
- Airline
- Departure airport
- Destination airport
- Travel date
- Ticket price

The `InitializeMockData()` method reads the CSV file and creates `Flight` objects that are stored in the flight collection.

**Important:** The CSV file must be located in the application's working directory when running the program.

## How to Run the Application

### Requirements
- .NET 10 SDK
- Visual Studio 2022 or a compatible C# development environment
- `mock_flight_data.csv`

### Steps

1. Clone or download the project.
2. Open the project in Visual Studio.
3. Make sure `mock_flight_data.csv` is available in the application's working directory.
4. Build the project.
5. Run the console application.
6. Select an option from the main menu.

## Main Menu

When the application starts, users are presented with the following menu:

```text
Welcome to the Flight Finder and Comparison System!

Please select an option:

1. Show All Flights
2. Search Flights
3. Add Flight
4. Edit/Delete Flight
5. Exit
```

## Limitations and Future Improvements

The current version uses mock flight data and stores changes in memory.

Potential future improvements include:

- Connect to a real flight information API.
- Add database integration for permanent data storage.
- Implement date-range searches.
- Add additional flight filters, such as airline and price range.
- Improve input validation and error handling.
- Add inheritance for different flight types.
- Develop a graphical user interface using Windows Forms.

## Project Purpose

The purpose of this project is to demonstrate practical C# programming skills through a small flight-search application.

It combines object-oriented programming, collections, interfaces, file handling, sorting, user input, and CRUD operations (Create, Read, Update, Delete) in one application.

**This is an educational mini-project using mock flight data. It does not retrieve real-time flight prices or book airline tickets.**
