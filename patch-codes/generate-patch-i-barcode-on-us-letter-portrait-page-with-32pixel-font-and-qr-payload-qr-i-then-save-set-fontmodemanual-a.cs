// Title: Generate Patch I barcode on US Letter page with custom font
// Description: Demonstrates creating a Patch Code (Patch I) barcode on a US Letter portrait page, adding a QR payload, and saving as PNG.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator with EncodeTypes.PatchCode. It covers setting PatchCode format, extra barcode text, code text location, and manual font sizing—common tasks when customizing barcode appearance for print or digital media.
// Prompt: Generate Patch I barcode on a US Letter portrait page with 32-pixel font and QR payload QR_I, then save. Set FontMode.Manual and a visible CodeText location.
// Tags: patchcode, barcode generation, png, fontmode.manual, codetextlocation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Patch I barcode with custom settings and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its appearance, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "PatchCodeUSLetter.png");

        // Initialize the barcode generator for PatchCode type with the text "Patch I".
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch I"))
        {
            // Set the PatchCode format to US Letter (portrait orientation).
            generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.US_Letter;

            // Add extra barcode text (QR payload) to be encoded alongside the PatchCode.
            generator.Parameters.Barcode.PatchCode.ExtraBarcodeText = "QR_I";

            // Position the human‑readable code text below the barcode.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Use manual font mode to specify an exact font size.
            generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;

            // Set the font size to 32 pixels.
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Pixels = 32f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}