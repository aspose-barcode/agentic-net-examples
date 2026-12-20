// Title: Generate Mailmark Barcode (Format 1) with SupplychainID 99 and Save as JPEG
// Description: Demonstrates creating a Mailmark 4‑state codetext, configuring mandatory fields, and generating a JPEG image using Aspose.BarCode's ComplexBarcodeGenerator.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the MailmarkCodetext class and ComplexBarcodeGenerator for creating high‑security mailmark barcodes, a common requirement in postal and logistics applications. Developers often need to set specific format and supply‑chain identifiers before rendering the barcode to an image format such as JPEG.
// Prompt: Create MailmarkCodetext with mandatory fields, set Format to 1 and SupplychainID to 99, generate JPEG using ComplexBarcodeGenerator, and save.
// Tags: mailmark, complexbarcode, generation, jpeg, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Mailmark barcode with specific mandatory fields,
/// configures its format and supply‑chain ID, and saves the result as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Prepares the output folder, builds the Mailmark codetext,
    /// generates the barcode image, and writes the file path to the console.
    /// </summary>
    static void Main()
    {
        // Prepare output directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Create Mailmark 4‑state codetext with required fields
        MailmarkCodetext mailmark = new MailmarkCodetext
        {
            Format = 1,                     // Set format to 1 as requested
            VersionID = 1,                  // Mandatory field
            Class = "0",                     // Mandatory field
            SupplychainID = 99,             // Set SupplychainID to 99 as requested
            ItemID = 16563762,              // Mandatory field
            DestinationPostCodePlusDPS = "EF61AH8T " // Mandatory field (trailing space)
        };

        // Generate barcode using ComplexBarcodeGenerator
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Optional: set module size (pixel dimension of a single barcode element)
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Define output file path
            string outputPath = Path.Combine(outputDir, "MailmarkFormat1.jpg");

            // Save the generated barcode as a JPEG image
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);

            // Inform the user where the file was saved
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
    }
}