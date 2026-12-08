// Title: Generate MaxiCode Mode5 Barcode and Save as PNG
// Description: Demonstrates how to create a MaxiCode barcode in Mode 5 using Aspose.BarCode, configure its dimensions, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on MaxiCode symbology configuration. It shows the use of BarcodeGenerator, EncodeTypes, MaxiCodeMode, and BarCodeImageFormat classes to produce a barcode image. Developers often need to generate MaxiCode barcodes for shipping and logistics, adjusting parameters such as X‑dimension and mode before exporting to common image formats.
// Prompt: Set MaxiCodeParameters.Mode to Mode5 and generate the barcode image, saving it as PNG.
// Tags: maxicode, barcode, generation, png, aspose.barcode, maxicodemode5

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a MaxiCode barcode in Mode 5 and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MaxiCodeMode5.png");

        try
        {
            // Initialize the barcode generator for MaxiCode symbology with sample text.
            using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, "Sample MaxiCode Mode5"))
            {
                // Set the X-dimension (module size) to 15 pixels for better readability.
                generator.Parameters.Barcode.XDimension.Pixels = 15;

                // Configure the MaxiCode mode to Mode5, which is suitable for specific data layouts.
                generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode5;

                // Save the generated barcode image as a PNG file at the specified location.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user that the barcode was successfully saved.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occurred during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}