// Title: Generate Mailmark 4‑State Barcode and Save as JPEG
// Description: Demonstrates creating a MailmarkCodetext with required fields, configuring format and supply‑chain ID, generating a complex barcode, and saving it as a JPEG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of MailmarkCodetext, ComplexBarcodeGenerator, and BarCodeImageFormat to produce Mailmark 4‑state barcodes, a common requirement for postal and logistics applications. Developers often need to create, customize, and export such barcodes for integration with mailing systems.
// Prompt: Create MailmarkCodetext with mandatory fields, set Format to 2 and SupplychainID to 123456, generate JPEG using ComplexBarcodeGenerator, and save.
// Tags: mailmark, barcode, complexbarcode, generation, jpeg, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Mailmark 4‑state barcode, configures its mandatory fields,
/// generates a JPEG image using Aspose.BarCode's ComplexBarcodeGenerator, and saves the file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Prepares the output folder, builds the Mailmark codetext,
    /// generates the barcode image, and writes the result path to the console.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary output directory for the generated image
        string outputDir = Path.Combine(Path.GetTempPath(), "MailmarkExample");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "Mailmark4State.jpg");

        // Create Mailmark 4‑state codetext and populate mandatory fields
        MailmarkCodetext mailmark = new MailmarkCodetext
        {
            Format = 2,                     // Requested format value
            VersionID = 1,                  // Mandatory version identifier
            Class = "0",                    // Mandatory class identifier
            SupplychainID = 123456,         // Requested supply‑chain identifier
            ItemID = 1000,                  // Sample mandatory item identifier
            DestinationPostCodePlusDPS = "EF61AH8T " // Required postcode format with trailing space
        };

        // Generate the barcode using ComplexBarcodeGenerator and save it as JPEG
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Optional: adjust the module (pixel) size for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Mailmark barcode saved to: {outputPath}");
    }
}