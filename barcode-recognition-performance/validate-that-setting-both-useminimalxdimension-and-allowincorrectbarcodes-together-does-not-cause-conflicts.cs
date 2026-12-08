// Title: Validate UseMinimalXDimension with AllowIncorrectBarcodes
// Description: Demonstrates generating a Code128 barcode and reading it with both UseMinimalXDimension and AllowIncorrectBarcodes enabled to ensure the settings do not conflict.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the BarcodeGenerator for creating barcodes and BarCodeReader for decoding them, focusing on quality settings such as XDimensionMode and error tolerance. Developers working with barcode imaging often need to fine‑tune these settings to balance readability and size, especially when handling imperfect scans.
// Prompt: Validate that setting both UseMinimalXDimension and AllowIncorrectBarcodes together does not cause conflicts.
// Tags: barcode symbology, generation, recognition, code128, useminimalxdimension, allowincorrectbarcodes, csharp, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that creates a Code128 barcode, then reads it using specific quality settings
/// to verify that <c>UseMinimalXDimension</c> and <c>AllowIncorrectBarcodes</c> can be used together
/// without causing runtime conflicts.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a temporary barcode image, reads it with
    /// customized quality settings, and cleans up all temporary resources.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store the generated barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "code128.png");

        try
        {
            // ------------------------------------------------------------
            // Generate a simple Code128 barcode and save it as PNG
            // ------------------------------------------------------------
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Test123"))
            {
                generator.Save(barcodePath, BarCodeImageFormat.Png);
            }

            // ------------------------------------------------------------
            // Read the barcode with both UseMinimalXDimension and AllowIncorrectBarcodes enabled
            // ------------------------------------------------------------
            using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
            {
                // Configure quality settings: use minimal X dimension and allow imperfect barcodes
                reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
                reader.QualitySettings.MinimalXDimension = 1f; // minimal width of a single bar (in points)
                reader.QualitySettings.AllowIncorrectBarcodes = true; // tolerate minor errors during decoding

                // Perform the read operation
                var results = reader.ReadBarCodes();
                Console.WriteLine($"Barcodes read: {results.Length}");

                // Output each decoded result
                foreach (var result in results)
                {
                    Console.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                }
            }

            Console.WriteLine("Validation completed without conflicts.");
        }
        catch (Exception ex)
        {
            // Report any unexpected errors during generation or reading
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
        finally
        {
            // ------------------------------------------------------------
            // Clean up temporary files and directories
            // ------------------------------------------------------------
            try
            {
                if (File.Exists(barcodePath))
                    File.Delete(barcodePath);
                if (Directory.Exists(tempFolder))
                    Directory.Delete(tempFolder, true);
            }
            catch
            {
                // Suppress any exceptions that occur during cleanup to avoid masking earlier errors
            }
        }
    }
}