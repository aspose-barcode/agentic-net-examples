// Title: Generate Code128 Barcode with Custom Background and Save as TIFF
// Description: Demonstrates setting a custom background color for a Code128 barcode using Aspose.BarCode, then saving the image as a TIFF file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to configure BaseGenerationParameters (e.g., BackColor) with the BarcodeGenerator class. Typical use cases include creating printable barcodes with custom styling for inventory, shipping, or retail applications. Developers often need to adjust visual properties and export to various image formats such as TIFF, PNG, or JPEG.
// Prompt: Assign BaseGenerationParameters.BackColor Color.FromArgb(255,200,150), generate barcode, and save TIFF.
// Tags: code128, background-color, tiff, barcode-generation, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode with a custom background color and saves it as a TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, saves it, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output TIFF file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.tiff");

        // Create a BarcodeGenerator for Code128 symbology with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Set a custom background color using an ARGB value (255, 200, 150).
            generator.Parameters.BackColor = Color.FromArgb(255, 200, 150);

            // Save the generated barcode image as a TIFF file to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}