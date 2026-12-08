// Title: Generate Code128 barcode and save as TIFF in CMYK color space
// Description: Demonstrates creating a Code128 barcode using Aspose.BarCode and saving it as a TIFF file with CMYK color model on Windows.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.Code128 to produce barcodes. Typical use cases include creating printable barcodes for packaging, labels, or marketing materials where CMYK color output is required. Developers often need to specify image formats such as TIFFInCmyk for high‑quality print workflows.
// Prompt: On Windows, generate a Code128 barcode and save it as a TIFFInCMYK file on disk.
// Tags: code128, barcode generation, tiff, cmyk, aspose.barcode, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode and saving it as a TIFF image in CMYK color space.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, generates the barcode, saves it, and writes the result path to console.
    /// </summary>
    static void Main(string[] args)
    {
        // Determine output folder path relative to current directory
        string outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        // Ensure the output directory exists
        Directory.CreateDirectory(outputDirectory);

        // Full file path for the generated TIFF image
        string outputPath = Path.Combine(outputDirectory, "Code128_TiffInCMYK.tiff");

        // Initialize barcode generator with Code128 symbology and data string
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Save the barcode image in TIFF format using CMYK color model
            generator.Save(outputPath, BarCodeImageFormat.TiffInCmyk);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Code128 barcode saved as TIFFInCMYK at: {outputPath}");
    }
}