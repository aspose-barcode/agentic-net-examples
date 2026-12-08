using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

class Program
{
    static void Main()
    {
        // Prepare a unique working folder
        string workFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workFolder);

        // Paths for the generated image and the final report
        string imagePath = Path.Combine(workFolder, "code128.bmp");
        string reportPath = Path.Combine(workFolder, "Report.txt");

        // Generate a simple Code128 barcode and save as BMP
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Test123"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Save(imagePath, BarCodeImageFormat.Bmp);
        }

        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Read the barcode with StripFNC disabled and Unicode detection enabled
        var reportBuilder = new StringBuilder();
        reportBuilder.AppendLine($"Barcode image: {imagePath}");
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            // Strip FNC symbols (set to false as per documentation)
            reader.BarcodeSettings.StripFNC = false;
            // Enable automatic Unicode detection
            reader.BarcodeSettings.DetectEncoding = true;

            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                reportBuilder.AppendLine($"Code Type Name: {result.CodeTypeName}");
                reportBuilder.AppendLine($"Code Text: {result.CodeText}");
                // If detection succeeded, GetCodeText with UTF8 will return the same text
                try
                {
                    string unicodeText = result.GetCodeText(Encoding.UTF8);
                    reportBuilder.AppendLine($"Unicode Text (UTF8): {unicodeText}");
                }
                catch
                {
                    // Ignore if GetCodeText is not applicable
                }
                reportBuilder.AppendLine(new string('-', 40));
            }
        }

        // Save the combined report
        File.WriteAllText(reportPath, reportBuilder.ToString(), Encoding.UTF8);
        Console.WriteLine($"Report saved to: {reportPath}");
    }
}