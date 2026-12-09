// Title: Generate Auto DotCode barcode and save as PNG
// Description: Demonstrates creating an Auto DotCode barcode with a custom payload, configuring its matrix size and aspect ratio, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator with EncodeTypes.DotCode. It illustrates setting DotCode-specific parameters such as rows, columns, and aspect ratio—common tasks when developers need high‑density 2‑D barcodes for inventory or tracking. The example uses the BarcodeGenerator, BarcodeParameters, and BarCodeImageFormat classes, typical for creating and exporting barcodes in .NET applications.
// Prompt: Generate an Auto DotCode barcode with payload 'Seq001', rows 41, columns 80, aspect ratio 1.5, and save PNG.
// Tags: dotcode, barcode generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates an Auto DotCode barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode, configures its properties, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCode_Auto_Seq001.png");

        // Create a BarcodeGenerator for the DotCode symbology with the desired payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "Seq001"))
        {
            // Configure DotCode-specific parameters: matrix size and visual aspect ratio.
            generator.Parameters.Barcode.DotCode.Rows = 41;
            generator.Parameters.Barcode.DotCode.Columns = 80;
            generator.Parameters.Barcode.DotCode.AspectRatio = 1.5f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}