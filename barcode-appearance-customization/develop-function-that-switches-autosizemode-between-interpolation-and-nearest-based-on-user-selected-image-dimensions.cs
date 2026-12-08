// Title: AutoSizeMode selection based on image dimensions
// Description: Demonstrates how to choose Aspose.BarCode AutoSizeMode (Interpolation or Nearest) depending on the width‑height ratio of the target image.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating the use of BarcodeGenerator, AutoSizeMode, and image size parameters. Developers often need to control barcode scaling for different image dimensions, choosing between Interpolation for wider images and Nearest for taller or square images. Ideal for tutorials on barcode rendering, image output, and format selection.
// Prompt: Develop a function that switches AutoSizeMode between Interpolation and Nearest based on user‑selected image dimensions.
// Tags: datamatrix, autosizemode, image, generation, png, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates switching AutoSizeMode based on image dimensions and generating DataMatrix barcodes.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates sample barcodes with different AutoSizeMode settings.
    /// </summary>
    static void Main()
    {
        // Create a temporary directory for output files
        string outputDir = Path.Combine(Path.GetTempPath(), "AutoSizeModeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define sample dimensions:
        // width1 > height1 => Interpolation mode
        int width1 = 400;
        int height1 = 200;

        // width2 <= height2 => Nearest mode
        int width2 = 200;
        int height2 = 400;

        // Build output file paths
        string path1 = Path.Combine(outputDir, "Barcode_Interpolation.png");
        string path2 = Path.Combine(outputDir, "Barcode_Nearest.png");

        // Generate barcodes with appropriate AutoSizeMode
        GenerateBarcodeWithAutoSize(path1, width1, height1);
        GenerateBarcodeWithAutoSize(path2, width2, height2);

        // Inform the user where the files were saved
        Console.WriteLine("Barcodes generated:");
        Console.WriteLine(path1);
        Console.WriteLine(path2);
    }

    /// <summary>
    /// Generates a DataMatrix barcode saved to <paramref name="outputPath"/> using an AutoSizeMode
    /// selected based on the provided image dimensions.
    /// </summary>
    /// <param name="outputPath">Full file path for the generated barcode image.</param>
    /// <param name="imageWidth">Desired image width in pixels.</param>
    /// <param name="imageHeight">Desired image height in pixels.</param>
    static void GenerateBarcodeWithAutoSize(string outputPath, int imageWidth, int imageHeight)
    {
        // Choose AutoSizeMode: Interpolation for wider images, Nearest otherwise
        AutoSizeMode mode = imageWidth > imageHeight ? AutoSizeMode.Interpolation : AutoSizeMode.Nearest;

        // Initialize the barcode generator for DataMatrix symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample"))
        {
            // Apply the selected AutoSizeMode and set image dimensions
            generator.Parameters.AutoSizeMode = mode;
            generator.Parameters.ImageWidth.Pixels = (float)imageWidth;
            generator.Parameters.ImageHeight.Pixels = (float)imageHeight;

            // Set X-dimension (module size) for the barcode
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Save the barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }
    }
}