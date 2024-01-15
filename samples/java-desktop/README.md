# JavaFX Desktop ArcGIS

Java 17 + JavaFX sample using ArcGIS Maps SDK for Java (200.5).

-  `MainApp` sets the API key and calls `/api/logistics/optimized-route` with `HttpClient`. 
- The route is rendered inside a JavaFX  `MapView` using `GraphicsOverlay`. 
- Import this folder in IntelliJ IDEA or Eclipse via Gradle.

Environment variables:

 ``` 
ARCGIS_API_KEY=...
BACKEND_URL=https://localhost:5001/api
 ``` 
