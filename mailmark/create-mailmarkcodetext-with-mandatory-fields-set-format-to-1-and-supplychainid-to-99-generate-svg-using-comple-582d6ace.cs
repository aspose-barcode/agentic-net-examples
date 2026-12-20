// Title: Generate Mailmark 4‑State Barcode as SVG using ComplexBarcodeGenerator
// Description: Demonstrates creating a Mailmark codetext with required fields, configuring format and supply chain ID, and exporting the barcode to an SVG file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of MailmarkCodetext, ComplexBarcodeGenerator, and BarCodeImageFormat to produce vector graphics. Developers working with postal or logistics barcodes often need to build Mailmark symbols programmatically and save them in scalable formats for integration into documents or web pages.
// Prompt: Create MailmarkCodetext with mandatory fields, set Format to 1 and SupplychainID to 99, generate SVG using ComplexBarcodeGenerator, and save.
// Tags: mailmark, complexbarcode, svg, barcode generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating a Mailmark 4‑state barcode and saving it as an SVG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Prepares output folder, builds the Mailmark codetext,
    /// generates the SVG barcode, and writes it to disk.
    /// </summary>
    static void Main()
    {
        // Prepare output directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Create Mailmark 4‑state codetext with mandatory fields
        MailmarkCodetext mailmark = new MailmarkCodetext();
        mailmark.Format = 1;                     // Set format to 1 as required
        mailmark.VersionID = 1;                  // Mandatory field
        mailmark.Class = "0";                    // Mandatory field
        mailmark.SupplychainID = 99;             // Set SupplychainID to 99 as required
        mailmark.ItemID = 12345;                 // Mandatory field
        mailmark.DestinationPostCodePlusDPS = "EF61AH8T "; // Mandatory field (exact value)

        // Generate SVG using ComplexBarcodeGenerator
        string svgPath = Path.Combine(outputDir, "Mailmark.svg");
        try
        {
            using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark))
            {
                // Optional: set module size (pixel dimension of a single barcode element)
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                // Save the generated barcode as SVG
                generator.Save(svgPath, BarCodeImageFormat.Svg);
            }
            Console.WriteLine($"SVG barcode saved to: {svgPath}");
        }
        catch (Exception ex)
        {
            // Evaluation license may restrict SVG export for non‑Code39 barcodes
            Console.WriteLine($"Failed to save SVG: {ex.Message}");
        }
    }
}