// Title: ImportFromXml Exception Test Without Image
// Description: Demonstrates how ImportFromXml throws an exception when the barcode image is not set before reading. Useful for validating error handling in barcode recognition workflows.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, illustrating the use of BarCodeReader.ImportFromXml, ExportToXml, and barcode generation. Developers often need to serialize and deserialize reader state for caching or distributed processing, and must ensure the image is provided before invoking ReadBarCodes to avoid runtime errors.
// Prompt: Create a unit test that ensures ImportFromXml throws an exception when called without prior SetBarCodeImage invocation.
// Tags: barcode, qr, importfromxml, exception, unit-test, aspose.barcode, recognition, serialization

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates importing a BarCodeReader state from XML without setting the barcode image,
/// and verifies that an exception is thrown when attempting to read.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that runs the demonstration and validates the expected exception behavior.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for test artifacts
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the generated barcode image and the exported XML
        string barcodePath = Path.Combine(tempFolder, "barcode.png");
        string xmlPath = Path.Combine(tempFolder, "reader.xml");

        // Generate a simple QR barcode and save it as PNG
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Test"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Create a BarCodeReader, configure optional settings, and export its state to XML
        using (BarCodeReader reader = new BarCodeReader(barcodePath, DecodeType.QR))
        {
            // Example optional setting: strip FNC characters from the result
            reader.BarcodeSettings.StripFNC = true;

            // Export the recognition state (image data itself is not stored in the XML)
            reader.ExportToXml(xmlPath);
        }

        // Import the BarCodeReader state from XML without setting the image
        using (BarCodeReader importedReader = BarCodeReader.ImportFromXml(xmlPath))
        {
            // Intentionally omit SetBarCodeImage to trigger an exception on reading
            try
            {
                // Attempt to read barcodes; this should throw an exception
                BarCodeResult[] results = importedReader.ReadBarCodes();
                Console.WriteLine("FAIL: No exception was thrown when reading without setting the image.");
            }
            catch (Exception ex)
            {
                // Expected path: exception indicates missing image
                Console.WriteLine($"PASS: Caught expected exception -> {ex.GetType().Name}: {ex.Message}");
            }
        }

        // Clean up temporary files and directory
        try
        {
            if (File.Exists(barcodePath)) File.Delete(barcodePath);
            if (File.Exists(xmlPath)) File.Delete(xmlPath);
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored – cleanup failures should not affect test outcome
        }
    }
}