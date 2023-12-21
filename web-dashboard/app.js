const API_URL = "https://localhost:5001";

require([
  "esri/Map",
  "esri/views/MapView",
  "esri/Graphic",
  "esri/layers/GraphicsLayer"
], (Map, MapView, Graphic, GraphicsLayer) => {
  const map = new Map({ basemap: "arcgis-navigation" });
  const view = new MapView({
    container: "viewDiv",
    map,
    center: [2.3522, 48.8566],
    zoom: 12
  });

  const stopsLayer = new GraphicsLayer();
  const routeLayer = new GraphicsLayer();
  map.addMany([routeLayer, stopsLayer]);

  document.getElementById("optimizeRouteBtn").addEventListener("click", async () => {
    const travelMode = document.getElementById("travelMode").value;
    const payload = {
      depot: {
        name: "Dépôt Paris",
        location: { latitude: 48.8566, longitude: 2.3522 }
      },
      stops: [
        { name: "Client Louvre", location: { latitude: 48.8606, longitude: 2.3376 } },
        { name: "Client Nation", location: { latitude: 48.8485, longitude: 2.3951 } },
        { name: "Client Courbevoie", location: { latitude: 48.8967, longitude: 2.2567 } }
      ],
      travelMode
    };

    try {
      const response = await fetch(`${API_URL}/api/logistics/optimized-route`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(payload)
      });

      const result = await response.json();
      renderRoute(result, Graphic);
    } catch (error) {
      console.error("Erreur lors du calcul d'itinéraire", error);
    }
  });

  function renderRoute(result, Graphic) {
    routeLayer.removeAll();
    stopsLayer.removeAll();

    if (!result || !result.orderedStops) {
      return;
    }

    result.orderedStops.forEach((step, index) => {
      const point = {
        type: "point",
        longitude: step.location.longitude,
        latitude: step.location.latitude
      };

      stopsLayer.add(new Graphic({
        geometry: point,
        symbol: {
          type: "simple-marker",
          color: index === 0 ? "#028090" : "#f7b801",
          size: 12
        },
        attributes: step,
        popupTemplate: {
          title: `{name}`,
          content: `Ordre: ${step.order}<br/>Distance: ${step.distanceFromPreviousKm ?? 0} km`
        }
      }));
    });

    const polyline = {
      type: "polyline",
      paths: result.orderedStops.map(step => [step.location.longitude, step.location.latitude])
    };

    routeLayer.add(new Graphic({
      geometry: polyline,
      symbol: {
        type: "simple-line",
        color: "#028090",
        width: 3
      }
    }));
  }

  loadInvoices();
  subscribeVehicleTelemetry();
});

async function loadInvoices() {
  try {
    const response = await fetch(`${API_URL}/api/invoices`);
    const invoices = await response.json();
    const container = document.getElementById("invoice-list");
    container.innerHTML = "";
    invoices.forEach(invoice => {
      const card = document.createElement("article");
      card.className = "invoice-card";
      card.innerHTML = `
        <h3>${invoice.invoiceNumber}</h3>
        <p>Client: ${invoice.clientId}</p>
        <p>Total TTC: ${invoice.total.toFixed(2)} €</p>
        <small>Statut: ${invoice.status}</small>
      `;
      container.appendChild(card);
    });
  } catch (error) {
    console.error("Erreur lors du chargement des factures", error);
  }
}

async function subscribeVehicleTelemetry() {
  const vehicleId = crypto.randomUUID();
  try {
    const response = await fetch(`${API_URL}/api/logistics/vehicle-stream/${vehicleId}`);
    const pings = await response.json();
    const list = document.getElementById("vehicleLogs");
    list.innerHTML = "";
    pings.forEach(ping => {
      const item = document.createElement("li");
      item.textContent = `[${new Date(ping.timestamp).toLocaleTimeString()}] ${ping.label} ${ping.position.latitude.toFixed(4)}, ${ping.position.longitude.toFixed(4)} — ${ping.speedKmh.toFixed(1)} km/h`;
      list.appendChild(item);
    });
  } catch (error) {
    console.error("Erreur lors du suivi des camions", error);
  }
}
