// Title: Configure Image Size for HIBC DataMatrix LIC Barcode
// Description: Demonstrates how to set a custom image width and height before generating a HIBC DataMatrix LIC barcode using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of ComplexBarcodeGenerator together with HIBCLICPrimaryDataCodetext to create HIBC DataMatrix LIC barcodes. Typical scenarios include labeling pharmaceutical or medical devices where HIBC standards are required. Developers often need to control image dimensions, canvas sizing, and output formats, making this pattern a common reference for barcode rendering tasks.
// Prompt: Configure barcode image size to 300 × 150 pixels before rendering a DataMatrix HIBC LIC barcode.
// Tags: datamatrix, hibc, image-size, png, aspose.barcode, complexbarcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates a HIBC DataMatrix LIC barcode with a custom image size of 300 × 150 pixels.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, sets image dimensions, and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the temporary output file path for the generated PNG image.
        string outputPath = Path.Combine(Path.GetTempPath(), "HIBCLICDataMatrix.png");

        // Prepare the primary data codetext required for a HIBC DataMatrix LIC barcode.
        HIBCLICPrimaryDataCodetext complexCodetext = new HIBCLICPrimaryDataCodetext
        {
            BarcodeType = EncodeTypes.HIBCDataMatrixLIC,
            Data = new PrimaryData
            {
                ProductOrCatalogNumber = "12345",
                LabelerIdentificationCode = "A999",
                UnitOfMeasureID = 1
            }
        };

        // Initialize the complex barcode generator with the prepared codetext.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(complexCodetext))
        {
            // Set the desired image width and height in pixels.
            generator.Parameters.ImageWidth.Pixels = 300f;
            generator.Parameters.ImageHeight.Pixels = 150f;

            // Use a fixed canvas size to prevent automatic resizing.
            generator.Parameters.AutoSizeMode = AutoSizeMode.Nearest;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}