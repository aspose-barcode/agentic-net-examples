// Title: Generate Standard 2-of-5 Barcode with Supplement and Save as PNG
// Description: Demonstrates creating a Standard 2‑of‑5 barcode, setting XDimension to 2 pixels, adding a 5‑digit supplement, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension and supplement data using the BarcodeGenerator class. Typical use cases include generating machine‑readable labels for inventory, shipping, or retail applications where Standard 2‑of‑5 symbology is required. Developers often need to customize size, add supplements, and export the barcode to common image formats.
// Prompt: Generate a Standard 2‑of‑5 barcode with XDimension 2 pixels, add 5‑digit supplement, keep automatic size, and save as PNG.
// Tags: standard2of5, barcode, generation, supplement, png, xdimension, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Standard 2‑of‑5 barcode with a supplement,
/// configures its XDimension, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, applies settings, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system's temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "Standard2of5.png");

        // Initialize the barcode generator with the Standard2of5 symbology and base data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Standard2of5, "1234567890"))
        {
            // Set the XDimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Add a 5‑digit supplement to the barcode.
            generator.Parameters.Barcode.Supplement.SupplementData = "12345";

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}