// Title: Create barcode with gradient bar colors across multiple images
// Description: Demonstrates how to generate a Code128 barcode and apply different bar colors to create a gradient effect, saving each step as a PNG file. Useful for visualizing color transitions in barcodes.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to customize barcode appearance using the BarcodeGenerator class. It shows setting background color, bar color, and saving images in various formats. Developers working with barcode rendering often need to adjust visual styles for branding or visual effects, and this snippet provides a clear pattern for applying per‑image color variations.
// Prompt: Create a barcode with a gradient effect by alternating bar colors across multiple saves.
// Tags: code128, gradient, png, barcodegenerator, aspose.barcode, barcodegeneration

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates a series of Code128 barcode images, each with a different bar color to simulate a gradient effect.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates an output folder, defines gradient colors, generates barcode images, and writes the result path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Create a unique temporary directory for the generated images
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeGradient_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Barcode content and symbology
        string codeText = "GRADIENT";
        BaseEncodeType encodeType = EncodeTypes.Code128;

        // Define a set of colors that will be used sequentially to create the gradient effect
        Color[] gradientColors = new Color[]
        {
            Color.FromArgb(255, 255, 0, 0),   // Red
            Color.FromArgb(255, 255, 165, 0), // Orange
            Color.FromArgb(255, 255, 255, 0), // Yellow
            Color.FromArgb(255, 0, 128, 0),   // Green
            Color.FromArgb(255, 0, 0, 255)    // Blue
        };

        // Generate one barcode image per color
        for (int i = 0; i < gradientColors.Length; i++)
        {
            // Build the file name for the current step
            string filePath = Path.Combine(outputDir, $"BarcodeStep_{i + 1}.png");

            // Initialize the barcode generator with the chosen symbology and data
            using (var generator = new BarcodeGenerator(encodeType, codeText))
            {
                // Set a white background for better contrast
                generator.Parameters.BackColor = Color.White;

                // Apply the current gradient color to the bars
                generator.Parameters.Barcode.BarColor = gradientColors[i];

                // Save the generated barcode as a PNG image
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
        }

        // Inform the user where the images have been saved
        Console.WriteLine($"Generated {gradientColors.Length} barcode images in: {outputDir}");
    }
}