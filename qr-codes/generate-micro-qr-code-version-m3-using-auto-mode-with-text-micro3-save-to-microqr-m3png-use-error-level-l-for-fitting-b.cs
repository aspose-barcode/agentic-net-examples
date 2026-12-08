// Title: Generate Micro QR Code (M3) with Auto mode and error level L
// Description: Demonstrates creating a Micro QR Code version M3 using Aspose.BarCode, encoding the text "Micro3", and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on QR and Micro QR symbologies. It shows how to configure QR parameters such as version and error correction level using the BarcodeGenerator class. Developers commonly use these APIs to produce compact QR codes for product labeling, inventory tracking, or mobile scanning applications.
// Prompt: Generate Micro QR Code version M3 using Auto mode with text "Micro3", save to "microqr_m3.png". Use error level L for the fitting byte payload.
// Tags: microqr, qr, barcode generation, png, aspnet, aspose.barcode, error-correction, version-m3

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Micro QR Code (M3) with error correction level L and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates and saves a Micro QR Code image.
    /// </summary>
    static void Main()
    {
        // Define the output file path
        const string outputPath = "microqr_m3.png";

        // Initialize the barcode generator with MicroQR symbology and the desired text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.MicroQR, "Micro3"))
        {
            // Set the Micro QR version to M3
            generator.Parameters.Barcode.QR.MicroQRVersion = MicroQRVersion.M3;

            // Set the error correction level to L (low)
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelL;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved image
        Console.WriteLine($"Micro QR Code saved to {outputPath}");
    }
}