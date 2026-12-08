// Title: Generate PDF417 barcode with specific rows and XDimension
// Description: This example creates a PDF417 barcode with six rows, sets the X‑dimension to 3 pixels, and saves the result as a PNG image. It demonstrates basic barcode generation using Aspose.BarCode.
// Category-Description: Aspose.BarCode barcode generation examples – shows how to configure PDF417 parameters such as row count and X‑dimension, then export to common image formats. Developers working with 2‑D barcodes can use the BarcodeGenerator and its Parameters to customize symbology settings for printing, labeling, or data‑matrix applications.
// Prompt: Generate a PDF417 barcode with 6 rows, set XDimension to 3 pixels, and output PNG image.
// Tags: pdf417, barcode, generation, png, xdimension, rows, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a PDF417 barcode with custom row count and X‑dimension,
/// then saving it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its parameters,
    /// saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Pdf417Rows6.png");

        // Initialize the barcode generator for PDF417 symbology with sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "SampleData"))
        {
            // Set the X‑dimension (module width) to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Configure the PDF417 barcode to use 6 rows.
            generator.Parameters.Barcode.Pdf417.Rows = 6;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}