// Title: Detect Barcodes in an Image and Export Recognition State to XML
// Description: This example loads an image (or generates a sample QR code), detects all supported barcodes using Aspose.BarCode, and writes the reader's state to an XML file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition operations. It showcases the BarCodeReader class for detecting multiple symbologies, the ExportToXml method for persisting recognition state, and typical workflow steps such as input handling, temporary image generation, and cleanup. Developers working with barcode scanning, batch processing, or integration with XML‑based reporting will find this pattern useful.
// Prompt: Create a console app that accepts an image path, detects barcodes, and writes state to an XML file.
// Tags: barcode detection, xml output, aspose.barcode, console app, qr code, recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates barcode detection from an image and exporting the recognition state to XML.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional image path, detects barcodes, and writes state to an XML file.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument may be an existing image file path.</param>
    static void Main(string[] args)
    {
        string imagePath;
        bool generatedTempImage = false;

        // Determine source image: use provided path if valid, otherwise generate a temporary QR code image.
        if (args.Length > 0 && File.Exists(args[0]))
        {
            imagePath = args[0];
        }
        else
        {
            // Create a temporary QR barcode image as a fallback sample.
            string tempImage = Path.Combine(Path.GetTempPath(), "sample_qr.png");
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "SampleText"))
            {
                generator.Save(tempImage, BarCodeImageFormat.Png);
            }
            imagePath = tempImage;
            generatedTempImage = true;
        }

        // Verify that the image file exists before proceeding.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Define the output XML file path in the same directory as the image.
        string xmlPath = Path.Combine(Path.GetDirectoryName(imagePath) ?? Environment.CurrentDirectory, "readerState.xml");

        // Use all supported barcode types for detection.
        BaseDecodeType decodeType = DecodeType.AllSupportedTypes;

        // Initialize the barcode reader with the image and decode type.
        using (BarCodeReader reader = new BarCodeReader(imagePath, decodeType))
        {
            // Perform barcode detection.
            BarCodeResult[] results = reader.ReadBarCodes();

            Console.WriteLine($"Barcodes detected: {results.Length}");
            foreach (BarCodeResult result in results)
            {
                Console.WriteLine($"Type: {result.CodeTypeName}, Text: {result.CodeText}");
            }

            // Export the reader's internal state to an XML file.
            reader.ExportToXml(xmlPath);
            Console.WriteLine($"Recognition state exported to: {xmlPath}");
        }

        // If a temporary image was generated, attempt to delete it.
        if (generatedTempImage)
        {
            try
            {
                File.Delete(imagePath);
            }
            catch
            {
                // Suppress any errors during cleanup to avoid interrupting the flow.
            }
        }
    }
}