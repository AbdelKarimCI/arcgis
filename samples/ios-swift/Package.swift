// swift-tools-version:5.9
import PackageDescription

let package = Package(
    name: "ArcGISBillingSwift",
    platforms: [.iOS(.v16)],
    products: [
        .app(name: "ArcGISBillingSwift", targets: ["App"])
    ],
    dependencies: [
        .package(url: "https://github.com/Esri/arcgis-maps-sdk-swift", from: "200.5.0")
    ],
    targets: [
        .executableTarget(
            name: "App",
            dependencies: [
                .product(name: "ArcGISMapsSDK", package: "arcgis-maps-sdk-swift")
            ],
            path: "Sources/App"
        )
    ]
)
