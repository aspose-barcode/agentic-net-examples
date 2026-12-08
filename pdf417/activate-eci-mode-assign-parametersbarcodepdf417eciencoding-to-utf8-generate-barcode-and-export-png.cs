// Title: Generate PDF417 Barcode with UTF-8 ECI and Save as PNG
// Description: Demonstrates how to enable ECI mode for a PDF417 barcode, set the encoding to UTF‑8, generate the barcode image, and save it as a PNG file using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on PDF417 symbology and Extended Channel Interpretation (ECI) settings. It showcases the use of BarcodeGenerator, EncodeTypes, Pdf417EncodeMode, and ECIEncodings to produce barcodes with specific character encodings, a common requirement when encoding international text. Developers often need to configure ECI for PDF417 to ensure correct data representation across different systems.
// Prompt: Activate ECI mode, assign Parameters.Barcode.Pdf417.ECIEncoding to UTF8, generate barcode, and export PNG.
// Tags: pdf417, eci, utf8, png, barcode generation, aspose.barcode, aspose.drawing

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a PDF417 barcode with UTF‑8 ECI encoding and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Text to encode in the barcode.
        string codeText = "Sample PDF417 with ECI UTF8";

        // Destination file path for the generated PNG image.
        string outputPath = "pdf417_eci.png";

        // Initialize the barcode generator with PDF417 symbology and the specified text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Pdf417, codeText))
        {
            // Enable Extended Channel Interpretation (ECI) mode for PDF417.
            generator.Parameters.Barcode.Pdf417.EncodeMode = Pdf417EncodeMode.ECI;

            // Set the ECI encoding to UTF‑8 to correctly represent Unicode characters.
            generator.Parameters.Barcode.Pdf417.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}