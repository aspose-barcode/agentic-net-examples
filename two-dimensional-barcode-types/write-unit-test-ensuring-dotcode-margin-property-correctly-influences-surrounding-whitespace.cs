// Title: DotCode Margin Influence Test
// Description: Demonstrates how setting the DotCode barcode margin (padding) changes the generated image size, verifying that whitespace around the barcode is correctly applied.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to create barcodes. It focuses on manipulating the Padding properties to control surrounding whitespace, a common requirement when integrating barcodes into documents or UI layouts. Developers often need to adjust margins to meet design specifications or printing constraints, and this snippet illustrates the typical API usage for such scenarios.
// Prompt: Write unit test ensuring DotCode margin property correctly influences surrounding whitespace.
// Tags: dotcode, barcode, margin, padding, image, generation, aspose.barcode, unit-test

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates two DotCode barcodes—one with default margins and one with custom padding—
/// then compares their image dimensions to verify that the margin settings affect surrounding whitespace.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates barcode images, compares their sizes, outputs the result,
    /// and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the test files
        string tempFolder = Path.Combine(Path.GetTempPath(), "DotCodeMarginTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the default and padded barcode images
        string defaultPath = Path.Combine(tempFolder, "default.png");
        string paddedPath = Path.Combine(tempFolder, "padded.png");

        // Generate barcode with default margins
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "MarginTest"))
        {
            // Set the X-dimension (module size) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 10;
            // Save the image using PNG format
            generator.Save(defaultPath, BarCodeImageFormat.Png);
        }

        // Generate barcode with increased margins (padding)
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "MarginTest"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 10;
            // Apply 10 points of padding on all sides
            generator.Parameters.Barcode.Padding.Left.Point = 10f;
            generator.Parameters.Barcode.Padding.Right.Point = 10f;
            generator.Parameters.Barcode.Padding.Top.Point = 10f;
            generator.Parameters.Barcode.Padding.Bottom.Point = 10f;
            // Save the padded image
            generator.Save(paddedPath, BarCodeImageFormat.Png);
        }

        // Load images to compare dimensions
        int defaultWidth, defaultHeight, paddedWidth, paddedHeight;

        using (var bmp = new Bitmap(defaultPath))
        {
            defaultWidth = bmp.Width;
            defaultHeight = bmp.Height;
        }

        using (var bmp = new Bitmap(paddedPath))
        {
            paddedWidth = bmp.Width;
            paddedHeight = bmp.Height;
        }

        // Verify that padding increased the image size
        bool widthIncreased = paddedWidth > defaultWidth;
        bool heightIncreased = paddedHeight > defaultHeight;

        // Output the comparison results
        Console.WriteLine($"Default size: {defaultWidth}x{defaultHeight}");
        Console.WriteLine($"Padded size:  {paddedWidth}x{paddedHeight}");
        Console.WriteLine($"Width increased: {widthIncreased}");
        Console.WriteLine($"Height increased: {heightIncreased}");

        // Report test outcome based on dimension changes
        if (widthIncreased && heightIncreased)
        {
            Console.WriteLine("Test Passed: Margin property correctly influences surrounding whitespace.");
        }
        else
        {
            Console.WriteLine("Test Failed: Margin property did not affect image dimensions as expected.");
        }

        // Cleanup temporary files and folder
        try
        {
            if (File.Exists(defaultPath)) File.Delete(defaultPath);
            if (File.Exists(paddedPath)) File.Delete(paddedPath);
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored - cleanup failure should not affect test result
        }
    }
}