// Title: Generate GS1 Code 128 Barcode with Multiple Application Identifiers
// Description: Demonstrates creating a GS1 Code 128 barcode that contains several AI segments and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.GS1Code128. Typical use cases include product labeling, inventory tracking, and compliance with GS1 standards where multiple Application Identifier (AI) segments are required. Developers often need to configure barcode parameters, adjust visual properties, and export the result to common image formats.
// Prompt: Set BarcodeGenerator.BarcodeType to EncodeTypes.GS1Code128, include multiple AI segments in codetext, and save the barcode image.
// Tags: gs1code128, barcode generation, application identifiers, png, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a GS1 Code 128 barcode containing multiple Application Identifier (AI) segments
/// and saves it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the output directory, builds the barcode text with AI segments,
    /// configures the generator, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the output folder relative to the current working directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        if (!Directory.Exists(outputDir))
        {
            // Create the folder if it does not already exist
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the generated PNG file
        string filePath = Path.Combine(outputDir, "GS1Code128.png");

        // GS1 Code 128 with multiple Application Identifiers:
        // (01) GTIN (14 digits), (21) Serial Number, (10) Batch/Lot
        string codeText = "(01)00123456789012(21)ABC123(10)LOT456";

        // Initialize the barcode generator with the desired symbology and code text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1Code128, codeText))
        {
            // Explicitly set the barcode type (redundant but clarifies intent)
            generator.BarcodeType = EncodeTypes.GS1Code128;

            // Optional: adjust the module (X) dimension to control image size
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode as a PNG image
            generator.Save(filePath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {filePath}");
    }
}