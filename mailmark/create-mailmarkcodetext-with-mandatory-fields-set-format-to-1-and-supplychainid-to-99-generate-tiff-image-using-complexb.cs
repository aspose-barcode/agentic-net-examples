// Title: Generate Mailmark Barcode and Save as TIFF using Aspose.BarCode
// Description: Demonstrates creating a MailmarkCodetext with required fields, configuring format and supply chain ID, and generating a TIFF image via ComplexBarcodeGenerator.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, illustrating how to build Mailmark barcodes using the MailmarkCodetext class and ComplexBarcodeGenerator. Developers commonly use these APIs to create custom postal barcodes for mail sorting and tracking, adjusting parameters such as format, version, and X‑dimension before rendering to various image formats.
// Prompt: Create MailmarkCodetext with mandatory fields, set Format to 1 and SupplychainID to 99, generate TIFF image using ComplexBarcodeGenerator, and save.
// Tags: mailmark, barcode, generation, tiff, complexbarcode, aspose.barcode, codetext

using System;
using System.IO;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Mailmark barcode and saves it as a TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Mailmark.tif");

        // Create a MailmarkCodetext instance with mandatory fields and required settings.
        MailmarkCodetext mailmark = new MailmarkCodetext
        {
            Format = 1,                     // Set Mailmark format to 1.
            VersionID = 1,
            Class = "0",
            SupplychainID = 99,             // Set Supplychain ID to 99.
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        // Initialize the ComplexBarcodeGenerator with the Mailmark codetext.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Adjust the X-dimension (module size) of the barcode in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a TIFF image.
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Mailmark barcode saved to {outputPath}");
    }
}