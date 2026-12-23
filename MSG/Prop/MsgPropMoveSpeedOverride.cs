using Yarhl.IO;

namespace YakuzaDataTypes.MSG
{
    [System.Serializable]
    public class MsgPropMoveSpeedOverride : MsgProp
    {
        public byte Flags;
        public byte Parameter3;
        public byte Speed;
        public byte Parameter5;
        public ushort StartTick;
        public uint Unk1;
        public int MoverUID;

        public float RequestedSpeed => Speed / 40f;

        internal override void ReadData(DataReader reader, string[] stringTable, bool isOE)
        {
            Flags = reader.ReadByte();
            Parameter3 = reader.ReadByte();
            Speed = reader.ReadByte();
            Parameter5 = reader.ReadByte();
            StartTick = reader.ReadUInt16();
            Unk1 = reader.ReadUInt32();
            MoverUID = reader.ReadInt32();
        }

        internal override void WriteData(MsgGroup parentGroup, MsgEvent parentEvent, DataWriter writer, bool isOE)
        {
            writer.Write(Flags);
            writer.Write(Parameter3);
            writer.Write(Speed);
            writer.Write(Parameter5);
            writer.Write(StartTick);
            writer.Write(Unk1);
            writer.Write(MoverUID);
        }
    }
}
