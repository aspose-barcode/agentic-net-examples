// Title: Generate Patch IV barcode on US Letter landscape with border
// Description: This example creates a Patch IV barcode, places it on a US Letter-sized landscape page, adds a visible border, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for Patch Code symbology, covering page formatting, border styling, and image export. Developers working with barcode creation, layout customization, and file output can reference this pattern to quickly produce printable barcodes using the BarcodeGenerator, PatchCode parameters, and BarCodeImageFormat classes.
// Prompt: Generate Patch IV barcode on a US Letter landscape page with borders and save as PatchIV_USLetter_Landscape.png.
// Tags: patchcode, barcode, generation, png, us-letter, landscape, border, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Patch IV barcode on a US Letter landscape page with a visible border
/// and saving it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures page format, border, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "PatchIV_USLetter_Landscape.png");

        // Initialize the barcode generator for Patch Code symbology with the text "Patch IV".
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch IV"))
        {
            // Set the page format to US Letter landscape for Patch Code.
            generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.US_Letter_LANDSCAPE;

            // Enable and configure a black border around the barcode image.
            generator.Parameters.Border.Visible = true;
            generator.Parameters.Border.Width.Pixels = 2f;
            generator.Parameters.Border.Color = Color.Black;

            // Remove the human‑readable code text; Patch Code does not require visible text.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Patch IV barcode saved to: {outputPath}");
    }
}