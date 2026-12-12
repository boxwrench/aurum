// Turns RelaySignal's state into story cues. The first observation adopts whatever is already true —
// a restored checkpoint, or a voice that joins late — so only changes made after that are voiced.
public sealed class CueLatch {
    public bool Seen;
    public int Records;
    public bool Linked;
    public (int freshRecords,bool opened) Observe(int records,bool linked){
        if(!Seen){Seen=true;Records=records;Linked=linked;return (0,false);}
        int fresh=records&~Records;
        bool opened=linked&&!Linked;
        Records|=records;Linked|=linked;
        return (fresh,opened);
    }
}
