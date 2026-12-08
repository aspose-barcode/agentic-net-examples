// Title: Generate QR Code for Wi‑Fi Connection
// Description: Demonstrates creating a QR code that encodes Wi‑Fi network SSID and password, enabling quick connection via mobile devices.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on QR code creation. It uses the BarcodeGenerator class with EncodeTypes.QR and configures QR-specific parameters such as error correction level. Developers often need to embed configuration data like Wi‑Fi credentials into QR codes for easy scanning and connection setup.
// Prompt: Generate QR Code barcode and embed Wi‑Fi network SSID and password for quick connection.
// Tags: qr code, wifi, barcode generation, aspnet, aspose.barcode, image output, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a QR code that contains Wi‑Fi network credentials.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the QR code and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define Wi‑Fi credentials
        string ssid = "MyNetwork";
        string password = "SecretPass";

        // Build the Wi‑Fi payload string in standard format
        string wifiPayload = $"WIFI:T:WPA;S:{ssid};P:{password};;";

        // Determine temporary output file path
        string outputPath = Path.Combine(Path.GetTempPath(), "wifi_qr.png");

        // Initialize barcode generator with QR encoding and payload
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, wifiPayload))
        {
            // Set module size (X dimension) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Set high error correction level for better readability
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelH;

            // Save the generated QR code as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved file
        Console.WriteLine($"QR code saved to: {outputPath}");
    }
}