// Title: Handling missing barcode image when importing BarCodeReader from XML
// Description: Demonstrates how to catch the exception thrown by BarCodeReader.ImportFromXml when the barcode image has not been set, then correctly set the image and read again.
// Category-Description: This example belongs to the Aspose.BarCode import/export operations category. It shows how to use BarCodeReader.ExportToXml and BarCodeReader.ImportFromXml, manage DecodeType settings, and handle missing image errors—common tasks when persisting and restoring barcode reader configurations in automated workflows.
// Prompt: Write code to handle ImportFromXml errors when the required barcode image has not been provided via SetBarCodeImage.
// Tags: barcode symbology, importfromxml, error handling, code128, aspose.barcode, barcode generation, barcode recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a barcode, exporting reader state to XML, importing it without an image,
/// handling the resulting error, and then correctly setting the image to read the barcode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for generated files
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the barcode image and the exported XML
        string barcodePath = Path.Combine(tempFolder, "barcode.png");
        string xmlPath = Path.Combine(tempFolder, "reader.xml");

        // Generate a simple Code128 barcode image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Read the generated barcode and export the reader's state (without the image) to XML
        using (var reader = new BarCodeReader(barcodePath))
        {
            // Restrict decoding to Code128 type (optional)
            reader.SetBarCodeReadType(DecodeType.Code128);

            // Perform the initial read
            var results = reader.ReadBarCodes();
            Console.WriteLine($"Initial read count: {results.Length}");
            foreach (var result in results)
            {
                Console.WriteLine($"[Initial] {result.CodeTypeName}: {result.CodeText}");
            }

            // Export the reader configuration to an XML file (image is not included)
            reader.ExportToXml(xmlPath);
        }

        // Import the reader configuration from XML without setting the barcode image first
        using (var importedReader = BarCodeReader.ImportFromXml(xmlPath))
        {
            // Attempt to read; this should throw because the image is missing
            try
            {
                var missingImageResults = importedReader.ReadBarCodes();
                Console.WriteLine($"Read count without image: {missingImageResults.Length}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Expected error when image not set: {ex.Message}");
            }

            // Provide the barcode image and reconfigure the decode type (not stored in XML)
            importedReader.SetBarCodeImage(barcodePath);
            importedReader.SetBarCodeReadType(DecodeType.Code128);

            // Read again now that the image is set
            var finalResults = importedReader.ReadBarCodes();
            Console.WriteLine($"Read count after setting image: {finalResults.Length}");
            foreach (var result in finalResults)
            {
                Console.WriteLine($"[After Set] {result.CodeTypeName}: {result.CodeText}");
            }
        }

        // Clean up temporary files and folder
        try
        {
            if (File.Exists(barcodePath)) File.Delete(barcodePath);
            if (File.Exists(xmlPath)) File.Delete(xmlPath);
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored – cleanup failures should not affect program outcome
        }
    }
}