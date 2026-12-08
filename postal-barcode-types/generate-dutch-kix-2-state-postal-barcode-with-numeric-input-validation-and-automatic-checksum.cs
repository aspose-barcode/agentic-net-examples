// Title: Generate Dutch KIX 2‑state postal barcode with numeric validation and checksum
// Description: Demonstrates creating a Dutch KIX barcode from a numeric string, validating input, and saving the image as PNG.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the BarcodeGenerator class with EncodeTypes.DutchKIX. Typical use cases include generating postal barcodes for Dutch mail services, where numeric data and automatic checksum are required. Developers often need to validate input, adjust module size, and export the barcode to common image formats.
// Prompt: Generate a Dutch KIX 2‑state postal barcode with numeric input validation and automatic checksum.
// Tags: barcode, dutch kix, postal, numeric validation, checksum, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a Dutch KIX 2‑state postal barcode with numeric validation and automatic checksum.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Sample numeric input
        string codeText = "123456";

        // Output file path in temporary directory
        string outputPath = Path.Combine(Path.GetTempPath(), "DutchKIX.png");

        try
        {
            // Generate the barcode and save it to the specified path
            GenerateDutchKixBarcode(codeText, outputPath);
            Console.WriteLine($"Dutch KIX barcode generated at: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors that occur during generation
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    /// <summary>
    /// Generates a Dutch KIX barcode from the provided numeric string and saves it as a PNG file.
    /// </summary>
    /// <param name="codeText">Numeric string to encode; must contain only digits.</param>
    /// <param name="outputPath">Full file path where the PNG image will be saved.</param>
    static void GenerateDutchKixBarcode(string codeText, string outputPath)
    {
        // Validate that the input is not null or empty
        if (string.IsNullOrEmpty(codeText))
            throw new ArgumentException("Code text cannot be null or empty.");

        // Ensure the input contains only digits (Dutch KIX supports numeric data)
        foreach (char c in codeText)
        {
            if (!char.IsDigit(c))
                throw new ArgumentException("Dutch KIX barcode supports only numeric input for this example.");
        }

        // Create a barcode generator for Dutch KIX with the validated text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DutchKIX, codeText))
        {
            // Optional: adjust the module (X) dimension for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }
    }
}