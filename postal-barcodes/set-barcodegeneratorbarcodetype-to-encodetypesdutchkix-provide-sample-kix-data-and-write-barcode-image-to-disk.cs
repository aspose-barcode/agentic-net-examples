// Title: Generate Dutch KIX Barcode and Save as PNG
// Description: Demonstrates how to create a Dutch KIX (KIX) barcode using Aspose.BarCode, providing sample data and saving the image to disk.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.DutchKIX. Developers commonly generate KIX barcodes for logistics and inventory tracking, requiring specific data formats and image output. The snippet shows setting the barcode type, providing data, and exporting to PNG, which are typical steps in barcode creation workflows.
// Prompt: Set BarcodeGenerator.BarcodeType to EncodeTypes.DutchKIX, provide sample KIX data, and write the barcode image to disk.
// Tags: dutchkix, barcode generation, png, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Entry point for the Dutch KIX barcode generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a Dutch KIX barcode with sample data and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "DutchKIX.png");

        // Sample KIX data (numeric and uppercase letters, no checksum)
        string kixData = "123456ASPOSE";

        // Initialize the barcode generator with Dutch KIX symbology and the sample data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DutchKIX, kixData))
        {
            // Explicitly set the BarcodeType property as required (redundant but shown for clarity)
            generator.BarcodeType = EncodeTypes.DutchKIX;

            // Save the generated barcode image in PNG format
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"Dutch KIX barcode saved to: {outputPath}");
    }
}