// Title: Generate EAN‑13 Barcode with 5‑digit Supplement and Custom Supplement Space
// Description: This example creates an EAN‑13 barcode, adds a 5‑digit supplemental code, sets a 40‑pixel supplement space, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode generation of EAN‑13 symbology with supplemental data. The example uses BarcodeGenerator, EncodeTypes, and BarcodeParameters to configure barcode appearance, a common task for developers needing product labeling, retail scanning, or inventory systems. It showcases setting supplement data, adjusting supplement spacing, and exporting to PNG, typical steps in barcode creation workflows.
// Prompt: Generate an EAN‑13 barcode with SupplementSpace 40 pixels, default XDimension, add 5‑digit supplement, and save as PNG.
// Tags: ean13, supplement, barcode, generation, png, aspose.barcode, xdimension, supplementspace

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an EAN‑13 barcode with a 5‑digit supplement,
/// applies a custom supplement space, and saves the image as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Ean13Supplement5.png");

        // Create a BarcodeGenerator for EAN‑13 using the main code value.
        using (var generator = new BarcodeGenerator(EncodeTypes.EAN13, "1234567890128"))
        {
            // Add a 5‑digit supplemental code.
            generator.Parameters.Barcode.Supplement.SupplementData = "12345";

            // Set the space between the main barcode and the supplement to 40 pixels.
            generator.Parameters.Barcode.Supplement.SupplementSpace.Pixels = 40f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}