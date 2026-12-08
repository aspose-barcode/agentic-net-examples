// Title: Export multiple barcode configurations to a single XML file using Append mode
// Description: Demonstrates how to use Aspose.BarCode's ExportToXml method with a FileStream opened in Append mode to concatenate several barcode configuration snapshots into one XML document.
// Category-Description: This example belongs to the Aspose.BarCode configuration export category, showcasing the use of BarcodeGenerator and its Parameters to define barcode settings, then persisting them via ExportToXml. Developers often need to capture and combine multiple barcode configurations for documentation, versioning, or batch processing scenarios. The snippet illustrates typical API classes (BarcodeGenerator, EncodeTypes, ExportToXml) and common use cases such as generating QR, Code128, and DataMatrix configurations and storing them together.
// Prompt: Use ExportToXml with a FileStream opened in Append mode to concatenate multiple configuration snapshots.
// Tags: qr, code128, datamatrix, export, xml, barcodegenerator, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates exporting multiple barcode generator configurations to a single XML file by appending snapshots.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates three barcode configurations (QR, Code128, DataMatrix) and appends their XML representations to a file.
    /// </summary>
    static void Main()
    {
        // Path for the output XML file that will hold concatenated configuration snapshots
        string outputPath = Path.Combine(Path.GetTempPath(), "BarcodesConfig.xml");

        // Remove any existing file to ensure a clean start
        if (File.Exists(outputPath))
        {
            File.Delete(outputPath);
        }

        // Open a FileStream in Append mode so each ExportToXml call adds to the same file
        using (FileStream fs = new FileStream(outputPath, FileMode.Append, FileAccess.Write, FileShare.Read))
        {
            // ----- First barcode configuration: QR code -----
            using (BarcodeGenerator qrGen = new BarcodeGenerator(EncodeTypes.QR, "Sample QR"))
            {
                // Set QR code specific parameters
                qrGen.Parameters.Barcode.XDimension.Pixels = 4;
                // Export the QR configuration as XML and append to the file
                qrGen.ExportToXml(fs);
            }

            // ----- Second barcode configuration: Code128 -----
            using (BarcodeGenerator code128Gen = new BarcodeGenerator(EncodeTypes.Code128, "CODE128"))
            {
                // Adjust X-dimension and font size for Code128
                code128Gen.Parameters.Barcode.XDimension.Pixels = 2;
                code128Gen.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 12f;
                // Export the Code128 configuration as XML and append to the file
                code128Gen.ExportToXml(fs);
            }

            // ----- Third barcode configuration: DataMatrix -----
            using (BarcodeGenerator dmGen = new BarcodeGenerator(EncodeTypes.DataMatrix, "DataMatrix"))
            {
                // Set DataMatrix specific parameters, including structured append settings
                dmGen.Parameters.Barcode.XDimension.Pixels = 3;
                dmGen.Parameters.Barcode.DataMatrix.StructuredAppendBarcodesCount = 2;
                dmGen.Parameters.Barcode.DataMatrix.StructuredAppendBarcodeId = 1;
                // Export the DataMatrix configuration as XML and append to the file
                dmGen.ExportToXml(fs);
            }
        }

        // Inform the user where the concatenated XML file is located
        Console.WriteLine($"Configuration snapshots have been appended to: {outputPath}");
    }
}