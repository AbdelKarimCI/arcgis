# Client Vue TypeScript ArcGIS

Projet Vue 3 + Vite affichant une carte ArcGIS et les données de facturation provenant de l'API .NET.

## Installation

```bash
npm install
npm run dev
```

Configurer un fichier `.env.local` avec :

```
VITE_ARCGIS_API_KEY=...
VITE_BACKEND_URL=https://localhost:5001/api
```

Le composant principal `App.vue` consomme l'API `/api/invoices` et `/api/logistics/optimized-route` et affiche la tournée sur une carte ArcGIS.
