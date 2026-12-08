// Title: Generate Auto DotCode barcode with custom dimensions and save as PNG
// Description: Demonstrates creating an Auto DotCode barcode with specific rows, columns, aspect ratio, and reader initialization, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure DotCode parameters such as rows, columns, aspect ratio, and the IsReaderInitialization flag using the BarcodeGenerator class. Typical use cases include generating high‑density DotCode symbols for inventory or tracking applications where precise layout control is required. Developers often need to customize these settings before rendering the barcode to common image formats.
// Prompt: Generate an Auto DotCode barcode with text 'FullCombo', rows 41, columns 80, aspect ratio 1.5, enable IsReaderInitialization, and save PNG.
// Tags: dotcode, barcode, generation, png, aspnet, aspose.barcode, encoding, image

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an Auto DotCode barcode with custom parameters and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a BarcodeGenerator, configures DotCode settings, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file
        string outputPath = Path.Combine(Environment.CurrentDirectory, "FullComboDotCode.png");

        // Initialize the barcode generator with DotCode symbology and the desired text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "FullCombo"))
        {
            // Set the X-dimension (module size) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 3;

            // Configure DotCode-specific parameters
            generator.Parameters.Barcode.DotCode.Rows = 41;               // Number of rows
            generator.Parameters.Barcode.DotCode.Columns = 80;            // Number of columns
            generator.Parameters.Barcode.DotCode.AspectRatio = 1.5f;      // Width-to-height ratio
            generator.Parameters.Barcode.DotCode.IsReaderInitialization = true; // Enable reader initialization

            // Render and save the barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}