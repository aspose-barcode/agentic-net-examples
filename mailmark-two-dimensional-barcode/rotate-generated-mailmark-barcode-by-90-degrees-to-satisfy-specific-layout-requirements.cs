// Title: Rotate Mailmark Barcode by 90 Degrees
// Description: Demonstrates generating a Mailmark 4‑State barcode and rotating it 90° before saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of MailmarkCodetext and ComplexBarcodeGenerator to create Mailmark symbols, adjust rendering parameters such as rotation angle and X‑dimension, and export the result. Developers working with postal barcodes, custom layout requirements, or image‑based barcode output will find these APIs useful for precise visual control.
/// Prompt: Rotate the generated Mailmark barcode by 90 degrees to satisfy specific layout requirements.
/// Tags: mailmark, barcode, rotation, png, aspose.barcode, complexbarcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates a Mailmark 4‑State barcode, rotates it 90°, and saves the image to a temporary folder.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Prepares the output folder, builds the Mailmark codetext,
    /// configures rotation, and writes the PNG file.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare output directory in the system's temporary folder
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Path.GetTempPath(), "MailmarkExample");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // --------------------------------------------------------------------
        // Create Mailmark 4‑State codetext with required fields
        // --------------------------------------------------------------------
        MailmarkCodetext mailmark = new MailmarkCodetext
        {
            Format = 4,
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        // --------------------------------------------------------------------
        // Generate the barcode, apply a 90° rotation, and save as PNG
        // --------------------------------------------------------------------
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Rotate the entire barcode image
            generator.Parameters.RotationAngle = 90f;

            // Set the X‑dimension (module width) in pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Define the full output path
            string outputPath = Path.Combine(outputDir, "MailmarkRotated.png");

            // Save the rotated barcode image
            generator.Save(outputPath, BarCodeImageFormat.Png);

            // Inform the user where the file was saved
            Console.WriteLine($"Rotated Mailmark barcode saved to: {outputPath}");
        }
    }
}