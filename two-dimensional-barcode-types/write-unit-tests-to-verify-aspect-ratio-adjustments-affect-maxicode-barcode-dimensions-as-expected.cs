// Title: MaxiCode Aspect Ratio Adjustment Demo
// Description: Generates MaxiCode barcodes with different aspect ratios and checks that the resulting image dimensions differ, illustrating how aspect ratio influences barcode size.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on MaxiCode symbology. It demonstrates using BarcodeGenerator, setting XDimension and MaxiCode.AspectRatio, and saving to PNG. Developers often need to adjust aspect ratios to fit specific layout constraints, and this snippet shows how to verify the effect on image dimensions.
// Prompt: Write unit tests to verify aspect ratio adjustments affect MaxiCode barcode dimensions as expected.
// Tags: maxicode, aspectratio, barcode, generation, dimensions, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating MaxiCode barcodes with different aspect ratios
/// and validates that the image dimensions change accordingly.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates two barcodes with distinct aspect ratios,
    /// compares their dimensions, and reports the result.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for output files
        string tempDir = Path.Combine(Path.GetTempPath(), "MaxiCodeAspectRatioTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Text to encode in the MaxiCode barcode
        string text = "TestMaxiCode";

        // Define output file paths for the two aspect ratios
        string pathRatio1 = Path.Combine(tempDir, "maxicode_ratio1.png");
        string pathRatioHalf = Path.Combine(tempDir, "maxicode_ratio0_5.png");

        // Generate barcodes with aspect ratios 1.0 and 0.5 and capture their dimensions
        var sizeRatio1 = GenerateMaxiCode(text, 1.0f, pathRatio1);
        var sizeRatioHalf = GenerateMaxiCode(text, 0.5f, pathRatioHalf);

        // Output the dimensions for manual inspection
        Console.WriteLine($"AspectRatio 1.0 => Width: {sizeRatio1.Width}, Height: {sizeRatio1.Height}");
        Console.WriteLine($"AspectRatio 0.5 => Width: {sizeRatioHalf.Width}, Height: {sizeRatioHalf.Height}");

        // Determine whether the dimensions differ as expected
        bool dimensionsChanged = sizeRatio1.Width != sizeRatioHalf.Width || sizeRatio1.Height != sizeRatioHalf.Height;
        if (dimensionsChanged)
        {
            Console.WriteLine("Test Passed: Aspect ratio adjustment changed barcode dimensions.");
        }
        else
        {
            Console.WriteLine("Test Failed: Dimensions did not change with aspect ratio.");
            Environment.Exit(1);
        }

        // Cleanup temporary files and directory
        try { File.Delete(pathRatio1); } catch { }
        try { File.Delete(pathRatioHalf); } catch { }
        try { Directory.Delete(tempDir, true); } catch { }
    }

    /// <summary>
    /// Generates a MaxiCode barcode with the specified aspect ratio,
    /// saves it to the given path, and returns its image dimensions.
    /// </summary>
    /// <param name="codeText">The text to encode.</param>
    /// <param name="aspectRatio">Desired aspect ratio (e.g., 1.0, 0.5).</param>
    /// <param name="outputPath">File path where the PNG image will be saved.</param>
    /// <returns>Tuple containing the image width and height in pixels.</returns>
    static (int Width, int Height) GenerateMaxiCode(string codeText, float aspectRatio, string outputPath)
    {
        // Initialize the barcode generator for MaxiCode symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, codeText))
        {
            // Set the module size (XDimension) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 10;
            // Apply the requested aspect ratio
            generator.Parameters.Barcode.MaxiCode.AspectRatio = aspectRatio;
            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Load the saved image to retrieve its dimensions
        using (var bitmap = new Bitmap(outputPath))
        {
            return (bitmap.Width, bitmap.Height);
        }
    }
}