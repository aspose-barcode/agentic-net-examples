// Title: Read XML State from MemoryStream and Continue Barcode Processing
// Description: Demonstrates how to export a BarCodeReader's state to an XML MemoryStream, then import it and continue reading the same image without reloading the file.
// Category-Description: This example belongs to the Aspose.BarCode reading and state management category. It showcases the use of BarCodeReader, BarcodeGenerator, and the ExportToXml/ImportFromXml APIs to persist and restore reader settings. Typical scenarios include long‑running batch jobs, distributed processing, or checkpointing where barcode reader configuration must be saved and later resumed without reloading the original image. Developers working with QR, DataMatrix, or other symbologies often need to serialize reader state for performance or reliability reasons.
// Prompt: Show how to read an XML state from a MemoryStream and continue processing without reloading the image file.
// Tags: barcode, qr, xml, memorystream, import, export, reading, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a QR barcode, exports the reader state to XML,
/// imports the state, and continues processing the same image without reloading it.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the barcode generation, state export/import,
    /// and barcode reading workflow.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary folder for any intermediate files (not used directly here but kept for consistency)
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        if (!Directory.Exists(tempFolder))
        {
            Directory.CreateDirectory(tempFolder);
        }

        // Generate a QR barcode and keep the image in a memory stream
        using (MemoryStream imageStream = new MemoryStream())
        {
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Sample123"))
            {
                // Save the generated barcode image as PNG into the memory stream
                generator.Save(imageStream, BarCodeImageFormat.Png);
                // Reset stream position so it can be read from the beginning
                imageStream.Position = 0;
            }

            // Create a BarCodeReader, configure its settings, and export its state to XML (memory stream)
            using (BarCodeReader reader = new BarCodeReader(imageStream, DecodeType.QR))
            {
                // Example of customizing reader settings
                reader.BarcodeSettings.StripFNC = true;
                reader.QualitySettings.XDimension = XDimensionMode.Small;

                using (MemoryStream stateStream = new MemoryStream())
                {
                    // Export the current reader configuration and state to XML
                    reader.ExportToXml(stateStream);
                    // Reset the XML stream position for reading
                    stateStream.Position = 0;

                    // Import the reader state from the XML stream without reloading the image file
                    using (BarCodeReader importedReader = BarCodeReader.ImportFromXml(stateStream))
                    {
                        // Reuse the same image stream (reset position) for reading
                        imageStream.Position = 0;
                        importedReader.SetBarCodeImage(imageStream);

                        // Perform barcode reading using the imported reader
                        BarCodeResult[] results = importedReader.ReadBarCodes();
                        Console.WriteLine($"Barcodes read: {results.Length}");
                        foreach (BarCodeResult result in results)
                        {
                            Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                        }
                    }
                }
            }
        }
    }
}