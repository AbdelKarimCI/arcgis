export const arcgisConfig = {
  apiKey: import.meta.env.VITE_ARCGIS_API_KEY ?? "INSERER_VOTRE_CLE_ARCGIS",
  apiBaseUrl:
    import.meta.env.VITE_BACKEND_URL ?? "https://localhost:5001/api"
};

export const depot = {
  name: "Depot Paris",
  location: { latitude: 48.8566, longitude: 2.3522 }
};

export const stops = [
  { name: "Client Louvre", location: { latitude: 48.8606, longitude: 2.3376 } },
  { name: "Client Nation", location: { latitude: 48.8485, longitude: 2.3951 } },
  { name: "Client Courbevoie", location: { latitude: 48.8967, longitude: 2.2567 } }
];
