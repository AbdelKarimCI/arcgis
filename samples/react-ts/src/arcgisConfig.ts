export const arcgisConfig = {
  apiKey: import.meta.env.VITE_ARCGIS_API_KEY ?? "INSERER_VOTRE_CLE_ARCGIS",
  routeService:
    import.meta.env.VITE_ROUTE_SERVICE_URL ??
    "https://route-api.arcgis.com/arcgis/rest/services/World/Route/NAServer/Route_World/solve",
  apiBaseUrl:
    import.meta.env.VITE_BACKEND_URL ?? "https://localhost:5001/api"
};
