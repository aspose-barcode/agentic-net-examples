// Title: Generate Mailmark barcode SVG with Aspose.BarCode
// Description: Demonstrates creating a MailmarkCodetext with mandatory fields, configuring format and supply chain ID, generating an SVG barcode using ComplexBarcodeGenerator, and saving it to disk.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of MailmarkCodetext, ComplexBarcodeGenerator, and BarCodeImageFormat classes to produce Mailmark barcodes, a common requirement for postal and logistics applications. Developers often need to create, customize, and export complex barcodes in various image formats for integration into shipping labels and tracking systems.
// Prompt: Create MailmarkCodetext with mandatory fields, set Format to 2 and SupplychainID to 123456, generate SVG using ComplexBarcodeGenerator, and save.
// Tags: mailmark, complex barcode, svg, generation, aspose.barcode, barcode symbology, export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Mailmark barcode SVG using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates MailmarkCodetext, generates SVG, and saves it.
    /// </summary>
    static void Main()
    {
        // Prepare the output directory and file path.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "Mailmark.svg");

        // Initialize Mailmark code text with required fields.
        var mailmark = new MailmarkCodetext
        {
            Format = 2,
            VersionID = 1,
            Class = "0",
            SupplychainID = 123456,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        // Generate the barcode using ComplexBarcodeGenerator and save as SVG.
        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            try
            {
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"SVG saved to {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to save SVG: {ex.Message}");
            }
        }
    }
}