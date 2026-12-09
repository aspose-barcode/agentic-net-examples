// Title: Generate DotCode barcode with Auto mode and reader initialization
// Description: Demonstrates how to create a DotCode barcode using Aspose.BarCode, set the encoding mode to Auto, enable reader initialization, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical scenarios include creating barcodes for product packaging, inventory tracking, and mobile scanning applications. Developers often need to configure specific symbology settings such as encoding mode and reader initialization to meet scanning requirements.
// Prompt: Generate a DotCode barcode with Auto mode, enable IsReaderInitialization, and save PNG.
// Tags: dotcode, barcode, generation, png, aspose.barcode, encode, auto-mode, reader-initialization

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DotCode barcode with Auto encoding mode,
/// enables reader initialization, and saves the image as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        // Ensure the output directory exists.
        Directory.CreateDirectory(outputDir);
        // Build the full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "dotcode_auto.png");

        // Create a BarcodeGenerator for DotCode symbology with the desired text.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.DotCode, "Sample"))
        {
            // Set the DotCode encoding mode to Auto, allowing the library to choose the optimal mode.
            gen.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Auto;
            // Enable reader initialization to embed additional data for scanner initialization.
            gen.Parameters.Barcode.DotCode.IsReaderInitialization = true;
            // Save the generated barcode as a PNG image.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}