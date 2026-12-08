// Title: Demonstrate toggling UseMinimalXDimension for barcode reading
// Description: Shows how to enable UseMinimalXDimension when reading a barcode and then deactivate it to revert to normal element size handling.
// Category-Description: This example belongs to the Aspose.BarCode reading configuration category. It illustrates the use of BarCodeReader, QualitySettings, and XDimensionMode to control barcode element size detection. Developers often need to adjust X‑dimension handling for low‑resolution images or specific scanning requirements, and then restore default behavior for subsequent operations. This snippet serves as a reference for configuring and resetting X‑dimension modes in barcode recognition workflows.
// Prompt: Deactivate UseMinimalXDimension after processing to restore default element size handling.
// Tags: barcode, xdimension, usedimensions, code128, reading, aspose.barcode, generation, recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates enabling and then disabling UseMinimalXDimension when reading a barcode using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates a Code128 barcode, reads it with minimal X‑dimension mode, then resets to normal mode.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "UseMinimalXDimDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the full path for the generated barcode image
        string barcodePath = Path.Combine(tempFolder, "barcode.png");

        // Generate a simple Code128 barcode and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "AsposeDemo"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Read the barcode with UseMinimalXDimension enabled
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            // Configure quality settings to use minimal X dimension
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            reader.QualitySettings.MinimalXDimension = 1f;

            // Perform the read operation
            BarCodeResult[] results = reader.ReadBarCodes();
            Console.WriteLine($"Read with UseMinimalXDimension: {results.Length} barcode(s) found.");
            foreach (var result in results)
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }

            // Deactivate UseMinimalXDimension by resetting to Normal mode
            reader.QualitySettings.XDimension = XDimensionMode.Normal;

            // Optionally read again with default handling
            BarCodeResult[] defaultResults = reader.ReadBarCodes();
            Console.WriteLine($"Read after deactivating UseMinimalXDimension (Normal mode): {defaultResults.Length} barcode(s) found.");
            foreach (var result in defaultResults)
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }
        }

        // Clean up temporary files and folder
        try
        {
            if (File.Exists(barcodePath))
                File.Delete(barcodePath);
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignore any cleanup errors
        }
    }
}