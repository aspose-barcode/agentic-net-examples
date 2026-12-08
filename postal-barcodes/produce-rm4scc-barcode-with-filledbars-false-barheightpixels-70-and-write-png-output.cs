// Title: Generate RM4SCC barcode and save as PNG
// Description: Demonstrates creating an RM4SCC barcode with custom appearance settings and exporting it to a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class to configure barcode parameters such as FilledBars and BarHeight, and to save the result in various image formats. Typical use cases include generating shipping labels, inventory tags, or any application requiring RM4SCC symbology. Developers often need to customize visual properties and output formats, which this snippet showcases.
// Prompt: Produce an RM4SCC barcode with FilledBars false, BarHeight.Pixels 70, and write PNG output.
// Tags: rm4scc,barcode,generation,filledbars,barheight,png,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an RM4SCC barcode with specific visual settings
/// and saves it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Creates a barcode, configures its appearance, saves it to disk, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "RM4SCC.png");

        // Initialize the barcode generator with RM4SCC symbology and the data to encode.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.RM4SCC, "123456"))
        {
            // Set visual properties: unfilled bars and a height of 70 pixels.
            generator.Parameters.Barcode.FilledBars = false;
            generator.Parameters.Barcode.BarHeight.Pixels = 70f;

            // Save the generated barcode image as PNG to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}