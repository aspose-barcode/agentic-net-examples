// Title: Generate Micro PDF417 barcode with custom columns and rows
// Description: Demonstrates configuring a Micro PDF417 barcode to use 2 columns and 20 rows, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.MicroPdf417. Developers often need to customize barcode dimensions such as columns and rows for specific scanning requirements, and then export the result to common image formats like PNG. The snippet highlights typical API usage for setting barcode parameters and saving the output.
// Prompt: Configure Micro PDF417 to use 2 columns and 20 rows, generate barcode, and save as PNG.
// Tags: micro-pdf417, barcode, generation, png, aspose.barcode, encode-types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Micro PDF417 barcode with specific column and row settings
/// and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Configures the barcode generator, sets dimensions, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MicroPdf417_2x20.png");

        // Create a BarcodeGenerator for the MicroPdf417 symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.MicroPdf417, "ASPOSE"))
        {
            // Set the X-dimension (module width) to 2 pixels for better visual clarity.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Configure the Micro PDF417 specific parameters: 2 columns and 20 rows.
            generator.Parameters.Barcode.Pdf417.Columns = 2;
            generator.Parameters.Barcode.Pdf417.Rows = 20;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}