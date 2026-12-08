// Title: Generate Mailmark Barcode with Custom X-Dimension and Save as PNG
// Description: Demonstrates creating a MailmarkCodetext, setting required fields, adjusting the X‑dimension, and saving the resulting Mailmark barcode as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, showcasing the use of ComplexBarcodeGenerator and MailmarkCodetext to produce Mailmark symbology. Typical use cases include generating postal Mailmark barcodes for mailing automation and supply‑chain tracking. Developers often need to customize parameters such as format, supply chain ID, and X‑dimension before rendering the barcode to common image formats.
// Prompt: Create MailmarkCodetext with mandatory fields, set Format to 2 and SupplychainID to 123456, set generator.Parameters.Barcode.XDimension.Pixels to 4, generate PNG, and save.
// Tags: mailmark, barcode generation, png, aspose.barcode, complexbarcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Mailmark barcode using Aspose.BarCode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a MailmarkCodetext, configures barcode parameters, and saves the image.
    /// </summary>
    static void Main()
    {
        // Initialize MailmarkCodetext with mandatory fields
        MailmarkCodetext mailmark = new MailmarkCodetext();
        mailmark.Format = 2;                                 // Set Mailmark format version
        mailmark.VersionID = 1;                              // Set version identifier
        mailmark.Class = "0";                                // Set class identifier
        mailmark.SupplychainID = 123456;                     // Set supply chain identifier
        mailmark.ItemID = 1;                                 // Set item identifier
        mailmark.DestinationPostCodePlusDPS = "EF61AH8T ";   // Set destination postcode with DPS

        // Define output file path for the PNG image
        string outputPath = Path.Combine(Environment.CurrentDirectory, "Mailmark.png");

        // Generate the barcode using ComplexBarcodeGenerator
        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Adjust the X-dimension (module width) to 4 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Mailmark barcode saved to: {outputPath}");
    }
}