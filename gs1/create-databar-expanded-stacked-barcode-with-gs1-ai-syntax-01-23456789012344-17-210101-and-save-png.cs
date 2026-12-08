// Title: Generate DataBar Expanded Stacked GS1 barcode and save as PNG
// Description: Demonstrates creating a DataBar Expanded Stacked barcode with GS1 AI syntax and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator with EncodeTypes.DatabarExpandedStacked. It shows setting module size, enabling GS1 validation, and exporting the barcode to a PNG file—common tasks for developers needing high‑density product barcodes in retail or logistics applications.
// Prompt: Create DataBar Expanded Stacked barcode with GS1 AI syntax "(01)23456789012344(17)210101" and save PNG.
// Tags: databar expanded stacked, gs1, barcode generation, png, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Program entry point for generating a DataBar Expanded Stacked GS1 barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Generates the barcode using Aspose.BarCode, configures necessary parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DatabarExpandedStacked.png");
        // GS1 AI formatted data to encode
        string codeText = "(01)23456789012344(17)210101";

        // Initialize the barcode generator with the desired symbology and data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DatabarExpandedStacked, codeText))
        {
            // Set the module (X) dimension to 2 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            // Restrict encoding to GS1-compliant DataBar format
            generator.Parameters.Barcode.DataBar.AllowOnlyGS1Encoding = true;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}