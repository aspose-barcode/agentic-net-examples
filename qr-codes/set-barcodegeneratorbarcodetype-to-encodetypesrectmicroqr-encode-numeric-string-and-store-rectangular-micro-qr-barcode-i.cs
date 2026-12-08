// Title: Generate Rectangular Micro QR Barcode and Save as PNG
// Description: Demonstrates how to create a rectangular Micro QR code from a numeric string using Aspose.BarCode and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical scenarios include generating QR codes for product labeling, inventory tracking, and mobile app interactions. Developers often need to customize dimensions and output formats, which this sample illustrates.
// Prompt: Set BarcodeGenerator.BarcodeType to EncodeTypes.RectMicroQR, encode numeric string, and store the rectangular Micro QR barcode image.
// Tags: barcode, microqr, rectangular, generation, png, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a rectangular Micro QR barcode from a numeric string
/// and saves the result as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Create the output directory if it does not already exist
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build the full file path for the generated barcode image
        string outputPath = Path.Combine(outputDir, "RectMicroQR.png");

        // Numeric data to be encoded in the Micro QR code
        string numericData = "123456789012345";

        // Initialize the barcode generator with the desired symbology and data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.RectMicroQR, numericData))
        {
            // Explicitly set the barcode type (redundant but clarifies intent)
            generator.BarcodeType = EncodeTypes.RectMicroQR;

            // Optional: adjust the module (pixel) size for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"Rectangular Micro QR barcode saved to: {outputPath}");
    }
}