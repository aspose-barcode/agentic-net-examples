using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

class Program
{
    static void Main()
    {
        // Prepare temporary paths
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string barcodePath = Path.Combine(tempDir, "sample.png");
        string resultPath = Path.Combine(tempDir, "read_results.txt");

        // Generate a sample 1D barcode image
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify the image was created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create sample barcode image.");
            return;
        }

        // Read the barcode with high‑performance settings and minimal XDimension
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AllSupportedTypes))
        {
            reader.QualitySettings = QualitySettings.HighPerformance;
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            reader.QualitySettings.MinimalXDimension = 1.2f;

            BarCodeResult[] results = reader.ReadBarCodes();

            using (var writer = new StreamWriter(resultPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    string line = $"Type:{result.CodeTypeName} Text:{result.CodeText} Confidence:{result.Confidence} Quality:{result.ReadingQuality}";
                    writer.WriteLine(line);
                }
            }
        }

        // Output the location of the result file
        Console.WriteLine($"Reading completed. Results written to: {resultPath}");
    }
}