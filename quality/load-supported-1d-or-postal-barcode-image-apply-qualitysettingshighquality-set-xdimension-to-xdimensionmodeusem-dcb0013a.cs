using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

class Program
{
    static void Main()
    {
        // Prepare temporary folder
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Generate a sample 1D barcode image
        string barcodePath = Path.Combine(tempFolder, "sample.png");
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "AsposeDemo123"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify the image exists
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Read the barcode with high quality settings and minimal XDimension
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AllSupportedTypes))
        {
            reader.QualitySettings = QualitySettings.HighQuality;
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            reader.QualitySettings.MinimalXDimension = 1f;

            BarCodeResult[] results = reader.ReadBarCodes();

            // Prepare CSV content
            var sb = new StringBuilder();
            sb.AppendLine("CodeText,CodeTypeName,Confidence,ReadingQuality");
            foreach (var result in results)
            {
                string confidence = result.Confidence.ToString();
                string readingQuality = result.ReadingQuality.ToString("F2");
                sb.AppendLine($"{EscapeCsv(result.CodeText)},{EscapeCsv(result.CodeTypeName)},{confidence},{readingQuality}");
            }

            // Write CSV file
            string csvPath = Path.Combine(tempFolder, "results.csv");
            File.WriteAllText(csvPath, sb.ToString());

            Console.WriteLine($"Barcode reading completed. CSV saved to: {csvPath}");
        }

        // Cleanup (optional): keep files for inspection or delete
        // Directory.Delete(tempFolder, true);
    }

    static string EscapeCsv(string field)
    {
        if (field == null) return "";
        if (field.Contains(",") || field.Contains("\"") || field.Contains("\n"))
        {
            return $"\"{field.Replace("\"", "\"\"")}\"";
        }
        return field;
    }
}