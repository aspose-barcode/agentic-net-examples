// Title: Generate a Mailmark 4‑State barcode and save as PNG
// Description: Demonstrates creating a Mailmark 4‑state barcode using synthetic fields with default settings and exporting it to a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, illustrating how to use the ComplexBarcodeGenerator with MailmarkCodetext. Developers working with postal barcodes can learn to configure required fields, adjust rendering parameters, and save the result in common image formats. Typical use cases include batch generation of Mailmark barcodes for mail sorting and tracking.
// Prompt: Create a Mailmark 4-state barcode from complete valid synthetic fields with default settings and export the PNG file.
// Tags: mailmark, 4-state, barcode, generation, png, aspose.barcode, complexbarcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a Mailmark 4‑state barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, configures rendering, and writes the image to the output folder.
    /// </summary>
    static void Main()
    {
        // Determine the output directory path relative to the current working directory.
        string outputDir = Path.Combine(Environment.CurrentDirectory, "output");

        // Ensure the output directory exists; create it if it does not.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build the full file path for the resulting PNG image.
        string outputPath = Path.Combine(outputDir, "Mailmark4State.png");

        // Create a MailmarkCodetext instance and populate all required synthetic fields.
        MailmarkCodetext mailmark = new MailmarkCodetext
        {
            Format = 4,                     // 4‑state format
            VersionID = 1,                  // Version identifier
            Class = "0",                    // Class identifier
            SupplychainID = 384224,         // Supply chain identifier
            ItemID = 16563762,              // Item identifier
            DestinationPostCodePlusDPS = "EF61AH8T " // Destination postcode plus DPS
        };

        // Initialize the complex barcode generator with the prepared Mailmark codetext.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Set the X‑dimension (module size) in pixels; default is 4.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Mailmark 4-state barcode saved to: {outputPath}");
    }
}