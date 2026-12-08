// Title: Generate DotCode Barcode with 7 Rows and Save as PNG
// Description: Demonstrates creating a DotCode barcode using Aspose.BarCode, configuring auto encode mode and 7 rows, then saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.DotCode. It covers setting specific DotCode parameters such as EncodeMode and Rows, which are common tasks when developers need to customize 2D barcode layouts for printing or digital display. Typical use cases include product labeling, inventory tracking, and mobile scanning solutions where DotCode is preferred.
// Prompt: Create a BarcodeGenerator with EncodeTypes.DotCode, set Auto mode, set rows to 7, and save PNG.
// Tags: dotcode, barcode, generation, png, aspose.barcode, encode-types, dotcodeencodemode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DotCode barcode with 7 rows and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeRows7.png");

        // Initialize the BarcodeGenerator with DotCode symbology and the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "Aspose"))
        {
            // Set the DotCode encoding mode to Auto, allowing the library to choose the optimal mode.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Auto;

            // Configure the barcode to have exactly 7 rows.
            generator.Parameters.Barcode.DotCode.Rows = 7;

            // Render and save the barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}