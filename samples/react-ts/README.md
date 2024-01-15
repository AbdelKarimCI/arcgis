# Client React TypeScript ArcGIS

Exemple de client React (Vite) montrant comment consommer l'API de facturation/logistique et afficher la tournée optimisée sur une carte ArcGIS.

## Prérequis

- Node.js 18+
- Dépendances `npm install`
- Variable d'environnement (ou fichier `.env`) :
  - `VITE_ARCGIS_API_KEY`
  - `VITE_BACKEND_URL` (ex. `https://localhost:5001/api`)

## Lancement

```bash
npm install
npm run dev
```

L'application se connecte à l'API .NET et visualise la tournée grâce au SDK JavaScript (`@arcgis/core`).
