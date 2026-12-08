using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

class Program
{
    static void Main()
    {
        // Create a temporary working directory
        string workDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Paths for generated files
        string barcodePath = Path.Combine(workDir, "sample.png");
        string xmlPath = Path.Combine(workDir, "readerConfig.xml");
        string outputPath = Path.Combine(workDir, "decoded.txt");

        // Generate a sample QR barcode image
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample123"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Export default BarCodeReader configuration to XML
        using (var defaultReader = new BarCodeReader())
        {
            defaultReader.ExportToXml(xmlPath);
        }

        // Import the configuration, assign image and read type, then decode
        using (var importedReader = BarCodeReader.ImportFromXml(xmlPath))
        {
            if (!File.Exists(barcodePath))
            {
                Console.WriteLine("Barcode image not found.");
                return;
            }

            importedReader.SetBarCodeImage(barcodePath);
            importedReader.SetBarCodeReadType(DecodeType.QR);

            BarCodeResult[] results = importedReader.ReadBarCodes();

            using (var writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    if (!string.IsNullOrEmpty(result.CodeText))
                    {
                        writer.WriteLine(result.CodeText);
                    }
                }
            }

            Console.WriteLine($"Decoded text written to: {outputPath}");
        }

        // Cleanup: optional removal of temporary files
        // Directory.Delete(workDir, true);
    }
}