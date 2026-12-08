// Title: Load BarCodeReader state from XML, set image, and read barcodes
// Description: Demonstrates loading a previously saved BarCodeReader configuration from an XML state file, assigning the target image, and extracting barcode values.
// Category-Description: This example belongs to the Aspose.BarCode state management category, illustrating how to export and import BarCodeReader settings via XML. It uses BarCodeReader, BarcodeGenerator, and related classes to persist configuration, a common need when reusing reader settings across sessions or applications. Developers often need to save reader options, reload them, and process images without recreating settings programmatically.
// Prompt: Develop a utility that loads an XML state file, sets the corresponding image, and outputs detected barcode values.
// Tags: barcode symbology, state management, xml, read, generate, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates loading a BarCodeReader state from XML, assigning an image, and reading barcodes.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a temporary barcode image, saves reader settings to XML, reloads them, and outputs detected barcode values.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeStateDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define paths for the generated image and the exported XML state
        string imagePath = Path.Combine(tempDir, "barcode.png");
        string xmlPath = Path.Combine(tempDir, "readerState.xml");

        // Generate a sample Code128 barcode image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Create a BarCodeReader, adjust a setting, and export its configuration to XML
        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            reader.BarcodeSettings.StripFNC = true; // Example setting: ignore FNC characters
            reader.ExportToXml(xmlPath);
        }

        // Import the previously saved reader state, assign the same image, and read barcodes
        using (var importedReader = BarCodeReader.ImportFromXml(xmlPath))
        {
            importedReader.SetBarCodeImage(imagePath);
            var results = importedReader.ReadBarCodes();

            // Output each detected barcode's type and value
            foreach (var result in results)
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }
        }

        // Clean up temporary files and folder (optional)
        try
        {
            File.Delete(imagePath);
            File.Delete(xmlPath);
            Directory.Delete(tempDir);
        }
        catch
        {
            // Ignore any cleanup errors
        }
    }
}