// Title: Generate Auto DotCode barcode with reader initialization flag
// Description: Demonstrates creating a DotCode barcode with the text "ReaderInit", enabling the reader‑initialization feature, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure DotCode specific parameters such as IsReaderInitialization. It uses the BarcodeGenerator class together with EncodeTypes and BarCodeImageFormat to produce image files. Developers working with industrial barcodes often need to embed initialization flags for hardware scanners, and this snippet shows the typical steps for setting up and exporting the barcode.
// Prompt: Generate an Auto DotCode barcode with text 'ReaderInit', enable IsReaderInitialization, and save PNG.
// Tags: dotcode, barcode generation, reader initialization, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Entry point for the DotCode barcode generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a DotCode barcode with reader‑initialization enabled and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeReaderInit.png");

        // Create a barcode generator for DotCode symbology with the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "ReaderInit"))
        {
            // Set the module (dot) size in pixels (optional)
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Enable the hardware reader initialization flag for DotCode
            generator.Parameters.Barcode.DotCode.IsReaderInitialization = true;

            // Save the generated barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}