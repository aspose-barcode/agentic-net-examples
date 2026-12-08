// Title: Apply custom text color to a Code128 barcode
// Description: Demonstrates how to set a custom text color for a barcode while keeping the bar and background colors at their default values. The example generates a Code128 barcode image and saves it as PNG.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to customize barcode appearance using the BarcodeGenerator class. It shows typical use cases such as changing text color, which developers often need when integrating barcodes into branded documents or UI elements. The snippet highlights key API classes like BarcodeGenerator, EncodeTypes, and BarCodeImageFormat, useful for developers working with barcode creation and image export.
// Prompt: Apply a custom text color to a barcode while leaving bar and background colors at defaults.
// Tags: code128, barcode, text color, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates a Code128 barcode with a custom text color and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates an output folder, configures the barcode generator,
    /// applies a green text color, saves the image, and writes the result path to the console.
    /// </summary>
    static void Main()
    {
        // Define a temporary directory for the output image.
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeColorDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG file.
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Initialize the barcode generator for Code128 with sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set only the text (code) color to green; bars and background remain default.
            generator.Parameters.Barcode.CodeTextParameters.Color = Color.Green;

            // Save the barcode image as PNG.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}