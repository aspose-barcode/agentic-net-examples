// Title: Generate rectangular DataMatrix barcode and save as PNG
// Description: Demonstrates creating a DataMatrix barcode with a rectangular shape (12x26 modules) and saving it as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as version and X‑dimension for DataMatrix symbology. Developers commonly use these APIs to produce custom‑sized barcodes for labeling, packaging, or inventory systems, and to export them in various image formats.
// Prompt: Generate a DataMatrix barcode with rectangular shape and save as PNG.
// Tags: datamatrix, barcode, generation, png, aspnet, aspose.barcode, rectangular, version, xdimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a rectangular DataMatrix barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its version and X‑dimension, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrixRectangular.png");

        // Initialize the barcode generator with DataMatrix symbology and sample data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "SampleData"))
        {
            // Set the DataMatrix version to a rectangular 12x26 module layout (ECC200)
            generator.Parameters.Barcode.DataMatrix.Version = DataMatrixVersion.ECC200_12x26;

            // Define the size of each module (pixel size)
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}