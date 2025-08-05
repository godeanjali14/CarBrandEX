ProjectName: Car Assignment Project
Description:
The Car Assignment project is a simple database-driven application designed to manage and display car-related information based on user selection. 
The project includes four main database tables: Brand, Car, City, and CarOwner.

 Project Objective:
The goal of this application is to allow users to select a City from a dropdown list and dynamically display the car brands available in that city along with the count of cars for each brand. This provides a clear and organized view of car distribution by brand in different cities.

 Database Tables:
1. Brand

Contains details of different car brands.

Fields: BrandId, BrandName

2. Car

Contains details of individual cars.

Fields: CarId, BrandId, CarOwnerId, Model, etc.

3. City

Contains details of cities.

Fields: CityId, CityName

4. CarOwner

Contains details of car owners.

Fields: CarOwnerId, OwnerName, CityId

Functionality:

A dropdown list displays all cities from the City table.
When a user selects a city:
The application fetches all car owners from that city.
Then it retrieves the cars owned by them.
Finally, it displays a list of car brands along with the number of cars for each brand in that selected city.

