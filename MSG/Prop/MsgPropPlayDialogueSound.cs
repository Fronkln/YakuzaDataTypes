using System;
using System.Collections.Generic;
using Yarhl.IO;

namespace YakuzaDataTypes.MSG
{
    [System.Serializable]
    public class MsgPropPlayDialogueSound : MsgProp
    {
        public byte Flags;
        public string SpeechName = "";
        public ushort CuesheetID;
        public ushort CueID;
        public int SpeakerUID;

        public byte Unk2;
        public ushort unk3;


        internal override void ReadData(DataReader reader, string[] stringTable, bool isOE)
        {
            Flags = reader.ReadByte();

            int index = reader.ReadByte() | (reader.ReadByte() << 8);
            
            SpeechName = stringTable[index];
            Unk2 = reader.ReadByte();
            unk3 = reader.ReadUInt16();
            CuesheetID = reader.ReadUInt16();
            CueID = reader.ReadUInt16();
            SpeakerUID = reader.ReadInt32();
        }

        internal override void WriteData(MsgGroup parentGroup, MsgEvent parentEvent, DataWriter writer, bool isOE)
        {
            ushort index = (ushort)m_writeStringIndices[0];
            
            writer.Write(Flags);
            writer.Write((byte)(index & 0xFF));
            writer.Write((byte)(index >> 8));
            writer.Write(Unk2);
            writer.Write(unk3);
            writer.Write(CuesheetID);
            writer.Write(CueID);
            writer.Write(SpeakerUID);
        }

        internal override void WriteStrings(DataWriter writer, StringTableIndexed table)
        {
            m_writeStringIndices[0] = table.Write(SpeechName ?? "");
        }

        internal override List<string> GetStrings()
        {
            return new List<string>() { SpeechName ?? "" };
        }
    }
}
