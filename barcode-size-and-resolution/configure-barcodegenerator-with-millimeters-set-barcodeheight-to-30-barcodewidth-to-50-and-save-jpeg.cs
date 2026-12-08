// Title: Generate Code128 barcode with custom size in millimeters and save as JPEG
// Description: Demonstrates how to configure Aspose.BarCode's BarcodeGenerator to use millimeter units, set specific barcode height and image width, and export the result as a JPEG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical scenarios include creating custom-sized barcodes for printing, labeling, or embedding in documents. Developers often need to control dimensions in physical units and output to common image formats.
// Prompt: Configure BarcodeGenerator with Millimeters, set BarCodeHeight to 30, BarCodeWidth to 50, and save JPEG.
// Tags: code128, barcode generation, millimeters, dimensions, jpeg, aspose.barcode, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates barcode generation with custom dimensions and JPEG output using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Code128 barcode, sets size in millimeters, and saves as JPEG.
    /// </summary>
    static void Main()
    {
        // Determine output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting image file
        string outputPath = Path.Combine(outputDir, "barcode.jpg");

        // Initialize generator with Code128 symbology and data "123456"
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set barcode height to 30 mm
            generator.Parameters.Barcode.BarHeight.Millimeters = 30f;
            // Set image width to 50 mm
            generator.Parameters.ImageWidth.Millimeters = 50f;

            // Save the barcode as a JPEG image
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}