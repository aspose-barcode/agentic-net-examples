// Title: Generate Data Matrix barcode with custom aspect ratio and ECC200, saved as BMP
// Description: This example creates a Data Matrix barcode using Aspose.BarCode, sets the aspect ratio to 0.5 and ECC200 error correction, and saves the image as a BMP file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for Data Matrix symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to configure barcode parameters such as X‑Dimension, AspectRatio, and ECC type. Typical scenarios include creating high‑density Data Matrix codes for product labeling, inventory tracking, and mobile scanning applications. Developers often need to adjust visual and error‑correction settings to meet industry standards, and this example provides a concise reference.
// Prompt: Generate a Data Matrix barcode with Parameters.Barcode.DataMatrix.AspectRatio set to 0.5, ECC200, and save as BMP.
// Tags: data matrix, barcode generation, aspect ratio, ecc200, bmp, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a Data Matrix barcode with a custom aspect ratio,
/// ECC200 error correction, and save it as a BMP image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the output folder, configures the barcode,
    /// saves the image, and writes the result path to the console.
    /// </summary>
    static void Main()
    {
        // Define and create the output directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full file path for the BMP image.
        string outputPath = Path.Combine(outputDir, "DataMatrix.bmp");

        // Initialize the barcode generator for Data Matrix with sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "SampleData"))
        {
            // Set the X‑Dimension (size of a single module) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Adjust the aspect ratio to make the barcode wider or taller.
            generator.Parameters.Barcode.DataMatrix.AspectRatio = 0.5f;

            // Choose ECC200 error correction level for robust scanning.
            generator.Parameters.Barcode.DataMatrix.EccType = DataMatrixEccType.Ecc200;

            // Save the generated barcode as a BMP file.
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Data Matrix barcode saved to: {outputPath}");
    }
}