// Title: Generate Patch Code VI barcode on US Letter landscape with hidden code text
// Description: Creates a Patch Code VI barcode, hides the human‑readable text, formats the page as US Letter landscape, and saves it as a PNG image.
// Category-Description: This example demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class with EncodeTypes.PatchCode. It shows how to configure page layout (US Letter landscape), suppress the code text display, and export the result to a PNG file. Developers working with barcode creation, especially for printing on standard paper sizes, can use these patterns to produce barcodes for packaging, shipping labels, or documentation.
// Prompt: Generate Patch VI barcode on a US Letter landscape page with hidden code text , then save.
// Tags: patchcode, barcode, generation, png, us-letter, landscape, hide-code-text, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Patch Code VI barcode on a US Letter landscape page,
/// hiding the human‑readable code text, and saving the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the output directory, configures the barcode,
    /// and writes the image file to disk.
    /// </summary>
    static void Main()
    {
        // Determine the output folder relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");

        // Ensure the output directory exists.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the generated PNG file.
        string outputPath = Path.Combine(outputDir, "PatchCodeVI.png");

        // Initialize the barcode generator for Patch Code VI.
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch VI"))
        {
            // Configure the page format to US Letter landscape.
            generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.US_Letter_LANDSCAPE;

            // Hide the human‑readable code text (no text displayed under the barcode).
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Patch VI barcode saved to: {outputPath}");
    }
}