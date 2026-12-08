// Title: Generate Code128 barcode with Swiss additional-service code
// Description: Creates a PNG image of a Code128 barcode encoding the Swiss additional-service code "0327" and saves it to an output folder.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Code128 to produce barcodes for shipping and logistics. Typical use cases include creating machine‑readable labels for postal services, inventory tracking, and document management. Developers often need to configure dimensions, format, and output location, which this snippet demonstrates.
// Prompt: Generate a Code128 PNG containing the documented Swiss additional-service code "0327".
// Tags: barcode, code128, png, aspose.barcode, generation, swiss, additional-service

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode containing the Swiss additional-service code "0327".
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode image and saves it to the output directory.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");

        // Ensure the output directory exists; create it if it does not.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build the full file path for the resulting PNG image.
        string outputPath = Path.Combine(outputDir, "SwissPostAdditionalServiceCode128.png");

        // Initialize the barcode generator with Code128 symbology and the data "0327".
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "0327"))
        {
            // Set the X dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Set the barcode height to 40 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 40f;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}