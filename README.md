# Witty's CV Website - Fixed & Updated

I've updated the project to make sure everything runs smoothly and the Tax Calculator actually works!

### Key Changes:
* **Fixed Tax Calculator:** Corrected the `TaxCalculation` model and `CVController` logic.
* **Route Update:** Renamed `HomeController` to `CVController` to match the folder structure and avoid 404 errors.
* **Framework:** Updated to **.NET 10.0** for the current build environment. 
  *(Note: If you need to run on .NET 8.0, just change the TargetFramework in the .csproj file).*
* **Cleanup:** Added a comprehensive `.gitignore` to keep build artifacts out of the repo.

### How to Run:
1. Open the terminal in the project folder.
2. Run `dotnet restore`
3. Run `dotnet run` or `dotnet watch run`
4. Navigate to `http://localhost:5083` (or the port specified in your terminal).

Enjoy the working tax calculator! 🚀