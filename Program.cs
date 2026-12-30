/*
# Flight Finder and Comparison System
- Mini Flight Finder application that allows users to search for flights from Point A (departure city) to Point B (destination city), compare airline ticket prices, and identify the best available flight.
- C# console app, OOP, LINQ, Collections, CRUD operations (No Database or Server Requests).
- Custom Data Types: Flight, AirlineFlight, FlightService, FlightSearch, FlightStatus.
- Scope: use mock flight data rather than a live flight API or database to keep development manageable while demonstrating OOP principles

## Solution Structure
- Dependencies
- Models
    -> Flight
    -> AirlineFlight
    -> FlightSearch
    -> FlightStatus
- Services
    -> FlightService
    -> MockData
- Views
    -> MainView
    -> SearchView
    -> ResultsView
    -> AddFlightView
    -> EditDeleteFlightView
- README.md
- Program.cs

## Workflow
- User starts at MainView with a welcome message and flight search options.

- User selects "Search Flights" to enter departure city (Point A),
  destination city (Point B), travel date, and maximum budget.

- SearchView collects the user's travel information.

- FlightService searches the List<Flight> collection
  containing sample airline and ticket information.

- ResultsView displays matching flights from different airlines,
  sorted by preference. (default: cheapest to most expensive)

- User can compare flight prices, view flight details,
  and identify the best available option.

- User can filter flights based on their maximum budget.

- User can add, edit, or delete sample flight records.

- AirlineFlight inherits from the Flight parent class
  and overrides the DisplayFlightDetails() method.

- FlightService demonstrates method overloading through
  multiple SearchFlights() methods with different parameters.

- User can return to MainView to perform another search.

Project Objectives
The application should:
1. Allow users to search for flights between two cities.
2. Display available flights matching the search criteria.
3. Compare ticket prices from multiple airlines.
4. Identify and highlight the best available flight.
5. Allow users to filter flights based on a maximum budget.
6. Sort flight results from lowest to highest price.
7. Allow users to add, edit, and delete flight records.
8. Demonstrate OOP concepts, including inheritance, method overloading, and method overriding.

Project Scope
In Scope
- Search flights by departure and destination.
- Search flights by travel date.
- Filter flights by maximum ticket price.
- Sort flight results by price.
- Display airline and flight details.
- Add, edit, and delete sample flight records.
- Use mock data stored in a List<Flight>.
- Implement OOP concepts using custom classes.
Out of Scope
- Live airline ticket searches.
- Real-time flight price updates.
- Online ticket purchases or reservations.
- Database integration.
- User authentication and registration.
- Payment processing.
- External API or server integration.

Functional Requirements
FR-01	Display a main menu with flight-search options.	High
FR-02	Allow users to enter departure and destination cities.	High
FR-03	Allow users to select a travel date.	High
FR-04	Search available flights using the entered information.	High
FR-05	Display matching flights from the mock data collection.	High
FR-06	Sort flights from cheapest to most expensive.	High
FR-07	Identify and highlight the best flight.	High
FR-08	Filter flights based on the user's maximum budget.	High
FR-09	Display flight details, including airline, flight number, route, date, and price.	High
FR-10	Allow users to add new flight records.	Medium
FR-11	Allow users to edit existing flight records.	Medium
FR-12	Allow users to delete existing flight records.	Medium
FR-13	Display a message when no matching flights are found.	High
FR-14	Validate user input and handle invalid entries.	High

Non-Functional Requirements
These requirements describe how the application should perform.
- Usability: The interface should be simple, organized, and easy to navigate.
- Performance: Flight searches and price comparisons should execute quickly using in-memory collections.
- Maintainability: Code should be organized into separate classes and methods.
- Reliability: The application should handle invalid input without crashing.
- Readability: Variables, properties, methods, and classes should have meaningful names.
- Portability: The application should run on a Windows computer with the required .NET 10 runtime.

OOP Concept	Implementation
Classes:	Flight, AirlineFlight, FlightService
Properties:	Airline, FlightNumber, DepartureCity, DestinationCity, Price
Constructors:	Initialize flight objects with required information.
Methods:	SearchFlights(), FindCheapestFlight(), FilterByBudget()
Inheritance:    AirlineFlight inherits from Flight.
Method Overriding:  AirlineFlight overrides DisplayFlightDetails().
Method Overloading: FlightService contains multiple SearchFlights() methods with different parameters.

### Planned Development: 5–10 Hours w/ Mock Data
- Project setup and solution structure
- Create models and OOP implementation
- Create mock flight data and collections
- Build views for user interaction
- Implement search, filtering, and price comparison
- Testing and debugging
- README documentation

 */

using System;
using System.Collections.Generic;

public class Program
{
    public static void Main(string[] args)
    {
        // Initialize the flight service with mock data
        FlightService flightService = new FlightService();
        flightService.InitializeMockData();

        // Start the main view
        MainView mainView = new MainView(flightService);

        while (mainView.DisplayMainMenu())
        {

            //mainView.DisplayMainMenu()

        }
    }
}

public class Flight : IComparable<Flight> //sorting
{
    public string Airline { get; set; }
    public string FlightNumber { get; set; }
    public string DepartureCity { get; set; }
    public string DestinationCity { get; set; }
    public DateOnly TravelDate { get; set; }
    public decimal Price { get; set; }
    public Flight(string airline, string flightNumber, string departureCity, string destinationCity, DateOnly travelDate, decimal price)
    {
        Airline = airline;
        FlightNumber = flightNumber;
        DepartureCity = departureCity;
        DestinationCity = destinationCity;
        TravelDate = travelDate;
        Price = price;
    }
    public virtual void DisplayFlightDetails() //no inheritance
    {
        Console.WriteLine($"Airline: {Airline,-20}, Flight Number: {FlightNumber,-8}, Route: {DepartureCity,-5} -> {DestinationCity,-5}, Date: {TravelDate.ToShortDateString(),-12}, Price: ${Price,-5}"); //formatting
    }

    public int CompareTo(Flight other)
    {
        if (this == other) return 0;

        return this.Price.CompareTo(other.Price);

    }


}

public class FlightService //main operation handler
{ 
    private List<Flight> _flights; //store Flight objects
    public FlightService()
    {
        _flights = new List<Flight>();
    }
    public void InitializeMockData()
    {
        FileStream mockData = new FileStream("mock_flight_data.csv", FileMode.Open, FileAccess.Read); //loads CSV file
        StreamReader flightData = new StreamReader(mockData);
        flightData.ReadLine(); // Skip header line
        for(string line; (line = flightData.ReadLine()) != null;)
        {
            string[] fields = line.Split(','); //separate CSV data whenever comma appears; store values in fields array
           
            string airline = fields[1]; //assign CSV values to variables
            string flightNumber = fields[0];
            string departureCity = fields[2];
            string destinationCity = fields[3];
            DateOnly travelDate = DateOnly.ParseExact(fields[4], "yyyy-MM-dd");
            travelDate.ToString("dd/MM/yyyy");

            decimal price;

            if (decimal.TryParse(fields[8], out price))
            {
                Flight flight = new Flight(airline, flightNumber, departureCity, destinationCity, travelDate, price);
                _flights.Add(flight);
            }
            
        }

        mockData.Close();
        flightData.Close();

        // Read mock data from CSV file and populate _flights list then Close loop
    }
    public List<Flight> SearchFlights(string departureCity, string destinationCity, DateOnly travelDate, decimal? maxBudget = null)
    {
        var matchingFlights = new List<Flight>();
        
        Console.WriteLine($"Searching for: {departureCity} to {destinationCity} on {travelDate}\n");

        foreach (var flight in _flights)
        {
            

            if (flight.DepartureCity.Equals(departureCity, StringComparison.OrdinalIgnoreCase) &&
                flight.DestinationCity.Equals(destinationCity, StringComparison.OrdinalIgnoreCase) &&
                flight.TravelDate == travelDate)
            {
                if (!maxBudget.HasValue || flight.Price <= maxBudget.Value)
                {
                    matchingFlights.Add(flight);
                }
            }
        }
        return matchingFlights;
    }
    public Flight GetFlightByNumber(string flightNumber)
    {
        foreach (var flight in _flights)
        {
            if (flight.FlightNumber.Equals(flightNumber, StringComparison.OrdinalIgnoreCase))
            {
                return flight;
            }
        }
        return null;
    }
    public void AddFlight(Flight flight)
    {
        _flights.Add(flight);
    }
    public void DeleteFlight(Flight flight)
    {
        _flights.Remove(flight);
    }

    public void ShowAll()
    {
        foreach (var flight in _flights)
        {
            flight.DisplayFlightDetails();
        }
    }

}
public class MainView
{
    private FlightService _flightService;
    public MainView(FlightService flightService) //constructor injection
    {
        _flightService = flightService;
    }

    public bool DisplayMainMenu()
    {
        Console.WriteLine("Welcome to the Flight Finder and Comparison System!\n");
        Console.WriteLine("Please select an option:");
        Console.WriteLine("1. Show All Flights");
        Console.WriteLine("2. Search Flights");
        Console.WriteLine("3. Add Flight");
        Console.WriteLine("4. Edit/Delete Flight");
        Console.WriteLine("5. Exit\n");
        string choice = Console.ReadLine();
        Console.WriteLine();
        switch (choice)
        {
            case "1":
                _flightService.ShowAll(); 
                break;

            case "2":
                SearchView searchView = new SearchView(_flightService);
                searchView.DisplaySearchMenu();
                break;

            case "3":
                AddFlightView addFlightView = new AddFlightView(_flightService);
                addFlightView.DisplayAddFlightMenu();
                break;

            case "4":
                EditDeleteFlightView editDeleteFlightView = new EditDeleteFlightView(_flightService);
                editDeleteFlightView.DisplayEditDeleteMenu();
                break;

            case "5":
                Console.WriteLine("Thank you for using the Flight Finder and Comparison System. Goodbye!");
                return false;

            default:
                Console.WriteLine("Invalid choice. Please try again.");
                DisplayMainMenu();
                break;
        }
        return true;
    }

}

public class ShowAllView
{
    private FlightService _flightService;
    public ShowAllView(FlightService flightService)
    {
        _flightService = flightService;
    }
 
}


public class SearchView
{
    private FlightService _flightService;
    public SearchView(FlightService flightService)
    {
        _flightService = flightService;
    }
    public void DisplaySearchMenu()
    {
        Console.WriteLine();

        Console.WriteLine("Enter Departure Airport:");
        string departureCity = Console.ReadLine().ToUpper(); //LAX = lax

        Console.WriteLine("Enter Destination Airport:");
        string destinationCity = Console.ReadLine().ToUpper();


        Console.WriteLine("Enter Travel Date (DD/MM/YYYY):"); //wanted to implement date range
        string travelDateInput = Console.ReadLine();
        

        DateOnly travelDate;
        if (!DateOnly.TryParseExact(travelDateInput, "dd/MM/yyyy" ,  out travelDate))
        {
            Console.WriteLine("Invalid date format. Please try again.");
            DisplaySearchMenu();
            return;
        }
        Console.WriteLine("Enter Maximum Budget (optional):"); //can leave empty
        string budgetInput = Console.ReadLine();
        decimal? maxBudget = null; 
        if (!string.IsNullOrEmpty(budgetInput))
        {
            decimal budget;
            if (decimal.TryParse(budgetInput, out budget))
            {
                maxBudget = budget;
            }
            else
            {
                Console.WriteLine("Invalid budget format. Please try again.");
                DisplaySearchMenu();
                return;
            }
        }
        List<Flight> matchingFlights = _flightService.SearchFlights(departureCity, destinationCity, travelDate, maxBudget);

        matchingFlights.Sort(); //CompareTo(other.Price) was setup above in Flight class

        ResultsView resultsView = new ResultsView(matchingFlights);

        resultsView.DisplayResults();
    }

}

public class ResultsView
{
    private List<Flight> _matchingFlights;
    public ResultsView(List<Flight> matchingFlights)
    {
        _matchingFlights = matchingFlights;
    }
    public void DisplayResults()
    {
        Console.WriteLine();
        if (_matchingFlights.Count == 0)
        {
            Console.WriteLine("No matching flights found.");
            return;
        }
        Console.WriteLine("Matching Flights Sorted by Price:");
        foreach (var flight in _matchingFlights)
        {
            flight.DisplayFlightDetails();
        }
    }
}

public class AddFlightView
{
    private FlightService _flightService;
    public AddFlightView(FlightService flightService)
    {
        _flightService = flightService;
    }
    public void DisplayAddFlightMenu()
    {
        Console.WriteLine(); 
        Console.WriteLine("Enter Airline Name:");
        string airline = Console.ReadLine();
        Console.WriteLine("Enter Flight Number:");
        string flightNumber = Console.ReadLine();
        Console.WriteLine("Enter Departure City:");
        string departureCity = Console.ReadLine();
        Console.WriteLine("Enter Destination City:");
        string destinationCity = Console.ReadLine();
        Console.WriteLine("Enter Travel Date (YYYY-MM-DD):");
        string travelDateInput = Console.ReadLine();
        DateOnly travelDate;
        if (!DateOnly.TryParse(travelDateInput, out travelDate))
        {
            Console.WriteLine("Invalid date format. Please try again.");
            DisplayAddFlightMenu();
            return;
        }
        Console.WriteLine("Enter Ticket Price:");
        string priceInput = Console.ReadLine();
        decimal price;
        if (!decimal.TryParse(priceInput, out price))
        {
            Console.WriteLine("Invalid price format. Please try again.");
            DisplayAddFlightMenu();
            return;
        }
        Flight newFlight = new Flight(airline, flightNumber, departureCity, destinationCity, travelDate, price);
        _flightService.AddFlight(newFlight);
        Console.WriteLine("Flight added successfully!");
    }
}

public class EditDeleteFlightView
{
    private FlightService _flightService;
    public EditDeleteFlightView(FlightService flightService)

    {
        _flightService = flightService;
    }

    public void EditFlight(Flight flight)
    {
        Console.WriteLine();
        Console.WriteLine("Choose field to edit:\n");
        Console.WriteLine("1. Flight Number");
        Console.WriteLine("2. Airline");
        Console.WriteLine("3. Price");
        Console.WriteLine("4. Departure Date\n");
        string choice = Console.ReadLine();
        Console.WriteLine();
        switch (choice)
        {
            case "1":
                Console.WriteLine("Enter new flight number:");
                flight.FlightNumber = Console.ReadLine();
                break;
            case "2":
                Console.WriteLine("Enter new airline:");
                flight.Airline = Console.ReadLine();
                break;
            case "3":
                Console.WriteLine("Enter new price:");
                flight.Price = Int32.Parse(Console.ReadLine());
                break;
            case "4":
                Console.WriteLine("Enter new departure date: [DD/MM/YYYY]");
                flight.TravelDate = DateOnly.Parse(Console.ReadLine());
                break;
        }
    }

    public void DisplayEditDeleteMenu()
    {
        Console.WriteLine("Enter Flight Number to Edit/Delete:");
        string flightNumber = Console.ReadLine();
        Flight flightToEdit = _flightService.GetFlightByNumber(flightNumber);
        if (flightToEdit == null)
        {
            Console.WriteLine("Flight not found. Please try again.");
            DisplayEditDeleteMenu();
            return;
        }
        Console.WriteLine("1. Edit Flight");
        Console.WriteLine("2. Delete Flight");
        string choice = Console.ReadLine();
        switch (choice)
        {
            case "1":
                EditFlight(flightToEdit);
                break;
            case "2":
                _flightService.DeleteFlight(flightToEdit);
                Console.WriteLine("Flight deleted successfully!");
                break;
            default:
                Console.WriteLine("Invalid choice. Please try again.");
                DisplayEditDeleteMenu();
                break;
        }
    }

}


