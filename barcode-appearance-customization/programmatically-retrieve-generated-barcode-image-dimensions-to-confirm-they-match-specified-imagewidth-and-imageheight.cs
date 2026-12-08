// Title: Retrieve Generated Barcode Image Dimensions
// Description: Demonstrates generating a barcode with specified ImageWidth and ImageHeight and programmatically confirming the resulting bitmap dimensions match those settings.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating the use of BarcodeGenerator, its Parameters, and AutoSizeMode to control output size. Developers often need to verify that generated barcode images meet exact pixel dimensions for UI layout, printing, or integration with other systems.
// Prompt: Programmatically retrieve the generated barcode image dimensions to confirm they match the specified ImageWidth and ImageHeight.
// Tags: barcode, code128, image dimensions, generation, aspose.barcode, bitmap

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Provides an example that generates a Code128 barcode image with specific dimensions
/// and verifies the resulting bitmap size matches the requested width and height.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a barcode, sets image size, generates the image,
    /// and checks actual dimensions against the desired values.
    /// </summary>
    static void Main()
    {
        // Desired image dimensions in pixels
        float desiredWidth = 300f;
        float desiredHeight = 150f;

        // Initialize the barcode generator with Code128 symbology and data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Use interpolation mode to allow explicit sizing
            generator.Parameters.AutoSizeMode = AutoSizeMode.Interpolation;

            // Set the target image width and height
            generator.Parameters.ImageWidth.Pixels = desiredWidth;
            generator.Parameters.ImageHeight.Pixels = desiredHeight;

            // Generate the barcode image as a bitmap
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Retrieve actual bitmap dimensions
                int actualWidth = bitmap.Width;
                int actualHeight = bitmap.Height;

                // Determine whether the actual dimensions match the desired ones
                bool widthMatch = actualWidth == (int)desiredWidth;
                bool heightMatch = actualHeight == (int)desiredHeight;

                // Output the comparison results
                Console.WriteLine($"Desired Width: {desiredWidth}px, Actual Width: {actualWidth}px, Match: {widthMatch}");
                Console.WriteLine($"Desired Height: {desiredHeight}px, Actual Height: {actualHeight}px, Match: {heightMatch}");
            }
        }
    }
}