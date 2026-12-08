// Title: Generate Code16K barcode with configurable quiet zone coefficients
// Description: Demonstrates how to set left and right quiet zone coefficients for a Code16K barcode using Aspose.BarCode and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and barcode parameter settings such as XDimension and quiet zone coefficients. Developers often need to adjust quiet zones to meet scanner requirements or layout constraints, and this snippet shows the typical pattern for configuring and rendering barcodes in .NET applications.
// Prompt: Implement UI allowing users to set quiet zone left and right coefficients, preview barcode.
// Tags: barcode, quietzone, code16k, generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Entry point for the barcode generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a Code16K barcode with user‑specified quiet zone coefficients and saves it as a PNG file.
    /// </summary>
    /// <param name="args">Optional command‑line arguments: left coefficient, right coefficient.</param>
    static void Main(string[] args)
    {
        // Default quiet zone coefficients (left = 10, right = 10)
        int leftCoef = 10;
        int rightCoef = 10;

        // Parse command‑line arguments if provided
        if (args.Length >= 1 && int.TryParse(args[0], out int parsedLeft))
        {
            leftCoef = parsedLeft;
        }
        if (args.Length >= 2 && int.TryParse(args[1], out int parsedRight))
        {
            rightCoef = parsedRight;
        }

        // Validate coefficients (left must be >= 10, right must be >= 1)
        if (leftCoef < 10)
        {
            Console.WriteLine("QuietZoneLeftCoef must be at least 10. Using 10.");
            leftCoef = 10;
        }
        if (rightCoef < 1)
        {
            Console.WriteLine("QuietZoneRightCoef must be at least 1. Using 1.");
            rightCoef = 1;
        }

        // Prepare a unique temporary output folder
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodePreview_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Build the output file path with coefficient values in the name
        string outputPath = Path.Combine(outputDir, $"Code16K_QZL{leftCoef}_QZR{rightCoef}.png");

        try
        {
            // Create a barcode generator for Code16K symbology with sample text
            using (var generator = new BarcodeGenerator(EncodeTypes.Code16K, "Aspose.Barcode"))
            {
                // Set module (X) size in pixels
                generator.Parameters.Barcode.XDimension.Pixels = 2;

                // Apply the quiet zone coefficients
                generator.Parameters.Barcode.Code16K.QuietZoneLeftCoef = leftCoef;
                generator.Parameters.Barcode.Code16K.QuietZoneRightCoef = rightCoef;

                // Save the generated barcode as a PNG image
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            Console.WriteLine($"Barcode generated with QuietZoneLeftCoef={leftCoef}, QuietZoneRightCoef={rightCoef}");
            Console.WriteLine($"Image saved to: {outputPath}");
        }
        catch (ArgumentException ex)
        {
            // Handle any argument errors from the barcode generator
            Console.WriteLine("Error generating barcode: " + ex.Message);
        }
    }
}