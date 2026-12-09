// Title: Generate DotCode barcode with Structured Append and save PNG
// Description: Demonstrates how to enable Structured Append for a DotCode barcode, set the barcode count and ID, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of the BarcodeGenerator class with DotCode symbology. It shows how to configure Structured Append parameters, a feature useful for splitting data across multiple barcodes, and how to export the barcode to a common image format. Developers working with multi‑part barcodes or needing precise control over barcode metadata will find this pattern valuable.
// Prompt: Enable structured append with StructuredAppendModeBarcodesCount 12 and StructuredAppendModeBarcodeId 7, generate barcode, and save PNG.
// Tags: dotcode, structured append, barcode generation, png, aspose.barcode, encode types

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a DotCode barcode with Structured Append enabled and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Configures the barcode generator, enables Structured Append, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file name
        string outputPath = "DotCodeStructuredAppend.png";

        // Create a BarcodeGenerator for DotCode symbology with the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "Aspose"))
        {
            // Set the module size (optional, improves visual clarity)
            generator.Parameters.Barcode.XDimension.Pixels = 10;

            // Enable Structured Append and specify the total barcode count and the current barcode ID
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 12;
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 7;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}