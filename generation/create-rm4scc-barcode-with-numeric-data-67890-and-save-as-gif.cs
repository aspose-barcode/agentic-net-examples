// Title: Generate RM4SCC barcode and save as GIF
// Description: Demonstrates creating an RM4SCC barcode with numeric data "67890" and saving it as a GIF image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showing how to use the BarcodeGenerator class with EncodeTypes.RM4SCC to produce a barcode image. Typical use cases include generating shipping, inventory, or tracking codes in RM4SCC format and exporting them to common image formats such as GIF. Developers often need to configure dimensions, bar height, and output format when integrating barcode creation into automated workflows.
// Prompt: Create an RM4SCC barcode with numeric data "67890" and save as GIF.
// Tags: rm4scc, barcode generation, gif, aspose.barcode, encode types, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating an RM4SCC barcode and saving it as a GIF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output GIF file in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "RM4SCC_67890.gif");

        // Initialize the barcode generator with RM4SCC symbology and the numeric data "67890"
        using (var generator = new BarcodeGenerator(EncodeTypes.RM4SCC, "67890"))
        {
            // Set the X-dimension (module width) to 4 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Set the bar height to 50 pixels
            generator.Parameters.Barcode.BarHeight.Pixels = 50;

            // Save the generated barcode as a GIF image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Gif);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}