// Title: Generate Rotated and Bordered Code128 Barcode and Save as PNG
// Description: This example creates a Code128 barcode, rotates it 270 degrees, adds a visible border, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation with rotation and border settings. The example uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to configure visual properties such as rotation angle and border visibility, which are common tasks when customizing barcode appearance for print or display. Developers often need to adjust orientation and add borders to meet layout requirements in packaging, labeling, and inventory systems.
// Prompt: Set RotationAngle to 270 degrees, enable Border.Visible, and save rotated bordered barcode as PNG.
// Tags: code128, rotation, border, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a rotated and bordered Code128 barcode and save it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, applies rotation and border, then saves the image.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "RotatedBorderedBarcode.png");

        // Initialize the barcode generator with Code128 symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ASPOSE"))
        {
            // Rotate the barcode 270 degrees (counter‑clockwise).
            generator.Parameters.RotationAngle = 270f;

            // Make the border around the barcode visible.
            generator.Parameters.Border.Visible = true;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}