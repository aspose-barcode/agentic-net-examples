// Title: Read BMP Code128 barcode, filter by type, and save results
// Description: Demonstrates reading a BMP image containing a Code128 barcode, restricting recognition to Code128 symbology, and writing the filtered results to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition and generation category. It showcases the use of BarcodeGenerator to create a barcode image, BarCodeReader to decode barcodes, and DecodeType to limit the symbology types processed. Developers working with barcode scanning, image preprocessing, or data extraction often need to generate test barcodes, restrict recognition to specific symbologies, and persist decoded values for further processing.
// Prompt: Read a BMP Code128 barcode, restrict recognition to requested types, and save filtered results to a file.
// Tags: barcode, code128, read, filter, bmp, txt, aspose.barcode, generation, recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Sample program that generates a Code128 barcode image (if missing),
/// reads the image while restricting recognition to Code128 symbology,
/// and writes the filtered decoding results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define temporary working directory and file paths
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeSample");
        Directory.CreateDirectory(tempDir);
        string imagePath = Path.Combine(tempDir, "code128.bmp");
        string resultPath = Path.Combine(tempDir, "result.txt");

        // ------------------------------------------------------------
        // Generate a Code128 barcode image if it does not already exist
        // ------------------------------------------------------------
        if (!File.Exists(imagePath))
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
            {
                generator.Save(imagePath, BarCodeImageFormat.Bmp);
            }
        }

        // Verify that the image file exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // ------------------------------------------------------------
        // Read the barcode image, restricting recognition to Code128 only
        // ------------------------------------------------------------
        using (var reader = new BarCodeReader(imagePath))
        {
            // Limit the decoder to Code128 symbology
            reader.SetBarCodeReadType(DecodeType.Code128);

            // Perform the decoding operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Additional safety: filter results to Code128 explicitly
            var filtered = new System.Collections.Generic.List<string>();
            foreach (var result in results)
            {
                if (string.Equals(result.CodeTypeName, "Code128", StringComparison.OrdinalIgnoreCase))
                {
                    filtered.Add($"{result.CodeTypeName}:{result.CodeText}");
                }
            }

            // ------------------------------------------------------------
            // Save the filtered decoding results to a text file
            // ------------------------------------------------------------
            try
            {
                File.WriteAllLines(resultPath, filtered);
                Console.WriteLine($"Filtered results saved to: {resultPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write results: {ex.Message}");
            }
        }
    }
}