using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = args.Length > 0 ? args[0] : "code128.png";
        string reportPath = args.Length > 1 ? args[1] : "report.txt";

        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        var reportBuilder = new StringBuilder();

        using (var reader = new BarCodeReader(inputPath, DecodeType.Code128))
        {
            // Strip FNC symbols from the result
            reader.BarcodeSettings.StripFNC = false;
            // Enable automatic Unicode detection
            reader.BarcodeSettings.DetectEncoding = true;

            foreach (var result in reader.ReadBarCodes())
            {
                reportBuilder.AppendLine($"Code Type: {result.CodeTypeName}");
                reportBuilder.AppendLine($"Code Text: {result.CodeText}");
                if (result.CodeBytes != null && result.CodeBytes.Length > 0)
                {
                    reportBuilder.AppendLine($"Code Bytes: {BitConverter.ToString(result.CodeBytes)}");
                }
                reportBuilder.AppendLine();
            }
        }

        try
        {
            File.WriteAllText(reportPath, reportBuilder.ToString());
            Console.WriteLine($"Report saved to {reportPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write report: {ex.Message}");
        }
    }
}