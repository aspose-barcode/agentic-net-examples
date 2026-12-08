// Title: Resetting Barcode Background Color to Default White
// Description: Demonstrates how to change a barcode's background color to gray, save it, then reset the background to the default white and save again.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator and its Parameters to modify visual properties such as background color. Typical use cases include customizing barcode appearance for branding or readability, then reverting to default settings for standard output. Developers often need to adjust colors, fonts, and sizes before exporting barcodes to image formats like PNG.
// Prompt: Reset the barcode background to default white after previously setting it to gray.
// Tags: barcode symbology, background color, image generation, png, aspose.barcode, code128

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates resetting the barcode background color to the default white after setting it to gray.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a Code128 barcode, saves it with a gray background, then resets the background to white and saves again.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the output files
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeBackgroundDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define file paths for the gray and white background images
        string grayPath = Path.Combine(tempDir, "barcode_gray.png");
        string whitePath = Path.Combine(tempDir, "barcode_white.png");

        // Initialize the barcode generator with Code128 symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the background color to gray and save the image
            generator.Parameters.BackColor = Color.Gray;
            generator.Save(grayPath, BarCodeImageFormat.Png);

            // Reset the background color to the default white and save the image
            generator.Parameters.BackColor = Color.White;
            generator.Save(whitePath, BarCodeImageFormat.Png);
        }

        // Output the locations of the generated barcode images
        Console.WriteLine("Gray background barcode saved to: " + grayPath);
        Console.WriteLine("White background barcode saved to: " + whitePath);
    }
}