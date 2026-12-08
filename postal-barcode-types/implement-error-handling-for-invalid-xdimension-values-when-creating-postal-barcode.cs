// Title: Generate Postal Barcodes with XDimension Validation
// Description: Demonstrates creating a Postnet postal barcode, showing how to validate the XDimension parameter and handle errors for invalid values.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on postal symbologies such as Postnet. It illustrates using the BarcodeGenerator class with EncodeTypes.Postnet, setting barcode parameters like XDimension, and saving the image. Developers often need to generate valid postal barcodes for mailing applications and must validate input dimensions to avoid runtime exceptions.
// Prompt: Implement error handling for invalid XDimension values when creating a postal barcode.
// Tags: barcode, postal, postnet, xdimension, validation, error-handling, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating Postnet postal barcodes with XDimension validation and error handling.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a valid barcode and attempts an invalid one to show error handling.
    /// </summary>
    static void Main()
    {
        // Prepare output directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Example: generate a barcode with a valid XDimension
        try
        {
            CreatePostalBarcode("1159628792", 3f, Path.Combine(outputDir, "Postnet_Valid.png"));
            Console.WriteLine("Valid barcode generated successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generating valid barcode: {ex.Message}");
        }

        // Example: attempt to generate a barcode with an invalid XDimension
        try
        {
            CreatePostalBarcode("1159628792", -1f, Path.Combine(outputDir, "Postnet_Invalid.png"));
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Invalid XDimension detected: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }

    /// <summary>
    /// Creates a Postnet postal barcode with the specified XDimension and saves it to a file.
    /// </summary>
    /// <param name="codeText">The numeric code to encode.</param>
    /// <param name="xDimension">The XDimension (module width) in points; must be greater than zero.</param>
    /// <param name="outputPath">The file path where the barcode image will be saved.</param>
    static void CreatePostalBarcode(string codeText, float xDimension, string outputPath)
    {
        // Validate XDimension before proceeding
        if (xDimension <= 0f)
            throw new ArgumentOutOfRangeException(nameof(xDimension), "XDimension must be greater than zero.");

        // Initialize the barcode generator for Postnet symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.Postnet, codeText))
        {
            // Apply the validated XDimension
            generator.Parameters.Barcode.XDimension.Point = xDimension;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }
    }
}