// Title: Validate barcode symbology from imported XML state
// Description: Demonstrates how to generate a QR barcode, export the reader state to XML, import it back, and verify that the detected symbology matches the expected type.
// Category-Description: This example belongs to the Aspose.BarCode state management and validation category, showcasing the use of BarcodeGenerator, BarCodeReader, and XML state import/export. Developers often need to persist reader configurations, share them across services, and ensure that imported states contain the correct barcode symbology before processing results. Typical use cases include batch processing pipelines, automated quality checks, and integration testing where barcode type validation is required.
// Prompt: Write code to validate that an imported XML state contains the expected barcode symbology before processing results.
// Tags: barcode symbology, validation, xml, aspose.barcode, generation, recognition, qr, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a QR barcode, exports the reader state to XML,
/// re-imports the state, and validates that the detected symbology matches the expected value.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, state export/import, and symbology validation.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary working folder for generated files
        string workFolder = Path.Combine(Path.GetTempPath(), "BarcodeValidate_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workFolder);

        // Define file paths for the barcode image and the exported XML state
        string barcodePath = Path.Combine(workFolder, "sample.png");
        string xmlPath = Path.Combine(workFolder, "readerState.xml");
        string expectedSymbology = "QR";

        // Generate a sample QR barcode and save it as a PNG image
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Test123"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to generate barcode image.");
            return;
        }

        // Create a reader configured for QR codes and export its state to XML
        BaseDecodeType decodeType = DecodeType.QR;
        using (BarCodeReader reader = new BarCodeReader(barcodePath, decodeType))
        {
            reader.ExportToXml(xmlPath);
        }

        // Verify that the XML state file was successfully created
        if (!File.Exists(xmlPath))
        {
            Console.WriteLine("Failed to export reader state to XML.");
            return;
        }

        // Import the reader state from XML, set the barcode image, and read barcodes
        using (BarCodeReader importedReader = BarCodeReader.ImportFromXml(xmlPath))
        {
            importedReader.SetBarCodeImage(barcodePath);
            BarCodeResult[] results = importedReader.ReadBarCodes();

            // Ensure that at least one barcode was detected
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcodes were read.");
                return;
            }

            // Check each detected barcode against the expected symbology
            bool allMatch = true;
            foreach (BarCodeResult result in results)
            {
                Console.WriteLine($"Detected: {result.CodeTypeName} - {result.CodeText}");
                if (!string.Equals(result.CodeTypeName, expectedSymbology, StringComparison.OrdinalIgnoreCase))
                {
                    allMatch = false;
                }
            }

            // Output validation result
            if (allMatch)
            {
                Console.WriteLine("Validation succeeded: all detected barcodes match the expected symbology.");
            }
            else
            {
                Console.WriteLine("Validation failed: one or more barcodes do not match the expected symbology.");
            }
        }

        // Cleanup temporary files (optional)
        try
        {
            File.Delete(barcodePath);
            File.Delete(xmlPath);
            Directory.Delete(workFolder);
        }
        catch
        {
            // Ignored - cleanup not critical for demonstration
        }
    }
}