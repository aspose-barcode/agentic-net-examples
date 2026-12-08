// Title: Toggle Barcode XDimension Units Between Pixels and Millimeters
// Description: Demonstrates generating a barcode with Aspose.BarCode where the XDimension is set using pixel and millimeter units, illustrating how a UI toggle can instantly affect the preview size.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, its Parameters, and the XDimension property to control barcode module size. Developers often need to switch measurement units (pixels vs. millimeters) for different rendering contexts such as screen preview versus print output. The snippet serves as a reference for building UI controls that adjust these settings on the fly.
// Prompt: Design UI control allowing users to toggle between Pixels and Millimeters for barcode size, updating preview instantly.
// Tags: barcode, xdimension, pixels, millimeters, aspose.barcodes, generation, ui toggle

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates two barcodes with different XDimension units
/// to illustrate how a UI could toggle between pixel and millimeter sizing.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates temporary output, generates barcodes with pixel and millimeter
    /// XDimension settings, and writes the file paths to the console.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for output files
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeToggle_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define barcode content and symbology type
        string codeText = "ASPOSE";
        BaseEncodeType encodeType = EncodeTypes.DataMatrix;

        // Generate barcode using XDimension specified in pixels
        string pixelPath = Path.Combine(outputDir, "barcode_pixels.png");
        using (var generator = new BarcodeGenerator(encodeType, codeText))
        {
            // Set module size to 3 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 3f;
            // Save as PNG image
            generator.Save(pixelPath, BarCodeImageFormat.Png);
        }

        // Generate barcode using XDimension specified in millimeters
        string mmPath = Path.Combine(outputDir, "barcode_millimeters.png");
        using (var generator = new BarcodeGenerator(encodeType, codeText))
        {
            // Set module size to 2 millimeters
            generator.Parameters.Barcode.XDimension.Millimeters = 2f;
            // Save as PNG image
            generator.Save(mmPath, BarCodeImageFormat.Png);
        }

        // Output the locations of the generated barcode images
        Console.WriteLine("Barcode generated with Pixels unit: " + pixelPath);
        Console.WriteLine("Barcode generated with Millimeters unit: " + mmPath);
        // In a real UI, toggling between these settings would update the preview instantly.
    }
}