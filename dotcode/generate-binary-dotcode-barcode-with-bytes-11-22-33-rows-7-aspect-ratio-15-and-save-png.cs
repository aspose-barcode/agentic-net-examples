// Title: Generate Binary DotCode Barcode and Save as PNG
// Description: Demonstrates creating a DotCode barcode in binary mode with specific rows and aspect ratio, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.DotCode. It covers setting binary data, configuring DotCode-specific parameters such as rows and aspect ratio, and exporting the result to a PNG file. Developers working with 2D barcodes often need to customize encoding modes and visual properties, and this snippet provides a concise reference for those common tasks.
// Prompt: Generate a Binary DotCode barcode with bytes 11 22 33, rows 7, aspect ratio 1.5, and save PNG.
// Tags: dotcode, binary, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a binary DotCode barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeBinary.png");

        // Initialize the barcode generator for the DotCode symbology.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode))
        {
            // Set the binary data to be encoded (bytes 0x11, 0x22, 0x33).
            generator.SetCodeText(new byte[] { 0x11, 0x22, 0x33 });

            // Configure DotCode-specific parameters:
            // - Use 7 rows.
            // - Set the aspect ratio to 1.5 (width/height).
            // - Encode in binary mode.
            generator.Parameters.Barcode.DotCode.Rows = 7;
            generator.Parameters.Barcode.DotCode.AspectRatio = 1.5f;
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Binary;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}