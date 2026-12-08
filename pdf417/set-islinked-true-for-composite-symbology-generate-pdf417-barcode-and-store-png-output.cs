// Title: Generate Linked PDF417 Barcode and Save as PNG
// Description: Demonstrates how to enable the IsLinked property for a PDF417 composite symbology and save the resulting barcode image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on composite symbology configuration. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to create barcodes, a common task for developers needing to produce linked PDF417 symbols for document tracking or secure encoding scenarios. The snippet serves as a reference for generating barcodes with specific properties and exporting them to image formats.
// Prompt: Set IsLinked true for composite symbology, generate PDF417 barcode, and store PNG output.
// Tags: pdf417, linked, composite symbology, barcode generation, png, aspose.barcode, c#, example

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a PDF417 barcode with the IsLinked property enabled
/// and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Generates the barcode, saves it to disk, and writes the output path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Build the full path for the output PNG file in the current working directory.
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "Pdf417IsLinked.png");

        // Create a BarcodeGenerator for PDF417 symbology with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "SampleData"))
        {
            // Enable the IsLinked property to produce a linked composite barcode.
            generator.Parameters.Barcode.Pdf417.IsLinked = true;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputFile}");
    }
}