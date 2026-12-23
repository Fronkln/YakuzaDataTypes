using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Yarhl.IO;

namespace YakuzaDataTypes.MSG
{
    [System.Serializable]
    public class MsgPropScenarioBranching : MsgProp
    {
        public byte Unk1;
        public byte Unk2;
        public byte BranchEventIndex;

        public MsgEvent BranchingEvent;

        internal override void ReadData(DataReader reader, string[] stringTable, bool isOE)
        {
            Unk1 = reader.ReadByte();
            Unk2 = reader.ReadByte();
            BranchEventIndex = reader.ReadByte();
        }

        internal override void PostRead(MsgGroup parentGroup, MsgEvent parentEvent)
        {
            base.PostRead(parentGroup, parentEvent);

            try
            {
                BranchingEvent = parentGroup.Events[BranchEventIndex];
            }
            catch
            {
                BranchingEvent = null;
            }
        }

        internal override void WriteData(MsgGroup parentGroup, MsgEvent parentEvent, DataWriter writer, bool isOE)
        {
            writer.Write(Unk1);
            writer.Write(Unk2);
            byte parentIdx = parentGroup == null
                ? BranchEventIndex
                : (byte)parentGroup.Events.IndexOf(BranchingEvent);
            writer.Write(parentIdx);
        }
    }
}
