// Title: Serialize barcode recognition parameters and results to XML
// Description: Demonstrates generating a QR barcode, configuring recognition settings, reading the barcode, and saving both the settings and the recognition results into an XML file.
// Category-Description: Shows how to use Aspose.BarCode generation and recognition APIs together, covering BarcodeGenerator, BarCodeReader, and XML serialization of recognition state. Useful for developers who need to log or transmit barcode scan configurations and outcomes, such as in inventory or scanning applications.
// Prompt: Serialize recognition parameters like scan mode and timeout together with results into an XML document.
// Tags: qr, barcode, serialization, xml, recognition, settings, aspose.barcode, generation, reading

using System;
using System.IO;
using System.Xml;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a QR barcode, reads it with specific settings,
/// and serializes both the recognition parameters and results to an XML document.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes barcode generation, recognition, and XML serialization.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary working directory to store generated files.
        string workDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define file paths for the barcode image and the resulting XML document.
        string barcodePath = Path.Combine(workDir, "sample.png");
        string xmlPath = Path.Combine(workDir, "recognition_state.xml");

        // Generate a simple QR barcode and save it as a PNG image.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "SampleText"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Initialize the barcode reader with the generated image and specify QR as the decode type.
        using (BarCodeReader reader = new BarCodeReader(barcodePath, DecodeType.QR))
        {
            // Configure recognition parameters.
            reader.BarcodeSettings.StripFNC = true;                     // Remove FNC characters from the result.
            reader.QualitySettings.XDimension = XDimensionMode.Small; // Use a small X-dimension for higher density.
            reader.Timeout = 5000;                                      // Set a 5‑second timeout for the scan.

            // Perform barcode recognition and capture any results.
            BarCodeResult[] results;
            try
            {
                results = reader.ReadBarCodes();
            }
            catch (RecognitionAbortedException ex)
            {
                // Handle timeout or abort scenarios gracefully.
                Console.WriteLine($"Recognition aborted after {ex.ExecutionTime} ms");
                results = new BarCodeResult[0];
            }

            // Serialize both the configured parameters and the recognition results to an XML file.
            using (FileStream fs = new FileStream(xmlPath, FileMode.Create, FileAccess.Write))
            using (XmlWriter writer = XmlWriter.Create(fs, new XmlWriterSettings { Indent = true }))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("RecognitionState");

                // Write recognition parameters.
                writer.WriteStartElement("Parameters");
                writer.WriteElementString("StripFNC", reader.BarcodeSettings.StripFNC.ToString());
                writer.WriteElementString("XDimension", reader.QualitySettings.XDimension.ToString());
                writer.WriteElementString("Timeout", reader.Timeout.ToString());
                writer.WriteEndElement(); // Parameters

                // Write each recognition result.
                writer.WriteStartElement("Results");
                foreach (BarCodeResult result in results)
                {
                    writer.WriteStartElement("Result");
                    writer.WriteElementString("CodeText", result.CodeText ?? string.Empty);
                    writer.WriteElementString("CodeTypeName", result.CodeTypeName ?? string.Empty);
                    writer.WriteElementString("ReadingQuality", result.ReadingQuality.ToString());
                    writer.WriteEndElement(); // Result
                }
                writer.WriteEndElement(); // Results

                writer.WriteEndElement(); // RecognitionState
                writer.WriteEndDocument();
            }

            Console.WriteLine($"Recognition state saved to: {xmlPath}");
        }

        // Optional cleanup: delete the temporary working directory.
        // Directory.Delete(workDir, true);
    }
}