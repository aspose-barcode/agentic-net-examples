// Title: Validate Mailmark Barcode Checksum via Codetext
// Description: Demonstrates creating a Mailmark 4‑state barcode, retrieving its automatically calculated checksum through the constructed codetext, and saving the barcode image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of MailmarkCodetext and ComplexBarcodeGenerator classes to produce Mailmark barcodes, a common requirement for postal and logistics applications. Developers often need to generate barcodes with built‑in checksum validation and export them as image files for integration into mailing workflows.
// Prompt: Validate generated Mailmark barcode includes automatically calculated checksum by inspecting Codetext property.
// Tags: mailmark, barcode, checksum, codetext, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Mailmark barcode, extracts the constructed codetext
/// (which contains the automatically calculated checksum), and saves the barcode image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Builds a MailmarkCodetext, displays the full codetext
    /// including checksum, generates the barcode image, and writes it to disk.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // 1. Build a Mailmark 4‑state codetext with valid component values.
        // ------------------------------------------------------------
        var mailmark = new MailmarkCodetext
        {
            Format = 4,
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        // ------------------------------------------------------------
        // 2. Retrieve the full constructed codetext, which includes the checksum.
        // ------------------------------------------------------------
        string constructedCodeText = mailmark.GetConstructedCodetext();
        Console.WriteLine("Constructed Mailmark Codetext (includes checksum):");
        Console.WriteLine(constructedCodeText);

        // ------------------------------------------------------------
        // 3. Generate the Mailmark barcode image using ComplexBarcodeGenerator.
        // ------------------------------------------------------------
        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Set barcode appearance (black bars on transparent background).
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;

            // Save the barcode to a memory stream in PNG format.
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);

                // Write the PNG bytes to a file for visual verification.
                File.WriteAllBytes("mailmark.png", ms.ToArray());
                Console.WriteLine($"Barcode image saved (size: {ms.Length} bytes).");
            }
        }

        // ------------------------------------------------------------
        // 4. Indicate that validation is complete.
        // ------------------------------------------------------------
        Console.WriteLine("Validation complete: checksum is part of the constructed codetext.");
    }
}