// Title: Generate Code128 barcode PNG with custom TTF font
// Description: Demonstrates creating a Code128 barcode image using a local TrueType font, setting dimensions, and saving as PNG.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to load custom fonts via FontMode.Manual and configure barcode appearance. It covers the BarcodeGenerator, EncodeTypes, and Font handling classes, which developers commonly use to produce barcodes with specific styling and size requirements.
// Prompt: Generate a Code128 PNG using a supplied local TTF font and configured dimensions. Use FontMode.Manual with the documented .NET Standard/Core font backend.
// Tags: code128, barcode generation, png output, custom font, fontmode.manual, aspose.barcode, .net

using System;
using System.IO;
using System.Runtime.InteropServices;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Text;

namespace BarcodeExample
{
    /// <summary>
    /// Helper class for loading TrueType fonts from file or stream into Aspose's font collection.
    /// </summary>
    public class AsposeFontsLoader
    {
        /// <summary>
        /// Registers a font from a file path.
        /// </summary>
        /// <param name="fontName">Full path to the TTF font file.</param>
        public static void RegisterFontFromFile(string fontName)
        {
            // Open the font file as a read‑only stream.
            using (Stream fontStream = new FileStream(fontName, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                RegisterFontFromStream(fontStream);
            }
        }

        /// <summary>
        /// Registers a font from an existing stream.
        /// </summary>
        /// <param name="fontStream">Stream containing the font data.</param>
        public static void RegisterFontFromStream(Stream fontStream)
        {
            // Create a private collection to hold the font temporarily.
            using (Aspose.Drawing.Text.PrivateFontCollection collection = new Aspose.Drawing.Text.PrivateFontCollection())
            {
                AddFontData(collection, fontStream);
                // Merge the private collection into the installed collection so Aspose can use it.
                Aspose.Drawing.Text.InstalledFontCollection installed = new Aspose.Drawing.Text.InstalledFontCollection();
                installed.AddFamilies(collection.Families);
            }
        }

        /// <summary>
        /// Reads the entire font stream into memory and adds it to the private font collection.
        /// </summary>
        /// <param name="privateCollection">The private font collection to receive the font.</param>
        /// <param name="fontStream">Stream containing the font data.</param>
        public static void AddFontData(Aspose.Drawing.Text.PrivateFontCollection privateCollection, Stream fontStream)
        {
            // Allocate a byte array sized to the stream length.
            byte[] fontData = new byte[fontStream.Length];
            fontStream.Position = 0;
            int read = fontStream.Read(fontData, 0, fontData.Length);
            // Ensure the entire font is read (suppress CA2022 warning).
            while (read < fontData.Length)
            {
                int additional = fontStream.Read(fontData, read, fontData.Length - read);
                if (additional == 0) break;
                read += additional;
            }

            // Allocate unmanaged memory and copy the font bytes.
            IntPtr dataPointer = Marshal.AllocHGlobal(fontData.Length);
            try
            {
                Marshal.Copy(fontData, 0, dataPointer, fontData.Length);
                // Register the font from memory.
                privateCollection.AddMemoryFont(dataPointer, fontData.Length);
            }
            finally
            {
                // Free the unmanaged memory to avoid leaks.
                Marshal.FreeHGlobal(dataPointer);
            }
        }
    }

    /// <summary>
    /// Demonstrates generating a Code128 barcode PNG using a custom TrueType font and manual font mode.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point of the example. Loads a local TTF font, configures barcode dimensions, and saves the image.
        /// </summary>
        static void Main()
        {
            // Path to the custom TrueType font file.
            string fontPath = "ClaireAmoreth.ttf";

            // Verify that the font file exists before proceeding.
            if (!File.Exists(fontPath))
            {
                Console.WriteLine($"Font file not found: {fontPath}");
                return;
            }

            // Register the custom font so Aspose can use it.
            AsposeFontsLoader.RegisterFontFromFile(fontPath);

            // Create a barcode generator for Code128 with the desired text.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "Aspose.BarCode"))
            {
                // Configure visual dimensions of the barcode.
                generator.Parameters.Barcode.XDimension.Pixels = 4f;      // Width of the narrowest bar.
                generator.Parameters.Barcode.BarHeight.Pixels = 80f;    // Height of the barcode bars.

                // Use manual font mode to apply the custom font.
                generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;
                generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = Path.GetFileNameWithoutExtension(fontPath);
                generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 10f;

                // Save the generated barcode as a PNG file.
                string outputPath = "code128.png";
                generator.Save(outputPath, BarCodeImageFormat.Png);
                Console.WriteLine($"Barcode saved to {outputPath}");
            }
        }
    }
}