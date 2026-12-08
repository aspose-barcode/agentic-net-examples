// Title: Calculate optimal XDimension for barcode to match desired image width
// Description: Demonstrates how to compute the XDimension value that yields a barcode image of a specific pixel width, then generates and saves the barcode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to control barcode size by adjusting the XDimension property. It uses BarcodeGenerator, EncodeTypes, and AutoSizeMode to create barcodes with precise dimensions, a common requirement when integrating barcodes into fixed‑size layouts or printing templates. Developers often need to calculate optimal XDimension to meet layout constraints while preserving barcode readability.
// Prompt: Develop a method to calculate optimal XDimension based on desired image width and barcode symbology specifications.
// Tags: barcode symbology, calculation, xdimension, image width, aspose.barcode, generation, png

using System;
using System.IO;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that calculates the optimal XDimension for a barcode to achieve a target image width
/// and generates the barcode using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Calculates optimal XDimension, generates barcode, and saves it to a temporary file.
    /// </summary>
    static void Main()
    {
        // Sample inputs
        int desiredWidthPixels = 300;               // Desired barcode image width in pixels
        string symbologyName = "Code128";           // Barcode symbology to use
        string codeText = "1234567890";             // Text to encode in the barcode

        try
        {
            // Calculate the XDimension that will produce the requested image width
            float optimalXDim = CalculateOptimalXDimension(desiredWidthPixels, symbologyName, codeText);
            Console.WriteLine($"Calculated optimal XDimension (points): {optimalXDim}");

            // Generate the final barcode using the calculated XDimension and save it as PNG
            string outputPath = Path.Combine(Path.GetTempPath(), "barcode_optimal.png");
            GenerateBarcode(symbologyName, codeText, optimalXDim, outputPath);
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during calculation or generation
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    /// <summary>
    /// Calculates an XDimension value that will make the generated barcode image approximately match the target width.
    /// </summary>
    /// <param name="targetWidthPixels">Desired barcode image width in pixels.</param>
    /// <param name="symbologyName">Name of the barcode symbology (e.g., "Code128").</param>
    /// <param name="codeText">Text to encode in the barcode.</param>
    /// <returns>Calculated XDimension in points.</returns>
    static float CalculateOptimalXDimension(int targetWidthPixels, string symbologyName, string codeText)
    {
        // Resolve symbology name to BaseEncodeType via reflection
        FieldInfo field = typeof(EncodeTypes).GetField(symbologyName);
        if (field == null)
            throw new ArgumentException($"Unknown symbology: {symbologyName}");

        BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);

        // Create a generator with a known initial XDimension (1 point)
        using (var generator = new BarcodeGenerator(encodeType, codeText))
        {
            generator.Parameters.AutoSizeMode = AutoSizeMode.None;
            generator.Parameters.Barcode.XDimension.Point = 1f; // initial XDimension

            // Generate a temporary image to measure its width
            using (Bitmap tempBitmap = generator.GenerateBarCodeImage())
            {
                int currentWidth = tempBitmap.Width;
                if (currentWidth == 0)
                    throw new InvalidOperationException("Generated barcode width is zero.");

                // Determine scaling factor needed to reach the target width
                float scaleFactor = (float)targetWidthPixels / currentWidth;

                // Apply scaling factor to the initial XDimension
                float newXDim = generator.Parameters.Barcode.XDimension.Point * scaleFactor;
                return newXDim;
            }
        }
    }

    /// <summary>
    /// Generates a barcode image with the specified XDimension and saves it to the given path.
    /// </summary>
    /// <param name="symbologyName">Name of the barcode symbology.</param>
    /// <param name="codeText">Text to encode.</param>
    /// <param name="xDimensionPoints">XDimension value in points.</param>
    /// <param name="outputPath">File path where the barcode image will be saved.</param>
    static void GenerateBarcode(string symbologyName, string codeText, float xDimensionPoints, string outputPath)
    {
        // Resolve symbology name to BaseEncodeType via reflection
        FieldInfo field = typeof(EncodeTypes).GetField(symbologyName);
        if (field == null)
            throw new ArgumentException($"Unknown symbology: {symbologyName}");

        BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);

        // Create generator with the calculated XDimension and save the image
        using (var generator = new BarcodeGenerator(encodeType, codeText))
        {
            generator.Parameters.AutoSizeMode = AutoSizeMode.None;
            generator.Parameters.Barcode.XDimension.Point = xDimensionPoints;
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }
    }
}