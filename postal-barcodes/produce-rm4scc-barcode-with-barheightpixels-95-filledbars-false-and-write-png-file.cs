// Title: Generate RM4SCC barcode and save as PNG
// Description: Demonstrates creating an RM4SCC barcode with custom bar height and unfilled bars, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showing how to configure barcode parameters such as bar height and filled bars using the BarcodeGenerator class. Typical use cases include generating RM4SCC barcodes for shipping or inventory labels, where developers need to customize visual appearance before exporting to common image formats like PNG.
// Prompt: Produce an RM4SCC barcode with BarHeight.Pixels 95, FilledBars false, and write PNG file.
// Tags: rm4scc, barcode, generation, png, aspose.barcode, barheight, filledbars

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an RM4SCC barcode with custom visual settings and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its appearance, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "RM4SCC.png");

        // Initialize the barcode generator with RM4SCC symbology and the data to encode
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.RM4SCC, "123456"))
        {
            // Set the bar height to 95 pixels
            generator.Parameters.Barcode.BarHeight.Pixels = 95f;

            // Configure the barcode to use unfilled (transparent) bars
            generator.Parameters.Barcode.FilledBars = false;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}