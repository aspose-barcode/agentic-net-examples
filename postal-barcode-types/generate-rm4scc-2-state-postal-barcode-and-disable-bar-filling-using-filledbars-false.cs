// Title: Generate RM4SCC barcode with empty bars
// Description: Demonstrates creating an RM4SCC 2‑state postal barcode and disabling bar filling.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.RM4SCC to produce postal barcodes. Typical use cases include generating machine‑readable mail items where visual appearance (e.g., empty bars) must be customized. Developers often need to adjust dimensions, bar filling, and output formats using the Parameters property and save the result with BarCodeImageFormat.
// Prompt: Generate an RM4SCC 2‑state postal barcode and disable bar filling using FilledBars false.
// Tags: rm4scc, barcode, generation, emptybars, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates an RM4SCC barcode with empty (unfilled) bars
/// and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working folder
        string outputDir = Path.Combine(Environment.CurrentDirectory, "Output");
        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);
        // Build the full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "RM4SCC_EmptyBars.png");

        // Initialize the barcode generator for RM4SCC symbology with the desired data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.RM4SCC, "123456ASPOSE"))
        {
            // Set the X dimension (module width) to 4 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            // Disable filling of the bars (2‑state barcode with empty bars)
            generator.Parameters.Barcode.FilledBars = false;
            // Save the generated barcode image to the specified path in PNG format
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}