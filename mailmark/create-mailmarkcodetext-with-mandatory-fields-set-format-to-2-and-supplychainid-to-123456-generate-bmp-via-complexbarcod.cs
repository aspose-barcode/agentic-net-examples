// Title: Generate Mailmark barcode and save as BMP using Aspose.BarCode
// Description: Demonstrates creating a MailmarkCodetext with required fields, setting format and supply chain ID, generating a BMP image via ComplexBarcodeGenerator, and saving it to disk.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, focusing on the Mailmark symbology used in logistics and supply‑chain applications. It showcases the MailmarkCodetext and ComplexBarcodeGenerator classes, configuring barcode parameters, and exporting the result with BarCodeImageFormat. Developers commonly use these APIs to embed Mailmark barcodes in shipping labels, tracking documents, and other postal services.
// Prompt: Create MailmarkCodetext with mandatory fields, set Format to 2 and SupplychainID to 123456, generate BMP via ComplexBarcodeGenerator, and save.
// Tags: mailmark, barcode, complexbarcode, generation, bmp, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Mailmark barcode and saves it as a BMP image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a Mailmark barcode with specific settings and writes it to a temporary folder.
    /// </summary>
    static void Main()
    {
        // Define output directory in the system temporary folder and ensure it exists.
        string outputDir = Path.Combine(Path.GetTempPath(), "MailmarkExample");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "Mailmark2.bmp");

        // Create and configure the Mailmark codetext with mandatory fields.
        MailmarkCodetext mailmark = new MailmarkCodetext();
        mailmark.Format = 2;                     // Set Mailmark format version.
        mailmark.VersionID = 1;                  // Set version identifier.
        mailmark.Class = "0";                    // Set class (default value).
        mailmark.SupplychainID = 123456;         // Assign supply chain identifier as required.
        mailmark.ItemID = 1;                     // Set item identifier.
        mailmark.DestinationPostCodePlusDPS = "EF61AH8T "; // Destination postcode with DPS.

        // Generate the barcode using ComplexBarcodeGenerator.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Adjust barcode visual parameters (e.g., module size).
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a BMP image.
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Mailmark barcode saved to: {outputPath}");
    }
}