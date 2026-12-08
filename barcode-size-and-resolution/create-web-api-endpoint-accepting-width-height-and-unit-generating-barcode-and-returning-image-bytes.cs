// Title: Generate Barcode Image with Custom Dimensions via Console
// Description: Demonstrates how to generate a Code128 barcode image with user‑specified width, height, and measurement unit, returning the image as a byte array.
// Category-Description: This example belongs to the Aspose.BarCode image generation category. It shows how to use BarcodeGenerator, set sizing parameters (AutoSizeMode, ImageWidth, ImageHeight) and export the result to PNG. Developers creating web APIs or desktop utilities often need to produce barcode images on the fly with precise dimensions, making this pattern a common starting point.
// Prompt: Create web API endpoint accepting width, height, and unit, generating barcode and returning image bytes.
// Tags: barcode, code128, image generation, png, dimensions, aspose.barcode, aspose.drawing, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a barcode image with custom size parameters.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses optional width, height, and unit arguments, creates a Code128 barcode,
    /// applies the requested dimensions, and outputs the image bytes.
    /// </summary>
    /// <param name="args">Command‑line arguments: width, height, unit.</param>
    static void Main(string[] args)
    {
        // Default dimensions (200 px × 100 px) and unit
        int width = 200;
        int height = 100;
        string unit = "Pixels";

        // Parse command‑line arguments if provided
        if (args.Length >= 3)
        {
            // Validate width argument
            if (!int.TryParse(args[0], out width) || width <= 0)
            {
                Console.WriteLine("Invalid width argument. Using default.");
                width = 200;
            }

            // Validate height argument
            if (!int.TryParse(args[1], out height) || height <= 0)
            {
                Console.WriteLine("Invalid height argument. Using default.");
                height = 100;
            }

            // Use supplied unit (e.g., Pixels, Millimeters, Inches, Points)
            unit = args[2];
        }

        // Create a barcode generator for Code128 with sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample"))
        {
            // Enable AutoSizeMode to respect explicit width/height settings
            generator.Parameters.AutoSizeMode = AutoSizeMode.Nearest;

            // Apply requested dimensions based on the measurement unit
            switch (unit.Trim().ToLowerInvariant())
            {
                case "millimeters":
                    generator.Parameters.ImageWidth.Millimeters = width;
                    generator.Parameters.ImageHeight.Millimeters = height;
                    break;
                case "inches":
                    generator.Parameters.ImageWidth.Inches = width;
                    generator.Parameters.ImageHeight.Inches = height;
                    break;
                case "point":
                case "points":
                    generator.Parameters.ImageWidth.Point = width;
                    generator.Parameters.ImageHeight.Point = height;
                    break;
                case "pixels":
                default:
                    generator.Parameters.ImageWidth.Pixels = width;
                    generator.Parameters.ImageHeight.Pixels = height;
                    break;
            }

            // Save the generated barcode to a memory stream in PNG format
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                byte[] imageBytes = ms.ToArray();

                // Output the size of the generated image byte array
                Console.WriteLine($"Generated barcode image bytes: {imageBytes.Length}");

                // Write the image to a temporary file for visual verification (optional)
                string tempPath = Path.Combine(Path.GetTempPath(), "generated_barcode.png");
                File.WriteAllBytes(tempPath, imageBytes);
                Console.WriteLine($"Image saved to: {tempPath}");
            }
        }
    }
}