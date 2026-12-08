// Title: Generate Mailmark 4‑State Barcode and Save as PNG
// Description: Demonstrates how to create a Mailmark 4‑state barcode using Aspose.BarCode's ComplexBarcodeGenerator and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of MailmarkCodetext and ComplexBarcodeGenerator classes to produce Mailmark 4‑state symbols, a common requirement in postal and logistics applications. Developers often need to generate such barcodes programmatically for batch processing, label printing, or integration with mailing systems.
// Prompt: Generate a Mailmark 4‑state barcode with ComplexBarcodeGenerator and save as PNG.
// Tags: mailmark, 4-state, barcode, generation, png, aspose.barcode, complexbarcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates a Mailmark 4‑state barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path where the PNG image will be saved.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "Mailmark4State.png");

        // Create a MailmarkCodetext instance with the required 4‑state parameters.
        MailmarkCodetext mailmark = new MailmarkCodetext
        {
            Format = 4,
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        // Initialize the ComplexBarcodeGenerator with the Mailmark codetext.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Set the X‑dimension (module width) in pixels for better image resolution.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Mailmark 4‑state barcode saved to: {outputPath}");
    }
}