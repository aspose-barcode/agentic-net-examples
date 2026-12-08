// Title: Convert BarCodeReader results to JSON after importing XML state
// Description: Demonstrates generating a QR barcode, exporting a BarCodeReader configuration to XML, importing that state, reading the barcode, and converting the recognition results into a JSON document.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, showcasing how to persist reader settings via XML (ExportToXml / ImportFromXml) and reuse them for barcode scanning. It highlights key API classes such as BarcodeGenerator, BarCodeReader, BarCodeResult, and demonstrates typical workflows like barcode creation, configuration export, image processing, and result serialization to JSON—common tasks for developers integrating barcode functionality into web services or batch processing pipelines.
// Prompt: Write a function that converts reader results into a JSON object after importing the XML state for APIs.
// Tags: qr, generation, recognition, json, xml, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates a QR code, exports and imports BarCodeReader settings via XML,
/// reads the barcode from an image, and outputs the results as JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the barcode generation, state export/import,
    /// barcode reading, and JSON serialization steps.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // 1. Prepare a temporary working folder for generated files.
        // ------------------------------------------------------------
        string workFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workFolder);

        // Paths for the barcode image and the exported reader state.
        string barcodePath = Path.Combine(workFolder, "sample.png");
        string readerStatePath = Path.Combine(workFolder, "readerState.xml");

        // ------------------------------------------------------------
        // 2. Generate a sample QR barcode image.
        // ------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Sample123"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // ------------------------------------------------------------
        // 3. Create a BarCodeReader, configure its settings, and export the state to XML.
        // ------------------------------------------------------------
        using (BarCodeReader writerReader = new BarCodeReader())
        {
            // Example configuration: strip FNC characters and use a small X-dimension.
            writerReader.BarcodeSettings.StripFNC = true;
            writerReader.QualitySettings.XDimension = XDimensionMode.Small;
            writerReader.ExportToXml(readerStatePath);
        }

        // ------------------------------------------------------------
        // 4. Import the reader state from XML, assign the barcode image, and read barcodes.
        // ------------------------------------------------------------
        using (BarCodeReader reader = BarCodeReader.ImportFromXml(readerStatePath))
        {
            if (!File.Exists(barcodePath))
            {
                Console.WriteLine("Barcode image not found.");
                return;
            }

            // Load the generated image into the reader.
            reader.SetBarCodeImage(barcodePath);
            BarCodeResult[] results = reader.ReadBarCodes();

            // ------------------------------------------------------------
            // 5. Convert each BarCodeResult into a simple, JSON‑friendly object.
            // ------------------------------------------------------------
            List<object> jsonResults = new List<object>();
            foreach (BarCodeResult result in results)
            {
                var bounds = result.Region.Rectangle;
                var obj = new
                {
                    CodeText = result.CodeText,
                    CodeTypeName = result.CodeTypeName,
                    ReadingQuality = result.ReadingQuality,
                    X = bounds.X,
                    Y = bounds.Y,
                    Width = bounds.Width,
                    Height = bounds.Height,
                    Angle = result.Region.Angle
                };
                jsonResults.Add(obj);
            }

            // ------------------------------------------------------------
            // 6. Serialize the collection to formatted JSON and write to console.
            // ------------------------------------------------------------
            string json = JsonSerializer.Serialize(jsonResults, new JsonSerializerOptions { WriteIndented = true });
            Console.WriteLine(json);
        }

        // ------------------------------------------------------------
        // 7. Cleanup temporary files and folder (optional).
        // ------------------------------------------------------------
        try { Directory.Delete(workFolder, true); } catch { }
    }
}