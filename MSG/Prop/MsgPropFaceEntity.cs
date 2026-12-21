using Yarhl.IO;

namespace YakuzaDataTypes.MSG
{
    [System.Serializable]
    public class MsgPropFaceEntity : MsgProp
    {
        public byte Flags;
        public byte Control;
        public ushort Unk1;
        public ushort Frame;
        public int TargetUID;
        public int EntityUID;

        public enum FacingMode : byte
        {
            Automatic = 0,
            TurnBody = 1,
            HeadAndEyes = 2,
            EyesOnly = 3,
            ClearTracking = 4
        }

        public enum HeadAimResponse : byte
        {
            Normal = 0,
            Fast = 1,
            Faster = 2,
            Snap = 3
        }

        public FacingMode Mode
        {
            get => (FacingMode)(Control >> 4);
            set => Control = (byte)((Control & 0x0F) | (((byte)value & 0x0F) << 4));
        }

        public HeadAimResponse HeadAim
        {
            get => (HeadAimResponse)(Control & 0x0F);
            set => Control = (byte)((Control & 0xF0) | ((byte)value & 0x0F));
        }

        internal override void ReadData(DataReader reader, string[] stringTable, bool isOE)
        {
            Flags = reader.ReadByte();
            Control = reader.ReadByte();
            Unk1 = reader.ReadUInt16();
            Frame = reader.ReadUInt16();
            TargetUID = reader.ReadInt32();
            EntityUID = reader.ReadInt32();
        }

        internal override void WriteData(MsgGroup parentGroup, MsgEvent parentEvent, DataWriter writer, bool isOE)
        {
            writer.Write(Flags);
            writer.Write(Control);
            writer.Write(Unk1);
            writer.Write(Frame);
            writer.Write(TargetUID);
            writer.Write(EntityUID);
        }
    }
}
