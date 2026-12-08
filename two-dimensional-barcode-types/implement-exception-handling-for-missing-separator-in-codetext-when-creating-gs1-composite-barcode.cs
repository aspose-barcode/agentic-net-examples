// Title: GS1 Composite Barcode Generation with Exception Handling for Missing Separator
// Description: Demonstrates creating a GS1 Composite barcode and handling the case where the required ‘|’ separator is missing in the CodeText.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use BarcodeGenerator with EncodeTypes.GS1CompositeBar, configure linear and 2D components, and enable ThrowExceptionWhenCodeTextIncorrect to catch format errors. Developers working with GS1 barcodes often need to validate CodeText strings and handle exceptions for incorrect formatting.
// Prompt: Implement exception handling for missing ‘|’ separator in CodeText when creating a GS1 Composite barcode.
// Tags: barcode symbology, generation, gs1, composite, exception handling, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates GS1 Composite barcode generation and exception handling for missing separator.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a valid and an invalid GS1 Composite barcode to show exception handling.
    /// </summary>
    static void Main()
    {
        // Define output folder in the temporary directory and ensure it exists
        string outputFolder = Path.Combine(Path.GetTempPath(), "Gs1CompositeDemo");
        Directory.CreateDirectory(outputFolder);

        // Prepare a correctly formatted CodeText (contains '|') and an incorrectly formatted one (missing '|')
        string validCodeText = "(01)01234567890128|HelloWorld";
        string invalidCodeText = "(01)01234567890128HelloWorld";

        // Generate barcodes for both cases; the invalid case will trigger an exception
        GenerateGs1Composite(validCodeText, Path.Combine(outputFolder, "valid.png"));
        GenerateGs1Composite(invalidCodeText, Path.Combine(outputFolder, "invalid.png"));
    }

    /// <summary>
    /// Generates a GS1 Composite barcode using the specified CodeText and saves it to the given path.
    /// If the CodeText is incorrectly formatted (e.g., missing ‘|’), an exception is thrown and caught.
    /// </summary>
    /// <param name="codeText">The barcode data string, must contain a ‘|’ separator between linear and 2D parts.</param>
    /// <param name="outputPath">File path where the generated PNG image will be saved.</param>
    static void GenerateGs1Composite(string codeText, string outputPath)
    {
        try
        {
            // Initialize the generator with GS1 Composite symbology and the provided CodeText
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
            {
                // Configure the linear component to use GS1 Code128
                generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

                // Configure the 2D component to use CC-C (Composite Component)
                generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_C;

                // Set PDF417 specific property (columns) for the 2D component
                generator.Parameters.Barcode.Pdf417.Columns = 30;

                // Allow non‑GS1 encoding if needed (kept false for strict GS1 compliance)
                generator.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

                // Enable throwing an exception when the CodeText format is incorrect (e.g., missing '|')
                generator.Parameters.Barcode.ThrowExceptionWhenCodeTextIncorrect = true;

                // Save the generated barcode image as PNG
                generator.Save(outputPath, BarCodeImageFormat.Png);
                Console.WriteLine($"Barcode saved: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Log the error without terminating the application
            Console.WriteLine($"Error generating barcode for CodeText \"{codeText}\": {ex.Message}");
        }
    }
}