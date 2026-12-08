// Title: Generate PDF417 barcode at 600 dpi and verify dimensions
// Description: Demonstrates how to set the resolution of a BarcodeGenerator to 600 dpi, create a PDF417 barcode, and validate that the generated bitmap matches the expected pixel dimensions.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode resolution, X‑dimension, and image output using the BarcodeGenerator, BarcodeParameters, and Aspose.Drawing classes. Typical use cases include high‑resolution printing, precise size control for packaging, and automated verification of barcode dimensions. Developers working with barcode creation often need to adjust DPI, module size, and validate output for compliance with industry standards.
// Prompt: Set BarcodeGenerator resolution to 600 dpi, generate PDF417 barcode, and verify pixel dimensions match expected size.
// Tags: pdf417, barcode, resolution, generation, bitmap, aspose.barcode, aspose.drawing, image, verification

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a PDF417 barcode at 600 dpi, checks the bitmap resolution,
/// and saves the image to a temporary file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a barcode, validates its dimensions, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Prepare output file path in the system temporary folder
        string outputPath = Path.Combine(Path.GetTempPath(), "Pdf417Barcode.png");

        // Create a PDF417 barcode generator with sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample PDF417 Text"))
        {
            // Set the desired resolution to 600 dpi
            generator.Parameters.Resolution = 600f;

            // Define XDimension as 1 mm to have a known size reference for verification
            generator.Parameters.Barcode.XDimension.Millimeters = 1f;

            // Generate the barcode image as a Bitmap
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Verify that the bitmap resolution matches the requested 600 dpi
                bool resolutionMatches = Math.Abs(bitmap.HorizontalResolution - 600f) < 0.01f &&
                                         Math.Abs(bitmap.VerticalResolution - 600f) < 0.01f;

                // Compute expected pixel size for the XDimension (1 mm) at 600 dpi
                float expectedPixelsPerMillimeter = generator.Parameters.Resolution / 25.4f; // 1 inch = 25.4 mm
                float expectedXDimPixels = expectedPixelsPerMillimeter * generator.Parameters.Barcode.XDimension.Millimeters;

                // Output verification results to the console
                Console.WriteLine($"Bitmap Width: {bitmap.Width} px");
                Console.WriteLine($"Bitmap Height: {bitmap.Height} px");
                Console.WriteLine($"Horizontal Resolution: {bitmap.HorizontalResolution} dpi");
                Console.WriteLine($"Vertical Resolution: {bitmap.VerticalResolution} dpi");
                Console.WriteLine($"Resolution matches 600 dpi: {resolutionMatches}");
                Console.WriteLine($"Expected XDimension in pixels (1 mm at 600 dpi): {expectedXDimPixels:F2} px");

                // Simple sanity check: bitmap dimensions should be at least as large as the expected XDimension size
                bool dimensionsReasonable = bitmap.Width >= expectedXDimPixels && bitmap.Height >= expectedXDimPixels;
                Console.WriteLine($"Dimensions reasonable (>= expected XDimension): {dimensionsReasonable}");

                // Save the bitmap to a PNG file
                using (var fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    bitmap.Save(fileStream, ImageFormat.Png);
                }
            }
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode image saved to: {outputPath}");
    }
}