// Title: Generate PNG barcode with custom XDimension and resolution
// Description: This example creates a Code128 barcode, configures its XDimension unit to 0.75 point, sets the image resolution to 96 dpi, and saves the result as a PNG file.
// Category-Description: Aspose.BarCode generation examples illustrate how to produce barcodes programmatically using the BarcodeGenerator class. Typical scenarios include creating product labels, inventory tags, and QR codes for mobile scanning. Developers often adjust parameters such as symbology, size, resolution, and image format to meet printing and display requirements.
// Prompt: Generate a PNG barcode using its XDimension Unit with Document set to 0.75 at 96 dpi.
// Tags: code128, barcode generation, png, xdimension, resolution, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a PNG barcode with a specific XDimension and resolution using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a Code128 barcode, configures dimensions and resolution, saves it as PNG, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the BarcodeGenerator with Code128 symbology and the data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the XDimension (module width) to 0.75 point.
            generator.Parameters.Barcode.XDimension.Point = 0.75f;

            // Define the image resolution (DPI) for the generated barcode.
            generator.Parameters.Resolution = 96f;

            // Save the barcode image as PNG to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode file.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}