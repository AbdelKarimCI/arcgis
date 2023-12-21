# Suite ArcGIS – Facturation & Logistique

Suite démonstrative construite autour d'ArcGIS (Esri) pour couvrir la facturation (CRUD complet : client, produit, facture, détail de facture) et la logistique avancée (optimisation d'itinéraires multi-destinations, suivi quasi temps réel des camions). L'objectif est d'illustrer l'utilisation de l'écosystème ArcGIS sur un maximum de plateformes disponibles au 25 décembre 2023.

## Architecture

  Minimal API ASP.NET Core exposant :
  - CRUD clients (`/api/clients`), produits (`/api/products`) et factures (`/api/invoices`).
  - Calcul d'itinéraires optimisés (`/api/logistics/optimized-route`) via le service Route ArcGIS (fallback heuristique embarquée si l'API n'est pas accessible).
  - Flux d'échantillons de positions camions (`/api/logistics/vehicle-stream/{id}`) pour les démonstrations temps réel.  
  SignalR (`/hubs/vehicles`) est prêt pour un push broadcast, et Swagger/Redoc sont disponibles en dev.

- **Tableau de bord web sans build (`web-dashboard/`)**  
  Application HTML/JS autonome s'appuyant sur ArcGIS API for JavaScript 4.28 pour afficher les tournées, factures et logs de véhicules.

  Outil CLI pour calculer un TSP (ArcGIS Route + fallback) et exporter le résultat JSON – idéal pour l'automatisation ou les jobs planifiés.

  UI riche .NET 9 + ArcGIS Maps SDK for .NET (WPF). Visualisation des factures et des itinéraires, suivi simulé, support MVVM.

  Cible Android / iOS / Windows. Carte ArcGIS embarquée avec itinéraire optimisé et liste de factures synchronisée.

  Front moderne WebAssembly intégrant GeoBlazor pour afficher les couches, popups et données de facturation.

Toutes les applications consomment la même API et respectent la clé ArcGIS configurée via `ARCGIS_API_KEY`.

## Pré-requis techniques

- .NET SDK 9.0 (ou 8.0 pour MAUI selon vos workloads).
- Node.js >= 18 uniquement si vous souhaitez packager *web-dashboard* avec un bundler (optionnel).
- Workload MAUI installé : `dotnet workload install maui` (Android/iOS requièrent les SDK respectifs).

## Démarrage rapide

1. **Configurer la clé ArcGIS**
   ```powershell
   $Env:ARCGIS_API_KEY = "votre_cle_arcgis"
   ```

2. **API REST**
   ```powershell
   dotnet run --project src/ArcGis.Billing.Api
   ```
   - Swagger : https://localhost:5001/swagger
   - TSP POST : https://localhost:5001/api/logistics/optimized-route

3. **Tableau de bord web**
   - Ouvrir `web-dashboard/index.html` dans un navigateur (permet via CORS d'appeler l'API locale).

4. **Console TSP**
   ```powershell
   dotnet run --project src/ArcGis.ConsoleTools
   ```
   Résultat JSON écrit dans `route-result.json`.

5. **Desktop WPF**
   ```powershell
   dotnet run --project src/ArcGis.Desktop
   ```
   Le client se synchronise avec l'API et dessine l'itinéraire.

6. **Blazor GeoBlazor**
   ```powershell
   dotnet watch run --project src/ArcGis.GeoBlazor.Web
   ```
   Accessible via https://localhost:7138 (selon profil).

7. **Mobile MAUI**
   ```powershell
   dotnet build src/ArcGis.Mobile.Maui -t:Run -f net8.0-android
   ```
   Ajustez le target framework selon l'OS. Les fichiers `Platforms/*` non critiques peuvent être ajoutés via `dotnet new maui` si besoin.

## Données et logistique

- **Optimisation d'itinéraire** :
  - Appel direct à `Route_World` via `LogisticsService`.
  - Heuristique locale (plus proche voisin + retour dépôt) quand la clé n'est pas disponible.
- **Suivi temps réel** :
  - Simulation via génération de pings (API & clients).
  - Hub SignalR prêt pour brancher un réel flux IoT.

## Tests et extensions

- Ajoutez des tests d'intégration sur l'API avec `WebApplicationFactory`.
- Connectez la console à un ordonnanceur (Azure Functions, Windows Task Scheduler) pour lancer l'optimisation chaque matin.
- Intégrez les webhooks de facturation dans l'API pour automatiser les notifications (email/SMS).

## Ressources

- [GeoBlazor](https://www.geoblazor.com/)

---

> ⚠️ Ce référentiel est une base démonstrative. Avant la mise en production, prévoyez une persistance durable (SQL/Feature Service), l'authentification, la gestion d'erreurs avancée et une supervision complète.
