package com.arcgis.billing;

import androidx.annotation.NonNull;
import com.arcgismaps.geometry.Point;
import com.arcgismaps.geometry.PolylineBuilder;
import com.arcgismaps.mapping.view.Graphic;
import com.arcgismaps.mapping.view.GraphicsOverlay;
import com.arcgismaps.mapping.view.MapView;
import com.arcgismaps.symbology.SimpleFillSymbol;
import com.arcgismaps.symbology.SimpleLineSymbol;
import com.arcgismaps.symbology.SimpleMarkerSymbol;
import org.json.JSONArray;
import org.json.JSONObject;

final class ArcgisRouteRenderer {

    private ArcgisRouteRenderer() {
    }

    static void renderRoute(@NonNull MapView mapView, @NonNull JSONArray steps) {
        GraphicsOverlay overlay = new GraphicsOverlay();
        mapView.getGraphicsOverlays().clear();
        mapView.getGraphicsOverlays().add(overlay);

        PolylineBuilder builder = new PolylineBuilder(mapView.getSpatialReference());

        for (int i = 0; i < steps.length(); i++) {
            JSONObject step = steps.getJSONObject(i);
            JSONObject location = step.getJSONObject("location");
            Point point = new Point(location.getDouble("longitude"), location.getDouble("latitude"));
            builder.addPoint(point);

            SimpleMarkerSymbol symbol = new SimpleMarkerSymbol(
                SimpleMarkerSymbol.Style.CIRCLE,
                i == 0 ? 0xFF028090 : 0xFFF7B801,
                i == 0 ? 12 : 10
            );

            overlay.getGraphics().add(new Graphic(point, symbol));
        }

        SimpleLineSymbol lineSymbol = new SimpleLineSymbol(SimpleLineSymbol.Style.SOLID, 0xFF028090, 3);
        overlay.getGraphics().add(new Graphic(builder.toGeometry(), lineSymbol));
    }
}
