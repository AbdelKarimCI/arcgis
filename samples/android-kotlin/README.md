# Application Android Kotlin ArcGIS

Démonstration Kotlin utilisant ArcGIS Maps SDK for Android (200.5) et coroutines pour appeler le backend .NET.

- MainActivity.kt configure ArcGISEnvironment.apiKey et récupère la tournée via l'API /api/logistics/optimized-route.
- Les résultats sont tracés avec GraphicsOverlay et PolylineBuilder.
- build.gradle contient les champs de configuration BuildConfig.ARCGIS_API_KEY et BuildConfig.BACKEND_URL.

Importer le module dans Android Studio puis exécuter sur un émulateur (penser à exposer l'API via https://10.0.2.2).
