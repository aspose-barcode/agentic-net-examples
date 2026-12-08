// Title: Generate Patch Code III barcode on A4 page with hidden text and QR payload
// Description: Creates a Patch Code III barcode on an A4 portrait page, adds a complementary QR payload, hides the human‑readable text, and saves the result as a PNG image.
// Category-Description: This example demonstrates Aspose.BarCode generation of Patch Code symbologies combined with an extra QR barcode. It showcases the use of BarcodeGenerator, EncodeTypes.PatchCode, PatchFormat, and CodeTextParameters to control layout, supplemental data, and visibility of code text. Developers working with custom barcode pages, multi‑symbol layouts, or needing to embed QR data alongside Patch Codes will find this pattern useful for creating printable barcode assets.
// Prompt: Generate Patch III barcode on an A4 portrait page with QR payload QR_III and hide code text, then save.
// Tags: patchcode, qr, a4, png, hide-text, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a Patch Code III barcode on an A4 portrait page,
/// attach a complementary QR payload, hide the human‑readable text, and save the image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "PatchCodeIII_A4.png");

        // Create a BarcodeGenerator for Patch Code III with the primary text "Patch III".
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch III"))
        {
            // Configure the Patch Code page format to A4 portrait.
            generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.A4;

            // Add a complementary QR code containing the payload "QR_III".
            generator.Parameters.Barcode.PatchCode.ExtraBarcodeText = "QR_III";

            // Hide the human‑readable code text (no visible text under the barcode).
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Save the generated barcode page as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Patch III barcode with QR saved to: {outputPath}");
    }
}