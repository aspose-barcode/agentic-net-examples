// Title: Generate Mailmark 4-State Barcode and Save as PNG
// Description: Demonstrates creating a Mailmark 4-state codetext with required fields, setting format and supply‑chain ID, generating the barcode using ComplexBarcodeGenerator, and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, illustrating how to work with Mailmark symbology using the MailmarkCodetext and ComplexBarcodeGenerator classes. Typical use cases include logistics, postal tracking, and supply‑chain labeling where a 4‑state Mailmark barcode is required. Developers often need to configure codetext properties, adjust rendering parameters, and export the result to common image formats such as PNG.
// Prompt: Create MailmarkCodetext with mandatory fields, set Format to 2 and SupplychainID to 123456, generate PNG via ComplexBarcodeGenerator, and save.
// Tags: mailmark, barcode, generation, png, complexbarcode, aspose.barcode, codetext

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating a Mailmark 4‑state barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the Mailmark codetext, configures the generator, and writes the PNG file.
    /// </summary>
    static void Main()
    {
        try
        {
            // Prepare output directory and file path
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);
            string outputPath = Path.Combine(outputDir, "Mailmark4State.png");

            // Create Mailmark 4‑state codetext with mandatory fields
            MailmarkCodetext mailmark = new MailmarkCodetext
            {
                Format = 2,
                VersionID = 1,
                Class = "0",
                SupplychainID = 123456,
                ItemID = 1,
                DestinationPostCodePlusDPS = "EF61AH8T "
            };

            // Initialize the complex barcode generator with the codetext
            using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark))
            {
                // Adjust rendering parameter: set X‑dimension to 4 pixels
                generator.Parameters.Barcode.XDimension.Pixels = 4;

                // Save the generated barcode as a PNG image
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the file was saved
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation or saving
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}