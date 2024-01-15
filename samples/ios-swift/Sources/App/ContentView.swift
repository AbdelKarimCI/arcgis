import ArcGISMapsSDK
import SwiftUI

struct Invoice: Identifiable, Decodable {
    let id: UUID
    let clientId: String
    let invoiceNumber: String
    let total: Double
    let status: String
    let dueOn: String
}

struct RouteStep: Decodable {
    let name: String
    let location: Location
    let order: Int
}

struct Location: Decodable {
    let latitude: Double
    let longitude: Double
}

struct RouteResponse: Decodable {
    let orderedStops: [RouteStep]
    let totalDistanceKm: Double
    let totalDurationMinutes: Double
}

struct ContentView: View {
    @State private var map = Map(basemapStyle: .arcGISStreets)
    @State private var graphicsOverlay = GraphicsOverlay()
    @State private var invoices: [Invoice] = []
    @State private var route: RouteResponse?

    private let apiKey = ProcessInfo.processInfo.environment["ARCGIS_API_KEY"] ?? "INSERER_VOTRE_CLE_ARCGIS"
    private let backend = ProcessInfo.processInfo.environment["BACKEND_URL"] ?? "https://localhost:5001/api"

    var body: some View {
        NavigationStack {
            VStack {
                MapView(map: map, graphicsOverlays: [graphicsOverlay])
                    .onAppear(perform: configureMap)
                    .frame(height: 320)
                if let summary = routeSummary {
                    Text(summary).font(.subheadline).padding(.top, 4)
                }
                List(invoices) { invoice in
                    VStack(alignment: .leading) {
                        Text(invoice.invoiceNumber).font(.headline)
                        Text("Client: \(invoice.clientId)")
                            .font(.subheadline)
                            .foregroundColor(.secondary)
                        Text(String(format: "Total: %.2f €", invoice.total))
                            .font(.footnote)
                    }
                }
            }
            .navigationTitle("ArcGIS iOS Swift")
            .task {
                ArcGISEnvironment.apiKey = APIKey(apiKey)
                await fetchInvoices()
                await fetchRoute()
            }
        }
    }

    private var routeSummary: String? {
        guard let route else { return nil }
        return String(format: "%.2f km - %.1f min", route.totalDistanceKm, route.totalDurationMinutes)
    }

    private func configureMap() {
        map.initialViewpoint = Viewpoint(latitude: 48.8566, longitude: 2.3522, scale: 25_000)
        graphicsOverlay.graphics.removeAll()
    }

    private func fetchInvoices() async {
        do {
            let url = URL(string: "\(backend)/invoices")!
            let (data, _) = try await URLSession.shared.data(from: url)
            let decoded = try JSONDecoder().decode([Invoice].self, from: data)
            invoices = decoded
        } catch {
            invoices = [
                Invoice(id: UUID(), clientId: "CLI-0001", invoiceNumber: "INV-2024-0001", total: 3096, status: "Sent", dueOn: ISO8601DateFormatter().string(from: .now))
            ]
        }
    }

    private func fetchRoute() async {
        struct Payload: Encodable {
            let depot: Depot
            let stops: [Depot]
            let travelMode: String = "Driving"
            let arcGisApiKey: String
        }
        struct Depot: Codable {
            let name: String
            let location: Location
        }

        let depot = Depot(name: "Depot Paris", location: Location(latitude: 48.8566, longitude: 2.3522))
        let stops = [
            Depot(name: "Client Louvre", location: Location(latitude: 48.8606, longitude: 2.3376)),
            Depot(name: "Client Nation", location: Location(latitude: 48.8485, longitude: 2.3951)),
            Depot(name: "Client Courbevoie", location: Location(latitude: 48.8967, longitude: 2.2567))
        ]

        do {
            var request = URLRequest(url: URL(string: "\(backend)/logistics/optimized-route")!)
            request.httpMethod = "POST"
            request.addValue("application/json", forHTTPHeaderField: "Content-Type")
            request.httpBody = try JSONEncoder().encode(Payload(depot: depot, stops: stops, arcGisApiKey: apiKey))

            let (data, _) = try await URLSession.shared.data(for: request)
            let decoded = try JSONDecoder().decode(RouteResponse.self, from: data)
            route = decoded
            drawRoute(decoded)
        } catch {
            let fallback = RouteResponse(
                orderedStops: [depot] + stops.enumerated().map { index, stop in
                    RouteStep(name: stop.name, location: stop.location, order: index + 2)
                },
                totalDistanceKm: 22.4,
                totalDurationMinutes: 47.5
            )
            route = fallback
            drawRoute(fallback)
        }
    }

    private func drawRoute(_ response: RouteResponse) {
        graphicsOverlay.graphics.removeAll()

        let polylineBuilder = PolylineBuilder(spatialReference: .wgs84)

        for step in response.orderedStops {
            let point = Point(latitude: step.location.latitude, longitude: step.location.longitude)
            polylineBuilder.addPoint(point)

            let symbol = SimpleMarkerSymbol(style: .circle, color: step.order == 1 ? .init(red: 0.01, green: 0.5, blue: 0.56, alpha: 1) : .init(red: 0.97, green: 0.72, blue: 0.0, alpha: 1), size: step.order == 1 ? 13 : 10)
            graphicsOverlay.graphics.add(Graphic(geometry: point, symbol: symbol))
        }

        let lineSymbol = SimpleLineSymbol(style: .solid, color: .init(red: 0.01, green: 0.5, blue: 0.56, alpha: 1), width: 3)
        graphicsOverlay.graphics.add(Graphic(geometry: polylineBuilder.toGeometry(), symbol: lineSymbol))
    }
}
