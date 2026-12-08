// Title: Generate Interleaved 2 of 5 barcode with 5‑digit supplement and custom supplement spacing
// Description: This example creates an Interleaved 2‑of‑5 barcode, adds a five‑digit supplemental code, sets the supplement spacing to 40 pixels, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for numeric symbologies. It uses BarcodeGenerator, EncodeTypes, and barcode parameters such as Supplement and XDimension. Typical use cases include creating shipping labels, inventory tags, or any application that requires Interleaved 2‑of‑5 barcodes with supplemental data. Developers often need to adjust supplement spacing, module size, and export formats, which this example illustrates.
// Prompt: Generate an Interleaved 2‑of‑5 barcode with a 5‑digit supplement, set SupplementSpace to 40 pixels, and save as PNG.
// Tags: interleaved2of5, supplement, barcode generation, png, aspose.barcode, xdimension, supplementspace

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an Interleaved 2 of 5 barcode with a supplemental code
/// and saves it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures supplement settings,
    /// and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Interleaved2of5_Supplement5.png");

        // Initialize the barcode generator with Interleaved2of5 symbology and main data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Interleaved2of5, "1234567890"))
        {
            // Set the 5‑digit supplemental data.
            generator.Parameters.Barcode.Supplement.SupplementData = "12345";

            // Configure the space between the main barcode and the supplement (40 pixels).
            generator.Parameters.Barcode.Supplement.SupplementSpace.Pixels = 40f;

            // Optionally adjust the X dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}