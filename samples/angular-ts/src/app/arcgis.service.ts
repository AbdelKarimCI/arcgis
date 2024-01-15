import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { BehaviorSubject, catchError, of } from "rxjs";

interface Invoice {
  id: string;
  clientId: string;
  invoiceNumber: string;
  total: number;
  status: string;
  dueOn: string;
}

interface RouteStep {
  name: string;
  location: { latitude: number; longitude: number };
  order: number;
}

interface RouteResponse {
  orderedStops: RouteStep[];
  totalDistanceKm: number;
  totalDurationMinutes: number;
}

@Injectable()
export class ArcgisService {
  private readonly baseUrl =
    (import.meta as any).env.NG_APP_BACKEND_URL ?? "https://localhost:5001/api";
  readonly apiKey =
    (import.meta as any).env.NG_APP_ARCGIS_API_KEY ?? "INSERER_VOTRE_CLE_ARCGIS";

  private readonly invoicesSubject = new BehaviorSubject<Invoice[]>([]);
  invoices$ = this.invoicesSubject.asObservable();

  private readonly routeSubject = new BehaviorSubject<RouteResponse | null>(null);
  route$ = this.routeSubject.asObservable();

  constructor(private readonly http: HttpClient) {}

  loadInvoices(): void {
    this.http
      .get<Invoice[]>(`${this.baseUrl}/invoices`)
      .pipe(
        catchError(() =>
          of([
            {
              id: crypto.randomUUID(),
              clientId: "CLI-0001",
              invoiceNumber: "INV-2024-0001",
              total: 3096,
              status: "Sent",
              dueOn: new Date().toISOString()
            }
          ])
        )
      )
      .subscribe((invoices) => this.invoicesSubject.next(invoices));
  }

  loadRoute(): void {
    const payload = {
      depot: {
        name: "Depot Paris",
        location: { latitude: 48.8566, longitude: 2.3522 }
      },
      stops: [
        { name: "Client Louvre", location: { latitude: 48.8606, longitude: 2.3376 } },
        { name: "Client Nation", location: { latitude: 48.8485, longitude: 2.3951 } },
        { name: "Client Courbevoie", location: { latitude: 48.8967, longitude: 2.2567 } }
      ],
      travelMode: "Driving",
      arcGisApiKey: this.apiKey
    };

    this.http
      .post<RouteResponse>(`${this.baseUrl}/logistics/optimized-route`, payload)
      .pipe(
        catchError(() =>
          of({
            orderedStops: payload.stops.map((stop, index) => ({
              ...stop,
              order: index + 2
            })),
            totalDistanceKm: 22.4,
            totalDurationMinutes: 47.5
          } as RouteResponse)
        )
      )
      .subscribe((route) => {
        const depotStep: RouteStep = {
          name: "Depot Paris",
          location: { latitude: 48.8566, longitude: 2.3522 },
          order: 1
        };
        this.routeSubject.next({
          ...route,
          orderedStops: [depotStep, ...route.orderedStops]
        });
      });
  }
}
