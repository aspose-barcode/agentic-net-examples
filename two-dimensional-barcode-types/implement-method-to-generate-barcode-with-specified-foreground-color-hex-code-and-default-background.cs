// Title: Generate Code128 barcode with custom foreground color
// Description: Demonstrates creating a Code128 barcode image, setting the bar (foreground) color using a hex string while keeping the background default (white).
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class together with EncodeTypes and BarCodeImageFormat to produce barcode images. Typical use cases include customizing barcode appearance (e.g., bar color) for branding or visual integration, while relying on default background settings. Developers often need to convert color specifications from hex strings and save the result in common image formats such as PNG.
// Prompt: Implement method to generate barcode with specified foreground color hex code and default background.
// Tags: barcode, code128, color, hex, generation, png, aspose.barcode, csharp

using System;
using System.IO;
using System.Globalization;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode image with a custom foreground color.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that calls <see cref="GenerateBarcode"/> and reports the result.
    /// </summary>
    static void Main()
    {
        // Input data for the barcode
        string codeText = "1234567890";

        // Desired bar (foreground) color in hex notation (green)
        string hexColor = "#00FF00";

        // Temporary file path for the generated PNG image
        string outputPath = Path.Combine(Path.GetTempPath(), "barcode.png");

        try
        {
            // Generate the barcode image with the specified parameters
            GenerateBarcode(codeText, hexColor, outputPath);
            Console.WriteLine($"Barcode image saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    /// <summary>
    /// Generates a Code128 barcode image, applying a custom foreground color while leaving the background at its default (white).
    /// </summary>
    /// <param name="codeText">The text to encode in the barcode.</param>
    /// <param name="hexColor">Hexadecimal color string for the barcode bars (e.g., "#RRGGBB" or "#AARRGGBB").</param>
    /// <param name="outputPath">File system path where the PNG image will be saved.</param>
    static void GenerateBarcode(string codeText, string hexColor, string outputPath)
    {
        // Validate input arguments
        if (string.IsNullOrEmpty(codeText))
            throw new ArgumentException("Code text must not be null or empty.", nameof(codeText));
        if (string.IsNullOrEmpty(hexColor))
            throw new ArgumentException("Hex color must not be null or empty.", nameof(hexColor));
        if (string.IsNullOrEmpty(outputPath))
            throw new ArgumentException("Output path must not be null or empty.", nameof(outputPath));

        // Convert the hex string to an Aspose.Drawing.Color instance
        Color barColor = ColorFromHex(hexColor);

        // Initialize the barcode generator for Code128 symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Apply the custom bar (foreground) color
            generator.Parameters.Barcode.BarColor = barColor;

            // Background color is left as default (white)
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }
    }

    /// <summary>
    /// Parses a hexadecimal color string and returns the corresponding <see cref="Color"/>.
    /// Supports both 6‑character (RRGGBB) and 8‑character (AARRGGBB) formats.
    /// </summary>
    /// <param name="hex">Hexadecimal color string, optionally prefixed with '#'.</param>
    /// <returns>A <see cref="Color"/> representing the specified color.</returns>
    static Color ColorFromHex(string hex)
    {
        // Remove leading '#' if present
        if (hex.StartsWith("#"))
            hex = hex.Substring(1);

        if (hex.Length == 6) // RRGGBB format
        {
            int r = int.Parse(hex.Substring(0, 2), NumberStyles.HexNumber);
            int g = int.Parse(hex.Substring(2, 2), NumberStyles.HexNumber);
            int b = int.Parse(hex.Substring(4, 2), NumberStyles.HexNumber);
            return Color.FromArgb(255, r, g, b); // Fully opaque
        }
        else if (hex.Length == 8) // AARRGGBB format
        {
            int a = int.Parse(hex.Substring(0, 2), NumberStyles.HexNumber);
            int r = int.Parse(hex.Substring(2, 2), NumberStyles.HexNumber);
            int g = int.Parse(hex.Substring(4, 2), NumberStyles.HexNumber);
            int b = int.Parse(hex.Substring(6, 2), NumberStyles.HexNumber);
            return Color.FromArgb(a, r, g, b);
        }
        else
        {
            throw new ArgumentException("Hex color must be in format RRGGBB or AARRGGBB.", nameof(hex));
        }
    }
}