// Title: Generate UPC‑E barcode with 5‑digit supplement and custom X‑dimension
// Description: Demonstrates creating a UPC‑E barcode, setting a 4‑pixel X‑dimension, adding a 5‑digit supplement, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as XDimension and supplement data using the BarcodeGenerator class. Typical use cases include creating compact product barcodes with additional information for retail and inventory systems. Developers often need to customize size, add supplements, and export barcodes to common image formats.
// Prompt: Generate a UPC‑E barcode with XDimension 4 pixels, add 5‑digit supplement, keep automatic size, and save as PNG.
// Tags: upc-e, barcode generation, xdimension, supplement, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a UPC‑E barcode with a 5‑digit supplement,
/// custom X‑dimension, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "UPCE_With_Supplement.png");

        // UPC‑E code to be encoded in the barcode.
        string upcECode = "0123456";

        // Initialize the barcode generator with UPC‑E symbology and the data string.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.UPCE, upcECode))
        {
            // Set the X‑dimension (module width) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Add a 5‑digit supplement to the barcode.
            generator.Parameters.Barcode.Supplement.SupplementData = "12345";

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}