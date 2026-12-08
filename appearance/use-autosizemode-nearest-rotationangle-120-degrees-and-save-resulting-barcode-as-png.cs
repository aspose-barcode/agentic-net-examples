// Title: Generate Code128 Barcode with AutoSizeMode Nearest and 120° Rotation
// Description: Creates a Code128 barcode, sets AutoSizeMode to Nearest, rotates it 120 degrees, and saves it as a PNG file.
// Category-Description: This example demonstrates basic barcode generation using Aspose.BarCode. It showcases the BarcodeGenerator class together with EncodeTypes, AutoSizeMode, and BarCodeImageFormat to produce a customized image. Typical scenarios include creating barcodes for product labeling, inventory systems, or any application requiring rotated and auto‑sized barcode graphics.
// Prompt: Use AutoSizeMode Nearest, RotationAngle 120 degrees, and save resulting barcode as PNG.
// Tags: code128, autosizemode, rotation, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a Code128 barcode with AutoSizeMode set to Nearest,
/// rotate it by 120 degrees, and save the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the temporary output file path for the generated PNG barcode.
        string outputPath = Path.Combine(Path.GetTempPath(), "barcode_nearest_120.png");

        // Initialize the BarcodeGenerator with Code128 symbology and the data to encode.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set the auto‑size mode to Nearest to let the generator choose the best size.
            generator.Parameters.AutoSizeMode = AutoSizeMode.Nearest;

            // Specify the desired image dimensions (width and height) in pixels.
            generator.Parameters.ImageWidth.Pixels = 300f;
            generator.Parameters.ImageHeight.Pixels = 300f;

            // Rotate the barcode image by 120 degrees.
            generator.Parameters.RotationAngle = 120f;

            // Save the generated barcode as a PNG file to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}