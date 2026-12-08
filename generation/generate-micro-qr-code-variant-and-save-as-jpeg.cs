// Title: Generate and Save a Micro QR Code as JPEG
// Description: Demonstrates creating a Micro QR Code (variant M4) using Aspose.BarCode and saving it as a JPEG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as X‑dimension and Micro QR version, generate a barcode image, and persist it in a common raster format. Developers working with QR and Micro QR symbologies often need to customize size, version, and output format for integration into applications, websites, or printed media.
// Prompt: Generate a Micro QR Code variant and save as JPEG.
// Tags: microqr, qr, barcode generation, jpeg, aspose.barcode, encode types, image format

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Micro QR Code and saving it as a JPEG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, configures the barcode generator,
    /// generates the Micro QR Code, saves it as JPEG, and writes the result path to the console.
    /// </summary>
    static void Main()
    {
        // Determine output directory path and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting JPEG file
        string outputPath = Path.Combine(outputDir, "MicroQR.jpg");

        // Initialize barcode generator for Micro QR with the desired text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.MicroQR, "Aspose"))
        {
            // Set the module (X‑dimension) size in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Choose Micro QR version M4 (provides specific data capacity)
            generator.Parameters.Barcode.QR.MicroQRVersion = MicroQRVersion.M4;

            // Save the generated barcode as a JPEG image
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the image was saved
        Console.WriteLine($"Micro QR Code saved to: {outputPath}");
    }
}