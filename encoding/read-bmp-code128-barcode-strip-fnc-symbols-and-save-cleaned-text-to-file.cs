using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

class Program
{
    static void Main()
    {
        // Create a unique temporary folder
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        string bmpPath = Path.Combine(tempFolder, "code128.bmp");
        string outputPath = Path.Combine(tempFolder, "cleaned_text.txt");

        // Generate a Code128 barcode image (BMP)
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "Aspose"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Save(bmpPath, BarCodeImageFormat.Bmp);
        }

        // Verify the generated file exists
        if (!File.Exists(bmpPath))
        {
            Console.WriteLine($"Barcode image not found: {bmpPath}");
            return;
        }

        string cleanedText = string.Empty;

        // Read the barcode and strip FNC symbols
        using (BarCodeReader reader = new BarCodeReader(bmpPath, DecodeType.Code128))
        {
            reader.BarcodeSettings.StripFNC = true;
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                cleanedText = result.CodeText;
                // Assuming only one barcode; break after first
                break;
            }
        }

        // Save the cleaned text to a file
        File.WriteAllText(outputPath, cleanedText ?? string.Empty);

        Console.WriteLine($"Barcode image: {bmpPath}");
        Console.WriteLine($"Cleaned text saved to: {outputPath}");
        Console.WriteLine($"Cleaned text: {cleanedText}");
    }
}