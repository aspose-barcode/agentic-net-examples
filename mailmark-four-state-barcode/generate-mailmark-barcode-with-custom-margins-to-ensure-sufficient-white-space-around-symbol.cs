// Title: Generate Mailmark 4-State Barcode with Custom Margins
// Description: Demonstrates how to create a Mailmark 4‑State barcode using Aspose.BarCode and apply custom padding to ensure sufficient white space around the symbol.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as Mailmark. It shows how to use the ComplexBarcodeGenerator class together with MailmarkCodetext to configure barcode parameters, set module size, and apply custom padding. Developers working with postal or logistics solutions often need to generate Mailmark symbols with precise layout requirements, and this snippet illustrates the typical steps for creating and saving such barcodes.
// Prompt: Generate a Mailmark barcode with custom margins to ensure sufficient white space around the symbol.
// Tags: mailmark, barcode, complex barcode, padding, margin, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generation of a Mailmark 4‑State barcode with custom margins using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the output directory, configures Mailmark codetext, sets barcode parameters,
    /// applies padding, and saves the image as PNG.
    /// </summary>
    static void Main()
    {
        // Prepare output directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Create Mailmark 4‑State codetext
        MailmarkCodetext mailmark = new MailmarkCodetext
        {
            Format = 4,
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        // Define output file path
        string outputPath = Path.Combine(outputDir, "Mailmark4State.png");

        // Generate barcode with custom margins
        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Set module size (pixel dimension of a single barcode element)
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Apply custom white space (padding) around the barcode
            generator.Parameters.Barcode.Padding.Left.Point = 10f;
            generator.Parameters.Barcode.Padding.Top.Point = 10f;
            generator.Parameters.Barcode.Padding.Right.Point = 10f;
            generator.Parameters.Barcode.Padding.Bottom.Point = 10f;

            // Save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Mailmark 4-State barcode saved to: {outputPath}");
    }
}