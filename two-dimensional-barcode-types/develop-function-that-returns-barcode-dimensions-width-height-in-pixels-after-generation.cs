// Title: Get Barcode Dimensions in Pixels
// Description: Demonstrates how to generate a barcode image and retrieve its width and height in pixels.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator and its GenerateBarCodeImage method. Developers often need to know the exact pixel dimensions of a generated barcode for layout, printing, or UI placement purposes. The example illustrates creating a barcode, rendering it to a bitmap, and extracting its size, which is a common requirement in imaging and document automation scenarios.
// Prompt: Develop a function that returns barcode dimensions (width, height) in pixels after generation.
// Tags: barcode, dimensions, generation, code128, aspose.barcode, c#, .net

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Provides functionality to generate a barcode and retrieve its pixel dimensions.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a barcode image for the specified text and symbology, then returns its width and height in pixels.
    /// </summary>
    /// <param name="codeText">The text to encode in the barcode.</param>
    /// <param name="encodeType">The barcode symbology to use.</param>
    /// <returns>A tuple containing the image width and height in pixels.</returns>
    static (int width, int height) GetBarcodeDimensions(string codeText, BaseEncodeType encodeType)
    {
        // Initialize the barcode generator with the desired symbology and text.
        using (var generator = new BarcodeGenerator(encodeType, codeText))
        {
            // Generate the barcode image as a bitmap.
            using (var bitmap = generator.GenerateBarCodeImage())
            {
                // Return the bitmap's dimensions.
                return (bitmap.Width, bitmap.Height);
            }
        }
    }

    /// <summary>
    /// Entry point of the program. Demonstrates retrieving barcode dimensions for a sample barcode.
    /// </summary>
    static void Main()
    {
        // Generate dimensions for a Code128 barcode containing the text "ASPOSE".
        var dimensions = GetBarcodeDimensions("ASPOSE", EncodeTypes.Code128);
        Console.WriteLine($"Barcode Width: {dimensions.width} px, Height: {dimensions.height} px");
    }
}