// Title: Generate Code128 barcode with custom foreground color and verify pixel color
// Description: This example creates a Code128 barcode, sets its foreground color to #123456, saves it as a PNG file, and verifies that the exact color appears in the generated image.
// Category-Description: Demonstrates Aspose.BarCode generation features, specifically how to customize the barcode's BarColor using the BarcodeGenerator class. Typical scenarios include branding requirements where a specific color scheme must be applied to barcodes, and validation steps to ensure the output matches design specifications. Developers working with barcode creation, image processing, or automated testing often need to set colors, export images, and programmatically confirm visual attributes.
// Prompt: Create a barcode, set ForeColor to #123456, and verify the exact color appears in the saved image.
// Tags: barcode, code128, forecolor, color-verification, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Code128 barcode with a custom foreground color,
/// verifies the color in the resulting image, and saves the image to a temporary file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, performs color verification,
    /// and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Barcode content and temporary output file path
        string codeText = "1234567890";
        string outputPath = Path.Combine(Path.GetTempPath(), "barcode.png");

        // Desired foreground color #123456 (RGB: 0x12, 0x34, 0x56)
        Color targetColor = Color.FromArgb(0x12, 0x34, 0x56);

        // Initialize the barcode generator for Code128 symbology
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Apply the custom bar (foreground) color
            generator.Parameters.Barcode.BarColor = targetColor;

            // Generate the barcode image as a bitmap
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Verify that the target color exists somewhere in the bitmap
                bool colorFound = VerifyColor(bitmap, targetColor);
                Console.WriteLine(colorFound
                    ? "Color verification passed."
                    : "Color verification failed.");

                // Save the bitmap to a PNG file
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
        }
    }

    /// <summary>
    /// Scans the provided bitmap for the exact ARGB value of the target color.
    /// </summary>
    /// <param name="bitmap">The bitmap to search.</param>
    /// <param name="target">The color to locate.</param>
    /// <returns>True if the color is found; otherwise, false.</returns>
    static bool VerifyColor(Bitmap bitmap, Color target)
    {
        // Iterate over each pixel in the image
        for (int y = 0; y < bitmap.Height; y++)
        {
            for (int x = 0; x < bitmap.Width; x++)
            {
                Color pixel = bitmap.GetPixel(x, y);
                // Compare ARGB values for an exact match
                if (pixel.ToArgb() == target.ToArgb())
                {
                    return true;
                }
            }
        }
        return false;
    }
}