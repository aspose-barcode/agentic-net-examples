// Title: Set barcode text font to Verdana bold 14pt using Aspose.BarCode
// Description: Demonstrates how to generate a Code128 barcode and customize the human‑readable text font to Verdana, bold, 14 pt for better readability.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to modify barcode text appearance. It showcases the BarcodeGenerator class together with EncodeTypes, CodeTextParameters, and FontMode to control font family, style, and size. Developers creating printable or on‑screen barcodes often need to adjust text fonts to match branding or accessibility requirements.
// Prompt: Set barcode text font to Verdana, bold style, size 14 pt for improved readability.
// Tags: code128, set-font, png, barcodegenerator, aspose.barcode, generation, font

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates a Code128 barcode image and applies a custom Verdana bold 14 pt font to the barcode text.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the output directory, configures the barcode generator,
    /// sets the desired font properties, saves the image, and reports the result.
    /// </summary>
    static void Main()
    {
        // Define a temporary folder for the generated barcode image
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the PNG file that will be created
        string outputPath = Path.Combine(outputDir, "barcode.png");

        try
        {
            // Initialize the generator for Code128 symbology with sample data
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
            {
                // Switch to manual font mode to allow explicit size specification
                generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;

                // Apply the requested font family, style, and size
                generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "Verdana";
                generator.Parameters.Barcode.CodeTextParameters.Font.Style = FontStyle.Bold;
                generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 14f;

                // Save the barcode as a PNG image
                generator.Save(outputPath, BarCodeImageFormat.Png);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}