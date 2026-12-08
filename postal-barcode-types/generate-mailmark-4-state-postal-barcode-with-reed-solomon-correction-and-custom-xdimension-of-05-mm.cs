// Title: Generate Mailmark 4‑State Barcode with Reed‑Solomon Correction and Custom XDimension
// Description: This example creates a Mailmark 4‑state postal barcode using Aspose.BarCode, applying Reed‑Solomon error correction and setting the X‑dimension to 0.5 mm.
// Category-Description: Demonstrates the use of Aspose.BarCode's ComplexBarcodeGenerator to produce Mailmark barcodes, a postal symbology that supports Reed‑Solomon error correction. The example shows how to configure MailmarkCodetext, adjust barcode parameters such as XDimension, and save the result as a PNG image. Ideal for developers needing to integrate postal barcode generation into shipping, logistics, or mailing applications.
// Prompt: Generate a Mailmark 4‑state postal barcode with Reed‑Solomon correction and custom XDimension of 0.5 mm.
// Tags: mailmark,4-state,barcode,reed-solomon,x-dimension,aspose.barcode,complexbarcode,generation,png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating a Mailmark 4‑state barcode with Reed‑Solomon correction and a custom X‑dimension.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the output folder, builds the Mailmark codetext,
    /// configures the barcode generator, and saves the barcode image.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary output directory for the generated image
        string outputDir = Path.Combine(Path.GetTempPath(), "MailmarkExample");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Define the full file path for the PNG output
        string outputPath = Path.Combine(outputDir, "Mailmark4State.png");

        // Build the Mailmark 4‑state codetext with required fields
        MailmarkCodetext mailmark = new MailmarkCodetext
        {
            Format = 4,
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        // Generate the barcode, set XDimension to 0.5 mm, and save as PNG
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark))
        {
            generator.Parameters.Barcode.XDimension.Millimeters = 0.5f;
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Mailmark 4‑state barcode saved to: {outputPath}");
    }
}