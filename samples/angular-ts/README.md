# Client Angular TypeScript ArcGIS

Application Angular standalone illustrant la consommation de l'API de facturation/logistique et le rendu cartographique ArcGIS.

## Mise en place

```bash
npm install -g @angular/cli@17
npm install
```

Variables d'environnement (fichier `src/environments/environment.ts` ou `--configuration`) :

- `NG_APP_ARCGIS_API_KEY`
- `NG_APP_BACKEND_URL` (ex. `https://localhost:5001/api`)

## Lancement

```bash
ng serve
```

La carte exploite le SDK JavaScript (`@arcgis/core`) et la liste des factures provient de l'API minimale .NET.
