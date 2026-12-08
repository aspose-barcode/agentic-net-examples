// Title: Generate Swiss Post Domestic Mail barcode and save as PNG
// Description: Demonstrates creating a Swiss Post Domestic Mail barcode (with dot-separated identifier), setting a custom bar height, and exporting the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.SwissPostParcel to produce postal barcodes. Typical use cases include automating mail sorting, printing postage labels, and integrating barcode creation into .NET applications. Developers often need to configure dimensions, format output, and handle file I/O, which this snippet showcases.
// Prompt: Produce a Swiss Post Domestic Mail barcode using identifier with dots, set BarHeight.Pixels 50, and export PNG.
// Tags: barcode, swisspost, domesticmail, generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Swiss Post Domestic Mail barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the output directory, generates the barcode, and writes the image file.
    /// </summary>
    static void Main()
    {
        // Determine the output directory path relative to the current working directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");

        // Ensure the output directory exists; create it if it does not
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Define the full file path for the generated PNG image
        string filePath = Path.Combine(outputDir, "SwissPostDomesticMail.png");

        // Barcode text follows the Swiss Post Domestic Mail format with dot separators
        string codeText = "98.34.123456.12345678";

        try
        {
            // Initialize the barcode generator with the Swiss Post Parcel symbology and the provided text
            using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, codeText))
            {
                // Set the X-dimension (module width) in pixels
                generator.Parameters.Barcode.XDimension.Pixels = 2;

                // Set the bar height to 50 pixels as required
                generator.Parameters.Barcode.BarHeight.Pixels = 50;

                // Save the generated barcode as a PNG image to the specified file path
                generator.Save(filePath, BarCodeImageFormat.Png);
            }

            // Inform the user that the barcode image was successfully saved
            Console.WriteLine($"Barcode saved to: {filePath}");
        }
        catch (BarCodeException ex)
        {
            // Output any errors that occurred during barcode generation
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}