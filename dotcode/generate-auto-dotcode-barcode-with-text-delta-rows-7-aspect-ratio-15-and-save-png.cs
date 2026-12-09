// Title: Generate Auto DotCode barcode and save as PNG
// Description: Demonstrates creating an Auto DotCode barcode with custom rows and aspect ratio, then saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.DotCode. Developers commonly generate DotCode barcodes for high‑density data encoding, adjusting parameters such as rows and aspect ratio to meet specific layout requirements. The example illustrates typical steps: initializing the generator, configuring barcode parameters, and exporting the image.
// Prompt: Generate an Auto DotCode barcode with text 'Delta', rows 7, aspect ratio 1.5, and save PNG.
// Tags: dotcode, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates an Auto DotCode barcode with specific settings and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");

        // Ensure the output directory exists.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Define the full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "DeltaDotCode.png");

        // Initialize the barcode generator for DotCode symbology with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "Delta"))
        {
            // Optional: set the module (X) dimension to control barcode size.
            generator.Parameters.Barcode.XDimension.Point = 2f;

            // Configure the number of rows for the DotCode barcode.
            generator.Parameters.Barcode.DotCode.Rows = 7;

            // Set the aspect ratio to achieve the required visual proportion.
            generator.Parameters.Barcode.DotCode.AspectRatio = 1.5f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}