// Title: Generate Code16K Barcode with Custom Aspect Ratio and Quiet Zone
// Description: Demonstrates creating a Code16K barcode, setting a high aspect ratio and a left quiet zone coefficient, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Code16K. It shows typical customizations such as AspectRatio and QuietZone coefficients, which developers often adjust to meet specific layout or scanning requirements. The snippet is useful for anyone needing to produce high‑density barcodes with precise visual control.
// Prompt: Create a Code16K barcode, apply AspectRatio 20 and QuietZoneLeftCoef 12, save resulting PNG image.
// Tags: code16k, barcode, aspectratio, quietzone, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Code16K barcode with custom visual settings
/// and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and handles any errors.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "Code16K.png");

        try
        {
            // Initialize the barcode generator for Code16K symbology with sample data.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code16K, "Aspose.Barcode"))
            {
                // Apply a high aspect ratio to stretch the barcode vertically.
                generator.Parameters.Barcode.Code16K.AspectRatio = 20;

                // Increase the left quiet zone; the right side remains at its default value.
                generator.Parameters.Barcode.Code16K.QuietZoneLeftCoef = 12;

                // Save the generated barcode image as PNG.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the file was saved.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}