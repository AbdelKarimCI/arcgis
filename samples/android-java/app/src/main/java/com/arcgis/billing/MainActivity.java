package com.arcgis.billing;

import android.os.Bundle;
import androidx.annotation.NonNull;
import androidx.appcompat.app.AppCompatActivity;
import com.arcgismaps.ApiKeyCredential;
import com.arcgismaps.ArcGISEnvironment;
import com.arcgismaps.mapping.ArcGISMap;
import com.arcgismaps.mapping.BasemapStyle;
import com.arcgismaps.mapping.Viewpoint;
import com.arcgismaps.mapping.view.MapView;
import java.util.concurrent.Executors;
import okhttp3.OkHttpClient;
import okhttp3.Request;
import okhttp3.Response;
import org.json.JSONArray;
import org.json.JSONObject;

public class MainActivity extends AppCompatActivity {

    private MapView mapView;
    private final OkHttpClient httpClient = new OkHttpClient();

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_main);

        mapView = findViewById(R.id.mapView);

        ArcGISEnvironment.setApiKey(new ApiKeyCredential(BuildConfig.ARCGIS_API_KEY));

        ArcGISMap map = new ArcGISMap(BasemapStyle.ARCGIS_STREETS_NIGHT);
        mapView.setMap(map);
        mapView.setViewpointAsync(new Viewpoint(48.8566, 2.3522, 20000));

        loadRouteAsync();
    }

    private void loadRouteAsync() {
        Executors.newSingleThreadExecutor().execute(() -> {
            try {
                String url = BuildConfig.BACKEND_URL + "/logistics/optimized-route";
                JSONObject payload = new JSONObject()
                    .put("depot", new JSONObject()
                        .put("name", "Depot Paris")
                        .put("location", new JSONObject()
                            .put("latitude", 48.8566)
                            .put("longitude", 2.3522)))
                    .put("stops", new JSONArray()
                        .put(stop("Client Louvre", 48.8606, 2.3376))
                        .put(stop("Client Nation", 48.8485, 2.3951))
                        .put(stop("Client Courbevoie", 48.8967, 2.2567)))
                    .put("travelMode", "Driving")
                    .put("arcGisApiKey", BuildConfig.ARCGIS_API_KEY);

                Request request = new Request.Builder()
                    .url(url)
                    .post(okhttp3.RequestBody.create(
                        payload.toString(),
                        okhttp3.MediaType.parse("application/json")))
                    .build();

                try (Response response = httpClient.newCall(request).execute()) {
                    if (response.body() == null) {
                        return;
                    }
                    JSONObject body = new JSONObject(response.body().string());
                    JSONArray steps = body.getJSONArray("orderedStops");

                    runOnUiThread(() -> ArcgisRouteRenderer.renderRoute(mapView, steps));
                }
            } catch (Exception ex) {
                ex.printStackTrace();
            }
        });
    }

    private JSONObject stop(@NonNull String name, double lat, double lon) {
        return new JSONObject()
            .put("name", name)
            .put("location", new JSONObject()
                .put("latitude", lat)
                .put("longitude", lon));
    }

    @Override
    protected void onPause() {
        mapView.pause();
        super.onPause();
    }

    @Override
    protected void onResume() {
        super.onResume();
        mapView.resume();
    }

    @Override
    protected void onDestroy() {
        mapView.dispose();
        super.onDestroy();
    }
}
