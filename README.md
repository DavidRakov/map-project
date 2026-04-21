# map-project-server

This is the backend for my map project. Its built with ASP.NET Core and connects to MongoDB to save polygons and map objects.

## What this does

The server has a REST API that lets the React frontend save and load polygons and objects on the map. It uses MongoDB to store the data.

## Requirements

Before you run this you need to have these installed:

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [MongoDB](https://www.mongodb.com/try/download/community) running locally on port 27017

## How to run after cloning

1. Clone the repo
   ```
   git clone https://github.com/DavidRakov/map-project-backend.git
   ```

2. Go into the project folder
   ```
   cd map-project-server/map-project-server
   ```

3. Make sure MongoDB is running on your machine (just open MongoDB Compass or run `mongod` in the terminal)

4. Run the project
   ```
   dotnet run
   ```

5. The server will start at `https://localhost:7115`

6. You can check that its working by opening Swagger in the browser:
   ```
   https://localhost:7115/swagger
   ```

## API Routes

| Method | Route | Description |
|--------|-------|-------------|
| GET | /api/polygons | get all polygons |
| POST | /api/polygons | add a new polygon |
| DELETE | /api/polygons/{id} | delete a polygon by id |
| DELETE | /api/polygons | delete all polygons |
| GET | /api/objects | get all map objects |
| POST | /api/objects | add new map objects |
| DELETE | /api/objects/{id} | delete a map object by id |

## Notes

- The frontend runs on `http://localhost:5173` and thats the only origin allowed by CORS
- The database name is `MapAppDb` and it gets created automatically when you first run the server
