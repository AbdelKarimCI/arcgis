package com.arcgis.desktop;

import com.arcgismaps.ApiKeyCredential;
import com.arcgismaps.ArcGISEnvironment;
import com.arcgismaps.geometry.Point;
import com.arcgismaps.geometry.PolylineBuilder;
import com.arcgismaps.mapping.ArcGISMap;
import com.arcgismaps.mapping.BasemapStyle;
import com.arcgismaps.mapping.Viewpoint;
import com.arcgismaps.mapping.view.Graphic;
import com.arcgismaps.mapping.view.GraphicsOverlay;
import com.arcgismaps.mapping.view.MapView;
import com.arcgismaps.symbology.SimpleLineSymbol;
import com.arcgismaps.symbology.SimpleMarkerSymbol;
import java.net.http.HttpClient;
import java.net.http.HttpRequest;
import java.net.http.HttpResponse;
import java.net.URI;
import javafx.application.Application;
import javafx.scene.Scene;
import javafx.scene.control.Label;
import javafx.scene.layout.BorderPane;
import javafx.stage.Stage;
import org.json.JSONArray;
import org.json.JSONObject;

public class MainApp extends Application {

    private static final String API_KEY = System.getenv().getOrDefault("ARCGIS_API_KEY", "INSERER_VOTRE_CLE_ARCGIS");
    private static final String BACKEND_URL = System.getenv().getOrDefault("BACKEND_URL", "https://localhost:5001/api");

    private final HttpClient httpClient = HttpClient.newHttpClient();

    @Override
    public void start(Stage stage) throws Exception {
        ArcGISEnvironment.setApiKey(new ApiKeyCredential(API_KEY));

        MapView mapView = new MapView();
        mapView.setMap(new ArcGISMap(BasemapStyle.ARCGIS_STREETS));
        mapView.setViewpointAsync(new Viewpoint(48.8566, 2.3522, 25000));

        BorderPane root = new BorderPane();
        root.setTop(new Label("ArcGIS Desktop JavaFX"));
        root.setCenter(mapView);

        stage.setScene(new Scene(root, 1024, 720));
        stage.setTitle("ArcGIS Desktop");
        stage.show();

        fetchRoute(mapView);
    }

    private void fetchRoute(MapView mapView) {
        try {
            JSONObject payload = new JSONObject()
                .put("depot", new JSONObject()
                    .put("name", "Depot Paris")
                    .put("location", new JSONObject().put("latitude", 48.8566).put("longitude", 2.3522)))
                .put("stops", new JSONArray()
                    .put(stop("Client Louvre", 48.8606, 2.3376))
                    .put(stop("Client Nation", 48.8485, 2.3951))
                    .put(stop("Client Courbevoie", 48.8967, 2.2567)))
                .put("travelMode", "Driving")
                .put("arcGisApiKey", API_KEY);

            HttpRequest request = HttpRequest.newBuilder()
                .uri(URI.create(BACKEND_URL + "/logistics/optimized-route"))
                .header("Content-Type", "application/json")
                .POST(HttpRequest.BodyPublishers.ofString(payload.toString()))
                .build();

            httpClient.sendAsync(request, HttpResponse.BodyHandlers.ofString())
                .thenAccept(response -> {
                    if (response.statusCode() >= 200 && response.statusCode() < 300) {
                        JSONObject body = new JSONObject(response.body());
                        JSONArray steps = body.getJSONArray("orderedStops");
                        renderRoute(mapView, steps);
                    }
                });
        } catch (Exception ex) {
            ex.printStackTrace();
        }
    }

    private JSONObject stop(String name, double lat, double lon) {
        return new JSONObject()
            .put("name", name)
            .put("location", new JSONObject().put("latitude", lat).put("longitude", lon));
    }

    private void renderRoute(MapView mapView, JSONArray steps) {
        GraphicsOverlay overlay = new GraphicsOverlay();
        mapView.getGraphicsOverlays().add(overlay);

        PolylineBuilder builder = new PolylineBuilder(mapView.getSpatialReference());

        for (int i = 0; i < steps.length(); i++) {
            JSONObject step = steps.getJSONObject(i);
            JSONObject location = step.getJSONObject("location");
            Point point = new Point(location.getDouble("longitude"), location.getDouble("latitude"), 0);
            builder.addPoint(point);

            SimpleMarkerSymbol symbol = new SimpleMarkerSymbol(
                SimpleMarkerSymbol.Style.CIRCLE,
                i == 0 ? 0xFF028090 : 0xFFF7B801,
                i == 0 ? 12 : 10
            );

            overlay.getGraphics().add(new Graphic(point, symbol));
        }

        overlay.getGraphics().add(new Graphic(
            builder.toGeometry(),
            new SimpleLineSymbol(SimpleLineSymbol.Style.SOLID, 0xFF028090, 3)
        ));
    }

    public static void main(String[] args) {
        launch();
    }
}
