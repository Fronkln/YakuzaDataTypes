using Yarhl.IO;

namespace YakuzaDataTypes.MSG
{
    [System.Serializable]
    public class MsgPropBranching : MsgProp
    {
        public byte Unk1;
        public byte BranchEventIndex;

        public MsgEvent BranchingEvent;
        internal override void ReadData(DataReader reader, string[] stringTable, bool isOE)
        {
            Unk1 = reader.ReadByte();
            BranchEventIndex = reader.ReadByte();
        }

        internal override void PostRead(MsgGroup parentGroup, MsgEvent parentEvent)
        {
            base.PostRead(parentGroup, parentEvent);

            BranchingEvent = parentGroup.Events[BranchEventIndex];
        }

        internal override void WriteData(MsgGroup parentGroup, MsgEvent parentEvent, DataWriter writer, bool isOE)
        {
            writer.Write(Unk1);
            byte parentIdx = parentGroup == null
                ? BranchEventIndex
                : (byte)parentGroup.Events.IndexOf(BranchingEvent);
            writer.Write(parentIdx);
        }
    }
}
