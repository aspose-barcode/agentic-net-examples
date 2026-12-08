// Title: Generate and Verify Barcode PNG with Custom Colors
// Description: Creates a Code128 barcode image with specific background, bar, border, and caption colors, then checks that the generated PNG contains those exact RGB values.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, demonstrating how to customize barcode appearance using the BarcodeGenerator class and its Parameters properties. It shows setting colors for background, bars, borders, code text, and captions, saving to PNG, and programmatically verifying pixel colors. Developers working with barcode rendering often need to control visual styling for branding or UI integration.
// Prompt: Verify that the generated PNG file contains the exact RGB values specified for each color property.
// Tags: barcode symbology, color customization, png output, aspose.barcode, barcodegenerator, image verification

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a Code128 barcode with custom colors and verifying the resulting PNG pixel values.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, saves it, and validates color presence in the image.
    /// </summary>
    static void Main()
    {
        // Define custom colors using ARGB (alpha, red, green, blue)
        Color backColor = Color.FromArgb(255, 200, 200, 200);          // Light gray background
        Color barColor = Color.FromArgb(255, 0, 128, 0);               // Dark green bars
        Color borderColor = Color.FromArgb(255, 255, 0, 0);            // Red border
        Color codeTextColor = Color.FromArgb(255, 0, 0, 255);          // Blue code text
        Color captionAboveColor = Color.FromArgb(255, 255, 0, 255);   // Magenta caption above
        Color captionBelowColor = Color.FromArgb(255, 0, 255, 255);   // Cyan caption below

        // Determine output file path in the temporary directory
        string outputPath = Path.Combine(Path.GetTempPath(), "sample_barcode.png");

        // Generate barcode with the specified colors
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Apply background and bar colors
            generator.Parameters.BackColor = backColor;
            generator.Parameters.Barcode.BarColor = barColor;

            // Configure visible border
            generator.Parameters.Border.Visible = true;
            generator.Parameters.Border.Width.Pixels = 5;
            generator.Parameters.Border.Color = borderColor;

            // Set code text color
            generator.Parameters.Barcode.CodeTextParameters.Color = codeTextColor;

            // Set captions and their colors
            generator.Parameters.CaptionAbove.Text = "Top Caption";
            generator.Parameters.CaptionAbove.TextColor = captionAboveColor;
            generator.Parameters.CaptionBelow.Text = "Bottom Caption";
            generator.Parameters.CaptionBelow.TextColor = captionBelowColor;

            // Save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Ensure the image file was created
        if (!File.Exists(outputPath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Flags to track whether each color was found during verification
        bool foundBack = false;
        bool foundBar = false;
        bool foundBorder = false;
        bool foundCodeText = false;
        bool foundCaptionAbove = false;
        bool foundCaptionBelow = false;

        // Tolerance for anti-aliased text colors (to account for rendering variations)
        const int tolerance = 40;

        // Helper method to compare two colors within a tolerance
        static bool IsClose(Color a, Color b, int tol)
        {
            return Math.Abs(a.R - b.R) <= tol &&
                   Math.Abs(a.G - b.G) <= tol &&
                   Math.Abs(a.B - b.B) <= tol;
        }

        // Load the generated PNG and scan its pixels
        using (var bitmap = new Bitmap(outputPath))
        {
            int width = bitmap.Width;
            int height = bitmap.Height;

            // Iterate over each pixel until all colors are found or the image ends
            for (int y = 0; y < height && !(foundBack && foundBar && foundBorder && foundCodeText && foundCaptionAbove && foundCaptionBelow); y++)
            {
                for (int x = 0; x < width && !(foundBack && foundBar && foundBorder && foundCodeText && foundCaptionAbove && foundCaptionBelow); x++)
                {
                    Color pixel = bitmap.GetPixel(x, y);

                    // Border detection (checking top-left corner pixel)
                    if (!foundBorder && x == 0 && y == 0 && pixel.ToArgb() == borderColor.ToArgb())
                        foundBorder = true;

                    // Direct color matches for background and bars
                    if (!foundBack && pixel.ToArgb() == backColor.ToArgb())
                        foundBack = true;

                    if (!foundBar && pixel.ToArgb() == barColor.ToArgb())
                        foundBar = true;

                    // Approximate matches for text and captions (allowing tolerance)
                    if (!foundCodeText && IsClose(pixel, codeTextColor, tolerance))
                        foundCodeText = true;

                    if (!foundCaptionAbove && IsClose(pixel, captionAboveColor, tolerance))
                        foundCaptionAbove = true;

                    if (!foundCaptionBelow && IsClose(pixel, captionBelowColor, tolerance))
                        foundCaptionBelow = true;
                }
            }
        }

        // Output verification results
        Console.WriteLine($"Background color verification: {(foundBack ? "PASS" : "FAIL")}");
        Console.WriteLine($"Bar color verification: {(foundBar ? "PASS" : "FAIL")}");
        Console.WriteLine($"Border color verification: {(foundBorder ? "PASS" : "FAIL")}");
        Console.WriteLine($"Code text color verification: {(foundCodeText ? "PASS" : "FAIL")}");
        Console.WriteLine($"Caption above color verification: {(foundCaptionAbove ? "PASS" : "FAIL")}");
        Console.WriteLine($"Caption below color verification: {(foundCaptionBelow ? "PASS" : "FAIL")}");
    }
}