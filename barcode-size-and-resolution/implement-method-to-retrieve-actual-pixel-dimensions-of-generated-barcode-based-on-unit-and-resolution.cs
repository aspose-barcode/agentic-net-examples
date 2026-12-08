// Title: Retrieve barcode pixel dimensions based on X-dimension and resolution
// Description: Demonstrates how to generate a barcode image with a specific X-dimension and DPI, then obtain its actual pixel width and height.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating the use of BarcodeGenerator, its Parameters (XDimension and Resolution), and Aspose.Drawing.Bitmap to determine rendered image size. Developers often need to calculate pixel dimensions for layout, printing, or UI placement when working with various barcode symbologies and output resolutions.
// Prompt: Implement method to retrieve actual pixel dimensions of generated barcode based on unit and resolution.
// Tags: barcode, dimensions, pixel size, x-dimension, resolution, aspose.barcode, generation, bitmap

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Provides methods to generate a barcode and retrieve its pixel dimensions.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a barcode image using the specified parameters and returns its width and height in pixels.
    /// </summary>
    /// <param name="codeText">The text to encode in the barcode.</param>
    /// <param name="encodeType">The barcode symbology to use.</param>
    /// <param name="xDimMillimeters">The X-dimension (module width) in millimeters.</param>
    /// <param name="resolutionDpi">The image resolution in dots per inch.</param>
    /// <returns>A tuple containing the image width and height in pixels.</returns>
    static (int width, int height) GetBarcodePixelSize(string codeText, BaseEncodeType encodeType, float xDimMillimeters, float resolutionDpi)
    {
        // Create a BarcodeGenerator with the desired symbology and text.
        using (var generator = new BarcodeGenerator(encodeType, codeText))
        {
            // Set the X-dimension (module size) in millimeters.
            generator.Parameters.Barcode.XDimension.Millimeters = xDimMillimeters;

            // Set the image resolution (DPI) to control pixel density.
            generator.Parameters.Resolution = resolutionDpi;

            // Generate the barcode image as a bitmap.
            using (Aspose.Drawing.Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Return the bitmap's pixel dimensions.
                return (bitmap.Width, bitmap.Height);
            }
        }
    }

    /// <summary>
    /// Entry point of the example. Generates a DataMatrix barcode with specified X-dimension and DPI, then prints its pixel size.
    /// </summary>
    static void Main()
    {
        // Define barcode content and symbology.
        string text = "ASPOSE";
        BaseEncodeType encode = EncodeTypes.DataMatrix;

        // Define X-dimension (module width) in millimeters and resolution in DPI.
        float xDim = 1f; // millimeters
        float res = 300f; // dpi

        // Retrieve the generated barcode's pixel dimensions.
        var size = GetBarcodePixelSize(text, encode, xDim, res);

        // Output the results.
        Console.WriteLine($"Generated barcode size: {size.width}x{size.height} pixels (XDimension={xDim}mm, Resolution={res}dpi)");
    }
}