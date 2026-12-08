// Title: Generate a Code128 barcode with custom foreground and background colors
// Description: Demonstrates how to create a barcode image using Aspose.BarCode with specific bar (foreground) and background colors for branding.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and color customization via Parameters.Barcode.BarColor and Parameters.BackColor. Typical scenarios include branding, product labeling, and custom visual designs where barcode colors must match corporate identity. Developers often need to adjust colors while preserving scanability, and this snippet shows the standard approach.
// Prompt: Implement method to generate barcode with custom foreground and background colors for branding purposes.
// Tags: barcode, code128, color, customization, image, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Code128 barcode with custom colors using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates output directory, generates the barcode, and reports the saved file path.
    /// </summary>
    static void Main()
    {
        // Define a temporary folder to store the generated barcode image
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the output PNG file
        string outputPath = Path.Combine(outputDir, "custom_color_barcode.png");

        // Generate the barcode with custom colors and save it to the specified path
        GenerateBarcode(outputPath);

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }

    /// <summary>
    /// Generates a Code128 barcode with blue bars on a yellow background and saves it as a PNG file.
    /// </summary>
    /// <param name="filePath">The full file path where the barcode image will be saved.</param>
    static void GenerateBarcode(string filePath)
    {
        // Text to encode in the barcode
        string codeText = "Brand123";

        // Initialize the barcode generator with the desired symbology and text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Set the foreground (bar) color to blue
            generator.Parameters.Barcode.BarColor = Color.Blue;

            // Set the background color to yellow
            generator.Parameters.BackColor = Color.Yellow;

            // Save the generated barcode as a PNG image
            generator.Save(filePath, BarCodeImageFormat.Png);
        }
    }
}