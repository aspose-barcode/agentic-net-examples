// Title: Generate high‑DPI DataMatrix HIBC LIC barcode for medical reports
// Description: Demonstrates configuring Aspose.BarCode to produce a 300 DPI DataMatrix HIBC LIC image, suitable for clear rendering in medical documentation.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as HIBC LIC. It showcases the use of ComplexBarcodeGenerator, HIBCLICPrimaryDataCodetext, and related parameter settings to control resolution and module size. Developers creating healthcare or logistics applications often need high‑resolution barcodes for print‑ready PDFs or detailed reports, and this snippet illustrates the typical workflow.
// Prompt: Configure the barcode generator to use high DPI (300) for sharper DataMatrix HIBC LIC images in medical reports.
// Tags: datamatrix, hibc, highdpi, png, generation, complexbarcode, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates a high‑resolution DataMatrix HIBC LIC barcode
/// and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare the output directory where the barcode image will be saved.
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // ---------------------------------------------------------------
        // Create and configure the primary data for the HIBC LIC barcode.
        // ---------------------------------------------------------------
        HIBCLICPrimaryDataCodetext complexCodetext = new HIBCLICPrimaryDataCodetext();

        // Set the barcode symbology to DataMatrix HIBC LIC.
        complexCodetext.BarcodeType = EncodeTypes.HIBCDataMatrixLIC;

        // Populate the required fields of the primary data segment.
        complexCodetext.Data = new PrimaryData
        {
            ProductOrCatalogNumber = "12345",
            LabelerIdentificationCode = "A999",
            UnitOfMeasureID = 1
        };

        // ---------------------------------------------------------------
        // Generate the barcode with a high resolution (300 DPI).
        // ---------------------------------------------------------------
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(complexCodetext))
        {
            // Optional: adjust the module size (X‑dimension) in millimetres.
            generator.Parameters.Barcode.XDimension.Millimeters = 1;

            // Set the overall image resolution to 300 DPI for sharper output.
            generator.Parameters.Resolution = 300f;

            // Define the full path for the output PNG file.
            string outputPath = Path.Combine(outputDir, "HIBCLICDataMatrix.png");

            // Save the generated barcode image to disk.
            generator.Save(outputPath, BarCodeImageFormat.Png);

            // Inform the user where the file was saved.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
    }
}