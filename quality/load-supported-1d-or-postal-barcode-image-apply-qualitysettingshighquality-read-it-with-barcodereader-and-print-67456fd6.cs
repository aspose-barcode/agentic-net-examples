using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

class Program
{
    static void Main()
    {
        // Create a temporary directory for the sample barcode image
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string barcodePath = Path.Combine(tempDir, "sample.png");

        // Generate a simple Code128 barcode and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Read the barcode image with high quality settings
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AllSupportedTypes))
        {
            reader.QualitySettings = QualitySettings.HighQuality;
            BarCodeResult[] results = reader.ReadBarCodes();

            foreach (var result in results)
            {
                Console.WriteLine($"Symbology: {result.CodeTypeName}, Text: {result.CodeText}");
            }
        }

        // Clean up temporary files
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempDir, true);
        }
        catch
        {
            // Ignore any cleanup errors
        }
    }
}