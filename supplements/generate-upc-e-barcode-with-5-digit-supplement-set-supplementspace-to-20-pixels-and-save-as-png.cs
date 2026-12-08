// Title: Generate UPC‑E barcode with 5‑digit supplement and custom spacing
// Description: Demonstrates creating a UPC‑E barcode, adding a 5‑digit supplement, adjusting the supplement spacing, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.UPCE, configure supplement data via the Parameters.Barcode.Supplement properties, and control layout details such as SupplementSpace. Developers commonly need to generate compact UPC‑E codes with additional supplemental information for retail labeling, and this snippet shows the typical API usage pattern for such scenarios.
// Prompt: Generate a UPC‑E barcode with a 5‑digit supplement, set SupplementSpace to 20 pixels, and save as PNG.
// Tags: upc-e, supplement, barcode generation, png, aspose.barcode, encode-types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a UPC‑E barcode with a 5‑digit supplement,
/// setting the supplement spacing, and saving the image as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode and writes the output file path to the console.
    /// </summary>
    static void Main(string[] args)
    {
        // Define the full path for the output PNG file
        string outputPath = Path.Combine(Environment.CurrentDirectory, "UPCE_Supplement5.png");

        // Initialize the barcode generator for UPC‑E with the main data string
        using (var generator = new BarcodeGenerator(EncodeTypes.UPCE, "0123456"))
        {
            // Assign a 5‑digit supplement to the barcode
            generator.Parameters.Barcode.Supplement.SupplementData = "12345";

            // Set the space between the main barcode and the supplement to 20 pixels
            generator.Parameters.Barcode.Supplement.SupplementSpace.Pixels = 20f;

            // Render and save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}