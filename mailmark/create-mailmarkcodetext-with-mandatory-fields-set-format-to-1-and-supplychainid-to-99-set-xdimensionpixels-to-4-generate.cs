// Title: Generate Mailmark 4-State Barcode and Save as PNG
// Description: Demonstrates creating a MailmarkCodetext with required fields, configuring format and supply chain ID, setting X‑dimension, and saving the barcode as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as Mailmark. It showcases the use of MailmarkCodetext, ComplexBarcodeGenerator, and BarCodeImageFormat classes to produce postal barcodes. Developers often need to generate Mailmark barcodes for mailing automation, requiring precise field values and image output settings.
// Prompt: Create MailmarkCodetext with mandatory fields, set Format to 1 and SupplychainID to 99, set XDimension.Pixels to 4, generate PNG, and save.
// Tags: mailmark, barcode, generation, png, aspose.barcode, complexbarcodegenerator, xdimension, codetext

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that generates a Mailmark 4‑state barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a MailmarkCodetext, configures the generator,
    /// and writes the resulting barcode image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Mailmark4State.png");

        // Initialize MailmarkCodetext with mandatory fields and required values.
        var mailmark = new MailmarkCodetext
        {
            Format = 1,                     // Set Mailmark format version.
            VersionID = 1,                  // Specify version identifier.
            Class = "0",                    // Set class (0‑9) as a string.
            SupplychainID = 99,             // Assign supply chain identifier.
            ItemID = 12345678,              // Provide item identifier.
            DestinationPostCodePlusDPS = "EF61AH8T " // Destination postcode with DPS.
        };

        // Create a ComplexBarcodeGenerator using the Mailmark codetext.
        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Adjust the X‑dimension of the barcode modules to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}