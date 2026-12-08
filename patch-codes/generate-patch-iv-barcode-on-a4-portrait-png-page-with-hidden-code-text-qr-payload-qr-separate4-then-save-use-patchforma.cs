// Title: Generate Patch Code IV barcode on A4 PNG with hidden text and companion QR
// Description: This example creates a Patch Code IV barcode on an A4 portrait PNG page, hides the human‑readable code text, and embeds a companion QR code payload.
// Category-Description: Demonstrates Aspose.BarCode barcode generation focusing on Patch Code symbology. It shows how to configure PatchFormat, add ExtraBarcodeText for a secondary QR code, and control CodeText visibility using CodeLocation. Useful for developers needing multi‑symbol pages such as combined linear/2‑D barcodes in print layouts.
// Prompt: Generate Patch IV barcode on an A4 portrait PNG page with hidden code text, QR payload QR_Separate4, then save. Use PatchFormat.A4 and ExtraBarcodeText for the companion QR.
// Tags: patchcode, barcode generation, png, a4, extra barcodetext, hide codetext, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a Patch Code IV barcode on an A4 PNG page with hidden code text and a companion QR payload.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and saves it to the current directory.
    /// </summary>
    static void Main()
    {
        // Determine the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "PatchCodeIV_A4.png");

        // Initialize the barcode generator for Patch Code symbology with the main text "Patch IV".
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch IV"))
        {
            // Configure the barcode to use the A4 portrait format.
            generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.A4;

            // Set the companion QR code payload that will be printed alongside the Patch Code.
            generator.Parameters.Barcode.PatchCode.ExtraBarcodeText = "QR_Separate4";

            // Hide the human‑readable Patch Code text from the output image.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Render and save the barcode page as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Patch Code IV barcode saved to: {outputPath}");
    }
}