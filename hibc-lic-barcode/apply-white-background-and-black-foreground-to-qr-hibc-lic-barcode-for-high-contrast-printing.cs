// Title: Generate QR HIBC LIC barcode with white background and black foreground
// Description: Demonstrates how to create a QR HIBC LIC barcode using Aspose.BarCode, applying a white background and black foreground for high‑contrast printing.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of ComplexBarcodeGenerator together with HIBCLICPrimaryDataCodetext to produce HIBC QR‑LIC symbols. Typical scenarios include labeling pharmaceutical or medical devices where HIBC standards are required. Developers often need to control visual properties such as background and bar colors, module size, and output format.
// Prompt: Apply a white background and black foreground to a QR HIBC LIC barcode for high‑contrast printing.
// Tags: qr, hibc, lic, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a QR HIBC LIC barcode with a white background
/// and black foreground, then saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "HIBCLIC_QR.png");

        // Prepare the primary data for the HIBC QR‑LIC barcode.
        HIBCLICPrimaryDataCodetext codetext = new HIBCLICPrimaryDataCodetext
        {
            // Set the barcode type to HIBC QR‑LIC.
            BarcodeType = EncodeTypes.HIBCQRLIC,
            // Populate the required data fields.
            Data = new PrimaryData
            {
                ProductOrCatalogNumber = "12345",
                LabelerIdentificationCode = "A999",
                UnitOfMeasureID = 1
            }
        };

        // Create a ComplexBarcodeGenerator using the prepared codetext.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(codetext))
        {
            // Apply visual styling: white background and black bars.
            generator.Parameters.BackColor = Color.White;
            generator.Parameters.Barcode.BarColor = Color.Black;

            // Optional: set the module (pixel) size for the QR code.
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Save the generated barcode image to the specified path.
            generator.Save(outputPath);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"HIBC QR LIC barcode saved to: {outputPath}");
    }
}