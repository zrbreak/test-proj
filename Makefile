# Video Game Catalog - Makefile
# This Makefile provides convenient commands to run the application

.PHONY: install-tools check-db docker-db docker-db-clean migrate run-api run-client run-tests 

# Install development tools (EF Core, Angular CLI, etc.)
install-tools:
	@echo "Installing development tools"
	@echo ""
	@echo "Checking for dotnet-ef"
	@dotnet tool list -g | findstr "dotnet-ef" >nul || (echo "Installing dotnet-ef..." && dotnet tool install --global dotnet-ef)
	@echo "dotnet-ef is installed"
	@echo ""
	@echo "Checking for Angular CLI"
	@where ng >nul 2>&1 || (echo "Installing @angular/cli..." && npm install -g @angular/cli)
	@echo "Angular CLI is installed"
	@echo ""
	@echo "All development tools installed successfully"

# Check if LocalDB is available
check-db:
	@echo "Checking for SQL Server LocalDB"
	@sqllocaldb info || echo "LocalDB not found. Install SQL Server Express or use Docker"

# Start SQL Server in Docker
docker-db:
	@echo "Starting SQL Server in Docker
	docker-compose up -d sqlserver
	@echo "SQL Server is starting. Waiting for it to be ready
	@timeout 10 2>nul || sleep 10
	@echo ""
	@echo "SQL Server is ready"

# Stop SQL Server and remove volumes (deletes database data)
docker-db-clean:
	@echo "Stopping SQL Server and removing data volumes"
	docker-compose down -v
	@echo "SQL Server stopped and data removed"

# Apply database migrations
migrate:
	@echo "Applying database migrations"
	cd VideoGameCatalog.API && dotnet ef database update
	@echo "Database updated successfully"

# Run the .NET API backend
run-api:
	@echo "Starting .NET API backend on http://localhost:5000"
	cd VideoGameCatalog.API && dotnet run

# Run the Angular frontend
run-client:
	@echo "Starting Angular frontend on http://localhost:4200"
	cd VideoGameCatalog.Client && npm start

# Run backend unit tests
run-tests:
	@echo "Running backend unit tests"
	cd VideoGameCatalog.Tests && dotnet test

# Clean build artifacts
clean:
	@echo "Cleaning build artifacts
	cd VideoGameCatalog.API && dotnet clean
	cd VideoGameCatalog.Tests && dotnet clean
	cd VideoGameCatalog.Client && if exist node_modules rmdir /s /q node_modules
	cd VideoGameCatalog.Client && if exist dist rmdir /s /q dist
	@echo "Clean completed"