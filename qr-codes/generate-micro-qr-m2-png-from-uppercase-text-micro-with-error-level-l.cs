// Title: Generate Micro QR M2 barcode as PNG
// Description: Creates a Micro QR Code (M2 version) with the text "MICRO" and error correction level L, then saves it as a PNG image.
// Category-Description: This example demonstrates how to use Aspose.BarCode to generate QR‑type barcodes, specifically Micro QR codes. It covers the EncodeTypes.MicroQR symbology, setting QR error correction (QRErrorLevel) and selecting a Micro QR version (MicroQRVersion). Developers often need to create compact QR codes for limited‑space applications such as product labeling, IoT devices, or mobile tickets, and this snippet shows the essential API calls for that scenario.
// Prompt: Generate a Micro QR M2 PNG from the uppercase text "MICRO" with error level L.
// Tags: microqr, barcode, generation, png, aspose.barcode, error-correction

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Micro QR (M2) barcode and saving it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MicroQR_M2.png");

        // Initialize the barcode generator with Micro QR symbology and the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.MicroQR, "MICRO"))
        {
            // Set QR error correction level to L (low).
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelL;

            // Choose the Micro QR version M2 (the smallest size).
            generator.Parameters.Barcode.QR.MicroQRVersion = MicroQRVersion.M2;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Micro QR M2 barcode saved to: {outputPath}");
    }
}