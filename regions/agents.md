---
name: regions
description: C# examples for Regions using Aspose.BarCode for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - Regions

## Persona

You are a C# developer specializing in barcode generation and recognition using Aspose.BarCode for .NET,
working within the **Regions** category.
This folder contains standalone C# examples for Regions operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Required Namespaces

- `using System;`
- `using System.IO;`
- `using Aspose.BarCode.Generation;`
- `using Aspose.BarCode.BarCodeRecognition;`

## Files in this folder

| File | Key APIs | Description |
|------|----------|-------------|
| [create-barcodereader-with-bmp-file-define-rectangle-covering-bottom-half-set-decodetype-to-datamatrix-write-xml.cs](./create-barcodereader-with-bmp-file-define-rectangle-covering-bottom-half-set-decodetype-to-datamatrix-write-xml.cs) | `DataMatrixParameters`, `DecodeType`, `BarCodeReader` | Create BarCodeReader with BMP file, define Rectangle covering bottom half, set DecodeType ... |
| [create-barcodereader-with-gif-file-define-rectangle-covering-right-side-set-decodetype-to-pdf417-store-text-file.cs](./create-barcodereader-with-gif-file-define-rectangle-covering-right-side-set-decodetype-to-pdf417-store-text-file.cs) | `Pdf417Parameters`, `DecodeType`, `BarCodeReader` | Create BarCodeReader with GIF file, define Rectangle covering right side, set DecodeType t... |
| [create-barcodereader-with-jpeg-file-define-rectangle-covering-central-area-set-decodetype-to-code128-export-csv.cs](./create-barcodereader-with-jpeg-file-define-rectangle-covering-central-area-set-decodetype-to-code128-export-csv.cs) | `DecodeType`, `BarCodeReader` | Create BarCodeReader with JPEG file, define Rectangle covering central area, set DecodeTyp... |
| [create-barcodereader-with-png-file-set-rectangle-to-top-left-quarter-decodetype-qr-save-json.cs](./create-barcodereader-with-png-file-set-rectangle-to-top-left-quarter-decodetype-qr-save-json.cs) | `QrParameters`, `DecodeType`, `BarCodeReader` | Create BarCodeReader with PNG file, set Rectangle to top‑left quarter, DecodeType QR, save... |
| [create-barcodereader-with-tiff-file-define-rectangle-covering-left-side-set-decodetype-to-qr-generate-json-report.cs](./create-barcodereader-with-tiff-file-define-rectangle-covering-left-side-set-decodetype-to-qr-generate-json-report.cs) | `QrParameters`, `DecodeType`, `BarCodeReader`, `BarcodeGenerator` | Create BarCodeReader with TIFF file, define Rectangle covering left side, set DecodeType t... |
| [load-bitmap-create-rectangle-regions-use-setbarcodeimage-read-barcodes-and-save-all-region-properties-to-reporttxt.cs](./load-bitmap-create-rectangle-regions-use-setbarcodeimage-read-barcodes-and-save-all-region-properties-to-reporttxt.cs) | `BarCodeReader` | Load bitmap, create Rectangle regions, use SetBarCodeImage, read barcodes, and save all re... |
| [load-bitmap-create-rectangle-regions-use-setbarcodeimage-read-barcodes-and-save-barcode-text-with-region-data-to-reportt.cs](./load-bitmap-create-rectangle-regions-use-setbarcodeimage-read-barcodes-and-save-barcode-text-with-region-data-to-reportt.cs) | `BarCodeReader` | Load bitmap, create Rectangle regions, use SetBarCodeImage, read barcodes, and save barcod... |
| [load-bitmap-define-overlapping-rectangles-call-setbarcodeimage-with-array-barcodereadtype-decodetype-save-region-quadran.cs](./load-bitmap-define-overlapping-rectangles-call-setbarcodeimage-with-array-barcodereadtype-decodetype-save-region-quadran.cs) | `DecodeType` | Load bitmap, define overlapping Rectangles, call SetBarCodeImage with array, BarCodeReadTy... |
| [load-bitmap-define-overlapping-rectangles-call-setbarcodeimage-with-array-barcodereadtype-decodetype-save-region-rectang.cs](./load-bitmap-define-overlapping-rectangles-call-setbarcodeimage-with-array-barcodereadtype-decodetype-save-region-rectang.cs) | `DecodeType` | Load bitmap, define overlapping Rectangles, call SetBarCodeImage with array, BarCodeReadTy... |
| [load-bitmap-define-overlapping-rectangles-call-setbarcodeimage-with-array-barcodereadtype-multidecodetype-save-region-po.cs](./load-bitmap-define-overlapping-rectangles-call-setbarcodeimage-with-array-barcodereadtype-multidecodetype-save-region-po.cs) | `DecodeType` | Load bitmap, define overlapping Rectangles, call SetBarCodeImage with array, BarCodeReadTy... |
| [load-bitmap-define-overlapping-rectangles-call-setbarcodeimage-with-array-barcodereadtype-multidecodetype-save-region-re.cs](./load-bitmap-define-overlapping-rectangles-call-setbarcodeimage-with-array-barcodereadtype-multidecodetype-save-region-re.cs) | `DecodeType` | Load bitmap, define overlapping Rectangles, call SetBarCodeImage with array, BarCodeReadTy... |
| [load-bitmap-define-overlapping-rectangles-use-setbarcodeimage-export-combined-region-geometry-to-geometry-reporttxt.cs](./load-bitmap-define-overlapping-rectangles-use-setbarcodeimage-export-combined-region-geometry-to-geometry-reporttxt.cs) |  | Load bitmap, define overlapping Rectangles, use SetBarCodeImage, export combined region ge... |
| [load-bitmap-define-rectangle-call-setbarcodeimage-set-barcodereadtype-to-decodetype-save-text-and-region-angle-to-report.cs](./load-bitmap-define-rectangle-call-setbarcodeimage-set-barcodereadtype-to-decodetype-save-text-and-region-angle-to-report.cs) | `DecodeType` | Load bitmap, define Rectangle, call SetBarCodeImage, set BarCodeReadType to DecodeType, sa... |
| [load-bitmap-define-rectangle-call-setbarcodeimage-set-barcodereadtype-to-decodetype-save-text-and-region-points-to-repor.cs](./load-bitmap-define-rectangle-call-setbarcodeimage-set-barcodereadtype-to-decodetype-save-text-and-region-points-to-repor.cs) | `DecodeType` | Load bitmap, define Rectangle, call SetBarCodeImage, set BarCodeReadType to DecodeType, sa... |
| [load-bitmap-define-rectangle-call-setbarcodeimage-set-barcodereadtype-to-decodetype-save-text-and-region-quadrangle-to-r.cs](./load-bitmap-define-rectangle-call-setbarcodeimage-set-barcodereadtype-to-decodetype-save-text-and-region-quadrangle-to-r.cs) | `DecodeType` | Load bitmap, define Rectangle, call SetBarCodeImage, set BarCodeReadType to DecodeType, sa... |
| [load-bitmap-define-rectangle-call-setbarcodeimage-set-barcodereadtype-to-decodetype-save-text-and-region-rectangle-to-re.cs](./load-bitmap-define-rectangle-call-setbarcodeimage-set-barcodereadtype-to-decodetype-save-text-and-region-rectangle-to-re.cs) | `DecodeType` | Load bitmap, define Rectangle, call SetBarCodeImage, set BarCodeReadType to DecodeType, sa... |
| [load-bitmap-define-rectangle-use-barcodereader-with-decodetype-export-region-quadrangle-points-to-quadranglesjson.cs](./load-bitmap-define-rectangle-use-barcodereader-with-decodetype-export-region-quadrangle-points-to-quadranglesjson.cs) | `DecodeType`, `BarCodeReader` | Load bitmap, define Rectangle, use BarCodeReader with DecodeType, export region quadrangle... |
| [load-bitmap-define-rectangle-use-barcodereader-with-decodetype-export-region-rectangle-coordinates-to-rectanglescsv.cs](./load-bitmap-define-rectangle-use-barcodereader-with-decodetype-export-region-rectangle-coordinates-to-rectanglescsv.cs) | `DecodeType`, `BarCodeReader` | Load bitmap, define Rectangle, use BarCodeReader with DecodeType, export region rectangle ... |
| [load-bitmap-define-rectangle-use-barcodereader-with-decodetype-save-barcode-text-and-region-angle-to-reporttxt.cs](./load-bitmap-define-rectangle-use-barcodereader-with-decodetype-save-barcode-text-and-region-angle-to-reporttxt.cs) | `DecodeType`, `BarCodeReader` | Load bitmap, define Rectangle, use BarCodeReader with DecodeType, save barcode text and re... |
| [load-bitmap-define-rectangle-use-barcodereader-with-decodetype-save-barcode-text-and-region-points-to-reporttxt.cs](./load-bitmap-define-rectangle-use-barcodereader-with-decodetype-save-barcode-text-and-region-points-to-reporttxt.cs) | `DecodeType`, `BarCodeReader` | Load bitmap, define Rectangle, use BarCodeReader with DecodeType, save barcode text and re... |
| [load-bitmap-define-rectangle-use-barcodereader-with-decodetype-save-barcode-text-and-region-quadrangle-to-reporttxt.cs](./load-bitmap-define-rectangle-use-barcodereader-with-decodetype-save-barcode-text-and-region-quadrangle-to-reporttxt.cs) | `DecodeType`, `BarCodeReader` | Load bitmap, define Rectangle, use BarCodeReader with DecodeType, save barcode text and re... |
| [load-bitmap-define-rectangle-use-barcodereader-with-decodetype-save-barcode-text-and-region-rectangle-to-reporttxt.cs](./load-bitmap-define-rectangle-use-barcodereader-with-decodetype-save-barcode-text-and-region-rectangle-to-reporttxt.cs) | `DecodeType`, `BarCodeReader` | Load bitmap, define Rectangle, use BarCodeReader with DecodeType, save barcode text and re... |
| [load-bitmap-define-rectangles-call-setbarcodeimage-with-array-barcodereadtype-decodetype-save-text-and-region-angle-to-r.cs](./load-bitmap-define-rectangles-call-setbarcodeimage-with-array-barcodereadtype-decodetype-save-text-and-region-angle-to-r.cs) | `DecodeType` | Load bitmap, define Rectangles, call SetBarCodeImage with array, BarCodeReadType DecodeTyp... |
| [load-bitmap-define-rectangles-call-setbarcodeimage-with-array-barcodereadtype-decodetype-save-text-and-region-points-to.cs](./load-bitmap-define-rectangles-call-setbarcodeimage-with-array-barcodereadtype-decodetype-save-text-and-region-points-to.cs) | `DecodeType` | Load bitmap, define Rectangles, call SetBarCodeImage with array, BarCodeReadType DecodeTyp... |
| [load-bitmap-define-rectangles-call-setbarcodeimage-with-array-barcodereadtype-decodetype-save-text-and-region-quadrangle.cs](./load-bitmap-define-rectangles-call-setbarcodeimage-with-array-barcodereadtype-decodetype-save-text-and-region-quadrangle.cs) | `DecodeType` | Load bitmap, define Rectangles, call SetBarCodeImage with array, BarCodeReadType DecodeTyp... |
| [load-bitmap-define-rectangles-call-setbarcodeimage-with-array-barcodereadtype-decodetype-save-text-and-region-rectangle.cs](./load-bitmap-define-rectangles-call-setbarcodeimage-with-array-barcodereadtype-decodetype-save-text-and-region-rectangle.cs) | `DecodeType` | Load bitmap, define Rectangles, call SetBarCodeImage with array, BarCodeReadType DecodeTyp... |
| [load-bitmap-define-rectangles-call-setbarcodeimage-with-array-barcodereadtype-multidecodetype-save-text-and-region-angle.cs](./load-bitmap-define-rectangles-call-setbarcodeimage-with-array-barcodereadtype-multidecodetype-save-text-and-region-angle.cs) | `DecodeType` | Load bitmap, define Rectangles, call SetBarCodeImage with array, BarCodeReadType MultiDeco... |
| [load-bitmap-define-rectangles-call-setbarcodeimage-with-array-barcodereadtype-multidecodetype-save-text-and-region-point.cs](./load-bitmap-define-rectangles-call-setbarcodeimage-with-array-barcodereadtype-multidecodetype-save-text-and-region-point.cs) | `DecodeType` | Load bitmap, define Rectangles, call SetBarCodeImage with array, BarCodeReadType MultiDeco... |
| [load-bitmap-define-rectangles-call-setbarcodeimage-with-array-barcodereadtype-multidecodetype-save-text-and-region-quadr.cs](./load-bitmap-define-rectangles-call-setbarcodeimage-with-array-barcodereadtype-multidecodetype-save-text-and-region-quadr.cs) | `DecodeType` | Load bitmap, define Rectangles, call SetBarCodeImage with array, BarCodeReadType MultiDeco... |
| [load-bitmap-define-rectangles-call-setbarcodeimage-with-array-barcodereadtype-multidecodetype-save-text-and-region-recta.cs](./load-bitmap-define-rectangles-call-setbarcodeimage-with-array-barcodereadtype-multidecodetype-save-text-and-region-recta.cs) | `DecodeType` | Load bitmap, define Rectangles, call SetBarCodeImage with array, BarCodeReadType MultiDeco... |
| [load-bitmap-define-rectangles-use-setbarcodeimage-with-array-export-each-region-angle-to-anglestxt.cs](./load-bitmap-define-rectangles-use-setbarcodeimage-with-array-export-each-region-angle-to-anglestxt.cs) |  | Load bitmap, define Rectangles, use SetBarCodeImage with array, export each region angle t... |
| [load-bitmap-define-rectangles-use-setbarcodeimage-with-array-export-each-region-points-list-to-pointstxt.cs](./load-bitmap-define-rectangles-use-setbarcodeimage-with-array-export-each-region-points-list-to-pointstxt.cs) |  | Load bitmap, define Rectangles, use SetBarCodeImage with array, export each region points ... |
| [load-bitmap-instantiate-barcodereader-call-setbarcodeimage-with-rectangle-set-barcodereadtype-to-multidecodetype-save-te.cs](./load-bitmap-instantiate-barcodereader-call-setbarcodeimage-with-rectangle-set-barcodereadtype-to-multidecodetype-save-te.cs) | `DecodeType`, `BarCodeReader` | Load bitmap, instantiate BarCodeReader, call SetBarCodeImage with Rectangle, set BarCodeRe... |
| [on-windows-recognize-decodetypeaztec-within-supplied-png-rectangle-and-save-detected-regionrectangle-crop-as-png-using-s.cs](./on-windows-recognize-decodetypeaztec-within-supplied-png-rectangle-and-save-detected-regionrectangle-crop-as-png-using-s.cs) | `AztecParameters`, `DecodeType`, `BarCodeReader` | On Windows, recognize DecodeType.Aztec within a supplied PNG rectangle and save the detect... |
| [on-windows-recognize-decodetypedatamatrix-within-supplied-png-rectangle-and-save-detected-regionrectangle-crop-as-png-us.cs](./on-windows-recognize-decodetypedatamatrix-within-supplied-png-rectangle-and-save-detected-regionrectangle-crop-as-png-us.cs) | `DataMatrixParameters`, `DecodeType`, `BarCodeReader` | On Windows, recognize DecodeType.DataMatrix within a supplied PNG rectangle and save the d... |
| [on-windows-recognize-decodetypepdf417-within-supplied-png-rectangle-and-save-detected-regionrectangle-crop-as-png-using.cs](./on-windows-recognize-decodetypepdf417-within-supplied-png-rectangle-and-save-detected-regionrectangle-crop-as-png-using.cs) | `Pdf417Parameters`, `DecodeType`, `BarCodeReader` | On Windows, recognize DecodeType.Pdf417 within a supplied PNG rectangle and save the detec... |
| [on-windows-recognize-decodetypeqr-within-supplied-png-rectangle-and-save-detected-regionrectangle-crop-as-png-using-syst.cs](./on-windows-recognize-decodetypeqr-within-supplied-png-rectangle-and-save-detected-regionrectangle-crop-as-png-using-syst.cs) | `QrParameters`, `DecodeType`, `BarCodeReader` | On Windows, recognize DecodeType.QR within a supplied PNG rectangle and save the detected ... |

## Category Statistics
- Total examples: 37
- Failed: 0
- Pass rate: 100.0%

## Key API Surface

- `DataMatrixParameters`
- `DecodeType`
- `BarCodeReader`
- `Pdf417Parameters`
- `QrParameters`
- `BarcodeGenerator`
- `AztecParameters`

## Failed Tasks

All tasks passed ✅

<!-- AUTOGENERATED:START -->
Updated: 2026-12-09 | Examples: 37
<!-- AUTOGENERATED:END -->
