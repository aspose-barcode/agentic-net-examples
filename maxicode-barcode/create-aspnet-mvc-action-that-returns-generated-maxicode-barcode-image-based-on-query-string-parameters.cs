// Title: Generate MaxiCode Barcode Image in ASP.NET MVC
// Description: Demonstrates creating a MaxiCode barcode using Aspose.BarCode and saving it as a PNG file. Shows how barcode parameters can be supplied via query string (simulated with command‑line arguments).
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to produce 2‑D barcodes. Typical scenarios include generating shipping labels, inventory tags, or any application requiring MaxiCode symbols in web applications. Developers often need to customize dimensions, aspect ratio, and encoding mode before returning the image to the client.
// Prompt: Create an ASP.NET MVC action that returns a generated MaxiCode barcode image based on query string parameters.
// Tags: maxicode, barcode generation, aspnet mvc, image output, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a MaxiCode barcode image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point for the console simulation of an ASP.NET MVC action.
    /// Accepts optional command‑line arguments for barcode text, X‑dimension, and aspect ratio.
    /// </summary>
    /// <param name="args">Command‑line arguments: [0] = barcode text, [1] = X‑dimension in pixels, [2] = aspect ratio.</param>
    static void Main(string[] args)
    {
        // Simulate receiving query string parameters in an MVC action.
        // If no arguments are provided, use default values.
        string codeText = args.Length > 0 ? args[0] : "Sample MaxiCode";
        float xDimensionPixels = 15f;          // Default module size in pixels
        float aspectRatio = 1.0f;              // Default square modules

        // Parse optional X‑dimension argument.
        if (args.Length > 1 && float.TryParse(args[1], out float parsedX))
            xDimensionPixels = parsedX;

        // Parse optional aspect ratio argument.
        if (args.Length > 2 && float.TryParse(args[2], out float parsedAspect))
            aspectRatio = parsedAspect;

        // Define output path for the generated PNG image.
        string outputPath = Path.Combine(Path.GetTempPath(), "maxicode.png");

        try
        {
            // Initialize the barcode generator for MaxiCode symbology.
            using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, codeText))
            {
                // Set the module size and aspect ratio.
                generator.Parameters.Barcode.XDimension.Pixels = xDimensionPixels;
                generator.Parameters.Barcode.MaxiCode.AspectRatio = aspectRatio;

                // Example: set encode mode to Extended if needed.
                // generator.Parameters.Barcode.MaxiCode.MaxiCodeEncodeMode = MaxiCodeEncodeMode.Extended;

                // Save the generated barcode as a PNG file.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Output the location of the generated image (simulating an MVC response).
            Console.WriteLine($"MaxiCode barcode generated at: {outputPath}");
        }
        catch (BarCodeException ex)
        {
            // Handle barcode‑specific errors.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
        catch (Exception ex)
        {
            // Handle any other unexpected errors.
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}