import { useEffect, useMemo, useState } from "react";
import axios from "axios";
import esriConfig from "@arcgis/core/config";
import Map from "@arcgis/core/Map";
import MapView from "@arcgis/core/views/MapView";
import Graphic from "@arcgis/core/Graphic";
import GraphicsLayer from "@arcgis/core/layers/GraphicsLayer";
import polylineFromPaths from "@arcgis/core/geometry/support/webMercatorUtils";
import Point from "@arcgis/core/geometry/Point";
import PopupTemplate from "@arcgis/core/PopupTemplate";
import { arcgisConfig } from "./arcgisConfig";

type Invoice = {
  id: string;
  clientId: string;
  invoiceNumber: string;
  total: number;
  status: string;
  dueOn: string;
};

type RouteStep = {
  name: string;
  location: { latitude: number; longitude: number };
  order: number;
  distanceFromPreviousKm?: number;
  durationFromPreviousMinutes?: number;
};

type RouteResponse = {
  orderedStops: RouteStep[];
  totalDistanceKm: number;
  totalDurationMinutes: number;
  diagnostics?: string[];
};

const depot = {
  name: "Depot Paris",
  location: { latitude: 48.8566, longitude: 2.3522 }
};

const defaultStops = [
  { name: "Client Louvre", location: { latitude: 48.8606, longitude: 2.3376 } },
  { name: "Client Nation", location: { latitude: 48.8485, longitude: 2.3951 } },
  { name: "Client Courbevoie", location: { latitude: 48.8967, longitude: 2.2567 } }
];

const depotSymbol = {
  type: "simple-marker",
  style: "circle",
  color: "#028090",
  size: "14px",
  outline: {
    color: "#0b1d51",
    width: 1.5
  }
};

const stopSymbol = {
  type: "simple-marker",
  style: "circle",
  color: "#f7b801",
  size: "12px",
  outline: {
    color: "#0b1d51",
    width: 1
  }
};

export default function App(): JSX.Element {
  const [invoices, setInvoices] = useState<Invoice[]>([]);
  const [route, setRoute] = useState<RouteResponse | null>(null);
  const graphicsLayer = useMemo(() => new GraphicsLayer(), []);

  useEffect(() => {
    esriConfig.apiKey = arcgisConfig.apiKey;

    const map = new Map({
      basemap: "arcgis-streets-night"
    });
    map.add(graphicsLayer);

    const view = new MapView({
      container: "viewDiv",
      map,
      center: [depot.location.longitude, depot.location.latitude],
      zoom: 12
    });

    return () => {
      view.container = null;
    };
  }, [graphicsLayer]);

  useEffect(() => {
    const fetchInvoices = async () => {
      try {
        const { data } = await axios.get<Invoice[]>(
          `${arcgisConfig.apiBaseUrl}/invoices`
        );
        setInvoices(data);
      } catch (error) {
        console.warn("Fallback invoices (API unreachable)", error);
        setInvoices([
          {
            id: crypto.randomUUID(),
            clientId: "CLI-0001",
            invoiceNumber: "INV-2024-0001",
            total: 3096,
            status: "Sent",
            dueOn: new Date().toISOString()
          }
        ]);
      }
    };

    fetchInvoices();
  }, []);

  useEffect(() => {
    const fetchRoute = async () => {
      try {
        const payload = {
          depot,
          stops: defaultStops,
          travelMode: "Driving",
          arcGisApiKey: arcgisConfig.apiKey
        };
        const { data } = await axios.post<RouteResponse>(
          `${arcgisConfig.apiBaseUrl}/logistics/optimized-route`,
          payload
        );
        setRoute(data);
        drawRoute(data.orderedStops);
      } catch (error) {
        console.warn("Fallback route (API unreachable)", error);
        const fallback: RouteResponse = {
          orderedStops: [
            { ...depot, order: 1 },
            { ...defaultStops[0], order: 2, distanceFromPreviousKm: 2.1 },
            { ...defaultStops[1], order: 3, distanceFromPreviousKm: 5.4 },
            { ...defaultStops[2], order: 4, distanceFromPreviousKm: 8.2 },
            { ...depot, order: 5, name: "Retour Depot", distanceFromPreviousKm: 6.7 }
          ],
          totalDistanceKm: 22.4,
          totalDurationMinutes: 47.5,
          diagnostics: ["ArcGIS service unreachable - local heuristic used."]
        };
        setRoute(fallback);
        drawRoute(fallback.orderedStops);
      }
    };

    const drawRoute = (steps: RouteStep[]) => {
      graphicsLayer.removeAll();
      if (!steps?.length) {
        return;
      }
      const polylinePoints: number[][] = [];
      steps.forEach((step) => {
        const point = new Point({
          longitude: step.location.longitude,
          latitude: step.location.latitude
        });
        polylinePoints.push([point.longitude, point.latitude]);

        const symbol = step.order === 1 ? depotSymbol : stopSymbol;
        const graphic = new Graphic({
          geometry: point,
          symbol,
          popupTemplate: new PopupTemplate({
            title: step.name,
            content: `Ordre ${step.order} ${
              step.distanceFromPreviousKm
                ? `<br/>Distance: ${step.distanceFromPreviousKm.toFixed(2)} km`
                : ""
            }`
          })
        });
        graphicsLayer.add(graphic);
      });

      const routeGraphic = new Graphic({
        geometry: {
          type: "polyline",
          paths: polylinePoints
        },
        symbol: {
          type: "simple-line",
          color: "#028090",
          width: 3
        }
      });
      graphicsLayer.add(routeGraphic);
    };

    fetchRoute();
  }, [graphicsLayer]);

  return (
    <>
      <header>
        <h1>ArcGIS React — Facturation & Logistique</h1>
        <p>
          Client React TypeScript illustrant l&apos;utilisation de l&apos;API Minimal
          .NET et du service ArcGIS Route.
        </p>
      </header>
      <main>
        <section className="panel">
          <h2>Factures</h2>
          <table>
            <thead>
              <tr>
                <th>Facture</th>
                <th>Client</th>
                <th>Total (€)</th>
                <th>Statut</th>
              </tr>
            </thead>
            <tbody>
              {invoices.map((invoice) => (
                <tr key={invoice.id}>
                  <td>{invoice.invoiceNumber}</td>
                  <td>{invoice.clientId}</td>
                  <td>{invoice.total.toFixed(2)}</td>
                  <td>{invoice.status}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </section>
        <section className="panel">
          <h2>Carte ArcGIS</h2>
          <div id="viewDiv" />
          {route && (
            <p>
              Distance totale : {route.totalDistanceKm} km — Durée estimée :{" "}
              {route.totalDurationMinutes} min
            </p>
          )}
        </section>
      </main>
    </>
  );
}
