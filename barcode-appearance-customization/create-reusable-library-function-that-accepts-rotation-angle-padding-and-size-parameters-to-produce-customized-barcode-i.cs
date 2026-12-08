// Title: Generate Custom Barcode Image with Rotation, Padding, and Size
// Description: Demonstrates how to create a barcode image with specific rotation, padding, and dimensions using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, showcasing the BarcodeGenerator class, EncodeTypes, and image formatting options. Developers often need to customize barcode appearance for branding, label design, or UI integration, adjusting rotation, margins, and size to fit layout requirements.
/// Prompt: Create a reusable library function that accepts rotation angle, padding, and size parameters to produce customized barcode images.
// Tags: barcode, code128, rotation, padding, size, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a customized barcode image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a sample barcode with custom rotation, padding, and size, then saves it as PNG.
    /// </summary>
    static void Main()
    {
        // Sample parameters for the barcode
        string codeText = "ASPOSE123";
        float rotationAngle = 45f;          // degrees
        float padding = 10f;                // points for all sides
        int width = 300;                    // pixels
        int height = 150;                   // pixels
        string outputPath = Path.Combine(Path.GetTempPath(), "CustomBarcode.png");

        try
        {
            // Generate and save the barcode image
            GenerateBarcode(codeText, rotationAngle, padding, width, height, outputPath);
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    /// <summary>
    /// Generates a barcode image with specified rotation, padding, and dimensions, then saves it to the given path.
    /// </summary>
    /// <param name="codeText">The text to encode in the barcode.</param>
    /// <param name="rotationAngle">Rotation angle in degrees.</param>
    /// <param name="padding">Padding (margin) in points applied uniformly to all sides.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="outputPath">Full file path where the PNG image will be saved.</param>
    static void GenerateBarcode(string codeText, float rotationAngle, float padding, int width, int height, string outputPath)
    {
        // Ensure the output directory exists
        string directory = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Create a barcode generator for Code128 (example symbology)
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Apply rotation
            generator.Parameters.RotationAngle = rotationAngle;

            // Apply uniform padding to all sides
            generator.Parameters.Barcode.Padding.Left.Point = padding;
            generator.Parameters.Barcode.Padding.Top.Point = padding;
            generator.Parameters.Barcode.Padding.Right.Point = padding;
            generator.Parameters.Barcode.Padding.Bottom.Point = padding;

            // Set image size
            generator.Parameters.ImageWidth.Pixels = width;
            generator.Parameters.ImageHeight.Pixels = height;
            generator.Parameters.AutoSizeMode = AutoSizeMode.Nearest;

            // Save the barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }
    }
}