// Title: Generate EAN‑13 Barcode with 2‑digit Supplement and Custom Supplement Space
// Description: This example creates an EAN‑13 barcode, adds a 2‑digit supplement, sets the supplement spacing to 20 pixels, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode generation features for EAN‑13 symbology, including supplement handling and image export. It showcases the BarcodeGenerator class, EncodeTypes enumeration, and BarCodeImageFormat options, which are commonly used by developers to produce printable barcodes with custom layout parameters.
// Prompt: Generate an EAN‑13 barcode with SupplementSpace 20 pixels, default XDimension, add 2‑digit supplement, and save as PNG.
// Tags: ean13, supplement, barcode generation, png, aspose.barcode, xdimension, supplementspace

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an EAN‑13 barcode with a 2‑digit supplement,
/// configures the supplement spacing, and saves the image as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full output path for the generated PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Ean13WithSupplement.png");

        // Create a BarcodeGenerator for EAN‑13 using the main barcode data.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.EAN13, "1234567890128"))
        {
            // Set the 2‑digit supplement data.
            gen.Parameters.Barcode.Supplement.SupplementData = "12";

            // Configure the space between the main barcode and the supplement (20 pixels).
            gen.Parameters.Barcode.Supplement.SupplementSpace.Pixels = 20;

            // Save the generated barcode as a PNG image to the specified path.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}