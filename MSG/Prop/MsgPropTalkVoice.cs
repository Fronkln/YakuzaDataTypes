using System.IO;
using Yarhl.IO;

namespace YakuzaDataTypes.MSG
{
    [System.Serializable]
    public class MsgPropTalkVoice : MsgProp
    {
        public byte Flags;
        public byte VoiceIndex;
        public ushort CachedCuesheetId;
        public ushort Frame;
        public uint Unk1;
        public int SpeakerUID;

        internal override void ReadData(DataReader reader, string[] stringTable, bool isOE)
        {
            Flags = reader.ReadByte();
            VoiceIndex = reader.ReadByte();
            CachedCuesheetId = reader.ReadUInt16();
            Frame = reader.ReadUInt16();
            Unk1 = reader.ReadUInt32();
            SpeakerUID = reader.ReadInt32();
        }

        internal override void WriteData(MsgGroup parentGroup, MsgEvent parentEvent, DataWriter writer, bool isOE)
        {
            writer.Write(Flags);
            writer.Write(VoiceIndex);
            writer.Write(CachedCuesheetId);
            writer.Write(Frame);
            writer.Write(Unk1);
            writer.Write(SpeakerUID);
        }
    }
}
