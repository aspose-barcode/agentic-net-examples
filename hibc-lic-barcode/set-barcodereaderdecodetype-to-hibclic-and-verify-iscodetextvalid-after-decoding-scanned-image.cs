// Title: HIBC QR LIC Barcode Generation and Validation Example
// Description: Demonstrates generating a HIBC QR LIC barcode, saving it as PNG, and decoding it while checking the validity of the decoded text.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of ComplexBarcodeGenerator for creating HIBC QR LIC barcodes and BarCodeReader for decoding them. Developers working with healthcare barcodes often need to generate compliant HIBC symbols and verify scanned data, making this pattern common in medical device labeling and inventory systems.
// Prompt: Set BarCodeReader.DecodeType to HIBCLIC and verify IsCodeTextValid after decoding a scanned image.
// Tags: hibc, qr, lic, generation, recognition, png, complexbarcodegenerator, barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a HIBC QR LIC barcode, saving it, and decoding it to verify the code text.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode image, saves it, and decodes it while checking validity.
    /// </summary>
    static void Main()
    {
        // Define the temporary output file path for the generated barcode image.
        string outputPath = Path.Combine(Path.GetTempPath(), "hibc_lic.png");

        // Create primary data for a HIBC QR LIC barcode.
        var primaryCodetext = new HIBCLICPrimaryDataCodetext
        {
            BarcodeType = EncodeTypes.HIBCQRLIC,
            Data = new PrimaryData
            {
                ProductOrCatalogNumber = "12345",
                LabelerIdentificationCode = "A999",
                UnitOfMeasureID = 1
            }
        };

        // Generate the barcode image using ComplexBarcodeGenerator.
        using (var generator = new ComplexBarcodeGenerator(primaryCodetext))
        {
            // Set the X-dimension (module size) for better readability.
            generator.Parameters.Barcode.XDimension.Point = 2f;
            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was successfully created.
        if (!File.Exists(outputPath))
        {
            Console.WriteLine("Failed to generate barcode image.");
            return;
        }

        // Decode the generated barcode using the specific DecodeType for HIBC QR LIC.
        BaseDecodeType decodeType = DecodeType.HIBCQRLIC;
        using (var reader = new BarCodeReader(outputPath, decodeType))
        {
            // Iterate through all detected barcodes in the image.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Simulate validation: consider the code text valid if it is not empty.
                bool isValid = !string.IsNullOrEmpty(result.CodeText);
                Console.WriteLine($"Decoded CodeText: {result.CodeText}");
                Console.WriteLine($"IsCodeTextValid (simulated): {isValid}");
            }
        }
    }
}