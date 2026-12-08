// Title: Generate PDF417 Barcode with Custom Columns and Rows and Save as PNG
// Description: This example creates a PDF417 barcode with a specific layout of 3 columns and 5 rows, then saves the generated image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for PDF417 symbology, covering configuration of matrix dimensions (columns and rows) and exporting to common image formats. Useful for developers needing to produce stacked PDF417 barcodes for documents, tickets, or packaging, leveraging the BarcodeGenerator class and its Parameters property.
// Prompt: Generate a PDF417 barcode with 3 columns and 5 rows, then export the image to PNG format.
// Tags: pdf417, barcode, generation, columns, rows, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a PDF417 barcode with custom matrix dimensions
/// and saves it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "Pdf417_3x5.png");

        // Create a BarcodeGenerator for PDF417 symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample123"))
        {
            // Set the number of columns in the PDF417 matrix.
            generator.Parameters.Barcode.Pdf417.Columns = 3;

            // Set the number of rows in the PDF417 matrix.
            generator.Parameters.Barcode.Pdf417.Rows = 5;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}