using System.IO;
using Yarhl.IO;

namespace YakuzaDataTypes.MSG
{
    [System.Serializable]
    public class MsgPropCameraParam : MsgProp
    {
        private const ushort PartMask = 0xC000;

        public Flag1 Flags1;
        public ushort Flags2;
        public ushort Unk1;
        public int IntVal1;
        public int IntVal2;
        public float FloatVal1;

        public enum Flag1
        {
            MoveCamera = 1,
            MoveCameraInterpolated = 4
        }

        public enum CameraMoveMode : byte
        {
            NoMove = 0,
            Linear = 1,
            QuadraticEaseIn = 2,
            QuadraticEaseOut = 3,
            CosineEaseInOut = 4
        }

        public bool IsPart => ((ushort)Flags1 & PartMask) != 0;

        public ushort TriggerFrame
        {
            get => Unk1;
            set => Unk1 = value;
        }

        public CameraMoveMode Mode
        {
            get => (CameraMoveMode)(byte)Flags1;
            set => Flags1 = (Flag1)(((ushort)Flags1 & 0xFF00) | (byte)value);
        }
        public byte CameraSideAdjustment
        {
            get => (byte)(Flags2 >> 8);
            set => Flags2 = (ushort)((Flags2 & 0x00FF) | (value << 8));
        }

        public ushort LookAtCoordinateIndex
        {
            get => (ushort)IntVal1;
            set => IntVal1 = value;
        }

        public ushort PositionCoordinateIndex
        {
            get => (ushort)IntVal2;
            set => IntVal2 = value;
        }

        public float DurationSeconds
        {
            get => FloatVal1;
            set
            {
                FloatVal1 = value;
                if (!IsPart && UnreadData?.Length == sizeof(float))
                    UnreadData = null;
            }
        }

        public ushort NearClipThousandths
        {
            get => (ushort)((((ushort)Flags1 & 0x00FF) << 8) | (Flags2 >> 8));
            set
            {
                Flags1 = (Flag1)(((ushort)Flags1 & 0xFF00) | (value >> 8));
                Flags2 = (ushort)((Flags2 & 0x00FF) | ((value & 0x00FF) << 8));
            }
        }

        public float NearClipDistance
        {
            get
            {
                ushort packed = NearClipThousandths;
                int lowByte = packed & 0x00FF;

                return ((packed & 0xFF00) | (lowByte == 100 ? 80 : lowByte)) * 0.001f;
            }
        }

        public uint PositionAnchorUid
        {
            get => unchecked((uint)IntVal1);
            set => IntVal1 = unchecked((int)value);
        }

        public uint LookAtAnchorUid
        {
            get => unchecked((uint)IntVal2);
            set => IntVal2 = unchecked((int)value);
        }

        internal override void ReadData(DataReader reader, string[] stringTable, bool isOE)
        {
            Flags1 = (Flag1)reader.ReadUInt16();
            Flags2 = reader.ReadUInt16();
            Unk1 = reader.ReadUInt16();

            if (IsPart)
            {
                IntVal1 = reader.ReadInt32();
                IntVal2 = reader.ReadInt32();
                
                return;
            }

            IntVal1 = isOE ? (int)reader.ReadUInt16() : reader.ReadInt16();
            IntVal2 = isOE ? (int)reader.ReadUInt16() : reader.ReadInt16();

            if (isOE || (Flags1.HasFlag(Flag1.MoveCameraInterpolated) && Flags2 == 0))
                FloatVal1 = reader.ReadSingle();
        }

        internal override void WriteData(MsgGroup parentGroup, MsgEvent parentEvent, DataWriter writer, bool isOE)
        {
            int unreadLength = UnreadData?.Length ?? 0;

            writer.Write((ushort)Flags1);
            writer.Write(Flags2);
            writer.Write(Unk1);

            if (IsPart)
            {
                writer.Write(IntVal1);
                writer.Write(IntVal2);
                
                return;
            }

            writer.Write((ushort)IntVal1);
            writer.Write((ushort)IntVal2);

            if (unreadLength == 0)
                writer.Write(FloatVal1);
        }
    }
}
