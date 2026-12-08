// Title: Generate Patch IV barcode with complementary QR code on A4 PNG
// Description: Demonstrates creating a Patch Code IV barcode on an A4 portrait page and adding a QR code containing custom data, then saving as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to configure PatchCode parameters such as PatchFormat and ExtraBarcodeText. It illustrates typical use cases like combining a Patch Code with a companion QR code for enhanced data encoding, using the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Developers often need to generate multi‑symbol barcodes for packaging, tracking, or authentication scenarios.
// Prompt: Generate Patch IV barcode on an A4 portrait PNG page with complementary QR code containing QRData, and save. Use PatchFormat.A4 and ExtraBarcodeText for the companion QR.
// Tags: patchcode, qr, png, a4, barcode generation, aspose.barcode, extra-barcode-text

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Patch Code IV barcode with an accompanying QR code and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, configures PatchCode settings, and writes the image to a temporary folder.
    /// </summary>
    static void Main()
    {
        // Build a temporary output directory for the generated image
        string outputDir = Path.Combine(Path.GetTempPath(), "PatchCodeExample");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "PatchCodeIV_WithQR.png");

        // Initialize the barcode generator for PatchCode with the desired code text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch IV"))
        {
            // Configure Patch Code to use A4 format and embed a complementary QR code with custom data
            generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.A4;
            generator.Parameters.Barcode.PatchCode.ExtraBarcodeText = "QRData";

            // Hide the human‑readable text for the Patch Code (optional)
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Ensure the generator uses the correct code text for Patch IV
            generator.CodeText = "Patch IV";

            // Save the generated barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved
        Console.WriteLine($"Patch IV barcode with QR saved to: {outputPath}");
    }
}