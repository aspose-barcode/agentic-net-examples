// Title: Barcode Checkpoint/Restart Demo with State Export and Import
// Description: Demonstrates exporting a BarCodeReader's state to XML, closing it, reopening, and continuing barcode detection on an image.
// Category-Description: This example belongs to the Aspose.BarCode operations category covering barcode generation, recognition, and state management. It showcases key API classes such as BarcodeGenerator, BarCodeReader, and related settings. Typical use cases include long-running scanning processes where checkpointing is required to resume detection after interruptions. Developers often need to export reader configuration, persist it, and later import it to continue processing without reinitializing settings.
// Prompt: Create a demo that shows checkpoint/restart by exporting state, closing the reader, reopening, and continuing detection.
// Tags: barcode symbology, generation, recognition, state export, checkpoint, restart, aspose.barcode, code128, xml

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates checkpoint/restart functionality by exporting a BarCodeReader's state,
/// closing the reader, reopening it, and continuing barcode detection.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the demo. Generates a barcode, exports reader state, imports it,
    /// and reads the barcode from the generated image.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary working folder for generated files
        string workFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workFolder);

        // Define file paths for the barcode image and the exported reader state
        string barcodePath = Path.Combine(workFolder, "sample.png");
        string statePath = Path.Combine(workFolder, "readerState.xml");

        // 1. Generate a Code128 barcode image and save it as PNG
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // 2. Create a BarCodeReader, configure its settings, and export its state to XML
        using (BarCodeReader writer = new BarCodeReader())
        {
            writer.BarcodeSettings.StripFNC = true;
            writer.QualitySettings.XDimension = XDimensionMode.Small;
            writer.ExportToXml(statePath);
        }

        // Verify that the state file was successfully exported
        if (!File.Exists(statePath))
        {
            Console.WriteLine("Failed to export reader state.");
            return;
        }

        // 3. Import the saved state, assign the image and decode type, then read barcodes
        using (BarCodeReader reader = BarCodeReader.ImportFromXml(statePath))
        {
            // Image path and decode type are not stored in the XML; set them explicitly
            reader.SetBarCodeImage(barcodePath);
            reader.SetBarCodeReadType(DecodeType.Code128);

            // Perform barcode detection
            BarCodeResult[] results = reader.ReadBarCodes();

            Console.WriteLine($"Barcodes read: {results.Length}");
            foreach (BarCodeResult result in results)
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }
        }

        // Optional cleanup of the temporary working folder
        try
        {
            Directory.Delete(workFolder, true);
        }
        catch
        {
            // Ignore any errors during cleanup
        }
    }
}