using System.Collections.Generic;
using Yarhl.IO;

namespace YakuzaDataTypes.MSG
{
    public class MsgFaceAnimationChunk
    {
        public uint Type;
        public byte[] RawPayload;
        public List<MsgMouthShapeRun> Runs = new List<MsgMouthShapeRun>();

        internal static MsgFaceAnimationChunk Read(DataReader reader, long sectionEnd)
        {
            long pageStart = reader.Stream.Position;

            uint type = reader.ReadUInt32();
            uint payloadSize = reader.ReadUInt32();

            long payloadStart = pageStart + headerSize;

            if (payloadSize > sectionEnd - payloadStart)
                return new MsgFaceAnimationChunk();

            reader.Stream.Position = payloadStart;
            var chunk = new MsgFaceAnimationChunk { Type = type, RawPayload = reader.ReadBytes((int)payloadSize) };
            
            if (type != 1 || payloadSize < headerSize)
                return chunk;

            reader.Stream.Position = payloadStart;
            uint shapeDataOffset = reader.ReadUInt32();
            uint runCount = reader.ReadUInt32();
            
            if (shapeDataOffset < headerSize || shapeDataOffset > payloadSize ||
                runCount > (shapeDataOffset - headerSize) / 8)
                return chunk;

            reader.Stream.Position = payloadStart + headerSize;
            uint shapeDataLength = payloadSize - shapeDataOffset;
            
            for (int i = 0; i < runCount; i++)
            {
                uint shapeIndex = reader.ReadUInt32();
                uint frameCount = reader.ReadUInt32();
                
                chunk.Runs.Add(new MsgMouthShapeRun
                {
                    ShapeIndex = shapeIndex,
                    FrameCount = frameCount,
                    Shape = shapeIndex < shapeDataLength ? (char?)chunk.RawPayload[shapeDataOffset + shapeIndex] : null
                });
            }

            return chunk;
        }
    }

    public struct MsgMouthShapeRun
    {
        public uint ShapeIndex;
        public uint FrameCount;
        public char? Shape;
    }
}
