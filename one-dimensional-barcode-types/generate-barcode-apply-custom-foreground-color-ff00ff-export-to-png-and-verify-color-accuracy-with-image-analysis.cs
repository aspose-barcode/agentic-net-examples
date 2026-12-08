// Title: Generate Code128 barcode with custom magenta foreground and verify color
// Description: Demonstrates creating a Code128 barcode, applying a custom magenta foreground color, saving it as PNG, and confirming the bar color via pixel analysis.
// Category-Description: This example belongs to the Aspose.BarCode generation and image processing category. It showcases the BarcodeGenerator class for barcode creation, the BarCodeImageFormat enum for output format selection, and Aspose.Drawing for loading and inspecting the resulting image. Developers often need to customize barcode appearance and validate visual output programmatically, especially in automated testing or CI pipelines.
// Prompt: Generate a barcode, apply custom foreground color #FF00FF, export to PNG, and verify color accuracy with image analysis.
// Tags: code128, color, png, generation, imageanalysis, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates barcode generation with custom color and verification.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Code128 barcode, saves it as PNG with magenta bars, and checks the bar color.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // 1. Prepare a temporary directory to store the generated barcode image.
        // --------------------------------------------------------------------
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string barcodePath = Path.Combine(tempDir, "barcode.png");

        // --------------------------------------------------------------------
        // 2. Generate a Code128 barcode with a custom magenta foreground color (#FF00FF).
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456789"))
        {
            // Set the bar (foreground) color to magenta (ARGB: 255,255,0,255).
            generator.Parameters.Barcode.BarColor = Color.FromArgb(255, 255, 0, 255);
            // Save the barcode as a PNG file.
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // 3. Verify that the barcode bars in the saved image match the expected color.
        // --------------------------------------------------------------------
        bool colorMatch = false;
        Color expectedColor = Color.FromArgb(255, 255, 0, 255); // Magenta
        Color backgroundColor = Color.White;                  // Assume white background

        using (var bitmap = new Bitmap(barcodePath))
        {
            // Scan each pixel until a non‑background pixel is found.
            for (int y = 0; y < bitmap.Height && !colorMatch; y++)
            {
                for (int x = 0; x < bitmap.Width && !colorMatch; x++)
                {
                    Color pixel = bitmap.GetPixel(x, y);
                    if (!pixel.Equals(backgroundColor))
                    {
                        // If the first non‑background pixel matches the expected color, verification passes.
                        colorMatch = pixel.Equals(expectedColor);
                    }
                }
            }
        }

        // --------------------------------------------------------------------
        // 4. Output results.
        // --------------------------------------------------------------------
        Console.WriteLine($"Barcode saved to: {barcodePath}");
        Console.WriteLine(colorMatch
            ? "Color verification passed: barcode bars match the expected magenta color."
            : "Color verification failed: barcode bars do not match the expected color.");

        // --------------------------------------------------------------------
        // 5. Cleanup (optional). Uncomment to delete the temporary directory.
        // --------------------------------------------------------------------
        // Directory.Delete(tempDir, true);
    }
}