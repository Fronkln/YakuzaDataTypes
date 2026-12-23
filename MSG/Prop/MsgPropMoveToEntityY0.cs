namespace YakuzaDataTypes.MSG
{
    [System.Serializable]
    public class MsgPropMoveToEntityY0 : MsgPropMoveToEntity
    {
        public const int NoTarget = 2;

        public enum MovementType : byte
        {
            Walk = 0,
            Run = 1,
            RunAlternate = 2,
        }

        public byte RecordFlags { get => Unk1; set => Unk1 = value; }
        public bool IsContinuation => (RecordFlags & 0x80) != 0;

        public byte MovementOption { get => Unk2; set => Unk2 = value; }
        public MovementType Movement { get => (MovementType)Unk2; set => Unk2 = (byte)value; }

        public byte OffsetDirection
        {
            get => unchecked((byte)(Unk3 >> 8));
            set => Unk3 = unchecked((short)((value << 8) | (Unk3 & 0xFF)));
        }

        public byte OffsetDistance
        {
            get => unchecked((byte)Unk3);
            set => Unk3 = unchecked((short)((Unk3 & 0xFF00) | value));
        }

        public ushort StartTick
        {
            get => unchecked((ushort)Unk4);
            set => Unk4 = unchecked((short)value);
        }

        public int ReferenceUID
        {
            get => EntityToWalkTo;
            set => EntityToWalkTo = value;
        }

        public int MoverOrRouteUID
        {
            get => EntityUID;
            set => EntityUID =value;
        }
    }
}
