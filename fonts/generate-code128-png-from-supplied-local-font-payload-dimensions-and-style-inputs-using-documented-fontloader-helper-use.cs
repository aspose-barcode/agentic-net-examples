// Title: Generate Code128 barcode PNG using a custom TrueType font
// Description: Demonstrates loading a local TrueType font manually and generating a Code128 barcode PNG with specified dimensions and style.
// Category-Description: This example belongs to the Aspose.BarCode font handling and barcode generation category. It shows how to use Aspose.BarCode.Generation.BarcodeGenerator together with Aspose.Drawing.Text.PrivateFontCollection to register custom fonts (FontMode.Manual) for barcode text rendering. Typical use cases include creating barcodes with brand-specific fonts or supporting non‑system fonts in .NET Standard/Core applications.
// Prompt: Generate a Code128 PNG from supplied local font, payload, dimensions and style inputs using the documented font-loader helper. Use FontMode.Manual with the documented .NET Standard/Core font backend.
// Tags: code128, barcode generation, png output, custom font, fontmode.manual, aspose.barcode, aspose.drawing

using System;
using System.IO;
using System.Runtime.InteropServices;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Text;

namespace AsposeBarcodeExample
{
    /// <summary>
    /// Helper class to load TrueType fonts from file or stream into the Aspose.Drawing font collections.
    /// </summary>
    public class AsposeFontsLoader
    {
        /// <summary>
        /// Registers a font from a file path by opening a stream and delegating to <see cref="RegisterFontFromStream"/>.
        /// </summary>
        /// <param name="fontName">Full path to the TrueType font file.</param>
        public static void RegisterFontFromFile(string fontName)
        {
            // Open the font file as a read‑only stream.
            using (Stream fontStream = new FileStream(fontName, FileMode.Open, FileAccess.Read, FileShare.Read))
                RegisterFontFromStream(fontStream);
        }

        /// <summary>
        /// Registers a font from a stream by adding it to a private collection and then to the installed collection.
        /// </summary>
        /// <param name="fontStream">Stream containing the font data.</param>
        public static void RegisterFontFromStream(Stream fontStream)
        {
            // Create a private collection to hold the font temporarily.
            PrivateFontCollection collection = new PrivateFontCollection();
            AddFontData(collection, fontStream);

            // Merge the private collection into the installed fonts so Aspose can use it.
            InstalledFontCollection installed = new InstalledFontCollection();
            installed.AddFamilies(collection.Families);
        }

        /// <summary>
        /// Reads the font data from a stream and adds it to the provided private font collection.
        /// </summary>
        /// <param name="privateCollection">The private font collection to receive the font.</param>
        /// <param name="fontStream">Stream containing the raw font bytes.</param>
        public static void AddFontData(PrivateFontCollection privateCollection, Stream fontStream)
        {
            // Allocate a byte array sized to the stream length.
            byte[] fontData = new byte[fontStream.Length];
            fontStream.Position = 0;
            fontStream.Read(fontData, 0, fontData.Length);

            // Allocate unmanaged memory and copy the font bytes there.
            IntPtr dataPointer = Marshal.AllocHGlobal(fontData.Length);
            try
            {
                Marshal.Copy(fontData, 0, dataPointer, fontData.Length);
                // Add the font from memory to the private collection.
                privateCollection.AddMemoryFont(dataPointer, fontData.Length);
            }
            finally
            {
                // Ensure the unmanaged memory is released.
                Marshal.FreeHGlobal(dataPointer);
            }
        }
    }

    class Program
    {
        /// <summary>
        /// Entry point that selects an available TrueType font, registers it, and generates a Code128 barcode PNG with custom dimensions and font style.
        /// </summary>
        static void Main()
        {
            // Define possible font locations for Windows and common Linux distributions.
            string[] candidateFontPaths = {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf"),
                "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf",
                "/usr/share/fonts/truetype/liberation/LiberationSans-Regular.ttf",
                "/usr/share/fonts/truetype/noto/NotoColorEmoji.ttf"
            };

            // Find the first existing font file.
            string fontPath = Array.Find(candidateFontPaths, File.Exists);
            if (fontPath == null)
            {
                Console.WriteLine("No usable TrueType font found on this machine.");
                return;
            }

            // Register the discovered font so Aspose can use it for barcode text rendering.
            AsposeFontsLoader.RegisterFontFromFile(fontPath);

            // Barcode payload and output file name.
            string payload = "1234567890";
            string outputFile = "code128.png";

            // Create a BarcodeGenerator for Code128 with the specified payload.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
            {
                // Set barcode dimensions.
                generator.Parameters.Barcode.XDimension.Pixels = 4f;
                generator.Parameters.Barcode.BarHeight.Pixels = 80f;

                // Configure manual font usage for the human‑readable text.
                generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;
                generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = Path.GetFileNameWithoutExtension(fontPath);
                generator.Parameters.Barcode.CodeTextParameters.Font.Style = FontStyle.Bold;
                generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 12f;

                // Save the generated barcode as a PNG image.
                generator.Save(outputFile, BarCodeImageFormat.Png);
            }

            Console.WriteLine($"Barcode saved to {Path.GetFullPath(outputFile)}");
        }
    }
}