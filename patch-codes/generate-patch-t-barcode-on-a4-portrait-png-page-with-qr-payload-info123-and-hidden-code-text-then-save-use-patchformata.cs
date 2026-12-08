// Title: Generate Patch T barcode on A4 PNG with hidden text and companion QR
// Description: Demonstrates creating a Patch Code T barcode on an A4 portrait PNG, hiding the human‑readable text, and adding a complementary QR code payload.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to configure PatchCode parameters such as PatchFormat and ExtraBarcodeText. Developers use these APIs to produce combined barcodes for packaging, document security, or product tracking, where a primary barcode is paired with a secondary QR code.
// Prompt: Generate Patch T barcode on an A4 portrait PNG page with QR payload Info123 and hidden code text, then save. Use PatchFormat.A4 and ExtraBarcodeText for the companion QR.
// Tags: patchcode, qr, png, a4, hiddentext, aspose.barcode, barcode-generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Patch Code T barcode on an A4 PNG, hides the code text,
/// and adds a companion QR code payload using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and saves it to the current directory.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current working directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "PatchCodeT_A4.png");

        // Initialize the barcode generator for PatchCode symbology with the main text "Patch T"
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch T"))
        {
            // Configure the barcode to use A4 portrait format
            generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.A4;

            // Set the extra barcode text that will be encoded as a QR code companion
            generator.Parameters.Barcode.PatchCode.ExtraBarcodeText = "Info123";

            // Hide the human‑readable text of the primary Patch Code
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Render and save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Patch T barcode saved to: {outputPath}");
    }
}