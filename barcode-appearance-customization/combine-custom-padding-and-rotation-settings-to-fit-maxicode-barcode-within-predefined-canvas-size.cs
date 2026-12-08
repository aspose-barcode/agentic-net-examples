// Title: MaxiCode barcode with custom padding, rotation, and canvas sizing
// Description: Demonstrates how to generate a MaxiCode barcode, apply custom padding and rotation, and fit it within a predefined canvas size.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and AutoSizeMode to control barcode appearance. Developers often need to adjust padding, rotation, and canvas dimensions to integrate barcodes into UI layouts or printed materials. The snippet illustrates typical steps for customizing MaxiCode output in .NET applications.
// Prompt: Combine custom padding and rotation settings to fit a MaxiCode barcode within a predefined canvas size.
// Tags: maxicode, padding, rotation, canvas, png, barcodegenerator, autosizemode, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates a MaxiCode barcode, applies custom padding and rotation,
/// and saves the result to a PNG file within a defined canvas size.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the output directory,
    /// configures barcode parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define output directory and file name
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "MaxiCodeCustom.png");

        // Canvas dimensions (pixels) – the final image size
        float canvasWidth = 400f;
        float canvasHeight = 400f;

        // Uniform padding (pixels) applied to all sides of the barcode
        float padding = 20f;

        // Rotation angle (degrees) to rotate the barcode within the canvas
        float rotationAngle = 45f;

        // Module size (X dimension) in pixels – controls barcode density
        float xDimension = 5f;

        // Text to encode in the MaxiCode barcode
        string codeText = "Sample MaxiCode";

        // Initialize the barcode generator for MaxiCode symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, codeText))
        {
            // Set the module size (X dimension)
            generator.Parameters.Barcode.XDimension.Pixels = xDimension;

            // Apply custom padding on all four sides
            generator.Parameters.Barcode.Padding.Left.Pixels = padding;
            generator.Parameters.Barcode.Padding.Top.Pixels = padding;
            generator.Parameters.Barcode.Padding.Right.Pixels = padding;
            generator.Parameters.Barcode.Padding.Bottom.Pixels = padding;

            // Rotate the barcode by the specified angle
            generator.Parameters.RotationAngle = rotationAngle;

            // Configure canvas size and let the generator choose the nearest fitting size
            generator.Parameters.AutoSizeMode = AutoSizeMode.Nearest;
            generator.Parameters.ImageWidth.Pixels = canvasWidth;
            generator.Parameters.ImageHeight.Pixels = canvasHeight;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"MaxiCode barcode saved to: {outputPath}");
    }
}