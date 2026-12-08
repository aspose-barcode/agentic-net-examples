// Title: Barcode Image Size Validation with Maximum Dimension Constraints
// Description: Demonstrates generating a barcode image while enforcing maximum width and height, then verifies that the produced image respects those limits.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating how to configure size constraints using the BarcodeGenerator.Parameters properties. Developers often need to ensure generated barcodes fit within layout specifications for reports, labels, or UI components. The sample shows setting ImageWidth, ImageHeight, and AutoSizeMode, then loading the image with Aspose.Drawing to validate dimensions.
// Prompt: Create a test ensuring barcode image size respects maximum dimensions set in configuration.
// Tags: barcode, size, validation, code128, png, aspose.barcode, aspose.drawing, imagegeneration

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates a barcode image with defined maximum dimensions and validates that the resulting image
/// does not exceed those constraints.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary folder, generates a barcode with size limits,
    /// checks the image dimensions, and cleans up the temporary files.
    /// </summary>
    static void Main()
    {
        // Configuration: maximum allowed dimensions in pixels
        const int maxWidth = 300;
        const int maxHeight = 200;

        // Prepare a unique temporary folder for the test artifacts
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSizeTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "barcode.png");

        // Generate barcode with size constraints
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Test123"))
        {
            // Use nearest auto‑size mode to fit within the specified dimensions
            generator.Parameters.AutoSizeMode = AutoSizeMode.Nearest;
            generator.Parameters.ImageWidth.Pixels = maxWidth;
            generator.Parameters.ImageHeight.Pixels = maxHeight;

            // Save the barcode image as PNG
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Load the generated image and verify its dimensions
        using (var bitmap = (Bitmap)Image.FromFile(barcodePath))
        {
            int actualWidth = bitmap.Width;
            int actualHeight = bitmap.Height;

            Console.WriteLine($"Generated barcode size: {actualWidth}x{actualHeight} pixels");
            if (actualWidth <= maxWidth && actualHeight <= maxHeight)
            {
                Console.WriteLine("Test Passed: Image size respects the maximum dimensions.");
            }
            else
            {
                Console.WriteLine("Test Failed: Image size exceeds the maximum dimensions.");
            }
        }

        // Clean up temporary files (optional)
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignored - cleanup not critical for test outcome
        }
    }
}