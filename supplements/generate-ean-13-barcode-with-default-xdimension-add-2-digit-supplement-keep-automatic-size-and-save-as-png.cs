// Title: Generate EAN‑13 Barcode with 2‑Digit Supplement and Save as PNG
// Description: This example creates an EAN‑13 barcode using the default XDimension, adds a two‑digit supplement, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for EAN‑13 symbology, covering supplement data handling and image export. The example uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, typical for developers needing to create product barcodes with optional supplements and export them in common image formats.
// Prompt: Generate an EAN‑13 barcode with default XDimension, add 2‑digit supplement, keep automatic size, and save as PNG.
// Tags: ean13, supplement, barcode generation, png, aspose.barcode, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an EAN‑13 barcode with a 2‑digit supplement
/// and saves it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, applies supplement data,
    /// and writes the image to disk while handling any runtime exceptions.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Ean13WithSupplement.png");

        try
        {
            // Initialize the barcode generator with EAN‑13 symbology and the main data string.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.EAN13, "1234567890128"))
            {
                // Add a two‑digit supplement to the barcode.
                generator.Parameters.Barcode.Supplement.SupplementData = "12";

                // Save the generated barcode as a PNG image using default dimensions.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user that the barcode image was saved successfully.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occurred during barcode generation or saving.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}