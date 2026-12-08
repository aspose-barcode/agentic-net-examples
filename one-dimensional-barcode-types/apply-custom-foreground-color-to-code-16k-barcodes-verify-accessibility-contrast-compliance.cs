// Title: Custom foreground color for Code 16K barcode with accessibility contrast check
// Description: Demonstrates how to set a custom bar color for a Code 16K barcode, save it as PNG, and evaluate WCAG contrast compliance.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on visual customization and accessibility verification. It showcases the BarcodeGenerator class, EncodeTypes, and Aspose.Drawing color handling to produce high‑contrast barcodes, a common requirement for developers creating readable printed or digital labels.
// Prompt: Apply custom foreground color to Code 16K barcodes, verify accessibility contrast compliance.
// Tags: code16k, color, png, barcodegenerator, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates a Code 16K barcode with a custom foreground color, saves it as PNG,
/// and checks the color contrast against WCAG accessibility standards.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary output directory and define the output file path
        string outputDir = Path.Combine(Path.GetTempPath(), "Code16KDemo");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }
        string outputPath = Path.Combine(outputDir, "Code16K_CustomColor.png");

        // Create and configure the barcode generator for Code 16K symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.Code16K, "Aspose.Barcode"))
        {
            // Set the module (X) dimension in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Apply custom foreground (bar) and background colors
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Blue;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;

            // Optional: adjust the aspect ratio (recommended value > 8 for Code 16K)
            generator.Parameters.Barcode.Code16K.AspectRatio = 10f;

            // Save the generated barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Compute and display the WCAG contrast ratio between foreground and background colors
        double contrastRatio = ComputeContrastRatio(Aspose.Drawing.Color.Blue, Aspose.Drawing.Color.White);
        Console.WriteLine($"Contrast ratio (foreground vs. background): {contrastRatio:F2}:1");

        // Evaluate the contrast ratio against WCAG AA and AAA thresholds
        if (contrastRatio >= 7.0)
        {
            Console.WriteLine("Meets WCAG AAA contrast requirement.");
        }
        else if (contrastRatio >= 4.5)
        {
            Console.WriteLine("Meets WCAG AA contrast requirement.");
        }
        else
        {
            Console.WriteLine("Does NOT meet WCAG AA contrast requirement.");
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode image saved to: {outputPath}");
    }

    // Compute contrast ratio according to WCAG guidelines
    static double ComputeContrastRatio(Aspose.Drawing.Color foreColor, Aspose.Drawing.Color backColor)
    {
        double lumFore = GetRelativeLuminance(foreColor);
        double lumBack = GetRelativeLuminance(backColor);
        double lighter = Math.Max(lumFore, lumBack);
        double darker = Math.Min(lumFore, lumBack);
        return (lighter + 0.05) / (darker + 0.05);
    }

    // Calculate relative luminance for an sRGB color
    static double GetRelativeLuminance(Aspose.Drawing.Color color)
    {
        double RsRGB = color.R / 255.0;
        double GsRGB = color.G / 255.0;
        double BsRGB = color.B / 255.0;

        double R = (RsRGB <= 0.03928) ? RsRGB / 12.92 : Math.Pow((RsRGB + 0.055) / 1.055, 2.4);
        double G = (GsRGB <= 0.03928) ? GsRGB / 12.92 : Math.Pow((GsRGB + 0.055) / 1.055, 2.4);
        double B = (BsRGB <= 0.03928) ? BsRGB / 12.92 : Math.Pow((BsRGB + 0.055) / 1.055, 2.4);

        return 0.2126 * R + 0.7152 * G + 0.0722 * B;
    }
}