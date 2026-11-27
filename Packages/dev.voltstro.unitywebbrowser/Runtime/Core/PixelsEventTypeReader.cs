// UnityWebBrowser (UWB)
// Copyright (c) 2021-2022 Voltstro-Studios
// 
// This project is under the MIT license. See the LICENSE.md file for more details.

using System;
using Unity.Collections;
using VoltRpc.IO;
using VoltRpc.Types;

using VoltstroStudios.UnityWebBrowser.Shared.Events;

#if !UWB_DOCS
using VoltstroStudios.NativeArraySpanExtensions;
#endif

namespace VoltstroStudios.UnityWebBrowser.Core
{
    internal class PixelsEventTypeReader : TypeReadWriter<PixelsEvent>
    {
        private NativeArray<byte> pixelData;
        private readonly bool opaqueBackground;

        public bool FrameReceived { get; set; }

        public PixelsEventTypeReader(NativeArray<byte> textureData, bool opaqueBackground)
        {
            this.opaqueBackground = opaqueBackground;
            SetPixelDataArray(textureData);
        }

        public void SetPixelDataArray(NativeArray<byte> array)
        {
            pixelData = array;
        }

        public override void Write(BufferedWriter writer, PixelsEvent value)
        {
            throw new NotImplementedException();
        }

        public override PixelsEvent Read(BufferedReader reader)
        {
#if !UWB_DOCS
            //Read the size first
            int size = reader.ReadInt();
            if (size <= 0)
                return default;

            ReadOnlySpan<byte> data = reader.ReadBytesSpanSlice(size);
            if (!pixelData.IsCreated || pixelData.Length != size)
                return default;

            // CEF can expose its cleared buffer before painting an opaque viewport.
            if (opaqueBackground && !HasVisiblePixels(data))
                return default;

            pixelData.CopyFrom(data);
            FrameReceived = true;

#endif
            return default;
        }

        private static bool HasVisiblePixels(ReadOnlySpan<byte> data)
        {
            // The CEF pixel format is BGRA32.
            for (int alpha = 3; alpha < data.Length; alpha += 4)
            {
                if (data[alpha] != 0)
                    return true;
            }

            return false;
        }
    }
}
