using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

class Program
{
    static void Main()
    {
        string outputPath = "pdf417_extended.png";

        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "DEF"))
        {
            // Set Extended mode
            generator.Parameters.Barcode.Pdf417.EncodeMode = Pdf417EncodeMode.Extended;

            // Set number of rows
            generator.Parameters.Barcode.Pdf417.RowsCount = 7;

            // Note: FNC1 handling is implicit in Extended mode for PDF417

            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Barcode saved to {Path.GetFullPath(outputPath)}");
    }
}