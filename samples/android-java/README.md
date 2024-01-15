# Application Android Java ArcGIS

Projet Android illustrant l'usage du SDK ArcGIS Maps pour Android (200.5) avec Java.

## Points clefs
- ArcGISEnvironment.setApiKey pour injecter la clé ArcGIS.
- Consommation de l'API .NET (/api/logistics/optimized-route) via OkHttp.
- Rendu de la tournée avec GraphicsOverlay et symboles personnalisés.

## Configuration
- Définir BuildConfig.ARCGIS_API_KEY et BuildConfig.BACKEND_URL (voir build.gradle).
- Ajouter le repository Esri (maven { url 'https://esri.jfrog.io/artifactory/arcgis' }) dans le settings.gradle global.

Ce module est prêt à être importé dans Android Studio (Giraffe ou ultérieur).
