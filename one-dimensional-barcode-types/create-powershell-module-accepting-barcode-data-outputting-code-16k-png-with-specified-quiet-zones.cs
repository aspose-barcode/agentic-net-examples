// Title: Generate Code 16K barcode PNG with custom quiet zones
// Description: This example creates a Code 16K barcode, configures its module size and quiet‑zone coefficients, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode generation features, including EncodeTypes, BarcodeGenerator, and barcode parameter customization. Commonly used for producing high‑density barcodes for inventory, shipping, and retail applications where precise quiet zones are required. Developers often need to adjust X‑dimension and quiet‑zone settings to meet scanner specifications.
// Prompt: Create PowerShell module accepting barcode data, outputting Code 16K PNG with specified quiet zones.
// Tags: barcode, code16k, generation, png, quiet zones, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a Code 16K barcode PNG file with configurable quiet zones.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional command‑line arguments for barcode text and quiet‑zone coefficients,
    /// creates the barcode, and saves it as PNG.
    /// </summary>
    /// <param name="args">Command‑line arguments: [0] barcode text, [1] left quiet zone coefficient, [2] right quiet zone coefficient.</param>
    static void Main(string[] args)
    {
        // Input parameters with defaults
        string codeText = args.Length > 0 ? args[0] : "Aspose.Barcode";
        int quietLeft = 10;   // Default left quiet zone coefficient
        int quietRight = 10;  // Default right quiet zone coefficient

        // Parse optional left quiet zone coefficient, enforce minimum of 10
        if (args.Length > 1 && int.TryParse(args[1], out int leftParsed))
        {
            quietLeft = leftParsed < 10 ? 10 : leftParsed;
        }

        // Parse optional right quiet zone coefficient, enforce minimum of 1
        if (args.Length > 2 && int.TryParse(args[2], out int rightParsed))
        {
            quietRight = rightParsed < 1 ? 1 : rightParsed;
        }

        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code16K.png");

        try
        {
            // Initialize barcode generator for Code16K symbology
            using (var generator = new BarcodeGenerator(EncodeTypes.Code16K, codeText))
            {
                // Set module (X‑dimension) size in pixels
                generator.Parameters.Barcode.XDimension.Pixels = 2f;

                // Apply quiet zone coefficients
                generator.Parameters.Barcode.Code16K.QuietZoneLeftCoef = quietLeft;
                generator.Parameters.Barcode.Code16K.QuietZoneRightCoef = quietRight;

                // Save the generated barcode as a PNG image
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            Console.WriteLine($"Barcode generated successfully: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}