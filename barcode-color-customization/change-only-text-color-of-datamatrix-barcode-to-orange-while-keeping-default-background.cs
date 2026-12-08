// Title: Change DataMatrix barcode text color to orange
// Description: Demonstrates how to generate a DataMatrix barcode with orange text while retaining the default white background.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to customize barcode appearance using the BarcodeGenerator class. It shows setting text color via CodeTextParameters, a common requirement when matching branding colors or improving visual contrast. Developers working with barcode rendering often need to adjust colors, sizes, and formats, and this snippet provides a quick reference for such tasks.
// Prompt: Change only the text color of a DataMatrix barcode to orange while keeping default background.
// Tags: datamatrix, text-color, orange, barcode-generation, aspose.barcode, png, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates a DataMatrix barcode with orange text and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the output folder, configures the barcode generator,
    /// sets the text color to orange, saves the image, and writes the result path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the generated barcode image.
        string outputPath = Path.Combine(outputDir, "DataMatrix_OrangeText.png");

        // Initialize the barcode generator for a DataMatrix symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "ABC123"))
        {
            // Set only the text (code) color to orange; background remains default.
            generator.Parameters.Barcode.CodeTextParameters.Color = Color.Orange;

            // Save the barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}