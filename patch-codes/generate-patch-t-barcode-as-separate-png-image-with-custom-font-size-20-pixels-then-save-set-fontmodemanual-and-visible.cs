// Title: Generate Patch Code barcode (Patch T) as PNG with custom font size
// Description: Demonstrates creating a Patch Code barcode using Aspose.BarCode, setting manual font mode, a 20‑pixel font size, and positioning the code text below the symbol, then saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It showcases the BarcodeGenerator class, EncodeTypes enumeration, and CodeTextParameters settings for customizing text appearance. Typical use cases include generating printable barcode images with specific font styling and layout for inventory, tracking, or labeling applications. Developers often need to control font mode, size, and location when integrating barcodes into graphics or documents.
// Prompt: Generate Patch T barcode as separate PNG image with custom font size 20 pixels, then save. Set FontMode.Manual and a visible CodeText location.
// Tags: patchcode, barcode, generation, png, aspose.barcode, fontmode, codetext

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Patch Code barcode (Patch T) with custom font settings and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, configures text appearance, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "PatchT.png");

        // Create a BarcodeGenerator for the PatchCode symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch T"))
        {
            // Set manual font mode so we can specify an exact size.
            generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;

            // Apply a 20‑pixel font size to the code text.
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Pixels = 20f;

            // Position the code text below the barcode to make it visible.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved.
        Console.WriteLine($"Patch T barcode saved to: {outputPath}");
    }
}