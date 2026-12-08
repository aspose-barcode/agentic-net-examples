// Title: Generate Mailmark 4‑State Barcode and Export as PNG
// Description: Demonstrates how to create a Mailmark 4‑state barcode using synthetic fields, set a custom bar height, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It shows how to use the ComplexBarcodeGenerator with MailmarkCodetext to produce high‑density 4‑state barcodes, a common requirement for postal automation and logistics. Developers typically use these APIs to configure barcode parameters, such as bar height, and to export images in various formats.
// Prompt: Create a Mailmark 4-state barcode from complete valid synthetic fields, set BarHeight.Pixels 65, and export PNG file.
// Tags: mailmark, 4-state, barcode, generation, png, aspose.barcode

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
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Mailmark4State.png");

        // Build a MailmarkCodetext instance with valid synthetic data for a 4‑state barcode.
        MailmarkCodetext mailmark = new MailmarkCodetext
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
            // Set the bar height to 65 pixels as required.
            generator.Parameters.Barcode.BarHeight.Pixels = 65f;

            // Save the generated barcode image in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Mailmark 4-state barcode saved to: {outputPath}");
    }
}