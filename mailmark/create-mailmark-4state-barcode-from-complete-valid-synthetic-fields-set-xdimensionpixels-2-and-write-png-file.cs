// Title: Generate Mailmark 4-State Barcode and Save as PNG
// Description: Demonstrates creating a Mailmark 4‑state barcode using synthetic field values, configuring the X‑dimension, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as Mailmark. It shows how to use the ComplexBarcodeGenerator with MailmarkCodetext, set barcode parameters like XDimension, and output the result in PNG format. Developers working with postal barcodes or custom symbologies can reference this pattern for creating valid synthetic data and customizing image properties.
// Prompt: Create a Mailmark 4-state barcode from complete valid synthetic fields, set XDimension.Pixels 2, and write PNG file.
// Tags: mailmark, 4-state, barcode generation, png, complexbarcodegenerator, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that generates a Mailmark 4‑state barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a Mailmark barcode with synthetic data,
    /// configures the X‑dimension, and writes the result to a PNG file.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Mailmark4State.png");

        // Build a MailmarkCodetext instance containing all required synthetic fields.
        MailmarkCodetext mailmark = new MailmarkCodetext
        {
            Format = 4,                                 // 4‑state format identifier
            VersionID = 1,                              // Version of the Mailmark specification
            Class = "0",                                // Class identifier (synthetic example)
            SupplychainID = 384224,                     // Supply chain identifier
            ItemID = 16563762,                          // Item identifier
            DestinationPostCodePlusDPS = "EF61AH8T "    // Destination postcode plus DPS (trailing space required)
        };

        // Initialize the complex barcode generator with the Mailmark codetext.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Set the X‑dimension of the barcode modules to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Mailmark 4-state barcode saved to: {outputPath}");
    }
}