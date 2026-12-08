// Title: Generate a GS1 QR Code and Save as PNG
// Description: Demonstrates how to create a GS1 QR barcode containing product and serial data using Aspose.BarCode, then save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.GS1QR. Developers often need to encode GS1 application identifiers for inventory and tracking, and this snippet shows setting dimensions and exporting the barcode to a common image format. Ideal for quick integration in .NET applications that require GS1 QR codes.
// Prompt: Create a QR code encoding GS1 data "(01)11111111111113(21)SER456", using EncodeTypes.GS1QR, save as PNG.
// Tags: gs1qr, qrcode, barcode generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a GS1 QR code and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, configures dimensions, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine a temporary file path for the output PNG.
        string outputPath = Path.Combine(Path.GetTempPath(), "gs1qr.png");

        // Create a BarcodeGenerator for GS1 QR with the specified GS1 data.
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1QR, "(01)11111111111113(21)SER456"))
        {
            // Set the X-dimension (module size) to 8 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 8;

            // Save the generated barcode image as PNG to the output path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the PNG file was saved.
        Console.WriteLine($"GS1 QR code saved to: {outputPath}");
    }
}