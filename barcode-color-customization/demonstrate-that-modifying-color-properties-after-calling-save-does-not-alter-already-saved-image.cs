// Title: Demonstrate that modifying barcode colors after saving does not affect the saved image
// Description: This example generates a Code128 barcode, saves it, then changes its color properties and saves a second image. It verifies that the first saved file retains its original colors while the second reflects the changes.
// Category-Description: Aspose.BarCode generation examples that illustrate how to configure visual properties such as BarColor and BackColor, save barcodes to image formats, and understand the immutability of already saved files. Developers working with barcode rendering often need to adjust appearance dynamically; this snippet shows the correct workflow using BarcodeGenerator, BarCodeImageFormat, and Aspose.Drawing classes.
// Prompt: Demonstrate that modifying color properties after calling Save does not alter the already saved image.
// Tags: barcode, color, save, png, aspose.barcode, generation, image, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Provides a demonstration of barcode color manipulation and image saving using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, saves it, changes colors, saves again,
    /// and verifies that the first saved image retains its original background color.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store generated images
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeColorDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the two barcode images
        string firstPath = Path.Combine(tempFolder, "barcode1.png");
        string secondPath = Path.Combine(tempFolder, "barcode2.png");

        // Generate a barcode with initial colors and save the first image
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Set initial bar and background colors
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Red;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;

            // Save the first image (colors: red bars on white background)
            generator.Save(firstPath, BarCodeImageFormat.Png);

            // Change colors after the first save
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Blue;
            generator.Parameters.BackColor = Aspose.Drawing.Color.Yellow;

            // Save the second image (colors: blue bars on yellow background)
            generator.Save(secondPath, BarCodeImageFormat.Png);
        }

        // Verify that the first image's background color remains white
        bool firstBackgroundMatches;
        using (var bmp1 = new Bitmap(firstPath))
        {
            var pixel = bmp1.GetPixel(0, 0);
            firstBackgroundMatches = pixel.ToArgb() == Aspose.Drawing.Color.White.ToArgb();
        }

        // Verify that the second image's background color is yellow
        bool secondBackgroundMatches;
        using (var bmp2 = new Bitmap(secondPath))
        {
            var pixel = bmp2.GetPixel(0, 0);
            secondBackgroundMatches = pixel.ToArgb() == Aspose.Drawing.Color.Yellow.ToArgb();
        }

        // Output verification results and the location of saved images
        Console.WriteLine($"First image background unchanged (White): {firstBackgroundMatches}");
        Console.WriteLine($"Second image background reflects change (Yellow): {secondBackgroundMatches}");
        Console.WriteLine($"Images saved in: {tempFolder}");
    }
}