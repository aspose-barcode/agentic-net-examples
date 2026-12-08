using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

class Program
{
    static void Main()
    {
        string outputDir = Path.Combine(Environment.CurrentDirectory, "Output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        string outputPath = Path.Combine(outputDir, "PatchCodeII.png");

        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch II"))
        {
            // Set page format to US Letter landscape with complementary QR code
            generator.Parameters.Barcode.PatchCode.PatchFormat = PatchFormat.US_Letter_LANDSCAPE;
            // QR payload
            generator.Parameters.Barcode.PatchCode.ExtraBarcodeText = "QRLink";
            // Hide the Patch code text
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;
            // Save as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Patch Code II barcode saved to: {outputPath}");
    }
}