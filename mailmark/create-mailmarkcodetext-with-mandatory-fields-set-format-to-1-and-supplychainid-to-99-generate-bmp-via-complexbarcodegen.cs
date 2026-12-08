// Title: Generate Mailmark 4‑State Barcode and Save as BMP
// Description: Demonstrates creating a MailmarkCodetext with mandatory fields, setting format and supply chain ID, generating a 4‑state Mailmark barcode using ComplexBarcodeGenerator, and saving it as a BMP image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of MailmarkCodetext, ComplexBarcodeGenerator, and BarCodeImageFormat classes to produce Mailmark barcodes, a postal symbology used for tracking and routing. Developers commonly need to create Mailmark barcodes with specific field values, adjust rendering parameters, and export the result to common image formats such as BMP.
// Prompt: Create MailmarkCodetext with mandatory fields, set Format to 1 and SupplychainID to 99, generate BMP via ComplexBarcodeGenerator, and save.
// Tags: mailmark, barcode, complexbarcode, bmp, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a Mailmark 4‑state barcode and saves it as a BMP file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds the Mailmark codetext, generates the barcode, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Prepare output directory and file path
        string outputDir = Path.Combine(Path.GetTempPath(), "MailmarkExample");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "Mailmark4State.bmp");

        // Create Mailmark 4‑state codetext with mandatory fields
        MailmarkCodetext mailmark = new MailmarkCodetext();
        mailmark.Format = 1;                     // Required format value
        mailmark.VersionID = 1;                  // Example version identifier
        mailmark.Class = "0";                    // Example class value
        mailmark.SupplychainID = 99;             // Required supply chain identifier
        mailmark.ItemID = 12345678;              // Example item identifier
        mailmark.DestinationPostCodePlusDPS = "EF61AH8T "; // 9‑character destination postcode with trailing space

        // Generate the barcode using ComplexBarcodeGenerator
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Optional: adjust module (pixel) size for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode as a BMP image
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        Console.WriteLine($"Mailmark barcode saved to: {outputPath}");
    }
}