// Title: Generate Patch I barcode with companion QR on A4 PNG
// Description: Demonstrates creating a Patch Code (Patch I) barcode on an A4‑sized portrait PNG image, adding a separate QR payload, hiding the human‑readable text, and saving the result.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure PatchCode parameters such as PatchFormat and ExtraBarcodeText, control CodeText visibility, and export to common image formats. Developers working with custom barcode layouts, multi‑symbol pages, or document‑level barcode placement will find these APIs useful.
// Prompt: Generate Patch I barcode on an A4 portrait PNG page with QR payload QR_Separate, hide code text, then save. Use PatchFormat.A4 and ExtraBarcodeText for the companion QR.
// Tags: patchcode, qr, barcode generation, png, aspose.barcode, patchformat, extrabarcodetext, codetextvisibility

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a Patch I barcode with an accompanying QR code on an A4 PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures parameters, and saves the image.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "PatchCodeA4WithQR.png");

        // Initialize generator for PatchCode symbology with the main payload "Patch I"
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch I"))
        {
            // Set the patch format to A4 (portrait)
            generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.A4;

            // Add a separate QR code payload
            generator.Parameters.Barcode.PatchCode.ExtraBarcodeText = "QR_Separate";

            // Hide human‑readable text for the main barcode
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}