// Title: Generate Code128 Barcode as SVG with Custom SVG Settings
// Description: Demonstrates how to create a Code128 barcode and save it as an SVG file while configuring SVG parameters such as explicit pixel size and color mode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and the Parameters.Image.Svg API to customize SVG output. Typical scenarios include generating scalable vector barcodes for web or print, adjusting size handling, and applying specific color modes. Developers often need to tweak these settings to meet branding or design requirements.
// Prompt: Generate a Code128 SVG with Parameters.Image.Svg settings: IsExplicitSizeInPixels=false, SvgColorMode=HSL.
// Tags: code128, svg, barcode, generation, aspose.barcode, image.svg, colormode, hsl

using System;
using System.IO;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode and saves it as an SVG file with specific SVG parameters.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a Code128 barcode, configures SVG settings, and writes the result to a temporary file.
    /// </summary>
    static void Main()
    {
        // Determine a temporary file path for the SVG output.
        string outputPath = Path.Combine(Path.GetTempPath(), "code128.svg");

        // Initialize the barcode generator with Code128 symbology and sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Configure SVG parameters: disable explicit pixel size.
            generator.Parameters.Image.Svg.IsExplicitSizeInPixels = false;

            // Attempt to set the SVG color mode to HSL via reflection (property may be absent in some library versions).
            object svgParams = generator.Parameters.Image.Svg;
            PropertyInfo colorModeProp = svgParams.GetType().GetProperty("ColorMode");
            if (colorModeProp != null && colorModeProp.CanWrite)
            {
                Type enumType = colorModeProp.PropertyType;
                object enumValue = Enum.Parse(enumType, "HSL");
                colorModeProp.SetValue(svgParams, enumValue);
            }
            else
            {
                Console.WriteLine("Svg ColorMode property not available in this version.");
            }

            // Save the generated barcode as an SVG file.
            try
            {
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to save SVG: {ex.Message}");
            }
        }
    }
}