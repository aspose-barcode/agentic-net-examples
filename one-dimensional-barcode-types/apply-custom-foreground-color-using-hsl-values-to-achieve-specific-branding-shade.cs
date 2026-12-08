// Title: Generate QR Code with Custom HSL Foreground Color
// Description: Demonstrates creating a QR barcode and applying a branding‑specific foreground color defined by HSL values.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to customize barcode appearance using the BarcodeGenerator class. It shows setting the BarColor property with a color derived from HSL components, a common requirement for brand‑consistent graphics. Developers often need to generate barcodes in various image formats while matching corporate color schemes.
// Prompt: Apply a custom foreground color using HSL values to achieve a specific branding shade.
// Tags: qr, barcode, color, hsl, aspose.barcode, generation, png, branding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates a QR barcode and applies a custom foreground color derived from HSL values.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a QR code with a branding color and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define HSL components for the desired branding shade
        float hue = 210f;          // Hue: 0‑360 degrees
        float saturation = 0.75f;  // Saturation: 0‑1
        float lightness = 0.40f;   // Lightness: 0‑1

        // Convert HSL to an Aspose.Drawing.Color instance
        Color brandingColor = ColorFromHsl(hue, saturation, lightness);

        // Build the output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode_hsl.png");
        string codeText = "Branding";

        // Create a QR barcode generator with the specified text
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Apply the custom foreground color to the barcode
            generator.Parameters.Barcode.BarColor = brandingColor;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }

    /// <summary>
    /// Converts HSL color components to an Aspose.Drawing.Color.
    /// </summary>
    /// <param name="h">Hue component (0‑360).</param>
    /// <param name="s">Saturation component (0‑1).</param>
    /// <param name="l">Lightness component (0‑1).</param>
    /// <returns>A Color representing the equivalent RGB value.</returns>
    static Color ColorFromHsl(float h, float s, float l)
    {
        // Normalize hue to the range [0,360)
        h = h % 360f;
        if (h < 0) h += 360f;

        // Compute chroma and intermediate values
        float c = (1f - Math.Abs(2f * l - 1f)) * s;
        float hPrime = h / 60f;
        float x = c * (1f - Math.Abs(hPrime % 2f - 1f));

        // Determine preliminary RGB values based on hue sector
        float r1 = 0f, g1 = 0f, b1 = 0f;
        if (0f <= hPrime && hPrime < 1f)
        {
            r1 = c; g1 = x; b1 = 0f;
        }
        else if (1f <= hPrime && hPrime < 2f)
        {
            r1 = x; g1 = c; b1 = 0f;
        }
        else if (2f <= hPrime && hPrime < 3f)
        {
            r1 = 0f; g1 = c; b1 = x;
        }
        else if (3f <= hPrime && hPrime < 4f)
        {
            r1 = 0f; g1 = x; b1 = c;
        }
        else if (4f <= hPrime && hPrime < 5f)
        {
            r1 = x; g1 = 0f; b1 = c;
        }
        else if (5f <= hPrime && hPrime < 6f)
        {
            r1 = c; g1 = 0f; b1 = x;
        }

        // Add match value to shift from chroma to final RGB
        float m = l - c / 2f;
        int r = (int)Math.Round((r1 + m) * 255f);
        int g = (int)Math.Round((g1 + m) * 255f);
        int b = (int)Math.Round((b1 + m) * 255f);

        // Return the constructed color
        return Color.FromArgb(r, g, b);
    }
}