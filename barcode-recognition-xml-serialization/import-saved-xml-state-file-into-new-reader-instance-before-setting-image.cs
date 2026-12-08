// Title: Import BarCodeReader state from XML and decode a barcode image
// Description: Demonstrates exporting a BarCodeReader configuration to an XML file, importing it into a new reader instance, and decoding a barcode image.
// Category-Description: This example belongs to the Aspose.BarCode state management category, showcasing how to persist and restore BarCodeReader settings using XML. It highlights key API classes such as BarcodeGenerator, BarCodeReader, BarcodeSettings, and QualitySettings. Typical use cases include saving reader configurations for later reuse, sharing settings across applications, and reducing setup overhead in batch processing scenarios.
// Prompt: Import a saved XML state file into a new reader instance before setting the image.
// Tags: barcode, symbology, import, export, xml, state, reader, generation, aspose.barcode, code128, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a barcode, saves reader settings to XML,
/// imports those settings into a new reader, and decodes the barcode image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the generation, export, import,
    /// and recognition steps while handling temporary files.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary working directory for generated files
        string workDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define paths for the barcode image and the XML state file
        string barcodePath = Path.Combine(workDir, "sample.png");
        string xmlPath = Path.Combine(workDir, "readerState.xml");

        // Step 1: Generate a Code128 barcode image and save it as PNG
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Step 2: Create a BarCodeReader, configure its settings, and export the configuration to XML
        using (BarCodeReader writer = new BarCodeReader())
        {
            writer.SetBarCodeReadType(DecodeType.Code128);
            writer.BarcodeSettings.StripFNC = true;
            writer.QualitySettings.XDimension = XDimensionMode.Small;
            writer.ExportToXml(xmlPath);
        }

        // Step 3: Import the saved XML state into a new reader, set the image, and perform recognition
        using (BarCodeReader reader = BarCodeReader.ImportFromXml(xmlPath))
        {
            // Verify that the barcode image exists before attempting to read it
            if (!File.Exists(barcodePath))
            {
                Console.WriteLine("Barcode image not found: " + barcodePath);
                return;
            }

            // Image path and decode type are not stored in the XML, so set them explicitly
            reader.SetBarCodeImage(barcodePath);
            reader.SetBarCodeReadType(DecodeType.Code128);

            // Output the imported settings to confirm successful import
            Console.WriteLine($"Imported StripFNC: {reader.BarcodeSettings.StripFNC}");
            Console.WriteLine($"Imported XDimension mode: {reader.QualitySettings.XDimension}");

            // Perform barcode recognition
            BarCodeResult[] results = reader.ReadBarCodes();
            Console.WriteLine($"Barcodes read: {results.Length}");
            foreach (BarCodeResult result in results)
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }
        }

        // Cleanup temporary files and directory
        try
        {
            if (Directory.Exists(workDir))
                Directory.Delete(workDir, true);
        }
        catch
        {
            // Ignore any errors that occur during cleanup
        }
    }
}