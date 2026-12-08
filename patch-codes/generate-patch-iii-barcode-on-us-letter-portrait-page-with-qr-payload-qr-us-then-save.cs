// Title: Generate Patch Code III barcode on US Letter with QR payload
// Description: Creates a Patch Code III barcode formatted for a US Letter portrait page, adds a complementary QR payload, and saves the result as a PNG image.
// Category-Description: This example demonstrates Aspose.BarCode generation of a Patch Code symbology combined with an extra QR barcode. It uses the BarcodeGenerator class with EncodeTypes.PatchCode, configures PatchFormat, sets extra barcode text, and customizes code text visibility. Developers working with barcode creation for print layouts, document stamping, or packaging can reference this pattern for multi‑symbology outputs.
// Prompt: Generate Patch III barcode on a US Letter portrait page with QR payload QR_US, then save.
// Tags: patchcode, qr, barcode generation, png, aspose.barcode, encode types, patch format, extra barcode text

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a Patch Code III barcode formatted for US Letter portrait
/// with an additional QR payload, then save the image to disk.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, configures the barcode generator,
    /// saves the barcode image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the output folder relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        if (!Directory.Exists(outputDir))
        {
            // Create the folder if it does not already exist.
            Directory.CreateDirectory(outputDir);
        }

        // Full file path for the generated PNG image.
        string outputPath = Path.Combine(outputDir, "PatchCodeIII_USLetter.png");

        // Initialize the barcode generator for Patch Code symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch III"))
        {
            // Configure the barcode to use US Letter portrait format.
            generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.US_Letter;

            // Add a complementary QR code payload.
            generator.Parameters.Barcode.PatchCode.ExtraBarcodeText = "QR_US";

            // Hide the human‑readable text of the Patch Code (optional).
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}