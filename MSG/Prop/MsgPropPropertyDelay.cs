using Yarhl.IO;

namespace YakuzaDataTypes.MSG
{
    [System.Serializable]
    public class MsgPropPropertyDelay : MsgProp
    {
        private byte[] prefix = new byte[10];

        public float DurationSeconds { get; set; }

        public MsgPropPropertyDelay()
        {
            PropType = (ushort)MsgPropTypeY0.PropertyDelay;
        }

        internal override void ReadData(DataReader reader, string[] stringTable, bool isOE)
        {
            prefix = reader.ReadBytes(10);
            DurationSeconds = reader.ReadSingle();
        }

        internal override void WriteData(MsgGroup parentGroup, MsgEvent parentEvent, DataWriter writer, bool isOE)
        {
            writer.Write(prefix);
            writer.Write(DurationSeconds);
        }
    }
}
