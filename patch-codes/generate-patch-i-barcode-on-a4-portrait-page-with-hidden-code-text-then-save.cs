// Title: Generate Patch I barcode on A4 page with hidden code text
// Description: Creates a Patch Code (Patch I) barcode formatted for an A4 page, hides the human‑readable code text, and saves it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, demonstrating how to use the BarcodeGenerator class with EncodeTypes.PatchCode to produce printable barcodes. Typical use cases include generating barcodes for documents, labels, or packaging where specific layout formats (e.g., A4) and visual customization (e.g., hiding code text) are required. Developers often need to configure barcode parameters, set output image formats, and manage file system paths for saving results.
// Prompt: Generate Patch I barcode on an A4 portrait page with hidden code text, then save.
// Tags: patchcode, a4, barcode, generation, png, hiddencodetext, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a Patch I barcode formatted for an A4 page,
/// hide the human‑readable code text, and save the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the output directory, configures the barcode,
    /// saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define a temporary folder to store the generated image.
        string outputDir = Path.Combine(Path.GetTempPath(), "PatchCodeExample");
        Directory.CreateDirectory(outputDir);

        // Full file path for the resulting PNG image.
        string outputPath = Path.Combine(outputDir, "PatchCodeA4.png");

        // Initialize the barcode generator for Patch Code (Patch I) with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch I"))
        {
            // Set the barcode format to A4 (portrait orientation).
            generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.A4;

            // Hide the human‑readable code text from the image.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Patch I barcode saved to: {outputPath}");
    }
}