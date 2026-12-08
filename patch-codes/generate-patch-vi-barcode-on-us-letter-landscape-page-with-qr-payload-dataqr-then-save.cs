// Title: Generate Patch VI barcode with QR payload on US Letter landscape
// Description: Demonstrates creating a Patch Code (Patch VI) barcode, adding a complementary QR payload, configuring US Letter landscape page, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use BarcodeGenerator with EncodeTypes.PatchCode, configure PatchCode parameters, combine extra barcode text (QR), and set page format. Typical use cases include generating printable barcodes on specific page sizes for shipping labels or documents. Developers often need to combine multiple symbologies and control layout using the Parameters API.
// Prompt: Generate Patch VI barcode on a US Letter landscape page with QR payload DataQR, then save.
// Tags: patchcode, qr, generation, png, aspose.barcode, barcodelibrary, encode-types, patchcode-parameters

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Patch VI barcode with an embedded QR payload,
/// formats it for US Letter landscape orientation, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "PatchCodeOutput");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG image
        string outputPath = Path.Combine(outputDir, "PatchVI_USLetter_Landscape.png");

        // Initialize the barcode generator for Patch Code with the text "Patch VI"
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch VI"))
        {
            // Configure the page format to US Letter in landscape orientation
            generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.US_Letter_LANDSCAPE;

            // Add a complementary QR code payload (extra barcode text)
            generator.Parameters.Barcode.PatchCode.ExtraBarcodeText = "DataQR";

            // Hide the primary Patch Code text; only the barcode graphics will be visible
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Save the generated barcode page as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Patch VI barcode saved to: {outputPath}");
    }
}