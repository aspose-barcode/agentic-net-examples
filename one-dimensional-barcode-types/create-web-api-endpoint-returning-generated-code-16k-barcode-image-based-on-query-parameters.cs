// Title: Generate Code 16K barcode image with customizable parameters
// Description: Demonstrates creating a Code 16K barcode, adjusting aspect ratio and quiet zone coefficients, and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the BarcodeGenerator class and its Parameters for Code 16K symbology. Typical use cases include generating barcode images for web APIs, reports, or labeling systems where developers need to customize appearance settings such as aspect ratio and quiet zones.
// Prompt: Create web API endpoint returning generated Code 16K barcode image based on query parameters.
// Tags: code16k, barcode, generation, png, aspnet, aspose.barcode, symbology, image-output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Console application that generates a Code 16K barcode image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Simulates receiving query parameters, generates the barcode, and saves it to a temporary PNG file.
    /// </summary>
    /// <param name="args">Command‑line arguments representing code text, aspect ratio, left quiet zone, and right quiet zone.</param>
    static void Main(string[] args)
    {
        // ----- Simulated query parameters with defaults -----
        // args[0] = barcode text, args[1] = aspect ratio, args[2] = left quiet zone, args[3] = right quiet zone
        string codeText = args.Length > 0 ? args[0] : "Aspose.Barcode";
        float aspectRatio = args.Length > 1 && float.TryParse(args[1], out var ar) ? ar : 10f;
        int quietLeft = args.Length > 2 && int.TryParse(args[2], out var ql) ? ql : 10;
        int quietRight = args.Length > 3 && int.TryParse(args[3], out var qr) ? qr : 10;

        // ----- Validate quiet zone coefficients (minimums: left >= 10, right >= 1) -----
        if (quietLeft < 10)
        {
            Console.WriteLine("QuietZoneLeftCoef must be >= 10. Using default 10.");
            quietLeft = 10;
        }
        if (quietRight < 1)
        {
            Console.WriteLine("QuietZoneRightCoef must be >= 1. Using default 1.");
            quietRight = 1;
        }

        // ----- Define output file path (temporary folder) -----
        string outputPath = Path.Combine(Path.GetTempPath(), "Code16K.png");

        // ----- Generate barcode using Aspose.BarCode -----
        using (var generator = new BarcodeGenerator(EncodeTypes.Code16K, codeText))
        {
            // Basic appearance settings
            generator.Parameters.Barcode.XDimension.Pixels = 2f;                     // Module width
            generator.Parameters.Barcode.Code16K.AspectRatio = aspectRatio;       // Height/width ratio
            generator.Parameters.Barcode.Code16K.QuietZoneLeftCoef = quietLeft;    // Left quiet zone
            generator.Parameters.Barcode.Code16K.QuietZoneRightCoef = quietRight;  // Right quiet zone
            generator.Parameters.Barcode.BarColor = Color.Black;                  // Barcode color
            generator.Parameters.BackColor = Color.White;                         // Background color

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // ----- Output result location -----
        Console.WriteLine($"Code 16K barcode generated at: {outputPath}");
        // Note: In a real web API, the image bytes would be returned in the HTTP response.
        // This console example demonstrates the core barcode generation logic.
    }
}