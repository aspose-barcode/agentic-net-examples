// Title: Generate Code128 barcode as SVG with HSL color mode
// Description: Demonstrates creating a Code128 barcode and exporting it to an SVG file while attempting to set the SVG color mode to HSL.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating how to configure image parameters such as SVG color mode, set barcode and background colors, and save the result in SVG format. It uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, common for developers needing vector barcode outputs for web or print.
// Prompt: Generate a Code128 SVG with Parameters.Image.Svg settings: SvgColorMode=HSL.
// Tags: code128, svg, hsl, barcode, aspose.barcode, image generation, vector graphics

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode and saves it as an SVG file,
/// attempting to set the SVG color mode to HSL via reflection.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the temporary directory.
        string outputPath = Path.Combine(Path.GetTempPath(), "code128.svg");
        // Text to encode in the barcode.
        string codeText = "1234567890";

        // Initialize the barcode generator with Code128 symbology.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Attempt to set SVG color mode to HSL via reflection (property may not exist in all versions).
            var imageParams = generator.Parameters.Image;
            var propInfo = imageParams.GetType().GetProperty("SvgColorMode");
            if (propInfo != null && propInfo.PropertyType.IsEnum)
            {
                object enumValue = Enum.Parse(propInfo.PropertyType, "HSL");
                propInfo.SetValue(imageParams, enumValue);
            }
            else
            {
                Console.WriteLine("SvgColorMode property not found; proceeding with default settings.");
            }

            // Set barcode foreground and background colors.
            generator.Parameters.Barcode.BarColor = Color.Black;
            generator.Parameters.BackColor = Color.White;

            // Save the generated barcode as an SVG file and handle possible errors.
            try
            {
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"SVG barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("evaluation", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Evaluation license does not support SVG export for this symbology.");
                }
                else
                {
                    Console.WriteLine($"Error saving barcode: {ex.Message}");
                }
            }
        }
    }
}