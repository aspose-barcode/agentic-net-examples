// Title: Generate Patch Code T barcode on A4 page with complementary QR code
// Description: Demonstrates creating a Patch Code T barcode on an A4 portrait page, adding a complementary QR code text, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.PatchCode. It covers setting the PatchFormat, adding extra barcode text (used for a complementary QR code), customizing code text visibility, and exporting the barcode to an image file. Developers working with barcode creation, especially Patch Codes and QR code integration, can reference this pattern for similar use cases.
// Prompt: Generate Patch T barcode on an A4 portrait page, include complementary QR code QRText, and save.
// Tags: patchcode, barcode, generation, png, a4, qr, complementary, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Patch Code T barcode on an A4 portrait page,
/// adds complementary QR code text, and saves the image to a temporary folder.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary output directory for the generated image
        string outputDir = Path.Combine(Path.GetTempPath(), "PatchCodeDemo");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Define the full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "PatchCodeT_A4.png");

        // Create a BarcodeGenerator for Patch Code T with the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch T"))
        {
            // Configure the barcode to use the A4 page format
            generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.A4;

            // Set the complementary QR code text that will be encoded alongside the Patch Code
            generator.Parameters.Barcode.PatchCode.ExtraBarcodeText = "QRText";

            // Hide the human‑readable text for the Patch Code (optional for this example)
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Save the generated barcode page as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved
        Console.WriteLine($"Patch Code T barcode saved to: {outputPath}");
    }
}