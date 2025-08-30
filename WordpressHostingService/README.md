# Wordpress Hosting Service

This project provides a hosting service for Wordpress instances using .NET. It allows users to manage their Wordpress installations, including creating, deleting, and configuring hosting plans.

## Features

- User account management (registration and authentication)
- Hosting plan management
- Wordpress instance management (creation, deletion, status checks)
- Docker container management for Wordpress instances
- Database operations for Wordpress instances

## Project Structure

```
WordpressHostingService
├── src
│   ├── WordpressHostingService.Api          # API layer for handling requests
│   ├── WordpressHostingService.Core         # Core business logic and entities
│   └── WordpressHostingService.Infrastructure # Infrastructure layer for data access and services
├── tests                                      # Unit tests for the application
├── docker                                     # Docker configurations and templates
├── .gitignore                                 # Git ignore file
└── WordpressHostingService.sln                # Solution file
```

## Getting Started

### Prerequisites

- .NET SDK
- Docker

### Setup

1. Clone the repository:
   ```
   git clone https://github.com/yourusername/WordpressHostingService.git
   cd WordpressHostingService
   ```

2. Restore the dependencies:
   ```
   dotnet restore
   ```

3. Build the project:
   ```
   dotnet build
   ```

4. Run the application:
   ```
   dotnet run --project src/WordpressHostingService.Api
   ```

5. Access the API at `http://localhost:5000`.

### Running with Docker

To run the application using Docker, navigate to the `docker` directory and use the following command:

```
docker-compose up
```

## Contributing

Contributions are welcome! Please open an issue or submit a pull request for any enhancements or bug fixes.

## License

This project is licensed under the MIT License. See the LICENSE file for details.