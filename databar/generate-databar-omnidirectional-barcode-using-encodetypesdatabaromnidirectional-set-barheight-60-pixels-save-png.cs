// Title: Generate DataBar Omnidirectional barcode and save as PNG
// Description: Demonstrates creating a DataBar Omnidirectional barcode using Aspose.BarCode, setting the bar height to 60 pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DatabarOmniDirectional. Developers commonly use these APIs to embed high‑density linear barcodes in retail, logistics, and inventory systems, customizing dimensions and exporting to common image formats.
// Prompt: Generate DataBar Omnidirectional barcode using EncodeTypes.DatabarOmniDirectional, set BarHeight 60 pixels, save PNG.
// Tags: databar, omnidirectional, barcode, generation, png, aspose.barcode, encode types, barheight

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a DataBar Omnidirectional barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode, configures its dimensions, and writes the image to disk.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Build the full path for the output PNG file in the current working directory.
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "DatabarOmniDirectional.png");

        try
        {
            // Initialize the barcode generator with the DataBar Omnidirectional symbology and sample data.
            using (var generator = new BarcodeGenerator(EncodeTypes.DatabarOmniDirectional, "(01)12345678901231"))
            {
                // Set the X‑dimension (module width) to 2 pixels.
                generator.Parameters.Barcode.XDimension.Pixels = 2f;

                // Set the bar height to 60 pixels as required.
                generator.Parameters.Barcode.BarHeight.Pixels = 60f;

                // Save the generated barcode image as a PNG file.
                generator.Save(outputFile, BarCodeImageFormat.Png);
            }

            // Inform the user that the barcode was saved successfully.
            Console.WriteLine($"Barcode saved to: {outputFile}");
        }
        catch (Exception ex)
        {
            // Output any errors that occurred during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}