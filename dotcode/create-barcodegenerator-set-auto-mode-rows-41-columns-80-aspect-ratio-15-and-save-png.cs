// Title: Generate DotCode Barcode with Auto Mode and Custom Dimensions
// Description: Demonstrates creating a DotCode barcode using Aspose.BarCode, configuring auto encoding, specific rows, columns, and aspect ratio, then saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.DotCode. It covers setting DotCode-specific parameters such as EncodeMode, Rows, Columns, and AspectRatio—common tasks when developers need to produce high‑density 2D barcodes for packaging, inventory, or tracking applications. Typical use cases include customizing barcode size and appearance before exporting to image formats.
// Prompt: Create a BarcodeGenerator, set Auto mode, rows 41, columns 80, aspect ratio 1.5, and save PNG.
// Tags: dotcode, barcode, generation, png, aspose.barcode, encode-mode, dimensions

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
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCode_Auto.png");

        // Initialize the BarcodeGenerator with DotCode symbology and sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "Sample Text"))
        {
            // Configure DotCode-specific parameters.

            // Set encoding mode to Auto so the generator chooses the optimal mode.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Auto;

            // Define the matrix size: 41 rows and 80 columns.
            generator.Parameters.Barcode.DotCode.Rows = 41;
            generator.Parameters.Barcode.DotCode.Columns = 80;

            // Adjust the visual aspect ratio of the barcode modules.
            generator.Parameters.Barcode.DotCode.AspectRatio = 1.5f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}