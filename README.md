# Suite ArcGIS - Facturation et Logistique

Demonstrateur complet batit autour de la plateforme ArcGIS (Esri) pour couvrir le cycle de facturation (clients, produits, factures, details) et la logistique avancee (optimisation d itineraire, suivi temps reel). Toutes les applications consomment la meme API .NET et exploitent les SDK ArcGIS disponibles au 15 janvier 2024.

## Architecture principale

  - Endpoints CRUD :  `/api/clients`, `/api/products`, `/api/invoices`. 
  - Optimisation de tournee :  `/api/logistics/optimized-route` (service Route ArcGIS + heuristique locale de secours). 
  - Flux temps reel :  `/api/logistics/vehicle-stream/{id}` (simulation SignalR prete pour du push IoT). 

## Galerie multi-technologies ( `samples/`) 

Les nouveaux exemples illustrent diverses piles client autour de l API .NET.

| Dossier | Technologie | Points clefs |
| --- | --- | --- |
|  `samples/react-ts` | React 18 + TypeScript + Vite | `@arcgis/core`, Axios, carte interactive et tableau de factures. | 
|  `samples/angular-ts` | Angular 17 standalone | Service Angular, MapView, variables `NG_APP_*`. | 
|  `samples/vue-ts` | Vue 3 + TypeScript | Carte ArcGIS, fallback offline, design responsive. | 
|  `samples/android-java` | Android Java (ArcGIS Maps SDK 200.5) | OkHttp, MapView, GraphicsOverlay. | 
|  `samples/android-kotlin` | Android Kotlin + Coroutines | ArcGISEnvironment.apiKey, PolylineBuilder. | 
|  `samples/java-desktop` | Java 17 + JavaFX | SDK ArcGIS Java, HttpClient, MapView. | 
|  `samples/ios-swift` | SwiftUI + ArcGIS Maps SDK for Swift | MapView, GraphicsOverlay, URLSession. | 

Chaque dossier contient un  `README.md` avec dependances, variables (`ARCGIS_API_KEY`, `BACKEND_URL`) et instructions. 

## Mise en route

1. **Configurer la cle ArcGIS**
    ```powershell 
    $Env:ARCGIS_API_KEY = "votre_cle_arcgis" 
    ``` 
2. **Lancer l API .NET**
    ```powershell 
   dotnet run --project src/ArcGis.Billing.Api
    ``` 
3. **Tester les frontends**
   - Vanilla : ouvrir  `web-dashboard/index.html`. 
   - React / Angular / Vue :  `npm install` puis `npm run dev` dans le dossier cible. 
   - WPF / Blazor :  `dotnet run` sur le projet correspondant. 
   - MAUI :  `dotnet build src/ArcGis.Mobile.Maui -t:Run -f net8.0-android` (workloads MAUI requis). 
   - Android / iOS natif : importer le dossier sous Android Studio ou Xcode.

## Donnees et logistique

- **arcgis** : suite ArcGIS full-stack (API .NET 9 + samples React/Angular/Vue, Android Java/Kotlin, JavaFX, SwiftUI, WPF, GeoBlazor, MAUI, dashboard JS) [ ![Docs](https://img.shields.io/badge/docs-README-blue?style=flat-square)](https://github.com/AbdelKarimCI/arcgis#readme) 
- **Suivi temps reel** : generation de pings vehicule via  `StreamVehiclePingsAsync`, exploitation possible dans SignalR et les clients. 
- **arcgis** : suite ArcGIS full-stack (API .NET 9 + samples React/Angular/Vue, Android Java/Kotlin, JavaFX, SwiftUI, WPF, GeoBlazor, MAUI, dashboard JS) [ ![Docs](https://img.shields.io/badge/docs-README-blue?style=flat-square)](https://github.com/AbdelKarimCI/arcgis#readme) 

## Ressources utiles

- https://developers.arcgis.com/
- https://developers.arcgis.com/javascript/latest/
- https://developers.arcgis.com/net/
- https://developers.arcgis.com/documentation/
- https://www.geoblazor.com/

---

> Ce depot reste une base experimentale : ajoutez persistence, securite, monitoring et automatisation avant toute mise en production.
