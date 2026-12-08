// Title: Generate a Mailmark 4‑State Barcode with Aspose.BarCode
// Description: Demonstrates how to create a Mailmark 4‑state barcode by configuring a MailmarkCodetext object and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of ComplexBarcodeGenerator together with MailmarkCodetext to produce Mailmark barcodes, a common requirement in postal and logistics applications. Developers typically need to set specific Mailmark fields, adjust rendering parameters, and export the barcode to image formats.
// Prompt: Instantiate a MailmarkCodetext and set service type, routing code, and customer reference.
// Tags: mailmark, barcode generation, png, complexbarcode, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Mailmark 4‑state barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Prepares the output folder, configures the Mailmark data,
    /// generates the barcode, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // Prepare the output directory where the barcode image will be saved
        // ------------------------------------------------------------
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "Mailmark4State.png");

        // ------------------------------------------------------------
        // Instantiate MailmarkCodetext and populate required fields
        // ------------------------------------------------------------
        MailmarkCodetext mailmark = new MailmarkCodetext
        {
            Format = 4,                     // 4‑state format
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T " // exact 9‑char value with trailing space
        };

        // Note: MailmarkCodetext does not expose properties named "service type",
        // "routing code", or "customer reference". The fields above represent the
        // data required for a Mailmark 4‑state barcode.

        // ------------------------------------------------------------
        // Generate the barcode using ComplexBarcodeGenerator
        // ------------------------------------------------------------
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Set the X‑dimension (module width) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"Mailmark 4‑state barcode saved to: {outputPath}");
    }
}