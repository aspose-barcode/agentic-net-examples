// Title: Generate DotCode barcode with custom rows and auto encode mode
// Description: Demonstrates creating a DotCode barcode in Auto mode, setting the number of rows to 9, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure DotCode specific parameters such as rows and encode mode using the BarcodeGenerator class. Developers commonly use these APIs to produce high‑density 2‑D barcodes for inventory, tracking, and data‑matrix applications. The snippet shows typical usage of EncodeTypes, DotCodeEncodeMode, and BarCodeImageFormat for creating and exporting barcodes.
// Prompt: Generate a DotCode barcode in Auto mode with text 'Data123', set rows to 9, and save PNG.
// Tags: dotcode, barcode, generation, png, rows, encode-mode, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DotCode barcode with custom settings and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a DotCode barcode, configures rows and encode mode, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeRows9.png");

        try
        {
            // Initialize the barcode generator with DotCode symbology and the desired text.
            using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.DotCode, "Data123"))
            {
                // Set the number of rows for the DotCode barcode to 9.
                gen.Parameters.Barcode.DotCode.Rows = 9;

                // Use Auto mode for encoding, allowing the library to choose the optimal settings.
                gen.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Auto;

                // Save the generated barcode as a PNG image to the specified path.
                gen.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user that the barcode was saved successfully.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}