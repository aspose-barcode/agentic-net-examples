// Title: Rotate Code 128 HIBC LIC barcode and save as JPEG
// Description: Demonstrates generating a HIBC‑LIC Code 128 barcode, rotating it 90° and exporting it as a JPEG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on ComplexBarcodeGenerator for HIBC symbologies. It shows how to configure secondary data, set rotation, adjust dimensions, and save the result in a raster format. Developers working with healthcare barcodes or custom barcode layouts often need these steps to produce compliant images.
// Prompt: Rotate the generated Code 128 HIBC LIC barcode by 90 degrees and save it as a JPEG image.
// Tags: code128, hibc, rotation, jpeg, complexbarcode, generator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Demonstrates rotating a HIBC‑LIC Code 128 barcode and saving it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, applies rotation, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Prepare the output directory where the image will be saved
        string outputDir = Path.Combine(Environment.CurrentDirectory, "output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Create HIBC LIC secondary data codetext for Code128
        var hibcCodetext = new HIBCLICSecondaryAndAdditionalDataCodetext
        {
            BarcodeType = EncodeTypes.HIBCCode128LIC,
            LinkCharacter = '+',
            Data = new SecondaryAndAdditionalData
            {
                LotNumber = "LOT123"
            }
        };

        // Define the full path for the rotated JPEG image
        string outputPath = Path.Combine(outputDir, "HIBCLIC_Code128_Rotated.jpg");

        // Generate the barcode, set rotation to 90 degrees, adjust X‑dimension, and save as JPEG
        using (var generator = new ComplexBarcodeGenerator(hibcCodetext))
        {
            generator.Parameters.RotationAngle = 90f;
            generator.Parameters.Barcode.XDimension.Pixels = 5;
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}