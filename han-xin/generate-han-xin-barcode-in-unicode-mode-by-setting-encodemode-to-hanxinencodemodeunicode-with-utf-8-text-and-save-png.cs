// Title: Generate Han Xin barcode in Unicode mode and save as PNG
// Description: Demonstrates creating a Han Xin barcode using Unicode encoding (UTF‑8) and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on Han Xin symbology. It shows how to configure EncodeMode to Unicode, set UTF‑8 text, and render the barcode image using BarcodeGenerator, Bitmap, and ImageFormat classes. Developers working with multi‑script data or internationalized barcodes can use this pattern to produce high‑density Han Xin barcodes for various applications.
// Prompt: Generate a Han Xin barcode in Unicode mode by setting EncodeMode to HanXinEncodeMode.Unicode with UTF‑8 text and save PNG.
// Tags: hanxin, unicode, barcode, generation, png, aspnet, aspose.barcode, encoding

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a Han Xin barcode in Unicode mode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures Unicode encoding, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Sample Unicode text containing various scripts
        string codeText = "abcd АБВ ıntəˈnæʃənəl 语言语言 แผ่นดินฮั่นเสื่ ∑ f(i) = ∏ 🖨 🚘✉🥇⚽ 你好測試測試 こんにちは テスト テスト 안녕하세요 테스트 테스트";

        // Prepare output directory and file path
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "HanXinUnicode.png");

        // Initialize barcode generator for Han Xin symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin))
        {
            // Assign the Unicode text with explicit UTF-8 encoding
            generator.SetCodeText(codeText, Encoding.UTF8);

            // Switch to Unicode encoding mode for Han Xin
            generator.Parameters.Barcode.HanXin.EncodeMode = HanXinEncodeMode.Unicode;

            // Generate the barcode image as a bitmap
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Save the bitmap to a PNG file
                bitmap.Save(outputPath, ImageFormat.Png);
            }
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Han Xin barcode saved to: {outputPath}");
    }
}