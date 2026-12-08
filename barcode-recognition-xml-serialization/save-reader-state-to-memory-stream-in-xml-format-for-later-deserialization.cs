// Title: Export and Import BarCodeReader Settings via XML MemoryStream
// Description: Demonstrates exporting a BarCodeReader's configuration to an XML-formatted memory stream, then importing it to decode a QR barcode image.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, showcasing how to persist and restore BarCodeReader settings using ExportToXml and ImportFromXml. It highlights key API classes such as BarcodeGenerator, BarCodeReader, and related settings objects. Developers often need to save reader configurations for later reuse, especially in scenarios involving dynamic image sources or distributed processing pipelines.
// Prompt: Save the reader state to a memory stream in XML format for later deserialization.
// Tags: qr, export, import, xml, memorystream, barcodegenerator, barcodereader, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates exporting a BarCodeReader's configuration to an XML memory stream,
/// then importing it to read a QR code image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR barcode, exports reader settings to XML,
    /// imports them back, and reads the barcode from the generated image.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a temporary folder for the generated barcode image.
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Path for the generated barcode image file.
        string barcodeImagePath = Path.Combine(tempFolder, "sample.png");

        // --------------------------------------------------------------------
        // Generate a simple QR barcode and save it as a PNG file.
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample"))
        {
            generator.Save(barcodeImagePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Export BarCodeReader settings to an XML-formatted MemoryStream.
        // --------------------------------------------------------------------
        using (var ms = new MemoryStream())
        {
            using (var reader = new BarCodeReader())
            {
                // Configure reader settings that we want to persist.
                reader.BarcodeSettings.StripFNC = true;
                reader.QualitySettings.XDimension = XDimensionMode.Small;

                // Serialize the current reader state into the memory stream.
                reader.ExportToXml(ms);
            }

            // Reset the stream position to the beginning for subsequent reading.
            ms.Position = 0;

            // ----------------------------------------------------------------
            // Import the previously saved reader state from the XML stream.
            // ----------------------------------------------------------------
            using (var importedReader = BarCodeReader.ImportFromXml(ms))
            {
                // The image path and decode type are not stored in the XML,
                // so they must be set explicitly after import.
                importedReader.SetBarCodeImage(barcodeImagePath);
                importedReader.SetBarCodeReadType(DecodeType.QR);

                // Perform barcode detection and decoding.
                var results = importedReader.ReadBarCodes();
                Console.WriteLine($"Barcodes read: {results.Length}");
                foreach (var result in results)
                {
                    Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                }
            }
        }

        // --------------------------------------------------------------------
        // Clean up temporary files and directories.
        // --------------------------------------------------------------------
        try
        {
            if (File.Exists(barcodeImagePath))
                File.Delete(barcodeImagePath);
            if (Directory.Exists(tempFolder))
                Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program exit.
        }
    }
}