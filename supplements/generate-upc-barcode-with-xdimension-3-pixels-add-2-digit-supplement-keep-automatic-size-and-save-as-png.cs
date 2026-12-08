// Title: Generate UPC-A Barcode with 2-Digit Supplement and Custom XDimension
// Description: This example creates a UPC‑A barcode, sets the X‑dimension to 3 pixels, adds a 2‑digit supplement, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode generation for product labeling scenarios. It showcases the use of EncodeTypes, BarcodeGenerator, and barcode parameters such as XDimension and Supplement. Developers creating retail or inventory barcodes often need to customize size, add supplements, and export to common image formats; this snippet provides a concise reference for those tasks.
// Prompt: Generate a UPC‑A barcode with XDimension 3 pixels, add 2‑digit supplement, keep automatic size, and save as PNG.
// Tags: upc-a, barcode, supplement, xdimension, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a UPC‑A barcode with a 2‑digit supplement,
/// custom X‑dimension, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "UPC_A_With_Supplement.png");

        // Initialize the barcode generator for UPC‑A symbology with the main data string.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.UPCA, "123456789012"))
        {
            // Set the X‑dimension (module width) to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Add a 2‑digit supplement to the barcode.
            generator.Parameters.Barcode.Supplement.SupplementData = "12";

            // Save the generated barcode image as PNG.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}