// Title: Generate UPC‑A Barcode with DataBar Expanded Coupon and Custom Supplement Spacing
// Description: Demonstrates how to create a UPC‑A barcode that includes a GS1 DataBar Expanded coupon and set the supplement spacing to 50 pixels.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator with EncodeTypes.UpcaGs1DatabarCoupon. It illustrates typical tasks such as configuring module size, adjusting supplement spacing, and saving the barcode image. Developers working with retail or coupon barcodes often need to customize visual parameters while adhering to GS1 standards.
// Prompt: Generate a UPC‑A barcode with a DataBar Expanded coupon and adjust supplement spacing to 50 pixels.
// Tags: upc-a, databar expanded, supplement spacing, barcode generation, aspose.barcode, png output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a UPC‑A barcode with a DataBar Expanded coupon
/// and custom supplement spacing, then saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        if (!Directory.Exists(outputDir))
        {
            // Create the directory if it does not already exist.
            Directory.CreateDirectory(outputDir);
        }

        // Build the full file path for the generated barcode image.
        string outputPath = Path.Combine(outputDir, "UpcA_DatabarCoupon.png");

        // Sample code text containing the UPC‑A data and the coupon segment.
        string codeText = "123456789012(8110)ASPOSE";

        // Initialize the barcode generator with the specific symbology and data.
        using (var generator = new BarcodeGenerator(EncodeTypes.UpcaGs1DatabarCoupon, codeText))
        {
            // Set the module (X) dimension to 2 pixels for appropriate scaling.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Adjust the supplement (coupon) spacing to 50 pixels as required.
            generator.Parameters.Barcode.Coupon.SupplementSpace.Pixels = 50f;

            // Save the generated barcode to a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}