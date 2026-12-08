// Title: Generate Mailmark 4-State Barcode and Save as PNG
// Description: Creates a Mailmark 4‑state barcode using synthetic field values, sets the bar height to 70 pixels, and saves the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, demonstrating the use of ComplexBarcodeGenerator with MailmarkCodetext for creating Mailmark 4‑state barcodes. It shows how to configure barcode parameters such as bar height and export the image in PNG format. Developers working with postal barcodes or custom symbologies can use similar patterns to generate and customize complex barcodes.
// Prompt: Generate a Mailmark 4-state barcode from complete valid synthetic fields, set BarHeight.Pixels 70, and save PNG image.
// Tags: mailmark,4-state,barcode,generation,png,aspose.barcode,complexbarcode,barheight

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
    /// Entry point of the example. Creates the barcode, configures its appearance, and writes the image to disk.
    /// </summary>
    static void Main(string[] args)
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Mailmark4State.png");

        // Initialize Mailmark codetext with all required synthetic fields.
        var mailmark = new MailmarkCodetext
        {
            Format = 4,
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        // Create a ComplexBarcodeGenerator using the Mailmark codetext.
        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Set the barcode bar height to 70 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 70;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Mailmark 4-state barcode saved to: {outputPath}");
    }
}