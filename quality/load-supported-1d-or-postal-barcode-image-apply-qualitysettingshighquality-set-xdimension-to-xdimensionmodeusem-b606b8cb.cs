// Title: Read barcode with high quality settings and minimal X-dimension, output JSON
// Description: Demonstrates loading a generated 1D barcode image, applying high‑quality recognition settings, configuring minimal X‑dimension, reading the barcode, and printing the results as JSON.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader with QualitySettings, XDimensionMode, and reading quality metrics. Developers working with 1D or postal symbologies often need to fine‑tune recognition parameters for optimal accuracy, especially when dealing with low‑resolution images. The snippet shows typical usage of BarCodeReader, QualitySettings, and JSON formatting for integration into downstream systems.
// Prompt: Load a supported 1D or postal barcode image, apply QualitySettings.HighQuality, set XDimension to XDimensionMode.UseMinimalXDimension and MinimalXDimension to 1, read barcodes, and output reading quality to JSON.
// Tags: barcode, 1d, code128, recognition, qualitysettings, xdimension, json, aspose.barcode

using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates barcode generation, high‑quality recognition with minimal X‑dimension, and JSON output of reading quality.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Code128 barcode, reads it with high‑quality settings, and prints results as JSON.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for the sample barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "sample.png");

        // Generate a simple Code128 barcode and save it to the temporary folder
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify the image file exists before attempting recognition
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine($"Barcode image not found at path: {barcodePath}");
            return;
        }

        // Set the decode type to match the generated barcode symbology
        BaseDecodeType decodeType = DecodeType.Code128;

        // Initialize the reader with the barcode image and decode type
        using (var reader = new BarCodeReader(barcodePath, decodeType))
        {
            // Apply the high‑quality preset for better recognition accuracy
            reader.QualitySettings = QualitySettings.HighQuality;

            // Configure XDimension to use the minimal possible value (1 pixel)
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            reader.QualitySettings.MinimalXDimension = 1f;

            // Perform barcode recognition
            BarCodeResult[] results = reader.ReadBarCodes();

            // Build a JSON array containing the recognition results
            var sb = new StringBuilder();
            sb.Append("[");
            for (int i = 0; i < results.Length; i++)
            {
                var result = results[i];
                sb.Append("{");
                sb.AppendFormat("\"CodeTypeName\":\"{0}\",", EscapeJson(result.CodeTypeName));
                sb.AppendFormat("\"CodeText\":\"{0}\",", EscapeJson(result.CodeText));
                sb.AppendFormat("\"ReadingQuality\":{0}", result.ReadingQuality);
                sb.Append("}");
                if (i < results.Length - 1)
                    sb.Append(",");
            }
            sb.Append("]");

            // Output the JSON string to the console
            Console.WriteLine(sb.ToString());
        }

        // Clean up temporary files and directory
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignored – cleanup failures should not affect program outcome
        }
    }

    // Simple JSON string escaper for control characters and quotes
    static string EscapeJson(string s)
    {
        if (string.IsNullOrEmpty(s))
            return string.Empty;

        var sb = new StringBuilder();
        foreach (char c in s)
        {
            switch (c)
            {
                case '\"': sb.Append("\\\""); break;
                case '\\': sb.Append("\\\\"); break;
                case '\b': sb.Append("\\b"); break;
                case '\f': sb.Append("\\f"); break;
                case '\n': sb.Append("\\n"); break;
                case '\r': sb.Append("\\r"); break;
                case '\t': sb.Append("\\t"); break;
                default:
                    if (char.IsControl(c))
                    {
                        sb.AppendFormat("\\u{0:X4}", (int)c);
                    }
                    else
                    {
                        sb.Append(c);
                    }
                    break;
            }
        }
        return sb.ToString();
    }
}