// Title: Generate QR Code and embed it in a responsive HTML page
// Description: Demonstrates generating a QR Code barcode with Aspose.BarCode, converting the image to a Base64 PNG string, and embedding it into an HTML document that scales responsively across devices.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to create QR Code symbology using the BarcodeGenerator class, customize its appearance, and export it as an image. Typical use cases include embedding barcodes in web pages, emails, or reports where responsive display is required. Developers often need to convert barcode images to Base64 for inline HTML embedding, and this snippet illustrates that workflow.
// Prompt: Generate QR Code barcode and embed it into an HTML page with responsive scaling.
// Tags: qr code, barcode generation, html embedding, responsive, aspose.barcode, png, base64

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a QR Code barcode, encodes it as a Base64 PNG,
/// and writes an HTML file containing the image with responsive styling.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary output directory
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeQrDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Text to encode in the QR Code
        string qrText = "https://example.com";

        // Initialize the barcode generator for QR Code symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, qrText))
        {
            // Optional: adjust module size and error correction level
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelH;

            // Save the generated barcode to a memory stream as PNG
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                ms.Position = 0;

                // Convert the PNG bytes to a Base64 string for inline HTML embedding
                string base64 = Convert.ToBase64String(ms.ToArray());

                // Build the HTML content with responsive CSS
                string htmlContent = $@"<!DOCTYPE html>
<html>
<head>
    <meta charset=""UTF-8"">
    <title>QR Code</title>
    <style>
        body {{ margin:0; display:flex; justify-content:center; align-items:center; height:100vh; background:#f0f0f0; }}
        img {{ max-width:100%; height:auto; }}
    </style>
</head>
<body>
    <img src=""data:image/png;base64,{base64}"" alt=""QR Code"" />
</body>
</html>";

                // Write the HTML file to the output directory
                string htmlPath = Path.Combine(outputDir, "qr.html");
                File.WriteAllText(htmlPath, htmlContent);
                Console.WriteLine($"HTML file generated at: {htmlPath}");
            }
        }
    }
}