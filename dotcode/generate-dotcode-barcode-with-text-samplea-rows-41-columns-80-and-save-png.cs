// Title: Generate DotCode barcode and save as PNG
// Description: Demonstrates creating a DotCode barcode with specific dimensions and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure DotCode parameters such as rows and columns using the BarcodeGenerator class. Typical use cases include generating high‑density 2‑D barcodes for inventory or tracking systems. Developers often need to customize size, encode data, and export the barcode to common image formats.
// Prompt: Generate a DotCode barcode with text 'SampleA', rows 41, columns 80, and save PNG.
// Tags: dotcode, barcode, generation, png, aspnet, aspnetcore, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DotCode barcode with custom rows and columns and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its size, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeSample.png");

        // Initialize the barcode generator for DotCode symbology with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "SampleA"))
        {
            // Set the number of rows and columns for the DotCode matrix.
            generator.Parameters.Barcode.DotCode.Rows = 41;
            generator.Parameters.Barcode.DotCode.Columns = 80;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}