// Title: Configure QualitySettings for Reed‑Solomon error correction when reading DataMatrix barcodes
// Description: Demonstrates generating a DataMatrix barcode with ECC200 (Reed‑Solomon) error correction and reading it using high‑quality settings to ensure proper error correction.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating DataMatrix symbols, BarCodeReader for decoding, and QualitySettings for controlling decoding precision. Developers working with 2D barcodes often need to configure error‑correction handling and high‑quality decoding to improve reliability in real‑world scanning scenarios.
// Prompt: Configure QualitySettings for Reed‑Solomon error correction when reading DataMatrix barcodes that support it.
// Tags: datamatrix, reed-solomon, error-correction, qualitysettings, barcode-generation, barcode-recognition, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a DataMatrix barcode with ECC200 error correction
/// and reads it using high‑quality settings to demonstrate Reed‑Solomon handling.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates, reads, and cleans up a temporary DataMatrix barcode image.
    /// </summary>
    static void Main()
    {
        // Prepare temporary file path for the generated DataMatrix barcode
        string tempPath = Path.GetTempPath();
        string barcodeFile = Path.Combine(tempPath, "datamatrix_sample.png");

        // Generate a DataMatrix barcode with ECC200 (Reed‑Solomon) error correction
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample123"))
        {
            // Use a standard ECC200 version (square 32x32)
            generator.Parameters.Barcode.DataMatrix.Version = DataMatrixVersion.ECC200_32x32;
            generator.Parameters.Barcode.DataMatrix.EccType = DataMatrixEccType.Ecc200;

            // Save the barcode image to a PNG file
            generator.Save(barcodeFile, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created
        if (!File.Exists(barcodeFile))
        {
            Console.WriteLine("Failed to create the barcode image.");
            return;
        }

        // Prepare the decode type for DataMatrix
        BaseDecodeType decodeType = DecodeType.DataMatrix;

        // Read the barcode with high-quality settings to ensure Reed‑Solomon correction is used
        using (BarCodeReader reader = new BarCodeReader(barcodeFile, decodeType))
        {
            // Apply a high-quality preset (includes Reed‑Solomon handling for 2D barcodes)
            reader.QualitySettings = QualitySettings.HighQuality;

            // Ensure incorrect barcodes are not allowed (default, but set explicitly for clarity)
            reader.QualitySettings.AllowIncorrectBarcodes = false;

            // Perform the reading
            BarCodeResult[] results = reader.ReadBarCodes();

            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
            }
            else
            {
                foreach (BarCodeResult result in results)
                {
                    Console.WriteLine($"CodeText: {result.CodeText}");
                    Console.WriteLine($"ReadingQuality: {result.ReadingQuality}");
                    Console.WriteLine($"Confidence: {result.Confidence}");
                }
            }
        }

        // Clean up the temporary barcode image
        try
        {
            File.Delete(barcodeFile);
        }
        catch
        {
            // Ignore any cleanup errors
        }
    }
}