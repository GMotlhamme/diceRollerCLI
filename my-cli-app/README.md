# My CLI App

This is a command-line interface (CLI) application built in C#. The application is designed to process user commands and execute them accordingly.

## Project Structure

```
my-cli-app
├── src
│   ├── Program.cs
│   ├── Commands
│   │   └── BaseCommand.cs
│   ├── Services
│   │   └── CommandService.cs
│   └── Models
│       └── CommandModel.cs
├── tests
│   └── CommandTests.cs
├── my-cli-app.csproj
└── README.md
```

## Getting Started

### Prerequisites

- .NET SDK (version 5.0 or later)

### Building the Application

To build the application, navigate to the project directory and run the following command:

```
dotnet build
```

### Running the Application

After building the application, you can run it using the following command:

```
dotnet run --project src/my-cli-app.csproj
```

### Running Tests

To run the unit tests, use the following command:

```
dotnet test
```

## Contributing

If you would like to contribute to this project, please fork the repository and submit a pull request with your changes. 

## License

This project is licensed under the MIT License. See the LICENSE file for details.