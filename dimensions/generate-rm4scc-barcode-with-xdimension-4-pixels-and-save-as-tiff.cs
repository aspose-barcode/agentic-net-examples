// Title: Generate RM4SCC barcode with custom XDimension and save as TIFF
// Description: Demonstrates creating an RM4SCC barcode, setting its X-dimension to 4 pixels, and saving the image as a TIFF file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as XDimension and output format. It uses the BarcodeGenerator class with EncodeTypes.RM4SCC and BarCodeImageFormat.Tiff, a common scenario for developers needing high‑resolution barcode images for printing or archival.
// Prompt: Generate an RM4SCC barcode with XDimension 4 pixels and save as TIFF.
// Tags: rm4scc, barcode generation, xdimension, tiff, aspose.barcode, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates an RM4SCC barcode, configures its X-dimension,
/// and saves the result as a TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir); // Ensure the directory exists.

        // Build the full file path for the resulting TIFF image.
        string outputPath = Path.Combine(outputDir, "RM4SCC.tiff");

        // Initialize the barcode generator with RM4SCC symbology and sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.RM4SCC, "123456ASPOSE"))
        {
            // Set the X-dimension (module width) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a TIFF file.
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"RM4SCC barcode saved to: {outputPath}");
    }
}