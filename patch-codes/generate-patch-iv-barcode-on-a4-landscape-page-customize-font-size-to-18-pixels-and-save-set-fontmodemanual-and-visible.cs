// Title: Generate Patch IV barcode on A4 landscape with custom font size
// Description: Demonstrates creating a Patch Code IV barcode, setting the page to A4 landscape, customizing the code‑text font size to 18 pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure page layout, code‑text appearance, and output format using the BarcodeGenerator API. It showcases key classes such as BarcodeGenerator, EncodeTypes, PatchFormat, FontMode, and CodeLocation, which developers commonly use to produce printable barcodes with precise visual settings.
// Prompt: Generate Patch IV barcode on an A4 landscape page, customize font size to 18 pixels, and save. Set FontMode.Manual and a visible CodeText location.
// Tags: patchcode, barcode-generation, a4-landscape, font-customization, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a Patch Code IV barcode on an A4 landscape page with custom font settings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, applies formatting, and saves it as a PNG file.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "PatchCodeIV.png");

        // Initialize the generator for a Patch Code IV barcode with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch IV"))
        {
            // Set the page format to A4 landscape.
            generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.A4_LANDSCAPE;

            // Use manual font mode and set the font size to 18 pixels.
            generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Pixels = 18f;

            // Position the code text below the barcode to ensure it is visible.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Patch IV barcode saved to: {outputPath}");
    }
}