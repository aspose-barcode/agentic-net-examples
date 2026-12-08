// Title: Generate Swiss Post Parcel barcode and save as PNG
// Description: Demonstrates how to create a Swiss Post Parcel barcode using Aspose.BarCode, set dimensions, and write the image to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.SwissPostParcel. It shows typical steps such as configuring X‑dimension, bar height, and saving the result in PNG format. Developers working with postal barcode symbologies can use this pattern to integrate barcode creation into shipping or logistics applications.
// Prompt: Set BarcodeGenerator.BarcodeType to EncodeTypes.SwissPostParcel, provide parcel identifier, and store the generated barcode image.
// Tags: barcode generation, swisspostparcel, png, aspose.barcode, encode types, barcodeimageformat

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an entry point that generates a Swiss Post Parcel barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Generates the barcode, configures its appearance, and writes the image to the Output folder.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        // Ensure the output directory exists.
        Directory.CreateDirectory(outputDir);
        // Build the full file path for the resulting PNG image.
        string outputPath = Path.Combine(outputDir, "SwissPostParcel.png");

        // Create a BarcodeGenerator for the Swiss Post Parcel symbology with the required parcel identifier.
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "98.34.123456.12345678"))
        {
            // Explicitly set the barcode type (redundant but kept for clarity).
            generator.BarcodeType = EncodeTypes.SwissPostParcel;
            // Configure the X-dimension (module width) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            // Set the bar height in pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 40f;
            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}