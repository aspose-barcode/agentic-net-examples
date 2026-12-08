// Title: Generate MSI Barcode and Save as PNG
// Description: Demonstrates creating an MSI barcode with numeric data and saving it as a PNG image file.
// Category-Description: Shows how to use Aspose.BarCode to generate barcodes. The example uses BarcodeGenerator with EncodeTypes.MSI, saves the image via BarCodeImageFormat. Typical use cases include creating product codes, inventory tags, or any MSI symbology output for web or desktop applications. Developers often need to specify data, choose symbology, and export to common image formats.
// Prompt: Create an MSI barcode with numeric data "123456" and save as PNG.
// Tags: msi, barcode, generation, png, aspose.barcode, encode-types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an MSI barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "msi.png");

        // Create a BarcodeGenerator for MSI symbology with the numeric data "123456".
        using (var generator = new BarcodeGenerator(EncodeTypes.MSI, "123456"))
        {
            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Write the location of the saved barcode image to the console.
        Console.WriteLine($"MSI barcode saved to: {outputPath}");
    }
}