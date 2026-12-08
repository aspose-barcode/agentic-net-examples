// Title: Generate DataMatrix Barcode and Save as PNG
// Description: Demonstrates creating a DataMatrix barcode with Aspose.BarCode, encoding sample text, and saving the result as a PNG image file.
// Category-Description: This example belongs to the barcode generation category of Aspose.BarCode. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce 2‑D barcodes. Typical scenarios include generating DataMatrix codes for product labeling, inventory tracking, or mobile scanning applications. Developers often need to set the barcode type, provide the data string, and export the image to disk or a stream.
// Prompt: Set BarcodeGenerator.BarcodeType to EncodeTypes.DataMatrix, input sample text, and write the barcode image to disk.
// Tags: datamatrix, barcode, generation, png, aspnet, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DataMatrix barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates output folder, generates the barcode, saves it, and writes the result path to console.
    /// </summary>
    static void Main()
    {
        // Determine output directory path relative to current working directory
        string outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        // Ensure the directory exists
        Directory.CreateDirectory(outputDirectory);
        // Build full file path for the PNG image
        string outputPath = Path.Combine(outputDirectory, "datamatrix.png");

        // Initialize BarcodeGenerator with DataMatrix type and sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample Text"))
        {
            // Explicitly set the barcode type (redundant but shown for clarity)
            generator.BarcodeType = EncodeTypes.DataMatrix;
            // Save the generated barcode image to the specified path in PNG format
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}