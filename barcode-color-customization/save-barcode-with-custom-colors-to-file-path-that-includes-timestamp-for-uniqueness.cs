// Title: Save Barcode with Custom Colors and Timestamped Filename
// Description: Demonstrates generating a Code128 barcode, applying custom background and bar colors, and saving it as a PNG file with a unique timestamped filename.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to create customized barcodes. Typical use cases include branding, inventory labeling, and creating visually distinct barcodes for marketing materials. Developers often need to adjust colors, formats, and file naming conventions to meet business requirements.
// Prompt: Save a barcode with custom colors to a file path that includes a timestamp for uniqueness.
// Tags: barcode, code128, custom-colors, timestamp-filename, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates a Code128 barcode with custom colors and saves it to a uniquely named PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, applies color settings, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        try
        {
            // Define the data to encode and the barcode symbology.
            string codeText = "1234567890";
            BaseEncodeType encodeType = EncodeTypes.Code128;

            // Build a unique file name using the current timestamp.
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmssfff");
            string fileName = $"barcode_{timestamp}.png";
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), fileName);

            // Initialize the barcode generator with the chosen symbology and data.
            using (BarcodeGenerator generator = new BarcodeGenerator(encodeType, codeText))
            {
                // Apply custom visual settings: light gray background and blue bars.
                generator.Parameters.BackColor = Color.LightGray;
                generator.Parameters.Barcode.BarColor = Color.Blue;

                // Persist the barcode image as a PNG file at the specified location.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the file was saved.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation or saving.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}