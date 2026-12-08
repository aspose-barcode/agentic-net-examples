// Title: Generate Mailmark 4-State Barcode and Save as PNG
// Description: Creates a Mailmark 4‑state barcode using synthetic field values, disables filled bars, and writes the image to a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It demonstrates how to use the MailmarkCodetext class together with ComplexBarcodeGenerator to produce Mailmark 4‑state barcodes. Typical use cases include postal automation and tracking where developers need to construct valid Mailmark codes from individual fields and customize rendering options such as filled bars and module size.
// Prompt: Generate a Mailmark 4-state barcode from complete valid synthetic fields, set FilledBars false, and save PNG image.
// Tags: mailmark,4-state,barcode,generation,png,aspose.barcode,complexbarcode,filledbars

using System;
using System.IO;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates creation of a Mailmark 4‑state barcode with custom rendering options
/// and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Builds a MailmarkCodetext, configures the generator,
    /// and writes the barcode image to disk.
    /// </summary>
    static void Main()
    {
        // Initialize MailmarkCodetext with valid synthetic field values
        var mailmark = new MailmarkCodetext
        {
            Format = 4,                     // 4‑state format
            VersionID = 1,                  // Version identifier
            Class = "0",                     // Class identifier
            SupplychainID = 384224,          // Supply chain identifier
            ItemID = 16563762,               // Item identifier
            DestinationPostCodePlusDPS = "EF61AH8T " // Destination postcode plus DPS
        };

        // Create a ComplexBarcodeGenerator using the prepared MailmarkCodetext
        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Disable filled bars (render empty bars only)
            generator.Parameters.Barcode.FilledBars = false;

            // Optionally set the module (X‑dimension) size in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Determine output file path in the current working directory
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Mailmark4State.png");

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);

            // Inform the user where the file was saved
            Console.WriteLine($"Mailmark 4-state barcode saved to: {outputPath}");
        }
    }
}