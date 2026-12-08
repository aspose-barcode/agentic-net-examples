// Title: Generate Code 128 Barcode with Checksum and Save as JPEG
// Description: Demonstrates how to create a Code 128 barcode, enable its checksum, and export the image as a JPEG file using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarcodeParameters to produce barcodes. Typical scenarios include creating product labels, shipping tags, or inventory codes where a checksum ensures data integrity. Developers often need to configure symbology settings, enable checksums, and save the result in various image formats.
// Prompt: Instantiate BarcodeParameters, enable checksum, generate a Code 128 barcode, and export it as JPEG.
// Tags: code128, checksum, barcode generation, jpeg, aspose.barcode, encode types, barcodeparameters

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code 128 barcode with checksum enabled and saves it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory and ensure it exists.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the resulting JPEG file.
        string outputPath = Path.Combine(outputDir, "code128.jpg");

        // Create a BarcodeGenerator for Code 128 with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Enable checksum calculation for the barcode.
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Save the generated barcode image as a JPEG file.
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}