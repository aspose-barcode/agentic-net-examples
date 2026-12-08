// Title: Generate Planet Postal Barcode with Custom Margins and Verify Image Size
// Description: This example creates a Planet postal barcode, applies custom padding, saves it as a PNG, and checks that the resulting image dimensions meet the expected margin requirements.
// Category-Description: Demonstrates Aspose.BarCode barcode generation with layout customization. The sample uses BarcodeGenerator, its Parameters property, and Aspose.Drawing Bitmap to produce a postal barcode, adjust padding, and validate output dimensions—common tasks for developers building mailing solutions, label printers, or automated document workflows. Explore similar examples for QR codes, linear symbologies, and image export options.
// Prompt: Generate a postal barcode with custom margin settings and verify image dimensions match expectations.
// Tags: postal barcode, margin, image verification, png, aspose.barcode, barcodegenerator, bitmap

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates how to generate a Planet postal barcode with custom margins,
/// save it as a PNG image, and verify that the image dimensions satisfy the
/// expected margin constraints.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, applies padding,
    /// saves the image, and writes verification results to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the generated barcode image.
        string outputPath = "PostalPlanet.png";

        // Initialize the barcode generator for the Planet postal symbology
        // with the sample data "123456".
        using (var generator = new BarcodeGenerator(EncodeTypes.Planet, "123456"))
        {
            // Configure visual properties: module size (XDimension) and bar height.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Parameters.Barcode.BarHeight.Pixels = 50f;

            // Apply custom padding (margins) around the barcode.
            generator.Parameters.Barcode.Padding.Left.Pixels   = 10f;
            generator.Parameters.Barcode.Padding.Top.Pixels    = 15f;
            generator.Parameters.Barcode.Padding.Right.Pixels  = 10f;
            generator.Parameters.Barcode.Padding.Bottom.Pixels = 15f;

            // Generate the barcode image as a Bitmap object.
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Save the bitmap to a PNG file.
                bitmap.Save(outputPath, ImageFormat.Png);

                // Retrieve the numeric margin values for verification.
                int leftMargin   = (int)generator.Parameters.Barcode.Padding.Left.Pixels;
                int rightMargin  = (int)generator.Parameters.Barcode.Padding.Right.Pixels;
                int topMargin    = (int)generator.Parameters.Barcode.Padding.Top.Pixels;
                int bottomMargin = (int)generator.Parameters.Barcode.Padding.Bottom.Pixels;

                // Verify that the image width and height are at least the sum of the corresponding margins.
                bool widthOk  = bitmap.Width  >= leftMargin + rightMargin;
                bool heightOk = bitmap.Height >= topMargin + bottomMargin;

                // Output the results to the console.
                Console.WriteLine($"Generated barcode saved to: {outputPath}");
                Console.WriteLine($"Image dimensions: {bitmap.Width}x{bitmap.Height} pixels");
                Console.WriteLine($"Expected minimum width (margins): {leftMargin + rightMargin} pixels");
                Console.WriteLine($"Expected minimum height (margins): {topMargin + bottomMargin} pixels");
                Console.WriteLine($"Width verification: {(widthOk ? "PASS" : "FAIL")}");
                Console.WriteLine($"Height verification: {(heightOk ? "PASS" : "FAIL")}");
            }
        }
    }
}