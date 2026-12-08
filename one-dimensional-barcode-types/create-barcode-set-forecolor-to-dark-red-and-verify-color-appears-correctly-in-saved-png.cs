// Title: Generate Code128 Barcode with Dark Red Bars and Verify PNG Color
// Description: This example creates a Code128 barcode, sets the bar color to dark red, saves it as a PNG, and checks that the saved image contains the specified color.
// Category-Description: Demonstrates Aspose.BarCode barcode generation and image verification. It uses BarcodeGenerator, EncodeTypes, BarCodeImageFormat, and Aspose.Drawing classes to customize barcode appearance and validate output. Typical use cases include customizing barcode colors for branding and ensuring correct rendering in automated pipelines.
// Prompt: Create a barcode, set ForeColor to dark red, and verify color appears correctly in saved PNG.
// Tags: barcode, code128, color, png, verification, aspose.barcode, aspose.drawing, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Code128 barcode with a dark red foreground,
/// saves it as a PNG file, and verifies that the saved image contains the expected color.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode creation, saving, and color verification.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "barcode.png");

        // Create a barcode generator for Code128 symbology with the data "123456".
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the barcode's foreground (bar) color to dark red (ARGB: 255,139,0,0).
            generator.Parameters.Barcode.BarColor = Color.FromArgb(255, 139, 0, 0);

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Prepare to verify that the saved PNG contains the dark red color.
        bool colorFound = false;
        Color targetColor = Color.FromArgb(255, 139, 0, 0);

        // Load the saved image and scan each pixel until the target color is found.
        using (var bitmap = new Bitmap(outputPath))
        {
            for (int y = 0; y < bitmap.Height && !colorFound; y++)
            {
                for (int x = 0; x < bitmap.Width && !colorFound; x++)
                {
                    if (bitmap.GetPixel(x, y).ToArgb() == targetColor.ToArgb())
                    {
                        colorFound = true;
                    }
                }
            }
        }

        // Output the verification result to the console.
        Console.WriteLine(colorFound
            ? "Verification succeeded: dark red color is present in the barcode image."
            : "Verification failed: dark red color not found in the barcode image.");
    }
}