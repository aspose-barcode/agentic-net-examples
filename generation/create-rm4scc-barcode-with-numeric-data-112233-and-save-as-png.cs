// Title: Generate RM4SCC Barcode and Save as PNG
// Description: Demonstrates creating an RM4SCC barcode with numeric data "112233" and saving it as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.RM4SCC to produce barcodes. Typical use cases include encoding shipping or inventory data in RM4SCC format and exporting the result to common image formats such as PNG. Developers often need to set barcode parameters like X‑Dimension before saving the image using BarCodeImageFormat.
// Prompt: Create an RM4SCC barcode with numeric data "112233" and save as PNG.
// Tags: rm4scc, barcode, generation, png, aspose.barcode, encode-types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an RM4SCC barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "RM4SCC.png");

        // Create a BarcodeGenerator for RM4SCC symbology with the specified numeric data.
        using (var generator = new BarcodeGenerator(EncodeTypes.RM4SCC, "112233"))
        {
            // Set the X-dimension (module width) to 4 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}