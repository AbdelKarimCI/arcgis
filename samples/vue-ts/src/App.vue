<template>
  <header>
    <h1>ArcGIS Vue Client</h1>
    <p>
      Exemple Vue 3 + TypeScript utilisant le SDK @arcgis/core et l'API .NET
      pour afficher des factures et optimiser une tournée.
    </p>
  </header>
  <main>
    <section class="panel">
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
          <tr v-for="invoice in invoices" :key="invoice.id">
            <td>{{ invoice.invoiceNumber }}</td>
            <td>{{ invoice.clientId }}</td>
            <td>{{ invoice.total.toFixed(2) }}</td>
            <td>{{ invoice.status }}</td>
          </tr>
        </tbody>
      </table>
    </section>
    <section class="panel">
      <h2>Carte ArcGIS</h2>
      <div id="viewDiv" />
      <p v-if="route">
        Distance totale : {{ route.totalDistanceKm.toFixed(2) }} km —
        Durée : {{ route.totalDurationMinutes.toFixed(1) }} min
      </p>
    </section>
  </main>
</template>

<script lang="ts" setup>
import { onMounted, ref } from "vue";
import esriConfig from "@arcgis/core/config";
import Map from "@arcgis/core/Map";
import MapView from "@arcgis/core/views/MapView";
import GraphicsLayer from "@arcgis/core/layers/GraphicsLayer";
import Graphic from "@arcgis/core/Graphic";
import Point from "@arcgis/core/geometry/Point";
import PopupTemplate from "@arcgis/core/PopupTemplate";
import axios from "axios";
import { arcgisConfig, depot, stops } from "./arcgis";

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
};

type RouteResponse = {
  orderedStops: RouteStep[];
  totalDistanceKm: number;
  totalDurationMinutes: number;
};

const invoices = ref<Invoice[]>([]);
const route = ref<RouteResponse | null>(null);

const graphicsLayer = new GraphicsLayer();

const buildPolyline = (steps: RouteStep[]) =>
  new Graphic({
    geometry: {
      type: "polyline",
      paths: steps.map((step) => [step.location.longitude, step.location.latitude])
    },
    symbol: {
      type: "simple-line",
      color: "#028090",
      width: 3
    }
  });

const markerForStep = (step: RouteStep, maxOrder: number) =>
  new Graphic({
    geometry: new Point({
      longitude: step.location.longitude,
      latitude: step.location.latitude
    }),
    symbol: {
      type: "simple-marker",
      color: step.order === 1 || step.order === maxOrder ? "#028090" : "#f7b801",
      size: step.order === 1 || step.order === maxOrder ? 14 : 11
    },
    popupTemplate: new PopupTemplate({
      title: step.name,
      content: `Ordre ${step.order}`
    })
  });

const fallbackInvoices: Invoice[] = [
  {
    id: crypto.randomUUID(),
    clientId: "CLI-0001",
    invoiceNumber: "INV-2024-0001",
    total: 3096,
    status: "Sent",
    dueOn: new Date().toISOString()
  }
];

const fallbackRoute: RouteResponse = {
  orderedStops: [
    { ...depot, order: 1 },
    { ...stops[0], order: 2, distanceFromPreviousKm: 2.1 },
    { ...stops[1], order: 3, distanceFromPreviousKm: 5.5 },
    { ...stops[2], order: 4, distanceFromPreviousKm: 8.3 },
    { ...depot, order: 5, name: "Retour Depot", distanceFromPreviousKm: 6.7 }
  ],
  totalDistanceKm: 22.6,
  totalDurationMinutes: 48.1
};

onMounted(async () => {
  esriConfig.apiKey = arcgisConfig.apiKey;

  const map = new Map({
    basemap: "arcgis-streets-night"
  });
  map.add(graphicsLayer);

  const view = new MapView({
    map,
    container: "viewDiv",
    center: [depot.location.longitude, depot.location.latitude],
    zoom: 12
  });

  try {
    const { data } = await axios.get<Invoice[]>(
      `${arcgisConfig.apiBaseUrl}/invoices`
    );
    invoices.value = data;
  } catch {
    invoices.value = fallbackInvoices;
  }

  try {
    const { data } = await axios.post<RouteResponse>(
      `${arcgisConfig.apiBaseUrl}/logistics/optimized-route`,
      {
        depot,
        stops,
        travelMode: "Driving",
        arcGisApiKey: arcgisConfig.apiKey
      }
    );
    route.value = data;
  } catch {
    route.value = fallbackRoute;
  }

  if (route.value) {
    graphicsLayer.addMany(
      route.value.orderedStops.map((step) =>
        markerForStep(step, route.value?.orderedStops.length ?? 0)
      )
    );
    graphicsLayer.add(buildPolyline(route.value.orderedStops));
  }

  view.when(() => undefined);
});
</script>
