import { CommonModule } from "@angular/common";
import { Component, OnInit } from "@angular/core";
import { HttpClientModule } from "@angular/common/http";
import esriConfig from "@arcgis/core/config";
import Map from "@arcgis/core/Map";
import MapView from "@arcgis/core/views/MapView";
import GraphicsLayer from "@arcgis/core/layers/GraphicsLayer";
import Graphic from "@arcgis/core/Graphic";
import Point from "@arcgis/core/geometry/Point";
import PopupTemplate from "@arcgis/core/PopupTemplate";
import { ArcgisService } from "./arcgis.service";

@Component({
  selector: "arcgis-root",
  standalone: true,
  imports: [CommonModule, HttpClientModule],
  templateUrl: "./app.component.html",
  styleUrls: ["./app.component.css"],
  providers: [ArcgisService]
})
export class AppComponent implements OnInit {
  title = "ArcGIS Angular Client";
  invoices$ = this.arcgisService.invoices$;
  route$ = this.arcgisService.route$;

  constructor(private readonly arcgisService: ArcgisService) {}

  async ngOnInit(): Promise<void> {
    esriConfig.apiKey = this.arcgisService.apiKey;

    const graphicsLayer = new GraphicsLayer();
    const map = new Map({
      basemap: "arcgis-navigation"
    });
    map.add(graphicsLayer);

    const view = new MapView({
      container: "viewDiv",
      map,
      center: [2.3522, 48.8566],
      zoom: 12
    });

    this.arcgisService.route$.subscribe((route) => {
      graphicsLayer.removeAll();
      if (!route) {
        return;
      }
      route.orderedStops.forEach((step) => {
        const point = new Point({
          longitude: step.location.longitude,
          latitude: step.location.latitude
        });
        const symbol =
          step.order === 1 || step.order === route.orderedStops.length
            ? { type: "simple-marker", color: "#028090", size: 12 }
            : { type: "simple-marker", color: "#f7b801", size: 10 };
        graphicsLayer.add(
          new Graphic({
            geometry: point,
            symbol,
            popupTemplate: new PopupTemplate({
              title: step.name,
              content: `Ordre ${step.order}`
            })
          })
        );
      });
      graphicsLayer.add(
        new Graphic({
          geometry: {
            type: "polyline",
            paths: route.orderedStops.map((s) => [
              s.location.longitude,
              s.location.latitude
            ])
          },
          symbol: {
            type: "simple-line",
            color: "#028090",
            width: 3
          }
        })
      );
    });

    this.arcgisService.loadInvoices();
    this.arcgisService.loadRoute();

    view.when(() => undefined);
  }
}
