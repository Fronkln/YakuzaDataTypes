using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Yarhl.IO;

namespace YakuzaDataTypes.MSG
{
    [System.Serializable]
    public class MsgPropSpecialCommand : MsgProp
    {
        public byte Flags;
        public byte CommandGroup;
        public byte Command;
        public byte Argument;
        public ushort TriggerFrame;
        public ushort ExtraArgument;
        public string StringArgument = "";
        public int EntityUID;

        internal override void ReadData(DataReader reader, string[] stringTable, bool isOE)
        {
            Flags = reader.ReadByte();
            CommandGroup = reader.ReadByte();
            Command = reader.ReadByte();
            Argument = reader.ReadByte();
            TriggerFrame = reader.ReadUInt16();
            ExtraArgument = reader.ReadUInt16();
            StringArgument = stringTable[reader.ReadUInt16()];
            EntityUID = reader.ReadInt32();
        }

        internal override void WriteData(MsgGroup parentGroup, MsgEvent parentEvent, DataWriter writer, bool isOE)
        {
            writer.Write(Flags);
            writer.Write(CommandGroup);
            writer.Write(Command);
            writer.Write(Argument);
            writer.Write(TriggerFrame);
            writer.Write(ExtraArgument);
            writer.Write(m_writeStringIndices[0]);
            writer.Write(EntityUID);
        }

        internal override void WriteStrings(DataWriter writer, StringTableIndexed table)
        {
            m_writeStringIndices[0] = table.Write(StringArgument);
        }

        internal override List<string> GetStrings()
        {
            return new List<string> { StringArgument };
        }
    }
}
