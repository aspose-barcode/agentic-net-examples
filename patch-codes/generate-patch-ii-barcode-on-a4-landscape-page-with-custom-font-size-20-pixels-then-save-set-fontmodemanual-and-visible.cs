// Title: Generate Patch Code II barcode on A4 landscape with custom font size
// Description: Demonstrates creating a Patch Code II barcode on an A4 landscape page, setting a manual font size of 20 pixels, and saving it as PNG.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure PatchCode parameters, adjust code‑text appearance, and export the barcode image. It uses BarcodeGenerator, EncodeTypes, and related parameter classes. Developers working with barcode creation, custom formatting, and image output will find similar examples useful for generating various symbologies with fine‑tuned visual settings.
// Prompt: Generate Patch II barcode on an A4 landscape page with custom font size 20 pixels, then save. Set FontMode.Manual and a visible CodeText location.
// Tags: patchcode, patchcodeii, barcode, generation, png, a4, landscape, fontmode.manual, codetext, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Patch Code II barcode on an A4 landscape page,
/// applies a manual font size of 20 pixels to the code text, and saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the output folder, configures the barcode generator,
    /// saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the temporary output directory and ensure it exists.
        string outputDir = Path.Combine(Path.GetTempPath(), "PatchCodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG image.
        string outputPath = Path.Combine(outputDir, "PatchCodeII_A4Landscape.png");

        // Initialize the barcode generator for PatchCode symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch II"))
        {
            // Set the patch format to A4 landscape.
            generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.A4_LANDSCAPE;

            // Use manual font mode so we can specify exact size.
            generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;

            // Set the font size to 20 pixels.
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Pixels = 20f;

            // Position the code text below the barcode for visibility.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}