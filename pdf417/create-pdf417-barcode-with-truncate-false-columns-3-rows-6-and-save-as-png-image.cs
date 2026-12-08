// Title: Generate PDF417 Barcode with Custom Layout and Save as PNG
// Description: This example creates a PDF417 barcode, disables truncation, sets columns to 3 and rows to 6, and saves the result as a PNG image.
// Category-Description: Aspose.BarCode barcode generation examples – demonstrates configuring PDF417 parameters such as columns, rows, and truncate using the BarcodeGenerator class. Common use cases include creating compact barcodes for documents, tickets, or inventory labels where specific layout control is required. Developers often need to adjust these settings before rendering the barcode to an image format.
// Prompt: Create a PDF417 barcode with Truncate false, columns 3, rows 6, and save as PNG image.
// Tags: pdf417, barcode, generation, png, aspose.barcode, image, layout

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a PDF417 barcode with specific layout settings and saving it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Pdf417.png");

        // Initialize the barcode generator for PDF417 symbology with sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample PDF417"))
        {
            // Optional: set the module (X) dimension in pixels for finer control over barcode size.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Configure the PDF417 layout: 3 columns and 6 rows.
            generator.Parameters.Barcode.Pdf417.Columns = 3;
            generator.Parameters.Barcode.Pdf417.Rows = 6;

            // Ensure that truncate (compact mode) is disabled to retain full data representation.
            generator.Parameters.Barcode.Pdf417.Truncate = false;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"PDF417 barcode saved to: {outputPath}");
    }
}