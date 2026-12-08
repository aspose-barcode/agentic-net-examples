// Title: Generate DataBar Expanded barcode and save as PNG
// Description: Demonstrates creating a DataBar Expanded (GS1 DataBar Expanded) barcode with the text "ASPOSE", disabling GS1-only encoding, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DatabarExpanded. Developers commonly use these APIs to produce high‑density linear barcodes for retail and logistics, customizing parameters such as GS1 encoding restrictions and exporting to various image formats.
// Prompt: Generate DataBar Expanded barcode using EncodeTypes.DatabarExpanded with code "ASPOSE", disable AllowOnlyGS1Encoding, save PNG.
// Tags: databar expanded, barcode generation, png output, aspose.barcode, encode types, gs1 encoding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DataBar Expanded barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a BarcodeGenerator, configures it, and saves the barcode image.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DatabarExpanded.png");

        // Initialize generator with DataBar Expanded symbology and empty initial code text
        using (var generator = new BarcodeGenerator(EncodeTypes.DatabarExpanded, ""))
        {
            // Set the actual code text to encode
            generator.CodeText = "ASPOSE";

            // Allow non‑GS1 encoding (disable GS1‑only restriction)
            generator.Parameters.Barcode.DataBar.AllowOnlyGS1Encoding = false;

            try
            {
                // Save the generated barcode as a PNG image
                generator.Save(outputPath, BarCodeImageFormat.Png);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Output any errors that occur during generation or saving
                Console.WriteLine($"Error generating barcode: {ex.Message}");
            }
        }
    }
}