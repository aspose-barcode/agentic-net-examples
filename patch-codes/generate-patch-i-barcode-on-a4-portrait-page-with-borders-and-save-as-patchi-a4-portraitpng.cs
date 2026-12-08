// Title: Generate Patch I barcode on A4 portrait page with border
// Description: Demonstrates creating a Patch Code (Patch I) barcode formatted for an A4 portrait page, adding a visible black border, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure Patch Code parameters, customize border appearance, and export the result using BarcodeGenerator, EncodeTypes, and BarCodeImageFormat. Developers working with barcode creation for print layouts or document imaging can use these APIs to produce high‑resolution barcodes with precise sizing and styling.
// Prompt: Generate Patch I barcode on an A4 portrait page with borders and save as PatchI_A4_Portrait.png.
// Tags: patchcode, barcode, generation, png, border, a4, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Patch I barcode on an A4 portrait page with a visible border and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its appearance, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "PatchI_A4_Portrait.png");

        // Initialize the barcode generator for Patch Code (Patch I) with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch I"))
        {
            // Configure the Patch Code to use the A4 portrait format.
            generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.A4;

            // Hide the human‑readable code text (optional).
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Enable a visible black border around the barcode.
            generator.Parameters.Border.Visible = true;
            generator.Parameters.Border.Width.Pixels = 2f;
            generator.Parameters.Border.Color = Color.Black;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}