// Title: Generate Patch I barcode on A4 portrait page with hidden code text and QR payload
// Description: Demonstrates creating a Patch Code (Patch I) barcode formatted for an A4 portrait page, embedding a QR payload, hiding the human‑readable code text, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on PatchCode symbology and composite barcode creation. It showcases the use of BarcodeGenerator, EncodeTypes, PatchFormat, and CodeLocation classes to configure layout, add complementary data, and control text visibility—common tasks for developers generating printable barcodes for documents, labels, and packaging.
// Prompt: Generate Patch I barcode on an A4 portrait page with QR payload QR_A4, hide code text, then save.
// Tags: patchcode, qr, barcode, generation, png, aspose.barcode, a4, hidecodetext

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Patch Code (Patch I) barcode on an A4 portrait page,
/// adding a QR payload, hiding the code text, and saving the image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates and saves the barcode image.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "PatchCodeA4WithQR.png");

        // Initialize the barcode generator for Patch Code (Patch I) with the main text
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch I"))
        {
            // Configure the barcode to use A4 portrait format
            generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.A4;

            // Add a complementary QR code payload
            generator.Parameters.Barcode.PatchCode.ExtraBarcodeText = "QR_A4";

            // Hide the human‑readable Patch Code text
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Save the generated barcode image as PNG
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Patch Code barcode saved to: {outputFile}");
    }
}