package com.arcgis.logistics

import android.os.Bundle
import androidx.appcompat.app.AppCompatActivity
import androidx.lifecycle.lifecycleScope
import com.arcgismaps.ApiKeyCredential
import com.arcgismaps.ArcGISEnvironment
import com.arcgismaps.geometry.Point
import com.arcgismaps.geometry.PolylineBuilder
import com.arcgismaps.mapping.ArcGISMap
import com.arcgismaps.mapping.BasemapStyle
import com.arcgismaps.mapping.Viewpoint
import com.arcgismaps.mapping.view.Graphic
import com.arcgismaps.mapping.view.GraphicsOverlay
import com.arcgismaps.mapping.view.MapView
import com.arcgismaps.symbology.SimpleLineSymbol
import com.arcgismaps.symbology.SimpleMarkerSymbol
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.launch
import kotlinx.coroutines.withContext
import okhttp3.MediaType.Companion.toMediaType
import okhttp3.OkHttpClient
import okhttp3.Request
import okhttp3.RequestBody.Companion.toRequestBody
import org.json.JSONArray
import org.json.JSONObject

class MainActivity : AppCompatActivity() {

    private val httpClient = OkHttpClient()
    private lateinit var mapView: MapView

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_main)

        mapView = findViewById(R.id.mapView)

        ArcGISEnvironment.apiKey = ApiKeyCredential(BuildConfig.ARCGIS_API_KEY)
        mapView.map = ArcGISMap(BasemapStyle.ARCGIS_STREETS)
        mapView.setViewpoint(Viewpoint(48.8566, 2.3522, 25000.0))

        fetchRoute()
    }

    private fun fetchRoute() {
        lifecycleScope.launch {
            val result = withContext(Dispatchers.IO) { callRouteService() }
            result?.let { renderRoute(it) }
        }
    }

    private fun callRouteService(): JSONArray? {
        val payload = JSONObject()
            .put("depot", JSONObject()
                .put("name", "Depot Paris")
                .put("location", JSONObject()
                    .put("latitude", 48.8566)
                    .put("longitude", 2.3522)))
            .put("stops", JSONArray()
                .put(stop("Client Louvre", 48.8606, 2.3376))
                .put(stop("Client Nation", 48.8485, 2.3951))
                .put(stop("Client Courbevoie", 48.8967, 2.2567)))
            .put("travelMode", "Driving")
            .put("arcGisApiKey", BuildConfig.ARCGIS_API_KEY)

        val request = Request.Builder()
            .url("${BuildConfig.BACKEND_URL}/logistics/optimized-route")
            .post(payload.toString().toRequestBody("application/json".toMediaType()))
            .build()

        httpClient.newCall(request).execute().use { response ->
            if (!response.isSuccessful || response.body == null) return null
            val body = JSONObject(response.body!!.string())
            return body.getJSONArray("orderedStops")
        }
    }

    private fun renderRoute(steps: JSONArray) {
        val overlay = GraphicsOverlay()
        mapView.graphicsOverlays.clear()
        mapView.graphicsOverlays.add(overlay)

        val builder = PolylineBuilder(mapView.spatialReference)

        for (i in 0 until steps.length()) {
            val step = steps.getJSONObject(i)
            val location = step.getJSONObject("location")
            val point = Point(location.getDouble("longitude"), location.getDouble("latitude"))
            builder.addPoint(point)

            val symbol = SimpleMarkerSymbol(
                SimpleMarkerSymbol.Style.CIRCLE,
                if (i == 0) 0xFF028090.toInt() else 0xFFF7B801.toInt(),
                if (i == 0) 14f else 11f
            )
            overlay.graphics.add(Graphic(point, symbol))
        }

        overlay.graphics.add(
            Graphic(
                builder.toGeometry(),
                SimpleLineSymbol(SimpleLineSymbol.Style.SOLID, 0xFF028090.toInt(), 3f)
            )
        )
    }

    private fun stop(name: String, lat: Double, lon: Double) = JSONObject()
        .put("name", name)
        .put("location", JSONObject()
            .put("latitude", lat)
            .put("longitude", lon))

    override fun onPause() {
        mapView.pause()
        super.onPause()
    }

    override fun onResume() {
        super.onResume()
        mapView.resume()
    }

    override fun onDestroy() {
        mapView.dispose()
        super.onDestroy()
    }
}
